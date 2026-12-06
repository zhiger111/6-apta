namespace _6_аптп.Models;

public class StudentListViewModel
{
    public IReadOnlyList<Student> Students { get; init; } = [];
    public string SearchString { get; init; } = "";
    public int Page { get; init; }
    public int PageSize { get; init; } = 5;
    public int TotalCount { get; init; }
    public int TotalPages => Math.Max(1, (int)Math.Ceiling(TotalCount / (double)PageSize));
}
