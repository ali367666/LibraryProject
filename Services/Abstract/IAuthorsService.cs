using Library.BusinessLayer.DTOs.AuthorsDTOs;
using Library.Core.Enities;

namespace Library.BusinessLayer.Services.Abstract;

public interface IAuthorsService
{
    void Create(CreateAuthorsDTO dto);
    void Update(int id);
    void Delete(int id);
    List<Authors> GetAll();
    Authors GetByID(int id);
    Authors GetByName(string name);
}
