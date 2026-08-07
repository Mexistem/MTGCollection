using SQLite;

namespace MtgCollection.Models
{
    [Table("Boxes")]
    public class Box
    {
        [PrimaryKey]
        public Guid Id { get; set; } = Guid.NewGuid();
        public required string Name { get; set; }
        public string? Description { get; set; }
        public BoxType BoxType { get; set; }
        public required string ColorHex { get; set; }
        public int SortOrder { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public Guid? UserId { get; set; }
    }
}