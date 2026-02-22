using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


using System.Data.SqlClient;
using System.Data;
using System.Web.UI.WebControls.WebParts;


namespace WebApplication1.Models
{
    public class Prueba
    {
        #region Atributos
        private string connectionString = @"Data Source=Notebook;Initial Catalog=Prueba1;Integrated Security=True";
       

     


        #endregion



        //Propiedades (son los mismo campos de sql)
        #region Propiedades
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public int Calificacion { get; set; }
        #endregion


        public DataTable ListarTdos()
        {
            string sqlSentencia = "select * from persona";

            SqlConnection sqlCnn = new SqlConnection();
            sqlCnn.ConnectionString = connectionString;

            SqlCommand sqlCom = new SqlCommand(sqlSentencia, sqlCnn);

            SqlDataAdapter DA = new SqlDataAdapter();
            DA.SelectCommand = sqlCom;

            DataSet ds = new DataSet();

            sqlCnn.Open();

            DA.Fill(ds);

            sqlCnn.Close();

            return ds.Tables[0];
        }
        public DataTable ListarporID()
        {

            //consulta o sentencia
            string sqlSentencia = "select * from Persona WHERE Id = " + Id;
            //creo un objeto de connecion o cadea de coneccion
            SqlConnection sqlCnn = new SqlConnection();
            sqlCnn.ConnectionString = connectionString;
            //permite ejecutar sentencia.. paso sentencia (comandoSQL) y el objeto de connecion
            SqlCommand sqlCom = new SqlCommand(sqlSentencia, sqlCnn);
            //lo que se ejecuta en la base de dato..
            SqlDataAdapter DA = new SqlDataAdapter();
            DA.SelectCommand = sqlCom;

            DataSet ds = new DataSet();

            sqlCnn.Open();

            DA.Fill(ds);

            sqlCnn.Close();

            return ds.Tables[0];

            //turn null;

        }
       

        public void Guardar()
        {

            string sqlSentencia = "insert into Persona (Nombre, Apellido, Calificacion) values\r\n('" + Nombre + "', '" + Apellido + "', '" + Calificacion + "')";

            SqlConnection sqlCnn = new SqlConnection();
            sqlCnn.ConnectionString = connectionString;

            SqlCommand sqlCom = new SqlCommand(sqlSentencia, sqlCnn);

            sqlCnn.Open();

            var res = sqlCom.ExecuteNonQuery();

            sqlCnn.Close();





        }

        public void Editar()
        {
            string sqlSentencia = "  update Persona\r\nset Nombre = '" + Nombre + "', Apellido = '" + Apellido + " , Calificacion = " + Calificacion + "' where Id =" + Id;



        }

        public void Eliminar()
        {
            string sqlSentencia = "delete from Persona where Id  =" + Id; 

            SqlConnection sqlCnn = new SqlConnection();
            sqlCnn.ConnectionString = connectionString;

            SqlCommand sqlCom = new SqlCommand(sqlSentencia, sqlCnn);

            sqlCnn.Open();

            var res = sqlCom.ExecuteNonQuery();

            sqlCnn.Close();

        }





    }
}