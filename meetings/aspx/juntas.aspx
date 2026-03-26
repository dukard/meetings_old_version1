<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="juntas.aspx.cs" Inherits="meetings.aspx.juntas" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>       
    <link rel="stylesheet" type="text/css" href="../css/estilo_popup2.css"  />
    <style type="text/css">
    body
    {
        font-family:Arial;
        font-size:smaller;
    }   
    
    #quick
    {
    position:relative;
    background-image: url('../img/quick.png');
    background-size: cover;
    background-size: 100% 100%;
    width:204px;
    height:48px;
    /*background-attachment: fixed;*/
    }
    
    #caja
    {
        position:absolute;
        top:13px;
        left:58px;
    }
    
    #box
    {
        border:none;
        width:118px;
        height:18px;
    }

    </style>
    <title></title>
    <script type="text/javascript" src="../js/jquery.min.js"></script>
    <script type="text/javascript" src="../js/plugin_popup.js"></script>
    <script type="text/javascript" src="../js/filters.js"></script>
    <script type="text/javascript">
        var x;
        x = $(document);
        x.ready(def_eventos);

        function def_eventos() {

            $("#box").keyup(function () {
                $.uiTableFilter($('#gv'), this.value);
            });

            $("#pan1").attr("width", (((screen.width) * 95) / 100));
            $("#pan1").attr("height", ((screen.height * 70) / 100));
            $("#ventana").attr("width", (((screen.width) * 85) / 100));
            $("#ventana").attr("height", ((screen.height * 60) / 100));
            otravez();
            $("#gv").attr("style", "border-collapse:collapse;");
            $("[id^='gv_nek0']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:30px;");
            $("[id^='gv_nek1']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:80px;");
            $("[id^='gv_nek2']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:200px;");
            $("[id^='gv_nek3']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:100px;");
            $("[id^='gv_nek4']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:100px;");
            $("[id^='gv_nek5']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:100px;");
            $("[id^='gv_nek6']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:100px;");
            //$("[id^='gv_nek8']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:200px;");
            //$("[id^='gv_nek9']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:100px;");
            $("#larow").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#380865;color:#FFFFFF");
            $("#encab0").attr("style", "font-size:15px;background-color:#FFFFFF;color:#FFFFFF");
            $("[class^='hor']").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;");
            $("[class^='hor']").hover(estilo1, estilo2);
            ////$("#pan1").attr("style", "width:" + ($("#gv").width() + 25) + "px;height:" + (screen.height - 220).toString() + "px;overflow:auto;");
            $("#pan1").attr("width", (((screen.width) * 95) / 100));
            $("#pan1").attr("height", ((screen.height * 80) / 100));
            ocultar();
            $("#pan3").show();
            $("[id^='pop']").hover(po1, po2);

            $("[class^='hor']").contextMenu({ menu: 'myMenu' }, function (action, el, pos) {
                switch (action) {
                    case "New": nuevo(); break;
                    case "Acuerdos": acuerdos($.trim($(el).children(":eq(0)").text())); break;
                    case "Pdetrabajo": plandetrabajo($.trim($(el).children(":eq(0)").text()), $.trim($(el).children(":eq(1)").text())); break;
                    case "quit": break;
                }
            }
            );
        }

        function nuevo() {
            ocultar();
            $("#pan2").show();
            $("#ventana").attr("src", "juntas_crud.aspx?cmd=nuevo&idadmin=" + $("#idadmin").val() + "&idcrud=");
        }

        function acuerdos(idjunta) {
            ocultar();
            $("#pan2").show();
            $("#ventana").attr("src", "acuerdos.aspx?idjunta=" + idjunta);
        }

        function plandetrabajo(idjunta, idadmin) {
            ocultar();
            $("#pan2").show();
            $("#ventana").attr("src", "plandetrabajo.aspx?idjunta=" + idjunta + "&idadmin=" + idadmin);
        }

        function regresar() {
            document.forms[0].submit();
        }

        function ocultar() {
            $("#boton").hide();
            $("#pan2").hide();
            $("#pan3").hide();
        }

        function otravez() {
            var i;

            i = 0;
            $("#gv tr").each(function () {
                if (i > 0) {
                    $(this).attr("id", $.trim($(this).children(":eq(0)").text()) + "_" + i);
                    $(this).attr("class", "hor" + i);
                    $(this).children(":first").attr("id", "ver" + i);
                }
                else {
                    $(this).attr("id", "encab0");
                }
                i++;
            }
            );
        }

        function estilo1() {
            $("#" + $(this).attr("id")).attr("style", "font-size:15px;font-weight: bold;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#DBBCF8;cursor:pointer;");
        }

        function estilo2() {
            $("#" + $(this).attr("id")).attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;cursor:default;");
        }

        function po1() {
            var id = $(this).attr("id");
            switch (id) {
                case "pop1": $("#" + id).attr("src", "../img/3b.png"); break;
                case "pop2": $("#" + id).attr("src", "../img/8b.png"); break;
                case "pop3": $("#" + id).attr("src", "../img/9b.png"); break;
            }
            $("#" + id).animate({ opacity: 1.0 }, 500);
        }

        function po2() {
            var id = $(this).attr("id");
            switch (id) {
                case "pop1": $("#" + id).attr("src", "../img/3a.png"); break;
                case "pop2": $("#" + id).attr("src", "../img/8a.png"); break;
                case "pop3": $("#" + id).attr("src", "../img/9a.png"); break;
            }
            $("#" + id).animate({ opacity: 0.3 }, 500);
            $("#" + id).attr("style", "-ms-filter:'progid:DXImageTransform.Microsoft.Alpha(Opacity=30)';filter: alpha(opacity=30);-moz-opacity:0.3;-khtml-opacity: 0.3;opacity: 0.3;");
        }

    </script>
</head>
<body>
    <form id="form1" runat="server">        
        <asp:HiddenField ID="idadmin" runat="server" />        
        <asp:Panel ID="pan3" runat="server">
          <center>
          <table>
          <tr>
          <td>
          <div id="quick"><div id="caja"><input id="box" name="box" type="text" /></div></div><br />
          <table cellspacing="1" id="latabla" style="border-collapse:collapse;">
	      <tr id="larow">
          <th align="left" width="40">Id</th>
          <th align="left" width="90">IdAdmin</th>
          <th align="left" width="200">Departamento</th>
          <th align="left" width="100">Fecha Junta</th>
          <th align="left" width="100">Hora Junta</th>
          <th align="left" width="110">Fecha</th>
          <th align="left" width="100">Hora</th>
		  </tr>
          </table>       
          <asp:Panel ID="pan1" runat="server">
             <asp:GridView ID="gv" runat="server" GridLines="None" onrowdatabound="data_enlace"></asp:GridView>
          </asp:Panel>
          </td>
          </tr>
          </table>
          </center>
        </asp:Panel>
        <asp:Panel ID="pan2" runat="server">
            <center>
            <iframe id="ventana" scrolling="no" frameborder="0"></iframe><br /><br />
            <input id="bregresar" value="Regresar / Cancelar" type="button" onclick="regresar();" />
            </center>
        </asp:Panel>
        



        <ul id="myMenu" class="contextMenu">
			<li class="New"><a href="#New"><img id="pop1" src="../img/3a.png" border="0" alt="" /></a></li>
            <li class="Acuerdos"><a href="#Acuerdos"><img id="pop2" src="../img/8a.png" border="0" alt="" /></a></li>
            <li class="Pdetrabajo"><a href="#Pdetrabajo"><img id="pop3" src="../img/9a.png" border="0" alt="" /></a></li>
        </ul>
    </form>
</body>
</html>
