
<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Song.aspx.cs" Inherits="WebAppPoliMusicV4.Song" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2>Listado de canciones</h2>

    <asp:GridView 
        ID="gridViewSong" 
        runat="server">
    </asp:GridView>

    <hr />

    <h3>Datos obtenidos de llamada a servicio SOAP + XML</h3>

    <asp:GridView 
        ID="gridView1" 
        runat="server">
    </asp:GridView>

    <hr />

    <h3>Reproducción de canciones</h3>

    <asp:GridView 
        ID="gridViewSong1" 
        runat="server" 
        AutoGenerateColumns="False" 
        DataKeyNames="ID_SONG">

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
                        id="mp3PlayerHtml5" 
                        runat="server" 
                        controls="controls"
                        src='<%# Eval("SONG_PATH") %>'>
                        Your browser does not support the audio element.
                    </audio>
                </ItemTemplate>
            </asp:TemplateField>

        </Columns>

    </asp:GridView>

</asp:Content>
