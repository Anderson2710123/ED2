using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace listasimple
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        Lista l=new Lista();

        private void btninsertar_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            l.insertar(int.Parse(textBox1.Text));
            l.Mostrar(listBox1);
            textBox1.Clear();
        }
    }
}
