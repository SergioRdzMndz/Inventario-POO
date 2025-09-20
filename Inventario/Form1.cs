using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inventario
{
    public partial class Form1 : Form
    {
        List<Product> products = new List<Product>();
        
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string nombre = productName.Text;
            string codigo = code.Text;
            int cantidad =int.Parse(amount.Text);
            

            foreach (Product p in products)
            {
                if (nombre == p.Nombre || codigo == p.Codigo)
                {
                    MessageBox.Show("El producto ya existe (Codigo o nombre repetidos)","Alerta",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                    return;
                }
            }
            Product product = new Product(nombre,codigo,cantidad);
            products.Add(product);
            MessageBox.Show("Producto guardado","Producto guardado");

            listBox1.Items.Add(product);

            productName.Clear();
            code.Clear();
            amount.Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //Mensaje por si la lista está vacia
            if (products.Count == 0)
            {
                MessageBox.Show("No hay productos para guardar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV files (*.csv)|*.csv";
                sfd.Title = "Guardar Inventario";
                sfd.FileName = "inventario.csv"; // nombre por defecto del archivo que se crea

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    
                    using (StreamWriter sw = new StreamWriter(sfd.FileName))
                    {
                        // Escribir encabezado del archivo CSV
                        sw.WriteLine("Nombre,Codigo,Cantidad");

                        // Escribir cada producto en cada fila
                        foreach (Product p in products)
                        {
                            sw.WriteLine($"{p.Nombre},{p.Codigo},{p.Cantidad}");
                        }
                    } //Mensaje de el archivo creado correctamente
                    MessageBox.Show("Inventario guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}
