namespace Portal.Shared.Dtos
{
 public class FilterDto
 {
 public bool IsDescending { get; set; } = false;
 public int PageNumber { get; set; } =1;
 public int PageSize { get; set; } =10;
 public string? SortBy { get; set; } = "id";
 public string? SearchText { get; set; }
 }
}