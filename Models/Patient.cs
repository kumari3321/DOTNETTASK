using System.ComponentModel.DataAnnotations;

namespace DotNetTask.Models
{
    public class Patient
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public int? Age { get; set; }
        public string Gender { get; set; }
        public DateTime? DOB { get; set; }
        public string? MobileNo { get; set; }
        public string Status { get; set; } = "Active";
        public DateTime? CreatedDate { get; set; }

       public DateTime UpdatedDate { get; set; }
    }
}
