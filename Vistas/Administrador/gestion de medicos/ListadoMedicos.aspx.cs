using Entidades;
using Negocio;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Vistas.Administrador.gestion_de_medicos
{
    public partial class ListadoMedicos : System.Web.UI.Page
    {
        

        NegocioMedico neg = new NegocioMedico();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["NombreCompleto"] != null)
            {
                lblNombreUsuario.Text = "Administrador en linea: " + Session["NombreCompleto"].ToString();
            }
            Label1.Text = "Listado de Medicos";
        }
        
        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            string dni = tbBuscarDNIPaciente.Text.Trim();
            if (dni != "")
            {

                ENT_medicos med = new ENT_medicos();
                med.setDni(dni);

                DataTable tablamedicos = neg.TablaPorDNI(med);
                if (tablamedicos.Rows.Count > 0)
                {
                    gvTabla.DataSource = tablamedicos;
                    gvTabla.DataBind();
                    labelError.Text = "";
                }
                else
                {
                    labelError.Text = "No se encontraron medicos con el DNI ingresado.";
                }

            }
            else
            {
                labelError.Text = "Por favor ingrese un DNI.";
            }
        }


        protected void btnMostrarTodos_Click(object sender, EventArgs e)
        {
            DataTable tablamedicos = neg.TablaCompleta();
            gvTabla.DataSource = tablamedicos;
            gvTabla.DataBind();
            labelError.Text = "";
        }
        
    }
}