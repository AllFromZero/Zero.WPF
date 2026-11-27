# ViewModelBase

试图模型基类。
预设常用的命令和基本属性。

## 属性

| 属性名                | 参数          | 说明                                                  |
| --------------------- | ------------- | ----------------------------------------------------- |
| DetailsCommand        | RelayCommand? | 编辑命令                                              |
| EditCommand           | RelayCommand? | 编辑命令                                              |
| VisibleChangedCommand | RelayCommand? | 显示变化                                              |
| ViewLoadedCommand     | RelayCommand? | 视图加载命令                                          |
| ViewUnLoadedCommand   | RelayCommand? | 视图卸载命令                                          |
| OpenCommand           | RelayCommand? | 打开命令                                              |
| ImportCommand         | RelayCommand? | 导入命令                                              |
| ExportCommand         | RelayCommand? | 导出命令                                              |
| PreviewCommand        | RelayCommand? | 预览                                                  |
| PrintCommand          | RelayCommand? | 打印命令                                              |
| SaveCommand           | RelayCommand? | 保存命令                                              |
| SaveAsCommand         | RelayCommand? | 另存为命令                                            |
| AddCommand            | RelayCommand? | 增加命令                                              |
| DeleteCommand         | RelayCommand? | 删除命令                                              |
| ModifyCommand         | RelayCommand? | 修改                                                  |
| OpenFileCommand       | RelayCommand? | 打开文件                                              |
| OpenFolderCommand     | RelayCommand? | 打开文件夹                                            |
| ReviewCommand         | RelayCommand? | 复核命令                                              |
| RevertCommand         | RelayCommand? | 恢复命令                                              |
| QueryCommand          | RelayCommand? | 查询命令                                              |
| RefreshCommand        | RelayCommand? | 刷新                                                  |
| CancelCommand         | RelayCommand? | 取消命令                                              |
| ConfirmCommand        | RelayCommand? | 确认命令                                              |
| UpdateCommand         | RelayCommand? | 更新命令                                              |
| UploadCommand         | RelayCommand? | 上传命令                                              |
| DownloadCommand       | RelayCommand? | 下载命令                                              |
| CloseCommand          | RelayCommand? | 关闭命令                                              |
| ClosingCommand        | RelayCommand? | 关闭中命令                                            |
| ClosedCommand         | RelayCommand? | 已关闭命令                                            |
| DialogCloseCommand    | RelayCommand? | 对话框关闭命令                                        |
| LoadDataCommand       | RelayCommand? | 加载数据                                              |
| LoginCommand          | RelayCommand? | 登录命令                                              |
| MoveToTopCommand      | RelayCommand? | 置顶命令                                              |
| MoveUpCommand         | RelayCommand? | 上移命令                                              |
| MoveDownCommand       | RelayCommand? | 下移命令                                              |
| MoveToBottomCommand   | RelayCommand? | 置底命令                                              |
| InsertCommand         | RelayCommand? | 插入命令                                              |
| InsertBeforeCommand   | RelayCommand? | 插入到...之前命令                                     |
| InsertAfterCommand    | RelayCommand? | 插入到...之后命令                                     |
| SendCommand           | RelayCommand? | 发送命令                                              |
| IsViewEnabled         | bool          | 试图是否使能                                          |
| IsOn                  | bool          | 是否启动                                              |
| IsViewLoaded          | bool          | 是否已加载                                            |
| IsBusy                | bool          | 是否忙碌，异步操作的状态标识                          |
| IsEdit                | bool          | 是否启动编辑                                          |
| ViewTitle             | string?       | 标题                                                  |
| Prompt                | string?       | 提示                                                  |
| Visibility            | Visibility    | 可见属性                                              |
| QueryEnabled          | bool?         | 查询条件是否有效                                      |
| QueryUserId           | int?          | 查询用户ID                                            |
| QueryUserName         | string?       | 查询用户名                                            |
| QueryInfo             | string?       | 查询信息                                              |
| QueryStartTime        | DateTime?     | 查询开始时间,默认最近一周，自动校正时间到当天00:00:00 |
| QueryEndTime          | DateTime?     | 查询开始时间,默认最近一周，自动校正时间到当天23:59:59 |
|                       |               |                                                       |

## 私有方法

| 函数                                             | 说明                                   |
| ------------------------------------------------ | -------------------------------------- |
| private void Details(object? sender)             | 详情                                   |
| private void Edit(object? sender)                | 编辑                                   |
| private void ViewLoaded(object? sender)          | 页面加载，加载后 IsViewLoaded置为true  |
| private void ViewUnLoaded(object? sender)        | 卸载页面，卸载后 IsViewLoaded置为false |
| private void VisibleChanged(object? sender)      | 可见属性变更                           |
| private void Import(object? sender)              | 导入函数                               |
| private void Print(object? sender)               | 打印函数                               |
| private void Preview(object? sender)             | 预览函数                               |
| private void Export(object? sender)              | 导出函数                               |
| private void Save(object? sender)                | 保存函数                               |
| private void SaveAs(object? sender)              | 另存为                                 |
| private void Add(object? sender)                 | 添加函数                               |
| private void Delete(object? sender)              | 删除                                   |
| private void Modify(object? sender)              | 修改                                   |
| private void OpenFile(object? sender)            | 打开文件                               |
| private void OpenFolder(object? sender)          | 打开文件夹                             |
| private void Review(object? sender)              | 复核函数                               |
| private void Revert(object? sender)              | 恢复函数                               |
| private void Query(object? sender)               | 查询函数                               |
| private void Refresh(object? sender)             | 刷新                                   |
| private void Cancel(object? sender)              | 取消                                   |
| private void Confirm(object? sender)             | 确认                                   |
| private void Close(object? sender)               | 关闭                                   |
| private void Closing(object? sender)             | 关闭中                                 |
| private void Closed(object? sender)              | 已关闭                                 |
| private void DialogClose(object? sender)         | 对话框关闭                             |
| private void Login(object? sender)               | 登录                                   |
| private void MoveToTop(object? sender)           | 置顶                                   |
| private void MoveUp(object? sender)              | 上移                                   |
| private void MoveDown(object? sender)            | 下移                                   |
| private void MoveToBottom(object? sender)        | 置底                                   |
| private void Insert(object? sender)              | 插入                                   |
| private void InsertBefore(object? sender)        | 插入到...之前命令                      |
| private void InsertAfter(object? sender)         | 插入到...之后命令                      |
| private async Task LoadDataAsync(object? sender) | 异步方法，加载指令                     |
| private async Task UpdateAsync(object? sender)   | 异步更新                               |
| private async Task UploadAsync(object? sender)   | 异步上传                               |
| private async Task DownloadAsync(object? sender) | 异步下载                               |
| private async Task SendAsync(object? sender)     | 发送                                   |

使用时，Xaml界面绑定对应的Command，C#页面直接重写对应的方法即可，基类模型默认关联对应的函数方法。

## 可重写方法

| 函数                                                      | 说明                           |
| --------------------------------------------------------- | ------------------------------ |
| protected virtual void OnDetails(object? sender)          | 详情                           |
| protected virtual void OnEdit(object? sender)             | 编辑，私有方法中调用，支持重写 |
| protected virtual void OnViewLoaded(object? sender)       | 页面加载                       |
| protected virtual void OnViewUnLoaded(object? sender)     | 卸载页面                       |
| protected virtual void OnVisibleChanged(object? sender)   | 可见属性变更                   |
| protected virtual void OnImport(object? sender)           | 导入函数                       |
| protected virtual void OnPrint(object? sender)            | 打印函数                       |
| protected virtual void OnPreview(object? sender)          | 预览函数                       |
| protected virtual void OnExport(object? sender)           | 导出函数                       |
| protected virtual void OnSave(object? sender)             | 保存函数                       |
| protected virtual void OnSaveAs(object? sender)           | 另存为                         |
| protected virtual void OnAdd(object? sender)              | 添加函数                       |
| protected virtual void OnDelete(object? sender)           | 删除                           |
| protected virtual void OnModify(object? sender)           | 修改                           |
| protected virtual void OnOpenFile(object? sender)         | 打开文件                       |
| protected virtual void OnOpenFolder(object? sender)       | 打开文件夹                     |
| protected virtual void OnReview(object? sender)           | 复核函数                       |
| protected virtual void OnRevert(object? sender)           | 恢复函数                       |
| protected virtual void OnQuery(object? sender)            | 查询函数                       |
| protected virtual void OnRefresh(object? sender)          | 刷新                           |
| protected virtual void OnCancel(object? sender)           | 取消                           |
| protected virtual void OnConfirm(object? sender)          | 确认                           |
| protected virtual void OnClose(object? sender)            | 关闭                           |
| protected virtual void OnClosing(object? sender)          | 关闭中                         |
| protected virtual void OnClosed(object? sender)           | 已关闭                         |
| protected virtual void OnDialogClose(object? sender)      | 对话框关闭                     |
| protected virtual void OnLogin(object? sender)            | 登录                           |
| protected virtual void OnMoveToTop(object? sender)        | 置顶                           |
| protected virtual void OnMoveUp(object? sender)           | 上移                           |
| protected virtual void OnMoveDown(object? sender)         | 下移                           |
| protected virtual void OnMoveToBottom(object? sender)     | 置底                           |
| protected virtual void OnInsert(object? sender)           | 插入                           |
| protected virtual void OnInsertBefore(object? sender)     | 插入到...之前命令              |
| protected virtual void OnInsertAfter(object? sender)      | 插入到...之后命令              |
| protected virtual Task OnLoadDataAsync(object? sender)    | 数据加载                       |
| protected virtual Task OnUpdate(object? sender)           | 更新                           |
| protected virtual Task OnUpload(object? sender)           | 上传                           |
| protected virtual Task OnDownload(object? sender)         | 下载                           |
| protected virtual Task OnSend(object? sender)             | 发送                           |
| public async Task RunBusyAsync(Func<Task> action)         | 执行异步操作                   |
| public async Task<T?> RunBusyAsync<T>(Func<Task<T>> func) | 执行异步操作，有参数有返回值   |

## 方法

| 函数                                            | 说明               |
| ----------------------------------------------- | ------------------ |
| public void RaiseViewCloseEvent()               | 触发视图关闭事件   |
| public void RaiseViewClosingEvent(bool result)  | 触发窗体关闭中事件 |
| public void RaiseViewClosedEvent()              | 触发窗体已关闭事件 |
| public void RaiseDialogCloseEvent(bool? result) | 触发弹窗已关闭事件 |
|                                                 |                    |

## 事件

| 事件                                                       | 说明                                                   |
| ---------------------------------------------------------- | ------------------------------------------------------ |
| public event Action? ViewCloseEvent { get; set; }          | 试图关闭事件，调用CloseCommand后触发                   |
| public event Action<bool>? ViewClosingEvent { get; set; }  | 试图关闭中事件，调用ClosingCommand后触发，默认参数true |
| public event Action? ViewClosedEvent { get; set; }         | 试图关闭事件，调用ClosedCommand后触发                  |
| public event Action<bool?>? DialogCloseEvent { get; set; } | 对话框关闭事件，调用DialogCloseCommand后自动触发       |

## 示例

### 关闭窗体

#### 实现ICloseWindow接口，然后再ViewModel关闭

窗体实现接口

```CSharp
    public partial class LoginWindow : Window, ICloseWindow
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 关闭窗体
        /// </summary>
        public void CloseWindow()
        {
            this.Close();
        }
    }

```

Xaml中传递窗体参数

```Xaml
    <zctrl:ZeroButton Command="{Binding CloseCommand}" 
    CommandParameter="{Binding RelativeSource={RelativeSource AncestorType=local:LoginWindow}}"  
    Style="{StaticResource AMAS.Button.Cancel.OnlyIcon.Style}"/>
```

ViewModel中通过接口关闭窗体。

```CSharp

        /// <summary>
        /// 关闭窗口事件
        /// </summary>
        /// <param name="sender"></param>
        public override void Close(object? sender)
        {
            if (sender == null) return;
            ICloseWindow window = (ICloseWindow)sender;
            window.CloseWindow();
        }
```

#### 通过ViewCloseEvent关闭窗体

View中关联事件。

```CSharp
    /// <summary>
    /// LoginWindow.xaml 的交互逻辑
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            var viewModel = this.DataContext as LoginWindowViewModel;
            viewModel?.ViewCloseEvent += this.Close();
        }
    }
```

Xaml中关联CloseCommand

```Xaml
    <zctrl:ZeroButton Command="{Binding CloseCommand}" 
    Style="{StaticResource AMAS.Button.Cancel.OnlyIcon.Style}"/>
```

ViewModel中触发关闭事件，这个事件默认再ViewModelBase中已经调用，若无其他逻辑需求，结成ViewModeBase的类可以不用重新重写，直接绑定CloseCommand即可自动触发。

```Csharp
        /// <summary>
        /// 关闭
        /// </summary>
        /// <param name="sender"></param>
        private void Close(object? sender)
        {
            ViewCloseEvent?.Invoke();
        }
```
