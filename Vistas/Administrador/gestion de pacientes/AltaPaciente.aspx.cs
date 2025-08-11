using Entidades;
using Negocio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Vistas.Administrador.gestion_de_pacientes
{
    public partial class AltaPaciente : System.Web.UI.Page
    {
        NegocioProvincia NegocioProvincia = new NegocioProvincia();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["NombreCompleto"] != null)
            {
                lblNombreUsuario.Text = "Administrador en linea: " + Session["NombreCompleto"].ToString();
            }
            if (!IsPostBack)
            {
                CargarProvincias();
                CargarLocalidades();
                //CargarEnfermedades();
            }
        }

        private void CargarProvincias()
        {
            List<ENT_provincias> provincias = NegocioProvincia.ObtenerProvincias();
            ddlProvincia.DataSource = provincias;
            ddlProvincia.DataTextField = "NombreProvincia"; // Propiedad a mostrar
            ddlProvincia.DataValueField = "IdProvincia"; // Valor interno
            ddlProvincia.DataBind();


            ddlProvincia.Items.Insert(0, new ListItem("Seleccione una provincia", "0"));
        }
        private void CargarLocalidades()
        {
            NegocioLocalidad negocioLocalidad = new NegocioLocalidad();
            List<ENT_Localidades> localidades = negocioLocalidad.ObtenerLocalidades();

            ddlLocalidad.DataSource = localidades;
            ddlLocalidad.DataTextField = "NombreLocalidad"; // Propiedad a mostrar
            ddlLocalidad.DataValueField = "IdLocalidad"; // Valor interno
            ddlLocalidad.DataBind();

            ddlLocalidad.Items.Insert(0, new ListItem("Seleccione una localidad", "0"));
        }
        /*
        private void CargarEnfermedades()
        {
            NegocioEnfermedad negocioEnfermedad = new NegocioEnfermedad();
            List<ENT_enfermedad> enfermedades = negocioEnfermedad.ObtenerEnfermedades();

            ddlEnfermedad.DataSource = enfermedades;
            ddlEnfermedad.DataTextField = "NombreEnfermedad";
            ddlEnfermedad.DataValueField = "IdEnfermedad";
            ddlEnfermedad.DataBind();

            ddlEnfermedad.Items.Insert(0, new ListItem("Seleccione una enfermedad", "0"));
        }
        */
        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            if (ValidarCampos())
            {
                ENT_pacientes paciente = new ENT_pacientes();
                paciente.setDni(tbDni.Text);
                paciente.setNombre(tbNombre.Text);
                paciente.setApellido(tbApellido.Text);
                paciente.setSexo(ddlSexo.SelectedValue);
                paciente.setNacionalidad(tbNacionalidad.Text);
                paciente.setFechaNacimiento(tbNacimiento.Text);
                paciente.setDireccion(tbDireccion.Text);
                paciente.setIdLocalidad(int.Parse(ddlLocalidad.SelectedValue));
                paciente.setIdProvincia(int.Parse(ddlProvincia.SelectedValue));
                paciente.setCorreoElectronico(tbMail.Text);
                paciente.setTelefono(tbTel.Text);
                paciente.setUsuario(tbUsuario.Text);
                paciente.setContrasena(tbContraseña.Text);

                paciente.setEstado(true);

                NegocioPaciente negocioPaciente = new NegocioPaciente();
                bool resultado = negocioPaciente.AgregarPaciente(paciente);

                if (resultado)
                {
                    lblError.ForeColor = System.Drawing.Color.Green;
                    lblError.Text = "Paciente agregado exitosamente.";
                }
                else
                {
                    lblError.ForeColor = System.Drawing.Color.Red;
                    lblError.Text = "Error al agregar paciente.";
                }
            }
        }
        private bool ValidarCampos()
        {
            bool esValido = true;
            lblError.Text = "";
            lblError.ForeColor = System.Drawing.Color.Red;
            if (string.IsNullOrWhiteSpace(tbNombre.Text))
            {
                lblError.Text += "El campo Nombre es obligatorio.<br/>";
                esValido = false;
            }
            if (string.IsNullOrWhiteSpace(tbApellido.Text))
            {
                lblError.Text += "El campo Apellido es obligatorio.<br/>";
                esValido = false;
            }
            if (string.IsNullOrWhiteSpace(tbDni.Text) || !long.TryParse(tbDni.Text, out _))
            {
                lblError.Text += "El campo DNI es obligatorio y debe contener solo números.<br/>";
                esValido = false;
            }
            if (ddlSexo.SelectedValue == "0")
            {
                lblError.Text += "Debe seleccionar un sexo.<br/>";
                esValido = false;
            }
            if (string.IsNullOrWhiteSpace(tbNacionalidad.Text))
            {
                lblError.Text += "El campo Nacionalidad es obligatorio.<br/>";
                esValido = false;
            }
            if (!DateTime.TryParse(tbNacimiento.Text, out _))
            {
                lblError.Text += "La fecha de nacimiento es obligatoria y debe tener el formato correcto.<br/>";
                esValido = false;
            }
            if (string.IsNullOrWhiteSpace(tbDireccion.Text))
            {
                lblError.Text += "El campo Dirección es obligatorio.<br/>";
                esValido = false;
            }
            if (ddlLocalidad.SelectedValue == "0")
            {
                lblError.Text += "Debe seleccionar una localidad.<br/>";
                esValido = false;
            }
            if (ddlProvincia.SelectedValue == "0")
            {
                lblError.Text += "Debe seleccionar una provincia.<br/>";
                esValido = false;
            }
            if (!System.Text.RegularExpressions.Regex.IsMatch(tbMail.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                lblError.Text += "El correo electrónico no tiene un formato válido.<br/>";
                esValido = false;
            }
            if (string.IsNullOrWhiteSpace(tbTel.Text) || !long.TryParse(tbTel.Text, out _))
            {
                lblError.Text += "El campo Teléfono es obligatorio y debe contener solo números.<br/>";
                esValido = false;
            }
            if (string.IsNullOrWhiteSpace(tbUsuario.Text))
            {
                lblError.Text += "El campo Usuario es obligatorio.<br/>";
                esValido = false;
            }
            if (string.IsNullOrWhiteSpace(tbContraseña.Text))
            {
                lblError.Text += "El campo Contraseña es obligatorio.<br/>";
                esValido = false;
            }

            return esValido;
        }

        protected void btnAtras_Click(object sender, EventArgs e)
        {
            Server.Transfer("~/Administrador/gestion de pacientes/MenuGestionPacientes.aspx");
        }
    }
}