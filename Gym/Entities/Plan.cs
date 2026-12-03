namespace Gym.Entities
{
    //public class Plan : BaseEntity
    //{
    //    public string Name { get; set; } = default!;
    //    public decimal Price { get; set; }
    //    public int DurationDays { get; set; }
    //    public string Description { get; set; } = default!;

    //    public bool IsActive { get; set; }
    //    public ICollection<Membership> Plansubscription { get; set; } = default!;

    //}
    public class Plan : BaseEntity
    {
        public string Name { get; set; } = default!;
        public decimal Price { get; set; }
        public int Duration { get; set; }
        public string Description { get; set; } = default!;

        public bool IsActive { get; set; }
        public ICollection<Membership> Plansubscriptions { get; set; } = default!;

    }
}
