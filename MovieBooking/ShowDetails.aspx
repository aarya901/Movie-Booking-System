<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ShowDetails.aspx.cs" Inherits="MovieBooking.ShowDetails" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:GridView ID="GridViewShow" runat="server"
                AutoGenerateColumns="false"
                DataKeyNames="ShowID">

                <Columns>

                    <asp:BoundField DataField="ShowID" HeaderText="Show ID" />
                    <asp:BoundField DataField="ShowTime" HeaderText="Show Time" />
                    <asp:BoundField DataField="ShowType" HeaderText="Show Type" />

                    <asp:CommandField ShowEditButton="true" ShowDeleteButton="true" />

                </Columns>
            </asp:GridView>
        </div>
    </form>
</body>
</html>
