using Library.Core.Enities;

namespace Library.BusinessLayer.DTOs.AuthorsDTOs;

public class CreateAuthorsDTO
{
    public string Name { get; set; } = null!;
    public string Surname { get; set; } = null!;
    public Countries CountryId { get; set; } = null!;
    public DateTime BirthDate { get; set; }
    public int? Age { get; set; }

}
