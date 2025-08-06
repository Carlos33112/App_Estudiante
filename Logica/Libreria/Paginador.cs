using System;
using System.Collections.Generic;
using System.Linq;

using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Logica.Libreria
{
    public  class Paginador<T>
    {
        private List<T> _datalista;
        private Label _label; 
        //cuantos registros visualizamos por pagina, cantidadpaginas, en que pagina estamos
        private static int maxReg, _reg_por_pagina, pagecount, numPagi = 1;

        public Paginador(List<T> datalista, Label label,int reg_por_pagina)
        {
            _datalista = datalista;
            _label = label;
            _reg_por_pagina = reg_por_pagina;
            CargarDatos();
        }
        private void CargarDatos()
        {
            numPagi = 1;
            maxReg = _datalista.Count;
            pagecount = (maxReg / _reg_por_pagina);
            //Ajustar el numero de pagina
            if ((maxReg % _reg_por_pagina) > 0) 
            {
                pagecount +=1;
            }
            _label.Text = $"Paginas 1/ {pagecount}";// cantidad de paginas a navegar
        }
        public int primero()
        {
            numPagi = 1;
            _label.Text = $"Paginas {numPagi} / {pagecount}";
            return numPagi;
        }
        public int anterior()
        {
            if (numPagi > 1)
            {
                numPagi -= 1; // decrementa en 1 el numero de paginas
                _label.Text = $"Paginas {numPagi} / {pagecount}";//mostramos info lbl
            }
            return numPagi;

        }
        public int siguiente()
        {
            if (numPagi == pagecount)// si se cumple es por que estamos  ultima pagina
                numPagi -= 1;
            if (numPagi < pagecount)
            {
                numPagi += 1;// se aumenta 1 osea pasa a la siguiente
                _label.Text = $"Paginas {numPagi} / {pagecount}";//mostramos info lbl
            }return numPagi;
            
            
        }
        public int ultimo()
        {
            numPagi = pagecount;
            _label.Text = $"Paginas {numPagi} / {pagecount}";//mostramos info lbl
            return numPagi;
        }
    }
}
