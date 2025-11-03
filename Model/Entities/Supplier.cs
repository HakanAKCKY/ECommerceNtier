namespace Model.Entities
{
    public class Supplier:BaseEntity
    {
        public string ContactName { get; set; }
        public string CompanyName { get; set; }
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }

        //Mapping
        public virtual List<Product> Products { get; set; }
    }
}
