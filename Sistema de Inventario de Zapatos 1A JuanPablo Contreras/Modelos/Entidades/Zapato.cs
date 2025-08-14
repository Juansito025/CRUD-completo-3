using Modelos.Conexion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace Modelos.Entidades
{
    public class Zapato
    {
        private int idzapato;
        private int idCategoria;
        private int nombre;
        private int precio;
        private int imagenURL;
        private DateTime fechaCreacion;

        public int Idzapato { get => idzapato; set => idzapato = value; }
        public int IdCategoria { get => idCategoria; set => idCategoria = value; }
        public int Nombre { get => nombre; set => nombre = value; }
        public int Precio { get => precio; set => precio = value; }
        public int ImagenURL { get => imagenURL; set => imagenURL = value; }
        public DateTime FechaCreacion { get => fechaCreacion; set => fechaCreacion = value; }
        public static DataTable cargarZapatos()
        {
            try
            {
                SqlConnection conexion = ConexionDB.Conectar();
                string cadena = "select * from vistaCategoria;";
                SqlDataAdapter adapter = new SqlDataAdapter(cadena, conexion);
                DataTable tablavirtual = new DataTable();

                data.Fill(tablavirtual);
                return tablavirtual;


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos" + ex);
                return null;





            }



        }
        //metodo de insertar datosssss
        public bool insertarZapatos() {

            try
            {
                SqlConnection conexion = ConexionDB.Conectar();
                string ConsultaQueryIsert = "INSERT INTO Zapatos (CategoriaId, Nombre, Precio, ImagenURL,FechaCreacion) values  (@CategoriaId, @Nombre, @Precio, @ImagenURL, @FechaCreacion);";
                SqlCommand insertar = new SqlCommand(ConsultaQueryIsert,conexion);
                //vamos a insertar o sustituir los @nombre con los datos que se obtienen de los text
                insertar.Parameters.AddWithValue("@CategoriaId", idCategoria);
                insertar.Parameters.AddWithValue("@Nombre", nombre);
                insertar.Parameters.AddWithValue("@Precio",precio);
                insertar.Parameters.AddWithValue("@ImagenURL", imagenURL);
                insertar.Parameters.AddWithValue("@FechaCreacion", fechaCreacion);
                return true;




            }
            catch (Exception ex)

            {
                MessageBox.Show("Verifica si la consulta de insertar es correcta" + ex, "Error al insertar datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            
            
            
            
            }
        
        
        
        
        
        }
    }
}