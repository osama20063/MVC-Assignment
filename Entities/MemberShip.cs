using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
namespace MVC_1.Entities
{
    public class MemberShip : BaseEntity
    {
        public int MemperId { get; set; }
        public Member Memper { get; set; }

        public int PlanId { get; set; }
        public Plan Plan { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }



        [NotMapped]
        public string Status => StartDate > DateTime.Now ? "Upcoming"
                                : EndDate > DateTime.Now ? "Active"
                                : "Expired";
    }
}
