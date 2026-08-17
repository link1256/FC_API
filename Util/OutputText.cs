using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace StandardAddress_API.Util
{
    public class OutputText
    {
        public static void Create(TextWriter writer, DataTable dataTable, List<String> headers = null)
        {
            if (headers == null)
            {
                headers = new List<String>();
                foreach (DataColumn c in dataTable.Columns)
                {
                    headers.Add(c.ColumnName);
                }
            }
            List<String> vals = new List<string>();
            writer.WriteLine(String.Join(",", headers));
            DataRowCollection rows = dataTable.Rows;
            if (rows.Count > 0)
            {
                for (int i = 0; i < rows.Count; i++)
                {
                    object[] cols = rows[i].ItemArray;
                    foreach (Object o in cols)
                    {
                        String strVal = Convert.ToString(o);
                        if (string.IsNullOrEmpty(strVal))
                            vals.Add("");
                        else
                            vals.Add(strVal);
                    }
                    writer.WriteLine(String.Join(",", vals));
                    vals.Clear();
                }
            }
        }
    }
}
