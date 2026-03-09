using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using PLCdataCollection.FormView;
using PLCdataCollection.Helper;
using PLCdataCollection.Model;
using PLCdataCollection.Parameters;

namespace PLCdataCollection
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            SystemParameter();     //系统参数初始化
            
            
        }

        /// <summary>
        /// 页面加载方法
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            headerParameter();     //读取进出站数据表格表头xml参数文件
            Ini_Data();            //表格初始化
            languageParameter();   //加载语言配置文件
        }
        /// <summary>
        /// 表头参数加载
        /// </summary>
        public void headerParameter()
        {
            XmlHelper xmlHelper = new XmlHelper("xml/" + workstationName.Content + "/header.xml");
            bool headerBool = xmlHelper.Read(ref ResourceHandler.listHeader);
            if (!headerBool)
            {
                MessageBox.Show("表头文件读取失败!\nheaderFileReadError!\nDie haltung beim Lesen der Sprachdatei!");
            }
        }

        /// <summary>
        /// 表格初始化
        /// </summary>
        public void Ini_Data()
        {
            DataGridClass.AddColumns(DataGridStation, ResourceHandler.listHeader[0].InOutStandingHeader.Split('~'));
        }

        /// <summary>
        /// 系统参数初始化
        /// </summary>
        public void SystemParameter()
        {
            XmlHelper xmlHelper = new XmlHelper("xml/systemParameters.xml");
            bool SystemBool = xmlHelper.Read(ref ResourceHandler.listSystemParameters);
            if (!SystemBool)
            {
                MessageBox.Show("系统文件读取失败!\nSystemFileReadError!\nSystem beim Lesen der Sprachdatei!");
            }

            workstationName.Content = ResourceHandler.listSystemParameters[0].currentLocation;
            deviveIdentification.Content = ResourceHandler.listSystemParameters[0].deviceIdentification;
        }

        /// <summary>
        /// 加载语言配置文件
        /// </summary>
        public void languageParameter()
        {
            XmlHelper xmlHelper = new XmlHelper("language/languages.xml");
            bool languageBool = xmlHelper.Read(ref LanguageMethod.languages);
            if (!languageBool)
            {
                MessageBox.Show("语言文件读取失败!\nLanguageFileReadError!\nFehler beim Lesen der Sprachdatei!");
            }
        }

        /// <summary>
        /// 语言切换
        /// </summary>
        public void languageSwitching()
        {
            if (ResourceHandler.listSystemParameters[0].Language.Equals("英"))
            {
                ResourceHandler.listSystemParameters[0].Language = "英";

                ResourceHandler.dparamParameters.Language = LanguageType.英语;
                switch (ResourceHandler.dparamParameters.Language)
                {
                    case LanguageType.简体中文:
                        Thread.CurrentThread.CurrentUICulture = CultureInfo.CreateSpecificCulture("");
                        break;
                    case LanguageType.英语:
                        Thread.CurrentThread.CurrentUICulture = CultureInfo.CreateSpecificCulture("en");
                        break;
                    case LanguageType.德语:
                        Thread.CurrentThread.CurrentUICulture = CultureInfo.CreateSpecificCulture("de");
                        break;
                    default:
                        break;
                }
                ResourceHandler.listSystemParameters[0].Language = "英";
                userResourceHandler.language = "英";

                //保存ToolStripMenuItem_Click();

                this.Content = null;   // 清除内容
                this.Closing -= Window_Closing; // 移除Closing事件处理器（如果需要）
                InitializeComponent();
            }
            else if (ResourceHandler.listSystemParameters[0].Language.Equals("德"))
            {
                ResourceHandler.listSystemParameters[0].Language = "德";

                ResourceHandler.dparamParameters.Language = LanguageType.德语;
                switch (ResourceHandler.dparamParameters.Language)
                {
                    case LanguageType.简体中文:
                        Thread.CurrentThread.CurrentUICulture = CultureInfo.CreateSpecificCulture("");
                        break;
                    case LanguageType.英语:
                        Thread.CurrentThread.CurrentUICulture = CultureInfo.CreateSpecificCulture("en");
                        break;
                    case LanguageType.德语:
                        Thread.CurrentThread.CurrentUICulture = CultureInfo.CreateSpecificCulture("de");
                        break;
                    default:
                        break;
                }
                ResourceHandler.listSystemParameters[0].Language = "德";
                userResourceHandler.language = "德";

                //保存ToolStripMenuItem_Click();

                this.Content = null;   // 清除内容
                this.Closing -= Window_Closing; // 移除Closing事件处理器（如果需要）
                InitializeComponent();
            }
            else
            {
                ResourceHandler.listSystemParameters[0].Language = "中";

                ResourceHandler.dparamParameters.Language = LanguageType.简体中文;
                switch (ResourceHandler.dparamParameters.Language)
                {
                    case LanguageType.简体中文:
                        Thread.CurrentThread.CurrentUICulture = CultureInfo.CreateSpecificCulture("");
                        break;
                    case LanguageType.英语:
                        Thread.CurrentThread.CurrentUICulture = CultureInfo.CreateSpecificCulture("en");
                        break;
                    case LanguageType.德语:
                        Thread.CurrentThread.CurrentUICulture = CultureInfo.CreateSpecificCulture("de");
                        break;
                    default:
                        break;
                }
                ResourceHandler.listSystemParameters[0].Language = "中";
                userResourceHandler.language = "中";

                //保存ToolStripMenuItem_Click();

                this.Content = null;   // 清除内容
                this.Closing -= Window_Closing; // 移除Closing事件处理器（如果需要）
                InitializeComponent();
            }

            //LoggingServiceText.setPath(ResourceHandler.listSystemParameters[0].ProgramLogPath);

            //outDiary(Method.StringToLanguage(ResourceHandler.listSystemParameters[0].Language, "登录用户") + ":" + user_Name.Text + "     " + Method.StringToLanguage(ResourceHandler.listSystemParameters[0].Language, "系统文件读取成功"), "调试");
        }

        /// <summary>
        /// 刷卡登录点击事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Login_Click(object sender, RoutedEventArgs e)
        {
            LoginCard loginCard = new LoginCard();
            loginCard.ShowDialog();

            if (userResourceHandler.userParameters.userName != null)
            {
                user_LogIn();   //调用登录后改变按钮状态和信息方法
                userResourceHandler.dparamParameters.loginTime = DateTime.Now;   //当前登录的时间进行保存
                ResourceHandler.dparamParameters.loginThread = new Thread(quitLoginThread);
                ResourceHandler.dparamParameters.loginThread.IsBackground = true;
                ResourceHandler.dparamParameters.loginThread.Start();
            }
        }

        /// <summary>
        /// 定时退出方法
        /// </summary>
        private void quitLoginThread()
        {
            bool sss = true;
            try
            {
                long logintimes = Convert.ToInt64(userResourceHandler.dparamParameters.loginTime.ToString("yyyyMMddHHmm"));   //登录时间

                int canceltime = Convert.ToInt32(userResourceHandler.userParameters.cancellationTime.ToString());   //自动注销时间
                while (sss) 
                {
                    long timestampLong = Convert.ToInt64(DateTime.Now.ToString("yyyyMMddHHmm"));   //获取当前时间
                    if (logintimes + canceltime < timestampLong)
                    {
                        this.closeAccount_Click(null, null);
                        sss = false;
                    }
                    Thread.Sleep(2000);
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("错误提示：" + ex);
            }
        }

        /// <summary>
        /// 根据用户级别修改权限
        /// </summary>
        private void user_LogIn()
        {
            userNameText.Content=userResourceHandler.userParameters.userName;  //登录用户
            loginCard.IsEnabled = false;        //刷卡登录按钮
            closeAccount.IsEnabled = true;      //注销登录按钮

            if (userResourceHandler.userParameters.userPermissions.Contains("OPN操作员"))
            {
                lookOver.IsEnabled = true;          //查看按钮
                adminIstrator.IsEnabled = true;     //管理按钮
                setValue.IsEnabled = true;          //设置按钮
            }
            else if (userResourceHandler.userParameters.userPermissions.Contains("管理员"))
            {
                lookOver.IsEnabled = true;          //查看按钮
                adminIstrator.IsEnabled = true;     //管理按钮
                userManagement.IsEnabled = true;    //用户管理
                setValue.IsEnabled = true;          //设置按钮
            }
        }

        /// <summary>
        /// 关闭程序
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            var result = MessageBox.Show(
            "确定要退出程序吗？",
            "退出确认",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

            if (result == MessageBoxResult.No)
            {
                e.Cancel = true; // 取消关闭
                return;
            }
            Environment.Exit(0);
        }

        /// <summary>
        /// 注销点击事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void closeAccount_Click(object sender, RoutedEventArgs e)
        {
            Dispatcher.Invoke(() => {
                userNameText.Content = "  ";
                userResourceHandler.userParameters.userName = null;
                loginCard.IsEnabled = true;        //刷卡登录按钮
                closeAccount.IsEnabled = false;      //注销登录按钮
                operation_ban();
            });
            ResourceHandler.dparamParameters.loginThread.IsBackground = true;
            ResourceHandler.dparamParameters.loginThread = null;
        }

        /// <summary>
        /// 修改功能使用状态
        /// </summary>
        public void operation_ban()
        {
            //groupBox9.Enabled = false;//手动上传功能组
            //dateTimePicker1.Enabled = false;//选择日期
            //textBox1.Enabled = false;//输入条码
            //cmbInterfaceType.Enabled = false;//选择功能
            //btnSerach.Enabled = false;//查询按钮
            //btnUP.Enabled = false;//上传按钮
            lookOver.IsEnabled = false;          //查看按钮
            adminIstrator.IsEnabled = false;     //管理按钮
            setValue.IsEnabled = false;          //设置按钮
        }

        /// <summary>
        /// 用户管理按钮点击事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void userManagement_Click(object sender, RoutedEventArgs e)
        {
            UserPage userPage = new UserPage();
            userPage.ShowDialog();
        }

        /// <summary>
        /// 切换工位侧缝焊接
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CFHJ_Click(object sender, RoutedEventArgs e)
        {
            ResourceHandler.listSystemParameters[0].currentLocation = "侧缝焊接";
            SavePZWJ();
            // 获取当前应用程序的路径
            string applicationPath = Process.GetCurrentProcess().MainModule.FileName;

            // 启动新的进程
            Process.Start(new ProcessStartInfo
            {
                FileName = applicationPath,
                UseShellExecute = true
            });

            // 关闭当前应用程序
            Application.Current.Shutdown();
        }

        /// <summary>
        /// 切换工位激光刻码
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void JGKM_Click(object sender, RoutedEventArgs e)
        {
            ResourceHandler.listSystemParameters[0].currentLocation = "激光刻码";
            SavePZWJ();
            // 获取当前应用程序的路径
            string applicationPath = Process.GetCurrentProcess().MainModule.FileName;

            // 启动新的进程
            Process.Start(new ProcessStartInfo
            {
                FileName = applicationPath,
                UseShellExecute = true
            });

            // 关闭当前应用程序
            Application.Current.Shutdown();
        }

        /// <summary>
        /// 切换工位脊柱拍照
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void JZPZ_Click(object sender, RoutedEventArgs e)
        {
            ResourceHandler.listSystemParameters[0].currentLocation = "脊柱拍照";
            SavePZWJ();
            // 获取当前应用程序的路径
            string applicationPath = Process.GetCurrentProcess().MainModule.FileName;

            // 启动新的进程
            Process.Start(new ProcessStartInfo
            {
                FileName = applicationPath,
                UseShellExecute = true
            });

            // 关闭当前应用程序
            Application.Current.Shutdown();
        }

        /// <summary>
        /// 切换工位CCS上料
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CCSSL_Click(object sender, RoutedEventArgs e)
        {
            ResourceHandler.listSystemParameters[0].currentLocation = "CCS上料";
            SavePZWJ();
            // 获取当前应用程序的路径
            string applicationPath = Process.GetCurrentProcess().MainModule.FileName;

            // 启动新的进程
            Process.Start(new ProcessStartInfo
            {
                FileName = applicationPath,
                UseShellExecute = true
            });

            // 关闭当前应用程序
            Application.Current.Shutdown();
        }

        /// <summary>
        /// 切换工位BSB焊接
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BSBHJ_Click(object sender, RoutedEventArgs e)
        {
            ResourceHandler.listSystemParameters[0].currentLocation = "BSB焊接";
            SavePZWJ();
            // 获取当前应用程序的路径
            string applicationPath = Process.GetCurrentProcess().MainModule.FileName;

            // 启动新的进程
            Process.Start(new ProcessStartInfo
            {
                FileName = applicationPath,
                UseShellExecute = true
            });

            // 关闭当前应用程序
            Application.Current.Shutdown();
        }

        /// <summary>
        /// 切换工位镍片焊接
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void NPHJ_Click(object sender, RoutedEventArgs e)
        {
            ResourceHandler.listSystemParameters[0].currentLocation = "镍片焊接";
            SavePZWJ();
            // 获取当前应用程序的路径
            string applicationPath = Process.GetCurrentProcess().MainModule.FileName;

            // 启动新的进程
            Process.Start(new ProcessStartInfo
            {
                FileName = applicationPath,
                UseShellExecute = true
            });

            // 关闭当前应用程序
            Application.Current.Shutdown();
        }

        /// <summary>
        /// 切换工位水冷板焊接
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SLBHJ_Click(object sender, RoutedEventArgs e)
        {
            ResourceHandler.listSystemParameters[0].currentLocation = "水冷板焊接";
            SavePZWJ();
            // 获取当前应用程序的路径
            string applicationPath = Process.GetCurrentProcess().MainModule.FileName;

            // 启动新的进程
            Process.Start(new ProcessStartInfo
            {
                FileName = applicationPath,
                UseShellExecute = true
            });

            // 关闭当前应用程序
            Application.Current.Shutdown();
        }

        /// <summary>
        /// 切换工位焊中检测
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void HZJC_Click(object sender, RoutedEventArgs e)
        {
            ResourceHandler.listSystemParameters[0].currentLocation = "焊中检测";
            SavePZWJ();
            // 获取当前应用程序的路径
            string applicationPath = Process.GetCurrentProcess().MainModule.FileName;

            // 启动新的进程
            Process.Start(new ProcessStartInfo
            {
                FileName = applicationPath,
                UseShellExecute = true
            });

            // 关闭当前应用程序
            Application.Current.Shutdown();
        }

        /// <summary>
        /// 切换工位焊后铣削
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void HHXX_Click(object sender, RoutedEventArgs e)
        {
            ResourceHandler.listSystemParameters[0].currentLocation = "焊后铣削";
            SavePZWJ();
            // 获取当前应用程序的路径
            string applicationPath = Process.GetCurrentProcess().MainModule.FileName;

            // 启动新的进程
            Process.Start(new ProcessStartInfo
            {
                FileName = applicationPath,
                UseShellExecute = true
            });

            // 关闭当前应用程序
            Application.Current.Shutdown();
        }

        /// <summary>
        /// 切换工位焊后除尘
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void HHCC_Click(object sender, RoutedEventArgs e)
        {
            ResourceHandler.listSystemParameters[0].currentLocation = "焊后除尘";
            SavePZWJ();
            // 获取当前应用程序的路径
            string applicationPath = Process.GetCurrentProcess().MainModule.FileName;

            // 启动新的进程
            Process.Start(new ProcessStartInfo
            {
                FileName = applicationPath,
                UseShellExecute = true
            });

            // 关闭当前应用程序
            Application.Current.Shutdown();
        }

        public void SavePZWJ()
        {
            XmlHelper xmlHelper = new XmlHelper("xml/systemParameters.xml");
            bool SystemBool = xmlHelper.Write(ResourceHandler.listSystemParameters);
            if (!SystemBool)
            {
                MessageBox.Show("系统文件保存失败!\nSystem file saved successfully!\nSystemdatei erfolgreich gespeichert!");
            }
        }
    }
}