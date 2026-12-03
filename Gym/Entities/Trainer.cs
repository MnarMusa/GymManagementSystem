using Gym.Entities.Enums;

namespace Gym.Entities
{
    //public class Trainer : GymUser
    //{
    //    public Specialities Speciality { get; set; } 
    //    public ICollection<Session> Sessions { get; set; } = default!;
    //}
    public class Trainer : GymUser
    {
       
        public Specialities Specialities { get; set; }
        public ICollection<Session> Sessions { get; set; } = default!;
    }
}
