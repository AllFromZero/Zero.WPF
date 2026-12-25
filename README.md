# Zero.WPF

WPF控件库

| 命名空间                     | 说明           |
| :--------------------------- | :------------- |
| [Controls](#zerowpfcontrols) | 自定义控件控件 |
| [Core](#zerowpfcore)         | 核心资源集合   |
| [Models](#zerowpfmodels)     | 模型数据       |
| [Resource](#zerowpfresource) | 嵌入的资源集合 |
| [Themes](#themes)            | 资源入库       |

## Zero.WPF.Controls

自定义控件命名空间。

![控件](/Docs/Images/Zero.WPF.Controls.png)

### [ZeroButton](Docs/ZeroButton.md)

按钮控件，在WPF基础控件的基础上增加圆角，图标等属性。

### [ZeroCirclePanel](Docs/ZeroCirclePanel.md)

圆形面板，用于支持控件按照圆形分布展示。

### [ZeroComboBox](Docs/ZeroComboBox.md)

组合框，在WPF基础控件的基础上增加圆角，图标等属性。

### [ZeroDatePicker](Docs/ZeroDatePicker.md)

日期选择控件，在WPF基础控件的基础上增加圆角等属性。

### [ZeroDateRangePicker](Docs/ZeroDateRangePicker.md)

日期范围选择控件，组合两个ZeroDatePicker控件，做范围选择使用。

### [ZeroLabel](Docs/ZeroLabel.md)

标签控件，在WPF基础控件的基础上增加圆角等属性。

### [ZeroMarkCanvas](Docs/ZeroMarkCanvas.md)

标记画布，用于对图片进行标记使用，可配合[ZeroMarkPanel](#zeromarkcanvas)使用。

### [ZeroMarkPanel](Docs/ZeroMarkPanel.md)

![ZeroMarkPanel](/Docs/Images/ZeroMarkPanel.png)
对[ZeroMarkCanvas](#zeromarkcanvas)的封装使用，可用于WPF绑定数据和交互，预制了基本操作选项等操作。

### [ZeroNavigationBar](Docs/ZeroNavigationBar.md)

### [ZeroTextBox](Docs/ZeroTextBox.md)

文本输入框，基于WPF控件扩展，增加圆角等属性。

### [ZeroNumericBox](Docs/ZeroNumericBox.md)

数字框，用于数字输入，基于[ZeroTextBox](ZeroTextBox.md)扩展。

### [ZeroPasswordBox](Docs/ZeroPasswordBox.md)

密码框，用于数字输入，基于[ZeroTextBox](ZeroTextBox.md)扩展。

### [ZeroRadioButton](Docs/ZeroRadioButton.md)

单选按钮控件，在WPF基础控件的基础上增加圆角，图标等属性。

### [ZeroRingProgressBar](Docs/ZeroRingProgressBar.md)

环形进度条控件

![环形进度条](/Docs/Images/ZeroRingProgressBar1.png)

### [ZeroSwitchButton](Docs/ZeroSwitchButton.md)

开关按钮，基于ZeroButton开发，增加样式图标和状态。

## Zero.WPF.Converters

转换器资源.
使用方法：

- 可通过合并资源字典添加静态引用[ZeroConverters.xaml](#zeroconvertersxaml)。
- 通过[ZeroConverters](#zeroconverters)静态类直接引用。

### ZeroConverters

转换器静态资源类，将转换器整合合并到该类中。

### AndMultiConverter

与值转换器，对多值绑定的数据执行与操作，并返回结果。

### BooleanIndexMultiConverter

返回多值绑定的bool值类型值第一个符合参数的序号；
ConverterParameter为空是默认为true, 可选状态：False, null。

### BooleanInverterConverter

Bool值取反转换器。

### BooleanToVisibilityConverter

Boolean值转换为可见属性。
ConverterParameter配置为Invert时，会将bool值取反再转换。

| Boolean |      无转换参数      |        Invert        |
| :-----: | :------------------: | :------------------: |
|  true   |  Visibility.Visible  | Visibility.Collapsed |
|  false  | Visibility.Collapsed |  Visibility.Visible  |
|  null   |  Visibility.Hidden   |  Visibility.Hidden   |

### EnumToBooleanConverter

用于 `RadioButton` 与枚举属性的双向绑定。

- **正向**：判断绑定的枚举值是否等于 `ConverterParameter` 传入的字符串。
- **反向**：当 `IsChecked` 为 `true` 时，将 `ConverterParameter` 转化为枚举返回给源属性。

### GenderConverter

性别转换器。

|    Gender     | 无转换参数 |
| :-----------: | :--------: |
|  Gender.Male  |     男     |
| Gender.Female |     女     |
| Gender.Other  |    其他    |
| Gender.Unknow |    未知    |

### IndexEqualsConverter

确认int值是否等于参数设置的值，一般用于多列表IsChecked绑定SelectedIndex之类的值进行转换，可用于界面切换或者标识等。

### IntToHexConverter

int值转换为十六进制字符串，默认添加“0x”字符。

### ObjectToStringMultiConverter

将绑定的数据转换为字符串，默认分割字符为空格。
可通过ConverterParameter配置分割字符串。

### OrMultiConverter

将绑定的数据进行或操作，并返回结果。

## Zero.WPF.Core

核心资源空间，如枚举，转换器等等共用的类。

### Zero.WPF.Core.Enums

枚举类型资源

#### DragKind

配合[ZeroMarkCanvas](ZeroMarkCanvas.md)底层画布内部的拖拽状态机枚举（基本无需外部关心）。

| 枚举值 | 说明 |
| :--- | :--- |
| `None`, `Pan`, `MoveMark` | 无操作、平移画布、移动标记框 |
| `ResizeLeft`, `ResizeRight`, `ResizeTop`, `ResizeBottom` | 四边缩放 |
| `ResizeTopLeft`, `ResizeTopRight`, `ResizeBottomLeft`, `ResizeBottomRight` | 四角缩放 |

#### IconVariant

图标样式。

| 枚举值   | 说明                                  |
| -------- | ------------------------------------- |
| Normal   | 正常样式，一般时WPF基础控件自带的样式 |
| Hidden   | 隐藏图标                              |
| OnlyIcon | 仅显示图标                            |

### MarkCanvasMode

画布当前的操作模式。
用于配合标记[ZeroMarkPanel](ZeroMarkPanel.md)的编辑模式。

| 枚举值 | 说明 |
| :--- | :--- |
| `Select` (0) | 选择/编辑模式（默认），可拖拽手柄、缩放、移动框。 |
| `Add` (1) | 添加标记模式，鼠标变成十字，可拉框新增。 |
| `Pan` (2) | 手形平移模式，鼠标变成手形，拖拽平移底图。 |
| `Delete` (3) | 删除操作，点击后立刻删除当前选中的框并自动切回 `Select`。 |

### MarkShape

配合[ZeroMarkCanvas](ZeroMarkCanvas.md)的标记形状（预留给未来扩展）。

| 枚举值 | 说明 |
| :--- | :--- |
| `Rectangle` (0) | 矩形（当前默认支持）。 |
| `Circle` (1) | 圆形。 |
| `Polygon` (2) | 多边形。 |

#### RotationDirection

旋转方向。

| 枚举值 | 说明   |
| ------ | ------ |
| CW     | 顺时针 |
| CCW    | 逆时针 |

### Zero.WPF.Core.Extensions

扩展类集合。

#### ValidationResultExtensions

校验结果扩展方法类。

| 方法                                                                           | 说明                 |
| ------------------------------------------------------------------------------ | -------------------- |
| public static bool IsValid(this ValidationResult result, string? title = null) | 确认结果，并弹窗提示 |
|                                                                                |                      |

### Interfaces

接口文件空间。

#### ICloseWindow

关闭窗体接口

方法：void CloseWindow();

### MVVM

WPF项目MVVM相关基础配置类型。

#### [BindingProxy](Docs/BindingProxy.md)

绑定代理，用于中转绑定DataGrid等没有在控件树中的属性。

#### [ZeroNavigationViewModel](Docs/ZeroNavigationViewModel.md)

分页浏览试图模型，继承自[ZeroViewModel](#zeroviewmodel)

#### [ZeroViewModel](/Docs/ZeroViewModel.md)

试图模型基类。

## Zero.WPF.Models

WPF相关的一些数据模型。

### [MarkItem](Docs/MarkItem.md)

标记数据模型，配合[ZeroMarkCanvas](ZeroMarkCanvas.md)和[ZeroMarkPanel](ZeroMarkPanel.md)的使用，是默认数据模型，外部传入的转换成对应数据模型使用。

## Zero.WPF.Resource

wpf相关的资源集合，如字体，图标等等。

### Fonts

字体资源空间。

#### ZeroIcons.ttf

图标库基于微软的[Segoe Fluent Icons font](https://learn.microsoft.com/en-us/windows/apps/design/iconography/segoe-fluent-icons-font)图标库进一步完善和补充。

- 图标字体空间，保存1800多个图形。
- 可参考资源[IconCodes.xaml](#iconcodesxaml)的字符串封装。
- 有关Icon图标和名称信息详见[ZeroIcons.md](Docs/ZeroIcons.md)。
- 全部图标样式编码详见[ZeroIcons图标.pdf](Docs/ZeroIcons图标.pdf)

### Strings.resx

类库预置的字符串资源。

### Styles

自定义的样式集。

#### TextBlockStyles.xaml

TextBlock的样式集，详[TextBlockStyles.md](/Docs/Styles/TextBlockStyles.md)

## Themes

主题资源空间，WPF类库默认的空间文件夹。

### Generic.xaml

资源入口文件。
在App.xaml中引用即可使用类库资源字典预定义的所有资源。

```CSharp
<ResourceDictionary Source="pack://application:,,,/Zero.WPF;component/Themes/Generic.xaml"/>
```

### IconCodes.xaml

对ZeroIcons.ttf字体的进一步封装，将字体代码，封装成可识别的文本名称。

### ZeroDefault.xaml

一些默认的样式设置资源，如背景颜色，边框，边距，字体，图标字体等资源，用户设置控件的默认样式。

### ZeroConverters.xaml

预置转换器（[Zero.WPF.Converters](#zerowpfconverters)）的资源字典，默认添加到[Generic.xaml](#genericxaml)

```Xaml
    <zcvt:AndMultiConverter x:Key="Zero.Converter.And"/>
    <zcvt:BooleanIndexMultiConverter x:Key="Zero.Converter.BooleanIndex"/>
    <zcvt:BooleanInverterConverter x:Key="Zero.Converter.BooleanInverter"/>
    <zcvt:BooleanToVisibilityConverter x:Key="Zero.Converter.BooleanToVisibility"/>
    <zcvt:GenderConverter x:Key="Zero.Converter.Gender"/>
    <zcvt:IntToHexConverter x:Key="Zero.Converter.IntToHex"/>
    <zcvt:ObjectToStringMultiConverter x:Key="Zero.Converter.ObjectToString"/>
    <zcvt:OrMultiConverter x:Key="Zero.Converter.Or"/>
```

## 更新记录

详见[ChangeLog.md](/CHANGELOG.md)

## 致谢

MIT License
SPDX identifier
MIT
License text
MIT License

Copyright (c) <year> <copyright holders>

Permission is hereby granted, free of charge, to any person obtaining a copy of this software and associated documentation files (the "Software"), to deal in the Software without restriction, including without limitation the rights to use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies of the Software, and to permit persons to whom the Software is furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice (including the next paragraph) shall be included in all copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.

SPDX web page
https://spdx.org/licenses/MIT.html
Notice
This license content is provided by the SPDX project. For more information about licenses.nuget.org, see our documentation.

Data pulled from spdx/license-list-data on November 6, 2024.