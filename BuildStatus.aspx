<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="SetFileAndKey.aspx.vb" Inherits="GitSyncAndBuild.SetFileAndKey" %>


<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>File and SSH Key</title>
    <link href="CSS/GitBuidAndSync.css" rel="stylesheet" />
    <link href='https://fonts.googleapis.com/css?family=Prompt' rel='stylesheet'/>
    <style>
        .container {
            margin: 20px;
        }
        .input-field {
            margin: 10px 0;
            display: block;
        }
    </style>
    <style>

/* CSS */
.button-27 {
  text-decoration: none;
  background-color: #26a69a;
  border: 2px solid #1A1A1A;
  border-radius: 12px;
  box-sizing: border-box;
  color: #FFFFFF;
  cursor: pointer;
  display: inline-block;
  font-family: Roobert,-apple-system,BlinkMacSystemFont,"Segoe UI",Helvetica,Arial,sans-serif,"Apple Color Emoji","Segoe UI Emoji","Segoe UI Symbol";
  font-size: 14px;
  font-weight: 400;
  line-height: normal;
  margin: 0;
  min-height: 60px;
  min-width: 0;
  outline: none;
  padding: 10px 12px;
  text-align: center;
  text-decoration: none;
  transition: all 300ms cubic-bezier(.23, 1, 0.32, 1);
  user-select: none;
  -webkit-user-select: none;
  touch-action: manipulation;
  width: 100%;
  will-change: transform;
}

.button-27:disabled {
  pointer-events: none;
}

.button-27:hover {
  box-shadow: rgba(0, 0, 0, 0.25) 0 8px 15px;
  transform: translateY(-2px);
}

.button-27:active {
  box-shadow: none;
  transform: translateY(0);
}
    </style>
    <script>
        function showAlert(message) {
            alert(message);
        }
    
        function DownloadLogs(rowindex) {
         //   debugger;
            // Convert the log data into a downloadable text file
            var logData = document.getElementById("clob1_" + rowindex).value
            var blob = new Blob([logData], { type: "text/plain;charset=utf-8;" });
            var link = document.createElement("a");
            link.href = window.URL.createObjectURL(blob);
                    link.download = "logs.txt"; // Set the file name
            link.click();
        }
</script>
</head>
<body>
    <form id="form1"  runat="server" class="container">
        <h1  style ="margin-bottom:20px">Find Details of SHA Key</h1>
        <div>
            <label for="txtSSHKey">SHA Key:</label>
            <asp:TextBox ID="txtSSHKey" runat="server" CssClass="input-field"></asp:TextBox>
            <asp:HiddenField ID="clob1" runat="server" />
        </div>
        <div>
            <label for="search">File Name:</label>
            <asp:TextBox ID="search" runat="server" CssClass="input-field"></asp:TextBox>
            <asp:HiddenField ID="HiddenField1" runat="server" />
        </div>
        <div>
            <asp:Button ID="btnSubmit" runat="server" Text="Key Details" CssClass="btn" OnClick="btnSubmit_Click" />
            <asp:Button ID="btnSearchFiles"  runat="server" Text="File Details" CssClass="btn" OnClick="btnSearchFiles_Click" />
            <asp:Button ID="btnCancel" style ="margin-left: 1350px ; margin-top:-600px" runat="server" Text="Return to Home Screen" CssClass="btn" OnClick="btnCancel_Click" />
            <%--<asp:Button ID="btnCancel" style="width:1120px;height:40px;margin-top:-10px" runat="server" Text="Return to Home Page" CssClass="btn waves-effect waves-light" OnClick="btnCancel_Click" />--%>
        <style>
            #btnCancel:hover {
            background-color: red;
            }
        </style>
         <style>
             /* CSS */
    .button-27 {
        text-decoration: none;
        background-color: #26a69a;
        border-radius: 4px;
        border-style: none;
        box-sizing: border-box;
        color: #fff;
  cursor: pointer;
  display: inline-block;
  font-family: "Farfetch Basis","Helvetica Neue",Arial,sans-serif;
  font-size: 12px;
  font-weight: 300;
  line-height: 1.5;
  margin: 0;
  max-width: none;
  min-height: 30px;
  min-width: 10px;
  outline: none;
  overflow: hidden;
  padding: 10px 10px 8px;
  position: relative;
  text-align: center;
  text-transform: none;
  user-select: none;
  -webkit-user-select: none;
  touch-action: manipulation;
  width: 80%;
  margin-left:10px
}

.button-27:hover,
.button-27:focus {
  opacity: .75;
}
             
         </style>  

            
            <%--style="margin-top:-550px;margin-right:100px"--%>

           <%--<script>onclientclick="javascript:alert('Congratulations!');"</script>--%>
        
        </div>
        <asp:literal ID="ltTable" runat="server"></asp:literal>
        <asp:literal ID="ltFileResults" runat="server"></asp:literal>
        <%--<asp:Button ID="btnDownload" runat="server" Text="Download Log" OnClick="btnDownload_Click"/>--%>

        <asp:literal ID ="ltFiles" runat="server"></asp:literal>

        
        
    </form>
    

</body>
</html>



