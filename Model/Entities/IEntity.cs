namespace Model.Entities
{
    internal interface IEntity<T>
    {
        public int ID { get; set; }
        public T MasterID { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string IpAddress { get; set; }
        public bool IsActive { get; set; }
    }
}
