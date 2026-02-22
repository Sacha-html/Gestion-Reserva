using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace WebAppi.Models
{
    public class Usuario
    {
        #region Atributos
        private string connectionString = @"Data Source=Notebook;Initial Catalog=GestionTramites;Integrated Security=True";

        #endregion


        #region Propiedades
        public int Id { get; set; }
        public string Nick { get; set; }

        public string Password { get; set; }
        public string Email { get; set; }


        #endregion 

        #region Metodos

        public DataTable ListarTdos()
        {
            //consulta o sentencia
            string sqlSentencia = "SELECT * FROM Usuario";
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




        }
        public DataTable ListarporID()
        {

            //consulta o sentencia
            string sqlSentencia = "SELECT * FROM Usuario where Id = " + Id ;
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



        }
        public void Guardar()
        {

            string sqlSentencia = "insert into Usuario values ('" + Nick +"','" + Password + "', '" + Email + "')";

            SqlConnection sqlCnn = new SqlConnection();
            sqlCnn.ConnectionString = connectionString;

            SqlCommand sqlCom = new SqlCommand(sqlSentencia, sqlCnn);

            sqlCnn.Open();

            var res = sqlCom.ExecuteNonQuery();

            sqlCnn.Close();





        }

        public void Editar()
        {
            string sqlSentencia = "update Usuario set Nick = '" + Nick + "', Password = '" + Password + "', Email = '" + Email + "' where Id = " + Id;

            SqlConnection sqlCnn = new SqlConnection();
            sqlCnn.ConnectionString = connectionString;

            SqlCommand sqlCom = new SqlCommand(sqlSentencia, sqlCnn);

            sqlCnn.Open();

            var res = sqlCom.ExecuteNonQuery();

            sqlCnn.Close();



        }

        public void Eliminar()
        {
            string sqlSentencia = "delete from Usuario where Id = " + Id ;

            SqlConnection sqlCnn = new SqlConnection();
            sqlCnn.ConnectionString = connectionString;

            SqlCommand sqlCom = new SqlCommand(sqlSentencia, sqlCnn);

            sqlCnn.Open();

            var res = sqlCom.ExecuteNonQuery();

            sqlCnn.Close();

        }
                

        #endregion

    }
 }