<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CompanyViewPage.aspx.cs" Inherits="Task.CompanyViewPage" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
	<title></title>
</head>
<body>
	<form id="form1" runat="server">
		<div>
			<asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="false" OnRowCommand="GridView1_RowCommand">
				<Columns>
					<asp:BoundField DataField="Id" HeaderText="ID" />
					<asp:BoundField DataField="Name" HeaderText="Name" />
					<asp:BoundField DataField="Status" HeaderText="Status" />

					<asp:TemplateField>
						<ItemTemplate>
							<asp:Button ID="btnShow" runat="server" Text="Show"
								CommandName="show"
								CommandArgument='<%# Eval("Id") %>'
								Enabled='<%# Eval("Status") == DBNull.Value || Convert.ToBoolean(Eval("Status")) == true %>' />


							<asp:Button ID="btnApprove" runat="server" Text="Approve"
								CommandName="approve"
								CommandArgument='<%# Eval("Id") %>'
								Enabled='<%# Eval("Status") == DBNull.Value || Convert.ToBoolean(Eval("Status")) == true %>' />

							<asp:Button ID="btnDisapprove" runat="server" Text="Disapprove"
								CommandName="Disapprove"
								CommandArgument='<%# Eval("Id") %>'
								Enabled='<%# Eval("Status") == DBNull.Value || Convert.ToBoolean(Eval("Status")) == true %>' />

						</ItemTemplate>
					</asp:TemplateField>
				</Columns>
			</asp:GridView>
		</div>
	</form>
</body>
</html>
