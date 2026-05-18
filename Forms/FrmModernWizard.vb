Imports System.IO
Imports System.Data.SqlClient
Imports Microsoft.Web.WebView2.WinForms
Imports Microsoft.Web.WebView2.Core

Public Class FrmModernWizard
    Inherits Form

    Private webView As WebView2
    Public Property LoggedInCustomerID As Integer = -1

    Public Sub New()
        Me.Text = "Oceangate - Ultra Modern"
        Me.Size = New Size(1200, 800)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.FormBorderStyle = FormBorderStyle.None ' Tamamen kenarlıksız, modern!
        Me.BackColor = Color.Black

        InitializeWebView()
    End Sub

    Private Async Sub InitializeWebView()
        webView = New WebView2()
        webView.Dock = DockStyle.Fill
        Me.Controls.Add(webView)

        ' Edge motorunu başlat
        Await webView.EnsureCoreWebView2Async(Nothing)
        
        ' C#'tan mesaj alımını dinle
        AddHandler webView.CoreWebView2.WebMessageReceived, AddressOf OnWebMessageReceived

        ' Yerel index.html dosyasını yükle
        Dim htmlPath As String = Path.Combine(Application.StartupPath, "..\..\wwwroot\index.html")
        webView.Source = New Uri(Path.GetFullPath(htmlPath))
    End Sub

    Private Sub FrmModernWizard_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Environment.Exit(0)
    End Sub

    Private Async Sub OnWebMessageReceived(sender As Object, e As CoreWebView2WebMessageReceivedEventArgs)
        Dim msg As String = e.WebMessageAsJson
        
        If msg.Contains("""type"":""ready""") Then
            ' JS hazır olduğunda veritabanından denizaltı ve otelleri yükle
            LoadInitialData()
        ElseIf msg.Contains("""type"":""login""") Then
            ' Basit JSON parse (Newtonsoft yoksa String Manipulation)
            Dim user As String = ExtractJsonValue(msg, "username")
            Dim pass As String = ExtractJsonValue(msg, "password")
            Await HandleLogin(user, pass)
        ElseIf msg.Contains("""type"":""payment""") Then
            Await HandlePayment(msg)
        End If
    End Sub

    Private Async Sub LoadInitialData()
        Try
            ' Veritabanından verileri çek ve JSON olarak JS'e gönder
            Dim dtExc = Await DatabaseHelper.ExecuteQueryAsync("SELECT ExcursionID, SubmarineID, EventName, PricePerPerson FROM Excursions")
            Dim dtHotels = Await DatabaseHelper.ExecuteQueryAsync("SELECT HotelID, HotelName, Description FROM Hotels")

            Dim excJson = "["
            For Each row As DataRow In dtExc.Rows
                Dim p = Convert.ToDecimal(row("PricePerPerson")).ToString(System.Globalization.CultureInfo.InvariantCulture)
                Dim n = row("EventName").ToString().Replace("""", "\""")
                excJson &= $"{{""ExcID"":{row("ExcursionID")},""SubID"":{row("SubmarineID")},""Name"":""{n}"",""Price"":{p}}},"
            Next
            If excJson.EndsWith(",") Then excJson = excJson.Substring(0, excJson.Length - 1)
            excJson &= "]"

            Dim hotJson = "["
            For Each row As DataRow In dtHotels.Rows
                Dim hn = row("HotelName").ToString().Replace("""", "\""")
                Dim desc = row("Description").ToString().Replace("""", "\""").Replace(vbCrLf, " ").Replace(vbCr, "").Replace(vbLf, "")
                hotJson &= $"{{""HotelID"":{row("HotelID")},""Name"":""{hn}"",""Desc"":""{desc}""}},"
            Next
            If hotJson.EndsWith(",") Then hotJson = hotJson.Substring(0, hotJson.Length - 1)
            hotJson &= "]"

            Dim response As String = $"{{""type"":""load_data"", ""excursions"":{excJson}, ""hotels"":{hotJson}}}"
            webView.CoreWebView2.PostWebMessageAsJson(response)
        Catch ex As Exception
            MessageBox.Show("Veri çekme hatası: " & ex.Message)
        End Try
    End Sub

    Private Async Function HandleLogin(username As String, password As String) As Task
        Try
            Dim dt = Await DatabaseHelper.ExecuteQueryAsync($"SELECT CustomerID FROM Customers WHERE Username = '{username}' AND Password = '{password}'")
            If dt.Rows.Count > 0 Then
                LoggedInCustomerID = CInt(dt.Rows(0)("CustomerID"))
                webView.CoreWebView2.PostWebMessageAsJson("{""type"":""login_result"",""success"":true}")
            Else
                webView.CoreWebView2.PostWebMessageAsJson("{""type"":""login_result"",""success"":false,""message"":""Kullanıcı adı veya şifre hatalı. Lütfen testuser ve 12345 ile giriş yapın.""}")
            End If
        Catch ex As Exception
            webView.CoreWebView2.PostWebMessageAsJson($"{{""type"":""login_result"",""success"":false,""message"":""{ex.Message}""}}")
        End Try
    End Function

    Private Async Function HandlePayment(msg As String) As Task
        Try
            Dim excID As String = ExtractJsonValue(msg, "excursionId")
            Dim subID As String = ExtractJsonValue(msg, "submarineId")
            Dim hotelID As String = ExtractJsonValue(msg, "hotelId")
            Dim dStart As String = ExtractJsonValue(msg, "dateStart")
            Dim dEnd As String = ExtractJsonValue(msg, "dateEnd")

            Dim sql As String = "INSERT INTO Bookings (CustomerID, SubmarineID, ExcursionID, HotelID, DepartureDate, ReturnDate, TotalCost, BookingStatus) VALUES (@c, @s, @e, @h, @d, @r, 45000, 'Confirmed')"
            Using conn As New SqlConnection(DatabaseHelper.ConnectionString)
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@c", LoggedInCustomerID)
                    cmd.Parameters.AddWithValue("@s", CInt(subID))
                    cmd.Parameters.AddWithValue("@e", CInt(excID))
                    cmd.Parameters.AddWithValue("@h", CInt(hotelID))
                    cmd.Parameters.AddWithValue("@d", DateTime.Parse(dStart))
                    cmd.Parameters.AddWithValue("@r", DateTime.Parse(dEnd))
                    Await conn.OpenAsync()
                    Await cmd.ExecuteNonQueryAsync()
                End Using
            End Using

            webView.CoreWebView2.PostWebMessageAsJson("{""type"":""payment_result"",""success"":true,""message"":""Ödeme onaylandı ve veritabanına kaydedildi! Bizi tercih ettiğiniz için teşekkürler.""}")
            
            Await Task.Delay(4000)
            Environment.Exit(0)
        Catch ex As Exception
            webView.CoreWebView2.PostWebMessageAsJson($"{{""type"":""payment_result"",""success"":false,""message"":""{ex.Message}""}}")
        End Try
    End Function

    Private Function ExtractJsonValue(json As String, key As String) As String
        ' Çok basit string tabanlı JSON extract işlemi
        Dim searchKey As String = $"""{key}"":"""
        Dim idx As Integer = json.IndexOf(searchKey)
        If idx > -1 Then
            Dim startIdx = idx + searchKey.Length
            Dim endIdx = json.IndexOf("""", startIdx)
            Return json.Substring(startIdx, endIdx - startIdx)
        End If
        ' Try numeric
        searchKey = $"""{key}"":"
        idx = json.IndexOf(searchKey)
        If idx > -1 Then
            Dim startIdx = idx + searchKey.Length
            Dim endIdx1 = json.IndexOf(",", startIdx)
            Dim endIdx2 = json.IndexOf("}", startIdx)
            Dim endIdx = If(endIdx1 > -1 AndAlso endIdx1 < endIdx2, endIdx1, endIdx2)
            Return json.Substring(startIdx, endIdx - startIdx).Trim()
        End If
        Return ""
    End Function

End Class
