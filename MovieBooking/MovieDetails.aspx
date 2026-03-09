<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MovieDetails.aspx.cs" Inherits="MovieBooking.MovieDetails" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Movies</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server" class="container mt-4">

        <h2>Movies</h2>

        <asp:GridView ID="GridViewMovie" runat="server" AutoGenerateColumns="false" DataKeyNames="MovieID"
            OnRowEditing="GridViewMovie_RowEditing"
            OnRowUpdating="GridViewMovie_RowUpdating"
            OnRowCancelingEdit="GridViewMovie_RowCancelingEdit"
            OnRowDeleting="GridViewMovie_RowDeleting"
            CssClass="table table-striped table-bordered">

            <Columns>
                <asp:BoundField DataField="MovieID" HeaderText="ID" ReadOnly="true" />

                <asp:TemplateField HeaderText="Title">
                    <ItemTemplate>
                        <%# Eval("Title") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtTitle" runat="server" Text='<%# Bind("Title") %>' CssClass="form-control"></asp:TextBox>
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Language">
                    <ItemTemplate>
                        <%# Eval("Language") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtLanguage" runat="server" Text='<%# Bind("Language") %>' CssClass="form-control"></asp:TextBox>
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Duration">
                    <ItemTemplate>
                        <%# Eval("Duration") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtDuration" runat="server" Text='<%# Bind("Duration") %>' CssClass="form-control"></asp:TextBox>
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Genre">
                    <ItemTemplate>
                        <%# Eval("Genre") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtGenre" runat="server" Text='<%# Bind("Genre") %>' CssClass="form-control"></asp:TextBox>
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:CommandField ShowEditButton="true" />

                <asp:TemplateField>
                    <ItemTemplate>
                        <asp:LinkButton ID="btnDelete" runat="server"
                            CommandName="Delete"
                            Text="Delete"
                            OnClientClick="return confirm('Are you sure you want to delete this movie?');"
                            CssClass="btn btn-danger btn-sm">
                        </asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>

        <hr />

        <h4>Add New Movie</h4>
        <div class="mb-2">
            Title: <asp:TextBox ID="txtTitleAdd" runat="server" CssClass="form-control" />
        </div>
        <div class="mb-2">
            Language: <asp:TextBox ID="txtLanguageAdd" runat="server" CssClass="form-control" />
        </div>
        <div class="mb-2">
            Duration: <asp:TextBox ID="txtDurationAdd" runat="server" CssClass="form-control" />
        </div>
        <div class="mb-2">
            Genre: <asp:TextBox ID="txtGenreAdd" runat="server" CssClass="form-control" />
        </div>
        <asp:Button ID="btnAddMovie" runat="server" Text="Add Movie" CssClass="btn btn-primary mt-2" OnClick="btnAddMovie_Click" />

    </form>
</body>
</html>