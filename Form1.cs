using InventarioProductos_.Datos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InventarioProductos_
{
    public partial class Form1 : Form
    {

        InventarioBDEntities DB = new InventarioBDEntities();

        public Form1()
        {
            InitializeComponent();
            SaveChanges();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btncrear_Click(object sender, EventArgs e)
        {

            Producto p = new Producto();


            p.Nombre = txtNOMBRE.Text;
            p.Precio = decimal.Parse(txtPRECIO.Text);
            p.Stock = int.Parse(txtSTOCK.Text);

                


                DB.Producto.Add(p);
                DB.SaveChanges();

                MessageBox.Show("Producto se guardo");

           
        }

        private void SaveChanges()
        {
            dataGridView1.DataSource = DB.Producto.ToList();
        }


        private void btnleer_Click(object sender, EventArgs e)
        {
            using (var db = new Datos.InventarioBDEntities())
            {
                dataGridView1.DataSource = db.Producto.ToList();
            };
        }



        private void btnactualizar_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtID.Text);

            using (var db = new Datos.InventarioBDEntities())
            {
                Producto p = db.Producto.Find(id);

                if (p != null)
                {
                    p.Precio = decimal.Parse(txtPRECIO.Text);
                    p.Stock = int.Parse(txtSTOCK.Text);

                    db.SaveChanges();
                    MessageBox.Show("El producto se actualizo!!!!");
                }
                else
                {
                    MessageBox.Show(" El producto no se encontro");
                }
            }
        }

        private void btnborrar_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtID.Text);

            using (var db = new Datos.InventarioBDEntities())
            {
                Producto  p = db.Producto.Find(id);

                if (p != null)
                {
                    db.Producto.Remove(p);
                    db.SaveChanges();
                    MessageBox.Show("Producto eliminado correctamente");
                }
                else
                {
                    MessageBox.Show("Producto no encontrado");
                }
            }
        }
    }
    }






