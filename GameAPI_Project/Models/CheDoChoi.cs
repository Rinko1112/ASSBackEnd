using System.ComponentModel.DataAnnotations;

namespace GameAPI.Models
{
    public class CheDoChoi
    {
        [Key]                     
        public int CheDoId { get; set; }

        [Required]
        public string TenCheDo { get; set; } = null!;

        public string? MoTa { get; set; }

        public ICollection<NguoiChoi>? NguoiChois { get; set; }
    }
}