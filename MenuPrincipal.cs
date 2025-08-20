using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace WindowsFormsApp2
{
    public partial class MenuPrincipal : Form
    {
        public MenuPrincipal()
        {
            InitializeComponent();
        }

        private void MenuPrincipal_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int cantidad = Convert.ToInt16(Interaction.InputBox("Ingrese la cantidad: "));
            dataGridView1.Rows.Add(cantidad, "Pizza estilo Margarita", 15, cantidad * 15);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int cantidad = Convert.ToInt16(Interaction.InputBox("Ingrese la cantidad: "));
            dataGridView1.Rows.Add(cantidad, "Hamburguesa doble con queso", 15, cantidad * 15);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int cantidad = Convert.ToInt16(Interaction.InputBox("Ingrese la cantidad: "));
            dataGridView1.Rows.Add(cantidad, "Burrito de Res o Pollo", 10, cantidad * 10);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int cantidad = Convert.ToInt16(Interaction.InputBox("Ingrese la cantidad: "));
            dataGridView1.Rows.Add(cantidad, "Pollo frito", 15, cantidad * 15);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            int cantidad = Convert.ToInt16(Interaction.InputBox("Ingrese la cantidad: "));
            dataGridView1.Rows.Add(cantidad, "Aguas", 5, cantidad * 5);
        }

        private void btnFactura_Click(object sender, EventArgs e)
        {

        }

        private void btnTotal_Click(object sender, EventArgs e)
        {
            int suma = 0;
            foreach (DataGridViewRow fila in dataGridView1.Rows)
            {
                suma += (int)fila.Cells[3].Value;
            }
            txtTotal.Text = suma.ToString();
        }

        private void btnNuevaOrden_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
        }
    }
}
