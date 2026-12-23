using ElfHelp.Domain.Quests;

namespace ElfHelp.Application.Content
{
    public sealed class ChapterCatalogue : IChapterCatalogue
    {
        private static readonly IReadOnlyList<Chapter> Chapters = 
        [
            ChapterOne.Create(),
            ChapterTwo.Create(),
            ChapterThree.Create(),
            ChapterFour.Create(),
            ChapterFive.Create(),
            ChapterSix.Create(),
            ChapterSeven.Create(),
            ChapterEight.Create(),
            ChapterNine.Create(),
            ChapterTen.Create(),
        ];

        public Chapter? Find(int number) => Chapters.SingleOrDefault(chapter => chapter.Number == number);
    }
}
