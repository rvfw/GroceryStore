using System.ComponentModel.DataAnnotations;

namespace GroceryStoreApi.DTOs;

public class ProducerDto
{
    public int Id { get; init; }
    [MinLength(4), MaxLength(32)]
    public string Title { get; init; }

    public ProducerDto(int id, string title)
    {
        Id = id;
        Title = title;
    }
}

public class CreateProducerRequest
{
    [MinLength(4), MaxLength(32)]
    public string Title { get; init; }

    public CreateProducerRequest(string title)
    {
        Title = title;
    }
}