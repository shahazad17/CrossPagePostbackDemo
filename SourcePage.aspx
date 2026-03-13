<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SourcePage.aspx.cs" Inherits="CrossPagePostingDemo.SourcePage" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Cross Page Posting Demo</title>
</head>
<body>
    <form id="form1" runat="server">
        <div style="height: 420px">
            <h2>Postback</h2>
            <asp:TextBox ID="txtName" runat="server"></asp:TextBox>
            <br />
            <br />
            <asp:Button ID="btnSubmit" runat="server" PostBackUrl="~/TargetPage.aspx" Text="Go to Target Page" />
            <br />
            <br />
               <asp:Button ID="Button1" runat="server" Text="Submit" OnClick="btnSubmit_Click" />
            <br /><br />
            <asp:Label ID="lblMessage" runat="server"></asp:Label>
            <br />
            <br />
           
        </div>
    </form>
</body>
</html>
