using SQLite;

namespace MtgCollection.Models
{
    [StoreAsText]
    public enum BoxType
    {
        Deck,
        Binder,
        Collection
    }
}
