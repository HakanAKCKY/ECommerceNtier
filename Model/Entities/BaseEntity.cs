namespace Model.Entities
{
    public abstract class BaseEntity : IEntity<Guid>
    {
        protected BaseEntity()
        {
            CreatedDate = DateTime.Now;
            MasterID = Guid.NewGuid();
            IsActive = true;
          
        }
        public int ID { get ; set ; }
        public Guid MasterID { get ; set ; }
        public DateTime CreatedDate { get ; set ; }
        public DateTime? ModifiedDate { get ; set ; }
        public string IpAddress { get ; set ; }
        public bool IsActive { get ; set ; }
    }
}
