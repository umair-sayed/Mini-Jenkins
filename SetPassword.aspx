<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="SetPassword.aspx.vb" Inherits="GitSyncAndBuild.SetPassword" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <link rel="Shortcut Icon" href="images/favicon-32x32.png">
 <%--   <link rel="stylesheet" href="Styles/Site.css" />--%>
    <title>Git Sync and Build</title>
    <link href="CSS/GitBuidAndSync.css" rel="stylesheet" />
    <style>

        .build-success {
            border: 2px solid darkgreen;
            color: limegreen;
        }
        .build-Partialsuccess {
            border: 2px solid yellow;
            color: #FFBF00;
        }
        .build-failure {
            border: 2px solid red;
            color: red;
        }
        .bad-dev {
            border: 2px solid blue;
            color: blue;
        }
        /* Ensure dropdowns are visible */
        select {
            display: block;
            margin-bottom: 10px;
        }
        
    </style>
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/1.6.0/jquery.min.js"></script>
    <script src="https://ajax.googleapis.com/ajax/libs/jqueryui/1.8.12/jquery-ui.min.js"></script>
    <script type="text/javascript">
        function refreshPageAfterDelay() {
            setTimeout(function () {
                window.location.reload();
            }, 5000); // 5000 milliseconds = 5 seconds
        }
    </script>
        <script>
            function ShowPopup(title, body) {
                $("#MyPopup .modal-title").html(title);
                $("#MyPopup .modal-body").html(body);
                $("#MyPopup").modal("show");
            }
</script>    <script>
                 function ShowPopup(title, body) {
                     $("#MyPopup .modal-title").html(title);
                     $("#MyPopup .modal-body").html(body);
                     $("#MyPopup").modal("show");
                 }
</script>
</head>
<body>
    <form id="form2" runat="server" class="container">
        <h1>    <asp:Label ID="Label1" runat="server" Text="" CssClass="input-field"></asp:Label></h1>
     
          <%-- <div>
            <label for="ddlBranch">Branch Name:</label>
            <asp:DropDownList ID="ddlBranch" runat="server">
                <asp:ListItem Value="Uat_ApplicationFiles">UAT</asp:ListItem>
                   <asp:ListItem Value="Sanity_ApplicationFiles">UAT ODP</asp:ListItem>
                <asp:ListItem Value="Sanity_ApplicationFiles">SANITY</asp:ListItem>
                  <asp:ListItem Value="Sanity_ApplicationFiles">SANITY ODP</asp:ListItem>
            </asp:DropDownList>

        </div>--%>
        <br />
        <div>
            <label for="txtUserName">IDT_Username:</label>
            <asp:TextBox ID="txtUserName" runat="server" CssClass="validate"></asp:TextBox>
                        <label for="txtPassword">IDT_Password:</label>
            <asp:TextBox ID="txtPassword" runat="server"  CssClass="validate"></asp:TextBox>
                 
<%-- <asp:Label ID="lblOutput" runat="server" CssClass="input-field"></asp:Label>--%>
        <%--Marigouda and Anto 22/01/2025--%>
                      
        
     <asp:TextBox ID="TextBox2"  runat="server" visible="false" CssClass="validate"></asp:TextBox>
                      
    
             <asp:label ID="abc"  style ="color:red" runat="server" >System PassKey last changed on :</asp:label>

             <asp:label ID="xyz" runat="server" ></asp:label>
              

            
         
         <%--<asp:TextBox ID="txtOutput" runat="server" TextMode="MultiLine" ReadOnly="True" Rows="10" Columns="80" CssClass="materialize-textarea"></asp:TextBox>--%>
     </div>
            <asp:Button ID="btnsp" runat="server"  CssClass="btn waves-effect waves-light" OnClick="btnSP_Click"/><br /><br /><br /><br /><br /><br />
            <asp:TextBox ID="TextBox1" runat="server" visible="false"  CssClass="validate"></asp:TextBox>
            <asp:Button ID="Button1"  runat="server" Text="Change UAT Passkey" style ="margin-top:-80px" CssClass="btn waves-effect waves-light" />

        
        
            
     
              
        <br />
        <div class="progress" id="progressIndicator" style="display: none;">
            <div class="indeterminate"></div>
        </div>
        <asp:Button ID="B1" style="width:1120px;height:40px;margin-top:-10px" runat="server" Text="Return to Home Page" CssClass="btn waves-effect waves-light"  />
        <style>
            .btn:hover {
                background-color: #3cc2b5;
                }
        </style>


    </form>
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
</div>
</body>
</html>
