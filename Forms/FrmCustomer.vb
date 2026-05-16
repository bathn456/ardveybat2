Imports System.Data
Imports System.Data.SqlClient
Imports System.Drawing
Imports System.Windows.Forms
Imports System.ComponentModel

' ============================================================
' MÜŞTERİ ARAMA / OLUŞTURMA FORMU
' Açılış: FrmOceanGate.btnSaveBooking_Click içinden çağrılır
' ============================================================
Public Class FrmCustomer
    Inherits Form

    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property CustomerID As Integer = -1

    ' ── Kontroller ──────────────────────────────────────────
    Private lblTitle    As New Label()
    Private lblTCKN     As New Label()
    Friend WithEvents mtbTCKN     As New MaskedTextBox()
    Private lblName     As New Label()
    Private txtName     As New TextBox()
    Private lblPhone    As New Label()
    Private mtbPhone    As New MaskedTextBox()
    Private lblEmail    As New Label()
    Private txtEmail    As New TextBox()
    Private btnSearch   As New Button()
    Private btnSave     As New Button()
    Private btnCancel   As New Button()
    Private lblStatus   As New Label()
    Private epCustomer  As New ErrorProvider()

    Public Sub New()
        InitializeForm()
        ThemeManager.ApplyTheme(Me)
    End Sub

    Private Sub InitializeForm()
        Me.Text            = "Müşteri Bilgileri"
        Me.ClientSize      = New Size(480, 440)
        Me.StartPosition   = FormStartPosition.CenterParent
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox     = False
        Me.BackColor       = ThemeManager.CLR_BG_DARK

        Dim y As Integer = 20

        ' Başlık
        lblTitle.Text      = "👤  Müşteri Bilgileri"
        lblTitle.Font      = ThemeManager.FONT_TITLE
        lblTitle.ForeColor = ThemeManager.CLR_ACCENT
        lblTitle.Location  = New Point(20, y)
        lblTitle.AutoSize  = True
        Me.Controls.Add(lblTitle) : y += 45

        ' TCKN
        lblTCKN.Text     = "T.C. Kimlik No"
        lblTCKN.Location = New Point(20, y) : lblTCKN.AutoSize = True
        Me.Controls.Add(lblTCKN) : y += 25

        mtbTCKN.Mask     = "00000000000"
        mtbTCKN.Location = New Point(20, y)
        mtbTCKN.Size     = New Size(180, 28)
        mtbTCKN.Font     = ThemeManager.FONT_MONO
        mtbTCKN.BackColor = ThemeManager.CLR_BG_MID
        mtbTCKN.ForeColor = ThemeManager.CLR_TEXT
        Me.Controls.Add(mtbTCKN)

        btnSearch.Text     = "🔍 Sorgula"
        btnSearch.Location = New Point(210, y)
        btnSearch.Size     = New Size(100, 28)
        ThemeManager.StyleAccentButton(btnSearch)
        Me.Controls.Add(btnSearch) : y += 45

        ' Ad Soyad
        lblName.Text     = "Ad Soyad"
        lblName.Location = New Point(20, y) : lblName.AutoSize = True
        Me.Controls.Add(lblName) : y += 25

        txtName.Location  = New Point(20, y)
        txtName.Size      = New Size(420, 28)
        txtName.BackColor = ThemeManager.CLR_BG_MID
        txtName.ForeColor = ThemeManager.CLR_TEXT
        Me.Controls.Add(txtName) : y += 45

        ' Telefon
        lblPhone.Text     = "Telefon"
        lblPhone.Location = New Point(20, y) : lblPhone.AutoSize = True
        Me.Controls.Add(lblPhone) : y += 25

        mtbPhone.Mask      = "(000) 000-0000"
        mtbPhone.Location  = New Point(20, y)
        mtbPhone.Size      = New Size(200, 28)
        mtbPhone.BackColor = ThemeManager.CLR_BG_MID
        mtbPhone.ForeColor = ThemeManager.CLR_TEXT
        Me.Controls.Add(mtbPhone) : y += 45

        ' E-posta
        lblEmail.Text     = "E-posta (Opsiyonel)"
        lblEmail.Location = New Point(20, y) : lblEmail.AutoSize = True
        Me.Controls.Add(lblEmail) : y += 25

        txtEmail.Location  = New Point(20, y)
        txtEmail.Size      = New Size(420, 28)
        txtEmail.BackColor = ThemeManager.CLR_BG_MID
        txtEmail.ForeColor = ThemeManager.CLR_TEXT
        Me.Controls.Add(txtEmail) : y += 45

        ' Durum etiketi
        lblStatus.Text      = ""
        lblStatus.Font      = ThemeManager.FONT_SMALL
        lblStatus.ForeColor = ThemeManager.CLR_ACCENT
        lblStatus.Location  = New Point(20, y)
        lblStatus.AutoSize  = True
        Me.Controls.Add(lblStatus) : y += 25

        ' Butonlar
        btnSave.Text   = "✅ Kaydet ve Devam Et"
        btnSave.Size   = New Size(200, 38)
        btnSave.Location = New Point(20, y)
        ThemeManager.StyleAccentButton(btnSave)
        Me.Controls.Add(btnSave)

        btnCancel.Text     = "İptal"
        btnCancel.Size     = New Size(100, 38)
        btnCancel.Location = New Point(235, y)
        btnCancel.BackColor = ThemeManager.CLR_BG_MID
        btnCancel.ForeColor = ThemeManager.CLR_TEXT
        btnCancel.FlatStyle = FlatStyle.Flat
        Me.Controls.Add(btnCancel)

        ' Olaylar
        AddHandler btnSearch.Click, AddressOf BtnSearch_Click
        AddHandler btnSave.Click,   AddressOf BtnSave_Click
        AddHandler btnCancel.Click, Sub(s, ev) Me.DialogResult = DialogResult.Cancel
    End Sub

    ' ── TCKN ile Müşteri Sorgula ─────────────────────────────
    Private Async Sub BtnSearch_Click(sender As Object, e As EventArgs)
        Dim tckn As String = mtbTCKN.Text.Replace(" ", "").Replace("_", "")
        If tckn.Length <> 11 Then
            epCustomer.SetError(mtbTCKN, "11 haneli TCKN giriniz.")
            Return
        End If
        epCustomer.SetError(mtbTCKN, String.Empty)

        Dim sql As String =
            "SELECT CustomerID, FullName, PhoneNumber, Email
             FROM Customers WHERE TCKN = @TCKN"
        Try
            Dim dt As DataTable = Await DatabaseHelper.ExecuteQueryAsync(sql,
                New SqlParameter("@TCKN", tckn))

            If dt.Rows.Count > 0 Then
                Dim row As DataRow = dt.Rows(0)
                CustomerID       = CInt(row("CustomerID"))
                txtName.Text     = row("FullName").ToString()
                mtbPhone.Text    = row("PhoneNumber").ToString()
                txtEmail.Text    = If(row("Email") Is DBNull.Value, "", row("Email").ToString())
                lblStatus.Text   = "✅ Müşteri bulundu (ID: " & CustomerID & ")"
                lblStatus.ForeColor = Color.LimeGreen
            Else
                CustomerID = -1
                lblStatus.Text      = "⚠ Kayıt bulunamadı — bilgileri doldurup kaydedin."
                lblStatus.ForeColor = Color.Orange
            End If
        Catch ex As Exception
            MessageBox.Show("Sorgulama hatası: " & ex.Message)
        End Try
    End Sub

    ' ── Müşteri Kaydet ───────────────────────────────────────
    Private Async Sub BtnSave_Click(sender As Object, e As EventArgs)
        Dim tckn  As String = mtbTCKN.Text.Replace("_", "").Trim()
        Dim name  As String = txtName.Text.Trim()
        Dim phone As String = mtbPhone.Text.Replace("_", "").Trim()

        ' Validasyon
        Dim valid As Boolean = True
        If tckn.Length <> 11 Then
            epCustomer.SetError(mtbTCKN, "Geçerli TCKN giriniz.") : valid = False
        End If
        If String.IsNullOrWhiteSpace(name) Then
            epCustomer.SetError(txtName, "Ad Soyad zorunludur.") : valid = False
        End If
        If Not valid Then Return

        Try
            CustomerID = Await DatabaseHelper.GetOrCreateCustomerAsync(
                tckn, name, phone, txtEmail.Text.Trim())
            lblStatus.Text      = "✅ Müşteri kaydedildi (ID: " & CustomerID & ")"
            lblStatus.ForeColor = Color.LimeGreen
            Me.DialogResult     = DialogResult.OK
        Catch ex As Exception
            MessageBox.Show("Kayıt hatası: " & ex.Message)
        End Try
    End Sub

End Class
