namespace WpfMvvm.DataAccessLayer.Models
{
    public partial class Order
    {
        public override string ToString()
        {
            return $"OrderId:{Id}; CustomerId:{CustomerId}; InventoryId:{InventoryId};";
        }
    }
}
