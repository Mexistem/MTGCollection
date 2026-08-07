using SQLite;

namespace MtgCollection.Models
{
    [Table("BoxCards")]
    public class BoxCard
    {
        [PrimaryKey]
        public Guid Id { get; set; } = Guid.NewGuid();
        [Indexed]
        public required Guid BoxId { get; set; }
        [Indexed]
        public required Guid CardId { get; set; }
        public int Quantity { get; set; }
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;
    }
}