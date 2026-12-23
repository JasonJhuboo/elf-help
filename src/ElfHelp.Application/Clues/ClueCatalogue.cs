using ElfHelp.Domain.Clues;

namespace ElfHelp.Application.Clues
{
    // Descriptions say only what was seen, never whodunnit.
    public static class ClueCatalogue
    {
        public static IReadOnlyList<Clue> All { get; } =
        [
            Evidence(ClueIds.CinnamonCrumbs, "Cinnamon crumbs", "Sweet, spicy crumbs on the floor beside Santa's chair.", true),
            Evidence(ClueIds.MissingRecipePage, "Missing recipe page", "A page has been torn out of the recipe book.", true),
            Evidence(ClueIds.HoneyPawprint, "Sticky pawprint", "A pawprint, sticky with honey.", false),
            Evidence(ClueIds.FlourTrail, "Flour trail", "A dusty white trail of flour across the snow.", true),
            Evidence(ClueIds.PoppyReceipt, "Sleepy-poppy receipt", "A receipt for sleepy-poppy seeds. Very sleepy ones.", false),
            Evidence(ClueIds.ApronRibbon, "Torn ribbon", "A ribbon ripped from somebody's apron.", false),
            Evidence(ClueIds.JunipersSighting, "Juniper's sighting", "Juniper saw someone big and round hurrying through the dark.", true),
            Evidence(ClueIds.SnowGlobeShadow, "Humming shadow", "The snow globe replayed a shadow, humming as it went.", false),
            Evidence(ClueIds.EarlyNoteMention, "Talk of the note", "Bramble spoke about the note before you had shown it to anybody.", true),
            RedHerring(ClueIds.TrollBootPrints, "Troll boot prints", "Enormous boot prints near the bridge."),
            RedHerring(ClueIds.FairyGlitter, "Glitter on the window", "Fairy glitter sparkling on the windowpane."),
            RedHerring(ClueIds.PenguinParcel, "Secret parcel", "A penguin is hiding a parcel and will not say why."),
            RedHerring(ClueIds.OwlFlight, "Midnight flight", "The owl went flying at midnight."),
            Feelings(ClueIds.UnsentLetter, "Unsent letter", "A letter that somebody wrote but never posted."),
            Feelings(ClueIds.EmptyFrame, "Empty frame", "A frame marked Baker of the Year, with nobody in it."),
            Feelings(ClueIds.ForgottenBirthday, "Forgotten birthday", "Somebody's birthday came and went, and no one noticed."),
        ];

        private static Clue Evidence(string id, string title, string description, bool essential) =>
            new Clue(id, title, description, ClueCategory.Evidence, essential);

        private static Clue RedHerring(string id, string title, string description) =>
            new Clue(id, title, description, ClueCategory.RedHerring);

        private static Clue Feelings(string id, string title, string description) =>
            new Clue(id, title, description, ClueCategory.Feelings);
    }
}
