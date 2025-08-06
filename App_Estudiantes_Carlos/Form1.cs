using Logica;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace App_Estudiantes_Carlos
{
    public partial class Form1 : Form 
    {
        //Creamos un objeto para instanciar la clase
        private Estudiantes estudiante;
      //  private Librerias libreria; //usamos los metodos de libreria
        public Form1()
        {
            InitializeComponent();
            
           // libreria = new Librerias(); //Inicializamos para usar libreria
            //Obtiene una coleccion de objetos de la clase textbox
            var listtextbox = new List<TextBox>();
            //lista de objetos textbox
            listtextbox.Add(txtCedula);
            listtextbox.Add(txtNombre);
            listtextbox.Add(txtApellido);
            listtextbox.Add(txtEmail);
            //Obtiene una coleccion de objetos de la clase label
            var listlabel = new List<Label>();
            listlabel.Add(lblCedula);
            listlabel.Add(lblNombre);
            listlabel.Add(lblApellido);
            listlabel.Add(lblEmail);
            listlabel.Add(lblPagina);

            //Arreglo para la picturebox que se pasa al constructor
            Object[] objetos = { pictureBoxImagen,
                Properties.Resources.Screenshot_2024_01_27_150017,
                dataGridView2,
            numericUpDown1};
            // Creamos contructor en la clase estudiante
    estudiante = new Estudiantes(listtextbox,listlabel,objetos);//pasamos tetxbox a la clase estudiante
        
        }


        private void pictureBoxImagen_Click(object sender, EventArgs e)
        {
            // Al dar clic se abre la ventana para escoger la imegen
            estudiante.uploadimage.CargarImagen(pictureBoxImagen);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void txtCedula_TextChanged(object sender, EventArgs e)
        {
            if (txtCedula.Text.Equals(""))
            {
                lblCedula.ForeColor = Color.LightSlateGray;
            }
            else
            {
                lblCedula.ForeColor = Color.Green;
                lblCedula.Text = "Cedula";
            }
        }

        private void txtCedula_KeyPress(object sender, KeyPressEventArgs e)
        {
            estudiante.textBoxEvent.numberKeyPress(e);

        }

        private void txtNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            estudiante.textBoxEvent.textKeyPress(e);
        }

        private void txtApellido_TextChanged(object sender, EventArgs e)
        {
            if (txtApellido.Text.Equals(""))
            {
                lblApellido.ForeColor = Color.LightSlateGray;
            }
            else
            {
                lblApellido.ForeColor = Color.Green;
                lblApellido.Text = "Apellido";
            }
        }

        private void txtApellido_KeyPress(object sender, KeyPressEventArgs e)
        {
            estudiante.textBoxEvent.textKeyPress(e);
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {
            if (txtEmail.Text.Equals(""))
            {
                lblEmail.ForeColor = Color.LightSlateGray;
            }
            else
            {
                lblEmail.ForeColor = Color.Green;
                lblEmail.Text = "Email";
            }
        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {
            if (txtNombre.Text.Equals(""))
            {
                lblNombre.ForeColor = Color.LightSlateGray;
            }
            else
            {
                lblNombre.ForeColor = Color.Green;
                lblNombre.Text = "Nombre";
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            estudiante.Registrar();

           
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {

            estudiante.Restablecer();
        }

        private void txtbuscar_TextChanged(object sender, EventArgs e)
        {
            estudiante.buscarEstudiante(txtbuscar.Text);
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void btnAtras1_Click(object sender, EventArgs e)
        {
            estudiante.Paginador("Primero");
        }

        private void btnAtras_Click(object sender, EventArgs e)
        {
            estudiante.Paginador("Anterios");

        }

        private void btnAdelante_Click(object sender, EventArgs e)
        {
            estudiante.Paginador("Siguiente");

        }

        private void btnAdelante1_Click(object sender, EventArgs e)
        {
            estudiante.Paginador("Ultima");

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            estudiante.Registro_Pagina();
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //Evento para actualiza datos
            if (dataGridView2.Rows.Count != 0)//para saber si hay registros
            estudiante.GetEstudiante();
           

        }
        //Evento cuando se usa la tecla hacia arriba o abajo
        private void dataGridView2_KeyUp(object sender, KeyEventArgs e)
        {
            //Evento para actualiza datos
            if (dataGridView2.Rows.Count != 0)//para saber si hay registros
                estudiante.GetEstudiante();

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            estudiante.Eliminar();
        }
    }
}
