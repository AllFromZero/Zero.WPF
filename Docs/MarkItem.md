# MarkItem

标注项模型，实现了 `INotifyPropertyChanged`。
配合[ZeroMarkCanvas](ZeroMarkCanvas.md)和[ZeroMarkPanel](ZeroMarkPanel.md)的使用，是默认数据模型，外部传入的转换成对应数据模型使用。

## 属性

| 属性名 | 参数 | 说明 |
| :--- | :--- | :--- |
| `Id` | `int` | 唯一标识（数据库主键或业务标识）。 |
| `Index` | `int` | 标记序号（UI显示的编号），增删时会自动重排保证从1到N连续。 |
| `Shape` | `MarkShape` | 标记形状（默认矩形）。 |
| `Tag` | `object?` | 业务附加数据（如菌落类别），绑定层会根据它渲染文本和颜色。 |
| `X`, `Y` | `double` | 框左上角坐标（原图像素）。 |
| `Width`, `Height` | `double` | 框的宽度和高度（原图像素）。 |
| `BorderThickness` | `double` | 边框粗细（默认 1）。 |
| `BorderBrush` | `Brush` | 边框颜色（默认 `Orange`）。 |
| `BorderDashStyle` | `DashStyle?` | 线条样式（默认实线）。 |
| `Background` | `Brush` | 填充背景（默认透明）。 |
| `IsConfirmed` | `bool` | 是否已被人工确认。 |
| `SourceImageWidth`| `double` | 原始图片的宽度（用于相对比例转换）。 |
| `SourceImageHeight`| `double` | 原始图片的高度（用于相对比例转换）。 |

## 只读计算属性（用于 YOLO 导出等业务）

| 属性名 | 参数 | 说明 |
| :--- | :--- | :--- |
| `RelativeCenterX` | `double` | 相对中心点 X (0~1)。 |
| `RelativeCenterY` | `double` | 相对中心点 Y (0~1)。 |
| `RelativeWidth` | `double` | 相对宽度 (0~1)。 |
| `RelativeHeight` | `double` | 相对高度 (0~1)。 |
| `Center` | `Point` | 中心点像素坐标。 |
| `Bounds` | `Rect` | 像素包围盒。 |

## 构造函数与方法

| 函数/方法 | 说明 |
| :--- | :--- |
| `MarkItem()` | 默认空构造函数。 |
| `MarkItem(double rcX, double rcY, double rw, double rh, double srcW, double srcH, object? tag = null)` | 通过 YOLO 相对比例和原图尺寸直接创建标记。 |
| `UpdateByRelative(...)` | 通过相对比例更新当前标记的像素坐标。 |
| `SetImageSize(double width, double height)` | 设置对应的原图尺寸。 |
