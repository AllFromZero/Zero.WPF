using System.Collections;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using Zero.WPF.Models;

namespace Zero.WPF.Controls
{
    /// <summary>
    /// 自定义标注组合面板，集成了标签平铺、悬浮工具栏与高性能画布。
    /// </summary>
    public partial class ZeroMarkPanel : Control
    {
        static ZeroMarkPanel()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ZeroMarkPanel), new FrameworkPropertyMetadata(typeof(ZeroMarkPanel)));
        }

        /// <summary>
        /// 初始化 <see cref="ZeroMarkPanel"/> 类的新实例。
        /// </summary>
        public ZeroMarkPanel() { }

        #region 布局与显示依赖属性

        /// <summary>
        /// 是否显示操作工具栏属性委托
        /// </summary>
        public static readonly DependencyProperty IsShowToolbarProperty =
            DependencyProperty.Register("IsShowToolbar", typeof(bool), typeof(ZeroMarkPanel), new PropertyMetadata(true));

        /// <summary>
        /// 是否显示操作工具栏
        /// </summary>
        [Bindable(true)]
        [Category("Appearance")]
        public bool IsShowToolbar
        {
            get { return (bool)GetValue(IsShowToolbarProperty); }
            set { SetValue(IsShowToolbarProperty, value); }
        }

        /// <summary>
        /// 是否显示顶部的标签平铺区属性委托
        /// </summary>
        public static readonly DependencyProperty IsShowTagBarProperty =
            DependencyProperty.Register("IsShowTagBar", typeof(bool), typeof(ZeroMarkPanel), new PropertyMetadata(true));

        /// <summary>
        /// 是否显示顶部的标签平铺区
        /// </summary>
        [Bindable(true)]
        [Category("Appearance")]
        public bool IsShowTagBar
        {
            get { return (bool)GetValue(IsShowTagBarProperty); }
            set { SetValue(IsShowTagBarProperty, value); }
        }

        /// <summary>
        /// 工具栏水平对齐方式属性委托
        /// </summary>
        public static readonly DependencyProperty ToolbarHorizontalAlignmentProperty =
            DependencyProperty.Register("ToolbarHorizontalAlignment", typeof(HorizontalAlignment), typeof(ZeroMarkPanel), new PropertyMetadata(HorizontalAlignment.Left));

        /// <summary>
        /// 工具栏水平对齐方式
        /// </summary>
        [Bindable(true)]
        [Category("Layout")]
        public HorizontalAlignment ToolbarHorizontalAlignment
        {
            get { return (HorizontalAlignment)GetValue(ToolbarHorizontalAlignmentProperty); }
            set { SetValue(ToolbarHorizontalAlignmentProperty, value); }
        }

        /// <summary>
        /// 工具栏垂直对齐方式属性委托
        /// </summary>
        public static readonly DependencyProperty ToolbarVerticalAlignmentProperty =
            DependencyProperty.Register("ToolbarVerticalAlignment", typeof(VerticalAlignment), typeof(ZeroMarkPanel), new PropertyMetadata(VerticalAlignment.Top));

        /// <summary>
        /// 工具栏垂直对齐方式
        /// </summary>
        [Bindable(true)]
        [Category("Layout")]
        public VerticalAlignment ToolbarVerticalAlignment
        {
            get { return (VerticalAlignment)GetValue(ToolbarVerticalAlignmentProperty); }
            set { SetValue(ToolbarVerticalAlignmentProperty, value); }
        }

        #endregion

        #region 数据与命令依赖属性

        /// <summary>
        /// 标记集合属性委托
        /// </summary>
        public static readonly DependencyProperty MarksProperty =
            DependencyProperty.Register("Marks", typeof(IEnumerable<MarkItem>), typeof(ZeroMarkPanel), new PropertyMetadata(null));

        /// <summary>
        /// 标记集合属性
        /// </summary>
        [Bindable(true)]
        [Category("Mark")]
        public IEnumerable<MarkItem>? Marks
        {
            get { return (IEnumerable<MarkItem>?)GetValue(MarksProperty); }
            set { SetValue(MarksProperty, value); }
        }

        /// <summary>
        /// 当前选中标记属性委托
        /// </summary>
        public static readonly DependencyProperty SelectedMarkProperty =
            DependencyProperty.Register("SelectedMark", typeof(MarkItem), typeof(ZeroMarkPanel),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        /// <summary>
        /// 当前选中标记属性
        /// </summary>
        [Bindable(true)]
        [Category("Mark")]
        public MarkItem? SelectedMark
        {
            get { return (MarkItem?)GetValue(SelectedMarkProperty); }
            set { SetValue(SelectedMarkProperty, value); }
        }

        /// <summary>
        /// 底图属性委托
        /// </summary>
        public static readonly DependencyProperty ImageSourceProperty =
            DependencyProperty.Register("ImageSource", typeof(ImageSource), typeof(ZeroMarkPanel), new PropertyMetadata(null));

        /// <summary>
        /// 底图属性
        /// </summary>
        [Bindable(true)]
        [Category("Image")]
        public ImageSource? ImageSource
        {
            get { return (ImageSource?)GetValue(ImageSourceProperty); }
            set { SetValue(ImageSourceProperty, value); }
        }

        /// <summary>
        /// 底图宽度属性委托
        /// </summary>
        public static readonly DependencyProperty ImageWidthProperty =
            DependencyProperty.Register("ImageWidth", typeof(double), typeof(ZeroMarkPanel), new PropertyMetadata(0d));

        /// <summary>
        /// 底图宽度属性
        /// </summary>
        [Bindable(true)]
        [Category("Image")]
        public double ImageWidth
        {
            get { return (double)GetValue(ImageWidthProperty); }
            set { SetValue(ImageWidthProperty, value); }
        }

        /// <summary>
        /// 底图高度属性委托
        /// </summary>
        public static readonly DependencyProperty ImageHeightProperty =
            DependencyProperty.Register("ImageHeight", typeof(double), typeof(ZeroMarkPanel), new PropertyMetadata(0d));

        /// <summary>
        /// 底图高度属性
        /// </summary>
        [Bindable(true)]
        [Category("Image")]
        public double ImageHeight
        {
            get { return (double)GetValue(ImageHeightProperty); }
            set { SetValue(ImageHeightProperty, value); }
        }

        /// <summary>
        /// 是否显示 Tag 文本属性委托
        /// </summary>
        public static readonly DependencyProperty ShowTagTextProperty =
            DependencyProperty.Register("ShowTagText", typeof(bool), typeof(ZeroMarkPanel), new PropertyMetadata(true));

        /// <summary>
        /// 是否显示 Tag 文本
        /// </summary>
        [Bindable(true)]
        [Category("Appearance")]
        public bool ShowTagText
        {
            get { return (bool)GetValue(ShowTagTextProperty); }
            set { SetValue(ShowTagTextProperty, value); }
        }

        /// <summary>
        /// 是否显示 Index 序号属性委托
        /// </summary>
        public static readonly DependencyProperty ShowIndexProperty =
            DependencyProperty.Register("ShowIndex", typeof(bool), typeof(ZeroMarkPanel), new PropertyMetadata(false));

        /// <summary>
        /// 是否显示 Index 序号
        /// </summary>
        [Bindable(true)]
        [Category("Appearance")]
        public bool ShowIndex
        {
            get { return (bool)GetValue(ShowIndexProperty); }
            set { SetValue(ShowIndexProperty, value); }
        }

        /// <summary>
        /// 是否显示 Id 属性委托
        /// </summary>
        public static readonly DependencyProperty ShowIdProperty =
            DependencyProperty.Register("ShowId", typeof(bool), typeof(ZeroMarkPanel), new PropertyMetadata(false));

        /// <summary>
        /// 是否显示 Id
        /// </summary>
        [Bindable(true)]
        [Category("Appearance")]
        public bool ShowId
        {
            get { return (bool)GetValue(ShowIdProperty); }
            set { SetValue(ShowIdProperty, value); }
        }

        /// <summary>
        /// 字体大小属性委托
        /// </summary>
        public static readonly DependencyProperty FontSizeProperty =
            DependencyProperty.Register("FontSize", typeof(double), typeof(ZeroMarkPanel), new PropertyMetadata(12d));

        /// <summary>
        /// 字体大小
        /// </summary>
        [Bindable(true)]
        [Category("Appearance")]
        public double FontSize
        {
            get { return (double)GetValue(FontSizeProperty); }
            set { SetValue(FontSizeProperty, value); }
        }

        /// <summary>
        /// 文字背景色画刷属性委托
        /// </summary>
        public static readonly DependencyProperty TextBackgroundProperty =
            DependencyProperty.Register("TextBackground", typeof(Brush), typeof(ZeroMarkPanel), new PropertyMetadata(Brushes.Transparent));

        /// <summary>
        /// 文字背景色画刷
        /// </summary>
        [Bindable(true)]
        [Category("Appearance")]
        public Brush TextBackground
        {
            get { return (Brush)GetValue(TextBackgroundProperty); }
            set { SetValue(TextBackgroundProperty, value); }
        }

        /// <summary>
        /// 标签集合属性委托
        /// </summary>
        public static readonly DependencyProperty TagsProperty =
            DependencyProperty.Register("Tags", typeof(IEnumerable), typeof(ZeroMarkPanel), new PropertyMetadata(null));

        /// <summary>
        /// 标签集合属性
        /// </summary>
        [Bindable(true)]
        [Category("Appearance")]
        public IEnumerable? Tags
        {
            get { return (IEnumerable?)GetValue(TagsProperty); }
            set { SetValue(TagsProperty, value); }
        }

        /// <summary>
        /// 标签数据模板属性委托
        /// </summary>
        public static readonly DependencyProperty TagTemplateProperty =
            DependencyProperty.Register("TagTemplate", typeof(DataTemplate), typeof(ZeroMarkPanel), new PropertyMetadata(null));

        /// <summary>
        /// 标签数据模板（用于自定义显示）
        /// </summary>
        [Bindable(true)]
        [Category("Appearance")]
        public DataTemplate? TagTemplate
        {
            get { return (DataTemplate?)GetValue(TagTemplateProperty); }
            set { SetValue(TagTemplateProperty, value); }
        }

        /// <summary>
        /// 当前选中的标签属性委托
        /// </summary>
        public static readonly DependencyProperty SelectedTagProperty =
            DependencyProperty.Register("SelectedTag", typeof(object), typeof(ZeroMarkPanel), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        /// <summary>
        /// 当前选中的标签
        /// </summary>
        [Bindable(true)]
        [Category("Mark")]
        public object? SelectedTag
        {
            get { return GetValue(SelectedTagProperty); }
            set { SetValue(SelectedTagProperty, value); }
        }

        /// <summary>
        /// 画布是否处于添加标记模式属性委托
        /// </summary>
        public static readonly DependencyProperty IsAddingModeProperty =
            DependencyProperty.Register("IsAddingMode", typeof(bool), typeof(ZeroMarkPanel), new PropertyMetadata(false));

        /// <summary>
        /// 画布是否处于添加标记模式
        /// </summary>
        [Bindable(true)]
        [Category("Mark")]
        public bool IsAddingMode
        {
            get { return (bool)GetValue(IsAddingModeProperty); }
            set { SetValue(IsAddingModeProperty, value); }
        }

        /// <summary>
        /// 画布是否处于手形平移模式属性委托
        /// </summary>
        public static readonly DependencyProperty IsPanModeProperty =
            DependencyProperty.Register("IsPanMode", typeof(bool), typeof(ZeroMarkPanel), new PropertyMetadata(false));

        /// <summary>
        /// 画布是否处于手形平移模式
        /// </summary>
        [Bindable(true)]
        [Category("Mark")]
        public bool IsPanMode
        {
            get { return (bool)GetValue(IsPanModeProperty); }
            set { SetValue(IsPanModeProperty, value); }
        }

        /// <summary>
        /// 删除命令属性委托
        /// </summary>
        public static readonly DependencyProperty DeleteCommandProperty =
            DependencyProperty.Register("DeleteCommand", typeof(ICommand), typeof(ZeroMarkPanel), new PropertyMetadata(null));

        /// <summary>
        /// 删除命令属性
        /// </summary>
        [Bindable(true)]
        [Category("Command")]
        public ICommand? DeleteCommand
        {
            get { return (ICommand?)GetValue(DeleteCommandProperty); }
            set { SetValue(DeleteCommandProperty, value); }
        }

        #endregion

        #region 重写与事件

        /// <summary>
        /// 当控件模板应用时，查找模板内的画布并绑定事件。
        /// </summary>
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            var canvas = GetTemplateChild("PART_Canvas") as ZeroMarkCanvas;

            if (canvas != null)
            {
                // 使用代码强绑定，确保这些状态在内外层完美同步
                canvas.SetBinding(ZeroMarkCanvas.SelectedMarkProperty, new Binding("SelectedMark") { Source = this, Mode = BindingMode.TwoWay });
                canvas.SetBinding(ZeroMarkCanvas.SelectedTagProperty, new Binding("SelectedTag") { Source = this, Mode = BindingMode.TwoWay });
                canvas.SetBinding(ZeroMarkCanvas.IsPanModeProperty, new Binding("IsPanMode") { Source = this, Mode = BindingMode.TwoWay });
                canvas.SetBinding(ZeroMarkCanvas.IsAddingModeProperty, new Binding("IsAddingMode") { Source = this, Mode = BindingMode.TwoWay });

                canvas.SetBinding(ZeroMarkCanvas.ShowTagTextProperty, new Binding("ShowTagText") { Source = this });
                canvas.SetBinding(ZeroMarkCanvas.ShowIndexProperty, new Binding("ShowIndex") { Source = this });
                canvas.SetBinding(ZeroMarkCanvas.ShowIdProperty, new Binding("ShowId") { Source = this });
                canvas.SetBinding(ZeroMarkCanvas.FontSizeProperty, new Binding("FontSize") { Source = this });
                canvas.SetBinding(ZeroMarkCanvas.TextBackgroundProperty, new Binding("TextBackground") { Source = this });
            }

            if (GetTemplateChild("PART_FitToScreenBtn") is ButtonBase btnFit)
                btnFit.Click += (_, _) => canvas?.FitToScreen();

            if (GetTemplateChild("PART_ZoomInBtn") is ButtonBase btnZoomIn)
                btnZoomIn.Click += (_, _) => canvas?.ZoomIn();

            if (GetTemplateChild("PART_ZoomOutBtn") is ButtonBase btnZoomOut)
                btnZoomOut.Click += (_, _) => canvas?.ZoomOut();

            // === 手形平移 ===
            if (GetTemplateChild("PART_PanBtn") is ButtonBase btnPan)
            {
                btnPan.Click += (_, _) =>
                {
                    if (canvas != null)
                    {
                        canvas.IsPanMode = !canvas.IsPanMode;
                        canvas.IsAddingMode = false;
                        canvas.Focus();
                    }
                };
            }

            // === 删除 ===
            if (GetTemplateChild("PART_DeleteBtn") is ButtonBase btnDelete)
            {
                btnDelete.Click += (_, _) =>
                {
                    var targetMark = canvas?.SelectedMark;
                    if (targetMark != null)
                    {
                        if (DeleteCommand?.CanExecute(targetMark) == true)
                            DeleteCommand.Execute(targetMark);
                        else if (Marks is IList<MarkItem> list)
                            list.Remove(targetMark);

                        if (canvas != null) canvas.SelectedMark = null;
                        SelectedMark = null;
                    }

                    // 删除后回到常规模式
                    if (canvas != null)
                    {
                        canvas.IsAddingMode = false;
                        canvas.IsPanMode = false;
                        canvas.Focus();
                    }
                };
            }

            // === 添加 ===
            if (GetTemplateChild("PART_AddBtn") is ButtonBase btnAdd)
            {
                btnAdd.Click += (_, _) =>
                {
                    if (canvas != null)
                    {
                        canvas.IsAddingMode = !canvas.IsAddingMode;
                        canvas.IsPanMode = false;
                        canvas.Focus();
                    }
                };
            }
        }

        #endregion
    }
}