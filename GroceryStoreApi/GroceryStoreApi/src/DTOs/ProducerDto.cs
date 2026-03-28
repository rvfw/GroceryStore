namespace GroceryStoreApi.DTOs;

public class ProducerDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;

    public ProducerDto(int id, string title)
    {
        Id = id;
        Title = title;
    }
}

public class CreateProducerDto
{
    public string Title { get; set; } = string.Empty;

    public CreateProducerDto(string title)
    {
        Title = title;
    }
}
