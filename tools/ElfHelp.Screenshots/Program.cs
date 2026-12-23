using ElfHelp.Screenshots;

// Usage: dotnet run --project tools/ElfHelp.Screenshots -- <script file>
// Runs each line of the script in a private headless Chrome; see BrowserScript for the commands.
await using ChromeSession chrome = await ChromeSession.StartAsync();
BrowserScript script = new BrowserScript(chrome);
await script.RunAsync(File.ReadAllLines(args[0]));
