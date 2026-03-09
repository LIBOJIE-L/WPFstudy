using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PLCdataCollection.Model;

namespace PLCdataCollection.Parameters
{
    public class DparamParameters
    {
        /// <summary>
        /// 自动注销线程
        /// </summary>
        public Thread loginThread { get; set; }

        /// <summary>
        /// 当前语言
        /// </summary>
        public LanguageType Language { get; set; }
    }
}
