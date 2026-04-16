using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Capa_Controlador_Seguridad;
using Capa_Vista_Mant_UDM;

namespace Capa_Vista_MDI
{
    public partial class Frm_MDI : Form
    {
        public Frm_MDI()
        {
            InitializeComponent();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Registrar en bitácora
            //ctrlBitacora.RegistrarCierreSesion(Cls_Usuario_Conectado.iIdUsuario);

            this.Hide();
            Frm_Login formLogin = new Frm_Login();
            formLogin.ShowDialog();
            this.Close();
        }

        private void dLLUnidadDeMedidaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_UDM m = new Frm_UDM();
            m.Show();
        }
    }
}
