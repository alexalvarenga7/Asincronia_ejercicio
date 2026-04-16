using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejerciccio_Asincrono
{
    class Program
    {
        static async Task Main(string[] arg)
        {
            var pedidos = new List<string> { "Mouse", "cpu", "teclado", "mouspad", "usb" };
            var tareas = new List<Task>();
            foreach (var pedido in pedidos)
            {
                tareas.Add(ProcesarPedidoAsync(pedido));
            }

            await Task.WhenAll(tareas);

            Console.WriteLine("Todos los pedidos han sido procesados.");
            Console.ReadLine();
        }

        static async Task ProcesarPedidoAsync(string pedido_producto)
        {
            Console.WriteLine($"Pedido {pedido_producto}: iniciando...");

            await ValidarAsync(pedido_producto);
            await ProcesarAsync(pedido_producto);
            await EnviarAsync(pedido_producto);

            Console.WriteLine($"Pedido {pedido_producto}: completado.");

        }

        static async Task ValidarAsync(string pedido_producto)
        {
            Console.WriteLine($"Pedido {pedido_producto}: validando...");
            await Task.Delay(1000);
        }

        static async Task ProcesarAsync(string pedido_producto)
        {
            Console.WriteLine($"Pedido {pedido_producto}: procesando...");
            await Task.Delay(4000); 
        }

        static async Task EnviarAsync(string pedido_producto)
        {
            Console.WriteLine($"Pedido {pedido_producto}: enviando...");
            await Task.Delay(2000);
           
        }
        
    }
    
}
