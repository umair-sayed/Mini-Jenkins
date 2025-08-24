<%@ Page Language="vb" AutoEventWireup="false" CODEBEHIND="Login.aspx.vb" Inherits="GitSyncAndBuild.login" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
<title>Mini Jenkins</title>
<link rel="stylesheet" href="Styles/Site.css" />
</head>
    <layouttemplate>
        <div class="box">
        <asp:Image ID="imgTCSlogo" runat="server" ImageUrl="~/Images/tcs.png" 
               style="/* height: 151px; *//* width: 100px; *//* margin-top: 50%; */display: block;margin-left: auto;margin-right: auto;width: 80%;padding-top: 50px"/>
            <div class="content">
                <h1>
                    Mini Jenkins</h1>
                    <form id="form1" runat="server">
                <asp:textbox class="field" placeholder="IDT Username" id="txtUserName" runat="server" 
                        ></asp:textbox>
                <asp:button class="btn" id="LoginButton" runat="server" commandname="Login"  text="GIT BUILD AND SYNC" validationgroup="Login1"></asp:button>
                    <div id="headerdiv">
   <asp:Button CLASS="BUTTON BUTTON1"  ID="Button3" runat="server" CssClass="btn waves-effect waves-light" Text="CHECK BUILD STATUS" />
<asp:Button CLASS="BUTTON BUTTON2" ID="Button4" runat="server" CssClass="btn waves-effect waves-light" Text="UAT SERVER PASSKEY" />
         </div>
                        <br>

                <asp:literal id="FailureText2" runat="server" enableviewstate="False"></asp:literal>
                <center>
 <%--   <asp:Button ID="btnShowPopup" runat="server" Text="Show Popup" OnClick="ShowPopup"
        CssClass="btn btn-info btn-lg" />--%>
</center>
<!-- Bootstrap -->
<script type="text/javascript" src='https://ajax.aspnetcdn.com/ajax/jQuery/jquery-1.8.3.min.js'></script>
<script type="text/javascript" src='https://cdnjs.cloudflare.com/ajax/libs/twitter-bootstrap/3.0.3/js/bootstrap.min.js'></script>
<link rel="stylesheet" href='https://cdnjs.cloudflare.com/ajax/libs/twitter-bootstrap/3.0.3/css/bootstrap.min.css'
    media="screen" />
<!-- Bootstrap -->
<!-- Modal Popup -->
<div id="MyPopup" class="modal fade" role="dialog">
    <div class="modal-dialog">
        <!-- Modal content-->
        <div class="modal-content">
            <div class="modal-header">
                <button type="button" class="close" data-dismiss="modal">
                    &times;</button>
                <h4 class="modal-title">
                </h4>
            </div>
            <div class="modal-body">
            </div>
            <div class="modal-footer">
                <button type="button" class="btn btn-danger" data-dismiss="modal">
                    Close</button>
            </div>
        </div>
    </div>
</div></div>
        <script>
            function ShowPopup(title, body) {
                $("#MyPopup .modal-title").html(title);
                $("#MyPopup .modal-body").html(body);
                $("#MyPopup").modal("show");
            }
</script>
       <%-- <script>
            function Hi
            {<script>window.location.href='/Webform2.aspx';</script>}
</script>--%></form>
        </div>
    </layouttemplate>
</html>
