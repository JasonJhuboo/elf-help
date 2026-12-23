namespace ElfHelp.MusicBaker
{
    public static class RepositoryRoot
    {
        private const string Marker = "ElfHelp.slnx";

        public static string Find()
        {
            DirectoryInfo? folder = new DirectoryInfo(Directory.GetCurrentDirectory());
            while (folder != null && !File.Exists(Path.Combine(folder.FullName, Marker)))
            {
                folder = folder.Parent;
            }

            return folder?.FullName ?? throw new ArgumentException($"{Marker} was not found above the current folder.");
        }
    }
}
