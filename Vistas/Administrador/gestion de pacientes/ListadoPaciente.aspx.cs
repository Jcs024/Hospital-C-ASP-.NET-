using Entidades;
using Negocio;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Vistas.Administrador.gestion_de_pacientes
{
    public partial class ListadoPaciente : System.Web.UI.Page
    {
        NegocioPaciente neg = new NegocioPaciente();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["NombreCompleto"] != null)
            {
                lblNombreUsuario.Text = "Administrador en linea: " + Session["NombreCompleto"].ToString();
            }
            Label1.Text = "Listado de Pacientes";
        }

        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            string dni = tbBuscarDNIPaciente.Text.Trim();
            if (dni != "")
            {

                ENT_pacientes pac = new ENT_pacientes();
                pac.setDni(dni);

                DataTable tablapacientes = neg.TablaPorDNI(pac);
                if (tablapacientes.Rows.Count > 0)
                {
                    gvTabla.DataSource = tablapacientes;
                    gvTabla.DataBind();
                    labelError.Text = "";
                }
                else
                {
                    labelError.Text = "No se encontraron pacientes con el DNI ingresado.";
                }

            }
            else
            {
                labelError.Text = "Por favor ingrese un DNI.";
            }
        }


        protected void btnMostrarTodos_Click(object sender, EventArgs e)
        {
            DataTable tablapacientes = neg.TablaCompleta();
            gvTabla.DataSource = tablapacientes;
            gvTabla.DataBind();
            labelError.Text = "";
        }
    }
}