using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using Zero.WPF.Core.Enums;
using Zero.WPF.Models;

namespace Zero.WPF.Controls
{
    /// <summary>
    /// 通用标注画布，支持高性能自绘、数据绑定、拖拽缩放、手柄编辑。
    /// </summary>
    public class ZeroMarkCanvas : FrameworkElement
    {
        #region Dependency Properties

        /// <summary>
        /// 标记集合属性委托。
        /// </summary>
        public static readonly DependencyProperty MarksProperty =
            DependencyProperty.Register(nameof(Marks), typeof(IEnumerable<MarkItem>), typeof(ZeroMarkCanvas),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender, OnMarksChanged));

        /// <summary>
        /// 获取或设置标记集合。
        /// </summary>
        public IEnumerable<MarkItem>? Marks
        {
            get => (IEnumerable<MarkItem>?)GetValue(MarksProperty);
            set => SetValue(MarksProperty, value);
        }

        /// <summary>
        /// 当前选中标记属性委托。
        /// </summary>
        public static readonly DependencyProperty SelectedMarkProperty =
            DependencyProperty.Register(nameof(SelectedMark), typeof(MarkItem), typeof(ZeroMarkCanvas),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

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
            DependencyProperty.Register(nameof(SelectedTag), typeof(object), typeof(ZeroMarkCanvas),
                new FrameworkPropertyMetadata(null));

        /// <summary>
        /// 获取或设置当前选中的标签（用于新建标记时赋予 Tag）。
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
            DependencyProperty.Register(nameof(CanvasMode), typeof(MarkCanvasMode), typeof(ZeroMarkCanvas),
                new FrameworkPropertyMetadata(MarkCanvasMode.Select, FrameworkPropertyMetadataOptions.AffectsRender, OnCanvasModeChanged));

        /// <summary>
        /// 获取或设置当前画布操作模式（选择、添加、平移、删除）。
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
            DependencyProperty.Register(nameof(ImageSource), typeof(ImageSource), typeof(ZeroMarkCanvas),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender, OnImageSourceChanged));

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
            DependencyProperty.Register(nameof(ImageWidth), typeof(double), typeof(ZeroMarkCanvas),
                new FrameworkPropertyMetadata(0d, FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>
        /// 获取或设置底图宽度（原图像素）。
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
            DependencyProperty.Register(nameof(ImageHeight), typeof(double), typeof(ZeroMarkCanvas),
                new FrameworkPropertyMetadata(0d, FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>
        /// 获取或设置底图高度（原图像素）。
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
            DependencyProperty.Register(nameof(ShowTagText), typeof(bool), typeof(ZeroMarkCanvas),
                new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender));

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
            DependencyProperty.Register(nameof(ShowIndex), typeof(bool), typeof(ZeroMarkCanvas),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender));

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
            DependencyProperty.Register(nameof(ShowId), typeof(bool), typeof(ZeroMarkCanvas),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>
        /// 获取或设置是否显示ID。
        /// </summary>
        public bool ShowId
        {
            get => (bool)GetValue(ShowIdProperty);
            set => SetValue(ShowIdProperty, value);
        }

        /// <summary>
        /// 字体大小属性委托。
        /// </summary>
        public static readonly DependencyProperty FontSizeProperty =
            DependencyProperty.Register(nameof(FontSize), typeof(double), typeof(ZeroMarkCanvas),
                new FrameworkPropertyMetadata(12d, FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>
        /// 获取或设置字体大小。
        /// </summary>
        public double FontSize
        {
            get => (double)GetValue(FontSizeProperty);
            set => SetValue(FontSizeProperty, value);
        }

        /// <summary>
        /// 字体属性委托。
        /// </summary>
        public static readonly DependencyProperty FontFamilyProperty =
            DependencyProperty.Register(nameof(FontFamily), typeof(FontFamily), typeof(ZeroMarkCanvas),
                new FrameworkPropertyMetadata(new FontFamily("Segoe UI"), FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>
        /// 获取或设置字体。
        /// </summary>
        public FontFamily FontFamily
        {
            get => (FontFamily)GetValue(FontFamilyProperty);
            set => SetValue(FontFamilyProperty, value);
        }

        /// <summary>
        /// 标签选中颜色画刷属性委托。
        /// </summary>
        public static readonly DependencyProperty SelectedTagBrushProperty =
            DependencyProperty.Register(nameof(SelectedTagBrush), typeof(Brush), typeof(ZeroMarkCanvas),
                new PropertyMetadata(Brushes.LimeGreen));

        /// <summary>
        /// 获取或设置标签选中颜色画刷（新建标记时应用）。
        /// </summary>
        public Brush SelectedTagBrush
        {
            get => (Brush)GetValue(SelectedTagBrushProperty);
            set => SetValue(SelectedTagBrushProperty, value);
        }

        /// <summary>
        /// 文本背景色属性委托。
        /// </summary>
        public static readonly DependencyProperty TextBackgroundProperty =
            DependencyProperty.Register(nameof(TextBackground), typeof(Brush), typeof(ZeroMarkCanvas),
                new FrameworkPropertyMetadata(Brushes.Transparent, FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>
        /// 获取或设置文本背景色。
        /// </summary>
        public Brush TextBackground
        {
            get => (Brush)GetValue(TextBackgroundProperty);
            set => SetValue(TextBackgroundProperty, value);
        }

        #endregion

        #region Events

        /// <summary>
        /// 当用户在画布上成功绘制并创建新标记时触发。
        /// </summary>
        public event EventHandler<MarkItem>? MarkCreated;

        #endregion

        #region Internal State

        /// <summary>
        /// 当前视图变换矩阵（用于缩放与平移）。
        /// </summary>
        private Matrix _viewMatrix = Matrix.Identity;

        /// <summary>
        /// 当前视图逆变换矩阵（用于屏幕坐标反算）。
        /// </summary>
        private Matrix _inverseViewMatrix = Matrix.Identity;

        /// <summary>
        /// 拖拽起始时的视图矩阵快照。
        /// </summary>
        private Matrix _viewMatrixStart = Matrix.Identity;

        /// <summary>
        /// 当前拖拽操作类型。
        /// </summary>
        private DragKind _dragKind = DragKind.None;

        /// <summary>
        /// 鼠标按下时的屏幕坐标。
        /// </summary>
        private Point _dragStartScreen;

        /// <summary>
        /// 鼠标按下时的原图像素坐标。
        /// </summary>
        private Point _dragStartPixel;

        /// <summary>
        /// 拖拽起始时的标记包围盒。
        /// </summary>
        private Rect _dragStartBounds;

        /// <summary>
        /// 当前正在被拖拽的标记对象。
        /// </summary>
        private MarkItem? _dragMark;

        /// <summary>
        /// 画框起始的像素坐标。
        /// </summary>
        private Point _drawStartPixel;

        /// <summary>
        /// 是否正在画框（按下并拖拽中）。
        /// </summary>
        private bool _isDrawing;

        /// <summary>
        /// 当前正在绘制的预览矩形。
        /// </summary>
        private Rect _drawRect;

        /// <summary>
        /// 屏幕上的手柄尺寸（像素）。
        /// </summary>
        private const double HandleSizeScreen = 8;

        /// <summary>
        /// 屏幕上的命中容差（像素）。
        /// </summary>
        private const double HitToleranceScreen = 6;

        /// <summary>
        /// 最小框尺寸限制。
        /// </summary>
        private const double MinBoxSize = 4;

        #endregion

        #region Constructor & Callbacks

        /// <summary>
        /// 初始化 <see cref="ZeroMarkCanvas"/> 类的新实例。
        /// </summary>
        public ZeroMarkCanvas()
        {
            Focusable = true;
            ClipToBounds = true;
        }

        /// <summary>
        /// 底图来源变更时的回调，自动获取图片像素尺寸并自适应屏幕。
        /// </summary>
        private static void OnImageSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not ZeroMarkCanvas ctrl || e.NewValue is not ImageSource img) return;

            ctrl.ImageWidth = img.Width;
            ctrl.ImageHeight = img.Height;
            ctrl.Dispatcher.BeginInvoke(new Action(ctrl.FitToScreen), System.Windows.Threading.DispatcherPriority.Loaded);
        }

        /// <summary>
        /// “操作模式”变更时的回调，切换光标样式。
        /// </summary>
        private static void OnCanvasModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not ZeroMarkCanvas ctrl) return;

            ctrl.Cursor = (MarkCanvasMode)e.NewValue switch
            {
                MarkCanvasMode.Add => Cursors.Cross,
                MarkCanvasMode.Pan => Cursors.SizeAll,
                _ => Cursors.Arrow
            };
        }

        /// <summary>
        /// 标记集合依赖属性变更时的回调。
        /// </summary>
        private static void OnMarksChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not ZeroMarkCanvas ctrl) return;

            ctrl.Unsubscribe(e.OldValue as IEnumerable<MarkItem>);
            ctrl.Subscribe(e.NewValue as IEnumerable<MarkItem>);
            ctrl.ReorderIndexes();
            ctrl.InvalidateVisual();
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// 将画布居中放大。
        /// </summary>
        public void ZoomIn() => ZoomAt(new Point(ActualWidth / 2, ActualHeight / 2), 1.2);

        /// <summary>
        /// 将画布居中缩小。
        /// </summary>
        public void ZoomOut() => ZoomAt(new Point(ActualWidth / 2, ActualHeight / 2), 1 / 1.2);

        /// <summary>
        /// 自适应屏幕（将原图完整居中显示）。
        /// </summary>
        public void FitToScreen()
        {
            if (ImageWidth <= 0 || ImageHeight <= 0 || ActualWidth <= 0 || ActualHeight <= 0) return;

            var scaleX = ActualWidth / ImageWidth;
            var scaleY = ActualHeight / ImageHeight;
            var scale = Math.Min(scaleX, scaleY) * 0.95;

            _viewMatrix = Matrix.Identity;

            var offsetX = (ActualWidth - ImageWidth * scale) / 2;
            var offsetY = (ActualHeight - ImageHeight * scale) / 2;

            _viewMatrix.ScaleAt(scale, scale, 0, 0);
            _viewMatrix.Translate(offsetX, offsetY);

            InvalidateVisual();
        }

        /// <summary>
        /// 在指定坐标点进行缩放。
        /// </summary>
        private void ZoomAt(Point center, double factor)
        {
            _viewMatrix.ScaleAt(factor, factor, center.X, center.Y);
            InvalidateVisual();
        }

        #endregion

        #region Data Subscriptions

        /// <summary>
        /// 订阅集合变更及集合内元素的属性变更。
        /// </summary>
        private void Subscribe(IEnumerable<MarkItem>? marks)
        {
            if (marks is INotifyCollectionChanged cc) cc.CollectionChanged += OnCollectionChanged;

            if (marks is not null)
            {
                foreach (var m in marks)
                {
                    if (m is INotifyPropertyChanged pc) pc.PropertyChanged += OnMarkPropertyChanged;
                }
            }
        }

        /// <summary>
        /// 取消订阅集合变更及集合内元素的属性变更。
        /// </summary>
        private void Unsubscribe(IEnumerable<MarkItem>? marks)
        {
            if (marks is INotifyCollectionChanged cc) cc.CollectionChanged -= OnCollectionChanged;

            if (marks is not null)
            {
                foreach (var m in marks)
                {
                    if (m is INotifyPropertyChanged pc) pc.PropertyChanged -= OnMarkPropertyChanged;
                }
            }
        }

        /// <summary>
        /// 处理集合的增删事件。
        /// </summary>
        private void OnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.OldItems is not null)
            {
                foreach (MarkItem m in e.OldItems)
                {
                    if (m is INotifyPropertyChanged pc) pc.PropertyChanged -= OnMarkPropertyChanged;
                }
            }

            if (e.NewItems is not null)
            {
                foreach (MarkItem m in e.NewItems)
                {
                    if (m is INotifyPropertyChanged pc) pc.PropertyChanged += OnMarkPropertyChanged;
                }
            }

            ReorderIndexes();
            InvalidateVisual();
        }

        /// <summary>
        /// 处理单个元素属性变更事件。
        /// </summary>
        private void OnMarkPropertyChanged(object? sender, PropertyChangedEventArgs e) => InvalidateVisual();

        /// <summary>
        /// 重新排列所有标记的 Index，保证增删后从 1 到 N 保持连续。
        /// </summary>
        private void ReorderIndexes()
        {
            if (Marks is null) return;

            var idx = 1;
            foreach (var m in Marks)
            {
                m.Index = idx++;
            }
        }

        #endregion

        #region Rendering

        /// <inheritdoc/>
        protected override void OnRender(DrawingContext dc)
        {
            base.OnRender(dc);
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(RenderSize));

            if (ImageSource is not null && ImageWidth > 0 && ImageHeight > 0)
            {
                dc.PushTransform(new MatrixTransform(_viewMatrix));
                dc.DrawImage(ImageSource, new Rect(0, 0, ImageWidth, ImageHeight));
                dc.Pop();
            }

            if (Marks is not null)
            {
                var scale = _viewMatrix.M11;
                var viewport = GetViewportInPixel();

                foreach (var mark in Marks)
                {
                    if (mark.Bounds.IntersectsWith(viewport))
                        DrawMark(dc, mark, scale);
                }
            }

            if (SelectedMark is not null) DrawSelection(dc, SelectedMark);

            if (CanvasMode == MarkCanvasMode.Add && _isDrawing)
            {
                var tl = _viewMatrix.Transform(_drawRect.TopLeft);
                var br = _viewMatrix.Transform(_drawRect.BottomRight);
                var screenRect = new Rect(tl, br);
                var pen = new Pen(Brushes.Orange, 1.5) { DashStyle = DashStyles.Dash };
                dc.DrawRectangle(new SolidColorBrush(Color.FromArgb(50, 255, 165, 0)), pen, screenRect);
            }
        }

        /// <summary>
        /// 绘制单个标记（方框及文字）。
        /// </summary>
        private void DrawMark(DrawingContext dc, MarkItem mark, double scale)
        {
            var pen = new Pen(mark.BorderBrush, mark.BorderThickness);
            if (mark.BorderDashStyle is not null) pen.DashStyle = mark.BorderDashStyle;

            var tl = _viewMatrix.Transform(new Point(mark.X, mark.Y));
            var br = _viewMatrix.Transform(new Point(mark.X + mark.Width, mark.Y + mark.Height));
            var rect = new Rect(tl, br);

            dc.DrawRectangle(mark.Background, pen, rect);

            var labelText = string.Empty;
            if (ShowTagText && mark.Tag is not null) labelText += mark.Tag.ToString();
            if (ShowIndex && mark.Index > 0) labelText += (string.IsNullOrEmpty(labelText) ? "" : " ") + $"#{mark.Index}";
            if (ShowId && mark.Id > 0) labelText += (string.IsNullOrEmpty(labelText) ? "" : " ") + $"ID:{mark.Id}";

            if (!string.IsNullOrEmpty(labelText))
            {
                var text = new FormattedText(
                    labelText,
                    CultureInfo.CurrentUICulture,
                    FlowDirection.LeftToRight,
                    new Typeface(FontFamily, FontStyles.Normal, FontWeights.Normal, FontStretches.Normal),
                    FontSize,
                    mark.BorderBrush,
                    VisualTreeHelper.GetDpi(this).PixelsPerDip);

                var textPos = new Point(rect.Left + 2, rect.Top - text.Height - 2);

                if (TextBackground != Brushes.Transparent && TextBackground is not null)
                {
                    var textRect = new Rect(textPos.X, textPos.Y, text.Width + 4, text.Height);
                    dc.DrawRectangle(TextBackground, null, textRect);
                }

                dc.DrawText(text, textPos);
            }
        }

        /// <summary>
        /// 绘制当前选中状态的高亮框和拖拽手柄。
        /// </summary>
        private void DrawSelection(DrawingContext dc, MarkItem mark)
        {
            var tl = _viewMatrix.Transform(new Point(mark.X, mark.Y));
            var br = _viewMatrix.Transform(new Point(mark.X + mark.Width, mark.Y + mark.Height));
            var rect = new Rect(tl, br);

            dc.DrawRectangle(null, new Pen(Brushes.Orange, 2), rect);

            foreach (var hp in GetHandlePointsScreen(mark))
            {
                dc.DrawRectangle(Brushes.White, new Pen(Brushes.Orange, 1),
                    new Rect(hp.X - HandleSizeScreen / 2, hp.Y - HandleSizeScreen / 2, HandleSizeScreen, HandleSizeScreen));
            }
        }

        #endregion

        #region Mouse Interaction

        /// <inheritdoc/>
        protected override void OnMouseWheel(MouseWheelEventArgs e)
        {
            ZoomAt(e.GetPosition(this), e.Delta > 0 ? 1.1 : 1 / 1.1);
            e.Handled = true;
        }

        /// <inheritdoc/>
        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            Focus();
            var screen = e.GetPosition(this);
            var pixel = ToPixel(screen);

            if (CanvasMode == MarkCanvasMode.Add)
            {
                _isDrawing = true;
                _drawStartPixel = pixel;
                _drawRect = new Rect(pixel, new Size(0, 0));
                CaptureMouse();
                InvalidateVisual();
                e.Handled = true;
                return;
            }

            if (CanvasMode == MarkCanvasMode.Pan)
            {
                _dragKind = DragKind.Pan;
                _dragStartScreen = screen;
                _viewMatrixStart = _viewMatrix;
                CaptureMouse();
                e.Handled = true;
                return;
            }

            if (SelectedMark is not null && TryHitHandle(screen, SelectedMark, out var kind))
            {
                _dragKind = kind;
                _dragMark = SelectedMark;
                _dragStartScreen = screen;
                _dragStartPixel = pixel;
                _dragStartBounds = SelectedMark.Bounds;
                CaptureMouse();
                e.Handled = true;
                return;
            }

            var hit = HitTestMark(pixel);
            if (hit is not null)
            {
                SelectedMark = hit;
                _dragKind = DragKind.MoveMark;
                _dragMark = hit;
                _dragStartScreen = screen;
                _dragStartPixel = pixel;
                _dragStartBounds = hit.Bounds;
                CaptureMouse();
                e.Handled = true;
                return;
            }

            SelectedMark = null;
            e.Handled = true;
        }

        /// <inheritdoc/>
        protected override void OnMouseMove(MouseEventArgs e)
        {
            var screen = e.GetPosition(this);

            if (CanvasMode == MarkCanvasMode.Add && _isDrawing)
            {
                var pixel = ToPixel(screen);
                var x = Math.Min(_drawStartPixel.X, pixel.X);
                var y = Math.Min(_drawStartPixel.Y, pixel.Y);
                var w = Math.Abs(_drawStartPixel.X - pixel.X);
                var h = Math.Abs(_drawStartPixel.Y - pixel.Y);
                _drawRect = new Rect(x, y, w, h);
                InvalidateVisual();
                return;
            }

            if (_dragKind == DragKind.None)
            {
                if (CanvasMode == MarkCanvasMode.Select) UpdateCursor(screen);
                return;
            }

            if (_dragKind == DragKind.Pan)
            {
                var currentScreen = e.GetPosition(this);
                var delta = currentScreen - _dragStartScreen;
                _viewMatrix = _viewMatrixStart;
                _viewMatrix.Translate(delta.X, delta.Y);
                InvalidateVisual();
                return;
            }

            var currentPixel = ToPixel(screen);
            var deltaPixel = currentPixel - _dragStartPixel;

            switch (_dragKind)
            {
                case DragKind.MoveMark:
                    if (_dragMark is not null)
                    {
                        _dragMark.X = _dragStartBounds.X + deltaPixel.X;
                        _dragMark.Y = _dragStartBounds.Y + deltaPixel.Y;
                    }
                    break;

                case DragKind.ResizeLeft: if (_dragMark is not null) ApplyResize(_dragMark, left: true, dx: deltaPixel.X); break;
                case DragKind.ResizeRight: if (_dragMark is not null) ApplyResize(_dragMark, right: true, dx: deltaPixel.X); break;
                case DragKind.ResizeTop: if (_dragMark is not null) ApplyResize(_dragMark, top: true, dy: deltaPixel.Y); break;
                case DragKind.ResizeBottom: if (_dragMark is not null) ApplyResize(_dragMark, bottom: true, dy: deltaPixel.Y); break;
                case DragKind.ResizeTopLeft: if (_dragMark is not null) ApplyResize(_dragMark, left: true, top: true, dx: deltaPixel.X, dy: deltaPixel.Y); break;
                case DragKind.ResizeTopRight: if (_dragMark is not null) ApplyResize(_dragMark, right: true, top: true, dx: deltaPixel.X, dy: deltaPixel.Y); break;
                case DragKind.ResizeBottomLeft: if (_dragMark is not null) ApplyResize(_dragMark, left: true, bottom: true, dx: deltaPixel.X, dy: deltaPixel.Y); break;
                case DragKind.ResizeBottomRight: if (_dragMark is not null) ApplyResize(_dragMark, right: true, bottom: true, dx: deltaPixel.X, dy: deltaPixel.Y); break;
            }

            InvalidateVisual();
        }

        /// <inheritdoc/>
        protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
        {
            if (CanvasMode == MarkCanvasMode.Add && _isDrawing)
            {
                _isDrawing = false;
                ReleaseMouseCapture();

                if (_drawRect.Width > 3 && _drawRect.Height > 3)
                {
                    var nextIndex = (Marks is ICollection<MarkItem> collection ? collection.Count : 0) + 1;

                    var newMark = new MarkItem
                    {
                        X = _drawRect.X,
                        Y = _drawRect.Y,
                        Width = _drawRect.Width,
                        Height = _drawRect.Height,
                        IsConfirmed = true,
                        Tag = SelectedTag,
                        BorderBrush = SelectedTagBrush ?? Brushes.OrangeRed,
                        Index = nextIndex
                    };

                    // 判断：如果外部直接传的是 MarkItem 集合（比如 ObservableCollection<MarkItem>）
                    if (Marks is ObservableCollection<MarkItem> obMarks)
                    {
                        // 直接添加，完全由画布接管，不抛事件（外部 UI 会自动通过集合通知刷新）
                        obMarks.Add(newMark);
                    }
                    else
                    {
                        // 如果不是纯 MarkItem 集合（说明外部绑的是业务数据，通过 DataTemplate 转换的）
                        if (Marks is IList<MarkItem> list)
                        {
                            list.Add(newMark);
                        }
                        // 就抛出事件，让 ViewModel 去接管业务数据的添加
                        MarkCreated?.Invoke(this, newMark);
                    }
                    SelectedMark = newMark;
                }

                InvalidateVisual();
                return;
            }
            
            // 拖拽编辑结束后，把标记的人工确认标识为True
            if(_dragKind != DragKind.None && _dragKind != DragKind.Pan && _dragMark != null)
            {
                _dragMark.IsConfirmed = true;
            }

            _dragKind = DragKind.None;
            _dragMark = null;
            ReleaseMouseCapture();
        }

        #endregion

        #region Internal Helpers

        /// <summary>
        /// 命中测试，检测像素坐标是否落在某个标记内。
        /// </summary>
        private MarkItem? HitTestMark(Point pixel)
        {
            if (Marks is null) return null;

            var tol = HitToleranceScreen / _viewMatrix.M11;

            foreach (var m in Marks.Reverse())
            {
                if (m.Bounds.Contains(pixel) ||
                    m.Bounds.Contains(new Point(pixel.X + tol, pixel.Y + tol)) ||
                    m.Bounds.Contains(new Point(pixel.X - tol, pixel.Y - tol)))
                {
                    return m;
                }
            }
            return null;
        }

        /// <summary>
        /// 命中测试，检测屏幕坐标是否落在于某个标记的拖拽手柄上。
        /// </summary>
        private bool TryHitHandle(Point screen, MarkItem mark, out DragKind kind)
        {
            kind = DragKind.None;
            var handles = GetHandlePointsScreen(mark).ToList();

            for (var i = 0; i < handles.Count; i++)
            {
                if ((screen - handles[i]).Length <= HandleSizeScreen)
                {
                    kind = (DragKind)((int)DragKind.ResizeLeft + i);
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 获取标记在屏幕上的 8 个拖拽手柄位置。
        /// </summary>
        private IEnumerable<Point> GetHandlePointsScreen(MarkItem mark)
        {
            var tl = _viewMatrix.Transform(new Point(mark.X, mark.Y));
            var br = _viewMatrix.Transform(new Point(mark.X + mark.Width, mark.Y + mark.Height));
            var rect = new Rect(tl, br);

            yield return new Point(rect.Left, rect.Top + rect.Height / 2);
            yield return new Point(rect.Right, rect.Top + rect.Height / 2);
            yield return new Point(rect.Left + rect.Width / 2, rect.Top);
            yield return new Point(rect.Left + rect.Width / 2, rect.Bottom);
            yield return new Point(rect.Left, rect.Top);
            yield return new Point(rect.Right, rect.Top);
            yield return new Point(rect.Left, rect.Bottom);
            yield return new Point(rect.Right, rect.Bottom);
        }

        /// <summary>
        /// 根据当前鼠标位置更新光标样式。
        /// </summary>
        private void UpdateCursor(Point screen)
        {
            if (SelectedMark is not null && TryHitHandle(screen, SelectedMark, out var kind))
            {
                Cursor = kind switch
                {
                    DragKind.ResizeLeft or DragKind.ResizeRight => Cursors.SizeWE,
                    DragKind.ResizeTop or DragKind.ResizeBottom => Cursors.SizeNS,
                    DragKind.ResizeTopLeft or DragKind.ResizeBottomRight => Cursors.SizeNWSE,
                    DragKind.ResizeTopRight or DragKind.ResizeBottomLeft => Cursors.SizeNESW,
                    _ => Cursors.Arrow
                };
            }
            else
            {
                Cursor = Cursors.Arrow;
            }
        }

        /// <summary>
        /// 应用拖拽手柄造成的尺寸变更。
        /// </summary>
        private void ApplyResize(MarkItem mark, bool left = false, bool right = false, bool top = false, bool bottom = false, double dx = 0, double dy = 0)
        {
            var x = _dragStartBounds.X;
            var y = _dragStartBounds.Y;
            var w = _dragStartBounds.Width;
            var h = _dragStartBounds.Height;

            if (left) { x += dx; w -= dx; }
            if (right) w += dx;
            if (top) { y += dy; h -= dy; }
            if (bottom) h += dy;

            if (w < MinBoxSize) w = MinBoxSize;
            if (h < MinBoxSize) h = MinBoxSize;

            mark.X = x;
            mark.Y = y;
            mark.Width = w;
            mark.Height = h;
        }

        /// <summary>
        /// 将屏幕坐标转换为原图像素坐标。
        /// </summary>
        private Point ToPixel(Point screen)
        {
            _inverseViewMatrix = _viewMatrix;
            _inverseViewMatrix.Invert();
            return _inverseViewMatrix.Transform(screen);
        }

        /// <summary>
        /// 获取当前屏幕视野在原图上的像素矩形区域。
        /// </summary>
        private Rect GetViewportInPixel()
        {
            _inverseViewMatrix = _viewMatrix;
            _inverseViewMatrix.Invert();

            var p1 = _inverseViewMatrix.Transform(new Point(0, 0));
            var p2 = _inverseViewMatrix.Transform(new Point(ActualWidth, ActualHeight));
            return new Rect(p1, p2);
        }

        #endregion
    }
}