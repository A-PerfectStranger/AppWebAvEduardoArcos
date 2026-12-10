<%@ Page Title="Songs List" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" Async="true" CodeBehind="Song.aspx.cs" Inherits="WebAppPoliMusicV4.Song" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    Datos obtenidos de llamada a servicio REST + XML
    <asp:Literal ID="litRestError" runat="server"></asp:Literal>
    <asp:GridView ID="gridViewSongRestXml" runat="server" CssClass="table-songs"></asp:GridView>

    <hr />

    Datos obtenidos de llamada a servicio SOAP + XML
    <asp:Literal ID="litSoapError" runat="server"></asp:Literal>
    <asp:GridView ID="gridViewSong" runat="server" CssClass="table-songs"></asp:GridView>

    <hr />

    Datos obtenidos de llamada a servicio SOAP + DataSet
    <asp:GridView ID="gridViewSong1" runat="server" CssClass="table-songs" AutoGenerateColumns="False" DataKeyNames="ID_SONG">

        <Columns>

            <asp:TemplateField HeaderText="Id" HeaderStyle-HorizontalAlign="Left">
                <ItemTemplate>
                    <asp:Label
                        ID="lblId"
                        runat="server"
                        Text='<%# Bind("ID_SONG") %>'>
                    </asp:Label>
                </ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Song Name" HeaderStyle-HorizontalAlign="Left">
                <ItemTemplate>
                    <asp:Label
                        ID="lblName"
                        runat="server"
                        Text='<%# Bind("SONG_NAME") %>'>
                    </asp:Label>
                </ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Song File" HeaderStyle-HorizontalAlign="Left">
                <ItemTemplate>
                    <audio
                        controls="controls"
                        src='<%# ResolveUrl(Convert.ToString(Eval("SONG_PATH"))) %>'>
                        Your browser does not support the audio element.
                    </audio>
                </ItemTemplate>
            </asp:TemplateField>

        </Columns>

    </asp:GridView>

</asp:Content>
