using Microsoft.AspNetCore.Identity;

namespace AppStore.Models.Domain
{
    public class LoadDatabase
    {
        public static async Task InsertarData(DatabseContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            if (roleManager.Roles.Any() is false)
            {
                await roleManager.CreateAsync(new IdentityRole("ADMIN"));
            }

            if (userManager.Users.Any() is false)
            {
                var user = new ApplicationUser
                {
                    UserName = "ccastellon",
                    Email = "ricardo18cr@icloud.com",
                };
                await userManager.CreateAsync(user, "Y81yaaf?Q{rN>e1j");
                await userManager.AddToRoleAsync(user, "ADMIN");
            }

            if (context.Categorias.Any() is false)
            {
                await context.Categorias.AddRangeAsync(
                    new Categoria { Nombre = "Drama" },
                    new Categoria { Nombre = "Comedia" },
                    new Categoria { Nombre = "Acción" },
                    new Categoria { Nombre = "Terror" },
                    new Categoria { Nombre = "Aventura" }
                );
                await context.SaveChangesAsync();
            }

            if (context.Libros.Any() is false)
            {
                await context.Libros.AddRangeAsync(
                    new Libro
                    {
                        Titulo = "El Quijote de la Mancha",
                        CreateDate = "06/06/2022",
                        Imagen = "quijote.jpg",
                        Autor = "Miguel de Cervantes"
                    },
                    new Libro
                    {
                        Titulo = "Harry Potter",
                        CreateDate = "06/01/2020",
                        Imagen = "harry.jpg",
                        Autor = "Juan de la Vega"
                    }
                );
                await context.SaveChangesAsync();
            }

            if (context.LibroCategorias.Any() is false)
            {
                await context.LibroCategorias.AddRangeAsync(
                    new LibroCategoria { CategoriaId = 1, LibroId = 1 },
                    new LibroCategoria { CategoriaId = 2, LibroId = 2 }
                );
                await context.SaveChangesAsync();
            }
        }
    }
}