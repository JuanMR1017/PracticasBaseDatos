using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using libCnxBD;
using webSIA.Clases;

namespace webSIA
{
    public partial class frmEstidiante : System.Web.UI.Page
    {
        #region vbles
        static int intOpc;
        int intCod, intProg, intNroDoc, intTiDoc;
        string strNombre, strApellido, strObserv;
        bool blnAct;
        #endregion

        #region Metodos
        private void limpiar()
        {
            msj(String.Empty);
            this.txtCodi.Text = string.Empty;
            this.ddlProg.SelectedIndex = 0;
            this.txtNDoc.Text = string.Empty;
            this.ddlTDoc.SelectedIndex = 0;
            this.txtNomb.Text = string.Empty;
            this.txtApel.Text = string.Empty;
            this.chkActi.Checked = true;
            this.txtObse.Text = string.Empty;

        }

        private bool grabar()
        {

            try
            {
                if (intOpc == 1)
                {
                    intCod = 0;
                }
                else
                {
                    intCod = Convert.ToInt32(this.txtCodi.Text);
                }

                intProg = Convert.ToInt32(this.ddlProg.SelectedValue);
                intNroDoc = Convert.ToInt32(this.txtNDoc.Text);
                intTiDoc = Convert.ToInt32(this.ddlTDoc.SelectedValue);
                strNombre = this.txtNomb.Text.Trim();
                strApellido = this.txtApel.Text.Trim();
                blnAct = this.chkActi.Checked;
                strObserv = this.txtObse.Text.Trim();

                clsEstudiantes oE = new clsEstudiantes(intCod, intProg, intNroDoc, intTiDoc, strNombre, strApellido, blnAct, strObserv);

                if (intOpc == 1)
                {
                    if (!oE.grabarMaestro())
                    {
                        msj(oE.strError);
                        oE = null;
                        return false;
                    }
                }
                else if (intOpc == 2)
                {
                    if (!oE.modificarMaestro())
                    {
                        msj(oE.strError);
                        oE = null;
                        return false;
                    }
                }

                intCod = oE.Respuesta;
                if (intCod == -1)
                {
                    msj("ya exite el estudiante");
                }
                else if (intCod == 0)
                {
                    msj("Error en ejecucion reitente porfavor");
                    oE = null;
                    return false;
                }

                msj("Registro procesado con exito");
                oE = null;
                return true;
            }
            catch (Exception ex)
            {
                lblMsj.Text = "Error al grabar el estudiante: " + ex.Message;
                return false;
            }
        }
        #endregion

        private void msj(string txt)
        {

            this.lblMsj.Text = txt;
        }

        protected void ibtnBusc_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                intCod = Convert.ToInt32(this.txtCodi.Text);
                if (intCod <= 0)
                {
                    lblMsj.Text = "El código debe ser mayor a cero";
                    this.txtCodi.Focus();
                    return;
                }
                this.txtCodi.ReadOnly = true;
                this.ibtnBusc.Visible = false;
                clsEstudiantes oE = new clsEstudiantes();
                if (!oE.buscarMaestro(intCod))
                {
                    lblMsj.Text = "No se encontró el estudiante con el código: " + intCod;
                    return;
                }

                this.ddlProg.SelectedValue = oE.Programa.ToString();
                this.ddlTDoc.SelectedValue = oE.tipoDoc.ToString();
                this.txtNDoc.Text = oE.nroDoc.ToString();
                this.txtNomb.Text = oE.Nombre;
                this.txtApel.Text = oE.Apellido;
                this.txtObse.Text = oE.Observacion;
                this.chkActi.Checked = oE.Activo;

                oE = null;


            }
            catch (Exception ex)
            {
                lblMsj.Text = "Error al convertir el código: " + ex.Message;
            }
        }

        protected void txtNDoc_TextChanged(object sender, EventArgs e)
        {

        }

        private void llenarComboProg()
        {
            this.ddlProg.Items.Add(new ListItem("Ingenieria en Informatica Musical", "10"));
            this.ddlProg.Items.Add(new ListItem("Ingenieria en Diseño Industrial", "11"));
            this.ddlProg.Items.Add(new ListItem("Química Industrial", "70"));
            this.ddlProg.Items.Add(new ListItem("Ingenieria Biomedica", "71"));
            this.ddlProg.Items.Add(new ListItem("Tecn. Desarrollo de Software", "100"));
            this.ddlProg.Items.Add(new ListItem("Ing. Sistemas ", "101"));

        }

        private void llenarCombotipDoc()
        {
            this.ddlTDoc.Items.Add(new ListItem("Cédula Ciudadnia", "1"));
            this.ddlTDoc.Items.Add(new ListItem("Cédula Extranjeria", "3"));
            this.ddlTDoc.Items.Add(new ListItem("Pasaporte", "6"));
            this.ddlTDoc.Items.Add(new ListItem("NIT", "7"));
            this.ddlTDoc.Items.Add(new ListItem("NUIP", "8"));
            this.ddlTDoc.Items.Add(new ListItem("Permiso de Protección Temporal", "9"));
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                intOpc = 0;
                llenarComboProg();
                llenarCombotipDoc();
            }
        }

        protected void txtCodi_TextChanged(object sender, EventArgs e)
        {

        }

        protected void mnuOpci_MenuItemClick(object sender, MenuEventArgs e)
        {
            String opc = this.mnuOpci.SelectedValue.ToLower();
            this.txtCodi.ReadOnly = true;
            this.ibtnBusc.Visible = false;
            switch (opc)
            {
                case "opcbusc":
                    intOpc = 0;
                    limpiar();
                    this.txtCodi.ReadOnly = false;
                    this.ibtnBusc.Visible = true;
                    this.txtCodi.Focus();
                    break;

                case "opcagre":
                    intOpc = 1;
                    limpiar();
                    this.ddlProg.Focus();
                    break;

                case "opcmodi":
                    intOpc = 2;
                    this.ddlProg.Focus();
                    break;

                case "opcgrab":
                    intOpc = 1;
                    if (intOpc == 1 || intOpc == 2)
                    {
                        if (grabar())
                        {
                            intOpc = 0;
                        }
                    }
                    break;

                default:
                    limpiar();
                    intOpc = 0;
                    this.txtCodi.ReadOnly = true;
                    this.ddlProg.Focus();
                    break;
            }
        }
    }
}