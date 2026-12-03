using System;
using System.Collections;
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

        public ZeroMarkPanel() { }

        /// <summary>
        /// 当画布产生新的标记时触发（供外部 ViewModel 捕获并处理）
        /// </summary>
        public event EventHandler<MarkItem>? MarkCreated;

        #region 依赖属性

        public static readonly DependencyProperty SelectedTagBrushProperty =
            DependencyProperty.Register("SelectedTagBrush", typeof(Brush), typeof(ZeroMarkPanel), new PropertyMetadata(Brushes.LimeGreen));
        public Brush SelectedTagBrush { get => (Brush)GetValue(SelectedTagBrushProperty); set => SetValue(SelectedTagBrushProperty, value); }

        public static readonly DependencyProperty IsShowToolbarProperty =
            DependencyProperty.Register("IsShowToolbar", typeof(bool), typeof(ZeroMarkPanel), new PropertyMetadata(true));
        public bool IsShowToolbar { get => (bool)GetValue(IsShowToolbarProperty); set => SetValue(IsShowToolbarProperty, value); }

        public static readonly DependencyProperty IsShowTagBarProperty =
            DependencyProperty.Register("IsShowTagBar", typeof(bool), typeof(ZeroMarkPanel), new PropertyMetadata(true));
        public bool IsShowTagBar { get => (bool)GetValue(IsShowTagBarProperty); set => SetValue(IsShowTagBarProperty, value); }

        public static readonly DependencyProperty ToolbarHorizontalAlignmentProperty =
            DependencyProperty.Register("ToolbarHorizontalAlignment", typeof(HorizontalAlignment), typeof(ZeroMarkPanel), new PropertyMetadata(HorizontalAlignment.Left));
        public HorizontalAlignment ToolbarHorizontalAlignment { get => (HorizontalAlignment)GetValue(ToolbarHorizontalAlignmentProperty); set => SetValue(ToolbarHorizontalAlignmentProperty, value); }

        public static readonly DependencyProperty ToolbarVerticalAlignmentProperty =
            DependencyProperty.Register("ToolbarVerticalAlignment", typeof(VerticalAlignment), typeof(ZeroMarkPanel), new PropertyMetadata(VerticalAlignment.Top));
        public VerticalAlignment ToolbarVerticalAlignment { get => (VerticalAlignment)GetValue(ToolbarVerticalAlignmentProperty); set => SetValue(ToolbarVerticalAlignmentProperty, value); }

        public static readonly DependencyProperty MarksProperty =
            DependencyProperty.Register("Marks", typeof(IEnumerable), typeof(ZeroMarkPanel), new PropertyMetadata(null, OnMarksPropertyChanged));
        public IEnumerable? Marks { get => (IEnumerable?)GetValue(MarksProperty); set => SetValue(MarksProperty, value); }

        public static readonly DependencyProperty MarkItemTemplateProperty =
            DependencyProperty.Register("MarkItemTemplate", typeof(DataTemplate), typeof(ZeroMarkPanel), new PropertyMetadata(null, OnMarksPropertyChanged));
        public DataTemplate? MarkItemTemplate { get => (DataTemplate?)GetValue(MarkItemTemplateProperty); set => SetValue(MarkItemTemplateProperty, value); }

        public static readonly DependencyProperty TagsProperty =
            DependencyProperty.Register("Tags", typeof(IEnumerable), typeof(ZeroMarkPanel), new PropertyMetadata(null));
        public IEnumerable? Tags { get => (IEnumerable?)GetValue(TagsProperty); set => SetValue(TagsProperty, value); }

        public static readonly DependencyProperty TagTemplateProperty =
            DependencyProperty.Register("TagTemplate", typeof(DataTemplate), typeof(ZeroMarkPanel), new PropertyMetadata(null));
        public DataTemplate? TagTemplate { get => (DataTemplate?)GetValue(TagTemplateProperty); set => SetValue(TagTemplateProperty, value); }

        public static readonly DependencyProperty SelectedMarkProperty =
            DependencyProperty.Register("SelectedMark", typeof(MarkItem), typeof(ZeroMarkPanel), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));
        public MarkItem? SelectedMark { get => (MarkItem?)GetValue(SelectedMarkProperty); set => SetValue(SelectedMarkProperty, value); }

        public static readonly DependencyProperty SelectedTagProperty =
            DependencyProperty.Register("SelectedTag", typeof(object), typeof(ZeroMarkPanel), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));
        public object? SelectedTag { get => GetValue(SelectedTagProperty); set => SetValue(SelectedTagProperty, value); }

        /// <summary>
        /// 当前画布操作模式
        /// </summary>
        public static readonly DependencyProperty CanvasModeProperty =
            DependencyProperty.Register("CanvasMode", typeof(MarkCanvasMode), typeof(ZeroMarkPanel),
                new FrameworkPropertyMetadata(MarkCanvasMode.Select, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnCanvasModeChanged));

        public MarkCanvasMode CanvasMode
        {
            get { return (MarkCanvasMode)GetValue(CanvasModeProperty); }
            set { SetValue(CanvasModeProperty, value); }
        }

        public static readonly DependencyProperty ImageSourceProperty =
            DependencyProperty.Register("ImageSource", typeof(ImageSource), typeof(ZeroMarkPanel), new PropertyMetadata(null));
        public ImageSource? ImageSource { get => (ImageSource?)GetValue(ImageSourceProperty); set => SetValue(ImageSourceProperty, value); }

        public static readonly DependencyProperty ImageWidthProperty =
            DependencyProperty.Register("ImageWidth", typeof(double), typeof(ZeroMarkPanel), new PropertyMetadata(0d));
        public double ImageWidth { get => (double)GetValue(ImageWidthProperty); set => SetValue(ImageWidthProperty, value); }

        public static readonly DependencyProperty ImageHeightProperty =
            DependencyProperty.Register("ImageHeight", typeof(double), typeof(ZeroMarkPanel), new PropertyMetadata(0d));
        public double ImageHeight { get => (double)GetValue(ImageHeightProperty); set => SetValue(ImageHeightProperty, value); }

        public static readonly DependencyProperty ShowTagTextProperty =
            DependencyProperty.Register("ShowTagText", typeof(bool), typeof(ZeroMarkPanel), new PropertyMetadata(true));
        public bool ShowTagText { get => (bool)GetValue(ShowTagTextProperty); set => SetValue(ShowTagTextProperty, value); }

        public static readonly DependencyProperty ShowIndexProperty =
            DependencyProperty.Register("ShowIndex", typeof(bool), typeof(ZeroMarkPanel), new PropertyMetadata(false));
        public bool ShowIndex { get => (bool)GetValue(ShowIndexProperty); set => SetValue(ShowIndexProperty, value); }

        public static readonly DependencyProperty ShowIdProperty =
            DependencyProperty.Register("ShowId", typeof(bool), typeof(ZeroMarkPanel), new PropertyMetadata(false));
        public bool ShowId { get => (bool)GetValue(ShowIdProperty); set => SetValue(ShowIdProperty, value); }

        public static readonly DependencyProperty FontSizeProperty =
            DependencyProperty.Register("FontSize", typeof(double), typeof(ZeroMarkPanel), new PropertyMetadata(12d));
        public double FontSize { get => (double)GetValue(FontSizeProperty); set => SetValue(FontSizeProperty, value); }

        public static readonly DependencyProperty TextBackgroundProperty =
            DependencyProperty.Register("TextBackground", typeof(Brush), typeof(ZeroMarkPanel), new PropertyMetadata(Brushes.Transparent));
        public Brush TextBackground { get => (Brush)GetValue(TextBackgroundProperty); set => SetValue(TextBackgroundProperty, value); }

        public static readonly DependencyProperty DeleteCommandProperty =
            DependencyProperty.Register("DeleteCommand", typeof(ICommand), typeof(ZeroMarkPanel), new PropertyMetadata(null));
        public ICommand? DeleteCommand { get => (ICommand?)GetValue(DeleteCommandProperty); set => SetValue(DeleteCommandProperty, value); }

        #endregion

        #region 内部字段与回调

        private ItemsControl? _marksHost;
        private ZeroMarkCanvas? _canvas;

        private static void OnMarksPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var panel = (ZeroMarkPanel)d;
            panel.UpdateMarksHost();
        }

        private void UpdateMarksHost()
        {
            if (_marksHost == null) return;
            _marksHost.ItemsSource = Marks;
            if (MarkItemTemplate != null)
                _marksHost.ItemTemplate = MarkItemTemplate;
        }

        private static void OnCanvasModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var panel = (ZeroMarkPanel)d;
            var newMode = (MarkCanvasMode)e.NewValue;

            if (panel._canvas != null)
            {
                panel._canvas.CanvasMode = newMode;
                panel._canvas.Focus();
            }

            if (newMode == MarkCanvasMode.Delete)
            {
                var targetMark = panel._canvas?.SelectedMark;
                if (targetMark != null)
                {
                    if (panel.DeleteCommand?.CanExecute(targetMark) == true)
                        panel.DeleteCommand.Execute(targetMark);
                    else if (panel.Marks is IList list && list.Contains(targetMark))
                        list.Remove(targetMark);

                    if (panel._canvas != null) panel._canvas.SelectedMark = null;
                    panel.SelectedMark = null;
                }

                // 删除后切回选择模式
                panel.CanvasMode = MarkCanvasMode.Select;
            }
        }

        #endregion

        #region 重写与事件

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            _canvas = GetTemplateChild("PART_Canvas") as ZeroMarkCanvas;
            _marksHost = GetTemplateChild("PART_MarksHost") as ItemsControl;

            if (_marksHost != null)
            {
                UpdateMarksHost();
                ((INotifyCollectionChanged)_marksHost.Items).CollectionChanged += MarksHost_CollectionChanged;
            }

            if (_canvas != null)
            {
                _canvas.SetBinding(ZeroMarkCanvas.SelectedMarkProperty, new Binding("SelectedMark") { Source = this, Mode = BindingMode.TwoWay });
                _canvas.SetBinding(ZeroMarkCanvas.SelectedTagProperty, new Binding("SelectedTag") { Source = this, Mode = BindingMode.TwoWay });
                _canvas.SetBinding(ZeroMarkCanvas.SelectedTagBrushProperty, new Binding("SelectedTagBrush") { Source = this });
                _canvas.SetBinding(ZeroMarkCanvas.ImageSourceProperty, new Binding("ImageSource") { Source = this });

                _canvas.SetBinding(ZeroMarkCanvas.ShowTagTextProperty, new Binding("ShowTagText") { Source = this });
                _canvas.SetBinding(ZeroMarkCanvas.ShowIndexProperty, new Binding("ShowIndex") { Source = this });
                _canvas.SetBinding(ZeroMarkCanvas.ShowIdProperty, new Binding("ShowId") { Source = this });
                _canvas.SetBinding(ZeroMarkCanvas.FontSizeProperty, new Binding("FontSize") { Source = this });
                _canvas.SetBinding(ZeroMarkCanvas.TextBackgroundProperty, new Binding("TextBackground") { Source = this });

                // 画布状态绑定（通过 CanvasMode 驱动）
                _canvas.SetBinding(ZeroMarkCanvas.CanvasModeProperty, new Binding("CanvasMode") { Source = this, Mode = BindingMode.TwoWay });

                _canvas.MarkCreated += (s, mark) => MarkCreated?.Invoke(this, mark);
            }

            // === 工具栏按钮事件（仅保留缩放相关，其余模式已由 RadioButton 绑定驱动） ===
            if (GetTemplateChild("PART_FitToScreenBtn") is ButtonBase btnFit)
                btnFit.Click += (_, _) => _canvas?.FitToScreen();

            if (GetTemplateChild("PART_ZoomInBtn") is ButtonBase btnZoomIn)
                btnZoomIn.Click += (_, _) => _canvas?.ZoomIn();

            if (GetTemplateChild("PART_ZoomOutBtn") is ButtonBase btnZoomOut)
                btnZoomOut.Click += (_, _) => _canvas?.ZoomOut();
        }

        private void MarksHost_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (_canvas == null) return;
            var internalMarks = _marksHost.Items.OfType<MarkItem>().ToList();
            _canvas.Marks = internalMarks;
        }

        #endregion
    }
}