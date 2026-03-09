using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PLCdataCollection.Model;

namespace PLCdataCollection.Parameters
{
    public class userResourceHandler
    {
        /// <summary>
        /// 获取xml中的用户列表
        /// </summary>
        public static ObservableCollection<UserParameters> listUserParameters { get; set; } = new ObservableCollection<UserParameters>();

        public static List<UserParameters> listUserParameters2 = new List<UserParameters>();

        /// <summary>
        /// 存用户信息
        /// </summary>
        public static UserParameters userParameters = new UserParameters();

        /// <summary>
        /// 登录时间存储
        /// </summary>
        public static dparamParameters dparamParameters = new dparamParameters();

        public static string language = "";
    }

    /// <summary>
    /// 登录时间
    /// </summary>
    public class dparamParameters
    {
        /// <summary>
        /// 修改的用户名 
        /// </summary>
        public string userName { get; set; }

        /// <summary>
        /// 登录时间
        /// </summary>
        public DateTime loginTime { get; set; }
    }
}
