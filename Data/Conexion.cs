
using LinqToDB;
using LinqToDB.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data
{
    public class Conexion : DataConnection//llamo al using LinqtoDB
    {
        //colocamos la cadena de conexion en base por que hereda de DataConnection
        public Conexion() : base("Carlos_M") { }
     public ITable<Estudiante> _Estudiante { get { return GetTable<Estudiante>(); } }

       
    }
}
