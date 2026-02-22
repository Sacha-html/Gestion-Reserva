using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;

namespace WebAppi.Models
{
    public class Usuario
    {

        #region Atributos
        private string connectionString = @"Data Source=Notebook;Initial Catalog=GestionUsuario;Integrated Security=True";

        #endregion

        #region Propiedades
        public int Id { get; set; }
        public string Nick { get; set; }

        public string Pwd { get; set; }
        public string Email { get; set; }  
        public int Estado { get; set; }
        public int IdRol {  get; set; }



        #endregion

        #region Metodos

        public DataTable ListarTdos()
        {
            string sqlSentencia = "SP_Usuario_GetAll";

            SqlConnection sqlCnn = new SqlConnection();
            sqlCnn.ConnectionString = connectionString;


            SqlCommand sqlCom = new SqlCommand(sqlSentencia, sqlCnn);
            sqlCom.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter DA = new SqlDataAdapter();
            DA.SelectCommand = sqlCom;

            DataSet ds = new DataSet();

            sqlCnn.Open();

            DA.Fill(ds);

            sqlCnn.Close();

            return ds.Tables[0];




        }
        //public DataTable ListarporID()
        //{

        //    //consulta o sentencia
        //    string sqlSentencia = "SELECT * FROM Usuario where Id = " + Id;
        //    //creo un objeto de connecion o cadea de coneccion
        //    SqlConnection sqlCnn = new SqlConnection();
        //    sqlCnn.ConnectionString = connectionString;
        //    //permite ejecutar sentencia.. paso sentencia (comandoSQL) y el objeto de connecion
        //    SqlCommand sqlCom = new SqlCommand(sqlSentencia, sqlCnn);
        //    //lo que se ejecuta en la base de dato..
        //    SqlDataAdapter DA = new SqlDataAdapter();
        //    DA.SelectCommand = sqlCom;

        //    DataSet ds = new DataSet();

        //    sqlCnn.Open();

        //    DA.Fill(ds);

        //    sqlCnn.Close();

        //    return ds.Tables[0];



        //}
        public void Guardar()
        {

            string sqlSentencia = "SP_Usuario_Insert";

            SqlConnection sqlCnn = new SqlConnection();
            sqlCnn.ConnectionString = connectionString;

            SqlCommand sqlCom = new SqlCommand(sqlSentencia, sqlCnn);
            sqlCom.CommandType = CommandType.StoredProcedure;

            sqlCom.Parameters.Add("@Nick", SqlDbType.NVarChar).Value = Nick;
            sqlCom.Parameters.Add("@Pwd", SqlDbType.NVarChar).Value = Pwd;
            sqlCom.Parameters.Add("@Email", SqlDbType.NVarChar).Value = Email;
            sqlCom.Parameters.Add("@Estado", SqlDbType.Int).Value = Estado;

            sqlCnn.Open();

            var res = sqlCom.ExecuteNonQuery();

            sqlCnn.Close();





        }

        //public void Editar()
        //{
        //    string sqlSentencia = "update Usuario set Nick = '" + Nick + "', Password = '" + Password + "', Email = '" + Email + "' where Id = " + Id;

        //    SqlConnection sqlCnn = new SqlConnection();
        //    sqlCnn.ConnectionString = connectionString;

        //    SqlCommand sqlCom = new SqlCommand(sqlSentencia, sqlCnn);

        //    sqlCnn.Open();

        //    var res = sqlCom.ExecuteNonQuery();

        //    sqlCnn.Close();



        //}

        //public void Eliminar()
        //{
        //    string sqlSentencia = "delete from Usuario where Id = " + Id;

        //    SqlConnection sqlCnn = new SqlConnection();
        //    sqlCnn.ConnectionString = connectionString;

        //    SqlCommand sqlCom = new SqlCommand(sqlSentencia, sqlCnn);

        //    sqlCnn.Open();

        //    var res = sqlCom.ExecuteNonQuery();

        //    sqlCnn.Close();

        //}


        #endregion

    }
}