using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EXAMENNN
{
    public partial class Form2 : Form
    {
        private string promedio;

        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            byte nota1 = byte.Parse(Textnota1.Text); 
            byte nota2 = byte.Parse(Textnota2.Text); 
            byte nota3 = byte.Parse(Textnota3.Text); 
            byte nota4 = byte.Parse(Textnota4.Text); 
            float promedio = (nota1 + nota2 + nota3 + nota4) / 3); 
MessageBox.Show("El resultado es " + promedio);
        
        }
    }
}
