using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient; //Importamos la libreria para trabajar con SQL Server (7)

namespace Sistema.Datos
{
    //Cambiamos el modificador de acceso a public para que pueda ser accedido desde otras capas (1)
    public class Conexion
    {
        private string Base; //Nombre de la base de datos (2)
        private string Servidor; //Nombre del servidor
        private static Conexion Con = null; //Declaramos un objeto que instancia la clase Conexion (3) 

        private Conexion() //Constructor privado para evitar que se pueda instanciar la clase desde fuera (4)
        {
            //Asignamos los valores a las variables de instancia (5)
            this.Base = "dbsistema";
            Servidor = "DESKTOP-AC26UFB";
        }
        //Metodo publico SQL para obtener la instancia de la clase Conexion (6)
        public SqlConnection CrearConexion() //Metodo que crea y devuelve una conexion a la base de datos (6)
        {
            //Declaramos la variable de tipo SqlConnection (8)
            SqlConnection Cadena = new SqlConnection();
            //Todo lo vamos a hacer dentro de un bloque try-catch (9)
            try
            {
                //Asignamos la cadena de conexion a la variable Cadena (12)
                //Revisamos la documentacion de SqlConnection para ver como se construye la cadena de conexion (13)
                // 'https://www.connectionstrings.com/sql-server/'
                Cadena.ConnectionString = $"Server={this.Servidor};Database={this.Base};Integrated Security=SSPI;"; //Usamos la seguridad integrada de Windows (13)
            }
            catch (Exception ex) // Si hay alguna excepcion la capturamos  el el objeto ex (10)
            {
                Cadena = null; //Si hay una excepcion, la cadena de conexion sera nula (15)
                throw ex; //Volvemos a lanzar la excepcion (11)

            }
            return Cadena; //Devolvemos la cadena de conexion (16)

            //Recoredeos que nuestro constructor es privado, asi que la unica manera de generar una instancia es creando
            //una instancia de esta misma clase y almacenando la instancia en un objeto Con que es de tipo conexion (17) --- >(3)
            //La unica forma de obtener una conexion es a traves del metodo GetInstancia (18)
        } 
        public static Conexion GetInstancia() //Metodo estatico para obtener la instancia de la clase Conexion (19)
        {
            if (Con == null) //Si el objeto Con es nulo, significa que no se ha creado una instancia de la clase Conexion (20)
            {
                Con = new Conexion(); //Creamos una nueva instancia de la clase Conexion y la asignamos al objeto Con (21)
            }
            return Con; //Devolvemos el objeto Con que contiene la instancia de la clase Conexion (22)
        }
    }
}
