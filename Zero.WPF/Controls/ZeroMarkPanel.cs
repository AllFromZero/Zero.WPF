using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using Zero.WPF.Core.Enums;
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

        #region Events

        /// <summary>
        /// 当画布产生新的标记时触发（供外部 ViewModel 捕获并处理）。
        /// </summary>
        public event EventHandler<MarkItem>? MarkCreated;

        #endregion

        #region Dependency Properties

        /// <summary>
        /// 选中标签画刷属性委托。
        /// </summary>
        public static readonly DependencyProperty SelectedTagBrushProperty =
            DependencyProperty.Register(nameof(SelectedTagBrush), typeof(Brush), typeof(ZeroMarkPanel), new PropertyMetadata(Brushes.LimeGreen));

        /// <summary>
        /// 获取或设置选中标签画刷。
        /// </summary>
        public Brush SelectedTagBrush
        {
            get => (Brush)GetValue(SelectedTagBrushProperty);
            set => SetValue(SelectedTagBrushProperty, value);
        }

        /// <summary>
        /// 是否显示工具栏属性委托。
        /// </summary>
        public static readonly DependencyProperty IsShowToolbarProperty =
            DependencyProperty.Register(nameof(IsShowToolbar), typeof(bool), typeof(ZeroMarkPanel), new PropertyMetadata(true));

        /// <summary>
        /// 获取或设置是否显示工具栏。
        /// </summary>
        public bool IsShowToolbar
        {
            get => (bool)GetValue(IsShowToolbarProperty);
            set => SetValue(IsShowToolbarProperty, value);
        }

        /// <summary>
        /// 是否显示标签栏属性委托。
        /// </summary>
        public static readonly DependencyProperty IsShowTagBarProperty =
            DependencyProperty.Register(nameof(IsShowTagBar), typeof(bool), typeof(ZeroMarkPanel), new PropertyMetadata(true));

        /// <summary>
        /// 获取或设置是否显示标签栏。
        /// </summary>
        public bool IsShowTagBar
        {
            get => (bool)GetValue(IsShowTagBarProperty);
            set => SetValue(IsShowTagBarProperty, value);
        }

        /// <summary>
        /// 工具栏水平对齐方式属性委托。
        /// </summary>
        public static readonly DependencyProperty ToolbarHorizontalAlignmentProperty =
            DependencyProperty.Register(nameof(ToolbarHorizontalAlignment), typeof(HorizontalAlignment), typeof(ZeroMarkPanel), new PropertyMetadata(HorizontalAlignment.Left));

        /// <summary>
        /// 获取或设置工具栏水平对齐方式。
        /// </summary>
        public HorizontalAlignment ToolbarHorizontalAlignment
        {
            get => (HorizontalAlignment)GetValue(ToolbarHorizontalAlignmentProperty);
            set => SetValue(ToolbarHorizontalAlignmentProperty, value);
        }

        /// <summary>
        /// 工具栏垂直对齐方式属性委托。
        /// </summary>
        public static readonly DependencyProperty ToolbarVerticalAlignmentProperty =
            DependencyProperty.Register(nameof(ToolbarVerticalAlignment), typeof(VerticalAlignment), typeof(ZeroMarkPanel), new PropertyMetadata(VerticalAlignment.Top));

        /// <summary>
        /// 获取或设置工具栏垂直对齐方式。
        /// </summary>
        public VerticalAlignment ToolbarVerticalAlignment
        {
            get => (VerticalAlignment)GetValue(ToolbarVerticalAlignmentProperty);
            set => SetValue(ToolbarVerticalAlignmentProperty, value);
        }

        /// <summary>
        /// 标记集合属性委托。
        /// </summary>
        public static readonly DependencyProperty MarksProperty =
            DependencyProperty.Register(nameof(Marks), typeof(IEnumerable), typeof(ZeroMarkPanel), new PropertyMetadata(null, OnMarksPropertyChanged));

        /// <summary>
        /// 获取或设置标记集合。
        /// </summary>
        public IEnumerable? Marks
        {
            get => (IEnumerable?)GetValue(MarksProperty);
            set => SetValue(MarksProperty, value);
        }

        /// <summary>
        /// 标记模板属性委托。
        /// </summary>
        public static readonly DependencyProperty MarkItemTemplateProperty =
            DependencyProperty.Register(nameof(MarkItemTemplate), typeof(DataTemplate), typeof(ZeroMarkPanel), new PropertyMetadata(null, OnMarksPropertyChanged));

        /// <summary>
        /// 获取或设置标记模板。
        /// </summary>
        public DataTemplate? MarkItemTemplate
        {
            get => (DataTemplate?)GetValue(MarkItemTemplateProperty);
            set => SetValue(MarkItemTemplateProperty, value);
        }

        /// <summary>
        /// 标签集合属性委托。
        /// </summary>
        public static readonly DependencyProperty TagsProperty =
            DependencyProperty.Register(nameof(Tags), typeof(IEnumerable), typeof(ZeroMarkPanel), new PropertyMetadata(null));

        /// <summary>
        /// 获取或设置标签集合。
        /// </summary>
        public IEnumerable? Tags
        {
            get => (IEnumerable?)GetValue(TagsProperty);
            set => SetValue(TagsProperty, value);
        }

        /// <summary>
        /// 标签模板属性委托。
        /// </summary>
        public static readonly DependencyProperty TagTemplateProperty =
            DependencyProperty.Register(nameof(TagTemplate), typeof(DataTemplate), typeof(ZeroMarkPanel), new PropertyMetadata(null));

        /// <summary>
        /// 获取或设置标签模板。
        /// </summary>
        public DataTemplate? TagTemplate
        {
            get => (DataTemplate?)GetValue(TagTemplateProperty);
            set => SetValue(TagTemplateProperty, value);
        }

        /// <summary>
        /// 当前选中标记属性委托。
        /// </summary>
        public static readonly DependencyProperty SelectedMarkProperty =
            DependencyProperty.Register(nameof(SelectedMark), typeof(MarkItem), typeof(ZeroMarkPanel),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        /// <summary>
        /// 获取或设置当前选中标记。
        /// </summary>
        public MarkItem? SelectedMark
        {
            get => (MarkItem?)GetValue(SelectedMarkProperty);
            set => SetValue(SelectedMarkProperty, value);
        }

        /// <summary>
        /// 当前选中的标签属性委托。
        /// </summary>
        public static readonly DependencyProperty SelectedTagProperty =
            DependencyProperty.Register(nameof(SelectedTag), typeof(object), typeof(ZeroMarkPanel),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        /// <summary>
        /// 获取或设置当前选中的标签。
        /// </summary>
        public object? SelectedTag
        {
            get => GetValue(SelectedTagProperty);
            set => SetValue(SelectedTagProperty, value);
        }

        /// <summary>
        /// 当前画布操作模式属性委托。
        /// </summary>
        public static readonly DependencyProperty CanvasModeProperty =
            DependencyProperty.Register(nameof(CanvasMode), typeof(MarkCanvasMode), typeof(ZeroMarkPanel),
                new FrameworkPropertyMetadata(MarkCanvasMode.Pan, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnCanvasModeChanged));

        /// <summary>
        /// 获取或设置当前画布操作模式。
        /// </summary>
        public MarkCanvasMode CanvasMode
        {
            get => (MarkCanvasMode)GetValue(CanvasModeProperty);
            set => SetValue(CanvasModeProperty, value);
        }

        /// <summary>
        /// 底图属性委托。
        /// </summary>
        public static readonly DependencyProperty ImageSourceProperty =
            DependencyProperty.Register(nameof(ImageSource), typeof(ImageSource), typeof(ZeroMarkPanel), new PropertyMetadata(null));

        /// <summary>
        /// 获取或设置底图。
        /// </summary>
        public ImageSource? ImageSource
        {
            get => (ImageSource?)GetValue(ImageSourceProperty);
            set => SetValue(ImageSourceProperty, value);
        }

        /// <summary>
        /// 底图宽度属性委托。
        /// </summary>
        public static readonly DependencyProperty ImageWidthProperty =
            DependencyProperty.Register(nameof(ImageWidth), typeof(double), typeof(ZeroMarkPanel), new PropertyMetadata(0d));

        /// <summary>
        /// 获取或设置底图宽度。
        /// </summary>
        public double ImageWidth
        {
            get => (double)GetValue(ImageWidthProperty);
            set => SetValue(ImageWidthProperty, value);
        }

        /// <summary>
        /// 底图高度属性委托。
        /// </summary>
        public static readonly DependencyProperty ImageHeightProperty =
            DependencyProperty.Register(nameof(ImageHeight), typeof(double), typeof(ZeroMarkPanel), new PropertyMetadata(0d));

        /// <summary>
        /// 获取或设置底图高度。
        /// </summary>
        public double ImageHeight
        {
            get => (double)GetValue(ImageHeightProperty);
            set => SetValue(ImageHeightProperty, value);
        }

        /// <summary>
        /// 是否显示标签文本属性委托。
        /// </summary>
        public static readonly DependencyProperty ShowTagTextProperty =
            DependencyProperty.Register(nameof(ShowTagText), typeof(bool), typeof(ZeroMarkPanel), new PropertyMetadata(true));

        /// <summary>
        /// 获取或设置是否显示标签文本。
        /// </summary>
        public bool ShowTagText
        {
            get => (bool)GetValue(ShowTagTextProperty);
            set => SetValue(ShowTagTextProperty, value);
        }

        /// <summary>
        /// 是否显示编号属性委托。
        /// </summary>
        public static readonly DependencyProperty ShowIndexProperty =
            DependencyProperty.Register(nameof(ShowIndex), typeof(bool), typeof(ZeroMarkPanel), new PropertyMetadata(false));

        /// <summary>
        /// 获取或设置是否显示编号。
        /// </summary>
        public bool ShowIndex
        {
            get => (bool)GetValue(ShowIndexProperty);
            set => SetValue(ShowIndexProperty, value);
        }

        /// <summary>
        /// 是否显示ID属性委托。
        /// </summary>
        public static readonly DependencyProperty ShowIdProperty =
            DependencyProperty.Register(nameof(ShowId), typeof(bool), typeof(ZeroMarkPanel), new PropertyMetadata(false));

        /// <summary>
        /// 获取或设置是否显示ID。
        /// </summary>
        public bool ShowId
        {
            get => (bool)GetValue(ShowIdProperty);
            set => SetValue(ShowIdProperty, value);
        }

        /// <summary>
        /// 文本背景色属性委托。
        /// </summary>
        public static readonly DependencyProperty TextBackgroundProperty =
            DependencyProperty.Register(nameof(TextBackground), typeof(Brush), typeof(ZeroMarkPanel), new PropertyMetadata(Brushes.Transparent));

        /// <summary>
        /// 获取或设置文本背景色。
        /// </summary>
        public Brush TextBackground
        {
            get => (Brush)GetValue(TextBackgroundProperty);
            set => SetValue(TextBackgroundProperty, value);
        }

        /// <summary>
        /// 删除命令属性委托。
        /// </summary>
        public static readonly DependencyProperty DeleteCommandProperty =
            DependencyProperty.Register(nameof(DeleteCommand), typeof(ICommand), typeof(ZeroMarkPanel), new PropertyMetadata(null));

        /// <summary>
        /// 获取或设置删除命令。
        /// </summary>
        public ICommand? DeleteCommand
        {
            get => (ICommand?)GetValue(DeleteCommandProperty);
            set => SetValue(DeleteCommandProperty, value);
        }

        #endregion

        #region Internal Fields

        /// <summary>
        /// 隐藏的宿主 ItemsControl，用于将业务数据转换为 MarkItem 集合。
        /// </summary>
        private ItemsControl? _marksHost;

        /// <summary>
        /// 底层的核心画布。
        /// </summary>
        private ZeroMarkCanvas? _canvas;

        #endregion

        #region Property Callbacks

        /// <summary>
        /// 标记集合或模板属性变更回调，同步更新隐藏宿主的数据源。
        /// </summary>
        private static void OnMarksPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ZeroMarkPanel panel)
                panel.UpdateMarksHost();
        }

        /// <summary>
        /// 更新隐藏宿主的绑定源与模板。
        /// </summary>
        private void UpdateMarksHost()
        {
            if (_marksHost is null) return;

            _marksHost.ItemsSource = Marks;
            if (MarkItemTemplate is not null)
                _marksHost.ItemTemplate = MarkItemTemplate;
        }

        /// <summary>
        /// 操作模式变更回调，同步画布状态并处理删除逻辑。
        /// </summary>
        private static void OnCanvasModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not ZeroMarkPanel panel) return;

            var newMode = (MarkCanvasMode)e.NewValue;

            if (panel._canvas is not null)
            {
                panel._canvas.CanvasMode = newMode;
                panel._canvas.Focus();
            }

            if (newMode == MarkCanvasMode.Delete)
            {
                var targetMark = panel._canvas?.SelectedMark;
                if (targetMark is not null)
                {
                    if (panel.DeleteCommand?.CanExecute(targetMark) == true)
                        panel.DeleteCommand.Execute(targetMark);
                    else if (panel.Marks is ObservableCollection<MarkItem> markItems && markItems.Contains(targetMark))
                        markItems.Remove(targetMark);
                    else if (panel.Marks is IList list && list.Contains(targetMark))
                        list.Remove(targetMark);

                    if (panel._canvas is not null) panel._canvas.SelectedMark = null;
                    panel.SelectedMark = null;
                }

                // 删除完成后，自动切回选择模式
                panel.CanvasMode = MarkCanvasMode.Select;
            }
        }

        #endregion

        #region Template Overrides

        /// <inheritdoc/>
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            _canvas = GetTemplateChild("PART_Canvas") as ZeroMarkCanvas;
            _marksHost = GetTemplateChild("PART_MarksHost") as ItemsControl;

            if (_marksHost is not null)
            {
                UpdateMarksHost();
                ((INotifyCollectionChanged)_marksHost.Items).CollectionChanged += MarksHost_CollectionChanged;
            }

            if (_canvas is not null)
            {
                _canvas.SetBinding(ZeroMarkCanvas.SelectedMarkProperty, new Binding(nameof(SelectedMark)) { Source = this, Mode = BindingMode.TwoWay });
                _canvas.SetBinding(ZeroMarkCanvas.SelectedTagProperty, new Binding(nameof(SelectedTag)) { Source = this, Mode = BindingMode.TwoWay });
                _canvas.SetBinding(ZeroMarkCanvas.SelectedTagBrushProperty, new Binding(nameof(SelectedTagBrush)) { Source = this });
                _canvas.SetBinding(ZeroMarkCanvas.ImageSourceProperty, new Binding(nameof(ImageSource)) { Source = this });

                _canvas.SetBinding(ZeroMarkCanvas.ShowTagTextProperty, new Binding(nameof(ShowTagText)) { Source = this });
                _canvas.SetBinding(ZeroMarkCanvas.ShowIndexProperty, new Binding(nameof(ShowIndex)) { Source = this });
                _canvas.SetBinding(ZeroMarkCanvas.ShowIdProperty, new Binding(nameof(ShowId)) { Source = this });
                _canvas.SetBinding(ZeroMarkCanvas.FontSizeProperty, new Binding(nameof(FontSize)) { Source = this });
                _canvas.SetBinding(ZeroMarkCanvas.TextBackgroundProperty, new Binding(nameof(TextBackground)) { Source = this });

                _canvas.SetBinding(ZeroMarkCanvas.CanvasModeProperty, new Binding(nameof(CanvasMode)) { Source = this, Mode = BindingMode.TwoWay });

                if (Marks is IEnumerable<MarkItem> directMarks)
                {
                    // 如果是MarkItem，直接给画布，完全不走隐藏宿主转换！实现 UI 和 ViewModel 数据直连
                    _canvas.Marks = directMarks;
                }
                _canvas.MarkCreated += (_, mark) => MarkCreated?.Invoke(this, mark);
            }

            if (GetTemplateChild("PART_FitToScreenBtn") is ButtonBase btnFit)
                btnFit.Click += (_, _) => _canvas?.FitToScreen();

            if (GetTemplateChild("PART_ZoomInBtn") is ButtonBase btnZoomIn)
                btnZoomIn.Click += (_, _) => _canvas?.ZoomIn();

            if (GetTemplateChild("PART_ZoomOutBtn") is ButtonBase btnZoomOut)
                btnZoomOut.Click += (_, _) => _canvas?.ZoomOut();
        }

        #endregion

        #region Event Handlers

        /// <summary>
        /// 隐藏宿主的集合变更时触发，提取出生成的 MarkItem 并赋给底层画布。
        /// </summary>
        private void MarksHost_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (_canvas is null) return;
            
            if (Marks is IEnumerable<MarkItem>) return;

            var internalMarks = _marksHost?.Items.OfType<MarkItem>().ToList() ?? [];
            _canvas.Marks = internalMarks;
        }

        #endregion
    }
}