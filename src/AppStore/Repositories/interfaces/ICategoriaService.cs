using AppStore.Models.Domain;
using AppStore.Models.DTO;

namespace AppStore.Repositories.Interfaces
{
    public interface ICategoriaService
    {
        IQueryable<Categoria> List();
        bool Add(Categoria categoria);
        bool Delete(int id);
        Categoria GetById(int id);
        bool Update(Categoria categoria);
        CategoriaListVm ListAll(string term = "", bool paging = false, int currentPage = 0);
    }
}