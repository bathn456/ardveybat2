Imports System.Windows.Forms
Imports System.Drawing

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmOceanGate
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New System.ComponentModel.Container()

        ' ── Kontrol Tanımları ───────────────────────────────
        Me.statusStrip      = New StatusStrip()
        Me.tsProgress       = New ToolStripProgressBar()
        Me.tsLabel          = New ToolStripStatusLabel()
        Me.tabMain          = New TabControl()
        Me.tpSubSelection   = New TabPage()
        Me.tpRoutePlanning  = New TabPage()
        Me.tpHotelBooking   = New TabPage()
        Me.tpPayment        = New TabPage()
        Me.splitMain        = New SplitContainer()
        Me.tvRoutes         = New TreeView()

        ' Tab 1 Kontrolleri
        Me.lblSubTitle      = New Label()
        Me.cmbSubmarines    = New ComboBox()
        Me.lblExcursion     = New Label()
        Me.cmbExcursions    = New ComboBox()
        Me.lblDeparture     = New Label()
        Me.dtpDeparture     = New DateTimePicker()
        Me.lblReturn        = New Label()
        Me.dtpReturn        = New DateTimePicker()
        Me.lblPassengers    = New Label()
        Me.nudPassengers    = New NumericUpDown()
        Me.lblTCKN          = New Label()
        Me.mtbTCKN          = New MaskedTextBox()
        Me.lblPhone         = New Label()
        Me.mtbPhone         = New MaskedTextBox()
        Me.btnNext1         = New Button()

        ' Tab 2 Kontrolleri
        Me.dgvRouteStops    = New DataGridView()
        Me.colStopNo        = New DataGridViewTextBoxColumn()
        Me.colCoordinates   = New DataGridViewTextBoxColumn()
        Me.colActivity      = New DataGridViewComboBoxColumn()
        Me.picMap           = New PictureBox()
        Me.lblDistance      = New Label()
        Me.lblSelectedRoute = New Label()
        Me.btnClearMap      = New Button()
        Me.btnNext2         = New Button()

        ' Tab 3 Kontrolleri
        Me.lblHotel         = New Label()
        Me.cmbHotels        = New ComboBox()
        Me.lblBoardType     = New Label()
        Me.cmbBoardType     = New ComboBox()
        Me.flpRooms         = New FlowLayoutPanel()
        Me.mcHotelCalendar  = New MonthCalendar()
        Me.lblSelectedRoom  = New Label()
        Me.lblRoomSummary   = New Label()
        Me.btnNext3         = New Button()

        ' Tab 4 Kontrolleri
        Me.lblTotalCost     = New Label()
        Me.btnSaveBooking   = New Button()

        ' Yardımcılar
        Me.epMain           = New ErrorProvider(components)
        Me.toolTipMain      = New ToolTip(components)

        ' ── Suspend Layout ──────────────────────────────────
        Me.SuspendLayout()
        CType(Me.splitMain, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.splitMain.Panel1.SuspendLayout()
        Me.splitMain.Panel2.SuspendLayout()
        Me.splitMain.SuspendLayout()
        CType(Me.nudPassengers, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvRouteStops, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picMap, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.epMain, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tabMain.SuspendLayout()
        Me.tpSubSelection.SuspendLayout()
        Me.tpRoutePlanning.SuspendLayout()
        Me.tpHotelBooking.SuspendLayout()
        Me.tpPayment.SuspendLayout()

        ' ── StatusStrip ──────────────────────────────────────
        Me.statusStrip.Items.AddRange(New ToolStripItem() {Me.tsProgress, Me.tsLabel})
        Me.statusStrip.Location = New Point(0, 671)
        Me.statusStrip.Name = "statusStrip"
        Me.statusStrip.Size = New Size(1280, 26)

        Me.tsProgress.Name    = "tsProgress"
        Me.tsProgress.Size    = New Size(150, 20)
        Me.tsProgress.Visible = False
        Me.tsProgress.Style   = ProgressBarStyle.Marquee

        Me.tsLabel.Name = "tsLabel"
        Me.tsLabel.Text = "Hazır"

        ' ── TabControl ───────────────────────────────────────
        Me.tabMain.Controls.Add(Me.tpSubSelection)
        Me.tabMain.Controls.Add(Me.tpRoutePlanning)
        Me.tabMain.Controls.Add(Me.tpHotelBooking)
        Me.tabMain.Controls.Add(Me.tpPayment)
        Me.tabMain.Dock     = DockStyle.Fill
        Me.tabMain.Name     = "tabMain"
        Me.tabMain.Font     = New Font("Segoe UI", 10)
        Me.tabMain.ItemSize = New Size(220, 34)
        Me.tabMain.SizeMode = TabSizeMode.Fixed

        ' ── Tab 1: Denizaltı ve Zaman Seçimi ────────────────
        Me.tpSubSelection.Text    = "🚢  Denizaltı ve Zaman"
        Me.tpSubSelection.Name    = "tpSubSelection"
        Me.tpSubSelection.Padding = New Padding(10)
        Me.tpSubSelection.Controls.Add(Me.splitMain)

        Me.splitMain.Dock             = DockStyle.Fill
        Me.splitMain.Name             = "splitMain"
        Me.splitMain.SplitterDistance = 250
        Me.splitMain.Panel1.Controls.Add(Me.tvRoutes)

        Me.tvRoutes.Dock      = DockStyle.Fill
        Me.tvRoutes.Name      = "tvRoutes"
        Me.tvRoutes.ShowLines = True
        Me.tvRoutes.Font      = New Font("Segoe UI", 9.5F)

        ' Panel2 içeriği
        Dim pnl As New Panel() With {
            .Dock = DockStyle.Fill,
            .AutoScroll = True
        }
        Me.splitMain.Panel2.Controls.Add(pnl)

        Dim y As Integer = 20

        Me.lblSubTitle.Text     = "Denizaltı Seçimi"
        Me.lblSubTitle.Font     = New Font("Segoe UI", 11, FontStyle.Bold)
        Me.lblSubTitle.Location = New Point(20, y) : Me.lblSubTitle.AutoSize = True
        pnl.Controls.Add(Me.lblSubTitle) : y += 35

        Me.cmbSubmarines.Location = New Point(20, y)
        Me.cmbSubmarines.Size     = New Size(480, 30)
        Me.cmbSubmarines.Name     = "cmbSubmarines"
        pnl.Controls.Add(Me.cmbSubmarines) : y += 45

        Me.lblExcursion.Text     = "Etkinlik / Excursion"
        Me.lblExcursion.Font     = New Font("Segoe UI", 11, FontStyle.Bold)
        Me.lblExcursion.Location = New Point(20, y) : Me.lblExcursion.AutoSize = True
        pnl.Controls.Add(Me.lblExcursion) : y += 30

        Me.cmbExcursions.Location = New Point(20, y)
        Me.cmbExcursions.Size     = New Size(480, 30)
        Me.cmbExcursions.Name     = "cmbExcursions"
        pnl.Controls.Add(Me.cmbExcursions) : y += 45

        Me.lblDeparture.Text     = "Gidiş Tarihi"
        Me.lblDeparture.Font     = New Font("Segoe UI", 10, FontStyle.Bold)
        Me.lblDeparture.Location = New Point(20, y) : Me.lblDeparture.AutoSize = True
        pnl.Controls.Add(Me.lblDeparture) : y += 28

        Me.dtpDeparture.Location = New Point(20, y)
        Me.dtpDeparture.Size     = New Size(220, 28)
        Me.dtpDeparture.Name     = "dtpDeparture"
        Me.dtpDeparture.Format   = DateTimePickerFormat.Short
        pnl.Controls.Add(Me.dtpDeparture)

        Me.lblReturn.Text     = "Dönüş Tarihi"
        Me.lblReturn.Font     = New Font("Segoe UI", 10, FontStyle.Bold)
        Me.lblReturn.Location = New Point(260, y) : Me.lblReturn.AutoSize = True
        pnl.Controls.Add(Me.lblReturn)

        Me.dtpReturn.Location = New Point(260, y + 28)
        Me.dtpReturn.Size     = New Size(220, 28)
        Me.dtpReturn.Name     = "dtpReturn"
        Me.dtpReturn.Format   = DateTimePickerFormat.Short
        pnl.Controls.Add(Me.dtpReturn) : y += 75

        Me.lblPassengers.Text     = "Yolcu Sayısı (Maks. kapasiteye göre otomatik sınırlandırılır)"
        Me.lblPassengers.Font     = New Font("Segoe UI", 9)
        Me.lblPassengers.Location = New Point(20, y) : Me.lblPassengers.AutoSize = True
        pnl.Controls.Add(Me.lblPassengers) : y += 25

        Me.nudPassengers.Location = New Point(20, y)
        Me.nudPassengers.Size     = New Size(80, 28)
        Me.nudPassengers.Name     = "nudPassengers"
        Me.nudPassengers.Minimum  = 1
        Me.nudPassengers.Maximum  = 50
        Me.nudPassengers.Value    = 1
        pnl.Controls.Add(Me.nudPassengers) : y += 45

        Me.lblTCKN.Text     = "T.C. Kimlik No"
        Me.lblTCKN.Font     = New Font("Segoe UI", 10, FontStyle.Bold)
        Me.lblTCKN.Location = New Point(20, y) : Me.lblTCKN.AutoSize = True
        pnl.Controls.Add(Me.lblTCKN) : y += 28

        Me.mtbTCKN.Location = New Point(20, y)
        Me.mtbTCKN.Size     = New Size(200, 28)
        Me.mtbTCKN.Name     = "mtbTCKN"
        Me.mtbTCKN.Mask     = "00000000000"
        Me.mtbTCKN.Font     = New Font("Segoe UI", 11)
        pnl.Controls.Add(Me.mtbTCKN) : y += 45

        Me.lblPhone.Text     = "Telefon Numarası"
        Me.lblPhone.Font     = New Font("Segoe UI", 10, FontStyle.Bold)
        Me.lblPhone.Location = New Point(20, y) : Me.lblPhone.AutoSize = True
        pnl.Controls.Add(Me.lblPhone) : y += 28

        Me.mtbPhone.Location = New Point(20, y)
        Me.mtbPhone.Size     = New Size(200, 28)
        Me.mtbPhone.Name     = "mtbPhone"
        Me.mtbPhone.Mask     = "(000) 000-0000"
        Me.mtbPhone.Font     = New Font("Segoe UI", 11)
        pnl.Controls.Add(Me.mtbPhone) : y += 50

        Me.btnNext1.Text     = "İleri: Rota Planlama ▶"
        Me.btnNext1.Name     = "btnNext1"
        Me.btnNext1.Location = New Point(20, y)
        Me.btnNext1.Size     = New Size(220, 40)
        pnl.Controls.Add(Me.btnNext1)

        ' ── Tab 2: Rota ve Etkinlik Planlama ────────────────
        Me.tpRoutePlanning.Text    = "🗺️  Rota Planlama"
        Me.tpRoutePlanning.Name    = "tpRoutePlanning"
        Me.tpRoutePlanning.Padding = New Padding(10)

        Dim splitRoute As New SplitContainer()
        splitRoute.Dock             = DockStyle.Fill
        splitRoute.SplitterDistance = 350
        Me.tpRoutePlanning.Controls.Add(splitRoute)

        ' Sol: DataGridView
        Me.colStopNo.HeaderText = "No"
        Me.colStopNo.Name       = "colStopNo"
        Me.colStopNo.Width      = 40
        Me.colStopNo.ReadOnly   = True

        Me.colCoordinates.HeaderText = "Koordinat (X/Y)"
        Me.colCoordinates.Name       = "colCoordinates"
        Me.colCoordinates.Width      = 140
        Me.colCoordinates.ReadOnly   = True

        Me.colActivity.HeaderText    = "Etkinlik"
        Me.colActivity.Name          = "colActivity"
        Me.colActivity.Width         = 150

        Me.dgvRouteStops.Columns.AddRange(New DataGridViewColumn() {
            Me.colStopNo, Me.colCoordinates, Me.colActivity})
        Me.dgvRouteStops.Dock              = DockStyle.Fill
        Me.dgvRouteStops.Name              = "dgvRouteStops"
        Me.dgvRouteStops.AllowUserToAddRows = False
        Me.dgvRouteStops.RowHeadersVisible  = False
        Me.dgvRouteStops.SelectionMode      = DataGridViewSelectionMode.FullRowSelect
        splitRoute.Panel1.Controls.Add(Me.dgvRouteStops)

        Me.lblSelectedRoute.Text     = "Rota seçilmedi"
        Me.lblSelectedRoute.Font     = New Font("Segoe UI", 9, FontStyle.Italic)
        Me.lblSelectedRoute.Dock     = DockStyle.Top
        Me.lblSelectedRoute.Name     = "lblSelectedRoute"
        Me.lblSelectedRoute.Height   = 25

        Me.lblDistance.Text   = "Toplam Mesafe: —"
        Me.lblDistance.Font   = New Font("Segoe UI", 10, FontStyle.Bold)
        Me.lblDistance.Dock   = DockStyle.Bottom
        Me.lblDistance.Name   = "lblDistance"
        Me.lblDistance.Height = 28

        Me.btnClearMap.Text   = "🗑 Haritayı Temizle"
        Me.btnClearMap.Name   = "btnClearMap"
        Me.btnClearMap.Dock   = DockStyle.Bottom
        Me.btnClearMap.Height = 36
        Me.btnClearMap.Size   = New Size(150, 36)

        Me.btnNext2.Text   = "İleri: Otel Rezervasyon ▶"
        Me.btnNext2.Name   = "btnNext2"
        Me.btnNext2.Dock   = DockStyle.Bottom
        Me.btnNext2.Height = 36

        ' Sağ: PictureBox (harita)
        Me.picMap.Dock      = DockStyle.Fill
        Me.picMap.Name      = "picMap"
        Me.picMap.SizeMode  = PictureBoxSizeMode.Zoom
        Me.picMap.BackColor = Color.FromArgb(6, 24, 39)
        Me.picMap.Cursor    = Cursors.Cross
        splitRoute.Panel2.Controls.Add(Me.picMap)
        splitRoute.Panel1.Controls.Add(Me.lblSelectedRoute)
        splitRoute.Panel1.Controls.Add(Me.lblDistance)
        splitRoute.Panel1.Controls.Add(Me.btnClearMap)
        splitRoute.Panel1.Controls.Add(Me.btnNext2)

        ' ── Tab 3: Otel Rezervasyonu ─────────────────────────
        Me.tpHotelBooking.Text    = "🏨  Otel Rezervasyon"
        Me.tpHotelBooking.Name    = "tpHotelBooking"
        Me.tpHotelBooking.Padding = New Padding(10)

        Dim splitHotel As New SplitContainer()
        splitHotel.Dock             = DockStyle.Fill
        splitHotel.SplitterDistance = 500
        Me.tpHotelBooking.Controls.Add(splitHotel)

        ' Sol Panel
        Dim pnlHotel As New Panel() With {.Dock = DockStyle.Fill, .AutoScroll = True}
        splitHotel.Panel1.Controls.Add(pnlHotel)

        Dim hy As Integer = 10
        Me.lblHotel.Text     = "Su Altı Otel"
        Me.lblHotel.Font     = New Font("Segoe UI", 11, FontStyle.Bold)
        Me.lblHotel.Location = New Point(10, hy) : Me.lblHotel.AutoSize = True
        pnlHotel.Controls.Add(Me.lblHotel) : hy += 30

        Me.cmbHotels.Location = New Point(10, hy)
        Me.cmbHotels.Size     = New Size(460, 30)
        Me.cmbHotels.Name     = "cmbHotels"
        pnlHotel.Controls.Add(Me.cmbHotels) : hy += 45

        Me.lblBoardType.Text     = "Konaklama / Yemek Planı"
        Me.lblBoardType.Font     = New Font("Segoe UI", 11, FontStyle.Bold)
        Me.lblBoardType.Location = New Point(10, hy) : Me.lblBoardType.AutoSize = True
        pnlHotel.Controls.Add(Me.lblBoardType) : hy += 30

        Me.cmbBoardType.Location = New Point(10, hy)
        Me.cmbBoardType.Size     = New Size(460, 30)
        Me.cmbBoardType.Name     = "cmbBoardType"
        pnlHotel.Controls.Add(Me.cmbBoardType) : hy += 45

        Me.lblSelectedRoom.Text     = "Oda seçilmedi"
        Me.lblSelectedRoom.Font     = New Font("Segoe UI", 10, FontStyle.Bold)
        Me.lblSelectedRoom.Location = New Point(10, hy) : Me.lblSelectedRoom.AutoSize = True
        Me.lblSelectedRoom.Name     = "lblSelectedRoom"
        pnlHotel.Controls.Add(Me.lblSelectedRoom) : hy += 30

        Me.lblRoomSummary.Text     = ""
        Me.lblRoomSummary.Font     = New Font("Segoe UI", 9)
        Me.lblRoomSummary.Location = New Point(10, hy) : Me.lblRoomSummary.AutoSize = True
        Me.lblRoomSummary.Name     = "lblRoomSummary"
        pnlHotel.Controls.Add(Me.lblRoomSummary) : hy += 30

        Me.flpRooms.Location    = New Point(10, hy)
        Me.flpRooms.Size        = New Size(460, 280)
        Me.flpRooms.Name        = "flpRooms"
        Me.flpRooms.AutoScroll  = True
        Me.flpRooms.BorderStyle = BorderStyle.FixedSingle
        pnlHotel.Controls.Add(Me.flpRooms) : hy += 295

        Me.btnNext3.Text     = "İleri: Fatura / Ödeme ▶"
        Me.btnNext3.Name     = "btnNext3"
        Me.btnNext3.Location = New Point(10, hy)
        Me.btnNext3.Size     = New Size(220, 40)
        pnlHotel.Controls.Add(Me.btnNext3)

        ' Sağ Panel: MonthCalendar
        Me.mcHotelCalendar.Dock    = DockStyle.Top
        Me.mcHotelCalendar.Name    = "mcHotelCalendar"
        Me.mcHotelCalendar.MinDate = DateTime.Today
        splitHotel.Panel2.Controls.Add(Me.mcHotelCalendar)

        ' ── Tab 4: Fatura / Ödeme ───────────────────────────
        Me.tpPayment.Text    = "💳  Fatura / Ödeme"
        Me.tpPayment.Name    = "tpPayment"
        Me.tpPayment.Padding = New Padding(20)

        Me.lblTotalCost.Text     = "Toplam Tutar Hesaplanıyor..."
        Me.lblTotalCost.Font     = New Font("Segoe UI", 16, FontStyle.Bold)
        Me.lblTotalCost.Dock     = DockStyle.Top
        Me.lblTotalCost.Name     = "lblTotalCost"
        Me.lblTotalCost.Height   = 60
        Me.lblTotalCost.TextAlign = ContentAlignment.MiddleLeft
        Me.tpPayment.Controls.Add(Me.lblTotalCost)

        Me.btnSaveBooking.Text   = "✅  Rezervasyonu Onayla ve Kaydet"
        Me.btnSaveBooking.Name   = "btnSaveBooking"
        Me.btnSaveBooking.Size   = New Size(320, 50)
        Me.btnSaveBooking.Font   = New Font("Segoe UI", 12, FontStyle.Bold)
        Me.btnSaveBooking.Dock   = DockStyle.Bottom
        Me.tpPayment.Controls.Add(Me.btnSaveBooking)

        ' ── Ana Form ────────────────────────────────────────
        Me.AutoScaleDimensions = New SizeF(7.0!, 15.0!)
        Me.AutoScaleMode       = AutoScaleMode.Font
        Me.ClientSize          = New Size(1280, 720)
        Me.Controls.Add(Me.tabMain)
        Me.Controls.Add(Me.statusStrip)
        Me.Font                = New Font("Segoe UI", 9.75F)
        Me.MinimumSize         = New Size(1100, 680)
        Me.Name                = "FrmOceanGate"
        Me.StartPosition       = FormStartPosition.CenterScreen
        Me.Text                = "🌊  Oceangate — Lüks Denizaltı Turizm Sistemi  v1.0"

        ' ── Resume Layout ────────────────────────────────────
        Me.tabMain.ResumeLayout(False)
        Me.tpSubSelection.ResumeLayout(False)
        Me.tpRoutePlanning.ResumeLayout(False)
        Me.tpHotelBooking.ResumeLayout(False)
        Me.tpPayment.ResumeLayout(False)
        CType(Me.splitMain, System.ComponentModel.ISupportInitialize).EndInit()
        Me.splitMain.Panel1.ResumeLayout(False)
        Me.splitMain.Panel2.ResumeLayout(False)
        Me.splitMain.ResumeLayout(False)
        CType(Me.nudPassengers, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvRouteStops, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picMap, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.epMain, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    ' ── Kontrol Değişkenleri ────────────────────────────────
    Friend WithEvents statusStrip     As StatusStrip
    Friend WithEvents tsProgress      As ToolStripProgressBar
    Friend WithEvents tsLabel         As ToolStripStatusLabel
    Friend WithEvents tabMain         As TabControl
    Friend WithEvents tpSubSelection  As TabPage
    Friend WithEvents tpRoutePlanning As TabPage
    Friend WithEvents tpHotelBooking  As TabPage
    Friend WithEvents tpPayment       As TabPage
    Friend WithEvents splitMain       As SplitContainer
    Friend WithEvents tvRoutes        As TreeView
    Friend WithEvents lblSubTitle     As Label
    Friend WithEvents cmbSubmarines   As ComboBox
    Friend WithEvents lblExcursion    As Label
    Friend WithEvents cmbExcursions   As ComboBox
    Friend WithEvents lblDeparture    As Label
    Friend WithEvents dtpDeparture    As DateTimePicker
    Friend WithEvents lblReturn       As Label
    Friend WithEvents dtpReturn       As DateTimePicker
    Friend WithEvents lblPassengers   As Label
    Friend WithEvents nudPassengers   As NumericUpDown
    Friend WithEvents lblTCKN         As Label
    Friend WithEvents mtbTCKN         As MaskedTextBox
    Friend WithEvents lblPhone        As Label
    Friend WithEvents mtbPhone        As MaskedTextBox
    Friend WithEvents btnNext1        As Button
    Friend WithEvents dgvRouteStops   As DataGridView
    Friend WithEvents colStopNo       As DataGridViewTextBoxColumn
    Friend WithEvents colCoordinates  As DataGridViewTextBoxColumn
    Friend WithEvents colActivity     As DataGridViewComboBoxColumn
    Friend WithEvents picMap          As PictureBox
    Friend WithEvents lblDistance     As Label
    Friend WithEvents lblSelectedRoute As Label
    Friend WithEvents btnClearMap     As Button
    Friend WithEvents btnNext2        As Button
    Friend WithEvents lblHotel        As Label
    Friend WithEvents cmbHotels       As ComboBox
    Friend WithEvents lblBoardType    As Label
    Friend WithEvents cmbBoardType    As ComboBox
    Friend WithEvents flpRooms        As FlowLayoutPanel
    Friend WithEvents mcHotelCalendar As MonthCalendar
    Friend WithEvents lblSelectedRoom As Label
    Friend WithEvents lblRoomSummary  As Label
    Friend WithEvents btnNext3        As Button
    Friend WithEvents lblTotalCost    As Label
    Friend WithEvents btnSaveBooking  As Button
    Friend WithEvents epMain          As ErrorProvider
    Friend WithEvents toolTipMain     As ToolTip
End Class
