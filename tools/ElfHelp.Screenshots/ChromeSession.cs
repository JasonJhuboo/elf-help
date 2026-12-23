using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json.Nodes;

namespace ElfHelp.Screenshots
{
    // A private headless Chrome driven over its debugging protocol (adapted from the Stormcrag RPG's cdp tool). It uses
    // its own temporary profile and closes only the browser it started.
    public sealed class ChromeSession : IAsyncDisposable
    {
        private const string ChromePath = @"C:\Program Files\Google\Chrome\Application\chrome.exe";
        private static readonly TimeSpan ReplyTimeout = TimeSpan.FromSeconds(60);

        private readonly Process process;
        private readonly string profile;
        private readonly ClientWebSocket socket = new ClientWebSocket();
        private readonly ConcurrentDictionary<int, TaskCompletionSource<JsonNode>> replies = new();
        private int lastId;

        private ChromeSession(Process process, string profile)
        {
            this.process = process;
            this.profile = profile;
        }

        public static async Task<ChromeSession> StartAsync()
        {
            string profile = Path.Combine(Path.GetTempPath(), $"elf-help-chrome-{Environment.ProcessId}");
            int port = 9600 + (Environment.ProcessId % 300);
            string arguments = $"--headless=new --mute-audio --remote-debugging-port={port} --user-data-dir=\"{profile}\" --no-first-run "
                + "--no-default-browser-check --ignore-gpu-blocklist --enable-unsafe-swiftshader about:blank";
            Process process = Process.Start(new ProcessStartInfo(ChromePath, arguments) { UseShellExecute = false, RedirectStandardError = true })!;
            process.BeginErrorReadLine();
            ChromeSession session = new ChromeSession(process, profile);
            await session.ConnectAsync(port);
            return session;
        }

        public async Task<JsonNode> SendAsync(string method, JsonObject? parameters = null)
        {
            int id = Interlocked.Increment(ref lastId);
            TaskCompletionSource<JsonNode> reply = new TaskCompletionSource<JsonNode>(TaskCreationOptions.RunContinuationsAsynchronously);
            replies[id] = reply;
            JsonObject message = new JsonObject { ["id"] = id, ["method"] = method, ["params"] = parameters ?? new JsonObject() };
            await socket.SendAsync(Encoding.UTF8.GetBytes(message.ToJsonString()), WebSocketMessageType.Text, true, CancellationToken.None);
            return await reply.Task.WaitAsync(ReplyTimeout);
        }

        public async Task<string> EvaluateAsync(string expression)
        {
            JsonNode reply = await SendAsync("Runtime.evaluate", new JsonObject { ["expression"] = expression, ["returnByValue"] = true, ["awaitPromise"] = true });
            JsonNode? value = reply["exceptionDetails"] ?? reply["result"]?["value"];
            return value?.ToString() ?? "undefined";
        }

        public async ValueTask DisposeAsync()
        {
            process.Kill(true);
            await process.WaitForExitAsync();
            socket.Dispose();
            try
            {
                Directory.Delete(profile, true);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                Console.WriteLine($"Left behind: {profile}");
            }
        }

        private async Task ConnectAsync(int port)
        {
            await socket.ConnectAsync(new Uri(await FindPageAsync(port)), CancellationToken.None);
            _ = Task.Run(ReceiveAsync);
            await SendAsync("Runtime.enable");
            await SendAsync("Page.enable");
            await SendAsync("Log.enable");
        }

        private static async Task<string> FindPageAsync(int port)
        {
            using HttpClient http = new HttpClient();
            for (int attempt = 0; attempt < 100; attempt++)
            {
                try
                {
                    JsonArray targets = JsonNode.Parse(await http.GetStringAsync($"http://127.0.0.1:{port}/json/list"))!.AsArray();
                    JsonNode? page = targets.FirstOrDefault(target => target!["type"]!.GetValue<string>() == "page");
                    if (page is not null)
                    {
                        return page["webSocketDebuggerUrl"]!.GetValue<string>();
                    }
                }
                catch (HttpRequestException)
                {
                    // Chrome is still starting.
                }

                await Task.Delay(100);
            }

            throw new TimeoutException("Chrome did not start.");
        }

        private async Task ReceiveAsync()
        {
            byte[] buffer = new byte[1 << 20];
            using MemoryStream message = new MemoryStream();
            while (socket.State == WebSocketState.Open)
            {
                try
                {
                    WebSocketReceiveResult part = await socket.ReceiveAsync(buffer, CancellationToken.None);
                    message.Write(buffer, 0, part.Count);
                    if (part.EndOfMessage)
                    {
                        Handle(JsonNode.Parse(message.ToArray())!);
                        message.SetLength(0);
                    }
                }
                catch (Exception exception) when (exception is WebSocketException or ObjectDisposedException or OperationCanceledException)
                {
                    return;
                }
            }
        }

        private void Handle(JsonNode message)
        {
            if (message["id"] is JsonNode id && replies.TryRemove(id.GetValue<int>(), out TaskCompletionSource<JsonNode>? reply))
            {
                reply.SetResult(message["result"] ?? message);
                return;
            }

            ReportProblem(message);
        }

        private static void ReportProblem(JsonNode message)
        {
            string? method = message["method"]?.GetValue<string>();
            JsonNode? details = message["params"];
            bool isProblem = method == "Runtime.exceptionThrown"
                || (method == "Runtime.consoleAPICalled" && details?["type"]?.GetValue<string>() is "error" or "warning")
                || (method == "Log.entryAdded" && details?["entry"]?["level"]?.GetValue<string>() == "error");
            if (isProblem)
            {
                string text = details!.ToJsonString();
                Console.WriteLine($"  ! {text[..Math.Min(900, text.Length)]}");
            }
        }
    }
}
