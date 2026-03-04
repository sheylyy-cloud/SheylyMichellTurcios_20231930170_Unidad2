using SheylyMichellTurcios_20231930170_Unidad2.Models;

namespace SheylyMichellTurcios_20231930170_Unidad2.DomainServices
{
    public class ProductoDomainService
    {
        public bool EsValido(Producto producto)
        {
            if (string.IsNullOrWhiteSpace(producto.Nombre))
                return false;

            if (producto.Precio <= 0)
                return false;

            return true;
        }
    }
}