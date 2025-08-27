<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="Tp4Lp3Clase01.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            Apellido
            <asp:TextBox ID="tbApellido" runat="server" Width="170px"></asp:TextBox>
            <br />
            Nombre <asp:TextBox ID="tbNombre" runat="server" Width="170px"></asp:TextBox>
            <br />
            Estado Civil<asp:RadioButton ID="RadioButton1" runat="server" GroupName="radios" Text="Soltero" />
            <asp:RadioButton ID="RadioButton2" runat="server" GroupName="radios" Text="Casado" />
            <br />
            Fecha Nacimiento
            <asp:TextBox ID="tbNacimiento" runat="server" TextMode="Date"></asp:TextBox>
            <br />
            Nivel Educativo
            <asp:CheckBox ID="CheckBox1" runat="server" Text="Secundaria" />
            <asp:CheckBox ID="CheckBox2" runat="server" Text="Terciaria" />
            <asp:CheckBox ID="CheckBox3" runat="server" Text="Universitaria" />
            <br />
            Pais de origen
            <asp:DropDownList ID="DropDownList1" runat="server" AutoPostBack="True" Height="16px" OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged" Width="205px">
            </asp:DropDownList>
            <br />
            <asp:ListBox ID="ListBox1" runat="server" SelectionMode="Multiple" Width="283px"></asp:ListBox>
            <br />
            <asp:Label ID="Label1" runat="server"></asp:Label>
            <br />
            <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Button" />
        </div>
    </form>
</body>
</html>
