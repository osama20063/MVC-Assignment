namespace MVC_1.Entities
{
    public class Member : GymUser
    {
        public string? Photo { get; set; }
        public ICollection<MemberShip> MemperSupscription { get; set; } = default!;
    }
}
