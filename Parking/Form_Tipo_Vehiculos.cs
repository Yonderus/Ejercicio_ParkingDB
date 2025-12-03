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
            using (var db = new ParkingEntities1())
            {
                //Obtenemos los datos mediante hacer un ToList y se lo asignamos al DGV
                var categoria = db.TiposVehiculo.ToList();
                dgvTipoVehiculos.DataSource = categoria;

                //Aquí hacemos que la columna Vehiculos no sea visible
                var col = dgvTipoVehiculos.Columns["Vehiculos"].Visible = false;
            }
          
            
        }

        private void AgregarDatos()
        {
            decimal tarifaHoras;

            /*
             Dentro del agregarDatos hacemos unas comprobaciones para los campos vacíos y hacemos otra para que no se pueda introducir
             un tipo de vehículo que ya existe, este lo hacemos con un Any, y le decimos que si hay cualquier matricula dentro de Vehiculos
             que sea igual a la que está en el textBox, que salte un mensaje.
             */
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
                /*
                 Para la primera comprobación lo que hacemos es asignar el id del tipo del vehiculo en una variable
                 Luego en la comprobación hacemos que si hay algún vehículo que el ID es igual al de la variable que salte el mensaje
                 
                 */
                int TipoId = (int)dgvTipoVehiculos.CurrentRow.Cells[0].Value;

                if (db.Vehiculos.Any(i => i.TipoVehiculoId == TipoId))
                {
                    MessageBox.Show("No puedes eliminar un tipo de vehiculo, si este tiene datos.");
                } else {
                    /*
                     Hacemos un tryCatch por si hay algún problema borrando los datos.
             
                     Le asignamos a la variable Vehiculo el valor del id de la linea seleccionada
                     Hacemos el remove y hacemos el mensaje de confirmación.
                     */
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
                /*
                 Hacemos unas comprobaciones para que no se dejen campos vacíos
                 */
                if (!decimal.TryParse(textBox2.Text, out tarifaHoras))
                {
                    MessageBox.Show("Debes introducir un número decimal.");
                }
                /*
                Le asignamos a la variable editar el valor del Id de la fila seleccionada y luego hacemos los cambios de los campos de la variable
                */
                var editar = db.TiposVehiculo.Find(dgvTipoVehiculos.CurrentRow.Cells[0].Value);
                editar.Nombre = txbNombre.Text;
                editar.TarifaHora = tarifaHoras;

                db.SaveChanges();
                MessageBox.Show("Se ha editado correctamente!");
                ObtenerDatos();
            }
            txbNombre.Clear();
            textBox2.Clear();
            
        }

        private void dgvTipoVehiculos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            /*
             Hacemos un try catch para que no se puedan seleccionar columnas, que sean solo filas.

             Lo que hacemos es que seleccionamos el índice de la linea seleccionada y en base a los datos que hay
             en esa línea lo asignamos por cada indice al textBox
             */
            try
            {
                DataGridViewRow fila = dgvTipoVehiculos.Rows[e.RowIndex];

                txbNombre.Text = fila.Cells[1].Value.ToString();
                textBox2.Text = fila.Cells[2].Value.ToString();
            } catch {
                MessageBox.Show("Debes seleccionar una linea, no una columna.");
            }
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
