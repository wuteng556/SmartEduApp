using System.Globalization;

namespace SmartEduApp.Helpers.Converters;

/// <summary>
/// 布尔值到颜色转换器
/// 参数格式: "TrueColor,FalseColor"
/// </summary>
public class BoolToColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not bool boolValue || parameter is not string colorPair)
            return Colors.Transparent;

        var colors = colorPair.Split(',');
        if (colors.Length != 2)
            return Colors.Transparent;

        var colorString = boolValue ? colors[0].Trim() : colors[1].Trim();
        return Color.FromArgb(colorString);
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// 布尔值到字符串转换器
/// 参数格式: "TrueString,FalseString"
/// </summary>
public class BoolToStringConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not bool boolValue || parameter is not string stringPair)
            return string.Empty;

        var strings = stringPair.Split(',');
        if (strings.Length != 2)
            return string.Empty;

        return boolValue ? strings[0].Trim() : strings[1].Trim();
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// 布尔值反转转换器
/// </summary>
public class InvertedBoolConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool boolValue)
            return !boolValue;

        return true;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool boolValue)
            return !boolValue;

        return false;
    }
}

/// <summary>
/// 布尔值到文本转换器（BoolToStringConverter的别名）
/// 参数格式: "TrueString,FalseString"
/// </summary>
public class BoolToTextConverter : BoolToStringConverter
{
}

/// <summary>
/// 字符串到布尔转换器
/// 用于判断字符串是否非空来显示/隐藏元素
/// </summary>
public class StringToBoolConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string str)
            return !string.IsNullOrWhiteSpace(str);

        return false;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// 整数到进度值转换器
/// 用于将当前索引转换为0-1之间的进度值
/// </summary>
public class IntToProgressConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not int currentIndex)
            return 0.0;

        // 从BindingContext获取TotalCount比较困难，所以简化处理
        // 假设总数为10
        var total = 10;

        if (parameter is int totalCount)
            total = totalCount;

        return total > 0 ? (double)(currentIndex + 1) / total : 0.0;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// 字符串相等性转换器
/// 用于比较value是否等于parameter，返回布尔值
/// </summary>
public class StringEqualityConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string strValue && parameter is string strParameter)
        {
            return string.Equals(strValue, strParameter, StringComparison.OrdinalIgnoreCase);
        }

        return false;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// 字符串相等性到颜色转换器
/// 参数格式: "CompareValue|SelectedColor|UnselectedColor"
/// 例如: "Character|#FF6F00|Transparent"
/// </summary>
public class StringEqualityToColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not string strValue || parameter is not string paramStr)
            return Colors.Transparent;

        var parts = paramStr.Split('|');
        if (parts.Length != 3)
            return Colors.Transparent;

        var compareValue = parts[0].Trim();
        var selectedColor = parts[1].Trim();
        var unselectedColor = parts[2].Trim();

        var isEqual = string.Equals(strValue, compareValue, StringComparison.OrdinalIgnoreCase);
        var colorString = isEqual ? selectedColor : unselectedColor;

        return Color.FromArgb(colorString);
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// 整数到布尔转换器
/// 用于判断整数是否大于0
/// </summary>
public class IntToBoolConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is int intValue)
            return intValue > 0;

        return false;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
