<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="juntas_crud.aspx.cs" Inherits="meetings.aspx.juntas_crud" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <link rel="stylesheet" type="text/css" href='../css/jquery-ui4.css' />
    <style type="text/css">
    body
    {
        font-family:Arial;
        font-size:smaller;
    }   



    #losobjetivos {
        height: auto;
    }

    /*
    td{
        border:black thin solid;
        max-width:50%;
    }

    #tablota{
        width:100%;
        table-layout:fixed;
    }*/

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
    <script type="text/javascript" src="../js/jquery-1.11.3.min.js"></script>
    <script type="text/javascript" src="../js/jquery-ui4.js"></script>
    <script type="text/javascript" src="../js/filters.js"></script>
    <script type="text/javascript">
        var x;
        x = $(document);
        x.ready(def_eventos);

        function def_eventos() {
            var i, ped, departamento;

            $("#box").keyup(function () {
                $.uiTableFilter($('#tablaobj'), this.value);
            });

            $("#tablaobj").attr("style", "border-collapse:collapse;");
            $("#ventana1").attr("width", (((screen.width) * 40) / 100));
            $("#ventana1").attr("height", ((screen.height * 45) / 100));
            //$("#losobjetivos").attr("style", "background-color:red;width:" + (((screen.width) * 40) / 100) + "px;height:" + (((screen.height * 47) / 100)-20) + "px;");
            $("#global").attr("style", "background-color:white;overflow-y: scroll;width:" + (((screen.width) * 40) / 100) + "px;height:" + (((screen.height * 45) / 100) - 15) + "px;");

            $("[id^='datepicker']").datepicker({ dateFormat: 'dd/mm/yy', showAnim: "drop", showButtonPanel: true, currentText: "Fecha de Hoy", closeText: "Cerrar" });
            $("[id^='datepicker']").css({ "width": "75px" });

            for (i = 1; i < 25; i++) {

                if (i < 10) ped = "0";
                else ped = "";

                $("#hora1").append($('<option>', {
                    value: ped + i,
                    text: ped + i
                }));
            }

            for (i = 0; i < 60; i++) {

                if (i < 10) ped = "0";
                else ped = "";

                $("#minuto1").append($('<option>', {
                    value: ped + i,
                    text: ped + i
                }));
            }

            $("#ddl1").change(function () {
                departamento = $("#ddl1").val();
                if (departamento == "F&I") departamento = "FandI";
                $("#ventana1").attr("src", "depto_participantes.aspx?idadmin=" + $("#idadmin").val() + "&dpto=" + departamento);
            });

            departamento = $("#ddl1").val();
            if (departamento == "F&I") departamento = "FandI";
            $("#ventana1").attr("src", "depto_participantes.aspx?idadmin=" + $("#idadmin").val() + "&dpto=" + departamento);

            switch ($("#cmd").val()) {
                case "nuevo": $("#boton2").attr("value", "agregar"); break;
                case "editar": $("#boton2").attr("value", "Editar"); break;
            }
        }

        function act_boton() {
            var pegado = "";

            /*switch ($("#boton2").attr("value")) {
                case "Agregar": if (chekeo(true)) { return; } $("#cmd").val("nuevo"); break;
                case "Editar": if (chekeo(false)) { return; } $("#cmd").val("editar"); break;
            }*/

            if ($.trim($("#datepicker1").val()) == "") {
                alert("Ingresar Fecha de la Junta");
                return;
            }
            $("#fecha1").val($.trim($("#datepicker1").val()));
            $("#horas").val($.trim($("#hora1").val()) + ":" + $.trim($("#minuto1").val()));

            $("input:checkbox:checked").each(function () {
                //alert($("#o" + $(this).val()).text());
                pegado += $("#o" + $(this).val()).text() + "%#";
            });

            //alert(pegado);
            $("#objetivos").val(pegado);
            document.forms[0].submit();
        }


        function chekeo(quien) {
            if (quien) {
                if ($.trim($("#t1").val()) == "" || $.trim($("#t2").val()) == "" || $.trim($("#t3").val()) == "" || $.trim($("#t5").val()) == "") { alert("Todos Los campos son requeridos."); return true; }
            }
            else {
                if ($.trim($("#t1").val()) == "" || $.trim($("#t2").val()) == "" || $.trim($("#t3").val()) == "") { alert("Todos Los campos son requeridos."); return true; }
            }
            if (!email_val($.trim($("#t2").val()))) { alert("Correo no válido."); return true; }
            /////if (chk_int($.trim($("#t3").val()))) { alert("Agencia:sólo numero entero."); return true; }
            return false;
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:HiddenField ID="cmd" runat="server" />
        <asp:HiddenField ID="idcrud" runat="server" />
        <asp:HiddenField ID="idadmin" runat="server" />
        <asp:HiddenField ID="id_" runat="server" />
        <asp:HiddenField ID="marca" runat="server" />
        <asp:HiddenField ID="agencia" runat="server" />
        <asp:HiddenField ID="participantes" runat="server" />
        <asp:HiddenField ID="objetivos" runat="server" />
        <asp:HiddenField ID="fecha1" runat="server" />
        <asp:HiddenField ID="horas" runat="server" />

        <asp:Panel ID="snuevo" runat="server">
         <center>
         <asp:Label ID="laberror" runat="server"></asp:Label>
             <table id="tablota" cellspacing="1" cellpadding="3" border="1" style="border-collapse: collapse;">
                 <tr>
                     <td colspan="2" align="center">
                         <b>[AGENDAR JUNTA]</b>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                         Fecha:&nbsp;<input type="text" id="datepicker1" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                         Hora:&nbsp;<select id="hora1" class="skin"></select>&nbsp;:&nbsp;<select id="minuto1" class="skin"></select>&nbsp;Hrs.
                     </td>
                 </tr>
                 <tr style="vertical-align:top">
                     <td align="center">                         
                         <b>PARTICIPANTES</b>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:DropDownList ID="ddl1" runat="server" AutoPostBack="false"></asp:DropDownList><br /><br /><br />
                              <iframe id="ventana1" style="background-color:white;" scrolling="yes" frameborder="0"></iframe>
                     </td>
                     <td>                         
                         <center><table><tr><td><b>OBEJETIVOS</b>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</td><td><div id="quick"><div id="caja"><input id="box" name="box" type="text" /></div></div></td></tr></table></center>
                         <div id="global"><asp:Panel ID="losobjetivos" ScrollBars="Auto" runat="server"></asp:Panel></div>
                     </td>
                 </tr>
             </table>
         <input id="boton2" type="button" onclick="act_boton();" />
         </center>             
         </asp:Panel>


    </form>
</body>
</html>