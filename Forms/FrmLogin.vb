Imports System.Data.SqlClient
Imports System.Drawing
Imports System.Windows.Forms

Public Class FrmLogin
    Inherits Form

    Private pnlLogin As Panel
    Private pnlRegister As Panel

    ' Login Controls
    Private txtLoginUser As TextBox
    Private txtLoginPass As TextBox
    Private btnLogin As Button
    Private lnkGoRegister As LinkLabel
    Private lblTitle As Label

    ' Register Controls
    Private txtRegUser As TextBox
    Private txtRegPass As TextBox
    Private txtRegTCKN As MaskedTextBox
    Private txtRegName As TextBox
    Private txtRegPhone As MaskedTextBox
    Private btnRegister As Button
    Private lnkGoLogin As LinkLabel
    Private lblRegTitle As Label

    Public Property LoggedInCustomerID As Integer = -1

    Public Sub New()
        InitializeComponent()
        ThemeManager.ApplyTheme(Me)
        ' Özel stillendirmeler
        StyleCustom()
    End Sub

    Private Sub InitializeComponent()
        Me.Text = "Oceangate - Giriş Yap"
        Me.Size = New Size(400, 500)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False

        ' --- LOGIN PANEL ---
        pnlLogin = New Panel() With {.Dock = DockStyle.Fill}
        lblTitle = New Label() With {.Text = "OCEANGATE", .Font = New Font("Segoe UI", 20, FontStyle.Bold), .TextAlign = ContentAlignment.MiddleCenter, .Dock = DockStyle.Top, .Height = 100, .ForeColor = ColorTranslator.FromHtml("#4fbdbb")}
        
        Dim lblU1 As New Label() With {.Text = "Kullanıcı Adı", .Location = New Point(50, 120), .AutoSize = True}
        txtLoginUser = New TextBox() With {.Location = New Point(50, 145), .Size = New Size(280, 30), .Font = New Font("Segoe UI", 12)}
        
        Dim lblP1 As New Label() With {.Text = "Şifre", .Location = New Point(50, 190), .AutoSize = True}
        txtLoginPass = New TextBox() With {.Location = New Point(50, 215), .Size = New Size(280, 30), .Font = New Font("Segoe UI", 12), .PasswordChar = "*"c}

        btnLogin = New Button() With {.Text = "Giriş Yap", .Location = New Point(50, 280), .Size = New Size(280, 40)}
        AddHandler btnLogin.Click, AddressOf btnLogin_Click

        lnkGoRegister = New LinkLabel() With {.Text = "Hesabınız yok mu? Kayıt Ol", .Location = New Point(50, 340), .AutoSize = True, .LinkColor = ColorTranslator.FromHtml("#4fbdbb")}
        AddHandler lnkGoRegister.LinkClicked, Sub() 
            pnlLogin.Visible = False
            pnlRegister.Visible = True
            Me.Text = "Oceangate - Kayıt Ol"
        End Sub

        pnlLogin.Controls.AddRange({lblTitle, lblU1, txtLoginUser, lblP1, txtLoginPass, btnLogin, lnkGoRegister})

        ' --- REGISTER PANEL ---
        pnlRegister = New Panel() With {.Dock = DockStyle.Fill, .Visible = False}
        lblRegTitle = New Label() With {.Text = "YENİ HESAP", .Font = New Font("Segoe UI", 16, FontStyle.Bold), .TextAlign = ContentAlignment.MiddleCenter, .Dock = DockStyle.Top, .Height = 60, .ForeColor = ColorTranslator.FromHtml("#4fbdbb")}
        
        Dim y As Integer = 70
        Dim lblU2 As New Label() With {.Text = "Kullanıcı Adı", .Location = New Point(50, y), .AutoSize = True} : y += 20
        txtRegUser = New TextBox() With {.Location = New Point(50, y), .Size = New Size(280, 25)} : y += 35
        
        Dim lblP2 As New Label() With {.Text = "Şifre", .Location = New Point(50, y), .AutoSize = True} : y += 20
        txtRegPass = New TextBox() With {.Location = New Point(50, y), .Size = New Size(280, 25), .PasswordChar = "*"c} : y += 35

        Dim lblT As New Label() With {.Text = "TCKN", .Location = New Point(50, y), .AutoSize = True} : y += 20
        txtRegTCKN = New MaskedTextBox() With {.Mask = "00000000000", .Location = New Point(50, y), .Size = New Size(280, 25)} : y += 35

        Dim lblN As New Label() With {.Text = "Ad Soyad", .Location = New Point(50, y), .AutoSize = True} : y += 20
        txtRegName = New TextBox() With {.Location = New Point(50, y), .Size = New Size(280, 25)} : y += 35

        Dim lblPh As New Label() With {.Text = "Telefon", .Location = New Point(50, y), .AutoSize = True} : y += 20
        txtRegPhone = New MaskedTextBox() With {.Mask = "(000) 000-0000", .Location = New Point(50, y), .Size = New Size(280, 25)} : y += 45

        btnRegister = New Button() With {.Text = "Kayıt Ol", .Location = New Point(50, y), .Size = New Size(280, 40)}
        AddHandler btnRegister.Click, AddressOf btnRegister_Click
        y += 50

        lnkGoLogin = New LinkLabel() With {.Text = "Zaten hesabınız var mı? Giriş Yap", .Location = New Point(50, y), .AutoSize = True, .LinkColor = ColorTranslator.FromHtml("#4fbdbb")}
        AddHandler lnkGoLogin.LinkClicked, Sub() 
            pnlRegister.Visible = False
            pnlLogin.Visible = True
            Me.Text = "Oceangate - Giriş Yap"
        End Sub

        pnlRegister.Controls.AddRange({lblRegTitle, lblU2, txtRegUser, lblP2, txtRegPass, lblT, txtRegTCKN, lblN, txtRegName, lblPh, txtRegPhone, btnRegister, lnkGoLogin})

        Me.Controls.Add(pnlLogin)
        Me.Controls.Add(pnlRegister)
    End Sub

    Private Sub StyleCustom()
        ThemeManager.StyleAccentButton(btnLogin)
        ThemeManager.StyleAccentButton(btnRegister)
        pnlLogin.BackColor = ThemeManager.CLR_BG_DARK
        pnlRegister.BackColor = ThemeManager.CLR_BG_DARK
    End Sub

    Private Async Sub btnLogin_Click(sender As Object, e As EventArgs)
        If String.IsNullOrWhiteSpace(txtLoginUser.Text) OrElse String.IsNullOrWhiteSpace(txtLoginPass.Text) Then
            MessageBox.Show("Lütfen kullanıcı adı ve şifrenizi giriniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim sql As String = "SELECT CustomerID FROM Customers WHERE Username = @U AND Password = @P"
            Dim pU As New SqlParameter("@U", txtLoginUser.Text.Trim())
            Dim pP As New SqlParameter("@P", txtLoginPass.Text) ' Normalde hashlenmiş olmalı
            
            Dim dt = Await DatabaseHelper.ExecuteQueryAsync(sql, pU, pP)
            
            If dt.Rows.Count > 0 Then
                LoggedInCustomerID = CInt(dt.Rows(0)("CustomerID"))
                MessageBox.Show("Oceangate: Bizimle inanılmaz bir su altı dünyasına var mısınız?", "Hoşgeldiniz", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Me.DialogResult = DialogResult.OK
                Me.Close()
            Else
                MessageBox.Show("Hatalı kullanıcı adı veya şifre.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("Bağlantı hatası: " & ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Async Sub btnRegister_Click(sender As Object, e As EventArgs)
        If String.IsNullOrWhiteSpace(txtRegUser.Text) OrElse String.IsNullOrWhiteSpace(txtRegPass.Text) OrElse String.IsNullOrWhiteSpace(txtRegTCKN.Text) Then
            MessageBox.Show("Lütfen gerekli tüm alanları doldurunuz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim sql As String = "INSERT INTO Customers (Username, Password, TCKN, FullName, PhoneNumber) VALUES (@U, @P, @T, @N, @Ph); SELECT SCOPE_IDENTITY();"
            
            Using conn As New SqlConnection(DatabaseHelper.ConnectionString)
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@U", txtRegUser.Text.Trim())
                    cmd.Parameters.AddWithValue("@P", txtRegPass.Text)
                    cmd.Parameters.AddWithValue("@T", txtRegTCKN.Text.Replace(" ", ""))
                    cmd.Parameters.AddWithValue("@N", txtRegName.Text.Trim())
                    cmd.Parameters.AddWithValue("@Ph", txtRegPhone.Text.Trim())
                    
                    Await conn.OpenAsync()
                    Dim newIdObj = Await cmd.ExecuteScalarAsync()
                    
                    If newIdObj IsNot Nothing Then
                        LoggedInCustomerID = Convert.ToInt32(newIdObj)
                        MessageBox.Show("Kayıt başarılı! Oceangate: Bizimle inanılmaz bir su altı dünyasına var mısınız?", "Hoşgeldiniz", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Me.DialogResult = DialogResult.OK
                        Me.Close()
                    End If
                End Using
            End Using
        Catch ex As SqlException
            If ex.Number = 2627 Then ' Unique Constraint (TCKN veya Username)
                MessageBox.Show("Bu kullanıcı adı veya TCKN zaten kayıtlı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                MessageBox.Show("Kayıt hatası: " & ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
    End Sub

End Class
