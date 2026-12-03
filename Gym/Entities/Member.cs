namespace Gym.Entities
{
    //public class Member : GymUser
    //{
    //    public string Photo { get; set; } 
    //    public ICollection<Membership> MemberSubscription { get; set; } = default!;
    //}
    public class Member : GymUser
    {
        public string? Photo { get; set; }
        public ICollection<Membership> MemberSubscriptions { get; set; } = default!;
    }
}
