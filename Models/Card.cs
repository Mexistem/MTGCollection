using SQLite;

namespace MtgCollection.Models
{
    [Table("Cards")]
    public class Card
    {
        [PrimaryKey]
        public Guid Id { get; set; } = Guid.NewGuid();
        [Unique]
        public required Guid ScryfallId { get; set; }
        public required string Name { get; set; }
        public string? ManaCost { get; set; } // e.g. {2}{R}
        public string? TypeLine { get; set; } // e.g. Creature - Elf Warrior
        public string? OracleText { get; set; } // e.g. Card Text
        public string? ImageUrl { get; set; } // Link to Card Picture from Scryfall
        public string? SetCode { get; set; } // e.g. MH3
        public string? Rarity { get; set; } // e.g. rare, mythic, ...
        public DateTime CachedAt { get; set; } = DateTime.UtcNow;

    }
}