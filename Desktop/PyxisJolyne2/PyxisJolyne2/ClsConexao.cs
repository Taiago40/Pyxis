using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PyxisJolyne2
{
    internal class ClsConexao
    {
        SqlConnection conexao = new SqlConnection();
        private SqlConnection conectar()
        {
           /* try
            {
                string strConexao = "Data Source=.;Initial Catalog=PyxisDB;Integrated Security=True;";
                conexao = new SqlConnection(strConexao);
                conexao.Open();
                return conexao;
            }
            catch
            {
                desconectar();
                return null;
            }*/
            try
            {
                string strConexao =
                    "Data Source=" + Environment.MachineName +
                    "\\SQLEXPRESS;" +
                    "Initial Catalog=PyxisDB;" +
                    "Integrated Security=True;" +
                    "TrustServerCertificate=True;";

                //string strConexaoSa = "Data Source=" + Environment.MachineName + "\\SQLEXPRESS;Initial Catalog=EscolaHogwarts;User ID=sa;Password=etesp;";


                conexao = new SqlConnection(strConexao);
                conexao.Open();

                return conexao;
            }
            catch
            {
                try
                {
                    string strConexao = "Data Source=.;Initial Catalog=PyxisDB;Integrated Security=True;";
                    conexao = new SqlConnection(strConexao);
                    conexao.Open();
                    return conexao;
                }
                catch
                {
                    desconectar();
                    return null;
                }
            }
            
        }

        public void desconectar()
        {
            try
            {
                if (conexao != null &&
                    conexao.State == ConnectionState.Open)
                {
                    conexao.Close();
                    conexao.Dispose();
                    conexao = null;
                }
            }
            catch
            {

            }
        }

        public DataTable executarSQL(string comando_sql)
        {
            try
            {
                conectar();

                SqlDataAdapter adaptador =
                    new SqlDataAdapter(comando_sql, conexao);

                DataTable tabela = new DataTable();

                adaptador.Fill(tabela);

                return tabela;
            }
            catch (Exception ex) 
            {
                MessageBox.Show(ex.Message);
                return null;
            }
            finally
            {
                desconectar();
            }
        }

        public bool manutencaoDB(string comando_sql)
        {
            try
            {
                conectar();

                SqlCommand comando =
                    new SqlCommand(comando_sql, conexao);

                comando.ExecuteNonQuery();

                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                desconectar();
            }
        }

        public int manutencaoDB_Parametros(SqlCommand comando)
        {
            int retorno = 0;

            try
            {
                comando.Connection = conectar();

                retorno = comando.ExecuteNonQuery();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                desconectar();
            }

            return retorno;
        }

        public DataTable exSQLParametros(SqlCommand comando)
        {
            DataTable dt = null;

            try
            {
                comando.Connection = conectar();

                SqlDataReader dr = comando.ExecuteReader();

                dt = new DataTable();

                dt.Load(dr);
            }
            catch
            {

            }
            finally
            {
                desconectar();
            }

            return dt;
        }

    }

}
