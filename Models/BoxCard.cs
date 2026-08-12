using SQLite;

namespace MtgCollection.Models
{
    [Table("BoxCards")]
    public class BoxCard
    {
        [PrimaryKey]
        public Guid Id { get; set; } = Guid.NewGuid();
        [Indexed]
        public Guid BoxId { get; set; }
        [Indexed]
        public Guid CardId { get; set; }
        public int Quantity { get; set; }
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;
    }
}