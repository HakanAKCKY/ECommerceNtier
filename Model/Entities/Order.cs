using Model.Entities.AppUsers;

namespace Model.Entities
{
    public class Order:BaseEntity
    {
        public string? OrderNumber { get; set; }
        public string? Address { get; set; }

        public Guid UserId { get; set; }

        public int ShipperId { get; set; }
        public AppUser User { get; set; }
        public Shipper Shipper { get; set; }

        public List<OrderDetail> OrderDetails { get; set; }

    }
}
