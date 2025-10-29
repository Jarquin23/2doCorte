using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2doCorte
{
    public partial class Form1 : Form
    {
        Queue<string> impresion = new Queue<string>();

        public Form1()
        {
            InitializeComponent();
            timer1.Interval = 3000;
            timer1.Tick += timer1_Tick;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (impresion.Count > 0)
            {
                impresion.Dequeue();
                timer1.Stop();
                timer1.Interval = 1000;
                timer1.Start();
                lblCola.Text = Mostrar();
            }
            else
                timer1.Stop();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string trabajo = tbTrabajo.Text;
            impresion.Enqueue(trabajo);
            lblCola.Text = Mostrar();
            tbTrabajo.Clear();
            tbTrabajo.Focus();
        }
        private void btnImprimir_Click(object sender, EventArgs e)
        {
            if (impresion.Count == 0)
            {
                MessageBox.Show("No hay elementos en la cola");
                return;
            }
        }
        private string Mostrar()
        {
            string msn = "";
            if (impresion.Count == 0)
            {
                btnImprimir.Enabled = false;
                btnPeek.Enabled = false;
                MessageBox.Show("No hay elementos.");
                return "";
            }
            btnPeek.Enabled = true;
            btnImprimir.Enabled = true;
            foreach (String trabajo in impresion)
            {
                msn += " " + trabajo + " | ";
            }
            return msn;
        }
        private void Sacar()
        {
            impresion.Dequeue();
            lblCola.Text = Mostrar();
        }

        private void btnPeek_Click(object sender, EventArgs e)
        {
            MessageBox.Show(impresion.Peek());
        }
    }
}
