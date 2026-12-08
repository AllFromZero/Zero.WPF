using CommunityToolkit.Mvvm.ComponentModel;
using System;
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
        public partial double BorderThickness { get; set; } = 1;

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
        /// 原始图片的宽度（用于坐标转换）
        /// </summary>
        public double SourceImageWidth { get; set; }

        /// <summary>
        /// 原始图片的高度（用于坐标转换）
        /// </summary>
        public double SourceImageHeight { get; set; }

        /// <summary>
        /// 相对中心点 X (0~1)，用于 YOLO 导出
        /// </summary>
        public double RelativeCenterX => SourceImageWidth > 0 ? (X + Width / 2) / SourceImageWidth : 0;

        /// <summary>
        /// 相对中心点 Y (0~1)，用于 YOLO 导出
        /// </summary>
        public double RelativeCenterY => SourceImageHeight > 0 ? (Y + Height / 2) / SourceImageHeight : 0;

        /// <summary>
        /// 相对宽度 (0~1)，用于 YOLO 导出
        /// </summary>
        public double RelativeWidth => SourceImageWidth > 0 ? Width / SourceImageWidth : 0;

        /// <summary>
        /// 相对高度 (0~1)，用于 YOLO 导出
        /// </summary>
        public double RelativeHeight => SourceImageHeight > 0 ? Height / SourceImageHeight : 0;

        /// <summary>
        /// 获取标记的中心点（像素）
        /// </summary>
        public Point Center => new(X + Width / 2, Y + Height / 2);

        /// <summary>
        /// 获取标记的包围盒（像素）
        /// </summary>
        public Rect Bounds => new(X, Y, Width, Height);


        /// <summary>
        /// 初始化默认实例
        /// </summary>
        public MarkItem() { }

        /// <summary>
        /// 通过相对比例（YOLO 格式）创建标记
        /// </summary>
        /// <param name="relativeCenterX">中心点 X 比例</param>
        /// <param name="relativeCenterY">中心点 Y 比例</param>
        /// <param name="relativeWidth">宽度比例</param>
        /// <param name="relativeHeight">高度比例</param>
        /// <param name="sourceImageWidth">原图宽度</param>
        /// <param name="sourceImageHeight">原图高度</param>
        /// <param name="tag">标签</param>
        /// <param name="isConfirmed">是否手动修改</param>
        public MarkItem(double relativeCenterX, double relativeCenterY, double relativeWidth, double relativeHeight, double sourceImageWidth, double sourceImageHeight, object? tag = null)
        {
            UpdateByRelative(relativeCenterX, relativeCenterY, relativeWidth, relativeHeight, sourceImageWidth, sourceImageHeight);
            Tag = tag;
        }

        /// <summary>
        /// 更新坐标信息（基于相对比例/YOLO格式）
        /// </summary>
        public void UpdateByRelative(double relativeCenterX, double relativeCenterY, double relativeWidth, double relativeHeight, double sourceImageWidth, double sourceImageHeight)
        {
            SourceImageWidth = sourceImageWidth;
            SourceImageHeight = sourceImageHeight;

            Width = relativeWidth * SourceImageWidth;
            Height = relativeHeight * SourceImageHeight;

            var cx = relativeCenterX * SourceImageWidth;
            var cy = relativeCenterY * SourceImageHeight;

            X = cx - Width / 2;
            Y = cy - Height / 2;
        }

        /// <summary>
        /// 设置当前标记对应的原图尺寸（通常在加载图片时统一调用）
        /// </summary>
        public void SetImageSize(double width, double height)
        {
            SourceImageWidth = width;
            SourceImageHeight = height;
        }
    }
}