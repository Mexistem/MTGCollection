namespace MtgCollection.Models
{
    public class BoxCard
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public required Guid BoxId { get; set; }
        public required Guid CardId { get; set; }
        public int Quantity { get; set; }
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;
    }
}