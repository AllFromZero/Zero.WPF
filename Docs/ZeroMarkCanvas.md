# ZeroMarkCanvas

纯自绘的高性能画布。如无需外置工具栏，也可独立使用。

## 属性

（具备 `ZeroMarkPanel` 中与画布视觉相关的所有属性，如 `ImageSource`, `SelectedMark`, `CanvasMode`, `ShowIndex` 等）。

## 公共方法

| 函数 | 说明 |
| :--- | :--- |
| `ZoomIn()` | 居中放大画布。 |
| `ZoomOut()` | 居中缩小画布。 |
| `FitToScreen()` | 缩放并居中，使原图完整显示在画布内。 |

## 事件

| 事件名 | 参数 | 说明 |
| :--- | :--- | :--- |
| `MarkCreated` | `EventHandler<MarkItem>` | 当用户通过画框创建新标记时触发。 |