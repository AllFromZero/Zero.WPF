using System;
using System.Globalization;
using System.Windows.Data;

namespace Zero.WPF.Converters
{
    /// <summary>
    /// 将 SelectedIndex（int）与 RadioButton.IsChecked（bool）互相转换。
    /// Convert:     value == parameter  -> true
    /// ConvertBack: IsChecked==true 时返回 parameter（即索引），否则返回 Binding.DoNothing，
    ///              避免未选中的 RadioButton 把 ShowIndex 覆盖掉。
    /// </summary>
    public class IntEqualsConverter : IValueConverter
    {
        /// <summary>
        /// 正向转换
        /// </summary>
        /// <param name="value"></param>
        /// <param name="targetType"></param>
        /// <param name="parameter"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null && parameter == null)
                return true;

            if (value == null || parameter == null)
                return false;

            if (!int.TryParse(value.ToString(), out int index))
            {
                return false;
            }

            if (!int.TryParse(parameter.ToString(), out int target))
            {
                return false;
            }

            return index == target;
        }

        /// <summary>
        /// 反向转换
        /// </summary>
        /// <param name="value"></param>
        /// <param name="targetType"></param>
        /// <param name="parameter"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // 只有被选中时才回写索引；未选中时什么都不做，防止覆盖
            if (value is bool isChecked && isChecked && parameter != null)
            {
                if (int.TryParse(parameter.ToString(), out int index))
                    return index;
            }
            return Binding.DoNothing;
        }
    }
}