using System.Windows;
using System.Windows.Controls;
using ServiceManager.Models.Service;

namespace ServiceManager.Views;

/// <summary>
/// ServiceCreateDialog.xaml에 대한 상호 작용 논리
/// </summary>
public partial class ServiceCreateDialog : Window
{
    public ServiceRegistryInfo? Result { get; private set; }

    public ServiceCreateDialog(string exePath)
    {
        InitializeComponent();
        ExePathTextBox.Text = exePath;

        // 파일명에서 기본 서비스 이름 추출
        var fileName = System.IO.Path.GetFileNameWithoutExtension(exePath);
        ServiceNameTextBox.Text = fileName;
        DisplayNameTextBox.Text = fileName;
    }

    private void OnRegister(object sender, RoutedEventArgs e)
    {
        // 유효성 검사
        if (string.IsNullOrWhiteSpace(ServiceNameTextBox.Text))
        {
            MessageBox.Show("서비스 이름은 필수입니다.");
            return;
        }

        if (ServiceNameTextBox.Text.Contains(" "))
        {
            MessageBox.Show("서비스 이름에 공백이 포함될 수 없습니다.");
            return;
        }

        var selectedItem = (ComboBoxItem)StartTypeComboBox.SelectedItem;
        var startType = selectedItem.Tag.ToString() switch
        {
            "auto" => 2,
            "demand" => 3,
            "disabled" => 4,
            _ => 3
        };

        Result = new ServiceRegistryInfo
        {
            ServiceName = ServiceNameTextBox.Text,
            DisplayName = string.IsNullOrWhiteSpace(DisplayNameTextBox.Text)
                ? ServiceNameTextBox.Text
                : DisplayNameTextBox.Text,
            Description = DescriptionTextBox.Text,
            StartType = startType,
            ImagePath = ExePathTextBox.Text
        };

        DialogResult = true;
        Close();
    }

    private void OnCancel(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
