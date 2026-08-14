using System;
using SolucionCapas.Negocio; 

public class Program
{
    public static void Main()
    {
        Console.Write("Ingrese Código de Producto: ");
        string codigo = Console.ReadLine();

        ProductoNegocio negocio = new ProductoNegocio();
        Producto producto = negocio.ObtenerProducto(codigo);

        if (producto != null)
        {
            Console.WriteLine($"Nombre: {producto.Nombre}");
            Console.WriteLine($"Precio: ${producto.Precio}");
        }
        else
            Console.WriteLine("Código inválido o producto no encontrado.");
    }
}
