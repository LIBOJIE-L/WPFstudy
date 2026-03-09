using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Data;

namespace PLCdataCollection.Helper
{
    public static class DataGridClass
    {
        /// <summary> 增加列
        /// 表对象 - 内容(数组)
        /// </summary>
        public static void AddColumns(DataGrid dataGrid, string[] content)
        {
            for (int i = 0; i < content.Length; i++)
            {
                // 创建数据绑定列
                DataGridTextColumn column = new DataGridTextColumn
                {
                    Header = content[i],
                    Binding = new Binding(content[i])
                };

                dataGrid.Columns.Add(column);
            }
        }
    }
}
