using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Windows;

namespace Zero.WPF.Core.Extensions
{
    /// <summary>
    /// 校验
    /// </summary>
    public static class ValidationResultExtensions
    {
        /// <summary>
        /// 检查校验结果，如果失败则弹窗并返回 false
        /// </summary>
        /// <param name="result">校验结果</param>
        /// <param name="title">弹窗标题（可选，默认读取你的资源文件）</param>
        /// <returns>校验是否通过</returns>
        public static bool IsValid(this ValidationResult result, string? title = null)
        {
            // 1. 如果校验通过，直接返回 true
            if (result == ValidationResult.Success)
            {
                return true;
            }

            // 2. 校验失败，获取错误消息和标题
            string errorMessage = result.ErrorMessage ?? "数据校验失败，请检查输入！";

            // 假设你把 Strings.Notice 放在你的资源库 AMAS.Resource.Core 中
            // 如果没引用，可以直接写 "提示"
            string windowTitle = title ?? "提示";

            // 3. 确保在 UI 线程弹窗（防止在后台线程保存数据时崩溃）
            var dispatcher = Application.Current?.Dispatcher;

            if (dispatcher != null && !dispatcher.CheckAccess())
            {
                // 如果当前不在 UI 线程，Invoke 切换回 UI 线程
                dispatcher.Invoke(() =>
                {
                    ShowMessageBox(errorMessage, windowTitle);
                });
            }
            else
            {
                // 当前已经是 UI 线程，直接弹窗
                ShowMessageBox(errorMessage, windowTitle);
            }

            return false;
        }

        /// <summary>
        /// 统一封装 MessageBox，方便以后统一换皮肤或改成其他提示
        /// </summary>
        private static void ShowMessageBox(string message, string title)
        {
            MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}