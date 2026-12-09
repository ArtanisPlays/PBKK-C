namespace PBKKC.Pertemuan6.Models;

public class StudentRecord
{
    public int StudentId { get; set; }
    public string NIM { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public int DepartmentId { get; set; }
    public string DepartmentCode { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
    public string Gender { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; } = new(2005, 1, 1);
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public int EnrollmentYear { get; set; } = 2024;
    public decimal GPA { get; set; } = 3.50m;
    public DateTime RegisteredAt { get; set; } = DateTime.Now;
}
