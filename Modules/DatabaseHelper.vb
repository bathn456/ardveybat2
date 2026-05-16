Imports System.Data
Imports System.Data.SqlClient
Imports System.Configuration

' ============================================================
' DATABASE HELPER MODÜLü
' Tüm formlar bu modülü kullanır — bağlantı dizesi tek yerden
' yönetilir (App.config → connectionStrings).
' ============================================================
Public Module DatabaseHelper

    ' App.config'den bağlantı dizesini oku
    Public ReadOnly Property ConnectionString As String
        Get
            Dim cs As String = ConfigurationManager.ConnectionStrings("OceangateDB")?.ConnectionString
            If String.IsNullOrEmpty(cs) Then
                Throw New InvalidOperationException(
                    "App.config içinde 'OceangateDB' bağlantı dizesi bulunamadı.")
            End If
            Return cs
        End Get
    End Property

    ' ── Harita ölçeği (App.config'den) ─────────────────────
    Public ReadOnly Property MapScaleNM As Double
        Get
            Dim val As String = ConfigurationManager.AppSettings("MapScaleNM")
            Dim result As Double = 0.15
            Double.TryParse(val, result)
            Return result
        End Get
    End Property

    ' ────────────────────────────────────────────────────────
    ' Müşteri Bul veya Oluştur
    ' TCKN ile mevcut müşteriyi arar; bulamazsa yeni ekler.
    ' Gerçek CustomerID döndürür (Return 1 değil).
    ' ────────────────────────────────────────────────────────
    Public Async Function GetOrCreateCustomerAsync(
        tckn As String,
        fullName As String,
        phone As String,
        Optional email As String = "") As Task(Of Integer)

        Using conn As New SqlConnection(ConnectionString)
            Await conn.OpenAsync()

            ' 1. Mevcut müşteri var mı?
            Dim selectSql As String =
                "SELECT CustomerID FROM Customers WHERE TCKN = @TCKN"
            Using cmd As New SqlCommand(selectSql, conn)
                cmd.Parameters.AddWithValue("@TCKN", tckn)
                Dim result As Object = Await cmd.ExecuteScalarAsync()
                If result IsNot Nothing AndAlso result IsNot DBNull.Value Then
                    Return CInt(result)   ' Mevcut müşteri bulundu
                End If
            End Using

            ' 2. Yeni müşteri oluştur
            Dim insertSql As String =
                "INSERT INTO Customers (TCKN, FullName, PhoneNumber, Email)
                 VALUES (@TCKN, @Name, @Phone, @Email);
                 SELECT SCOPE_IDENTITY();"
            Using cmd As New SqlCommand(insertSql, conn)
                cmd.Parameters.AddWithValue("@TCKN",  tckn)
                cmd.Parameters.AddWithValue("@Name",  fullName)
                cmd.Parameters.AddWithValue("@Phone", phone)
                cmd.Parameters.AddWithValue("@Email",
                    If(String.IsNullOrEmpty(email), CObj(DBNull.Value), email))
                Dim newID As Object = Await cmd.ExecuteScalarAsync()
                Return CInt(newID)
            End Using
        End Using
    End Function

    ' ────────────────────────────────────────────────────────
    ' Genel Async DataTable Okuyucu
    ' Tekrar eden Using/conn/cmd bloklarını tek metoda toplar.
    ' ────────────────────────────────────────────────────────
    Public Async Function ExecuteQueryAsync(
        sql As String,
        ParamArray parameters() As SqlParameter) As Task(Of DataTable)

        Dim dt As New DataTable()
        Using conn As New SqlConnection(ConnectionString)
            Using cmd As New SqlCommand(sql, conn)
                For Each p As SqlParameter In parameters
                    cmd.Parameters.Add(p)
                Next
                Try
                    Await conn.OpenAsync()
                    Using rdr As SqlDataReader = Await cmd.ExecuteReaderAsync()
                        dt.Load(rdr)
                    End Using
                Catch ex As SqlException
                    Throw New Exception("Sorgu hatası: " & ex.Message, ex)
                End Try
            End Using
        End Using
        Return dt
    End Function

    ' ────────────────────────────────────────────────────────
    ' Genel Async NonQuery (INSERT/UPDATE/DELETE)
    ' ────────────────────────────────────────────────────────
    Public Async Function ExecuteNonQueryAsync(
        sql As String,
        ParamArray parameters() As SqlParameter) As Task(Of Integer)

        Using conn As New SqlConnection(ConnectionString)
            Using cmd As New SqlCommand(sql, conn)
                For Each p As SqlParameter In parameters
                    cmd.Parameters.Add(p)
                Next
                Try
                    Await conn.OpenAsync()
                    Return Await cmd.ExecuteNonQueryAsync()
                Catch ex As SqlException
                    Throw New Exception("Komut hatası: " & ex.Message, ex)
                End Try
            End Using
        End Using
    End Function

    ' ────────────────────────────────────────────────────────
    ' Veritabanı bağlantı testi
    ' ────────────────────────────────────────────────────────
    Public Async Function TestConnectionAsync() As Task(Of Boolean)
        Try
            Using conn As New SqlConnection(ConnectionString)
                Await conn.OpenAsync()
                Return True
            End Using
        Catch
            Return False
        End Try
    End Function

End Module
