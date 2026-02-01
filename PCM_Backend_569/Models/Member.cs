using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PCM_Backend_569.Models
{
    [Table("569_Members")]
    public class Member
    {
        [Key]
        public int Id { get; set; }
        public string UserId { get; set; }
        public string FullName { get; set; }
        public decimal WalletBalance { get; set; }

        public string Tier { get; set; } = "Standard";
    }
}