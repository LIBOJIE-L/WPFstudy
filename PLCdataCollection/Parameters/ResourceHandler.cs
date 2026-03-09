using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using PLCdataCollection.Model;

namespace PLCdataCollection.Parameters
{
    class ResourceHandler
    {
        /// <summary>
        /// 表头
        /// </summary>
        public static List<Header> listHeader = new List<Header>();

        /// <summary>
        /// 系统参数
        /// </summary>
        public static List<Model.SystemParameters> listSystemParameters = new List<Model.SystemParameters>();

        /// <summary>
        /// 动态参数
        /// </summary>
        public static DparamParameters dparamParameters = new DparamParameters();
    }
}
