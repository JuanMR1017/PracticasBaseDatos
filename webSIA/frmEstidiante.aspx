<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="frmEstidiante.aspx.cs" Inherits="webSIA.frmEstidiante" %>

<!DOCTYPE html>
<script runat="server">

    protected void txtCodi_TextChanged(object sender, EventArgs e)
    {

    }
</script>


<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Maestro de Estudiante</title>
    <style type="text/css">
        .auto-style1 {
            width: 96%;
            border-style: solid;
            border-width: 3px;
        }
        .auto-style2 {
            height: 36px;
            text-align: center;
            font-size: x-large;
        }
        .auto-style3 {
            height: 38px;
        }
        .auto-style4 {
            text-align: right;
            height: 38px;
        }

        .centrarTexto {
            text-align: center;
        }
        .auto-style5 {
            width: 30%;
            height: 15px;
        }
        .auto-style6 {
            height: 15px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <table align="center" cellpadding="3" cellspacing="3" class="auto-style1">
                <tr>
                    <td class="auto-style2" colspan="2" style="background-color: #C0C0C0"><strong>Maestro de Estudiante</strong></td>
                </tr>
                <tr>
                    <td class="auto-style5"></td>
                    <td class="auto-style6"></td>
                </tr>
                <tr>
                    <td class="auto-style3" style="text-align: right"><strong>Carné</strong>:</td>
                    <td class="auto-style3">
                        <asp:TextBox ID="txtCodi" runat="server" OnTextChanged="txtCodi_TextChanged"></asp:TextBox>
                        <asp:ImageButton ID="ibtnBusc" runat="server" ImageUrl="~/imagen/Buscar.jpg" OnClick="ibtnBusc_Click" />
                    </td>
                </tr>
                <tr>
                    <td style="font-weight: 700; text-align: right">Programa:</td>
                    <td>
                        <asp:DropDownList ID="ddlProg" runat="server" Width="895px">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style4"><strong>Nro.Doc:</strong></td>
                    <td class="auto-style3">
                        <asp:TextBox ID="txtNDoc" runat="server" OnTextChanged="txtNDoc_TextChanged" ></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td style="font-weight: 700; text-align: right" class="auto-style3">Tipo.Doc:</td>
                    <td class="auto-style3">
                        <asp:DropDownList ID="ddlTDoc" runat="server" Width="895px">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td style="font-weight: 700; text-align: right">Nombre:</td>
                    <td>
                        <asp:TextBox ID="txtNomb" runat="server" Width="888px"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td style="font-weight: 700; text-align: right">Apellido:</td>
                    <td>
                        <asp:TextBox ID="txtApel" runat="server" Width="887px"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>&nbsp;</td>
                    <td>
                        <asp:CheckBox ID="chkActi" runat="server" Text="Activo" TextAlign="Left" />
                    </td>
                </tr>
                <tr>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                </tr>
                <tr>
                    <td style="font-weight: 700; text-align: right">observaciones:</td>
                    <td>
                        <asp:TextBox ID="txtObse" runat="server" Rows="3" TextMode="MultiLine" Width="888px"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td style="font-weight: 700; text-align: right">&nbsp;</td>
                    <td>&nbsp;</td>
                </tr>
                <tr>
                    <td colspan="2" style="text-align: center">
                        <asp:Menu ID="mnuOpci" runat="server" Orientation="Horizontal" Width="98%" style="text-align: right; margin-bottom: 0px;" CssClass="centrarTexto" DynamicHorizontalOffset="2" Font-Bold="True" RenderingMode="Table" StaticSubMenuIndent="16px" OnMenuItemClick="mnuOpci_MenuItemClick">
                            <Items>
                                <asp:MenuItem Text="Buscar" Value="opcBusc"></asp:MenuItem>
                                <asp:MenuItem Text="Agregar" Value="opcAgre"></asp:MenuItem>
                                <asp:MenuItem Text="Modificar" Value="opcModi"></asp:MenuItem>
                                <asp:MenuItem Text="Grabar" Value="opcGrab"></asp:MenuItem>
                                <asp:MenuItem Text="Cancelar" Value="opcCanc"></asp:MenuItem>
                            </Items>
                            <StaticHoverStyle BackColor="#FF6600" BorderColor="#CC0099" BorderStyle="Dotted" BorderWidth="2px" Font-Size="Smaller" />
                            <StaticMenuItemStyle HorizontalPadding="20px" />
                        </asp:Menu>
                    </td>
                </tr>
                <tr>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                </tr>
                <tr>
                    <td colspan="2" style="text-align: center">
                        <asp:Label ID="lblMsj" runat="server" BackColor="Red" style="font-weight: 700; text-align: center" Text="Label"></asp:Label>
                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
