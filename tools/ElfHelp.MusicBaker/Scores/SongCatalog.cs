namespace ElfHelp.MusicBaker
{
    public static class SongCatalog
    {
        public static IReadOnlyList<Song> All { get; } = new[]
        {
            MenuSong.Create(),
            WorkshopSong.Create(),
            CottageSong.Create(),
            HarbourSong.Create(),
            ForestSong.Create(),
            RidgeSong.Create(),
            TunnelsSong.Create(),
            GlobeSong.Create(),
            AuroraSong.Create(),
            CouncilSong.Create(),
            BakerySong.Create(),
        };

        public static IReadOnlyList<Song> Select(IReadOnlyList<string> ids)
        {
            string? unknown = ids.FirstOrDefault(id => All.All(song => song.Id != id));
            if (unknown != null)
            {
                throw new ArgumentException($"No song is called '{unknown}'.");
            }

            return ids.Count == 0 ? All : All.Where(song => ids.Contains(song.Id)).ToList();
        }
    }
}
