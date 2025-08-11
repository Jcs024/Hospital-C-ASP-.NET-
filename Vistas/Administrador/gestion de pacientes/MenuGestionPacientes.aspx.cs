using Entidades;
using Negocio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Vistas.Paciente.Gestion_de_Pacientes
{
    public partial class MenuGestionPacientes : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["NombreCompleto"] != null)
            {
                lblNombreUsuario.Text = "Administrador en linea: " + Session["NombreCompleto"].ToString();
            }
        }

        protected void btnAtras_Click(object sender, EventArgs e)
        {
            Server.Transfer("~/Administrador/Menu Admin.aspx");
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            Server.Transfer("~/Administrador/gestion de Pacientes/AltaPaciente.aspx");
        }

        protected void LinkButton2_Click(object sender, EventArgs e)
        {
            Server.Transfer("~/Administrador/gestion de Pacientes/ModificacionPaciente.aspx");
        }

        protected void LinkButton3_Click(object sender, EventArgs e)
        {
            Server.Transfer("~/Administrador/gestion de Pacientes/BajaPaciente.aspx");
        }

        protected void LinkButton4_Click(object sender, EventArgs e)
        {
            Server.Transfer("~/Administrador/gestion de Pacientes/ListadoPaciente.aspx");
        }
    }
}