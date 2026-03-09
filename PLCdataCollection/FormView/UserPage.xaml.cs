using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// UserPage.xaml 的交互逻辑
    /// </summary>
    public partial class UserPage : Window
    {
        public UserPage()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            XmlHelper xmlHelper = new XmlHelper("user/userXML.xml");
            // 先读取到一个临时的 List，再填充到 ObservableCollection 中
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
            userMessagetable.ItemsSource = userResourceHandler.listUserParameters;
        }

        //保存按钮
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var xmlHelper = new XmlHelper("user/userXML.xml");
            bool save = xmlHelper.Write(userResourceHandler.listUserParameters.ToList());
            if(!save)
            {
                MessageBox.Show("用户文件保存失败!\nSystemFileSaveError!\nSystem beim Speichern der Sprachdatei!");
            }
            else
            {
                MessageBox.Show("用户文件保存成功!");
            }
        }

        /// <summary>
        /// 删除用户按钮
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedUser = userMessagetable.SelectedItem as UserParameters;
            if (selectedUser != null)
            {
                // 弹窗确认
                var result = MessageBox.Show($"确定要删除用户：{selectedUser.userName} 吗？", "确认删除", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    userResourceHandler.listUserParameters.Remove(selectedUser);
                    // 同时写回 XML，例如：
                    var xmlHelper = new XmlHelper("user/userXML.xml");
                    xmlHelper.Write(userResourceHandler.listUserParameters.ToList());
                }
            }
            else
            {
                MessageBox.Show("请先选择要删除的用户。", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        /// <summary>
        /// 新增用户
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            // 生成一个默认用户名，确保在列表中具有可识别的名称
            int index = userResourceHandler.listUserParameters.Count + 1;
            var newUser = new UserParameters
            {
                userName = $"NewUser{index}",
                userPassword = string.Empty,
                userPermissions = "操作员",
                cancellationTime = 0
            };

            // 添加到 ObservableCollection，UI 会自动更新
            userResourceHandler.listUserParameters.Add(newUser);

            // 选中并滚动到新添加的项，方便立即编辑
            userMessagetable.SelectedItem = newUser;
            userMessagetable.ScrollIntoView(newUser);

            peopleName.Focus();
            // 可选：立即持久化到 XML（如果不需要自动保存可以移除下面两行）
            //var xmlHelper = new XmlHelper("user/userXML.xml");
            //if (!xmlHelper.Write(userResourceHandler.listUserParameters.ToList()))
            //{
            //    MessageBox.Show("新增用户保存失败！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            //}
        }
    }
}
