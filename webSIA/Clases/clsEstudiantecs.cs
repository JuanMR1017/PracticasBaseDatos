using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using libCnxBD;

namespace webSIA.Clases
{
    public class clsEstudiantes
    {
        #region Atributos
        private string strCnx;
        private string strSQL;
        private clsCnxBD objCnx;
        private SqlDataReader readerLocal;


        #endregion

        #region Constructor

        public clsEstudiantes()
        {
            strCnx = "Data Source=HP-MONSAL-ARANG;Initial Catalog=bdEstudITM;Integrated Security=True;";
            codigo = 0;
            Programa = 0;
            nroDoc = 0;
            tipoDoc = 0;
            Nombre = String.Empty;
            Apellido = String.Empty;
            Activo = false;
            Observacion = string.Empty;

            strSQL = string.Empty;
            Respuesta = 0;
            strError = string.Empty;
        }

        public clsEstudiantes(int carnet, int programa, int nroDoc, int tipoDoc, string nombre, string apellido, bool activo, string observacion)
        {
            strCnx = "Data Source=HP-MONSAL-ARANG;Initial Catalog=bdEstudITM;Integrated Security=True;";
            strSQL = string.Empty;
            codigo = carnet;
            Programa = programa;
            this.nroDoc = nroDoc;
            this.tipoDoc = tipoDoc;
            Nombre = nombre;
            Apellido = apellido;
            Observacion = observacion;
            Respuesta = 0;
            strError = string.Empty;
        }

        #endregion

        #region Propiedes
        public int codigo { get; set; }
        public int Programa { get; set; }

        public int nroDoc { get; set; }

        public int tipoDoc { get; set; }

        public string Nombre { get; set; }

        public string Apellido { get; set; }

        public bool Activo { get; set; }

        public string Observacion { get; set; }

        public int Respuesta { get; private set; }

        public string strError { get; private set; }
        #endregion

        #region Medos Privados

        private bool validarCampos()
        {
            if (Programa <= 0)
            {
                strError = "El programa del estudiante debe ser mayor a 0";
                return false;
            }

            if (nroDoc <= 0) {
                strError = "El numero de documento no debe ser menor a 0 ";

            }

            if (tipoDoc <= 0)
            {
                strError = "El tipo de documento es invalido";

            }

            if (string.IsNullOrEmpty(Nombre)) {

                strError = "El tipo de nombre es invalido";
            }

            if (string.IsNullOrEmpty(Apellido)) {

                strError = "El tipo de apellido es invalido ";
            }
            return true;
        }

        public bool Grabar(int Accion) {
            try
            {
                objCnx = new clsCnxBD();
                objCnx.cadCnx = strCnx;
                objCnx.SQL = strSQL;

                if (Accion == 2)
                {
                    if (!objCnx.addParam(System.Data.ParameterDirection.Input, "@intCodigo", System.Data.SqlDbType.Int, 4, codigo))
                    {
                        strError = objCnx.Error;
                        objCnx = null;                  
                        return false;
                    }
                  
                }

                else if(Accion !=1) 
                {
                    strError = "Acción no valida";
                    return false;
                
                }

                if (!objCnx.addParam(System.Data.ParameterDirection.Input, "@intldProg", System.Data.SqlDbType.Int,4,Programa))
                {
                    strError = objCnx.Error;
                    objCnx = null;
                    return false;
                }

                if (!objCnx.addParam(System.Data.ParameterDirection.Input, "@intNroDoc", System.Data.SqlDbType.Int, 4, nroDoc))
                {
                    strError = objCnx.Error;
                    objCnx = null;
                    return false;
                }

                if (!objCnx.addParam(System.Data.ParameterDirection.Input, "@intTipoDoc", System.Data.SqlDbType.Int, 4, tipoDoc))
                {
                    strError = objCnx.Error;
                    objCnx = null;
                    return false;
                }

                if (!objCnx.addParam(System.Data.ParameterDirection.Input, "@strNombre", System.Data.SqlDbType.VarChar, 50, Nombre))
                {
                    strError = objCnx.Error;
                    objCnx = null;
                    return false;
                }

                if (!objCnx.addParam(System.Data.ParameterDirection.Input, "@strApelli", System.Data.SqlDbType.VarChar, 50, Apellido))
                {
                    strError = objCnx.Error;
                    objCnx = null;
                    return false;
                }

                if (!objCnx.addParam(System.Data.ParameterDirection.Input, "@bitActivo", System.Data.SqlDbType.Bit, 1, Activo))
                {
                    strError = objCnx.Error;
                    objCnx = null;
                    return false;
                }

                if (!objCnx.addParam(System.Data.ParameterDirection.Input, "@strObserv", System.Data.SqlDbType.VarChar,500, Observacion))
                {
                    strError = objCnx.Error;
                    objCnx = null;
                    return false;
                }

                if (!objCnx.vrUnico(true))
                {
                    strError = objCnx.Error;
                    objCnx = null;
                    return false;

                }
                Respuesta = Convert.ToInt32(objCnx.vrRpta);
                objCnx = null;
                return true;

            }
            
            catch (Exception ex)
            {

                strError = ex.Message;
                return false;
            }
        }

        #endregion

        #region Metodos Publicos



        public bool validar()
        { 
          return validarCampos();
        
        }
        public bool buscarMaestro(int cod)
        {
            try
            {
                if (cod <= 0)
                {
                    strError = "Carnét/Código no válido";
                    return false;
                }

                strSQL = "USP_Est_BuscarXcodigo";

                objCnx = new clsCnxBD();
                objCnx.cadCnx = strCnx;
                objCnx.SQL = strSQL;

                if (!objCnx.addParam(System.Data.ParameterDirection.Input, "@intCodigo",
                             System.Data.SqlDbType.Int, 4, cod))
                {
                    strError = objCnx.Error;
                    objCnx = null;
                    return false;
                }

                if (!objCnx.Consultar(true))
                {
                    strError = objCnx.Error;
                    objCnx = null;
                    return false;
                }

                readerLocal = objCnx.ReaderLleno;

                if (!readerLocal.HasRows)
                {
                    strError = "No se encontró ningún registro " + cod;
                    readerLocal.Close();
                    objCnx = null;
                    return false;
                }

                readerLocal.Read();

                Programa = readerLocal.GetInt32(0);
                nroDoc = readerLocal.GetInt32(1);
                tipoDoc = readerLocal.GetInt32(2);
                Nombre = readerLocal.GetString(3);
                Apellido = readerLocal.GetString(4);
                Activo = readerLocal.GetBoolean(5);

                readerLocal.Close();
                objCnx = null;

                return true;
            }
            catch (Exception ex)
            {
                strError = ex.Message;
                return false;
            }
        }

        public bool grabarMaestro()
        {
            if (!validar()) 
              return false;
            strSQL = "USP_Est_Grabar";
            return Grabar(1);
        }

        public bool modificarMaestro()
        {

            if (!validar())
                return false;
            if (codigo <= 0)
            {
                strError = "Nro codigo no valido";
                return false;
            }
            strSQL = "USP_Est_Modificar";
            return Grabar(2);
        }

        #endregion
    }
}