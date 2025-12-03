using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Parking
{
    public partial class parking_Inicio : Form
    {
        public parking_Inicio()
        {
            InitializeComponent();
        }

        /*Configuramos los botones para que una vez se pulsen se abran los otros formularios 
         * o en cambio en el de salir, que se cierre el principal
         */
        private void btbTiposVehiculos_Click(object sender, EventArgs e)
        {
            var frm = new Form_Tipo_Vehiculos();
            frm.ShowDialog();
        }

        private void btbVehiculos_Click(object sender, EventArgs e)
        {
            var frm = new Form_Vehiculos();
            frm.ShowDialog();
        }

        private void btbSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
