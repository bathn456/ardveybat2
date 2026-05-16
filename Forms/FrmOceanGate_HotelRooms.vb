Imports System.Data
Imports System.Data.SqlClient
Imports System.Drawing
Imports System.Windows.Forms

' ============================================================
' DINAMIK ODA BUTONU URETIMI - Modul / Partial Class
' Dosya: FrmOceanGate_HotelRooms.vb
'
' Bu dosya FrmOceanGate sinifinin ayri bir parcasi (Partial)
' olarak tutulur; hotel rezervasyon sekmesine ait tum
' oda yonetimi buraya izole edilmistir.
' ============================================================

Partial Public Class FrmOceanGate

    ' Tema Renkleri (Ana formdan miras)
    Private Shared ReadOnly CLR_ROOM_OCCUPIED  As Color = Color.IndianRed
    Private Shared ReadOnly CLR_ROOM_AVAILABLE As Color = Color.MediumSeaGreen
    Private Shared ReadOnly CLR_ROOM_SELECTED  As Color = ColorTranslator.FromHtml("#4fbdbb")

    ' Secili oda butonu referansi (onceki secimi sifirlamak icin)
    Private _lastSelectedBtn As Button = Nothing

    ' ────────────────────────────────────────────────────────
    ' ANA FONKSIYON: Dinamik oda butonlari uret
    '
    ' Cagri: Await LoadHotelRoomsAsync(hotelID)
    '
    ' FlowLayoutPanel (flpRooms) tasarimcida bos birakılır.
    ' Tum butonlar runtime'da buraya eklenir.
    ' ────────────────────────────────────────────────────────
    Private Async Function LoadHotelRoomsAsync(hotelID As Integer) As Task

        ' 1. Onceki aramanin butonlari ve bellegi temizle
        flpRooms.Controls.Clear()
        _lastSelectedBtn = Nothing
        _selectedRoomID  = -1
        lblSelectedRoom.Text = "Oda seçilmedi"

        Dim dtRooms As New DataTable()

        Using conn As New SqlConnection(CONN_STR)
            ' SQL Injection'a kapali parametreli sorgu
            Dim sql As String =
                "SELECT RoomID, RoomNumber, RoomType,
                        FloorLevel, IsOccupied, PricePerNight
                 FROM HotelRooms
                 WHERE HotelID = @HotelID
                 ORDER BY RoomNumber"

            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@HotelID", hotelID)
                Try
                    Await conn.OpenAsync()
                    Using rdr As SqlDataReader = Await cmd.ExecuteReaderAsync()
                        dtRooms.Load(rdr)
                    End Using
                Catch ex As SqlException
                    MessageBox.Show("Oda bilgileri yüklenemedi: " & ex.Message,
                                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End Try
            End Using
        End Using

        ' 2. FlowLayoutPanel toplu guncellemeyi askiya al (performans)
        flpRooms.SuspendLayout()

        ' 3. Her oda kaydi icin dinamik Button uret
        For Each row As DataRow In dtRooms.Rows

            Dim btnRoom As New Button()

            ' -- Boyut ve gorunum --
            btnRoom.Width     = 90
            btnRoom.Height    = 90
            btnRoom.FlatStyle = FlatStyle.Flat
            btnRoom.FlatAppearance.BorderSize  = 2
            btnRoom.FlatAppearance.BorderColor = CLR_BG_DARK
            btnRoom.Cursor    = Cursors.Hand
            btnRoom.Font      = New Font("Segoe UI", 9, FontStyle.Bold)
            btnRoom.TextAlign = ContentAlignment.MiddleCenter
            btnRoom.Margin    = New Padding(5)

            ' -- Oda numarasi + tipi (2 satirli) --
            Dim roomNo   As String  = row("RoomNumber").ToString()
            Dim roomType As String  = row("RoomType").ToString()
            Dim price    As Decimal = CDec(row("PricePerNight"))
            btnRoom.Text = roomNo & Environment.NewLine & roomType

            ' -- MIMARI ZORUNLULUK:
            '    Veritabani PK (RoomID) butona atanir.
            '    Olay handler'da bu ID okunarak hangi oda
            '    secildigini anlariz. --
            btnRoom.Tag = CInt(row("RoomID"))

            ' -- Tooltip ile detay goster --
            Dim tip As String =
                $"Oda: {roomNo}{vbCrLf}" &
                $"Tip: {roomType}{vbCrLf}" &
                $"Kat: {row("FloorLevel")}{vbCrLf}" &
                $"Fiyat: {price:C0} / gece"
            toolTipMain.SetToolTip(btnRoom, tip)

            ' -- Doluluk durumuna gore renk kodlama --
            Dim isOccupied As Boolean = CBool(row("IsOccupied"))

            If isOccupied Then
                ' KIRMIZI = Dolu → tıklanamaz
                btnRoom.BackColor = CLR_ROOM_OCCUPIED
                btnRoom.ForeColor = Color.White
                btnRoom.Enabled   = False
                btnRoom.FlatAppearance.BorderColor = Color.DarkRed
                toolTipMain.SetToolTip(btnRoom, tip & $"{vbCrLf}⛔ Bu oda doludur.")
            Else
                ' YESIL = Bos → tıklanabilir
                btnRoom.BackColor = CLR_ROOM_AVAILABLE
                btnRoom.ForeColor = Color.White

                ' MIMARİ KURAL: AddHandler ile tüm bos odalarin
                ' Click olaylari TEK bir merkezi metoda delege edilir.
                ' Her oda icin ayri Sub yazmak YANLISTIR.
                AddHandler btnRoom.Click, AddressOf DynamicRoom_Click
            End If

            ' 4. Butonu panel'e ekle
            flpRooms.Controls.Add(btnRoom)
        Next

        ' 5. Guncellemeyi serbest birak
        flpRooms.ResumeLayout(True)

        ' Ozet bilgi goster
        Dim total As Integer = dtRooms.Rows.Count
        Dim free  As Integer = dtRooms.Select("IsOccupied = False").Length
        lblRoomSummary.Text = $"Toplam: {total} oda | Boş: {free} | Dolu: {total - free}"
    End Function

    ' ────────────────────────────────────────────────────────
    ' MERKEZI OLAY YONLENDIRICISI
    ' Tum dinamik butonlarin Click olaylari buraya gelir.
    ' sender: tiklanan butonu, e: olay argumani
    ' ────────────────────────────────────────────────────────
    Private Sub DynamicRoom_Click(sender As Object, e As EventArgs)

        ' 1. Genel Object → Button tipine güvenli donusum (Cast)
        Dim clickedBtn As Button = CType(sender, Button)

        ' 2. Tag içindeki Primary Key okunur
        Dim roomID As Integer = CInt(clickedBtn.Tag)

        ' 3. Onceki secili odayi yeşile döndür
        If _lastSelectedBtn IsNot Nothing AndAlso
           Not _lastSelectedBtn.IsDisposed Then
            _lastSelectedBtn.BackColor = CLR_ROOM_AVAILABLE
            _lastSelectedBtn.FlatAppearance.BorderColor = CLR_BG_DARK
        End If

        ' 4. Yeni secimi vurgula (turkuaz)
        clickedBtn.BackColor = CLR_ROOM_SELECTED
        clickedBtn.FlatAppearance.BorderColor = Color.White
        _lastSelectedBtn = clickedBtn

        ' 5. Sinif duzeyindeki degiskene kaydet
        _selectedRoomID = roomID

        ' 6. Kullaniciya geri bildirim (Label, MessageBox degil)
        lblSelectedRoom.Text =
            $"✅ Seçili Oda: {clickedBtn.Text.Replace(Environment.NewLine, " ")} (ID: {roomID})"
    End Sub

    ' ────────────────────────────────────────────────────────
    ' KALIN TARİH İŞARETLEME: Rezerve gunleri MonthCalendar'da
    ' BoldedDates ile goster → mukerrer rezervasyon engeli
    ' ────────────────────────────────────────────────────────
    Private Async Function LoadBoldedDatesAsync(hotelID As Integer) As Task
        Dim boldDates As New List(Of DateTime)()

        Using conn As New SqlConnection(CONN_STR)
            ' Seçilen oteldeki mevcut rezervasyonlarin tarih araligini al
            Dim sql As String =
                "SELECT b.DepartureDate, b.ReturnDate
                 FROM Bookings b
                 WHERE b.HotelID = @HotelID
                   AND b.BookingStatus NOT IN ('Cancelled')"

            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@HotelID", hotelID)
                Try
                    Await conn.OpenAsync()
                    Using rdr = Await cmd.ExecuteReaderAsync()
                        While Await rdr.ReadAsync()
                            Dim dep As DateTime = rdr.GetDateTime(0)
                            Dim ret As DateTime = rdr.GetDateTime(1)
                            ' Aralik icindeki her gunu listeye ekle
                            Dim cur As DateTime = dep
                            While cur <= ret
                                If Not boldDates.Contains(cur) Then
                                    boldDates.Add(cur)
                                End If
                                cur = cur.AddDays(1)
                            End While
                        End While
                    End Using
                Catch ex As SqlException
                    ' Kritik degil, sessizce gec
                    Debug.WriteLine("BoldedDates hatasi: " & ex.Message)
                End Try
            End Using
        End Using

        ' MonthCalendar guncelleme (UI Thread)
        mcHotelCalendar.Invoke(CType(Sub()
            mcHotelCalendar.BoldedDates = boldDates.ToArray()
            mcHotelCalendar.UpdateBoldedDates()
        End Sub, Action))
    End Function

End Class
