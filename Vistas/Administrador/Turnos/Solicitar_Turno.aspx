<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Solicitar_Turno.aspx.cs" Inherits="Vistas.Paciente.Turnos.Solicitar_Turno" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
    <style type="text/css">
        .auto-style5 {
            width: 100%;
            margin-bottom: 0px;
        }
        
        .auto-style1 {
            background-color: azure;
            height: 42px;
            width: 15%;
            float: left;
            text-align: center;
        }
        
        .auto-style2 {
            background-color: darkgray;
            height: 42px;
            width: 80%;
            float: left;
            text-align: center;
        }
        
        .label {
            background-color: azure; 
            height: 33px; 
            width: 15%; 
            float: left; 
            text-align: right; 
            padding-right: 10px; 
        }
        
        .auto-style4 {
            background-color: darkgray;
            height: 33px;
            width: 80%;
            float: left;
            text-align: left;
        }
        
        .input {
            background-color: darkgray; 
            height: 33px; 
            width: 80%; 
            float: left;
        }
        
        .auto-style6 {
            text-align: center;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        volver a la página:
        <asp:HyperLink ID="hlMedicos" runat="server" NavigateUrl="~/Administrador/Turnos/MenuTurno.aspx">Menu Turno</asp:HyperLink>
        <br />
        <table class="auto-style5">
            <tr>
                <td>
                    <div class="auto-style1"></div>
                    <div class="auto-style2"></div>
                    
                    <!-- DNI -->
                    <div class="label">
                        Ingrese su <strong>DNI</strong> :
                    </div>
                    <div class="auto-style4">
                        <asp:TextBox ID="tbDNI" runat="server" ValidationGroup="Gturnos"></asp:TextBox>
                        &nbsp;&nbsp; <strong>
                            <asp:RequiredFieldValidator ID="rfvDNI" runat="server" ControlToValidate="tbDNI" CssClass="auto-style3" Style="color: #FF0000" ValidationGroup="Gturnos">Ingrese DNI</asp:RequiredFieldValidator>
                        </strong>
                    </div>
                    
                    <!-- Especialidad -->
                    <div class="label">
                        Ingrese <strong>Especialidad</strong> :
                    </div>
                    <div class="auto-style4">
                        <asp:DropDownList runat="server" Height="25px" Width="168px" ID="ddlEspecialidad" 
    OnSelectedIndexChanged="ddlEspecialidad_SelectedIndexChanged" AutoPostBack="True" ValidationGroup="vgTurno">
</asp:DropDownList>
                        &nbsp;&nbsp; <strong>
                            <asp:RequiredFieldValidator ID="rfvEspecialidad" runat="server" ControlToValidate="ddlEspecialidad" CssClass="auto-style3" InitialValue="0" Style="color: #FF0000" ValidationGroup="Gturnos">Ingrese una Especialidad</asp:RequiredFieldValidator>
                        </strong>
                    </div>
                    
                    <!-- Médico -->
                    <div class="label">
                        <asp:Label runat="server" Text="Ingrese" ID="lblIngreseMedico"></asp:Label>
                        <asp:Label runat="server" Text="Médico" ID="lblMedico"></asp:Label>:
                    </div>
                    <div class="input">
                        <asp:DropDownList runat="server" Height="25px" Width="168px" ID="ddlMedico" OnSelectedIndexChanged="ddlMedico_SelectedIndexChanged" AutoPostBack="True" ValidationGroup="Gturnos"></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvMedico" runat="server" ControlToValidate="ddlMedico" CssClass="auto-style3" Font-Bold="true" InitialValue="0" Style="color: #FF0000" ValidationGroup="Gturnos">Seleccione un Médico</asp:RequiredFieldValidator>
                    </div>
                    
                    <!-- Fecha -->
                    <div class="label">
                        <asp:Label runat="server" Text="Ingrese" ID="lblIngreseFecha"></asp:Label>
                        <asp:Label runat="server" Text="Fecha" ID="lblFecha"></asp:Label>:
                    </div>
                    <div class="auto-style4">
                        <asp:TextBox ID="ddlFecha" runat="server" TextMode="Date" ValidationGroup="Gturnos"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvFecha" runat="server" ControlToValidate="ddlFecha" CssClass="auto-style3" Font-Bold="true" InitialValue="0" Style="color: #FF0000" ValidationGroup="Gturnos">Seleccione una Fecha</asp:RequiredFieldValidator>
                    </div>
                    
                    <!-- Horario -->
                    <div class="label">
                        <asp:Label runat="server" Text="Ingrese" ID="Label1"></asp:Label>
                        <asp:Label runat="server" Text="Horario" ID="Label2"></asp:Label>:
                    </div>
                    <div class="auto-style4">
                        <asp:DropDownList runat="server" Height="25px" Width="168px" ID="ddlHorario" ValidationGroup="Gturnos"></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlHorario" CssClass="auto-style3" Font-Bold="true" InitialValue="0" Style="color: #FF0000" ValidationGroup="Gturnos">Seleccione un Horario</asp:RequiredFieldValidator>
                    </div>
                    
                    <!-- Botón Aceptar -->
                    <div class="label">&nbsp;</div>
                    <div class="auto-style4">
                        <asp:Button ID="btnAceptar" runat="server" OnClick="btnAceptar_Click" Text="Aceptar" ValidationGroup="Gturnos" />
                    </div>
                    
                    <div class="label">&nbsp;</div>
                </td>
            </tr>
            
            <!-- GridView -->
            <tr>
                <td>
                    <div class="auto-style6">
                        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" AutoGenerateSelectButton="True" BackColor="White" BorderColor="#3366CC" BorderStyle="None" BorderWidth="1px" CellPadding="4" OnSelectedIndexChanging="GridView1_SelectedIndexChanging">
                            <Columns>
                                <asp:TemplateField HeaderText="Descripcion Especialidad">
                                    <ItemTemplate>
                                        <asp:Label ID="lbDescripcionEspecialidad" runat="server" Text='<%# Bind("Descripcion_especialidad") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="idEspecialidad">
                                    <ItemTemplate>
                                        <asp:Label ID="lbIdEspecialidad" runat="server" Text='<%# Bind("idEspecialidad") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Legajo Medico">
                                    <ItemTemplate>
                                        <asp:Label ID="lbLegajo" runat="server" Text='<%# Bind("legajo") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Nombre Medico">
                                    <ItemTemplate>
                                        <asp:Label ID="lbNombreMedico" runat="server" Text='<%# Bind("nombre") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Apellido Medico">
                                    <ItemTemplate>
                                        <asp:Label ID="lbApellidoMedico" runat="server" Text='<%# Bind("apellido") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Correo Electronico">
                                    <ItemTemplate>
                                        <asp:Label ID="lbCorreoElectronico" runat="server" Text='<%# Bind("correo_electronico") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Dias Atencion">
                                    <ItemTemplate>
                                        <asp:Label ID="lbDiasAtencion" runat="server" Text='<%# Bind("dias_atencion") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                
                                <asp:TemplateField HeaderText="Horario Inicio">
                                    <ItemTemplate>
                                        <asp:Label ID="lbHorarioInicio" runat="server" Text='<%# Bind("horario_inicio") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Horario Fin">
                                    <ItemTemplate>
                                        <asp:Label ID="lbHorarioFin" runat="server" Text='<%# Bind("horario_fin") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                
                            </Columns>
                            <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
                            <HeaderStyle BackColor="#003399" Font-Bold="True" ForeColor="#CCCCFF" />
                            <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="Left" />
                            <RowStyle BackColor="White" ForeColor="#003399" />
                            <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
                            <SortedAscendingCellStyle BackColor="#EDF6F6" />
                            <SortedAscendingHeaderStyle BackColor="#0D4AC4" />
                            <SortedDescendingCellStyle BackColor="#D6DFDF" />
                            <SortedDescendingHeaderStyle BackColor="#002876" />
                        </asp:GridView>
                    </div>
                    <asp:Label ID="LabelError" runat="server" CssClass="auto-style3"></asp:Label>
                    <br />
                    <asp:Label ID="lblNombreUsuario" runat="server"></asp:Label>
                    <br />
                    <asp:Label ID="lblTurnos" runat="server" CssClass="auto-style3"></asp:Label>
                    <br />
                </td>
            </tr>
        </table>
    </form>
</body>
</html>

