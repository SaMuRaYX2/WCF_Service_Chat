using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Dispatcher;
using System.Text;
using System.Threading;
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
using ChatClient.ServiceChat;

namespace ChatClient
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, IServiceChatCallback
    {
        //bool TextFirstUserNameEnter = false;
        bool TextChatEnterFromUser = false;
        
        bool IsConnected = false;
        ServiceChatClient client;
        Timer pingTimer;
        public SemaphoreSlim semaphore = new SemaphoreSlim(1, 1);
        int ID;
        string tName;
        SolidColorBrush myRandomColor = new SolidColorBrush();
        SolidColorBrush TempRandomColor = new SolidColorBrush();
        SolidColorBrush currentForeground = new SolidColorBrush();
        ObservableCollection<ServerUser> collection_server_users { get; set; } = new ObservableCollection<ServerUser>();
        public MainWindow()
        {
            InitializeComponent();
            this.Closing += MainWindow_Closing;
            this.Loaded += MainWindow_Loaded;
            this.Closed += MainWindow_Closed;
            searchName.GotFocus += SearchName_GotFocus;
            searchName.KeyDown += SearchName_KeyDown;
            list_finded_users.ItemsSource = collection_server_users;
            myRandomColor = GetRandomBrush();
            TempRandomColor = myRandomColor;
        }
        public enum TextColors
        {
            Red,
            Green,
            Blue,
            Yellow,
            Orange,
            Purple,
            DarkGreen,
            DarkOrange,
            DarkBlue
        }
        public SolidColorBrush GetRandomBrush()
        {
            Array colors = Enum.GetValues(typeof(TextColors));
            Random rnd = new Random();
            TextColors randomColor = (TextColors)colors.GetValue(rnd.Next(colors.Length));

            
            if(randomColor == TextColors.Green)
            {
                return new SolidColorBrush(Colors.Green);
            }
            else if (randomColor == TextColors.Blue)
            {
                return new SolidColorBrush(Colors.Blue);
            }
            else if (randomColor == TextColors.Yellow)
            {
                return new SolidColorBrush(Colors.Yellow);
            }
            else if (randomColor == TextColors.Orange)
            {
                return new SolidColorBrush(Colors.Orange);
            }
            else if (randomColor == TextColors.Purple)
            {
                return new SolidColorBrush(Colors.Purple);
            }
            else if (randomColor == TextColors.DarkGreen)
            {
                return new SolidColorBrush(Colors.DarkGreen);
            }
            else if (TextColors.DarkOrange == randomColor)
            {
                return new SolidColorBrush(Colors.DarkOrange);
            }
            else if (TextColors.DarkBlue == randomColor)
            {
                return new SolidColorBrush(Colors.DarkBlue);
            }
            else
            {
                return new SolidColorBrush(Colors.Transparent);
            }
        }
        public void ChooseBestForeground()
        {
            if(myRandomColor.Color == Colors.Green 
                || myRandomColor.Color == Colors.Blue 
                || myRandomColor.Color == Colors.DarkGreen 
                || myRandomColor.Color == Colors.DarkOrange 
                || myRandomColor.Color == Colors.DarkBlue 
                || myRandomColor.Color == Colors.Transparent)
            {
                currentForeground = new SolidColorBrush(Colors.White);
            }
            else
            {
                currentForeground = new SolidColorBrush(Colors.Black);
            }
            
        }
        private void MainWindow_Closed(object sender, EventArgs e)
        {
            if (pingTimer != null)
            {
                pingTimer.Dispose();
            }
            DisconnectUser();
        }

        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ComboBox comboBox = sender as ComboBox;
            if (comboBox == null) return;
            string selectedAction = comboBox.SelectedItem.ToString();
            var dataGridRow = FindParent<DataGridRow>(comboBox);
            if(dataGridRow != null)
            {
                var rowDataGrid = dataGridRow.Item as ServerUser;
                if (selectedAction == "Delete user")
                {
                    collection_server_users.Remove(rowDataGrid);
                }
                else if (selectedAction == "Add to chat")
                {
                    bool exist_private_chat = false;
                    foreach (TabItem item in MyTabControl.Items)
                    {
                        if (item.Header.ToString() == rowDataGrid.Name)
                        {
                            exist_private_chat = true;
                        }
                    }
                    if (!exist_private_chat)
                    {
                        CreateTabItem(MyTabControl, rowDataGrid);
                    }
                }
            }
        }
        public void CreateTabItem(TabControl tabControl, ServerUser user)
        {
            TabItem item = new TabItem();
            item.Header = user.Name;
            item.Tag = user.ID;
            Grid SomeGrid = new Grid();
            for(int i = 0; i < 8; i++)
            {
                SomeGrid.RowDefinitions.Add(new RowDefinition
                {
                    Height = new GridLength(1, GridUnitType.Star)
                });
                SomeGrid.ColumnDefinitions.Add(new ColumnDefinition
                {
                    Width = new GridLength(1, GridUnitType.Star)
                });
            }
            SomeGrid.ColumnDefinitions.Add(new ColumnDefinition
            {
                Width = new GridLength(1, GridUnitType.Star)
            });
            //TextBox
            TextBox textBox = new TextBox
            {
                BorderBrush = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Margin = new Thickness(10, 20, 10, 20),
                TextAlignment = TextAlignment.Left,
                Text = "Enter some text ......",
                Padding = new Thickness(20,5,0,0),
                VerticalContentAlignment = VerticalAlignment.Top,
                FontSize = 20,
                Foreground = Brushes.White,
                FontStyle = FontStyles.Normal,
                Opacity = 0.6
            };
            textBox.KeyDown += TextBox_KeyDown;
            textBox.GotFocus += TextBox_GotFocus;
            textBox.LostFocus += TextBox_LostFocus;
            LinearGradientBrush linearGradientBrush = new LinearGradientBrush();
            linearGradientBrush.GradientStops.Add(new GradientStop((Color)ColorConverter.ConvertFromString("#7F083300"), 0.1));
            linearGradientBrush.GradientStops.Add(new GradientStop((Color)ColorConverter.ConvertFromString("#84224D80"), 0.5));
            textBox.Background = linearGradientBrush;
            //ListBox
            ListBox listBox = new ListBox
            {
                Margin = new Thickness(10, 10, 10, 40),
                FontSize = 18,
                BorderBrush = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF9BCBC9")),

            };
            LinearGradientBrush linearGradientListBox = new LinearGradientBrush();
            linearGradientListBox.GradientStops.Add(new GradientStop((Color)ColorConverter.ConvertFromString("#7F656060"), 0.9));
            linearGradientListBox.GradientStops.Add(new GradientStop((Color)ColorConverter.ConvertFromString("#7F342798"), 0.1));
            listBox.Background = linearGradientListBox;
            Grid.SetRow(listBox, 1);
            Grid.SetColumn(listBox, 0);
            Grid.SetColumnSpan(listBox, 9);
            Grid.SetRowSpan(listBox, 6);
            Grid.SetRow(textBox, 6);
            Grid.SetColumn(textBox, 0);
            Grid.SetColumnSpan(textBox, 9);
            Grid.SetRowSpan(textBox, 2);
            SomeGrid.Children.Add(textBox);
            SomeGrid.Children.Add(listBox);
            item.Content = SomeGrid;    
            tabControl.Items.Add(item);
        }
        public void ChangeColorToMessage(string solidColor)
        {
            SolidColorBrush brush = (SolidColorBrush)new BrushConverter().ConvertFromString(solidColor);
            myRandomColor = brush;
        }

        public string GetColorFromSender()
        {
            return myRandomColor.Color.ToString();
        }
        public void MsgCallBackToUser(string message, string header_sender, string header_receiver)
        {
            try
            {
                ChooseBestForeground();
                foreach (TabItem item in MyTabControl.Items)
                {
                    if (item.Header.ToString() == header_receiver || item.Header.ToString() == header_sender)
                    {
                        Grid grid = item.Content as Grid;
                        ListBox listBox = FindChild<ListBox>(grid);
                        TextBox textBox = FindChild<TextBox>(grid);
                        if (listBox != null)
                        {
                            ListBoxItem some_item_from_user = new ListBoxItem
                            {
                                Content = message,
                                Background = myRandomColor,
                                Foreground = currentForeground
                            };
                            
                            listBox.Items.Add(some_item_from_user);
                            myRandomColor = TempRandomColor;
                            textBox.Text = string.Empty;
                        }

                    }
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show($"There is some problem with send_message {ex.Message}");
            }
        }
        public void CreateChatToReceiver(ServerUser user_sender)
        {
            bool exist_private_chat = false;
            foreach (TabItem item in MyTabControl.Items)
            {
                if (item.Header.ToString() == user_sender.Name)
                {
                    exist_private_chat = true;
                }
            }
            if (!exist_private_chat)
            {
                CreateTabItem(MyTabControl, user_sender);
            }
        }
        private T FindChild<T>(DependencyObject parent) where T : DependencyObject
        {
            for(int i =0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(parent, i);
                if(child is T)
                {
                    return (T)child;
                }
                T result = FindChild<T>(child);
                if(result != null)
                {
                    return result;
                }
            }
            return null;
        }
        private void TextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            TextBox box = sender as TextBox;
            if(string.IsNullOrEmpty(box.Text) || box.Text == "Enter some text ......")
            {
                box.Text = "Enter some text ......";
                box.Opacity = 0.6;
            }
        }

        private void TextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            TextBox box = sender as TextBox;
            if(box.Text == "Enter some text ......")
            {
                box.Text = string.Empty;
                box.Opacity = 1;
            }
        }

        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (client != null)
                {
                    //SomeCallBackMetod
                    TextBox textBox = sender as TextBox;
                    var SomeGrid = FindParent<Grid>(textBox);
                    TabItem tabItem = new TabItem();
                    foreach(TabItem item in MyTabControl.Items)
                    {
                        if(SomeGrid == item.Content as Grid)
                        {
                            tabItem = item;
                        }
                    }
                    if (tabItem != null)
                    {
                        client.SendMessageToUser(textBox.Text, ID, int.Parse(tabItem.Tag.ToString()));
                        tMessage.Text = string.Empty;
                    }
                }
            }
        }

        
        private T FindParent<T>(DependencyObject child) where T: DependencyObject
        {
            DependencyObject parent = VisualTreeHelper.GetParent(child);
            if(parent == null) return null;
            if(parent is T parentAst) return parentAst;
            return FindParent<T>(parent);
        }
        private void SearchName_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.Key == Key.Enter)
            {
                client.GetUserServer(searchName.Text, ID);
                e.Handled = true;
            }
        }
        public void GetUserCallBack(ServerUser user)
        {
            try
            {
                collection_server_users.Clear();
                collection_server_users.Add(user);
            }
            catch(Exception ex)
            {
                MessageBox.Show($"Cann`t fill ListBox with some_user {ex.Message}");
            }
        }
        private void SearchName_GotFocus(object sender, RoutedEventArgs e)
        {
            if(searchName.Text == "Enter name to find it!!!")
            {
                searchName.Text = string.Empty;
            }
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            MyTabControl.SelectedIndex = -1;
            var inputWindow = new Register();
            this.Hide();
            if(inputWindow.ShowDialog() == true)
            {
                tName = inputWindow.InputName;
                ConnectUser();
                pingTimer = new Timer(Tick, null, 1000, 60000);
            }
            this.Show();
        }

        private void MainWindow_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if(pingTimer != null)
            {
                pingTimer.Dispose();
            }
            DisconnectUser();
        }
        private void Tick(object state)
        {
            if (client != null)
            {
                Task.Run(async () =>
                {
                    await semaphore.WaitAsync();
                    client.Ping();
                    semaphore.Release();
                });
            }
        }
        public void MsgCallback(string message)
        {
            try
            {
                ChooseBestForeground();
                if (lbMessage.Dispatcher.CheckAccess())
                {
                    ListBoxItem some_item_from_user = new ListBoxItem
                    {
                        Content = message,
                        Background = myRandomColor,
                        Foreground = currentForeground
                        
                    };
                    lbMessage.Items.Add(some_item_from_user);
                    lbMessage.ScrollIntoView(lbMessage.Items[lbMessage.Items.Count - 1]);
                    myRandomColor = TempRandomColor;
                }
                else
                {
                    lbMessage.Dispatcher.Invoke(() =>
                    {
                        ListBoxItem some_item_from_user = new ListBoxItem
                        {
                            Content = message,
                            Background = myRandomColor,
                            Foreground = currentForeground
                        };
                        lbMessage.Items.Add(some_item_from_user);
                        myRandomColor = TempRandomColor;
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Cann`t send message to share chat {ex.Message}");
            }
        }
        void ConnectUser()
        {
            try
            {
                if (!IsConnected)
                {
                    client = new ServiceChatClient(new System.ServiceModel.InstanceContext(this));
                    ID = client.Connect(tName);
                    if (ID == -1)
                    {
                        IsConnected = false;
                    }
                    else
                    {
                        IsConnected = true;
                    }
                    ServerUser user = client.GetUserFromID(ID);
                    this.Title += $" - {user.Name}";
                }
            } catch (Exception ex)
            {
                MessageBox.Show($"Cann`t connect to server error with {ex.Message}");
            }
        }
        void DisconnectUser()
        {
            try
            {
                if (IsConnected)
                {
                    client.Disconnect(ID);
                    IsConnected = false;
                    client = null;
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show($"Cann`t disconnect from server {ex.Message}");
            }
        }
        
        

        private void tMessage_KeyDown(object sender, KeyEventArgs e)
        {
            
            if (e.Key == Key.Enter)
            {
                if (client != null)
                {
                    client.SendMsg(tMessage.Text, ID);
                    tMessage.Text = string.Empty;
                }
            }
        }

      

        public void ErrorMessage(string message)
        {
            MessageBox.Show("Під час виконання деякої операції відбулася помилка", $"{message}", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        
    }
}
