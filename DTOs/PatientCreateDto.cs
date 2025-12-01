namespace DotNetTask.DTOs
{
    public class PatientCreateDto
    {
        public string Name { get; set; } = null!;
        public int? Age { get; set; }
        public string Gender { get; set; }
        public DateTime? DOB { get; set; }
        public string MobileNo { get; set; }
        public string Status { get; set; }
    }
}
