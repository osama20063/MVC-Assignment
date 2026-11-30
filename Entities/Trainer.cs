using MVC_1.Entities.Enums;

namespace MVC_1.Entities
{
    public class Trainer : GymUser
    {
        public Specialties Specialty { get; set; } 
        public ICollection<Session> Seasions { get; set; } = default!;
    }
}

