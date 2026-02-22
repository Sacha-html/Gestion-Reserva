using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;

namespace AppiDeposito.Models
{
    public class Desposito
    {
        #region Atributos
        private string connectionString = @"Data Source=Notebook;Initial Catalog=GestionDeposito;Integrated Security=True";

        #endregion

        #region Propiedades
        public int Id { get; set; }
        public string Nombre { get; set; }



        #endregion

        #region Metodos

        public DataTable ListarTdos()
        {
            string sqlSentencia = "SP_Deposito_GetAll";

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
        public DataTable ListarporID()
        {


            string sqlSentencia = "SP_Deposito_GetId";

            SqlConnection sqlCnn = new SqlConnection();
            sqlCnn.ConnectionString = connectionString;
            
            SqlCommand sqlCom = new SqlCommand(sqlSentencia, sqlCnn);
            sqlCom.CommandType  = CommandType.StoredProcedure;

            sqlCom.Parameters.AddWithValue("@Id", Id);

            SqlDataAdapter DA = new SqlDataAdapter();
            DA.SelectCommand = sqlCom;

            DataSet ds = new DataSet();

            sqlCnn.Open();

            DA.Fill(ds);

            sqlCnn.Close();

            return ds.Tables[0];
        }



        //}
        public void Guardar()
        {

            string sqlSentencia = "SP_Deposito_Insert";

            SqlConnection sqlCnn = new SqlConnection();
            sqlCnn.ConnectionString = connectionString;

            SqlCommand sqlCom = new SqlCommand(sqlSentencia, sqlCnn);
            sqlCom.CommandType = CommandType.StoredProcedure;

            sqlCom.Parameters.Add("@Nombre", SqlDbType.NVarChar).Value = Nombre;


            sqlCnn.Open();

            var res = sqlCom.ExecuteNonQuery();

            sqlCnn.Close();





        }

        public void Editar()
        {
            string sqlSentencia = "SP_Deposito_Update ";

            SqlConnection sqlCnn = new SqlConnection();
            sqlCnn.ConnectionString = connectionString;

            SqlCommand sqlCom = new SqlCommand(sqlSentencia, sqlCnn);
            sqlCom.CommandType = CommandType.StoredProcedure;

            sqlCom.Parameters.AddWithValue("@Id", Id);
            sqlCom.Parameters.AddWithValue("@Nombre", Nombre);

            sqlCnn.Open();

            var res = sqlCom.ExecuteNonQuery();

            sqlCnn.Close();



        }

        public void Eliminar()
        {
            string sqlSentencia = "SP_Deposito_Delete";

            SqlConnection sqlCnn = new SqlConnection();
            sqlCnn.ConnectionString = connectionString;

            SqlCommand sqlCom = new SqlCommand(sqlSentencia, sqlCnn);
            sqlCom.CommandType = CommandType.StoredProcedure;

            sqlCom.Parameters.AddWithValue("@Id", Id);

            sqlCnn.Open();

            var res = sqlCom.ExecuteNonQuery();

            sqlCnn.Close();

        }


        #endregion
    }
}