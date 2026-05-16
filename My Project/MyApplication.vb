Imports Microsoft.VisualBasic.ApplicationServices
Imports System.Collections.ObjectModel

Namespace My
    Partial Friend Class MyApplication
        Inherits WindowsFormsApplicationBase

        Public Sub New()
            MyBase.New(AuthenticationMode.Windows)
            Me.IsSingleInstance    = False
            Me.EnableVisualStyles  = True
            Me.SaveMySettingsOnExit = False
            Me.ShutdownStyle       = ShutdownMode.AfterMainFormCloses
        End Sub

        Protected Overrides Function OnInitialize(commandLineArgs As ReadOnlyCollection(Of String)) As Boolean
            Return MyBase.OnInitialize(commandLineArgs)
        End Function

        Protected Overrides Sub OnCreateMainForm()
            Me.MainForm = New FrmOceanGate()
        End Sub
    End Class
End Namespace
