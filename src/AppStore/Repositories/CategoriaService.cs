using AppStore.Models.Domain;
using AppStore.Models.DTO;
using AppStore.Repositories.Interfaces;

namespace AppStore.Repositories
{
    public class CategoriaService : ICategoriaService
    {
        private readonly DatabseContext _context;

        public CategoriaService(DatabseContext context)
        {
            _context = context;
        }
        public IQueryable<Categoria> List()
        {
            return _context.Categorias.AsQueryable();
        }

        public bool Add(Categoria categoria)
        {
            try
            {
                _context.Categorias.Add(categoria);
                _context.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool Delete(int id)
        {
            try
            {
                Categoria data = GetById(id);
                if (data is null)
                {
                    return false;
                }
                _context.Categorias.Remove(data);
                _context.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public Categoria GetById(int id)
        {
            Categoria? categoria = _context.Categorias.Find(id);
            if (categoria is null)
            {
                return new Categoria();
            }
            return categoria;
        }

        public bool Update(Categoria categoria)
        {
            try
            {
                _context.Categorias.Update(categoria);
                _context.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public CategoriaListVm ListAll(string term = "", bool paging = false, int currentPage = 0)
        {
            CategoriaListVm data = new();
            List<Categoria> categoriasList = [.. _context.Categorias];
            if (!string.IsNullOrWhiteSpace(term))
            {
                term = term.ToLower();
                categoriasList = [.. categoriasList.Where(c => c.Nombre.StartsWith(term, StringComparison.OrdinalIgnoreCase))];
            }
            if (paging)
            {
                int pageSize = 5;
                int count = categoriasList.Count;
                int totalPages = (int)Math.Ceiling(count / (double)pageSize);
                categoriasList = [.. categoriasList.Skip((currentPage - 1) * pageSize).Take(pageSize)];
                data.PageSize = pageSize;
                data.CurrentPage = currentPage;
                data.TotalPages = totalPages;
            }
            data.GetCategorias = categoriasList.AsQueryable();
            return data;
        }
    }
}