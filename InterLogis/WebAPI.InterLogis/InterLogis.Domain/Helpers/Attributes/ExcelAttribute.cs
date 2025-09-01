using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace InterLogis.Domain.Helpers.Attributes
{

    [AttributeUsage(AttributeTargets.All)]
    public class ExcelAttribute : Attribute
    {
        public static readonly ExcelAttribute Default = new ExcelAttribute();

        public ExcelAttribute() : this(string.Empty)
        {
        }

        public ExcelAttribute(string description, bool visible = true, bool joinable = false, string numberFormat = null)
        {
            DescriptionValue = description;
            VisibleValue = visible;
            NumberFormatValue = numberFormat;
            JoinableValue = joinable;

        }
        public virtual string Description => DescriptionValue;
        public virtual bool Visible => VisibleValue;

        public virtual bool Joinable => JoinableValue;

        public virtual string NumberFormat => NumberFormatValue;
        protected string DescriptionValue { get; set; }
        protected bool VisibleValue { get; set; }

        protected string NumberFormatValue { get; set; }

        protected bool JoinableValue { get; set; }
    }

    public static class ExcelAttributeHelper
    {
        public static bool IsJoinable(this PropertyInfo info)
        {
            var descriptionAttributes = (ExcelAttribute[])info.GetCustomAttributes(typeof(ExcelAttribute), false);

            return descriptionAttributes.Length > 0 ? descriptionAttributes[0].Joinable : false;
        }
        public static string GetDescriptionExcel(this PropertyInfo info)
        {
            var descriptionAttributes = (ExcelAttribute[])info.GetCustomAttributes(typeof(ExcelAttribute), false);

            return descriptionAttributes.Length > 0 ? descriptionAttributes[0].Description : info.Name.ToString();
        }

        public static bool GetVisibleExcel(this PropertyInfo info)
        {
            var descriptionAttributes = (ExcelAttribute[])info.GetCustomAttributes(typeof(ExcelAttribute), false);

            return descriptionAttributes.Length > 0 ? descriptionAttributes[0].Visible : true;
        }

        public static string GetNumberFormat(this PropertyInfo info)
        {
            var descriptionAttributes = (ExcelAttribute[])info.GetCustomAttributes(typeof(ExcelAttribute), false);

            return descriptionAttributes.Length > 0 ? descriptionAttributes[0].NumberFormat : "";
        }

        public static bool TryGetFormatNumber(PropertyInfo info, out string formatNumber)
        {
            formatNumber = "";
            var descriptionAttributes = (ExcelAttribute[])info.GetCustomAttributes(typeof(ExcelAttribute), false);

            if (descriptionAttributes.Length == 0)
                return false;

            formatNumber = descriptionAttributes[0].NumberFormat;

            return true;
        }
    }
}

