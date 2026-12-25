# 更新记录

## v1.0.24 2026.12.25

- 添加IndexEqualsConverter转换器

## v1.0.23 2026.12.24

- 添加绑定代理类BindingProxy

## v1.0.22 2026.12.08

- 优化标记面板，拖拽修改后将IsConfirmed改为true
- 标记面板的背景色改为绑定到控件背景色

## v1.0.21 2026.12.08

- 标记面板背景色绑定控件背景色
- 删除ZeroViewModel中冗余的OnUpload函数，保留异步上传的函数。
- 标记面板默认操作模式改为拖拽
- 删除冗余的OnDownload函数，保留异步下载的重写函数。
- ZeroMarkPanel和ZeroMarkCanvas的交互，绑定MarkItem数据未同步更新数据集的问题。

## v1.0.20 2026.12.04

![ZeroMarkPanel](Docs/Images/ZeroMarkPanel.png)

- 添加OpenFile和OpenFolder命令
- 添加ZeroMarkCanvas、ZeroMarkPanel、MarkItem等标记控件及相关枚举和数据模型
- 增加EnumToBooleanConverter，用户将枚举值转换成对应的bool。

## v1.0.19 2026.10.24

- 添加RunBusyAsync方法，便于统一执行异步操作，更新IsBusy状态
- 添加SencCommand命令
- 添加ValidationResultExtensions类，用于对ValidationResult进行校验和弹窗警告
- 优化ZeroNumericBox的DecimalValue属性，变更时更新Text

## v1.0.18 2026.10.22

- 添加UpdateCommand命令
- 优化ZeroNumericBox控件，直接动态截取数值的小数点，使用四舍五入方式处理。
- 修改ZeroSwitchButton，将IsOn刷新改成用SetCurrentValue方法。

## v1.0.17 2026.10.13

- 修复图标没有提交的问题，重新添加
- 添加思源字体静态资源声明

## v1.0.16 2026.10.13

- 添加默认CopyCommand事件
- 上传和下载命令函数改成异步操作
- 添加加Install图标预定义
- 添加ReviewCommand命令
- 添加DetailsCommand命令
- 添加思源字体
- 添加开关、管理、试管、样本架图标

## v1.0.15 2026.09.27

- 添加ZeroRingProgressBar控件

![环形进度条](/Docs/Images/ZeroRingProgressBar.png)

## v1.0.14 2026.09.24

- 修复Clock图标资源代码错误
- 修复默认开关按钮样式，改成非共享资源

## v1.0.13 2026.09.11

- ZeroNavigationViewModel删除QueryPage()方法，改为直接调用基类的OnQuery()方法
- 修复跳转到指定页报错的问题；
- 页数跳转框根据总页数动态调整最大值。

## v1.0.12 2026.09.11

- 添加耗材、附件图标标识
- 导航栏控件按钮高度设置填充，修复圆角数据绑定异常的问题
- 添加日志图标、关于图标。

## v1.0.11 2026.09.08

- 修改开关按钮的默认样式，改为填充背景样式

![alt text](Docs/Images/switchbutton.png)

## v1.0.10 2026.09.04

- 更新上传和下载图标
- 修改导航栏空间，增加数据总量显示，调整总页数位置

## v1.0.9 2026.09.03

### Zero.IconCode

- 增加置底图标资源：Zero.IconCode.Bottom
- 添加校正、审核图标

## v1.0.8 2026.08.27

### ZeroViewModel

- 删除IsBusy属性，该属性与IsDataLoading重复，保留一个。
- 增加移动命令置顶、上移、下移、置底、插入、插入之前、插入之后等命令。
- IsModelEnabled改为IsViewEnabled，规范命名。
