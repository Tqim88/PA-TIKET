Imports MySql.Data.MySqlClient
Imports System.IO
Module Module1
    Public CONN As MySqlConnection
    Public CMD As MySqlCommand
    Public DR As MySqlDataReader
    Public DA As MySqlDataAdapter
    Public DS As DataSet
    Public DT As DataTable
    Public STR As String

    Public Function UserImageFolder() As String
        Dim folder As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Gambar")
        If Not Directory.Exists(folder) Then
            Directory.CreateDirectory(folder)
        End If
        Return folder
    End Function

    Public Function GetUserImagePath(filename As String) As String
        If String.IsNullOrWhiteSpace(filename) Then
            Return String.Empty
        End If
        Return Path.Combine(UserImageFolder(), filename)
    End Function

    Sub Konn()
        Try
            Dim STR As String = "server=localhost;userid=root;password=;database=db_tiket"
            CONN = New MySqlConnection(STR)
            If CONN.State = ConnectionState.Closed Then
                CONN.Open()
            Else
                CONN.Close()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub
End Module
