using CommunityToolkit.Mvvm.ComponentModel;
using System.Windows;
using System.Windows.Media;
using Zero.WPF.Core.Enums;

namespace Zero.WPF.Models
{
    /// <summary>
    /// 通用标注项模型
    /// </summary>
    public partial class MarkItem : ObservableObject
    {
        /// <summary>
        /// 唯一标识（数据库或业务的主键）
        /// </summary>
        [ObservableProperty]
        public partial int Id { get; set; }

        /// <summary>
        /// 标记形状
        /// </summary>
        [ObservableProperty]
        public partial MarkShape Shape { get; set; } = MarkShape.Rectangle;

        /// <summary>
        /// 业务附加数据（如：菌落类别 ColonyType，或直接是标签文本）
        /// </summary>
        [ObservableProperty]
        public partial object? Tag { get; set; }

        /// <summary>
        /// 标记序号（UI 上的显示编号）
        /// </summary>
        [ObservableProperty]
        public partial int Index { get; set; }

        /// <summary>
        /// 标记左上角 X 坐标（原图像素）
        /// </summary>
        [ObservableProperty]
        public partial double X { get; set; }

        /// <summary>
        /// 标记左上角 Y 坐标（原图像素）
        /// </summary>
        [ObservableProperty]
        public partial double Y { get; set; }

        /// <summary>
        /// 标记宽度（原图像素）
        /// </summary>
        [ObservableProperty]
        public partial double Width { get; set; }

        /// <summary>
        /// 标记高度（原图像素）
        /// </summary>
        [ObservableProperty]
        public partial double Height { get; set; }

        /// <summary>
        /// 是否已被人工确认
        /// </summary>
        [ObservableProperty]
        public partial bool IsConfirmed { get; set; }

        /// <summary>
        /// 边框粗细（默认 0.2）
        /// </summary>
        [ObservableProperty]
        public partial double BorderThickness { get; set; } = 0.2;

        /// <summary>
        /// 边框颜色画刷
        /// </summary>
        [ObservableProperty]
        public partial Brush BorderBrush { get; set; } = Brushes.Orange;

        /// <summary>
        /// 边框线条样式（实线、虚线、点线等）
        /// </summary>
        [ObservableProperty]
        public partial DashStyle? BorderDashStyle { get; set; } = DashStyles.Solid;

        /// <summary>
        /// 填充背景颜色画刷
        /// </summary>
        [ObservableProperty]
        public partial Brush Background { get; set; } = Brushes.Transparent;

        /// <summary>
        /// 获取标记的中心点
        /// </summary>
        public Point Center => new(X + Width / 2, Y + Height / 2);

        /// <summary>
        /// 获取标记的包围盒
        /// </summary>
        public Rect Bounds => new(X, Y, Width, Height);
    }
}