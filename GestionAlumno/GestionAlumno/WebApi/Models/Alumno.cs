using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using System.Data.SqlClient;
using System.Data;

namespace WebApi.Models
{
    public class Alumno
    {

        #region Atributos

        private string conectionString = @"Data Source=NBA1751\SQLEXPRESS2014;Initial Catalog=Cervantes;Integrated Security= True ";


        #endregion

        #region Propiedades
        public int AlumnoId { get; set; }

        public string Nombre { get; set; }

        public string Apellido {
            get;
            set;
        }

        #endregion

        #region Metodos

        public DataTable ListarTodos()
        {

            string sqlSentencia = "SELECT * FROM Alumno";

            SqlConnection sqlCnn = new SqlConnection();
            sqlCnn.ConnectionString = conectionString;

            SqlCommand sqlCom = new SqlCommand(sqlSentencia, sqlCnn);

            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = sqlCom;

            DataSet ds = new DataSet();


            sqlCnn.Open();

            da.Fill(ds);

            sqlCnn.Close();


            return ds.Tables[0];

        }                    


        public DataTable ListarPorId()
        {

            string sqlSentencia = "SELECT *  FROM Alumno where AlumnoId =" + AlumnoId;

            SqlConnection sqlCnn = new SqlConnection();
            sqlCnn.ConnectionString = conectionString;

            SqlCommand sqlCom = new SqlCommand(sqlSentencia, sqlCnn);

            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = sqlCom;

            DataSet ds = new DataSet();


            sqlCnn.Open();

            da.Fill(ds);

            sqlCnn.Close();


            return ds.Tables[0];

        }

        public void Guardar()
        {

            string sqlSentencia = "Insert into Alumno values('" + Apellido +"','" + Nombre+ "') ";


            SqlConnection sqlCnn = new SqlConnection();
            sqlCnn.ConnectionString = conectionString;

            SqlCommand sqlCom = new SqlCommand(sqlSentencia, sqlCnn);


            sqlCnn.Open();


            var res = sqlCom.ExecuteNonQuery();


            sqlCnn.Close();




        }


        public void Editar()
        {

            string sqlSentencia = "update Alumno set Nombre = '" + Nombre + "',  Apellido = '" + Apellido + "' where AlumnoId = " + AlumnoId;


            SqlConnection sqlCnn = new SqlConnection();
            sqlCnn.ConnectionString = conectionString;

            SqlCommand sqlCom = new SqlCommand(sqlSentencia, sqlCnn);


            sqlCnn.Open();


            var res = sqlCom.ExecuteNonQuery();


            sqlCnn.Close();



        }


        public void Eliminar()
        {

            string sqlSentencia = "delete from Alumno where AlumnoId = " + AlumnoId;


            SqlConnection sqlCnn = new SqlConnection();
            sqlCnn.ConnectionString = conectionString;

            SqlCommand sqlCom = new SqlCommand(sqlSentencia, sqlCnn);


            sqlCnn.Open();


            var res = sqlCom.ExecuteNonQuery();


            sqlCnn.Close();

        }




        #endregion



    }
}