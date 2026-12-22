using Cadastral.Enums;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;

namespace StandardAddress_API.Util
{
    public class FromDataTable
    {
        internal static Int32 CreateTableDefinition(DataTable table, String tableName, List<String> columns)
        {
            Int32 nRc = 0;
            table.TableName = tableName ?? "table";
            if (columns != null && columns.Count > 0)
            {
                foreach (String name in columns)
                {
                    table.Columns.Add(name, typeof(String));
                }
                nRc = table.Columns.Count;
            }
            return nRc;
        }

        internal static byte[] Export(DataTable data, FileTypeEnum fileType, string sheetName)
        {
            byte[] rc = null;
            if (fileType == FileTypeEnum.ods)
            {
                OdsReaderWriter writer = new OdsReaderWriter();
                rc = writer.WriteOdsFormat(data);
                writer = null;
            }
            else
            {
                using (MemoryStream stream = new MemoryStream())
                {
                    if (fileType == FileTypeEnum.csv || fileType == FileTypeEnum.txt)
                    {
                        using (TextWriter writer = new StreamWriter(stream))
                        {
                            OutputText.Create(writer, data, null);
                            writer.Flush();
                        }
                    }
                    else if (fileType == FileTypeEnum.xlsx)
                    {
                        OutputExcel.Write(stream, data, sheetName);
                    }
                    rc = stream.ToArray();
                }
            }
            return rc;
        }
    }
}
