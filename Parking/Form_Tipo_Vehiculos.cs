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
    public partial class Form_Tipo_Vehiculos : Form
    {
       ParkingEntities1 db = new ParkingEntities1();
        public Form_Tipo_Vehiculos()
        {
            InitializeComponent();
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

        private void txbNombre_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvTipoVehiculos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void ObtenerDatos()
        {
            var categoria = db.TiposVehiculo.ToList();
            dgvTipoVehiculos.DataSource = categoria;
            
        }

        private void AgregarDatos()
        {
            decimal tarifaHoras;

            if (!decimal.TryParse(textBox2.Text, out tarifaHoras))
            {
                MessageBox.Show("Debes introducir un número decimal.");
            }

            using (var db = new ParkingEntities1())
            {
                var nuevo = new TiposVehiculo
                {
                    Nombre = txbNombre.Text,
                    TarifaHora = tarifaHoras,
                };

                if (db.TiposVehiculo.Any(tv => tv.Nombre == txbNombre.Text))
                {
                    MessageBox.Show("Ya existe un tipo de vehículo con ese nombre.");
                    return;
                }

                db.TiposVehiculo.Add(nuevo);
                db.SaveChanges();
                MessageBox.Show("Se ha añadido correctamente!");

                textBox2.Clear();
                txbNombre.Clear();

                ObtenerDatos();
            }
        }

        private void EliminarDatos()
        {
            using (var db = new ParkingEntities1())
            {

                int TipoId = (int)dgvTipoVehiculos.CurrentRow.Cells[0].Value;

                if (db.Vehiculos.Any(i => i.TipoVehiculoId == TipoId))
                {
                    MessageBox.Show("No puedes eliminar un tipo de vehiculo, si este tiene datos.");
                } else { 

                    try
                    {
                        var tipoVehiculo = db.TiposVehiculo.Find(dgvTipoVehiculos.CurrentRow.Cells[0].Value);
                        db.TiposVehiculo.Remove(tipoVehiculo);
                        MessageBox.Show("Se ha eliminado correctamente el tipo de vehículo!");
                        db.SaveChanges();
                        ObtenerDatos();
                    }
                    catch
                    {
                        MessageBox.Show("No se ha podido eliminar el tipo de vehículo.");
                    }

                }

                txbNombre.Clear();
                textBox2.Clear();
                ObtenerDatos();
            }
        }

        private void EditarDatos()
        {
            using (var db = new ParkingEntities1())
            {
                decimal tarifaHoras;

                if (!decimal.TryParse(textBox2.Text, out tarifaHoras))
                {
                    MessageBox.Show("Debes introducir un número decimal.");
                }

                if (db.TiposVehiculo.Any(tv => tv.Nombre == txbNombre.Text))
                {
                    MessageBox.Show("Ya existe un tipo de vehículo con ese nombre.");
                    return;
                }

                var editar = db.TiposVehiculo.Find(dgvTipoVehiculos.CurrentRow.Cells[0].Value);
                editar.Nombre = txbNombre.Text;
                editar.TarifaHora = tarifaHoras;

                db.SaveChanges();
                ObtenerDatos();
            }
            txbNombre.Clear();
            textBox2.Clear();
            
        }

        private void dgvTipoVehiculos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow fila = dgvTipoVehiculos.Rows[e.RowIndex];

            txbNombre.Text = fila.Cells[1].Value.ToString();
            textBox2.Text = fila.Cells[2].Value.ToString();
        }

        private void tlsbAgregar_Click(object sender, EventArgs e)
        {
            AgregarDatos();
        }

        private void tlsbEditar_Click(object sender, EventArgs e)
        {
            EditarDatos();
        }

        private void tlsbEliminar_Click(object sender, EventArgs e)
        {
            EliminarDatos();
        }

        private void agregarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AgregarDatos();
        }

        private void editarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EditarDatos();
        }

        private void eliminarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EliminarDatos();
        }
    }
}
