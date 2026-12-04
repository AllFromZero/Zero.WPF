# ZeroMarkPanel

**标注面板控件**  
![ZeroMarkPanel](/Docs/Images/ZeroMarkPanel.png)

高性能、现代化的 WPF 通用标注控件，完全基于 `DrawingContext` 自绘，兼顾了极致的渲染性能与极简的 MVVM 开发体验。

## 架构设计

该标注组件采用了**双层架构**，将“纯数据渲染”与“UI 交互外壳”彻底解耦：

1. **[ZeroMarkCanvas](ZeroMarkCanvas.md)**：底层画布，只认 [MarkItem](MarkItem.md)，负责极速自绘、坐标换算、鼠标拖拽与缩放。
2. **`ZeroMarkPanel`**：外壳组件，集成了工具栏、顶部标签栏，并负责处理外部业务数据与底层  [MarkItem](MarkItem.md) 的相互转换及同步。

组件内置**自动分拣机制**：如果外部直接绑定 `ObservableCollection<MarkItem>`，控件内部直接接管增删并自动刷新；如果绑定的是自定义业务数据，控件会向外抛出事件，交由 ViewModel 处理。

## 属性

| 属性名 | 参数 | 说明 |
| :--- | :--- | :--- |
| `Marks` | `IEnumerable?` | 标记集合。支持直接绑定 `ObservableCollection<MarkItem>` 或业务数据集合。 |
| `MarkItemTemplate` | `DataTemplate?` | 标记数据模板。用于将业务对象映射为 `MarkItem`。 |
| `Tags` | `IEnumerable?` | 顶部标签集合数据源。 |
| `TagTemplate` | `DataTemplate?` | 标签展示模板（可自定义颜色、字体等）。 |
| `SelectedTag` | `object?` | 当前选中的标签，双向绑定。新建标记时自动继承此标签。 |
| `SelectedTagBrush` | `Brush` | 选中的标签对应的画刷颜色（新建框边框颜色）。 |
| `SelectedMark` | `MarkItem?` | 当前选中的标记，双向绑定。 |
| `CanvasMode` | `MarkCanvasMode` | 当前画布操作模式（选择、添加、平移、删除）。 |
| `ImageSource` | `ImageSource?` | 底图图片。自动识别宽高并自适应屏幕。 |
| `ImageWidth`, `ImageHeight` | `double` | 原图尺寸。 |
| `ShowTagText` | `bool` | 是否在画布上显示 `Tag` 文本（默认 `true`）。 |
| `ShowIndex` | `bool` | 是否在画布上显示编号（默认 `false`）。 |
| `ShowId` | `bool` | 是否在画布上显示 `Id`（默认 `false`）。 |
| `TextBackground` | `Brush` | 画布上文字的背景色（默认透明）。 |
| `FontSize` | `double` | 画布上文字的大小。 |
| `IsShowToolbar` | `bool` | 是否显示悬浮工具栏（默认 `true`）。 |
| `IsShowTagBar` | `bool` | 是否显示顶部标签栏（默认 `true`）。 |
| `ToolbarHorizontalAlignment`| `HorizontalAlignment` | 工具栏水平对齐（默认靠左）。 |
| `ToolbarVerticalAlignment` | `VerticalAlignment` | 工具栏垂直对齐（默认靠上）。 |
| `DeleteCommand` | `ICommand?` | 删除命令，可由外部接管。 |

## 事件

| 事件名 | 参数 | 说明 |
| :--- | :--- | :--- |
| `MarkCreated` | `EventHandler<MarkItem>` | 当画布新增标记时触发。如果外部绑定的不是直接可用的 `ObservableCollection<MarkItem>`，可在此事件中接管业务处理。 |

## 使用示例

### 1. 直接绑定 `MarkItem`（极简模式）

当不需要复杂的业务对象转换时，直接绑定 `ObservableCollection<MarkItem>`。
画布新增标记时会**自动加入集合并刷新界面**，你可以在 `MarkCreated` 事件里直接处理后续的业务（如保存到数据库）。

```xml
<zctrl:ZeroMarkPanel 
    Marks="{Binding Marks}"
    SelectedMark="{Binding SelectedMark, Mode=TwoWay}"
    SelectedTag="{Binding SelectedTag, Mode=TwoWay}"
    CanvasMode="{Binding CanvasMode, Mode=TwoWay}"
    Tags="{Binding Tags}"
    ImageSource="{Binding DishImage}"
    MarkCreated="ZeroMarkPanel_MarkCreated" />
```

### 2. 绑定业务数据（MVVM 高阶模式）

外部 ViewModel 的集合是 `ObservableCollection<MyColonyData>`。通过 `MarkItemTemplate` 将业务对象转换成画布认识的 `MarkItem`。
此时画布检测到集合不是 `MarkItem` 集合，会抛出 `MarkCreated` 事件，需要 ViewModel 接收并转为业务对象。

```xml
<zctrl:ZeroMarkPanel 
    Marks="{Binding MyColonyList}"
    ImageSource="{Binding DishImage}">

    <zctrl:ZeroMarkPanel.MarkItemTemplate>
        <DataTemplate>
            <models:MarkItem 
                X="{Binding PosX, Mode=TwoWay}" 
                Y="{Binding PosY, Mode=TwoWay}"
                Width="{Binding BoxWidth, Mode=TwoWay}" 
                Height="{Binding BoxHeight, Mode=TwoWay}"
                Id="{Binding DbId}"
                Tag="{Binding TypeName}"
                BorderBrush="{Binding TypeName, Converter={StaticResource TagToColor}}" />
        </DataTemplate>
    </zctrl:ZeroMarkPanel.MarkItemTemplate>
</zctrl:ZeroMarkPanel>
```

在后台代码或 ViewModel 中接收新画框：

```csharp
public void OnMarkCreated(MarkItem newMark)
{
    // 将底层抛出的 MarkItem 转换为你的业务数据
    var newColony = new MyColonyData
    {
        DbId = GenerateNewId(),
        PosX = newMark.X,
        PosY = newMark.Y,
        BoxWidth = newMark.Width,
        BoxHeight = newMark.Height,
        TypeName = newMark.Tag?.ToString()
    };

    MyColonyList.Add(newColony);
}
```

### 3. 工具栏的模式切换（配合 `EnumToBooleanConverter`）

可通过四个 `RadioButton` 直接控制画布的 `CanvasMode` 切换：

```xml
<StackPanel Orientation="Vertical">
    <RadioButton Content="选择" 
                 IsChecked="{Binding CanvasMode, Mode=TwoWay, Converter={StaticResource EnumToBoolean}, ConverterParameter=Select}" />
    <RadioButton Content="添加" 
                 IsChecked="{Binding CanvasMode, Mode=TwoWay, Converter={StaticResource EnumToBoolean}, ConverterParameter=Add}" />
    <RadioButton Content="平移" 
                 IsChecked="{Binding CanvasMode, Mode=TwoWay, Converter={StaticResource EnumToBoolean}, ConverterParameter=Pan}" />
    <RadioButton Content="删除" 
                 IsChecked="{Binding CanvasMode, Mode=TwoWay, Converter={StaticResource EnumToBoolean}, ConverterParameter=Delete}" />
</StackPanel>
```
