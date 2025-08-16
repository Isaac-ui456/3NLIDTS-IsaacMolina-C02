using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3NLIDTS_IsaacMolina_C02
{
    public partial class Form1 : Form
    {
        private Random random = new Random();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnPoema_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text;

            string[] poemas = {
                $" Hola {nombre},\nHoy tu sonrisa es canción,\ncomo un rayo de esperanza\nque ilumina el corazón.",
                $" Buen día {nombre},\nComo la luna en el cielo,\ntu luz brilla suavemente,\nsiempre dejando consuelo.",
                $" {nombre},\nLa vida es un jardín hermoso,\ny tú eres la flor más bella\nque hace al mundo grandioso."
            };

            int index = random.Next(poemas.Length);
            MessageBox.Show(poemas[index], "Un poema para ti");
        }
    }
}
