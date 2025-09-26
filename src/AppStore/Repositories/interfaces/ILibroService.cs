using AppStore.Models.Domain;
using AppStore.Models.DTO;

namespace AppStore.Repositories.Interfaces
{
    public interface ILibroService
    {
        bool Add(Libro libro);
        bool Update(Libro libro);
        Libro GetById(int id);
        bool Delete(int id);
        LibroListVm List(string term = "", bool paging = false, int currentPage = 1);
        List<int> GetCategoriaByLibroId(int id);
    }
}