namespace Model.Entities
{
    public class Category:BaseEntity
    {
     
        public string CategoryName { get; set; }
        public string? Description { get; set; }

        //Mapping
        public virtual List<Product> Products { get; set; } //Lazy Load: virtual olarak tanımlanan bir property doğrudan talep edilmediği takdirde RAM üzerine çıkmaz.
    }
}
