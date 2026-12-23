using System.Diagnostics;
using System.Globalization;
using System.Text.Json.Nodes;

namespace ElfHelp.Screenshots
{
    // Commands, one a line:
    //   open <url> <width> <height> [touch] [scale]   touch pretends to be a phone or tablet
    //   wait <ms>
    //   waitfor <javascript>                          until it is true, for up to 12 seconds
    //   eval <javascript>
    //   keydown <code> / keyup <code>
    //   press <x> <y> / release <x> <y>            the mouse or a finger
    //   slow <times>                                  pretend the processor is this many times slower
    //   screenshot <png file>
    public sealed class BrowserScript
    {
        private static readonly TimeSpan LongestWait = TimeSpan.FromSeconds(12);

        private readonly ChromeSession chrome;
        private readonly Dictionary<string, Func<string, Task>> commands;

        public BrowserScript(ChromeSession chrome)
        {
            this.chrome = chrome;
            commands = new Dictionary<string, Func<string, Task>>
            {
                ["open"] = OpenAsync,
                ["wait"] = milliseconds => Task.Delay(int.Parse(milliseconds, CultureInfo.InvariantCulture)),
                ["waitfor"] = WaitForAsync,
                ["eval"] = async expression => Console.WriteLine($"  = {await chrome.EvaluateAsync(expression)}"),
                ["keydown"] = code => KeyAsync("keyDown", code),
                ["keyup"] = code => KeyAsync("keyUp", code),
                ["press"] = point => PointAsync("mousePressed", point),
                ["release"] = point => PointAsync("mouseReleased", point),
                ["slow"] = times => chrome.SendAsync("Emulation.setCPUThrottlingRate", new JsonObject { ["rate"] = double.Parse(times, CultureInfo.InvariantCulture) }),
                ["screenshot"] = ScreenshotAsync,
            };
        }

        public async Task RunAsync(IEnumerable<string> lines)
        {
            foreach (string line in lines.Select(line => line.Trim()).Where(line => line.Length > 0 && !line.StartsWith('#')))
            {
                Console.WriteLine($"> {line}");
                string[] parts = line.Split(' ', 2);
                await commands[parts[0]](parts.ElementAtOrDefault(1) ?? string.Empty);
            }
        }

        private async Task OpenAsync(string arguments)
        {
            string[] parts = arguments.Split(' ');
            bool touch = parts.Contains("touch");
            double scale = parts.Length > 4 ? double.Parse(parts[4], CultureInfo.InvariantCulture) : 1;
            await chrome.SendAsync("Emulation.setDeviceMetricsOverride", new JsonObject
            {
                ["width"] = int.Parse(parts[1], CultureInfo.InvariantCulture),
                ["height"] = int.Parse(parts[2], CultureInfo.InvariantCulture),
                ["deviceScaleFactor"] = scale,
                ["mobile"] = touch,
            });
            await chrome.SendAsync("Emulation.setTouchEmulationEnabled", new JsonObject { ["enabled"] = touch });
            await chrome.SendAsync("Page.navigate", new JsonObject { ["url"] = parts[0] });
        }

        private async Task WaitForAsync(string expression)
        {
            Stopwatch watch = Stopwatch.StartNew();
            while (await chrome.EvaluateAsync(expression) != "true")
            {
                if (watch.Elapsed > LongestWait)
                {
                    throw new TimeoutException($"Never became true: {expression}");
                }

                await Task.Delay(200);
            }
        }

        private Task KeyAsync(string type, string code) =>
            chrome.SendAsync("Input.dispatchKeyEvent", new JsonObject { ["type"] = type, ["code"] = code, ["key"] = code });

        private Task PointAsync(string type, string arguments)
        {
            double[] point = [.. arguments.Split(' ').Select(part => double.Parse(part, CultureInfo.InvariantCulture))];
            return chrome.SendAsync("Input.dispatchMouseEvent", new JsonObject
            {
                ["type"] = type, ["x"] = point[0], ["y"] = point[1], ["button"] = "left", ["clickCount"] = 1,
            });
        }

        private async Task ScreenshotAsync(string file)
        {
            JsonNode result = await chrome.SendAsync("Page.captureScreenshot", new JsonObject { ["format"] = "png" });
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(file))!);
            await File.WriteAllBytesAsync(file, Convert.FromBase64String(result["data"]!.GetValue<string>()));
        }
    }
}
