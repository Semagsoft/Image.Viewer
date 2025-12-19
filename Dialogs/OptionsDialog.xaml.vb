Public Class OptionsDialog

    Private Sub OKButton_Click(sender As Object, e As System.Windows.RoutedEventArgs) Handles OKButton.Click
        My.Settings.Options_Theme = ThemeComboBox.SelectedIndex
        DialogResult = True
        Close()
    End Sub

    Private Sub OptionsDialog_Loaded(sender As Object, e As RoutedEventArgs) Handles Me.Loaded
        ThemeComboBox.SelectedIndex = My.Settings.Options_Theme
    End Sub
End Class