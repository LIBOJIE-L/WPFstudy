using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PLCdataCollection.Model
{
    public class UserParameters : INotifyPropertyChanged
    {
        private string _userName;
        private string _userPassword;
        private string _userPermissions;
        private int _cancellationTime;
        /// <summary>
        /// 账号 
        /// </summary>
        public string userName {
            get => _userName;
            set { _userName = value; OnPropertyChanged(nameof(userName)); }
        }

        /// <summary>
        /// 密码
        /// </summary>
        public string userPassword
        {
            get => _userPassword;
            set { _userPassword = value; OnPropertyChanged(nameof(userPassword)); }
        }

        /// <summary>
        /// 权限
        /// </summary>
        public string userPermissions
        {
            get => _userPermissions;
            set { _userPermissions = value; OnPropertyChanged(nameof(userPermissions)); }
        }

        /// <summary>
        /// 注销时间
        /// </summary>
        public int cancellationTime
        {
            get => _cancellationTime;
            set { _cancellationTime = value; OnPropertyChanged(nameof(cancellationTime)); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
