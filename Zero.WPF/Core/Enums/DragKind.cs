using System;
using System.Collections.Generic;
using System.Text;

namespace Zero.WPF.Core.Enums
{
    /// <summary>
    /// 拖拽操作的类型
    /// </summary>
    public enum DragKind
    {
        /// <summary>无操作</summary>
        None,
        /// <summary>平移画布</summary>
        Pan,
        /// <summary>移动标记</summary>
        MoveMark,
        /// <summary>左侧缩放</summary>
        ResizeLeft,
        /// <summary>右侧缩放</summary>
        ResizeRight,
        /// <summary>顶部缩放</summary>
        ResizeTop,
        /// <summary>底部缩放</summary>
        ResizeBottom,
        /// <summary>左上角缩放</summary>
        ResizeTopLeft,
        /// <summary>右上角缩放</summary>
        ResizeTopRight,
        /// <summary>左下角缩放</summary>
        ResizeBottomLeft,
        /// <summary>右下角缩放</summary>
        ResizeBottomRight
    }
}