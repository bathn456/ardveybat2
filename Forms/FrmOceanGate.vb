Imports System.Data
Imports System.Data.SqlClient
Imports System.Drawing
Imports System.Windows.Forms

' ============================================================
' OCEANGATE - Ana Form
' Gelistiriciler: A. Batuhan Yilmaz (230401125)
'                 Arda Arslan      (230401052)
'                 Veysel Dalci     (230401066)
' Mimari: Event-Driven, Async/Await, 3-Tier
' ============================================================

Public Class FrmOceanGate

    ' ── Sabitler ────────────────────────────────────────────
    ' Bağlantı dizesi App.config'den DatabaseHelper üzerinden gelir
    Private ReadOnly Property CONN_STR As String
        Get
            Return DatabaseHelper.ConnectionString
        End Get
    End Property

    ' Tema Renkleri (Deep Sea Blue / Abyssal Drift)
    Private Shared ReadOnly CLR_BG_DARK   As Color = ColorTranslator.FromHtml("#061827")
    Private Shared ReadOnly CLR_BG_MID    As Color = ColorTranslator.FromHtml("#0b2d3d")
    Private Shared ReadOnly CLR_ACCENT    As Color = ColorTranslator.FromHtml("#4fbdbb")
    Private Shared ReadOnly CLR_TEXT      As Color = ColorTranslator.FromHtml("#e0f7f5")
    Private Shared ReadOnly CLR_ROOM_FULL As Color = Color.IndianRed
    Private Shared ReadOnly CLR_ROOM_FREE As Color = Color.MediumSeaGreen

    ' ── Degiskenler ─────────────────────────────────────────
    Private _selectedRoomID As Integer = -1
    Private _routePoints    As New List(Of Point)()

    ' ── Titreme Engelleme (WS_EX_COMPOSITED) ────────────────
    Protected Overrides ReadOnly Property CreateParams() As CreateParams
        Get
            Dim cp As CreateParams = MyBase.CreateParams
            cp.ExStyle = cp.ExStyle Or &H2000000    ' WS_EX_COMPOSITED
            Return cp
        End Get
    End Property

    ' ── Form Yuklenme Olayi ──────────────────────────────────
    Private Async Sub FrmOceanGate_Load(sender As Object, e As EventArgs) _
        Handles MyBase.Load

        ' Double Buffering
        Me.DoubleBuffered = True
        Me.SetStyle(ControlStyles.OptimizedDoubleBuffer Or
                    ControlStyles.AllPaintingInWmPaint Or
                    ControlStyles.UserPaint, True)
        Me.UpdateStyles()

        ApplyTheme()
        BuildTreeView()

        ' Tarih kisitlari
        dtpDeparture.MinDate = DateTime.Today
        dtpReturn.MinDate    = DateTime.Today.AddDays(1)
        dtpDeparture.Value   = DateTime.Today
        dtpReturn.Value      = DateTime.Today.AddDays(1)

        ShowProgress(True)
        Try
            Await LoadSubmarinesAsync()
            Await LoadBoardTypesAsync()
            Await LoadHotelsAsync()
        Finally
            ShowProgress(False)
        End Try
    End Sub

    ' ────────────────────────────────────────────────────────
    ' TEMA UYGULAMA
    ' ────────────────────────────────────────────────────────
    Private Sub ApplyTheme()
        ' ThemeManager modülü tüm kontrolleri recursive olarak renklendirir
        ThemeManager.ApplyTheme(Me)
        ' Haritayı yükle
        ThemeManager.LoadOceanMap(picMap)
    End Sub

    ' ────────────────────────────────────────────────────────
    ' TREEVIEW - Okyanus / Rota Hiyerarsisi
    ' ────────────────────────────────────────────────────────
    Private Sub BuildTreeView()
        tvRoutes.Nodes.Clear()

        Dim pacific As TreeNode = tvRoutes.Nodes.Add("🌊 Pasifik Okyanusu")
        pacific.Nodes.Add("Mariana Çukuru → Doğu Rotası")
        pacific.Nodes.Add("Hawaii Sualtı Dağları")

        Dim atlantic As TreeNode = tvRoutes.Nodes.Add("🌊 Atlantik Okyanusu")
        atlantic.Nodes.Add("Karayipler → Kittiwake Rotası")
        atlantic.Nodes.Add("Bermuda Üçgeni Araştırması")

        Dim indian As TreeNode = tvRoutes.Nodes.Add("🌊 Hint Okyanusu")
        indian.Nodes.Add("Maldivler → The Muraka")
        indian.Nodes.Add("Kızıldeniz Biolüminesans")

        Dim red As TreeNode = tvRoutes.Nodes.Add("🌊 Kızıldeniz")
        red.Nodes.Add("Mercan Resifi Safari Rotası")

        tvRoutes.ExpandAll()
    End Sub

    ' ────────────────────────────────────────────────────────
    ' ASYNC COMBOBOX BAGLAMA: Denizaltilar
    ' ────────────────────────────────────────────────────────
    Private Async Function LoadSubmarinesAsync() As Task
        Dim dt As New DataTable()
        Using conn As New SqlConnection(CONN_STR)
            Dim sql As String =
                "SELECT SubmarineID,
                        SubmarineName + ' | ' + SubType +
                        ' | Max ' + CAST(MaxDepthMeters AS VARCHAR) + 'm' AS DisplayInfo,
                        MaxPassengers, MaxDayLimit
                 FROM Submarines
                 WHERE IsActive = 1
                 ORDER BY SubmarineName"
            Using cmd As New SqlCommand(sql, conn)
                Try
                    Await conn.OpenAsync()
                    Using rdr As SqlDataReader = Await cmd.ExecuteReaderAsync()
                        dt.Load(rdr)
                    End Using
                    ' UI Thread uzerinde guncelle
                    cmbSubmarines.Invoke(CType(Sub()
                        cmbSubmarines.DropDownStyle = ComboBoxStyle.DropDownList
                        cmbSubmarines.DataSource    = dt
                        cmbSubmarines.DisplayMember = "DisplayInfo"
                        cmbSubmarines.ValueMember   = "SubmarineID"
                    End Sub, Action))
                Catch ex As SqlException
                    MessageBox.Show("Veritabani hatasi: " & ex.Message,
                                    "Baglanti Hatasi",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End Using
    End Function

    ' ────────────────────────────────────────────────────────
    ' ASYNC COMBOBOX BAGLAMA: Yemek Planlari
    ' ────────────────────────────────────────────────────────
    Private Async Function LoadBoardTypesAsync() As Task
        Dim dt As New DataTable()
        Using conn As New SqlConnection(CONN_STR)
            Dim sql As String =
                "SELECT BoardTypeID,
                        BoardCode + ' – ' + BoardNameTR +
                        ' (' + CAST(DailyCost AS VARCHAR) + ' $/gün)' AS DisplayInfo,
                        DailyCost
                 FROM BoardTypes
                 ORDER BY DailyCost"
            Using cmd As New SqlCommand(sql, conn)
                Try
                    Await conn.OpenAsync()
                    Using rdr = Await cmd.ExecuteReaderAsync()
                        dt.Load(rdr)
                    End Using
                    cmbBoardType.Invoke(CType(Sub()
                        cmbBoardType.DropDownStyle = ComboBoxStyle.DropDownList
                        cmbBoardType.DataSource    = dt
                        cmbBoardType.DisplayMember = "DisplayInfo"
                        cmbBoardType.ValueMember   = "BoardTypeID"
                    End Sub, Action))
                Catch ex As SqlException
                    MessageBox.Show("Yemek planlari yuklenemedi: " & ex.Message)
                End Try
            End Using
        End Using
    End Function

    ' ────────────────────────────────────────────────────────
    ' ASYNC COMBOBOX BAGLAMA: Oteller
    ' ────────────────────────────────────────────────────────
    Private Async Function LoadHotelsAsync() As Task
        Dim dt As New DataTable()
        Using conn As New SqlConnection(CONN_STR)
            Dim sql As String =
                "SELECT HotelID,
                        HotelName + ' — ' + Country AS DisplayInfo,
                        IsVIP, IsIsolated
                 FROM Hotels
                 ORDER BY HotelName"
            Using cmd As New SqlCommand(sql, conn)
                Try
                    Await conn.OpenAsync()
                    Using rdr = Await cmd.ExecuteReaderAsync()
                        dt.Load(rdr)
                    End Using
                    cmbHotels.Invoke(CType(Sub()
                        cmbHotels.DropDownStyle = ComboBoxStyle.DropDownList
                        cmbHotels.DataSource    = dt
                        cmbHotels.DisplayMember = "DisplayInfo"
                        cmbHotels.ValueMember   = "HotelID"
                    End Sub, Action))
                Catch ex As SqlException
                    MessageBox.Show("Otel bilgileri yuklenemedi: " & ex.Message)
                End Try
            End Using
        End Using
    End Function

    ' ────────────────────────────────────────────────────────
    ' DENIZALTI SECIMI DEGISINCE → Etkinlikleri yukle + Kisit uygula
    ' ────────────────────────────────────────────────────────
    Private Async Sub cmbSubmarines_SelectedIndexChanged(sender As Object, e As EventArgs) _
        Handles cmbSubmarines.SelectedIndexChanged

        If cmbSubmarines.SelectedValue Is Nothing OrElse
           TypeOf cmbSubmarines.SelectedValue IsNot Integer Then Return

        Dim subID As Integer = CInt(cmbSubmarines.SelectedValue)

        ' Veri satirindan kisit degerlerini oku
        Dim dt As DataTable = CType(cmbSubmarines.DataSource, DataTable)
        Dim row As DataRow = dt.Select("SubmarineID = " & subID)(0)

        Dim maxPass As Integer = CInt(row("MaxPassengers"))
        Dim maxDays As Integer = CInt(row("MaxDayLimit"))

        ' Yolcu sayisi kisiti
        nudPassengers.Maximum = maxPass
        If nudPassengers.Value > maxPass Then nudPassengers.Value = maxPass

        ' Maksimum donus tarihi kisiti (Migaloo M5 = 28 gun)
        dtpReturn.MaxDate = dtpDeparture.Value.AddDays(maxDays)

        ' Etkinlikleri asenkron yukle
        ShowProgress(True)
        Await LoadExcursionsAsync(subID)
        ShowProgress(False)
    End Sub

    ' ────────────────────────────────────────────────────────
    ' ASYNC: Denizaltiya ozel etkinlikleri yukle
    ' ────────────────────────────────────────────────────────
    Private Async Function LoadExcursionsAsync(subID As Integer) As Task
        Dim dt As New DataTable()
        Using conn As New SqlConnection(CONN_STR)
            Dim sql As String =
                "SELECT ExcursionID,
                        EventName + ' (' + CAST(DurationHours AS VARCHAR) + ' sa.)' AS DisplayInfo,
                        EventDescription, PricePerPerson
                 FROM Excursions
                 WHERE SubmarineID = @SubID"
            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@SubID", subID)
                Try
                    Await conn.OpenAsync()
                    Using rdr = Await cmd.ExecuteReaderAsync()
                        dt.Load(rdr)
                    End Using
                    cmbExcursions.Invoke(CType(Sub()
                        cmbExcursions.DropDownStyle = ComboBoxStyle.DropDownList
                        cmbExcursions.DataSource    = dt
                        cmbExcursions.DisplayMember = "DisplayInfo"
                        cmbExcursions.ValueMember   = "ExcursionID"
                    End Sub, Action))
                Catch ex As SqlException
                    MessageBox.Show("Etkinlikler yuklenemedi: " & ex.Message)
                End Try
            End Using
        End Using
    End Function

    ' ────────────────────────────────────────────────────────
    ' OTEL SECIMI DEGISINCE → Oda IsWorking + Board kisiti
    ' ────────────────────────────────────────────────────────
    Private Async Sub cmbHotels_SelectedIndexChanged(sender As Object, e As EventArgs) _
        Handles cmbHotels.SelectedIndexChanged

        If cmbHotels.SelectedValue Is Nothing OrElse
           TypeOf cmbHotels.SelectedValue IsNot Integer Then Return
        
        Dim hotelID As Integer = CInt(cmbHotels.SelectedValue)

        ' VIP otel secildiyse All-Inclusive zorunlu kiliniyor
        Dim dt As DataTable = CType(cmbHotels.DataSource, DataTable)
        Dim row As DataRow = dt.Select("HotelID = " & hotelID)(0)

        If CBool(row("IsVIP")) Then
            ' AI planini sec ve kilitle
            For i As Integer = 0 To cmbBoardType.Items.Count - 1
                Dim bDt As DataTable = CType(cmbBoardType.DataSource, DataTable)
                ' AI kodunu bul
                Dim aiRows = bDt.Select("DisplayInfo LIKE 'AI%'")
                If aiRows.Length > 0 Then
                    cmbBoardType.SelectedValue = aiRows(0)("BoardTypeID")
                End If
            Next
            cmbBoardType.Enabled = False
            toolTipMain.SetToolTip(cmbBoardType, "VIP otel için All-Inclusive zorunludur.")
        Else
            cmbBoardType.Enabled = True
            toolTipMain.SetToolTip(cmbBoardType, "")
        End If

        ' Izole otel + RO secimi uyarisi için olay handler calisacak
        ShowProgress(True)
        Await LoadHotelRoomsAsync(hotelID)
        Await LoadBoldedDatesAsync(hotelID)
        ShowProgress(False)
    End Sub

    ' ────────────────────────────────────────────────────────
    ' YEMEK PLANI DEGISINCE → RO + Izole otel uyarisi
    ' ────────────────────────────────────────────────────────
    Private Sub cmbBoardType_SelectedIndexChanged(sender As Object, e As EventArgs) _
        Handles cmbBoardType.SelectedIndexChanged

        If cmbHotels.SelectedValue Is Nothing OrElse TypeOf cmbHotels.SelectedValue IsNot Integer OrElse
           cmbBoardType.SelectedValue Is Nothing OrElse TypeOf cmbBoardType.SelectedValue IsNot Integer Then Return

        Dim hotelDt  As DataTable = CType(cmbHotels.DataSource, DataTable)
        Dim hotelID  As Integer   = CInt(cmbHotels.SelectedValue)
        Dim hotelRow As DataRow   = hotelDt.Select("HotelID = " & hotelID)(0)

        Dim boardDt  As DataTable = CType(cmbBoardType.DataSource, DataTable)
        Dim selDisp  As String    = cmbBoardType.Text

        If selDisp.StartsWith("RO") AndAlso CBool(hotelRow("IsIsolated")) Then
            ' ErrorProvider ile UX uyarisi (MessageBox degil!)
            epMain.SetError(cmbBoardType,
                "Uyarı: Bu izole tesis yakınında başka restoran bulunmamaktadır." &
                " A la carte yemek maliyetleri oldukça yüksek olabilir.")
        Else
            epMain.SetError(cmbBoardType, String.Empty)
        End If
    End Sub

    ' ────────────────────────────────────────────────────────
    ' TARIH KISITI: Gidis degisince donus MinDate guncellenir
    ' ────────────────────────────────────────────────────────
    Private Sub dtpDeparture_ValueChanged(sender As Object, e As EventArgs) _
        Handles dtpDeparture.ValueChanged
        If dtpDeparture.Value >= dtpReturn.Value Then
            dtpReturn.MinDate = dtpDeparture.Value.AddDays(1)
            dtpReturn.Value   = dtpDeparture.Value.AddDays(1)
        End If
    End Sub

    ' ────────────────────────────────────────────────────────
    ' PROGRESSBAR YARDIMCISI
    ' ────────────────────────────────────────────────────────
    Private Sub ShowProgress(show As Boolean)
        tsProgress.Style   = ProgressBarStyle.Marquee
        tsProgress.Visible = show
        tsLabel.Text       = If(show, "Yükleniyor...", "Hazır")
    End Sub

    ' ────────────────────────────────────────────────────────
    ' GIRDI DOGRULAMA: TCKN (MaskedTextBox)
    ' ────────────────────────────────────────────────────────
    Private Sub mtbTCKN_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) _
        Handles mtbTCKN.Validating

        Dim tckn As String = mtbTCKN.Text.Replace(" ", "").Replace("_", "")
        If tckn.Length <> 11 Then
            epMain.SetError(mtbTCKN, "T.C. Kimlik No 11 haneli olmalıdır.")
            e.Cancel = True
        ElseIf Not tckn.All(Function(c) Char.IsDigit(c)) Then
            epMain.SetError(mtbTCKN, "Sadece rakam girilmelidir.")
            e.Cancel = True
        Else
            epMain.SetError(mtbTCKN, String.Empty)
        End If
    End Sub

    ' ────────────────────────────────────────────────────────
    ' TREEVIEW - Rota secimi degisince sag panel guncellenir
    ' ────────────────────────────────────────────────────────
    Private Sub tvRoutes_AfterSelect(sender As Object, e As TreeViewEventArgs) _
        Handles tvRoutes.AfterSelect
        If e.Node.Level = 1 Then   ' Yaprak dugum = spesifik rota
            lblSelectedRoute.Text = "Seçili Rota: " & e.Node.Text
            _routePoints.Clear()
            picMap.Invalidate()    ' Haritayi temizle
        End If
    End Sub

    ' ────────────────────────────────────────────────────────
    ' GDI+ HARITA: MouseClick → Koordinat topla
    ' ────────────────────────────────────────────────────────
    Private Sub picMap_MouseClick(sender As Object, e As MouseEventArgs) _
        Handles picMap.MouseClick

        _routePoints.Add(e.Location)

        ' DataGridView'e rota duragini ekle
        Dim rowIdx As Integer = dgvRouteStops.Rows.Add()
        dgvRouteStops.Rows(rowIdx).Cells("colStopNo").Value      = _routePoints.Count
        dgvRouteStops.Rows(rowIdx).Cells("colCoordinates").Value =
            $"X:{e.X} / Y:{e.Y}"

        ' Yeniden ciz
        picMap.Invalidate()
    End Sub

    ' ────────────────────────────────────────────────────────
    ' GDI+ HARITA: Paint → Noktalar + Cizgiler
    ' ────────────────────────────────────────────────────────
    Private Sub picMap_Paint(sender As Object, e As PaintEventArgs) _
        Handles picMap.Paint

        Dim g As Graphics = e.Graphics
        g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

        Dim dotPen   As New Pen(CLR_ACCENT, 2)
        Dim linePen  As New Pen(Color.White, 1.5F)
        Dim dotBrush As New SolidBrush(Color.OrangeRed)

        ' Cizgiler
        If _routePoints.Count > 1 Then
            g.DrawLines(linePen, _routePoints.ToArray())
        End If

        ' Noktalar (dolu daire)
        For Each pt As Point In _routePoints
            g.FillEllipse(dotBrush, pt.X - 6, pt.Y - 6, 12, 12)
            g.DrawEllipse(dotPen,   pt.X - 6, pt.Y - 6, 12, 12)
        Next

        ' Mesafe hesapla
        Dim totalPx As Double = 0
        For i As Integer = 0 To _routePoints.Count - 2
            Dim dx As Double = _routePoints(i + 1).X - _routePoints(i).X
            Dim dy As Double = _routePoints(i + 1).Y - _routePoints(i).Y
            totalPx += Math.Sqrt(dx * dx + dy * dy)
        Next
        ' Piksel → Deniz Mili donusumu (harita olcegine gore ayarlanmali)
        Const MAP_SCALE As Double = 0.15    ' 1 piksel = 0.15 deniz mili (ornek)
        Dim totalNM As Double = totalPx * MAP_SCALE
        lblDistance.Text = $"Toplam Mesafe: {totalNM:F1} Deniz Mili"

        dotPen.Dispose()
        linePen.Dispose()
        dotBrush.Dispose()
    End Sub

    ' ────────────────────────────────────────────────────────
    ' HARITAYI TEMIZLE
    ' ────────────────────────────────────────────────────────
    Private Sub btnClearMap_Click(sender As Object, e As EventArgs) _
        Handles btnClearMap.Click
        _routePoints.Clear()
        dgvRouteStops.Rows.Clear()
        picMap.Invalidate()
    End Sub

    ' ────────────────────────────────────────────────────────
    ' REZERVASYON KAYDET (Async / Parametreli Sorgu)
    ' ────────────────────────────────────────────────────────
    Private Async Sub btnSaveBooking_Click(sender As Object, e As EventArgs) _
        Handles btnSaveBooking.Click

        ' Temel dogrulama
        If Not ValidateBookingForm() Then Return

        ShowProgress(True)
        Try
            Using conn As New SqlConnection(CONN_STR)
                Dim sql As String =
                    "INSERT INTO Bookings
                        (CustomerID, SubmarineID, ExcursionID, HotelID,
                         RoomID, BoardTypeID, DepartureDate, ReturnDate,
                         PassengerCount, TotalCost, BookingStatus)
                     VALUES
                        (@CustID, @SubID, @ExcID, @HotelID,
                         @RoomID, @BoardID, @Dep, @Ret,
                         @Pax, @Cost, 'Confirmed');
                     SELECT SCOPE_IDENTITY();"

                Using cmd As New SqlCommand(sql, conn)
                    Dim custID As Integer = Await GetOrCreateCustomerAsync()
                    If custID = -1 Then
                        ShowProgress(False)
                        Return   ' Kullanıcı iptal etti
                    End If
                    cmd.Parameters.AddWithValue("@CustID", custID)
                    cmd.Parameters.AddWithValue("@SubID",   CInt(cmbSubmarines.SelectedValue))
                    cmd.Parameters.AddWithValue("@ExcID",
                        If(cmbExcursions.SelectedValue IsNot Nothing,
                           CObj(CInt(cmbExcursions.SelectedValue)), DBNull.Value))
                    cmd.Parameters.AddWithValue("@HotelID",
                        If(cmbHotels.SelectedValue IsNot Nothing,
                           CObj(CInt(cmbHotels.SelectedValue)), DBNull.Value))
                    cmd.Parameters.AddWithValue("@RoomID",
                        If(_selectedRoomID > 0, CObj(_selectedRoomID), DBNull.Value))
                    cmd.Parameters.AddWithValue("@BoardID",
                        If(cmbBoardType.SelectedValue IsNot Nothing,
                           CObj(CInt(cmbBoardType.SelectedValue)), DBNull.Value))
                    cmd.Parameters.AddWithValue("@Dep",  dtpDeparture.Value)
                    cmd.Parameters.AddWithValue("@Ret",  dtpReturn.Value)
                    cmd.Parameters.AddWithValue("@Pax",  CInt(nudPassengers.Value))
                    cmd.Parameters.AddWithValue("@Cost", CalculateTotalCost())

                    Await conn.OpenAsync()
                    Dim newID As Integer = CInt(Await cmd.ExecuteScalarAsync())
                    MessageBox.Show($"✅ Rezervasyon #{newID} başarıyla oluşturuldu!",
                                    "Oceangate Rezervasyon",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information)
                End Using
            End Using
        Catch ex As SqlException
            MessageBox.Show("Kayıt hatası: " & ex.Message, "Hata",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            ShowProgress(False)
        End Try
    End Sub

    ' ────────────────────────────────────────────────────────
    ' YARDIMCI: Toplam maliyet hesapla
    ' ────────────────────────────────────────────────────────
    Private Function CalculateTotalCost() As Decimal
        Dim nights As Integer = (dtpReturn.Value - dtpDeparture.Value).Days
        Dim boardCostPerDay As Decimal = 0

        If cmbBoardType.DataSource IsNot Nothing AndAlso
           cmbBoardType.SelectedValue IsNot Nothing Then
            Dim bDt  As DataTable = CType(cmbBoardType.DataSource, DataTable)
            Dim bRow As DataRow() = bDt.Select("BoardTypeID = " &
                                    CInt(cmbBoardType.SelectedValue))
            If bRow.Length > 0 Then
                boardCostPerDay = CDec(bRow(0)("DailyCost"))
            End If
        End If

        Return nights * boardCostPerDay
    End Function

    ' ────────────────────────────────────────────────────────
    ' YARDIMCI: Form dogrulama
    ' ────────────────────────────────────────────────────────
    Private Function ValidateBookingForm() As Boolean
        Dim isValid As Boolean = True

        If cmbSubmarines.SelectedIndex < 0 Then
            epMain.SetError(cmbSubmarines, "Lütfen bir denizaltı seçin.")
            isValid = False
        Else
            epMain.SetError(cmbSubmarines, String.Empty)
        End If

        Dim tckn As String = mtbTCKN.Text.Replace(" ", "").Replace("_", "")
        If tckn.Length <> 11 Then
            epMain.SetError(mtbTCKN, "Geçerli T.C. Kimlik No giriniz (11 hane).")
            isValid = False
        Else
            epMain.SetError(mtbTCKN, String.Empty)
        End If

        Return isValid
    End Function

    ' ────────────────────────────────────────────────────────
    ' YARDIMCI: Musteri bul veya olustur
    ' (Gercek uygulamada ayri bir Customer repository olur)
    ' ────────────────────────────────────────────────────────
    Private Async Function GetOrCreateCustomerAsync() As Task(Of Integer)
        ' FrmCustomer diyaloğunu aç — TCKN sorgula veya yeni kayıt oluştur
        Using frm As New FrmCustomer()
            ' Mevcut TCKN'yi aktar
            frm.mtbTCKN.Text = mtbTCKN.Text
            If frm.ShowDialog(Me) = DialogResult.OK Then
                Return frm.CustomerID
            Else
                Return -1   ' İptal edildi
            End If
        End Using
    End Function

End Class
