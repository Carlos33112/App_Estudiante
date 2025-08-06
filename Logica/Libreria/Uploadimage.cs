using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Logica.Libreria
{
    public class Uploadimage
    {
        //Creamos un objeto para la imagen
        private OpenFileDialog fd = new OpenFileDialog();

        // Creamos un metodo Cargar foto
        public void CargarImagen(PictureBox pictureBox)
        {
            //Establecer la propiedad de waitOnload a true significa que la 
            // Imagen carga de forma sincronica
            pictureBox.WaitOnLoad = true;
            fd.Filter = "Imagenes|*.jpg;*.gif;*.png;*.bmp";// filtra las extenciones
            fd.ShowDialog();
            if (fd.FileName != string.Empty)
            {
                pictureBox.ImageLocation = fd.FileName; //localizacion de la imagen
            }
        }
        //Pasar la imagen a Byte
        public byte[] ImagenaByte(Image img)
        {
            var convertir = new ImageConverter();
            return (byte[])convertir.ConvertTo(img, typeof(byte[]));
        }

        public Image Imagen_a_byte(byte[] byteArrayIn)
        {
            MemoryStream ms = new MemoryStream(byteArrayIn);
            Image returnImage = Image.FromStream(ms);
            return returnImage;
        }

    }
}
