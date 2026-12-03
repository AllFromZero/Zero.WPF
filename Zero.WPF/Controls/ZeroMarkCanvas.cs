using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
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
        #region 依赖属性

        public static readonly DependencyProperty MarksProperty =
            DependencyProperty.Register("Marks", typeof(IEnumerable<MarkItem>), typeof(ZeroMarkCanvas),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender, OnMarksChanged));

        public IEnumerable<MarkItem>? Marks
        {
            get { return (IEnumerable<MarkItem>?)GetValue(MarksProperty); }
            set { SetValue(MarksProperty, value); }
        }

        public static readonly DependencyProperty SelectedMarkProperty =
            DependencyProperty.Register("SelectedMark", typeof(MarkItem), typeof(ZeroMarkCanvas),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public MarkItem? SelectedMark
        {
            get { return (MarkItem?)GetValue(SelectedMarkProperty); }
            set { SetValue(SelectedMarkProperty, value); }
        }

        public static readonly DependencyProperty SelectedTagProperty =
            DependencyProperty.Register("SelectedTag", typeof(object), typeof(ZeroMarkCanvas), new FrameworkPropertyMetadata(null));

        public object? SelectedTag
        {
            get { return GetValue(SelectedTagProperty); }
            set { SetValue(SelectedTagProperty, value); }
        }

        public static readonly DependencyProperty IsPanModeProperty =
            DependencyProperty.Register("IsPanMode", typeof(bool), typeof(ZeroMarkCanvas),
                new FrameworkPropertyMetadata(false, OnIsPanModeChanged));

        public bool IsPanMode
        {
            get { return (bool)GetValue(IsPanModeProperty); }
            set { SetValue(IsPanModeProperty, value); }
        }

        public static readonly DependencyProperty ImageSourceProperty =
            DependencyProperty.Register("ImageSource", typeof(ImageSource), typeof(ZeroMarkCanvas),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender, OnImageSourceChanged));

        public ImageSource? ImageSource
        {
            get { return (ImageSource?)GetValue(ImageSourceProperty); }
            set { SetValue(ImageSourceProperty, value); }
        }

        public static readonly DependencyProperty ImageWidthProperty =
            DependencyProperty.Register("ImageWidth", typeof(double), typeof(ZeroMarkCanvas),
                new FrameworkPropertyMetadata(0d, FrameworkPropertyMetadataOptions.AffectsRender));

        public double ImageWidth
        {
            get { return (double)GetValue(ImageWidthProperty); }
            set { SetValue(ImageWidthProperty, value); }
        }

        public static readonly DependencyProperty ImageHeightProperty =
            DependencyProperty.Register("ImageHeight", typeof(double), typeof(ZeroMarkCanvas),
                new FrameworkPropertyMetadata(0d, FrameworkPropertyMetadataOptions.AffectsRender));

        public double ImageHeight
        {
            get { return (double)GetValue(ImageHeightProperty); }
            set { SetValue(ImageHeightProperty, value); }
        }

        public static readonly DependencyProperty ShowTagTextProperty =
            DependencyProperty.Register("ShowTagText", typeof(bool), typeof(ZeroMarkCanvas),
                new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender));

        public bool ShowTagText
        {
            get { return (bool)GetValue(ShowTagTextProperty); }
            set { SetValue(ShowTagTextProperty, value); }
        }

        public static readonly DependencyProperty ShowIndexProperty =
            DependencyProperty.Register("ShowIndex", typeof(bool), typeof(ZeroMarkCanvas),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender));

        public bool ShowIndex
        {
            get { return (bool)GetValue(ShowIndexProperty); }
            set { SetValue(ShowIndexProperty, value); }
        }

        public static readonly DependencyProperty ShowIdProperty =
            DependencyProperty.Register("ShowId", typeof(bool), typeof(ZeroMarkCanvas),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender));

        public bool ShowId
        {
            get { return (bool)GetValue(ShowIdProperty); }
            set { SetValue(ShowIdProperty, value); }
        }

        public static readonly DependencyProperty FontSizeProperty =
            DependencyProperty.Register("FontSize", typeof(double), typeof(ZeroMarkCanvas),
                new FrameworkPropertyMetadata(12d, FrameworkPropertyMetadataOptions.AffectsRender));

        public double FontSize
        {
            get { return (double)GetValue(FontSizeProperty); }
            set { SetValue(FontSizeProperty, value); }
        }

        public static readonly DependencyProperty FontFamilyProperty =
            DependencyProperty.Register("FontFamily", typeof(FontFamily), typeof(ZeroMarkCanvas),
                new FrameworkPropertyMetadata(new FontFamily("Segoe UI"), FrameworkPropertyMetadataOptions.AffectsRender));

        public FontFamily FontFamily
        {
            get { return (FontFamily)GetValue(FontFamilyProperty); }
            set { SetValue(FontFamilyProperty, value); }
        }

        public static readonly DependencyProperty SelectedTagBrushProperty =
            DependencyProperty.Register("SelectedTagBrush", typeof(Brush), typeof(ZeroMarkCanvas), new PropertyMetadata(Brushes.LimeGreen));

        public Brush SelectedTagBrush
        {
            get => (Brush)GetValue(SelectedTagBrushProperty);
            set => SetValue(SelectedTagBrushProperty, value);
        }

        public static readonly DependencyProperty TextBackgroundProperty =
            DependencyProperty.Register("TextBackground", typeof(Brush), typeof(ZeroMarkCanvas),
                new FrameworkPropertyMetadata(Brushes.Transparent, FrameworkPropertyMetadataOptions.AffectsRender));

        public Brush TextBackground
        {
            get { return (Brush)GetValue(TextBackgroundProperty); }
            set { SetValue(TextBackgroundProperty, value); }
        }

        public static readonly DependencyProperty IsAddingModeProperty =
            DependencyProperty.Register("IsAddingMode", typeof(bool), typeof(ZeroMarkCanvas),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender, OnIsAddingModeChanged));

        public bool IsAddingMode
        {
            get { return (bool)GetValue(IsAddingModeProperty); }
            set { SetValue(IsAddingModeProperty, value); }
        }

        public event EventHandler<MarkItem>? MarkCreated;

        #endregion

        #region 内部状态

        private Matrix _viewMatrix = Matrix.Identity;
        private Matrix _inverseViewMatrix = Matrix.Identity;
        private Matrix _viewMatrixStart = Matrix.Identity;
        private DragKind _dragKind = DragKind.None;

        private Point _dragStartScreen;
        private Point _dragStartPixel;
        private Rect _dragStartBounds;
        private MarkItem? _dragMark;

        private Point _drawStartPixel;
        private bool _isDrawing;
        private Rect _drawRect;

        private const double HandleSizeScreen = 8;
        private const double HitToleranceScreen = 6;
        private const double MinBoxSize = 4;

        #endregion

        #region 构造与回调

        public ZeroMarkCanvas()
        {
            Focusable = true;
            ClipToBounds = true;
        }

        private static void OnImageSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var ctrl = (ZeroMarkCanvas)d;
            if (e.NewValue is ImageSource img)
            {
                ctrl.ImageWidth = img.Width;
                ctrl.ImageHeight = img.Height;
                ctrl.Dispatcher.BeginInvoke(new Action(() => ctrl.FitToScreen()), System.Windows.Threading.DispatcherPriority.Loaded);
            }
        }

        private static void OnIsAddingModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var ctrl = (ZeroMarkCanvas)d;
            if ((bool)e.NewValue) ctrl.Cursor = Cursors.Cross;
            else if (ctrl.IsPanMode) ctrl.Cursor = Cursors.SizeAll;
            else ctrl.Cursor = Cursors.Arrow;
        }

        private static void OnIsPanModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var ctrl = (ZeroMarkCanvas)d;
            if (ctrl.IsAddingMode) return;
            ctrl.Cursor = (bool)e.NewValue ? Cursors.SizeAll : Cursors.Arrow;
        }

        private static void OnMarksChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var ctrl = (ZeroMarkCanvas)d;
            ctrl.Unsubscribe(e.OldValue as IEnumerable<MarkItem>);
            ctrl.Subscribe(e.NewValue as IEnumerable<MarkItem>);
            ctrl.ReorderIndexes();
            ctrl.InvalidateVisual();
        }

        #endregion

        #region 公共方法

        public void ZoomIn() => ZoomAt(new Point(ActualWidth / 2, ActualHeight / 2), 1.2);
        public void ZoomOut() => ZoomAt(new Point(ActualWidth / 2, ActualHeight / 2), 1 / 1.2);

        public void FitToScreen()
        {
            if (ImageWidth <= 0 || ImageHeight <= 0 || ActualWidth <= 0 || ActualHeight <= 0) return;
            double scaleX = ActualWidth / ImageWidth;
            double scaleY = ActualHeight / ImageHeight;
            double scale = Math.Min(scaleX, scaleY) * 0.95;
            _viewMatrix = Matrix.Identity;
            double offsetX = (ActualWidth - ImageWidth * scale) / 2;
            double offsetY = (ActualHeight - ImageHeight * scale) / 2;
            _viewMatrix.ScaleAt(scale, scale, 0, 0);
            _viewMatrix.Translate(offsetX, offsetY);
            InvalidateVisual();
        }

        private void ZoomAt(Point center, double factor)
        {
            _viewMatrix.ScaleAt(factor, factor, center.X, center.Y);
            InvalidateVisual();
        }

        #endregion

        #region 数据订阅

        private void Subscribe(IEnumerable<MarkItem>? marks)
        {
            if (marks is INotifyCollectionChanged cc) cc.CollectionChanged += OnCollectionChanged;
            if (marks != null)
                foreach (var m in marks)
                    if (m is INotifyPropertyChanged pc) pc.PropertyChanged += OnMarkPropertyChanged;
        }

        private void Unsubscribe(IEnumerable<MarkItem>? marks)
        {
            if (marks is INotifyCollectionChanged cc) cc.CollectionChanged -= OnCollectionChanged;
            if (marks != null)
                foreach (var m in marks)
                    if (m is INotifyPropertyChanged pc) pc.PropertyChanged -= OnMarkPropertyChanged;
        }

        private void OnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.OldItems != null)
                foreach (MarkItem m in e.OldItems)
                    if (m is INotifyPropertyChanged pc) pc.PropertyChanged -= OnMarkPropertyChanged;

            if (e.NewItems != null)
                foreach (MarkItem m in e.NewItems)
                    if (m is INotifyPropertyChanged pc) pc.PropertyChanged += OnMarkPropertyChanged;

            ReorderIndexes();
            InvalidateVisual();
        }

        private void OnMarkPropertyChanged(object? sender, PropertyChangedEventArgs e) => InvalidateVisual();

        private void ReorderIndexes()
        {
            if (Marks == null) return;
            int idx = 1;
            foreach (var m in Marks)
            {
                m.Index = idx++;
            }
        }

        #endregion

        #region 渲染

        protected override void OnRender(DrawingContext dc)
        {
            base.OnRender(dc);
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(RenderSize));

            if (ImageSource != null && ImageWidth > 0 && ImageHeight > 0)
            {
                dc.PushTransform(new MatrixTransform(_viewMatrix));
                dc.DrawImage(ImageSource, new Rect(0, 0, ImageWidth, ImageHeight));
                dc.Pop();
            }

            if (Marks != null)
            {
                double scale = _viewMatrix.M11;
                var viewport = GetViewportInPixel();

                foreach (var mark in Marks)
                {
                    if (mark.Bounds.IntersectsWith(viewport))
                        DrawMark(dc, mark, scale);
                }
            }

            if (SelectedMark != null) DrawSelection(dc, SelectedMark);

            if (IsAddingMode && _isDrawing)
            {
                var tl = _viewMatrix.Transform(_drawRect.TopLeft);
                var br = _viewMatrix.Transform(_drawRect.BottomRight);
                var screenRect = new Rect(tl, br);
                var pen = new Pen(Brushes.Orange, 1.5) { DashStyle = DashStyles.Dash };
                dc.DrawRectangle(new SolidColorBrush(Color.FromArgb(50, 255, 165, 0)), pen, screenRect);
            }
        }

        private void DrawMark(DrawingContext dc, MarkItem mark, double scale)
        {
            // 直接使用原始粗细，WPF 会自动随着矩阵缩放而放大
            double stroke = mark.BorderThickness;
            var pen = new Pen(mark.BorderBrush, stroke);

            if (mark.BorderDashStyle != null)
            {
                pen.DashStyle = mark.BorderDashStyle;
            }

            // 坐标变换
            var tl = _viewMatrix.Transform(new Point(mark.X, mark.Y));
            var br = _viewMatrix.Transform(new Point(mark.X + mark.Width, mark.Y + mark.Height));
            var rect = new Rect(tl, br);

            // 绘制边框
            dc.DrawRectangle(mark.Background, pen, rect);

            // 2. 构建文本
            string labelText = string.Empty;
            if (ShowTagText && mark.Tag != null) labelText += mark.Tag.ToString();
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

                // 计算位置：靠左上角
                var textPos = new Point(rect.Left + 2, rect.Top - text.Height - 2);

                if (TextBackground != Brushes.Transparent && TextBackground != null)
                {
                    var textRect = new Rect(textPos.X, textPos.Y, text.Width + 4, text.Height);
                    dc.DrawRectangle(TextBackground, null, textRect);
                }

                dc.DrawText(text, textPos);
            }
        }

        private void DrawSelection(DrawingContext dc, MarkItem mark)
        {
            var tl = _viewMatrix.Transform(new Point(mark.X, mark.Y));
            var br = _viewMatrix.Transform(new Point(mark.X + mark.Width, mark.Y + mark.Height));
            var rect = new Rect(tl, br);
            dc.DrawRectangle(null, new Pen(Brushes.Orange, 2), rect);
            foreach (var hp in GetHandlePointsScreen(mark))
            {
                dc.DrawRectangle(Brushes.White, new Pen(Brushes.Orange, 1), new Rect(hp.X - HandleSizeScreen / 2, hp.Y - HandleSizeScreen / 2, HandleSizeScreen, HandleSizeScreen));
            }
        }

        #endregion

        #region 鼠标交互

        protected override void OnMouseWheel(MouseWheelEventArgs e)
        {
            ZoomAt(e.GetPosition(this), e.Delta > 0 ? 1.1 : 1 / 1.1);
            e.Handled = true;
        }

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            Focus();
            var screen = e.GetPosition(this);
            var pixel = ToPixel(screen);

            if (IsAddingMode)
            {
                _isDrawing = true;
                _drawStartPixel = pixel;
                _drawRect = new Rect(pixel, new Size(0, 0));
                CaptureMouse();
                InvalidateVisual();
                e.Handled = true;
                return;
            }

            if (IsPanMode)
            {
                _dragKind = DragKind.Pan;
                _dragStartScreen = screen;
                _viewMatrixStart = _viewMatrix;
                CaptureMouse();
                e.Handled = true;
                return;
            }

            if (SelectedMark != null && TryHitHandle(screen, SelectedMark, out var kind))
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
            if (hit != null)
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

        protected override void OnMouseMove(MouseEventArgs e)
        {
            var screen = e.GetPosition(this);

            if (IsAddingMode && _isDrawing)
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
                if (!IsPanMode && !IsAddingMode) UpdateCursor(screen);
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
                    if (_dragMark != null)
                    {
                        _dragMark.X = _dragStartBounds.X + deltaPixel.X;
                        _dragMark.Y = _dragStartBounds.Y + deltaPixel.Y;
                    }
                    break;

                case DragKind.ResizeLeft: if (_dragMark != null) ApplyResize(_dragMark, left: true, dx: deltaPixel.X); break;
                case DragKind.ResizeRight: if (_dragMark != null) ApplyResize(_dragMark, right: true, dx: deltaPixel.X); break;
                case DragKind.ResizeTop: if (_dragMark != null) ApplyResize(_dragMark, top: true, dy: deltaPixel.Y); break;
                case DragKind.ResizeBottom: if (_dragMark != null) ApplyResize(_dragMark, bottom: true, dy: deltaPixel.Y); break;
                case DragKind.ResizeTopLeft: if (_dragMark != null) ApplyResize(_dragMark, left: true, top: true, dx: deltaPixel.X, dy: deltaPixel.Y); break;
                case DragKind.ResizeTopRight: if (_dragMark != null) ApplyResize(_dragMark, right: true, top: true, dx: deltaPixel.X, dy: deltaPixel.Y); break;
                case DragKind.ResizeBottomLeft: if (_dragMark != null) ApplyResize(_dragMark, left: true, bottom: true, dx: deltaPixel.X, dy: deltaPixel.Y); break;
                case DragKind.ResizeBottomRight: if (_dragMark != null) ApplyResize(_dragMark, right: true, bottom: true, dx: deltaPixel.X, dy: deltaPixel.Y); break;
            }

            InvalidateVisual();
        }

        protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
        {
            if (IsAddingMode && _isDrawing)
            {
                _isDrawing = false;
                ReleaseMouseCapture();

                if (_drawRect.Width > 3 && _drawRect.Height > 3)
                {
                    // 直接分配 Index 并应用当前选中标签的颜色
                    int nextIndex = 1;
                    if (Marks is IList<MarkItem> currentList && currentList.Count > 0)
                    {
                        nextIndex = currentList.Max(m => m.Index) + 1;
                    }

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

                    if (Marks is IList<MarkItem> list)
                    {
                        list.Add(newMark);
                        MarkCreated?.Invoke(this, newMark);
                        SelectedMark = newMark;
                    }
                }

                InvalidateVisual();
                return;
            }

            _dragKind = DragKind.None;
            _dragMark = null;
            ReleaseMouseCapture();
        }

        #endregion

        #region 内部辅助方法

        private MarkItem? HitTestMark(Point pixel)
        {
            if (Marks == null) return null;
            double tol = HitToleranceScreen / _viewMatrix.M11;
            foreach (var m in Marks.Reverse())
            {
                if (m.Bounds.Contains(pixel) ||
                    m.Bounds.Contains(new Point(pixel.X + tol, pixel.Y + tol)) ||
                    m.Bounds.Contains(new Point(pixel.X - tol, pixel.Y - tol)))
                    return m;
            }
            return null;
        }

        private bool TryHitHandle(Point screen, MarkItem mark, out DragKind kind)
        {
            kind = DragKind.None;
            var handles = GetHandlePointsScreen(mark).ToList();
            for (int i = 0; i < handles.Count; i++)
            {
                if ((screen - handles[i]).Length <= HandleSizeScreen)
                {
                    kind = (DragKind)((int)DragKind.ResizeLeft + i);
                    return true;
                }
            }
            return false;
        }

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

        private void UpdateCursor(Point screen)
        {
            if (SelectedMark != null && TryHitHandle(screen, SelectedMark, out var kind))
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
            else Cursor = Cursors.Arrow;
        }

        private void ApplyResize(MarkItem mark, bool left = false, bool right = false, bool top = false, bool bottom = false, double dx = 0, double dy = 0)
        {
            double x = _dragStartBounds.X;
            double y = _dragStartBounds.Y;
            double w = _dragStartBounds.Width;
            double h = _dragStartBounds.Height;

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

        private Point ToPixel(Point screen)
        {
            _inverseViewMatrix = _viewMatrix;
            _inverseViewMatrix.Invert();
            return _inverseViewMatrix.Transform(screen);
        }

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