using AppStore.Models.Domain;
using AppStore.Models.DTO;
using AppStore.Repositories.Interfaces;

namespace AppStore.Repositories
{
    public class LibroService : ILibroService
    {
        private readonly DatabseContext _context;

        public LibroService(DatabseContext context)
        {
            _context = context;
        }

        public bool Add(Libro libro)
        {
            try
            {
                _context.Libros.Add(libro);
                _context.SaveChanges();
                foreach (int categoriaId in libro.Categorias)
                {
                    LibroCategoria libroCategoria = new()
                    {
                        LibroId = libro.Id,
                        CategoriaId = categoriaId
                    };
                    _context.LibroCategorias.Add(libroCategoria);
                }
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
                Libro data = GetById(id);
                if (data is null)
                {
                    return false;
                }
                IQueryable<LibroCategoria> libroCategoria = _context.LibroCategorias.Where(lc => lc.LibroId == data.Id);
                _context.LibroCategorias.RemoveRange(libroCategoria);
                _context.Libros.Remove(data);
                _context.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public Libro GetById(int id)
        {
            Libro? libro = _context.Libros.Find(id);
            if (libro is null)
            {
                return new Libro();
            }
            return libro;
        }

        public List<int> GetCategoriaByLibroId(int id)
        {
            return [.. _context.LibroCategorias.Where(l => l.LibroId == id).Select(l => l.CategoriaId)];
        }

        public LibroListVm List(string term = "", bool paging = false, int currentPage = 0)
        {
            LibroListVm data = new();
            List<Libro> listLibros = [.. _context.Libros];
            if (!string.IsNullOrWhiteSpace(term))
            {
                term = term.ToLower();
                listLibros = [.. listLibros.Where(l => l.Titulo.StartsWith(term, StringComparison.OrdinalIgnoreCase))];
            }
            if (paging)
            {
                int pageSize = 5;
                int count = listLibros.Count;
                int totalPages = (int)Math.Ceiling(count / (double)pageSize);
                listLibros = [.. listLibros.Skip((currentPage - 1) * pageSize).Take(pageSize)];
                data.PageSize = pageSize;
                data.CurrentPage = currentPage;
                data.TotalPages = totalPages;
            }
            foreach (var libro in listLibros)
            {
                var categorias = (
                    from Categoria in _context.Categorias
                    join lc in _context.LibroCategorias
                    on Categoria.Id equals lc.CategoriaId
                    where lc.LibroId == libro.Id
                    select Categoria.Nombre
                );
                string categoriaNombre = string.Join(",", categorias);
                libro.NombreCategoria = categoriaNombre;
            }
            data.GetLibros = listLibros.AsQueryable();
            return data;
        }

        public bool Update(Libro libro)
        {
            try
            {
                IQueryable<LibroCategoria> categoriesToDelete = _context.LibroCategorias.Where(l => l.LibroId == libro.Id);
                //Eliminación de las Categorias asignadas al Libro
                foreach (LibroCategoria categoria in categoriesToDelete)
                {
                    _context.LibroCategorias.Remove(categoria);
                }
                //Insercion de las nuevas Categorias asignadas al Libro
                foreach (int categoriaId in libro.Categorias)
                {
                    LibroCategoria libroCategoria = new()
                    {
                        CategoriaId = categoriaId,
                        LibroId = libro.Id
                    };
                    _context.LibroCategorias.Add(libroCategoria);
                }
                _context.Libros.Update(libro);
                _context.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}