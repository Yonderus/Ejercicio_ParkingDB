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
            using (var db = new ParkingEntities1())
            {
                //Obtenemos los datos mediante hacer un ToList y se lo asignamos al DGV
                var categoria = db.Vehiculos.ToList();
                dgvVehiculos.DataSource = categoria;

                //Aquí hacemos que la columna TiposVehiculo no sea visible
                var col = dgvVehiculos.Columns["TiposVehiculo"].Visible = false;
            } 
        }

        private void RefrescarComboBox()
        {
            /*
             * Para que nos salgan los datos de los tipo de vehiculos hacemos un ToList dentro del comboBox y luego 
             * el displayMember indica el nombre del tipo de vehiculos junto con el ValueMember que indica su ID
             */
            cmbTipoVehiculo.DataSource = db.TiposVehiculo.ToList();
            cmbTipoVehiculo.DisplayMember = "Nombre";       
            cmbTipoVehiculo.ValueMember = "Id";
        }

        private void AgregarDatos()
        {

            /*
             Dentro del agregarDatos hacemos unas comprobaciones para los campos vacíos y hacemos otra para que no se pueda introducir
             una matrícula que ya existe, este lo hacemos con un Any, y le decimos que si hay cualquier matricula dentro de Vehiculos
             que sea igual a la que está en el textBox, que salte un mensaje.
             */
            using (var db = new ParkingEntities1())
            {
                
                    if (string.IsNullOrEmpty(tbMatriculaIntroducir.Text))
                    {
                        MessageBox.Show("Debes introducir si o si una matrícula.");
                        return;
                    }

                    if (string.IsNullOrEmpty(tbModelo.Text) || string.IsNullOrEmpty(tbMarca.Text))
                    {
                        MessageBox.Show("Debes introducir los datos Modelo/Marca");
                        return;
                    }

                    if (db.Vehiculos.Any(tv => tv.Matricula == tbMatriculaIntroducir.Text))
                    {
                        MessageBox.Show("Ya existe una matrícula con esos datos.");
                        return;
                    }
                    //Aquí simplemente le indicamos cada campo de la tabla a lo que corresponde para luego poder agregarlo correctamente
                    var nuevo = new Vehiculos
                    {
                        Matricula = tbMatriculaIntroducir.Text,
                        Marca = tbMarca.Text,
                        Modelo = tbModelo.Text,
                        TipoVehiculoId = (int)cmbTipoVehiculo.SelectedValue,

                    };
                    //Lo agregamos, guardamos los cambios, y ponemos un mensaje de confirmación, luego borramos los datos de los textBox y refrescamos la tabla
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
            /*
             Hacemos un tryCatch por si hay algún problema borrando los datos.
             
             Le asignamos a la variable Vehiculo el valor del id de la linea seleccionada
             Hacemos el remove y hacemos el mensaje de confirmación.
             */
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
                /*
                 Hacemos unas comprobaciones para que no se dejen campos vacíos
                 */
                if (string.IsNullOrEmpty(tbMatriculaIntroducir.Text))
                {
                    MessageBox.Show("Debes introducir si o si una matrícula.");
                    return;
                }

                if (string.IsNullOrEmpty(tbModelo.Text) || string.IsNullOrEmpty(tbMarca.Text))
                {
                    MessageBox.Show("Debes introducir los datos Modelo/Marca");
                    return;
                }
                /*
                 Le asignamos a la variable editar el valor del Id de la fila seleccionada y luego hacemos los cambios de los campos de la variable
                 */
                var editar = db.Vehiculos.Find(dgvVehiculos.CurrentRow.Cells[0].Value);
                editar.Modelo = tbModelo.Text;
                editar.Marca = tbMarca.Text;
                editar.Matricula = tbMatriculaIntroducir.Text;
                editar.TipoVehiculoId = (int)cmbTipoVehiculo.SelectedValue;

                db.SaveChanges();
                MessageBox.Show("Se ha editado correctamente!");
                ObtenerDatos();
            }

            tbMatriculaIntroducir.Clear();
            tbModelo.Clear();
            tbMarca.Clear();
            ObtenerDatos();
        }

        private void FiltrarMatricula()
        {

            /*
             Para filtrar hacemos una consulta en la que si hay alguna matrícula que contiene algo de lo que hay escrito el textBox que lo liste.
             */
            var db = new ParkingEntities1();
            
            var filtrar = db.Vehiculos.Where(m => m.Matricula.Contains(tbMatriculaFiltrar.Text)).ToList();
            dgvVehiculos.DataSource = filtrar;
            MessageBox.Show("Se ha filtrado correctamente!");
            tbMatriculaFiltrar.Clear();

            

        }

        private void dgvVehiculos_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            /*
             Hacemos un try catch para que no se puedan seleccionar columnas, que sean solo filas.

             Lo que hacemos es que seleccionamos el índice de la linea seleccionada y en base a los datos que hay
             en esa línea lo asignamos por cada indice al textBox
             */
            try { 
            DataGridViewRow fila = dgvVehiculos.Rows[e.RowIndex];

            tbMatriculaIntroducir.Text = fila.Cells[1].Value.ToString();
            tbMarca.Text = fila.Cells[2].Value.ToString();
            tbModelo.Text = fila.Cells[3].Value.ToString();

            int tipoVehiculoId = (int)fila.Cells[4].Value;
            cmbTipoVehiculo.SelectedValue = tipoVehiculoId;
            } catch {
                MessageBox.Show("Debes seleccionr una linea, no una columna.");
            }
        }

        private void tsmiAgregar_Click(object sender, EventArgs e)
        {
            AgregarDatos();
        }

        private void tsmiEditar_Click(object sender, EventArgs e)
        {
            EditarDatos();
        }

        private void tsmiEliminar_Click(object sender, EventArgs e)
        {
            EliminarDatos();
        }

        private void tsmiFiltrar_Click(object sender, EventArgs e)
        {
            FiltrarMatricula();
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

        private void tlsbFiltrar_Click(object sender, EventArgs e)
        {
            FiltrarMatricula();
        }
    }
}
