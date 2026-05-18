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
        Me.grpSummary       = New GroupBox()
        Me.lblTourCost      = New Label()
        Me.lblHotelCost     = New Label()
        Me.lblTax           = New Label()
        Me.lblGrandTotal    = New Label()
        Me.tabPayment       = New TabControl()
        Me.tpFiat           = New TabPage()
        Me.tpCrypto         = New TabPage()
        Me.lblCardNumber    = New Label()
        Me.mtbCardNumber    = New MaskedTextBox()
        Me.lblExpiry        = New Label()
        Me.mtbExpiry        = New MaskedTextBox()
        Me.lblCVV           = New Label()
        Me.mtbCVV           = New MaskedTextBox()
        Me.lblBTCAddressTitle = New Label()
        Me.txtBTCAddress    = New TextBox()
        Me.picQR            = New PictureBox()
        Me.lblInstructions  = New Label()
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
        Me.grpSummary.SuspendLayout()
        Me.tabPayment.SuspendLayout()
        Me.tpFiat.SuspendLayout()
        Me.tpCrypto.SuspendLayout()
        CType(Me.picQR, System.ComponentModel.ISupportInitialize).BeginInit()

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

        ' ── TabControl (Wizard Mode) ─────────────────────────
        Me.tabMain.Controls.Add(Me.tpRoutePlanning) ' Step 1: Destination
        Me.tabMain.Controls.Add(Me.tpSubSelection)  ' Step 2 & 3: Dates & Excursions
        Me.tabMain.Controls.Add(Me.tpHotelBooking)  ' Step 4: Hotel
        Me.tabMain.Controls.Add(Me.tpPayment)       ' Step 6: Payment (Step 5 Transfer will be added)
        Me.tabMain.Dock     = DockStyle.Fill
        Me.tabMain.Name     = "tabMain"
        Me.tabMain.Font     = New Font("Segoe UI", 10)
        ' Hide Tabs for Wizard Look
        Me.tabMain.Appearance = TabAppearance.FlatButtons
        Me.tabMain.ItemSize   = New Size(0, 1)
        Me.tabMain.SizeMode   = TabSizeMode.Fixed

        ' ── Tab 2 & 3: Tarih, Sefer ve Kalkış Yeri ───────────
        Me.tpSubSelection.Text    = "Tarih ve Sefer"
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

        Me.lblDeparture.Text     = "Başlangıç Tarihi"
        Me.lblDeparture.Font     = New Font("Segoe UI", 10, FontStyle.Bold)
        Me.lblDeparture.Location = New Point(20, y) : Me.lblDeparture.AutoSize = True
        pnl.Controls.Add(Me.lblDeparture) : y += 28

        Me.dtpDeparture.Location = New Point(20, y)
        Me.dtpDeparture.Size     = New Size(220, 28)
        Me.dtpDeparture.Name     = "dtpDeparture"
        Me.dtpDeparture.Format   = DateTimePickerFormat.Short
        pnl.Controls.Add(Me.dtpDeparture)

        Me.lblReturn.Text     = "Bitiş Tarihi"
        Me.lblReturn.Font     = New Font("Segoe UI", 10, FontStyle.Bold)
        Me.lblReturn.Location = New Point(260, y) : Me.lblReturn.AutoSize = True
        pnl.Controls.Add(Me.lblReturn)

        Me.dtpReturn.Location = New Point(260, y + 28)
        Me.dtpReturn.Size     = New Size(220, 28)
        Me.dtpReturn.Name     = "dtpReturn"
        Me.dtpReturn.Format   = DateTimePickerFormat.Short
        pnl.Controls.Add(Me.dtpReturn) : y += 75

        Dim lblDepartureCity As New Label() With {.Text = "Kalkış Yeri (Transfer)", .Font = New Font("Segoe UI", 10, FontStyle.Bold), .Location = New Point(20, y), .AutoSize = True}
        pnl.Controls.Add(lblDepartureCity) : y += 28
        Dim cmbDepartureCity As New ComboBox() With {.Name = "cmbDepartureCity", .Location = New Point(20, y), .Size = New Size(460, 30)}
        cmbDepartureCity.Items.AddRange({"Venedik, İtalya", "Miami, ABD", "Maldivler Havalimanı", "Dubai Limanı"})
        cmbDepartureCity.SelectedIndex = 0
        pnl.Controls.Add(cmbDepartureCity) : y += 50

        Me.btnNext1.Text     = "İleri: Otel Seçimi ▶"
        Me.btnNext1.Name     = "btnNext1"
        Me.btnNext1.Location = New Point(20, y)
        Me.btnNext1.Size     = New Size(220, 40)
        pnl.Controls.Add(Me.btnNext1)

        ' ── Tab 1: Gidilmek İstenen Yer (Hedef) ───────────────
        Me.tpRoutePlanning.Text    = "Hedef Seçimi"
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

        Me.btnNext2.Text   = "İleri: Tarih ve Sefer Seçimi ▶"
        Me.btnNext2.Name   = "btnNext2"
        Me.btnNext2.Dock   = DockStyle.Bottom
        Me.btnNext2.Height = 50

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

        Me.btnNext3.Text     = "İleri: Ara Rota ve Plan ▶"
        Me.btnNext3.Name     = "btnNext3"
        Me.btnNext3.Location = New Point(10, hy)
        Me.btnNext3.Size     = New Size(220, 40)
        pnlHotel.Controls.Add(Me.btnNext3)

        ' Sağ Panel: MonthCalendar
        Me.mcHotelCalendar.Dock    = DockStyle.Top
        Me.mcHotelCalendar.Name    = "mcHotelCalendar"
        Me.mcHotelCalendar.MinDate = DateTime.Today
        splitHotel.Panel2.Controls.Add(Me.mcHotelCalendar)

        ' ── Yeni Sekme: Ara Rota ve Süre Planı ───────────────
        Dim tpTransfer As New TabPage("Transfer ve Ara Rota")
        tpTransfer.Name = "tpTransfer"
        tpTransfer.Padding = New Padding(20)
        
        Dim lblTransferInfo As New Label() With {.Text = "Seyahat Planı ve Ulaşım Detayları", .Font = New Font("Segoe UI", 16, FontStyle.Bold), .Dock = DockStyle.Top, .Height = 50}
        Dim txtTransferPlan As New TextBox() With {.Multiline = True, .ReadOnly = True, .Dock = DockStyle.Fill, .Font = New Font("Consolas", 11), .ScrollBars = ScrollBars.Vertical, .Name = "txtTransferPlan"}
        
        Dim btnNext4 As New Button() With {.Text = "İleri: Özet ve Ödeme ▶", .Name = "btnNext4", .Dock = DockStyle.Bottom, .Height = 50}
        
        tpTransfer.Controls.Add(txtTransferPlan)
        tpTransfer.Controls.Add(btnNext4)
        tpTransfer.Controls.Add(lblTransferInfo)
        Me.tabMain.Controls.Add(tpTransfer)
        Me.txtTransferPlan = txtTransferPlan
        Me.btnNext4 = btnNext4

        ' ── Tab 6: Fatura / Ödeme ───────────────────────────
        Me.tpPayment.Text    = "Fatura / Ödeme"
        Me.tpPayment.Name    = "tpPayment"
        Me.tpPayment.Padding = New Padding(20)

        ' Fatura Dökümü (Summary)
        Me.grpSummary.Text = "Fatura Dökümü"
        Me.grpSummary.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        Me.grpSummary.Dock = DockStyle.Top
        Me.grpSummary.Height = 150
        Me.grpSummary.Name = "grpSummary"

        Me.lblTourCost.Text = "Denizaltı Turu: "
        Me.lblTourCost.Font = New Font("Segoe UI", 10)
        Me.lblTourCost.Location = New Point(20, 30)
        Me.lblTourCost.AutoSize = True
        
        Me.lblHotelCost.Text = "Otel Konaklaması: "
        Me.lblHotelCost.Font = New Font("Segoe UI", 10)
        Me.lblHotelCost.Location = New Point(20, 60)
        Me.lblHotelCost.AutoSize = True
        
        Me.lblTax.Text = "Vergi (%18): "
        Me.lblTax.Font = New Font("Segoe UI", 10)
        Me.lblTax.Location = New Point(20, 90)
        Me.lblTax.AutoSize = True

        Me.lblGrandTotal.Text = "TOPLAM TUTAR: "
        Me.lblGrandTotal.Font = New Font("Segoe UI", 12, FontStyle.Bold)
        Me.lblGrandTotal.Location = New Point(20, 120)
        Me.lblGrandTotal.AutoSize = True

        Me.grpSummary.Controls.Add(Me.lblTourCost)
        Me.grpSummary.Controls.Add(Me.lblHotelCost)
        Me.grpSummary.Controls.Add(Me.lblTax)
        Me.grpSummary.Controls.Add(Me.lblGrandTotal)

        ' İç Sekmeler (Fiat / Kripto)
        Me.tabPayment.Dock = DockStyle.Fill
        Me.tabPayment.Name = "tabPayment"
        Me.tabPayment.Padding = New Point(15, 8)
        
        Me.tpFiat.Text = "Kredi/Banka Kartı"
        Me.tpFiat.Name = "tpFiat"
        Me.tpFiat.Padding = New Padding(20)

        Me.lblCardNumber.Text = "Kart Numarası:"
        Me.lblCardNumber.Location = New Point(20, 25)
        Me.lblCardNumber.AutoSize = True

        Me.mtbCardNumber.Mask = "0000 0000 0000 0000"
        Me.mtbCardNumber.Font = New Font("Consolas", 12)
        Me.mtbCardNumber.Location = New Point(150, 22)
        Me.mtbCardNumber.Size = New Size(220, 29)
        Me.mtbCardNumber.Name = "mtbCardNumber"

        Me.lblExpiry.Text = "Son Kullanma:"
        Me.lblExpiry.Location = New Point(20, 75)
        Me.lblExpiry.AutoSize = True

        Me.mtbExpiry.Mask = "00/00"
        Me.mtbExpiry.Font = New Font("Consolas", 12)
        Me.mtbExpiry.Location = New Point(150, 72)
        Me.mtbExpiry.Size = New Size(60, 29)
        Me.mtbExpiry.Name = "mtbExpiry"

        Me.lblCVV.Text = "CVV:"
        Me.lblCVV.Location = New Point(230, 75)
        Me.lblCVV.AutoSize = True

        Me.mtbCVV.Mask = "000"
        Me.mtbCVV.Font = New Font("Consolas", 12)
        Me.mtbCVV.Location = New Point(280, 72)
        Me.mtbCVV.Size = New Size(50, 29)
        Me.mtbCVV.Name = "mtbCVV"

        Me.tpFiat.Controls.Add(Me.lblCardNumber)
        Me.tpFiat.Controls.Add(Me.mtbCardNumber)
        Me.tpFiat.Controls.Add(Me.lblExpiry)
        Me.tpFiat.Controls.Add(Me.mtbExpiry)
        Me.tpFiat.Controls.Add(Me.lblCVV)
        Me.tpFiat.Controls.Add(Me.mtbCVV)

        Me.tpCrypto.Text = "Kripto Para (BTC)"
        Me.tpCrypto.Name = "tpCrypto"
        Me.tpCrypto.Padding = New Padding(20)

        Me.lblInstructions.Text = "Lütfen aşağıdaki adrese tam tutarı BTC olarak gönderiniz:"
        Me.lblInstructions.Location = New Point(20, 20)
        Me.lblInstructions.AutoSize = True

        Me.lblBTCAddressTitle.Text = "BTC Cüzdan Adresi:"
        Me.lblBTCAddressTitle.Location = New Point(20, 60)
        Me.lblBTCAddressTitle.AutoSize = True

        Me.txtBTCAddress.Text = "bc1qxy2kgdygjrsqtzq2n0yrf2493p83kkfjhx0wlh"
        Me.txtBTCAddress.ReadOnly = True
        Me.txtBTCAddress.Font = New Font("Consolas", 10)
        Me.txtBTCAddress.Location = New Point(160, 58)
        Me.txtBTCAddress.Size = New Size(350, 25)
        Me.txtBTCAddress.Name = "txtBTCAddress"

        Me.picQR.Location = New Point(160, 100)
        Me.picQR.Size = New Size(120, 120)
        Me.picQR.SizeMode = PictureBoxSizeMode.StretchImage
        Me.picQR.Name = "picQR"
        Me.picQR.BackColor = Color.White

        Me.tpCrypto.Controls.Add(Me.lblInstructions)
        Me.tpCrypto.Controls.Add(Me.lblBTCAddressTitle)
        Me.tpCrypto.Controls.Add(Me.txtBTCAddress)
        Me.tpCrypto.Controls.Add(Me.picQR)

        Me.tabPayment.Controls.Add(Me.tpFiat)
        Me.tabPayment.Controls.Add(Me.tpCrypto)

        Me.btnSaveBooking.Text   = "✅  Ödemeyi Tamamla ve Rezervasyonu Onayla"
        Me.btnSaveBooking.Name   = "btnSaveBooking"
        Me.btnSaveBooking.Size   = New Size(320, 50)
        Me.btnSaveBooking.Font   = New Font("Segoe UI", 12, FontStyle.Bold)
        Me.btnSaveBooking.Dock   = DockStyle.Bottom
        
        Me.tpPayment.Controls.Add(Me.tabPayment)
        Me.tpPayment.Controls.Add(Me.grpSummary)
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
        Me.grpSummary.ResumeLayout(False)
        Me.grpSummary.PerformLayout()
        Me.tabPayment.ResumeLayout(False)
        Me.tpFiat.ResumeLayout(False)
        Me.tpFiat.PerformLayout()
        Me.tpCrypto.ResumeLayout(False)
        Me.tpCrypto.PerformLayout()
        CType(Me.picQR, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents txtTransferPlan As TextBox
    Friend WithEvents btnNext4        As Button
    Friend WithEvents grpSummary      As GroupBox
    Friend WithEvents lblTourCost     As Label
    Friend WithEvents lblHotelCost    As Label
    Friend WithEvents lblTax          As Label
    Friend WithEvents lblGrandTotal   As Label
    Friend WithEvents tabPayment      As TabControl
    Friend WithEvents tpFiat          As TabPage
    Friend WithEvents tpCrypto        As TabPage
    Friend WithEvents lblCardNumber   As Label
    Friend WithEvents mtbCardNumber   As MaskedTextBox
    Friend WithEvents lblExpiry       As Label
    Friend WithEvents mtbExpiry       As MaskedTextBox
    Friend WithEvents lblCVV          As Label
    Friend WithEvents mtbCVV          As MaskedTextBox
    Friend WithEvents lblBTCAddressTitle As Label
    Friend WithEvents txtBTCAddress   As TextBox
    Friend WithEvents picQR           As PictureBox
    Friend WithEvents lblInstructions As Label
    Friend WithEvents lblTotalCost    As Label
    Friend WithEvents btnSaveBooking  As Button
    Friend WithEvents epMain          As ErrorProvider
    Friend WithEvents toolTipMain     As ToolTip
End Class
