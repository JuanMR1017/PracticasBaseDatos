using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.CompilerServices;
namespace libCnxBD
{
    public class clsCnxBD
    {
        #region Atributos

        private bool blnHayCnx;
        private SqlConnection objCnx;
        private SqlCommand objCmd;
        private SqlParameter objParam;

        #endregion


        #region Propiedades
        public string SQL { private get; set; }
        public string cadCnx { private get; set; }

        public object vrRpta { get; private set; }
        public string Error { get; private set; }

        public SqlDataReader ReaderLleno { get; private set; }

        #endregion

        #region Constructor
        public clsCnxBD() {
            blnHayCnx = false;
            objCnx = new SqlConnection();
            objCmd = new SqlCommand();
            objParam = new SqlParameter();

        }
        #endregion






        #region Metodos Privados

        private bool abrirCnx() {
            if (string.IsNullOrEmpty(cadCnx))
                return false;
            objCnx.ConnectionString = cadCnx;
            try
            {
                objCnx.Open();
                blnHayCnx = true;
                return true;

            }
            catch (Exception ex)
            {
                Error = ex.Message;
            }



        }

        #endregion

        #region Metodos Publicos

        public void cerrarCnx()
        {
            try
            {

                if (blnHayCnx == true)
                    objCnx.Close();
                objCnx = null;
                blnHayCnx = false;
            }
            catch
            {

                Error = "Probelmas en el cierrre o liberacion de la coneccion";
            }



        }



        public bool Consultar(bool blnTipoEjec)
        {
            try
            {
                if (string.IsNullOrEmpty(SQL) || string.IsNullOrEmpty(cadCnx))
                {
                    Error = "Faltan Datos";
                    return false;
                }
                if (!blnHayCnx) {
                    if (!abrirCnx()) {
                        return false;
                    }

                }
                objCmd.Connection = objCnx;
                objCmd.CommandText = SQL;

                if (blnTipoEjec) {
                    objCmd.CommandType = CommandType.StoredProcedure;


                }
                else {
                    objCmd.CommandType = CommandType.Text;

                }

                ReaderLleno = objCmd.ExecuteReader();
                return true;

            }
            catch (Exception ex)
            {
                Error = ex.Message;
                return false;
            }


        }



        public bool vrUnico(bool accion) {

            try
            {
                if (string.IsNullOrEmpty(SQL) || string.IsNullOrEmpty(cadCnx))
                {
                    Error = "Faltan Datos";
                    return false;
                }
                if (!blnHayCnx)
                {
                    if (!abrirCnx())
                    {
                        return false;
                    }

                }
                objCmd.Connection = objCnx;
                objCmd.CommandText = SQL;

                if (accion)
                {
                    objCmd.CommandType = CommandType.StoredProcedure;


                }
                else
                {
                    objCmd.CommandType = CommandType.Text;

                }

                vrRpta = objCmd.ExecuteScalar();
                return true;

            }
            catch (Exception ex)
            {
                Error = ex.Message;
                return false;
            }



        }


        public bool execCmd(bool accion)
        {

            try
            {
                if (string.IsNullOrEmpty(SQL) || string.IsNullOrEmpty(cadCnx))
                {
                    Error = "Faltan Datos";
                    return false;
                }
                if (!blnHayCnx)
                {
                    if (!abrirCnx())
                    {
                        return false;
                    }

                }
                objCmd.Connection = objCnx;
                objCmd.CommandText = SQL;

                if (accion)
                {
                    objCmd.CommandType = CommandType.StoredProcedure;


                }
                else
                {
                    objCmd.CommandType = CommandType.Text;

                }

                objCmd.ExecuteNonQuery();
                return true;

            }
            catch (Exception ex)
            {
                Error = ex.Message;
                return false;
            }

        }

        public bool addParam(ParameterDirection Direc, string Nombre, SqlDbType tipoDato, Int16 Tam, object Vr)
        {
            try
            {
                objParam.Direction = Direc;
                objParam.ParameterName = Nombre;
                objParam.SqlDbType = tipoDato;
                objParam.Value = Vr;
                objCmd.Parameters.Add(objParam);
                objParam = new SqlParameter();
                return true;

            }
            catch
            {
                Error = "Error en ingreso de datos";
                return false;
            }
        
        
        
        }

            #endregion

    }
}