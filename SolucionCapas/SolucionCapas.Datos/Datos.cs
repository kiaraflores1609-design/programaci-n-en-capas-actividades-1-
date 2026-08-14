using System.Collections.Generic;
using System.Linq;


namespace SolucionCapas.Datos
{
    public class ProductoDatos
    {
        private List<(string Codigo, string Nombre, decimal Precio)> _tablaProductos = new List<(string, string, decimal)>
        {
            ("PROD-101", "Teclado Mecánico", 25000m),
            ("PROD-102", "Mouse Inalámbrico", 12000m),
            ("PROD-103", "Monitor 24 pulgadas", 95000m)
        };

        public (string Codigo, string Nombre, decimal Precio)? BuscarPorCodigo(string codigo)
        {
            var resultado = _tablaProductos.FirstOrDefault(p => p.Codigo == codigo);
            if (resultado.Codigo == null) return null;
            return resultado;
        }
    }
}
