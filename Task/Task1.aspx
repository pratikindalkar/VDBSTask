<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Task1.aspx.cs" Inherits="Task.Task1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
	<title></title>
</head>
<body>
	<form id="form1" runat="server">
		<div>
			<asp:Label ID="lblName" Text="Name:- " runat="server"></asp:Label>
			<asp:TextBox ID="txtName" runat="server"></asp:TextBox>
			<br />
			<br />


			<asp:Label ID="lblUploadFiles" Text="Upload Files:- " runat="server"></asp:Label>
			<asp:FileUpload ID="fuFiles" runat="server" AllowMultiple="true" />
			<br />
			<br />

			<asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click" />
			<asp:Button ID="btnViewPage" runat="server" Text="Company View" OnClick="btnViewPage_Click" />

		</div>
	</form>
</body>
</html>
