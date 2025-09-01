using ClosedXML;
using ClosedXML.Excel;
using ClosedXML.Graphics;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Math;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using FastMember;
using InterLogis.Domain.Helpers.Attributes;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Reflection;
using System.Resources;

namespace OMS.Web.Helpers
{
    public interface IExcelStyle
    {
        public int GetFontSize();

        public bool GetIsBold();

        public System.Drawing.Color GetBackgroundColor();

        public XLBorderStyleValues GetBorderStyle();
    }


    /// <summary>
    /// Se utiliza para objetos que contienen listados de su misma clase. Ejemplo la clase Order contiene un listado de Orders (Subordenes).
    /// </summary>
    public interface IListSubDTO
    {
        public long GetId();

        public List<IListSubDTO> GetList();

        public void EmptyList();
    }

    public class ExcelMerge
    {
        private readonly List<ExcelRow> rows;

        private readonly List<int> cols;

        private ExcelRow pendingLoad { get; set; }

        private int counterRows { get; set; }

        private int counterCols { get; set; }

        private XLBorderStyleValues borderStyle { get; set; }

        public ExcelMerge(List<int> cols, XLBorderStyleValues borderStyle)
        {
            this.rows = new List<ExcelRow>();
            this.cols = cols;
            this.borderStyle = borderStyle;
        }

        public void Add(ExcelRow excelRow)
        {
            this.rows.Add(excelRow);
        }


        public void Set(int rowMin, int rowMax)
        {
            if (this.pendingLoad == null)
                this.pendingLoad = new ExcelRow();

            pendingLoad.RowMin = rowMin;
            pendingLoad.RowMax = rowMax;
        }

        public void SumRow()
        {
            var counter = this.rows.Max(r => r.RowMax) + 1;

            this.Add(new ExcelRow() { RowMin = counter, RowMax = counter });
        }

        public void Load()
        {
            if (this.pendingLoad == null)
                return;

            this.rows.Add(this.pendingLoad);
            this.pendingLoad = null;
        }

        public void AddRange(List<ExcelRow> excelRows)
        {
            this.rows.AddRange(excelRows);
        }

        public void ApplyMerge(IXLWorksheet ws)
        {

            string colRangeBorder = "A";

            while (NextRows(out ExcelRow rowMerge))
            {
                //var rowMerge = GetRowsMerge();

                var min = rowMerge.RowMin.ToString();
                var max = rowMerge.RowMax.ToString();

                while (NextCols(out string col))
                {
                    if (min == max)
                        break;

                    colRangeBorder = col;

                    //var col = GetColExcel();
                    var merge = ws.Range($"{col}{min}:{col}{max}");
                    merge.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    merge.Merge();

                }

                var range = ws.Range($"A{min}:{colRangeBorder}{max}");
                range.Style.Border.OutsideBorder = this.borderStyle; // o Medium, Thick, etc.
                range.Style.Border.OutsideBorderColor = XLColor.Black;

                this.EmptyCounterCols();
            }
        }

        public bool NextRows(out ExcelRow row)
        {
            row = null;

            if (counterRows >= rows.Count())
                return false;

            row = GetRowsMerge();

            counterRows++;

            return true;
        }



        public ExcelRow GetRowsMerge()
        {
            return rows[counterRows];
        }

        public bool NextCols(out string col)
        {
            col = "";

            if (counterCols >= cols.Count())
                return false;

            col = GetColExcel(counterCols);

            counterCols++;

            return true;
        }

        public void EmptyCounterCols()
        {
            this.counterCols = 0;
        }

        public void EmptyCounterRows()
        {
            this.counterRows = 0;
        }

        //public int GetCol()
        //{
        //    return cols[counterCols - 1];
        //}

        public string GetColExcel(int col)
        {
            var pos = cols[col];
            var a = "ABCDEFGHIJKLMNOPQ";

            return a[pos].ToString();
        }
    }

    /// <summary>
    /// Clase que indica las celdas a agrupar
    /// </summary>
    public class ExcelRow
    {
        public int RowMin { get; set; }

        public int RowMax { get; set; }

        public bool IsOneRow() => this.RowMin == this.RowMax;

    }

    public class ExcelRowData<T> : IExcelStyle
    {
        public long SortId { get; set; }

        public T Data { get; set; }

        public System.Drawing.Color BackgroundColor { get; set; }

        public bool Bold { get; set; } = false;
        public int FontSize { get; set; }

        public XLBorderStyleValues BorderStyle { get; set; }

        public System.Drawing.Color GetBackgroundColor() => this.BackgroundColor;

        public int GetFontSize() => this.FontSize;

        public bool GetIsBold() => this.Bold;

        public XLBorderStyleValues GetBorderStyle() => this.BorderStyle;
    }

    public class SettingExcel
    {
        public SettingStyles Headers { get; set; }

        public SettingStyles Values { get; set; }

        public SettingStyles SubValues { get; set; }
    }

    public class SettingStyles : IExcelStyle
    {
        public SettingStyles(System.Drawing.Color backgroundColor, bool bold, int fontSize, XLBorderStyleValues borderStyle = XLBorderStyleValues.None)
        {
            BackgroundColor = backgroundColor;
            Bold = bold;
            FontSize = fontSize;
            BorderStyle = borderStyle;
        }


        public System.Drawing.Color BackgroundColor { get; set; }
        public bool Bold { get; set; } = false;
        public int FontSize { get; set; }

        public XLBorderStyleValues BorderStyle { get; set; }

        public System.Drawing.Color GetBackgroundColor() => this.BackgroundColor;

        public int GetFontSize() => this.FontSize;

        public bool GetIsBold() => this.Bold;

        public XLBorderStyleValues GetBorderStyle() => this.BorderStyle;
    }

    public class ExcelGenerator : IDisposable
    {
        private XLWorkbook wb { get; set; }


        private ExcelHelper _Excel { get; set; }

        public ExcelGenerator(IStringLocalizer<InterLogis.Domain.Resources.ExcelHelper> localizer)
        {
            this.wb = new XLWorkbook();
            this._Excel = new ExcelHelper(localizer);
        }

        public void CreateWorksheetWithSubList<T>(List<T> list, SettingExcel settingExcel, string tableName = "Hoja1") where T : IListSubDTO
        {
            this._Excel.CreateWorksheetWithSubList(this.wb, list, settingExcel, tableName);
        }

        public byte[] GetBytes()
        {

            using (MemoryStream stream = new MemoryStream())
            {
                wb.SaveAs(stream);
                return stream.ToArray();
            }
        }

        public void Dispose()
        {
            this.wb.Dispose();
        }
    }

    public class ExcelHelper
    {

        private readonly IStringLocalizer<InterLogis.Domain.Resources.ExcelHelper> localizer;

        public ExcelHelper(IStringLocalizer<InterLogis.Domain.Resources.ExcelHelper> localizer)
        {
            this.localizer = localizer;
        }

        /// <summary>
        /// Crea un excel con subitems. Los subitems deben ser del mismo tipo que el item principal.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list">Items del excel</param>
        /// <param name="settingExcel">Configuracion de estilos para los headers y registros.</param>
        /// <param name="tableName"></param>
        /// <returns></returns>
        public byte[] CreateExcelWithSubList<T>(List<T> list, SettingExcel settingExcel, string tableName = "Hoja1") where T : IListSubDTO
        {
            var values = OrderExcelWithSubList(RemoveSubItems(list), settingExcel);
            DataTable dt = CreateDataTableFromList(values);
            dt.TableName = "Hoja1";

            using (XLWorkbook wb = new XLWorkbook())
            {
                var s = wb.Worksheets.Add(new DataTable(tableName));
                AddValues(ref s, dt, values, settingExcel);

                s.Columns().AdjustToContents();

                using (MemoryStream stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return stream.ToArray();
                }

            }
        }


        public void CreateWorksheetWithSubList<T>(XLWorkbook wb, List<T> list, SettingExcel settingExcel, string tableName = "Hoja1") where T : IListSubDTO
        {
            var values = OrderExcelWithSubList(RemoveSubItems(list), settingExcel);
            DataTable dt = CreateDataTableFromList(values);
            dt.TableName = tableName;

            var s = wb.Worksheets.Add(new DataTable(tableName));
            ExcelMerge excelMerge = AddValues(ref s, dt, values, settingExcel);
            excelMerge.ApplyMerge(s);

            s.Columns().AdjustToContents();
        }



        public byte[] CreateExcel<T>(List<T> list)
        {
            DataTable dt = CreateDataTableFromList(list);
            dt.TableName = "Hoja1";

            using (XLWorkbook wb = new XLWorkbook())
            {
                var s = wb.Worksheets.Add(dt);
                s.Columns().AdjustToContents();
                using (MemoryStream stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return stream.ToArray();
                }
            }
        }

        private DataTable CreateDataTableFromList<T>(List<ExcelRowData<T>> rows)
        {
            var data = rows.Select(r => r.Data).ToList();
            data.ForEach(d => SetDefaultValueInValuesNull(d));

            return CreateDataTableFromList(data);
        }

        private DataTable CreateDataTableFromList<T>(List<T> list)
        {
            DataTable dt = new DataTable();
            List<string> properties = GetProperties(list);

            using (var reader = ObjectReader.Create(list, properties.ToArray()))
            {
                dt.Load(reader);
            }

            dt = ChangeNames(list, dt);

            return dt;
        }

        private DataTable ChangeNames<T>(List<T> list, DataTable dt)
        {

            foreach (var prop in list[0].GetType().GetProperties())
            {
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    if (dt.Columns[i].ColumnName == prop.Name)
                    {
                        if (!prop.GetVisibleExcel())
                            dt.Columns.Remove(prop.Name);
                        else
                            dt.Columns[i].ColumnName = localizer[prop.GetDescriptionExcel()];
                    }
                }
            }

            return dt;
        }

        private List<T> RemoveSubItems<T>(List<T> list) where T : IListSubDTO
        {
            var listRemoveSubDTOS = list.Where(l => l.GetList().Count() > 0).SelectMany(l => l.GetList()).ToList();
            listRemoveSubDTOS.ToList().ForEach(r => list.RemoveAll(l => l.GetId() == r.GetId()));

            return list;
        }


        private ExcelMerge AddValues<T>(ref IXLWorksheet s, DataTable dataTable, List<ExcelRowData<T>> values, SettingExcel settingExcel)
        {
            var columns = dataTable.Columns.Count - 1;
            var rows = dataTable.Rows.Count;

            AddHeaders(ref s, dataTable);
            ExcelMerge excelMerge = AddRecords(ref s, dataTable, values, settingExcel);


            return excelMerge;

            void AddHeaders(ref IXLWorksheet s, DataTable dateTable)
            {
                var countHeader = 1;
                foreach (DataColumn column in dateTable.Columns)
                {
                    var cell = s.Cell(1, countHeader);
                    cell.Value = column.ColumnName;
                    SetDataToCell(cell, column.ColumnName, settingExcel.Headers);
                    countHeader++;
                }
            }

            ExcelMerge AddRecords(ref IXLWorksheet s, DataTable dateTable, List<ExcelRowData<T>> values, SettingExcel setting)
            {
                //var excelMerge = new List<ExcelRow>();
                var dictionaryNumberFormat = GetDictionaryNumberFormat(values);
                var dictionaryIsJoinable = GetDictionaryIsJoinable(values);

                int counter = 0;
                //int counterTotal = 0;
                ExcelMerge excelMerge = CreateExcelMerge(columns, setting.Values.BorderStyle);
                int counterTotal = 0;
                for (int row = 0; row < rows; row++)
                {
                    for (int col = 0; col <= columns; col++)
                    {
                        var styleConfig = values[row];
                        var value = dateTable.Rows[row][col];
                        var cell = s.Cell(row + 2, col + 1);
                        SetDataToCell(cell, value, styleConfig, GetNumberFormat(col));
                    }

                    //counterTotal++;

                    if (counterTotal == 0)
                        counterTotal = row + 1;

                    if (IsRepeatData(row, columns, dateTable))
                    {
                        counter++;
                        excelMerge.Set(counterTotal, counterTotal + counter);

                    }
                    else
                    {
                        if (counter == 0)
                            excelMerge.Set(counterTotal, counterTotal);

                        counterTotal = 0;
                        counter = 0;
                        excelMerge.Load();
                    }

                    //else
                    //{
                    //    //if (counter > 0)
                    //    //    excelMerge.Add(new ExcelRow() { RowMin = row- 1, RowMax = row + counter - 1 });

                    //    //counter = 0;
                    //}

                }

                if (counter == 0)
                {
                    excelMerge.SumRow();
                }


                excelMerge.Load();

                return excelMerge;

                string GetNumberFormat(int col)
                {
                    string numberFormat = "";

                    var columnName = dateTable.Columns[col].ColumnName;

                    if (dictionaryNumberFormat.TryGetValue(columnName, out string format))
                        numberFormat = format;

                    return numberFormat;
                }

                bool IsJoinable(int col)
                {
                    bool isJoinable = false;

                    var columnName = dateTable.Columns[col].ColumnName;

                    if (dictionaryIsJoinable.TryGetValue(columnName, out bool rta))
                        isJoinable = rta;

                    return isJoinable;
                }

                Dictionary<string, string> GetDictionaryNumberFormat(List<ExcelRowData<T>> values)
                {
                    return values.First().Data.GetType()
                        .GetProperties()
                        .Where(t => !String.IsNullOrEmpty(t.GetNumberFormat()))
                        .ToDictionary(t => t.GetDescriptionExcel(), x => x.GetNumberFormat());
                }

                Dictionary<string, bool> GetDictionaryIsJoinable(List<ExcelRowData<T>> values)
                {
                    return values.First().Data.GetType()
                        .GetProperties()
                        .Where(t => t.GetVisibleExcel())
                        .ToDictionary(t => t.GetDescriptionExcel(), x => x.IsJoinable());
                }


                ExcelMerge CreateExcelMerge(int columns, XLBorderStyleValues borderStyleValues)
                {
                    List<int> cols = new List<int>();
                    for (int col = 0; col <= columns; col++)
                    {
                        if (IsJoinable(col))
                            cols.Add(col);
                    }

                    var excelMerge = new ExcelMerge(cols, borderStyleValues);

                    return excelMerge;
                }


                bool IsRepeatData(int row, int columns, DataTable dateTable)
                {

                    var groups = new List<ExcelRow>();

                    if (row == 0)
                        return false;

                    for (int col = 0; col <= columns; col++)
                    {
                        string beforeValue = (dateTable.Rows[row - 1][col]).ToString();
                        string value = (dateTable.Rows[row][col]).ToString();

                        if (IsJoinable(col) && beforeValue != value)
                            return false;
                    }

                    return true;
                }
            }
        }






        //private void SetDataToCell(IXLCell? cell, object value, IExcelStyle excelStyle, string numberFormat = "")
        //{
        //    cell.Style = XLWorkbook.DefaultStyle;
        //    cell.Value = MapValue(value);

        //    if (!String.IsNullOrEmpty(numberFormat))
        //        cell.Style.NumberFormat.Format = numberFormat;

        //    cell.Style.Fill.SetBackgroundColor(XLColor.FromColor(excelStyle.GetBackgroundColor()));
        //    cell.Style.Font.SetBold(excelStyle.GetIsBold());
        //    cell.Style.Font.SetFontSize(excelStyle.GetFontSize());

        //    XLCellValue MapValue(object value)
        //    {
        //        if (value is DateTime date)
        //            return date;

        //        return value.ToString();
        //    }

        //}

        private void SetDataToCell(IXLCell? cell, object value, IExcelStyle excelStyle, string numberFormat = "")
        {
            cell.Style = XLWorkbook.DefaultStyle;

            if (value is IEnumerable<object> list && !(value is string))
            {
                var combinedText = string.Join(Environment.NewLine, list.Select(item => item?.ToString() ?? ""));
                cell.Value = combinedText;
                cell.Style.Alignment.WrapText = true; // Habilita los saltos de línea
            }
            else
            {
                cell.Value = MapValue(value);
            }

            if (!string.IsNullOrEmpty(numberFormat))
                cell.Style.NumberFormat.Format = numberFormat;

            cell.Style.Fill.SetBackgroundColor(XLColor.FromColor(excelStyle.GetBackgroundColor()));
            cell.Style.Font.SetBold(excelStyle.GetIsBold());
            cell.Style.Font.SetFontSize(excelStyle.GetFontSize());
            //cell.Style.Border.OutsideBorder = excelStyle.GetBorderStyle();

            XLCellValue MapValue(object val)
            {
                if (val is DateTime date)
                    return date;

                return val?.ToString() ?? string.Empty;
            }
        }

        private List<ExcelRowData<T>> OrderExcelWithSubList<T>(List<T> list, SettingExcel settingExcel) where T : IListSubDTO
        {
            var rows = new List<ExcelRowData<T>>();

            foreach (T row in list)
            {
                rows.Add(new ExcelRowData<T>() { Data = row, BackgroundColor = settingExcel.Values.BackgroundColor, FontSize = settingExcel.Values.FontSize, Bold = settingExcel.Values.Bold, BorderStyle = settingExcel.Values.GetBorderStyle() });
                row.GetList().ForEach(r => rows.Add(new ExcelRowData<T>() { Data = (T)Convert.ChangeType(r, typeof(T)), BackgroundColor = settingExcel.SubValues.BackgroundColor, FontSize = settingExcel.SubValues.FontSize, Bold = settingExcel.SubValues.Bold }));
                row.EmptyList();
            }

            return rows;
        }
        private List<string> GetProperties<T>(List<T> list)
        {
            List<string> properties = new List<string>();
            foreach (var prop in list[0].GetType().GetProperties())
            {
                properties.Add(prop.Name);
            }

            return properties;
        }


        /// <summary>
        /// Setea los valores por default para las propieades que esten en null
        /// </summary>
        /// <param name="obj"></param>
        private static void SetDefaultValueInValuesNull(object obj)
        {
            PropertyInfo[] properties = obj.GetType().GetProperties();

            foreach (var prop in properties)
            {
                if (prop.CanWrite && prop.GetValue(obj) == null)
                {
                    object valueDefault = GetValueDefault(prop.PropertyType);
                    prop.SetValue(obj, valueDefault);
                }
            }
        }

        private static object GetValueDefault(Type type)
        {
            if (type == typeof(string))
                return "";
            else if (type == typeof(int) || type == typeof(short) || type == typeof(long))
                return 0;
            else if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>))
            {
                Type typeElement = type.GetGenericArguments()[0];
                return Activator.CreateInstance(typeof(List<>).MakeGenericType(typeElement));
            }

            return null;
        }




    }
}