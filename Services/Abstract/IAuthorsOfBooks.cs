using Library.Core.Enities;

namespace Library.BusinessLayer.Services.Abstract;

public interface IAuthorsOfBooks
{
    void Create(int authorId, int bookId);
    void Delete(int id);
    void Update(int id);
    List<AuthrorsOfBooks> GetAll();
    AuthrorsOfBooks GetByID(int id);
    AuthrorsOfBooks GetByName(string name);

}
