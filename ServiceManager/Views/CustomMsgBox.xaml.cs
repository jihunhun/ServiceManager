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
using System.Windows.Shapes;

namespace ServiceManager
{
    /// <summary>
    /// CustomMsgBox.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class CustomMsgBox : Window
    {
        public CustomMsgBox(string message, bool success = false)
        {
            InitializeComponent();

            End.Focus();

            if (success)
            {
                TitleIcon.Text = "✅";
                SubTitle.Text = "완료";
                BrushConverter bc = new BrushConverter();
                TitleIcon.Foreground = (Brush)bc.ConvertFrom("#3BA55D");
            }

            MessageText.Text = message;
        }

        private void DockPanel_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                DragMove();
            }
        }

        private void Close(object sender, RoutedEventArgs e)
        {
            Close();
        }

    }
}
