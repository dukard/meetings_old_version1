<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="acuerdos.aspx.cs" Inherits="meetings.aspx.acuerdos" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <style type="text/css">
    body
    {
        font-family:Arial;
        font-size:smaller;
    } 
    </style>
    <title></title>
    <script type="text/javascript" src="../js/jquery-1.11.3.min.js"></script>
    <script type="text/javascript">
        var x;
        x = $(document);
        x.ready(def_eventos);

        function def_eventos() {
            $("#tacuerdos").width((((screen.width) * 75) / 100));
            $("#tacuerdos").height(300);
        }

        function update_acuerdos() {
            $("#cmd").val("nuevo");
            document.forms[0].submit();
        }


    </script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:HiddenField ID="cmd" runat="server" />
        <asp:HiddenField ID="idjunta" runat="server" />

        <asp:Panel ID="contenedor" runat="server">
            <center>
                <h3>[Acuerdos]</h3><br />
                <asp:TextBox ID="tacuerdos" runat="server" MaxLength="2000" TextMode="MultiLine"></asp:TextBox></asp:TextBox><br />
                <input id="bacuerdos" value="Guardar" type="button" onclick="update_acuerdos();" />
            </center>
        </asp:Panel>
            
    </form>
</body>
</html>
