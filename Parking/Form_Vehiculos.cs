using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Parking
{
    public partial class Form_Vehiculos : Form
    {
        ParkingEntities1 db = new ParkingEntities1 ();
        public Form_Vehiculos()
        {
            InitializeComponent();
            ObtenerDatos();
            RefrescarComboBox();
        }

        private void dgvVehiculos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void tbMatriculaFiltrar_TextChanged(object sender, EventArgs e)
        {

        }


        private void tbMatriculaIntroducir_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbMarca_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbModelo_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbTipoVehiculo_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void btbFiltrar_Click(object sender, EventArgs e)
        {
            FiltrarMatricula();
            
        }

        private void btbQuitarFiltro_Click(object sender, EventArgs e)
        {
            ObtenerDatos();
        }

        private void btbAgregar_Click(object sender, EventArgs e)
        {
            AgregarDatos();
        }

        private void btbEditar_Click(object sender, EventArgs e)
        {
            EditarDatos();
        }

        private void btbEliminar_Click(object sender, EventArgs e)
        {
            EliminarDatos();
        }

        private void ObtenerDatos()
        {
            var categoria = db.Vehiculos.ToList();
            dgvVehiculos.DataSource = categoria;

        }

        private void RefrescarComboBox()
        {
            cmbTipoVehiculo.DataSource = db.TiposVehiculo.ToList();
            cmbTipoVehiculo.DisplayMember = "Nombre";       
            cmbTipoVehiculo.ValueMember = "Id";
        }

        private void AgregarDatos()
        {
            using (var db = new ParkingEntities1())
            {
                if (string.IsNullOrEmpty(tbMatriculaIntroducir.Text))
                {
                    MessageBox.Show("Debes introducir si o si una matrícula.");
                }

                if (string.IsNullOrEmpty(tbModelo.Text) || string.IsNullOrEmpty(tbMarca.Text))
                {
                    MessageBox.Show("Debes introducir los datos Modelo/Marca");
                }

                if (db.Vehiculos.Any(tv => tv.Matricula == tbMatriculaIntroducir.Text))
                {
                    MessageBox.Show("Ya existe una matrícula con esos datos.");
                    return;
                }
                var nuevo = new Vehiculos
                {
                    Matricula = tbMatriculaIntroducir.Text,
                    Marca = tbMarca.Text,
                    Modelo = tbModelo.Text,
                    TipoVehiculoId = (int)cmbTipoVehiculo.SelectedValue,
                    
                };

                db.Vehiculos.Add(nuevo);
                db.SaveChanges();
                MessageBox.Show("Se ha añadido correctamente!");

                tbMatriculaIntroducir.Clear();
                tbMarca.Clear();
                tbModelo.Clear();

                ObtenerDatos();
            }
        }

        private void EliminarDatos()
        {
            using (var db = new ParkingEntities1())
            {
                try
                {
                    var Vehiculo = db.Vehiculos.Find(dgvVehiculos.CurrentRow.Cells[0].Value);
                    db.Vehiculos.Remove(Vehiculo);
                    MessageBox.Show("Se ha eliminado correctamente el tipo de vehículo!");
                    db.SaveChanges();
                    ObtenerDatos();
                }
                catch
                {
                    MessageBox.Show("No se ha podido eliminar el tipo de vehículo.");
                }

                tbMarca.Clear();
                tbMatriculaIntroducir.Clear();
                tbModelo.Clear();
                ObtenerDatos();
            }
        }

        private void EditarDatos()
        {
            using (var db = new ParkingEntities1())
            {
                if (string.IsNullOrEmpty(tbMatriculaIntroducir.Text))
                {
                    MessageBox.Show("Debes introducir si o si una matrícula.");
                }

                if (string.IsNullOrEmpty(tbModelo.Text) || string.IsNullOrEmpty(tbMarca.Text))
                {
                    MessageBox.Show("Debes introducir los datos Modelo/Marca");
                }
                var editar = db.Vehiculos.Find(dgvVehiculos.CurrentRow.Cells[0].Value);
                editar.Modelo = tbModelo.Text;
                editar.Marca = tbMarca.Text;
                editar.Matricula = tbMatriculaIntroducir.Text;
                editar.TipoVehiculoId = (int)cmbTipoVehiculo.SelectedValue;

                db.SaveChanges();
                ObtenerDatos();
            }

            tbMatriculaIntroducir.Clear();
            tbModelo.Clear();
            tbMarca.Clear();
            ObtenerDatos();
        }

        private void FiltrarMatricula()
        {
            var db = new ParkingEntities1();
            
            var filtrar = db.Vehiculos.Where(m => m.Matricula.Contains(tbMatriculaFiltrar.Text)).ToList();
            dgvVehiculos.DataSource = filtrar;

            tbMatriculaFiltrar.Clear();

            

        }

        private void dgvVehiculos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow fila = dgvVehiculos.Rows[e.RowIndex];

            tbMatriculaIntroducir.Text = fila.Cells[1].Value.ToString();
            tbMarca.Text = fila.Cells[2].Value.ToString();
            tbModelo.Text = fila.Cells[3].Value.ToString();

            int tipoVehiculoId = (int)fila.Cells[4].Value;
            cmbTipoVehiculo.SelectedValue = tipoVehiculoId;
        }

        
    }
}
