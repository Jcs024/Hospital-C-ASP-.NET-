//using Dao;
//using Entidades;
//using Negocio;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Web;
//using System.Web.UI;
//using System.Web.UI.WebControls;

//namespace Vistas.Administrador.gestion_de_medicos
//{
//    public partial class AltaMedico : System.Web.UI.Page
//    {

//        NegocioProvincia NegocioProvincia = new NegocioProvincia();
//        protected void Page_Load(object sender, EventArgs e)
//        {
//            if (!IsPostBack)
//            {
//                if (Session["NombreCompleto"] != null)
//                {
//                    lblNombreUsuario.Text = "Administrador en linea: " + Session["NombreCompleto"].ToString();
//                }
//                CargarProvincias();
//                CargarLocalidades();
//            }
//        }

//        private void CargarProvincias()
//        {
//            List<ENT_provincias> provincias = NegocioProvincia.ObtenerProvincias();
//            ddlProvincia.DataSource = provincias;
//            ddlProvincia.DataTextField = "NombreProvincia"; // Propiedad a mostrar
//            ddlProvincia.DataValueField = "IdProvincia"; // Valor interno
//            ddlProvincia.DataBind();


//            ddlProvincia.Items.Insert(0, new ListItem("Seleccione una provincia", "0"));
//        }
//        private void CargarLocalidades()
//        {
//            NegocioLocalidad negocioLocalidad = new NegocioLocalidad();
//            List<ENT_Localidades> localidades = negocioLocalidad.ObtenerLocalidades();

//            ddlLocalidad.DataSource = localidades;
//            ddlLocalidad.DataTextField = "NombreLocalidad"; // Propiedad a mostrar
//            ddlLocalidad.DataValueField = "IdLocalidad"; // Valor interno
//            ddlLocalidad.DataBind();

//            ddlLocalidad.Items.Insert(0, new ListItem("Seleccione una localidad", "0"));
//        }
//        protected void btnAgregar_Click(object sender, EventArgs e)
//        {
//            if (ValidarCampos())
//            {
//                ENT_medicos medico = new ENT_medicos();
//                medico.setLegajo(tbLegajo.Text);
//                medico.setDni(tbDni.Text);
//                medico.setNombre(tbNombre1.Text);
//                medico.setApellido(tbApellido.Text);
//                medico.setSexo(ddlSexo.SelectedValue);
//                medico.setNacionalidad(tbNacionalidad.Text);
//                medico.setFecha_nacimiento(tbNacimiento.Text);
//                medico.setDireccion(tbDireccion.Text);
//                medico.setIdLocalidad(int.Parse(ddlLocalidad.SelectedValue));
//                medico.setIdProvincia(int.Parse(ddlProvincia.SelectedValue));
//                medico.setCorreo_electronico(tbMail.Text);
//                medico.setTelefono(tbTel.Text);
//                medico.setIdEspecialidad(int.Parse(tbEspecialidad.Text));
//                medico.setDias_atencion(tbEspecialidad.Text);
//                medico.setHorario_inicio(int.Parse(tbHorarioInicioAtencion.Text));
//                medico.setHorario_fin(int.Parse(tbHorarioFinAtencion.Text));
//                medico.setUsuario(tbUsuario.Text);
//                medico.setContrasena(tbContraseña.Text);

//                medico.setEstado(true);

//                NegocioMedico negociomedico = new NegocioMedico();
//                bool resultado = negociomedico.AgregarMedico(medico);

//                if (resultado)
//                {
//                    lblError.ForeColor = System.Drawing.Color.Green;
//                    lblError.Text = "medico agregado exitosamente.";
//                }
//                else
//                {
//                    lblError.ForeColor = System.Drawing.Color.Red;
//                    lblError.Text = "Error al agregar medico.";
//                }
//            }
//        }
//        private bool ValidarCampos()
//        {
//            bool esValido = true;
//            lblError.Text = "";
//            lblError.ForeColor = System.Drawing.Color.Red;

//            if (string.IsNullOrWhiteSpace(tbLegajo.Text))
//            {
//                lblError.Text += "El campo Legajo es obligatorio.<br/>";
//                esValido = false;
//            }
//            if (string.IsNullOrWhiteSpace(tbNombre1.Text))
//            {
//                lblError.Text += "El campo Nombre es obligatorio.<br/>";
//                esValido = false;
//            }
//            if (string.IsNullOrWhiteSpace(tbApellido.Text))
//            {
//                lblError.Text += "El campo Apellido es obligatorio.<br/>";
//                esValido = false;
//            }
//            if (string.IsNullOrWhiteSpace(tbDni.Text))
//            {
//                lblError.Text += "El campo DNI es obligatorio y debe contener solo números.<br/>";
//                esValido = false;
//            }
//            if (ddlSexo.SelectedValue == "0")
//            {
//                lblError.Text += "Debe seleccionar un sexo.<br/>";
//                esValido = false;
//            }
//            if (string.IsNullOrWhiteSpace(tbNacionalidad.Text))
//            {
//                lblError.Text += "El campo Nacionalidad es obligatorio.<br/>";
//                esValido = false;
//            }
//            if (!DateTime.TryParse(tbNacimiento.Text, out _))
//            {
//                lblError.Text += "La fecha de nacimiento es obligatoria y debe tener el formato correcto.<br/>";
//                esValido = false;
//            }
//            if (string.IsNullOrWhiteSpace(tbDireccion.Text))
//            {
//                lblError.Text += "El campo Dirección es obligatorio.<br/>";
//                esValido = false;
//            }
//            if (ddlLocalidad.SelectedValue == "0")
//            {
//                lblError.Text += "Debe seleccionar una localidad.<br/>";
//                esValido = false;
//            }
//            if (ddlProvincia.SelectedValue == "0")
//            {
//                lblError.Text += "Debe seleccionar una provincia.<br/>";
//                esValido = false;
//            }
//            if (!System.Text.RegularExpressions.Regex.IsMatch(tbMail.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
//            {
//                lblError.Text += "El correo electrónico no tiene un formato válido.<br/>";
//                esValido = false;
//            }
//            if (string.IsNullOrWhiteSpace(tbTel.Text) || !long.TryParse(tbTel.Text, out _))
//            {
//                lblError.Text += "El campo Teléfono es obligatorio y debe contener solo números.<br/>";
//                esValido = false;
//            }
//            if (string.IsNullOrWhiteSpace(tbUsuario.Text))
//            {
//                lblError.Text += "El campo Usuario es obligatorio.<br/>";
//                esValido = false;
//            }
//            if (string.IsNullOrWhiteSpace(tbContraseña.Text))
//            {
//                lblError.Text += "El campo Contraseña es obligatorio.<br/>";
//                esValido = false;
//            }

//            return esValido;
//        }

//        protected void btnAtras_Click(object sender, EventArgs e)
//        {
//            Server.Transfer("~/Administrador/gestion de medicos/MenuGestionMedicos.aspx");
//        }
//    }
//}

using Dao;
using Entidades;
using Negocio;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using System;

namespace Vistas.Administrador.gestion_de_medicos
{
    public partial class AltaMedico : System.Web.UI.Page
    {

        NegocioProvincia NegocioProvincia = new NegocioProvincia();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["NombreCompleto"] != null)
                {
                    lblNombreUsuario.Text = "Administrador en linea: " + Session["NombreCompleto"].ToString();
                }
                CargarProvincias();
                CargarLocalidades();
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
        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            if (ValidarCampos())
            {
                ENT_medicos medico = new ENT_medicos();
                medico.setLegajo(tbLegajo.Text);
                medico.setDni(tbDni.Text);
                medico.setNombre(tbNombre1.Text);
                medico.setApellido(tbApellido.Text);
                medico.setSexo(ddlSexo.SelectedValue);
                medico.setNacionalidad(tbNacionalidad.Text);
                medico.setFecha_nacimiento(tbNacimiento.Text);
                medico.setDireccion(tbDireccion.Text);
                medico.setIdLocalidad(int.Parse(ddlLocalidad.SelectedValue));
                medico.setIdProvincia(int.Parse(ddlProvincia.SelectedValue));
                medico.setCorreo_electronico(tbMail.Text);
                medico.setTelefono(tbTel.Text);
                medico.setIdEspecialidad(int.Parse(tbEspecialidad.Text));
                medico.setDias_atencion(tbEspecialidad.Text);
                medico.setHorario_inicio(int.Parse(tbHorarioInicioAtencion.Text));
                medico.setHorario_fin(int.Parse(tbHorarioFinAtencion.Text));
                medico.setUsuario(tbUsuario.Text);
                medico.setContrasena(tbContraseña.Text);

                medico.setEstado(true);

                NegocioMedico negociomedico = new NegocioMedico();
                bool resultado = negociomedico.AgregarMedico(medico);

                if (resultado)
                {
                    lblError.ForeColor = System.Drawing.Color.Green;
                    lblError.Text = "medico agregado exitosamente.";
                    limpiarControles();
                }
                else
                {
                    lblError.ForeColor = System.Drawing.Color.Red;
                    lblError.Text = "Error al agregar medico.";
                    limpiarControles();
                }
            }
        }
        private bool ValidarCampos()
        {
            bool esValido = true;
            lblError.Text = "";
            lblError.ForeColor = System.Drawing.Color.Red;
            string dni = tbDni.Text;
            ENT_medicos medicoParaVerificar = new ENT_medicos();
            medicoParaVerificar.setDni(dni);
            DaoMedicos daoMedico = new DaoMedicos();
            if (daoMedico.existeDNI(medicoParaVerificar))
            {
                lblError.ForeColor = System.Drawing.Color.Red;
                lblError.Text = "El DNI ingresado ya está registrado.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(tbLegajo.Text))
            {
                lblError.Text += "El campo Legajo es obligatorio.<br/>";
                esValido = false;
            }
            if (string.IsNullOrWhiteSpace(tbNombre1.Text))
            {
                lblError.Text += "El campo Nombre es obligatorio.<br/>";
                esValido = false;
            }
            if (string.IsNullOrWhiteSpace(tbApellido.Text))
            {
                lblError.Text += "El campo Apellido es obligatorio.<br/>";
                esValido = false;
            }
            if (string.IsNullOrWhiteSpace(tbDni.Text))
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
            if (string.IsNullOrWhiteSpace(tbEspecialidad.Text))
            {
                lblError.Text += "El campo Especialidad es obligatorio.<br/>";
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
            Server.Transfer("~/Administrador/gestion de medicos/MenuGestionMedicos.aspx");
        }

        public void limpiarControles()
        {
            tbLegajo.Text = "";
            tbNombre1.Text = "";
            tbApellido.Text = "";
            tbDni.Text = "";
            ddlSexo.SelectedValue = "0";
            tbNacionalidad.Text = "";
            tbNacimiento.Text = "";
            tbDireccion.Text = "";
            ddlLocalidad.SelectedValue = "0";
            ddlProvincia.SelectedValue = "0";
            tbMail.Text = "";
            tbTel.Text = "";
            tbEspecialidad.Text = "";
            tbDiasAtencion.Text = "";
            tbHorarioInicioAtencion.Text = "";
            tbHorarioFinAtencion.Text = "";
            tbUsuario.Text = "";
            tbContraseña.Text = "";


        }
    }
}