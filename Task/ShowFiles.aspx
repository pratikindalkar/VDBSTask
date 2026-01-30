<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ShowFiles.aspx.cs" Inherits="Task.ShowFiles" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
	<title></title>
</head>
<body>
	<form id="form1" runat="server">
		<div>
			<asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="false">
				<Columns>
					<asp:TemplateField HeaderText="File">
						<ItemTemplate>
							<a href='<%# "~/Uploads/" + Eval("FileName") %>' target="_blank">
								<%# Eval("FileName") %>
							</a>
						</ItemTemplate>
					</asp:TemplateField>
				</Columns>
			</asp:GridView>
		</div>
	</form>
</body>
</html>
