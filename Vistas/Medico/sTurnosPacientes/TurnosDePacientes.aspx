<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TurnosDePacientes.aspx.cs" Inherits="Vistas.medicos.TurnosDePacientes" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
    <style type="text/css">
        .auto-style1 {
            text-decoration: underline;
        }
        .auto-style2 {
            text-decoration: none;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            volver a la pagina :
            <asp:HyperLink ID="hlMedicos" runat="server" NavigateUrl="~/medicos/medicos.aspx">medicos</asp:HyperLink>
            <br />
            <br />
            Todos los Pacientes con <strong><span class="auto-style1">Turno<br />
            <br />
            </span></strong>Pacientes con <span class="auto-style1"><strong>Turno Atendido</strong></span> ---&gt; <span class="auto-style1">
            <asp:HyperLink ID="hlPacientesAtendidos" runat="server" NavigateUrl="~/Medicos/TurnosPacientes/TurnosDePacientesAtendidos.aspx" CssClass="auto-style2">Pacientes Atendidos</asp:HyperLink>
            <strong>
            <br />
            <br />
            Filtros<br />
            </strong>
            </span>Ingrese Id Turno : <span class="auto-style1">
            <asp:DropDownList ID="ddlIdTurno" runat="server">
            </asp:DropDownList>
            <strong>
            <br />
            </strong></span>Ingrese Legajo Medico : <strong><span class="auto-style1">
            <asp:DropDownList ID="ddlLegajoMedico" runat="server">
            </asp:DropDownList>
            <br />
            </span></strong>Ingrese Especialidad : <span class="auto-style1"><strong>
            <asp:DropDownList ID="ddlEspecialidad" runat="server">
            </asp:DropDownList>
            <br />
            </span>
            </strong>Ingrese dni Paciente :
            <asp:DropDownList ID="ddlPaciente" runat="server">
            </asp:DropDownList>
            <strong>
            <span class="auto-style1">
            <br />
            <br />
            <br />
            <asp:Button ID="btnFiltros" runat="server" Text="Aplicar Filtros" OnClick="btnFiltros_Click" />
            <br />
            </span>
            </strong><br />
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" AutoGenerateSelectButton="True" BackColor="White" BorderColor="#3366CC" BorderStyle="None" BorderWidth="1px" CellPadding="4" OnSelectedIndexChanging="GridView1_SelectedIndexChanging">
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
            <br />
            <br />
            <br />
            <br />
        </div>
    </form>
</body>
</html>
