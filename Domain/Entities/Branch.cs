namespace Domain.Entities;

public class Branch
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Location { get; set; } = null!;

    public List<Car> Cars { get; set; } = new();
}