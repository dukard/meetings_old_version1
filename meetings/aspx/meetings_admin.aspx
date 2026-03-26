<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="meetings_admin.aspx.cs" Inherits="meetings.aspx.meetings_admin" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>    
    <link rel="stylesheet" type="text/css" href='../css/jquery-ui4.css' />
    <style type="text/css">
    body
    {
        font-family:Arial;
        font-size:smaller;
    }   
    </style>
    <script type="text/javascript" src="../js/jquery-1.11.3.min.js"></script>
    <script type="text/javascript" src="../js/jquery-ui4.js"></script>
    <script type="text/javascript">
        var x;
        x = $(document);
        x.ready(def_eventos);

        function def_eventos() {
            $("#tabs").tabs();
            $("#tabs").show();
            $("#tabs").tabs("option", "active", 0);
            $("#ventana1").attr("width", (((screen.width) * 92) / 100));
            $("#ventana1").attr("height", ((screen.height * 75) / 100));
            $("#ventana2").attr("width", (((screen.width) * 92) / 100));
            $("#ventana2").attr("height", ((screen.height * 75) / 100));
            $("#ventana3").attr("width", (((screen.width) * 92) / 100));
            $("#ventana3").attr("height", ((screen.height * 75) / 100));
            //var cadena = "?seccion=uno&rango=" + str.replace(/\//g, "!") + "&marcas=" + $("#marcs").val() + "&depto=" + $('input:radio[name=depto]:checked').val();
            var cadena = "?idadmin=" + $("#idadmin").val();
            $("#ventana1").attr("src", "juntas.aspx" + cadena);
            $("#ventana2").attr("src", "participantes.aspx" + cadena);
            $("#ventana3").attr("src", "objetivos.aspx" + cadena);
            
        }

    </script>
</head>
<body>
    <form id="form1" runat="server">
    <asp:HiddenField ID="idadmin" runat="server" />


    <div id="tabs">
    <ul>
    <li><a href="#tabs-1">Juntas</a></li>
    <li><a href="#tabs-2">Participantes</a></li>
    <li><a href="#tabs-3">Objetivos</a></li>
    </ul>

    <div id="tabs-1"><iframe id="ventana1" scrolling="auto" frameborder="0"></iframe></div>
    <div id="tabs-2"><iframe id="ventana2" scrolling="auto" frameborder="0"></iframe></div>
    <div id="tabs-3"><iframe id="ventana3" scrolling="auto" frameborder="0"></iframe></div>
    </div>


    </form>
</body>
</html>
