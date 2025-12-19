Public Class AboutDialog

    Private Sub HelpButton_Click(ByVal sender As System.Object, ByVal e As System.Windows.RoutedEventArgs) Handles HelpButton.Click
        Process.Start("http://imageviewer.codeplex.com")
    End Sub

    Private Sub AboutDialog_Loaded(ByVal sender As Object, ByVal e As System.Windows.RoutedEventArgs) Handles Me.Loaded
        If My.Computer.Info.OSVersion >= "6.0" Then
            AppHelper.ExtendGlassFrame(Me, New Thickness(-1, -1, -1, -1))
        End If

        NameLabel.Content = My.Application.Info.ProductName
        VersionLabel.Content = "Version: " + My.Application.Info.Version.Major.ToString + "." + My.Application.Info.Version.Minor.ToString
        CopyrightLabel.Content = My.Application.Info.Copyright
    End Sub

    Private Sub WebsiteButton_Click(sender As Object, e As RoutedEventArgs) Handles WebsiteButton.Click
        Process.Start("http://semagsoft.com")
    End Sub
End Class