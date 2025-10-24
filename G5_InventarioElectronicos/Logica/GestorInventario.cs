using System;
using System.Collections.Generic;
using System.Linq;
using G5_InventarioElectronicos.Modelos;

namespace G5_InventarioElectronicos.Logica
{
    public class GestorInventario
    {
        // Lista genérica para almacenar productos
        private List<Producto> G5_listaProductos = new List<Producto>();

        public void AgregarProducto(Producto producto)
        {
            if (producto == null) throw new ArgumentNullException(nameof(producto));

            if (G5_listaProductos.Any(p => p.Nombre.Equals(producto.Nombre, StringComparison.OrdinalIgnoreCase)))
                throw new Exception("El producto ya existe en el inventario.");

            G5_listaProductos.Add(producto);
        }

        public List<Producto> ObtenerProductos()
        {
            return G5_listaProductos;
        }

        public Producto BuscarPorNombre(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre)) return null;
            return G5_listaProductos
                .FirstOrDefault(p => p.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));
        }

        public List<Producto> OrdenarPorPrecio(bool ascendente = true)
        {
            return ascendente
                ? G5_listaProductos.OrderBy(p => p.Precio).ToList()
                : G5_listaProductos.OrderByDescending(p => p.Precio).ToList();
        }

        // Recursividad para calcular el stock total de una categoría
        public int CalcularStockCategoria(string categoria)
        {
            if (string.IsNullOrWhiteSpace(categoria)) return 0;

            var productosCategoria = G5_listaProductos
                .Where(p => p.Categoria.Equals(categoria, StringComparison.OrdinalIgnoreCase))
                .ToList();

            return CalcularStockRecursivo(productosCategoria, 0);
        }

        private int CalcularStockRecursivo(List<Producto> lista, int indice)
        {
            if (indice >= lista.Count)
                return 0;

            return lista[indice].Cantidad + CalcularStockRecursivo(lista, indice + 1);
        }
    }
}
