<%--<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Cancelar_Turno.aspx.cs" Inherits="Vistas.Administrador.Turnos.Cancelar_Turno" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
    <style type="text/css">

    

        .auto-style5 {
            width: 100%;
        }
        
        .auto-style1 {
            text-decoration: underline;
        }
        .auto-style2 {
            text-decoration: none;
        }
    

        .label {
            background-color: azure; 
            height: 33px; 
            width: 15%; 
            float: left; 
            text-align: right; /* Alinea el texto a la derecha */
            padding-right: 10px; /* Espacio entre el texto y el borde derecho */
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
        </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            volver a la pagina :
        <asp:HyperLink ID="hlMedicos" runat="server" NavigateUrl="~/Administrador/Turnos/MenuTurno.aspx">Menu Turnos</asp:HyperLink>
            <br />
            <br />
            <table class="auto-style5">
                <tr>
                    <td>
                        <div class="auto-style1">
                        </div>
                        <div class="auto-style2">
                        </div>
                        <div class="label">
                            Ingrese su DNI : </div>
                        <div class="auto-style4">
                            <asp:TextBox ID="tbDNI" runat="server"></asp:TextBox>
                            &nbsp;&nbsp; <strong>
                            <asp:RequiredFieldValidator ID="rfvDNI" runat="server" ControlToValidate="tbDNI" CssClass="auto-style3" style="color: #FF0000">Ingrese DNI</asp:RequiredFieldValidator>
                            </strong>
                        </div>
        <!-- Limpia los flotantes -->
        
                        <div class="label">
                            &nbsp;</div>
                        <div class="auto-style4">
                        </div>
        <!-- Limpia los flotantes -->

                        <strong><span class="auto-style1">
                        <asp:Button ID="btnFiltros0" runat="server" OnClick="btnFiltros_Click" Text="Aplicar Filtros" />
                        </span></strong>
                        <br />
                        <br />
                        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" AutoGenerateSelectButton="True" BackColor="White" BorderColor="#3366CC" BorderStyle="None" BorderWidth="1px" CellPadding="4" OnSelectedIndexChanging="GridView1_SelectedIndexChanging" OnSelectedIndexChanged="GridView1_SelectedIndexChanged">
                            <Columns>
                                <asp:TemplateField HeaderText="id Turno">
                                    <ItemTemplate>
                                        <asp:Label ID="lb_it_IdTurno" runat="server" Text='<%# Bind("idTurno") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Especialidad">
                                    <ItemTemplate>
                                        <asp:Label ID="lb_it_Especialidad" runat="server" Text='<%# Bind("especialidad") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Medico Legajo">
                                    <ItemTemplate>
                                        <asp:Label ID="lb_it_Medico_Legajo" runat="server" Text='<%# Bind("medico_legajo") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Dia">
                                    <ItemTemplate>
                                        <asp:Label ID="lb_it_Dia" runat="server" Text='<%# Bind("dia") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Horario">
                                    <ItemTemplate>
                                        <asp:Label ID="lb_it_Horario" runat="server" Text='<%# Bind("horario") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="DNI del Paciente">
                                    <ItemTemplate>
                                        <asp:Label ID="lb_it_Paciente_Dni" runat="server" Text='<%# Bind("paciente_dni") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Atendido">
                                    <ItemTemplate>
                                        <asp:Label ID="lb_it_Atendido" runat="server" Text='<%# Bind("Atendido") %>'></asp:Label>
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
                        <br />
                        <br />
                        <br />
                        <br />
                        <asp:Label ID="LabelError" runat="server" CssClass="auto-style3"></asp:Label>
                        <asp:Label ID="lblNombreUsuario" runat="server"></asp:Label>
                    </td>
                </tr>
            </table>
            <strong><span class="auto-style1">
            <br />
            <br />
            
            <br />
            </span></strong>
            <br />
            <br />
            <br />
            <br />
            <br />
            <br />
            <br />
            <br />
            <br />
        </div>
    </form>
</body>
</html>--%>
