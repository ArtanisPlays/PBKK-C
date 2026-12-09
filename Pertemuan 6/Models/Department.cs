namespace PBKKC.Pertemuan6.Models;

public class Department
{
    public int DepartmentId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
    public string Faculty { get; set; } = string.Empty;

    public override string ToString() => $"{Code} — {DepartmentName}";
}
