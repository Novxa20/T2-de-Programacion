using System;

namespace G5_InventarioElectronicos.Modelos
{
    public class Producto
    {
        public string Nombre { get; set; }
        public string Categoria { get; set; }
        public decimal Precio { get; set; }
        public int Cantidad { get; set; }

        public Producto(string nombre, string categoria, decimal precio, int cantidad)
        {
            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(categoria))
                throw new ArgumentException("Datos incompletos. Verifique nombre y categoría.");

            if (precio <= 0)
                throw new ArgumentException("El precio debe ser mayor que cero.");

            if (cantidad < 0)
                throw new ArgumentException("La cantidad no puede ser negativa.");

            Nombre = nombre;
            Categoria = categoria;
            Precio = precio;
            Cantidad = cantidad;
        }

        public override string ToString()
        {
            return $"{Nombre} - {Categoria} - S/.{Precio} - Stock: {Cantidad}";
        }
    }
}
