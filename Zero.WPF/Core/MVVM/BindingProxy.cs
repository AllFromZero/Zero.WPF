using System.Windows;

namespace Zero.WPF.Core.MVVM;

/// <summary>
/// 绑定代理
/// </summary>
public class BindingProxy : Freezable
{
    /// <summary>
    /// 初始化
    /// </summary>
    /// <returns></returns>
    protected override Freezable CreateInstanceCore()
    {
        return new BindingProxy();
    }

    /// <summary>
    /// 数据
    /// </summary>
    public object Data
    {
        get { return (object)GetValue(DataProperty); }
        set { SetValue(DataProperty, value); }
    }

    /// <summary>
    /// 使用 DependencyProperty 以支持绑定
    /// </summary>
    public static readonly DependencyProperty DataProperty =
        DependencyProperty.Register("Data", typeof(object), typeof(BindingProxy), new UIPropertyMetadata(null));
}