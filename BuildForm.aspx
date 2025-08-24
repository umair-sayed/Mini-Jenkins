<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="BuildForm.aspx.vb" Inherits="GitSyncAndBuild.BuildForm" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <link rel="Shortcut Icon" href="images/favicon-32x32.png">
    <link rel="stylesheet" href="Styles/Site.css" />
    <title>Git Sync and Build</title>
    <link href="CSS/GitBuidAndSync.css" rel="stylesheet" />
    <style>
        #<%= txtOutput.ClientID %> {
            font-weight: bold;
            font-style: italic;
            overflow: auto; /* Enable scrolling */
            height: 300px; /* Set a fixed height */
            resize: vertical; /* Optional: Allow vertical resizing */
        }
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
</head>
<body>
    <form id="form2" runat="server" class="container">
        <h1>Mini Jenkins</h1>
     
           <div>
            <label for="ddlBranch">Branch Name:</label>
            <asp:DropDownList ID="ddlBranch" runat="server">
                <asp:ListItem Value="Uat_ApplicationFiles">UAT</asp:ListItem>
                   <asp:ListItem Value="Sanity_ApplicationFiles">UAT ODP</asp:ListItem>
                <asp:ListItem Value="Sanity_ApplicationFiles">SANITY</asp:ListItem>
                  <asp:ListItem Value="Sanity_ApplicationFiles">SANITY ODP</asp:ListItem>
            </asp:DropDownList>

        </div>
        <br />
        <div>
            <label for="txtChangesetID">Changeset ID:</label>
            <asp:TextBox style="color:white" ID="txtChangesetID" runat="server" CssClass="validate"></asp:TextBox>
            <asp:Button ID="btnSyncAndBuild" runat="server" Text="Add to Syncing Pool" CssClass="btn waves-effect waves-light" OnClick="btnSyncAndBuild_Click" OnClientClick="refreshPageAfterDelay();" />
        </div>
        <br />
        <div>
            <asp:Label ID="lblOutput" runat="server" Text="Output:" CssClass="input-field"></asp:Label>
            <asp:TextBox ID="txtOutput" runat="server" TextMode="MultiLine" ReadOnly="True" Rows="10" Columns="80" CssClass="materialize-textarea"></asp:TextBox>
        </div>
        <br />
        <div class="progress" id="progressIndicator" style="display: none;">
            <div class="indeterminate"></div>
        </div>
    </form>
</body>
</html>
