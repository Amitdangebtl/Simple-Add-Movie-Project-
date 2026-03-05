<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MovieSearch.aspx.cs" Inherits="MovieWeb.MovieSearch" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Label ID="lblSearch" runat="server" Text="Search Movie:-"></asp:Label>
    <asp:Panel ID="pnlSearchMovie" runat="server">

        <asp:Label ID="lblMovieTitle" runat="server" Text="Movie Title"></asp:Label>
        <asp:TextBox ID="TxtTitle" runat="server"></asp:TextBox>
        <asp:Label ID="lblReleaseYear" runat="server" Text="Release Year"></asp:Label>
        <asp:TextBox ID="txtReleaseYear" runat="server"></asp:TextBox>
        <asp:Label ID="lblLanguage" runat="server" Text="Language"></asp:Label>
        <asp:TextBox ID="txtLanguage" runat="server"></asp:TextBox>
        <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click"/>
        <asp:Label ID="lblMessage" runat="server" Text="..."></asp:Label>
    </asp:Panel>

    <asp:Panel ID="pnlDisplayResult" runat="server">

        <asp:GridView ID="gvSearchMovie" runat="server"></asp:GridView>
    </asp:Panel>

</asp:Content>
