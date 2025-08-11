using Entidades;
using Negocio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Vistas
{
    public partial class Inicio : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnAcceder_Click(object sender, EventArgs e)
        {
            if (tbUsuario.Text == "" || tbContraseña.Text == "")
            {
                lblError.Text = "Debe rellenar todos los campos";
                return;
            }

            string usuario = tbUsuario.Text;
            string contraseña = tbContraseña.Text;
            tbUsuario.Text = "";
            tbContraseña.Text = "";

            string TipoUsuario = ddlUsuario.SelectedValue;
            switch (TipoUsuario) {

                //Vamos a crear una cookie para cada autenticación de cualquier tipo de usuario.

                case "Admin":
                    NegocioAdmin negocioAdmin = new NegocioAdmin();
                    bool existe = negocioAdmin.LoginAdmin(usuario, contraseña);
                    if (existe)
                    {
                        string nombreCompletoAdmin = negocioAdmin.ObtenerNombreCompleto(usuario);
                        Session["NombreCompleto"] = nombreCompletoAdmin;
                        crearCookie(usuario);
                        Response.Redirect("~/Administrador/Menu Admin.aspx");
                    }
                    else
                    {
                        lblError.Text = "Usuario o Contraseña Incorrectos";
                    }
                    break;
                //case "Paciente":
                //    NegocioPaciente negocioPaciente = new NegocioPaciente();
                //    bool existe2 = negocioPaciente.LoginPaciente(usuario, contraseña);
                //    if (existe2)
                //    {
                //        crearCookie(usuario);
                //        Response.Redirect("~/Paciente/Menu Paciente.aspx");
                //    }
                //    else
                //    {
                //        lblError.Text = "Usuario o Contraseña Incorrectos";
                //    }
                //    break;
                case "Medico":
                    NegocioMedico negocioMedico = new NegocioMedico();
                    bool existe3 = negocioMedico.LoginMedico(usuario, contraseña);
                    if (existe3)
                    {
                        string nombreCompletoMedico = negocioMedico.ObtenerNombreCompleto(usuario);
                        Session["NombreCompleto"] = nombreCompletoMedico;
                        crearCookie(usuario);
                        Response.Redirect("~/Medico/Menu Medico.aspx");
                    }
                    else
                    {
                        lblError.Text = "Usuario o Contraseña Incorrectos";
                    }
                    break;
                case "0": lblError.Text= "Seleccione el tipo de usuario";
                    break;
            
            
            
            }

        }

        private void crearCookie(string usuario)
        {
            //En este metodo creamos una cookie que guardamos del usuario autenticado, y tendrá una vida de 2 horas.

            Response.Cookies["Usuario"].Value = usuario;
            Response.Cookies["Usuario"].Expires = DateTime.Now.AddHours(2);
            Response.Cookies["Usuario"].Secure = Request.IsSecureConnection;
        }
    }
}