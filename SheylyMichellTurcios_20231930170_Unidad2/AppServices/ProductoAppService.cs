using SheylyMichellTurcios_20231930170_Unidad2.Models;
using SheylyMichellTurcios_20231930170_Unidad2.DomainServices;

namespace SheylyMichellTurcios_20231930170_Unidad2.AppServices
{
    public class ProductoAppService
    {
        private List<Producto> _productos;
        private readonly ProductoDomainService _domainService;

        public ProductoAppService()
        {
            _domainService = new ProductoDomainService();

            _productos = new List<Producto>
            {
                new Producto { Id = 1, Nombre = "Laptop", Precio = 18000 },
                new Producto { Id = 2, Nombre = "Mouse", Precio = 450 },
                new Producto { Id = 3, Nombre = "Teclado", Precio = 750 },
                new Producto { Id = 4, Nombre = "Monitor", Precio = 5000 },
                new Producto { Id = 5, Nombre = "Audifonos", Precio = 900 }
            };
        }

        public List<Producto> GetAll()
        {
            return _productos;
        }

        public Producto GetById(int id)
        {
            return _productos.FirstOrDefault(p => p.Id == id);
        }

        public bool Add(Producto producto)
        {
            if (!_domainService.EsValido(producto))
                return false;

            producto.Id = _productos.Max(p => p.Id) + 1;
            _productos.Add(producto);
            return true;
        }

        public bool Update(int id, Producto producto)
        {
            var existente = GetById(id);

            if (existente == null || !_domainService.EsValido(producto))
                return false;

            existente.Nombre = producto.Nombre;
            existente.Precio = producto.Precio;

            return true;
        }

        public bool Delete(int id)
        {
            var producto = GetById(id);

            if (producto == null)
                return false;

            _productos.Remove(producto);
            return true;
        }
    }
}