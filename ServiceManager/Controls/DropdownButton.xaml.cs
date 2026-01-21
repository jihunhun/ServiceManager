using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ServiceManager.Controls;

/// <summary>
/// DropdownButton.xaml에 대한 상호 작용 논리
/// </summary>
public partial class DropdownButton : UserControl
{
    #region Dependency Properties

    // 버튼 텍스트
    public static readonly DependencyProperty TextProperty = DependencyProperty.Register(nameof(Text), typeof(string), typeof(DropdownButton), new PropertyMetadata("드롭다운"));

    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    #endregion

    public DropdownButton()
    {
        InitializeComponent();
    }

    /// <summary>
    /// 메뉴 아이템 추가
    /// </summary>
    public void AddMenuItem(string header, ICommand command, object? commandParameter = null)
    {
        var button = new Button
        {
            Content = header,
            Style = (Style)FindResource("PopupMenuItemStyle"),
            Command = command,
            CommandParameter = commandParameter
        };

        button.Click += MenuItem_Click;
        MenuItemsPanel.Children.Add(button);
    }

    /// <summary>
    /// 메뉴 아이템 추가 (Click 이벤트 방식)
    /// </summary>
    public void AddMenuItem(string header, RoutedEventHandler clickHandler)
    {
        var button = new Button
        {
            Content = header,
            Style = (Style)FindResource("PopupMenuItemStyle")
        };

        button.Click += (s, e) =>
        {
            clickHandler(s, e);
            CloseDropdown();
        };

        MenuItemsPanel.Children.Add(button);
    }

    /// <summary>
    /// 구분선 추가
    /// </summary>
    public void AddSeparator()
    {
        var separator = new Border
        {
            Height = 1,
            Background = new SolidColorBrush(Color.FromRgb(32, 34, 37)), // #202225
            Margin = new Thickness(5, 5, 5, 5)
        };

        MenuItemsPanel.Children.Add(separator);
    }

    /// <summary>
    /// 드롭다운 닫기
    /// </summary>
    public void CloseDropdown()
    {
        DropdownToggle.IsChecked = false;
    }

    private void MenuItem_Click(object sender, RoutedEventArgs e)
    {
        CloseDropdown();
    }
}
