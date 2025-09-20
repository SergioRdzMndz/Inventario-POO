using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventario
{
    public class Product
    {
        public string Nombre { get; set; }
        public string Codigo { get; set; }
        public int Cantidad { get; set; }

       
        public Product()
        {
            Nombre = string.Empty;
            Codigo = string.Empty;
            Cantidad = 0;
        }
        public Product(string nombre, string codigo, int cantidad)
        {
            Nombre = nombre;
            Codigo = codigo;
            Cantidad = cantidad;
        }
        public override string ToString()
        {
            return $"Código: {Codigo} | Nombre: {Nombre} | Cantidad: {Cantidad}";
        }
    }
}
