Class Application
    Public StartUpFileNames As New Collection
    Private Sub Application_Startup(ByVal sender As Object, ByVal e As System.Windows.StartupEventArgs) Handles Me.Startup
        Dim res As New ResourceDictionary
        If My.Settings.Options_Theme = 0 Then
            res.Source = New Uri("pack://application:,,,/Fluent;Component/Themes/Office2010/Blue.xaml")
            My.Application.Resources = res
        ElseIf My.Settings.Options_Theme = 1 Then
            res.Source = New Uri("pack://application:,,,/Fluent;Component/Themes/Office2010/Silver.xaml")
            My.Application.Resources = res
        ElseIf My.Settings.Options_Theme = 2 Then
            res.Source = New Uri("pack://application:,,,/Fluent;Component/Themes/Office2010/Black.xaml")
            My.Application.Resources = res
        End If
        If e.Args.Length > 0 Then
            For Each s As String In e.Args
                StartUpFileNames.Add(s)
            Next
        End If
    End Sub
End Class