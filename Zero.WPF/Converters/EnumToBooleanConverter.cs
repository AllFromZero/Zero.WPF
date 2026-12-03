using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Zero.WPF.Converters
{
    /// <summary>
    /// 枚举与布尔值的双向转换器
    /// 将 ConverterParameter 转换为目标枚举值，再与源属性值进行比对
    /// </summary>
    public class EnumToBooleanConverter : IValueConverter
    {
        /// <summary>
        /// 正向转换：判断当前枚举值是否等于传入的参数转换后的枚举值
        /// </summary>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            // 源数据为空或参数为空，直接返回 false（未选中）
            if (value == null || parameter == null)
                return false;

            // 目标枚举类型（通常 RadioButton 的源是枚举）
            var enumType = value.GetType();

            try
            {
                var targetEnum = Enum.Parse(enumType, parameter.ToString()!, true);

                // 直接比较枚举值
                return value.Equals(targetEnum);
            }
            catch
            {
                // 如果传入的字符串不是有效的枚举名称，尝试按数值解析
                if (int.TryParse(parameter.ToString(), out int intValue))
                {
                    try
                    {
                        var targetEnum = Enum.ToObject(enumType, intValue);
                        return value.Equals(targetEnum);
                    }
                    catch
                    {
                        return false;
                    }
                }
                return false;
            }
        }

        /// <summary>
        /// 反向转换：当选中时，将参数还原为对应的枚举值
        /// </summary>
        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            // 如果当前是选中状态 (true)，且传入了参数
            if (value is true && parameter != null)
            {
                // 目标类型就是绑定的属性类型（如 MarkCanvasMode 枚举）
                var targetEnumType = targetType;

                // 如果目标类型是 Nullable<T>，获取其底层类型
                var underlyingType = Nullable.GetUnderlyingType(targetEnumType) ?? targetEnumType;

                try
                {
                    // 将参数直接解析为对应的枚举值并返回，完成赋值
                    return Enum.Parse(underlyingType, parameter.ToString()!, true);
                }
                catch
                {
                    // 如果解析失败，尝试按数值解析
                    if (int.TryParse(parameter.ToString(), out int intValue))
                    {
                        try
                        {
                            return Enum.ToObject(underlyingType, intValue);
                        }
                        catch
                        {
                            return null; // 数值无法转枚举，返回 null
                        }
                    }
                    return null; // 解析完全失败，返回 null
                }
            }

            // 如果不是选中状态（取消选中），保持原有绑定值不变
            return Binding.DoNothing;
        }
    }
}