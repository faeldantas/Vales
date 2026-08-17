namespace Vales.Application.DTOs.Closing;

public class ClosingPreviewResponse
{
    public int Year { get; set; }
    public int Month { get; set; }
    public decimal TotalAmountToDeduct { get; set; }
    public int TotalEmployeesCount { get; set; }
    public int TotalVouchersCount { get; set; }
    public IReadOnlyList<ClosingEmployeePreviewResponse> Employees { get; set; } = new List<ClosingEmployeePreviewResponse>();
}
