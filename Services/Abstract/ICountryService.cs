using Library.Core.Enities;

namespace Library.BusinessLayer.Services.Abstract;

public interface ICountryService
{
    void Create(string name);
    void Update(int id);
    void Delete(int id);
    List<Countries> GetAll();
    Countries GetByID(int id);
    Countries GetByName(string name);

}
