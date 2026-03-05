<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MovieList.aspx.cs" Inherits="MovieWeb.MovieList" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Label ID="lblMovieList" runat="server" Text="Movie List - " BorderColor="White" Font-Bold="True" ForeColor="#00006C"></asp:Label>
    <asp:HyperLink runat="server" ID="hlMovieList" NavigateUrl="~/MoviePage.aspx" Font-Italic="True">Add Movies</asp:HyperLink> 
    <asp:Panel ID="pnlMovieList" runat="server" Font-Size="Smaller" BackColor="Maroon" > 
    <asp:GridView ID="gvMovieList" runat="server" 
    BackColor="#91E391" BorderColor="#002600" BorderStyle="Solid" Font-Bold="False" ForeColor="#5E2500" Width="100%" Font-Italic="True" AutoGenerateColumns="False" OnRowCommand="gvMovieList_RowCommand">
        <AlternatingRowStyle BackColor="#CB7DFF" />
        <Columns>
            <asp:BoundField DataField="Title" HeaderText="Movie Title" />
            <asp:BoundField DataField="Director" HeaderText="Director" />
            <asp:BoundField DataField="ReleaseYear" HeaderText="Release Year" />
            <asp:BoundField DataField="Language" HeaderText="Language" />
            <asp:BoundField DataField="RatingCategory" HeaderText="Rating Category" />
            <asp:BoundField DataField="Country" HeaderText="Country" />
            <asp:TemplateField>
                <ItemTemplate>
                    <asp:LinkButton ID="lnkMovieView" runat="server" CommandArgument='<%#Eval("Id")%>' CommandName="SelectMovie" Text="View"></asp:LinkButton>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField>
                <ItemTemplate>
                    <asp:LinkButton ID="lnkMovieEdit" runat="server" CommandArgument='<%#Eval("Id")%>' CommandName="EditMovie" Text="Edit"></asp:LinkButton>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField>
                <ItemTemplate>
                    <asp:LinkButton ID="lnkMovieDelete" runat="server" CommandArgument='<%#Eval("Id")%>' CommandName="DeleteMovie" Text="Delete"></asp:LinkButton>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
    </asp:Panel>
    <asp:Panel runat="server" ID="pnlMovieView">
        <asp:DetailsView ID="dvMovie" runat="server" Height="50px" Width="125px" BackColor="#CE9DFF" Font-Italic="True" ForeColor="#26269B">
            <AlternatingRowStyle BackColor="#FF8484" BorderColor="#FFA282" BorderStyle="Solid" />
        </asp:DetailsView>
    </asp:Panel>
   
</asp:Content>
