Imports System.Drawing
Imports System.Windows.Forms

' ============================================================
' TEMA YÖNETİCİSİ MODÜLü
' Tüm renk sabitleri ve ApplyTheme helper burada toplanmıştır.
' Form kodundan bağımsız olarak tüm formlar bunu kullanır.
' ============================================================
Public Module ThemeManager

    ' ── Renk Paleti (Deep Sea Blue / Abyssal Drift) ─────────
    Public ReadOnly CLR_BG_DARK   As Color = ColorTranslator.FromHtml("#061827")
    Public ReadOnly CLR_BG_MID    As Color = ColorTranslator.FromHtml("#0b2d3d")
    Public ReadOnly CLR_ACCENT    As Color = ColorTranslator.FromHtml("#4fbdbb")
    Public ReadOnly CLR_TEXT      As Color = ColorTranslator.FromHtml("#e0f7f5")
    Public ReadOnly CLR_TEXT_DIM  As Color = ColorTranslator.FromHtml("#d7f2ef")
    Public ReadOnly CLR_ROOM_FULL As Color = Color.IndianRed
    Public ReadOnly CLR_ROOM_FREE As Color = Color.MediumSeaGreen
    Public ReadOnly CLR_ROOM_SEL  As Color = ColorTranslator.FromHtml("#4fbdbb")
    Public ReadOnly CLR_BORDER    As Color = ColorTranslator.FromHtml("#1a4a5a")

    ' ── Fontlar ─────────────────────────────────────────────
    Public ReadOnly FONT_TITLE   As New Font("Segoe UI", 13, FontStyle.Bold)
    Public ReadOnly FONT_SECTION As New Font("Segoe UI", 11, FontStyle.Bold)
    Public ReadOnly FONT_BODY    As New Font("Segoe UI", 10)
    Public ReadOnly FONT_SMALL   As New Font("Segoe UI", 9)
    Public ReadOnly FONT_MONO    As New Font("Consolas", 10)

    ' ────────────────────────────────────────────────────────
    ' Bir Form üzerindeki tüm kontrollere tema uygular.
    ' Recursive olarak tüm child kontrolları dolaşır.
    ' ────────────────────────────────────────────────────────
    Public Sub ApplyTheme(form As Form)
        form.BackColor = CLR_BG_DARK
        form.ForeColor = CLR_TEXT
        form.Font      = FONT_BODY
        ApplyToControls(form.Controls)
    End Sub

    Private Sub ApplyToControls(controls As Control.ControlCollection)
        For Each ctrl As Control In controls
            Select Case ctrl.GetType().Name

                Case "TabControl"
                    ctrl.BackColor = CLR_BG_DARK
                    ctrl.ForeColor = CLR_TEXT

                Case "TabPage"
                    ctrl.BackColor = CLR_BG_MID
                    ctrl.ForeColor = CLR_TEXT

                Case "SplitContainer"
                    ctrl.BackColor = CLR_BG_DARK
                    CType(ctrl, SplitContainer).Panel1.BackColor = CLR_BG_DARK
                    CType(ctrl, SplitContainer).Panel2.BackColor = CLR_BG_MID

                Case "Panel"
                    ctrl.BackColor = CLR_BG_MID

                Case "TreeView"
                    Dim tv As TreeView = CType(ctrl, TreeView)
                    tv.BackColor   = CLR_BG_DARK
                    tv.ForeColor   = CLR_TEXT
                    tv.BorderStyle = BorderStyle.None

                Case "DataGridView"
                    Dim dgv As DataGridView = CType(ctrl, DataGridView)
                    dgv.BackgroundColor    = CLR_BG_MID
                    dgv.GridColor          = CLR_BORDER
                    dgv.DefaultCellStyle.BackColor = CLR_BG_MID
                    dgv.DefaultCellStyle.ForeColor = CLR_TEXT
                    dgv.DefaultCellStyle.SelectionBackColor = CLR_ACCENT
                    dgv.DefaultCellStyle.SelectionForeColor = CLR_BG_DARK
                    dgv.ColumnHeadersDefaultCellStyle.BackColor = CLR_BG_DARK
                    dgv.ColumnHeadersDefaultCellStyle.ForeColor = CLR_ACCENT
                    dgv.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9, FontStyle.Bold)
                    dgv.EnableHeadersVisualStyles = False
                    dgv.RowHeadersVisible         = False

                Case "Label"
                    ctrl.BackColor = Color.Transparent
                    ctrl.ForeColor = CLR_TEXT

                Case "Button"
                    Dim btn As Button = CType(ctrl, Button)
                    btn.BackColor  = CLR_ACCENT
                    btn.ForeColor  = CLR_BG_DARK
                    btn.FlatStyle  = FlatStyle.Flat
                    btn.Font       = New Font("Segoe UI", 10, FontStyle.Bold)
                    btn.Cursor     = Cursors.Hand
                    btn.FlatAppearance.BorderSize = 0

                Case "ComboBox"
                    ctrl.BackColor = CLR_BG_MID
                    ctrl.ForeColor = CLR_TEXT

                Case "TextBox", "MaskedTextBox"
                    ctrl.BackColor = CLR_BG_MID
                    ctrl.ForeColor = CLR_TEXT
                    ctrl.Font      = FONT_BODY

                Case "DateTimePicker"
                    ctrl.BackColor = CLR_BG_MID
                    ctrl.ForeColor = CLR_TEXT

                Case "FlowLayoutPanel"
                    ctrl.BackColor = CLR_BG_DARK

                Case "GroupBox"
                    ctrl.BackColor = CLR_BG_MID
                    ctrl.ForeColor = CLR_ACCENT

                Case "StatusStrip"
                    ctrl.BackColor = CLR_BG_DARK
                    ctrl.ForeColor = CLR_TEXT

                Case "PictureBox"
                    ctrl.BackColor = CLR_BG_DARK

            End Select

            ' Alt kontrolleri de gez
            If ctrl.Controls.Count > 0 Then
                ApplyToControls(ctrl.Controls)
            End If
        Next
    End Sub

    ' ────────────────────────────────────────────────────────
    ' Bir butonu Oceangate aksent stiline çevir
    ' ────────────────────────────────────────────────────────
    Public Sub StyleAccentButton(btn As Button)
        btn.BackColor  = CLR_ACCENT
        btn.ForeColor  = CLR_BG_DARK
        btn.FlatStyle  = FlatStyle.Flat
        btn.Font       = New Font("Segoe UI", 10, FontStyle.Bold)
        btn.Cursor     = Cursors.Hand
        btn.FlatAppearance.BorderSize = 0
    End Sub

    ' ────────────────────────────────────────────────────────
    ' Okyanus haritasını PictureBox'a yükle
    ' ────────────────────────────────────────────────────────
    Public Sub LoadOceanMap(picBox As PictureBox)
        Try
            Dim mapPath As String = IO.Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Resources", "ocean_map.png")

            If IO.File.Exists(mapPath) Then
                ' Image.FromFile dosyayı kilitlediği için (özellikle Designer açıkken MSBuild hatasına yol açar),
                ' dosyayı MemoryStream üzerinden yükleyerek kilitlemeyi önlüyoruz.
                Dim bytes As Byte() = IO.File.ReadAllBytes(mapPath)
                Dim ms As New IO.MemoryStream(bytes)
                picBox.Image    = Image.FromStream(ms)
                picBox.SizeMode = PictureBoxSizeMode.Zoom
            Else
                picBox.BackColor = CLR_BG_DARK
            End If
        Catch ex As Exception
            picBox.BackColor = CLR_BG_DARK
        End Try
    End Sub

End Module
