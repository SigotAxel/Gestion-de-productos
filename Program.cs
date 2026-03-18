using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Gestiondeproductos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opciones = 0;
            
            
            

            List<Producto> productos = new List<Producto>();
            productos.Add(new Producto { codigo = 1, nombre = "Mouse", stock = 10 });
            productos.Add(new Producto { codigo = 2, nombre = "Teclado", stock = 5 });
            productos.Add(new Producto { codigo = 3, nombre = "Monitor", stock = 3 });

            while (opciones != 5)
            {
              Console.WriteLine("1: Agregar producto");
              Console.WriteLine("2: Mostrar producto");
              Console.WriteLine("3: Vender producto");  
              Console.WriteLine("4: Reponer producto");
              Console.WriteLine("5: Salir");
              Console.WriteLine("6: Eliminar producto");
              Console.WriteLine("7: Buscar producto");
                
              opciones = int.Parse(Console.ReadLine());


                switch (opciones)
                {
                    case 1:
                        AgregarProducto(productos);
                        break;
                    case 2:
                        MostrarProducto(productos);
                        break;
                    case 3:
                        VenderProductos(productos);
                        break;
                    case 4:
                        ReponerStock(productos);
                        break;
                    case 5:
                        Console.WriteLine("Saliendo del programa");
                        break;
                    case 6:
                        EliminarProducto(productos);
                        break;
                    case 7:
                        BuscarProducto(productos);
                        break;
                    default:
                        Console.WriteLine("Opcion invalida");
                        break;
                }
            }

        }
        static void AgregarProducto(List<Producto> productos)
        {
            Producto nuevo = new Producto();

            Console.WriteLine("Ingrese el Codigo");
            nuevo.codigo = int.Parse(Console.ReadLine());

            Console.WriteLine("Ingrese el Nombre");
            nuevo.nombre = Console.ReadLine();

            Console.WriteLine("Ingrese Precio");
            nuevo.precio = int.Parse(Console.ReadLine());

            Console.WriteLine("Ingrese el Stock");
            nuevo.stock = int.Parse(Console.ReadLine());

            productos.Add(nuevo);
            Console.WriteLine("El producto se agrego a la lista");
        }

        static void MostrarProducto(List<Producto> productos)
        {
            foreach (var producto in productos)
            {
                Console.WriteLine("Codigo: " + producto.codigo);
                Console.WriteLine("Nombre: " + producto.nombre);
                Console.WriteLine("Precio: " + producto.precio);
                Console.WriteLine("Stock: " + producto.stock);
                Console.WriteLine("-----------------------");
            }
        }

        static void VenderProductos(List<Producto>productos)
        {
            Console.WriteLine("Ingrese el codigo del producto");
            int codigo = int.Parse(Console.ReadLine());

            Console.WriteLine("Cantidad a vender");
            int cantidad = int.Parse(Console.ReadLine());

            Producto productoEncontrado = productos.Find(p => p.codigo == codigo);

            if ( productoEncontrado != null)
            {
                if ( productoEncontrado.stock >= cantidad)
                {
                    productoEncontrado.stock -= cantidad;
                    Console.WriteLine("Venta realizada correctamente");
                    Console.WriteLine("Stock restante: " + productoEncontrado.stock);
                }
                else
                {
                    Console.WriteLine("No hay stock suficiente");
                }
            }
            else
            {
                Console.WriteLine("Producto no encontrado");
            }
        }

        static void ReponerStock(List<Producto>productos)
        {
            Console.WriteLine("Ingrese codigo del producto");
            int codigo = int.Parse(Console.ReadLine());
            Console.WriteLine("Cantidad a agregar");
            int cantidad = int.Parse(Console.ReadLine());

            Producto productoEncontrado = productos.Find(p => p.codigo == codigo);

            if (productoEncontrado != null)
            {
                productoEncontrado.stock += cantidad;

                Console.WriteLine("Stock actualizado correctamente");
                Console.WriteLine("Nuevo stock: " + productoEncontrado.stock);

            }
            else { Console.WriteLine("Producto no encontrado"); }
                
            
        }

        static void EliminarProducto(List<Producto> productos)
        {
            Console.WriteLine("Ingrese codigo del producto");
            int codigo = int.Parse(Console.ReadLine());
       
            Producto productoEncontrado = productos.Find(p => p.codigo == codigo);
            
            if (productoEncontrado != null )
            {
                productos.Remove(productoEncontrado);
                Console.WriteLine("Producto Eliminado");
            }
            else
            {
                Console.WriteLine("Producto no encontrado");
            }

        }

        static void BuscarProducto(List<Producto> productos)
        {
            Console.WriteLine("Ingrese codigo del producto");
            int codigo = int.Parse(Console.ReadLine());

            Producto productoEncontrado = productos.Find(p => p.codigo == codigo);

            

        }
        
        
      

    }
}
