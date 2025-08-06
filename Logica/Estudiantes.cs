using Data;
using LinqToDB;
using Logica.Libreria;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Logica
{
    public class Estudiantes : Librerias
    {
        //Inicializamos los objetos 
        private List<TextBox> listtextbox;
        private List<Label> listlabel;
        private PictureBox image;
        private Bitmap _imageBitmap;
        private DataGridView _datagrid;
        private NumericUpDown _numericUpDown;
        private Paginador<Estudiante> _paginador;
        private string _accion = "insert";

        // private Librerias libreria; //usamos los metodos de libreria

        //Creamos los paraametros de los textbox y de los label
        public Estudiantes(List<TextBox> listtextbox, List<Label> listlabel, object[] objetos)
        {
            //Inicializamos los objetos que vengan con los parametros
            this.listtextbox = listtextbox;
            this.listlabel = listlabel;
            // libreria = new Librerias();
            image = (PictureBox)objetos[0];
            _imageBitmap = (Bitmap)objetos[1];
            _datagrid = (DataGridView)objetos[2];
            _numericUpDown = (NumericUpDown)objetos[3];//Es la posicion del objeto en la clase form1


            Restablecer();
        }
        public void Registrar() //Validar los campos son obligatorios
        {
            ////posision cero ya que es el primer textbox verificamos si esta vacia ""
            if (listtextbox[0].Text.Equals(""))
            {
                listlabel[0].Text = "Cedula es requerido";
                listlabel[0].ForeColor = Color.Red;
                listtextbox[0].Focus();

            }
            else
            {

                if (listtextbox[1].Text.Equals(""))
                {
                    listlabel[1].Text = "Nombre es requerido";
                    listlabel[1].ForeColor = Color.Red;
                    listtextbox[1].Focus();

                }
                else
                {
                    if (listtextbox[2].Text.Equals(""))
                    {
                        listlabel[2].Text = "Apellido es requerido";
                        listlabel[2].ForeColor = Color.Red;
                        listtextbox[2].Focus();

                    }
                    else
                    {
                        if (listtextbox[3].Text.Equals(""))
                        {
                            listlabel[3].Text = "Email es requerido";
                            listlabel[3].ForeColor = Color.Red;
                            listtextbox[3].Focus();

                        }
                        else
                        {
                            //Le pasamos el email al metodo para ver si es valido
                            //Para verificar si es true o false
                            if (textBoxEvent.comprobarEmail(listtextbox[3].Text))
                            {
                                //verificar si el email ingresado existe
                                var usuario = _Estudiante.Where(e => e.email.Equals(listtextbox[3].Text)).ToList();
                                // siempre con el where se usa el tolist para verificar toda la info
                                if (usuario.Count.Equals(0))
                                {
                                    salvar();
                                }
                                else
                                {
                                    //para actualizar datos
                                    if (usuario[0].Id.Equals(_IdEstudiante))
                                    {
                                        salvar();
                                    }
                                    else
                                    {
                                        listlabel[3].Text = "Email Registrado";
                                        listlabel[3].ForeColor = Color.Red;
                                        listtextbox[3].Focus();
                                    }
                                   
                                }
                            }
                            else
                            {
                                listlabel[3].Text = "Email no valido";
                                listlabel[3].ForeColor = Color.Red;
                                listtextbox[3].Focus();
                            }
                        }
                    }
                }
            }
        }
        private void salvar()
        {
            //libreria linq guarda hasta confirmar los datos
            BeginTransactionAsync(); //insertar con transsacciones
            try
            {
                var imageArray = uploadimage.ImagenaByte(image.Image);
                switch (_accion)
                {
                    case "insert":
                        _Estudiante.Value(e => e.cedula, listtextbox[0].Text)
                             .Value(e => e.nombre, listtextbox[1].Text)
                             .Value(e => e.apellido, listtextbox[2].Text)
                             .Value(e => e.email, listtextbox[3].Text)
                             .Value(e => e.image, imageArray)
                             .Insert();
                        break;
                    case "update":
                        _Estudiante.Where(e => e.Id.Equals(_IdEstudiante))
                             .Set(e => e.cedula, listtextbox[0].Text)
                             .Set(e => e.nombre, listtextbox[1].Text)
                             .Set(e => e.apellido, listtextbox[2].Text)
                             .Set(e => e.email, listtextbox[3].Text)
                             .Set(e => e.image, imageArray)
                             .Update();
                        break;

                }
                //si sirve pero mucho codigo

                //Conexion y entrar a la clase Estudiantes 
                //var db = new Conexion();
                //db.Insert(new Estudiante() {
                //cedula = listtextbox[0].Text,
                //nombre = listtextbox[1].Text,
                //apellido = listtextbox[2].Text,
                //email = listtextbox[3].Text,
                //}); 

              

                CommitTransaction();//para confirmar e insertar
                Restablecer();

            }
            catch (Exception)
            {
                RollbackTransaction();//Reventir la informacion
                                      //throw;
            }

        }
        //DataGridView   // 2 registros por pagina
        private int _reg_por_pagina = 4, _num_pagina = 2;
        public void buscarEstudiante(string campo)
        {
            List<Estudiante> query = new List<Estudiante>();
            int inicio = (_num_pagina - 1) * _reg_por_pagina;
            if (campo.Equals(""))
            {
                query = _Estudiante.ToList();
            }
            else
            {
                // StartsWith metodo que busca concidenciaas
                query = _Estudiante.Where(e => e.cedula.StartsWith(campo) || e.nombre.StartsWith(campo) || e.apellido.StartsWith(campo)).ToList();
            }
            if (0 < query.Count)//de vuelve la cantidad de registros
            {
                //Propiedades de las columnas para obtener los datos
                _datagrid.DataSource = query.Select(e => new
                {
                    // informacion que se va a ver en el grid
                    e.Id,
                    e.cedula,
                    e.nombre,
                    e.apellido,
                    e.email,
                    e.image

                    //Omite registros del grid
                    //Take mantiene el registro de los que quedan
                }).Skip(inicio).Take(_reg_por_pagina).ToList();//Paginador
                _datagrid.Columns[0].Visible = false;//para ocultar el ID columna 1
               // _datagrid.Columns[5].Visible = false;//para ocultar el ID columna 5 imagen


                //Para darle color a las columnas
                _datagrid.Columns[1].DefaultCellStyle.BackColor = Color.WhiteSmoke;
                _datagrid.Columns[3].DefaultCellStyle.BackColor = Color.WhiteSmoke;

            }
            else//para que se muestre la lista
            {
                
                _datagrid.DataSource = query.Select(e => new
                {
                    // informacion que se va a ver en el grid
                    e.cedula,
                    e.nombre,
                    e.apellido,
                    e.email,
                    e.image

                    //Omite registros del grid
                    //Take mantiene el registro de los que quedan
                }).ToList();
            }
           

        }
        //Metodo para actualizar
        private int _IdEstudiante = 0;
        public void GetEstudiante()
        {
            _accion = "update";
            //Obtenemos datos de una fila o columna [0] que es el ID
            _IdEstudiante = Convert.ToInt32(_datagrid.CurrentRow.Cells[0].Value);
            listtextbox[0].Text = Convert.ToString(_datagrid.CurrentRow.Cells[1].Value);
            listtextbox[1].Text = Convert.ToString(_datagrid.CurrentRow.Cells[2].Value);
            listtextbox[2].Text = Convert.ToString(_datagrid.CurrentRow.Cells[3].Value);
            listtextbox[3].Text = Convert.ToString(_datagrid.CurrentRow.Cells[4].Value);
           

            //Ver imagen en el picturebox y no en el grid
            try
            {
                //Pasamos los datos de la columna 5 al arrayImage(picturebox)
                byte[] arrayImage = (byte[])_datagrid.CurrentRow.Cells[5].Value;
                image.Image = uploadimage.Imagen_a_byte(arrayImage);
            }
            catch (Exception)
            {
                // por si ocurre excepcion que muestre la imagen por defaul
                image.Image = _imageBitmap;
            }

        }
        //,etodo para los botones de paginador
        private List<Estudiante> listEstudiante;
        public void Paginador(string metodo)
        {
            switch (metodo)
            {
                case "Primero":
                    _num_pagina = _paginador.primero();
                    break;
                case "Anterios":
                    _num_pagina = _paginador.anterior();
                    break;
                case "Siguiente":
                    _num_pagina = _paginador.siguiente();
                    break;
                case "Ultima":
                    _num_pagina = _paginador.ultimo();
                    break;
            }
            buscarEstudiante( "");
        }
        public void Registro_Pagina()
        {
            _num_pagina = 1;
            _reg_por_pagina = (int)_numericUpDown.Value;
            var lista = _Estudiante.ToList();
            if (0 < lista.Count)//si hay informacion o registros
            {
                _paginador = new Paginador<Estudiante>(listEstudiante, listlabel[4], _reg_por_pagina);
                buscarEstudiante("");
            }
        }
        public void Eliminar()//
        {
            if (_IdEstudiante.Equals(0))//no ha seleccionado ningun dato
            {
                MessageBox.Show("Seleccione un estudiante");
            }
            else
            {
               
                
                if (MessageBox.Show("Esta seguro de eliminar el estudiante? ","Eliminar estudiante",MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    _Estudiante.Where(e => e.Id.Equals(_IdEstudiante)).Delete();
                    Restablecer();
                }
            }
        }

         public void Restablecer()
        {
            image.Image = _imageBitmap;
            _num_pagina = 1;
            _IdEstudiante = 0;
            listlabel[0].Text = "Cedula";
            listlabel[1].Text = "Nombre";
            listlabel[2].Text = "Apellido";
            listlabel[3].Text = "Email";
            listlabel[0].ForeColor = Color.LightSlateGray;
            listlabel[1].ForeColor = Color.LightSlateGray;
            listlabel[2].ForeColor = Color.LightSlateGray;
            listlabel[3].ForeColor = Color.LightSlateGray;
            listtextbox[0].Text = "";
            listtextbox[1].Text = "";
            listtextbox[2].Text = "";
            listtextbox[3].Text = "";
            //listtextbox[4].Text = "";
            listEstudiante = _Estudiante.ToList();
            //le pasamos la coleccion de datos del constructor Paginador 
            //Pasamos la posicion 4 ya que esta en el objeto [4]
            _paginador = new Paginador<Estudiante>(listEstudiante, listlabel[4], _reg_por_pagina);
            buscarEstudiante("");


        }
    }
}

