Imports System.Data.SqlClient
Imports System.Windows.Forms

' ============================================================
' TAB GECİŞ YÖNETİMİ + FATURA HESAPLAMA
' Partial Class: FrmOceanGate_Navigation.vb
' ============================================================
Partial Public Class FrmOceanGate

    ' ── Tab İleri Butonları ──────────────────────────────────
    Private Sub btnNext1_Click(sender As Object, e As EventArgs) Handles btnNext1.Click
        If Not ValidateBookingForm() Then Return
        tabMain.SelectedTab = tpRoutePlanning
    End Sub

    Private Sub btnNext2_Click(sender As Object, e As EventArgs) Handles btnNext2.Click
        tabMain.SelectedTab = tpHotelBooking
    End Sub

    Private Sub btnNext3_Click(sender As Object, e As EventArgs) Handles btnNext3.Click
        If _selectedRoomID = -1 Then
            MessageBox.Show("Lütfen bir oda seçiniz.", "Eksik Bilgi",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        UpdateBillSummary()
        tabMain.SelectedTab = tpPayment
    End Sub

    ' ── Fatura Özeti Güncelle ────────────────────────────────
    Private Sub UpdateBillSummary()
        Dim nights  As Integer = (dtpReturn.Value - dtpDeparture.Value).Days
        Dim total   As Decimal = CalculateTotalCost()

        Dim subName  As String = If(cmbSubmarines.Text, "—")
        Dim hotelName As String = If(cmbHotels.Text, "—")
        Dim board    As String = If(cmbBoardType.Text, "—")
        Dim pax      As Integer = CInt(nudPassengers.Value)

        lblTotalCost.Text =
            $"🌊  OCEANGATE REZERVASYON ÖZETİ{Environment.NewLine}" &
            $"Denizaltı : {subName}{Environment.NewLine}" &
            $"Otel      : {hotelName}{Environment.NewLine}" &
            $"Plan      : {board}{Environment.NewLine}" &
            $"Gece      : {nights}  |  Yolcu: {pax}{Environment.NewLine}" &
            $"─────────────────────────────────{Environment.NewLine}" &
            $"TOPLAM    : {total:C0}"
    End Sub

    ' ── Klavye: Enter ile sekmeler arası geçiş ──────────────
    Private Sub tabMain_KeyDown(sender As Object, e As KeyEventArgs) Handles tabMain.KeyDown
        If e.KeyCode = Keys.F5 Then UpdateBillSummary()
    End Sub
End Class
