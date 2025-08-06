using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Logica.Libreria
{
    public class TextBoxEvent
    {
        public void textKeyPress(KeyPressEventArgs e)//Metodos para validar texto
        { 
            //Condicion que nos permite ingresar datos de tipo tetxo
            if (char.IsLetter(e.KeyChar)) { e.Handled = false; }
            //Condicion que nos permite no dar salto de linea cuando se oprime enter
            else if (e.KeyChar == Convert.ToChar(Keys.Enter)) { e.Handled = true; }
            //Condicion que nos permite utilizar la tecla de backspace
            else if (char.IsControl(e.KeyChar)) { e.Handled = false; }
            //Condicion que nos permite utilizar la tecla de espacio
            else if (char.IsSeparator(e.KeyChar)) { e.Handled |= false; }    
            
            else { e.Handled = true; }
           
          
        }
        public void numberKeyPress(KeyPressEventArgs e)// Metodo paraa validar numeros
        {
            //Condicion que nos permite ingresar datos de tipo numerico "Digit"
            if (char.IsDigit(e.KeyChar)) { e.Handled = false; }
            //Condicion que nos permite no dar salto de linea cuando se oprime enter
            else if (e.KeyChar == Convert.ToChar(Keys.Enter)) { e.Handled = true; }
            //Condicion que nos permite ingresar datos de tipo tetxo
            else if (char.IsLetter(e.KeyChar)) { e.Handled = true; }
            //Condicion que nos permite utilizar la tecla de backspace
            else if (char.IsControl(e.KeyChar)) { e.Handled = false; }
            //Condicion que nos permite utilizar la tecla de espacio
            else if (char.IsSeparator(e.KeyChar)) { e.Handled |= false; }

            else { e.Handled = true; }


        }
        //Verificar si el email es valido
        public bool comprobarEmail(string email)
        {
            //Usar using para verificar email
            return new EmailAddressAttribute().IsValid(email);
        }

    }
}
