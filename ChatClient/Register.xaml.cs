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

namespace ChatClient
{
    /// <summary>
    /// Interaction logic for Register.xaml
    /// </summary>
    public partial class Register : Window
    {
        public string InputName { get; set; }
        public Register()
        {
            InitializeComponent();
            inputName.GotFocus += InputName_GotFocus;
        }

        private void InputName_GotFocus(object sender, RoutedEventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (textBox.Text == "Enter your name!!!")
            {
                textBox.Text = string.Empty;
            }
        }

        private void submitClient_MouseDown(object sender, MouseButtonEventArgs e)
        {
            InputName = inputName.Text;
            this.DialogResult = true;
            this.Close();
        }
    }
}
