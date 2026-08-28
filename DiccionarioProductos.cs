using System;
using System.Collections.Generic;

namespace EstructuraDatosCSharp
{
    // Clase Producto para representar el valor en el diccionario
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }

        public Producto(int id, string nombre, decimal precio, int stock)
        {
            Id = id;
            Nombre = nombre;
            Precio = precio;
            Stock = stock;
        }

        public override string ToString()
        {
            return $"ID: {Id} | Nombre: {Nombre,-15} | Precio: ${Precio,7:F2} | Stock: {Stock}";
        }
    }

    public static class DiccionarioProductos
    {
        public static void Ejecutar()
        {
            Console.WriteLine("  Entregable III - Diccionario de Productos (Dictionary)");
            Console.WriteLine("==================================================");

            // Crear el diccionario de inventario
            Dictionary<int, Producto> inventario = new Dictionary<int, Producto>();

            // Inicializar productos
            Console.WriteLine("\n[Acción] Inicializando catálogo de productos:");
            AgregarProducto(inventario, new Producto(101, "Laptop Dell", 899.99m, 8));
            AgregarProducto(inventario, new Producto(102, "Mouse Logitech", 25.50m, 3)); // Stock bajo (< 5)
            AgregarProducto(inventario, new Producto(103, "Teclado Mecánico", 75.00m, 12));
            AgregarProducto(inventario, new Producto(104, "Monitor 24\"", 150.00m, 2));   // Stock bajo (< 5)
            AgregarProducto(inventario, new Producto(105, "Auriculares Sony", 55.00m, 0));  // Stock bajo (< 5)

            // Mostrar el inventario inicial
            MostrarInventarioCompleto(inventario);

            // 1. Buscar un producto por ID
            BuscarProductoPorId(inventario, 103); // Existe
            BuscarProductoPorId(inventario, 999); // No existe

            // 2. Actualizar el stock de un producto
            ActualizarStockProducto(inventario, 102, 15); // Mouse de 3 a 15 (deja de ser stock bajo)
            ActualizarStockProducto(inventario, 101, 1);  // Laptop de 8 a 1 (pasa a ser stock bajo)

            // 3. Eliminar un producto
            EliminarProducto(inventario, 105); // Auriculares (ID 105) eliminado
            EliminarProducto(inventario, 999); // Intento de eliminar inexistente

            // Mostrar inventario después de modificaciones
            MostrarInventarioCompleto(inventario);

            // 4. Mostrar los productos que tengan stock bajo (Stock < 5)
            MostrarProductosStockBajo(inventario, 5);
        }

        private static void AgregarProducto(Dictionary<int, Producto> inventario, Producto producto)
        {
            if (!inventario.ContainsKey(producto.Id))
            {
                inventario.Add(producto.Id, producto);
                Console.WriteLine($" -> Producto agregado: {producto.Nombre} (ID: {producto.Id})");
            }
            else
            {
                Console.WriteLine($"[Error] El ID {producto.Id} ya existe en el inventario.");
            }
        }

        private static void BuscarProductoPorId(Dictionary<int, Producto> inventario, int id)
        {
            Console.WriteLine($"\n[Acción] Buscando producto con ID {id}:");
            if (inventario.TryGetValue(id, out Producto? producto))
            {
                Console.WriteLine($" -> Encontrado: {producto}");
            }
            else
            {
                Console.WriteLine($" -> [Info] No se encontró ningún producto con el ID {id}.");
            }
        }

        private static void ActualizarStockProducto(Dictionary<int, Producto> inventario, int id, int nuevoStock)
        {
            Console.WriteLine($"\n[Acción] Actualizando stock del producto con ID {id} a {nuevoStock}:");
            if (inventario.ContainsKey(id))
            {
                int stockAnterior = inventario[id].Stock;
                inventario[id].Stock = nuevoStock;
                Console.WriteLine($" -> Éxito: {inventario[id].Nombre} cambió de stock {stockAnterior} a {nuevoStock}.");
            }
            else
            {
                Console.WriteLine($" -> [Error] No se puede actualizar. El producto con ID {id} no existe.");
            }
        }

        private static void EliminarProducto(Dictionary<int, Producto> inventario, int id)
        {
            Console.WriteLine($"\n[Acción] Eliminando producto con ID {id}:");
            if (inventario.ContainsKey(id))
            {
                string nombre = inventario[id].Nombre;
                inventario.Remove(id);
                Console.WriteLine($" -> Éxito: Producto '{nombre}' (ID: {id}) ha sido eliminado.");
            }
            else
            {
                Console.WriteLine($" -> [Error] No se puede eliminar. El producto con ID {id} no existe.");
            }
        }

        private static void MostrarProductosStockBajo(Dictionary<int, Producto> inventario, int limite)
        {
            Console.WriteLine($"\n[Info] Productos con Stock Bajo (Menor a {limite}):");
            bool hayBajoStock = false;
            foreach (var kvp in inventario.Values)
            {
                if (kvp.Stock < limite)
                {
                    Console.WriteLine($"  * {kvp}");
                    hayBajoStock = true;
                }
            }

            if (!hayBajoStock)
            {
                Console.WriteLine("  (No hay productos con stock bajo en este momento)");
            }
        }

        private static void MostrarInventarioCompleto(Dictionary<int, Producto> inventario)
        {
            Console.WriteLine("\n[Info] Inventario Completo Actual:");
            if (inventario.Count == 0)
            {
                Console.WriteLine("  (Inventario vacío)");
                return;
            }

            foreach (var kvp in inventario)
            {
                Console.WriteLine($"  [{kvp.Key}] -> {kvp.Value}");
            }
        }
    }
}
