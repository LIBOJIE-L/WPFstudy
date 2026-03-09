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
using PLCdataCollection.Helper;
using PLCdataCollection.Model;
using PLCdataCollection.Parameters;

namespace PLCdataCollection.FormView
{
    /// <summary>
    /// LoginCard.xaml 的交互逻辑
    /// </summary>
    public partial class LoginCard : Window
    {
        public LoginCard()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            XmlHelper xmlHelper = new XmlHelper("user/userXML.xml");
            var tempList = new List<UserParameters>();
            bool SystemBool = xmlHelper.Read(ref tempList);
            if (!SystemBool)
            {
                MessageBox.Show("用户文件读取失败!\nSystemFileReadError!\nSystem beim Lesen der Sprachdatei!");
            }
            else
            {
                userResourceHandler.listUserParameters.Clear();
                foreach (var user in tempList)
                {
                    userResourceHandler.listUserParameters.Add(user);
                }
            }
        }

        private void TextBox_Loaded(object sender, RoutedEventArgs e)
        {
            PsdtextBox.Focus();
        }

        private void PsdtextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (PsdtextBox.Text.Length > 7)
            {
                foreach (var item in userResourceHandler.listUserParameters)
                {
                    if (PsdtextBox.Text.Equals(item.userPassword))
                    {
                        userResourceHandler.userParameters.userName = item.userName;
                        userResourceHandler.userParameters.cancellationTime = item.cancellationTime;
                        userResourceHandler.userParameters.userPermissions = item.userPermissions;
                        this.Close();
                        return;
                    }
                }
            }
        }
    }
}
