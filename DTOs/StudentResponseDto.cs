namespace StudentManagementAPI1.DTOs
{
    public class StudentResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public int CreatedBy { get; set; }
        public string? CreatedByName { get; set; }   // <-- yahi task ka requirement hai
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}