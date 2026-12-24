using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Windows.Data;
using System.Windows.Media;
using Zero.WPF.Core.Extensions;
using Zero.WPF.Core.MVVM;
using Zero.WPF.Models;

namespace Test
{
    public partial class MainWindowVM : ZeroNavigationViewModel
    {
        public MarkPanelTestVM MarkPanelTestVM { get; set; } = new();

        public ObservableCollection<CompareOperator> CompareOperators { get; set; } = [.. Enum.GetValues<CompareOperator>()];

        [ObservableProperty]
        public partial CompareOperator CompareOperator { get; set; }

        /// <summary>
        /// 是否打开标识
        /// </summary>
        [ObservableProperty]
        public partial bool IsColumn1 { get; set; }

        /// <summary>
        /// 是否打开标识
        /// </summary>
        [ObservableProperty]
        public partial bool IsColumn2 { get; set; }

        /// <summary>
        /// 是否打开标识
        /// </summary>
        [ObservableProperty]
        public partial bool IsColumn3 { get; set; }

        protected override void OnViewLoaded(object? sender)
        {
            TotalDataCnt = 300;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <returns></returns>
        protected override bool OnClosing(object? sender)
        {
            return base.OnClosing(sender);
        }

        /// <summary>
        /// 查询数据
        /// </summary>
        /// <param name="target"></param>
        protected override void OnQuery(object? sender)
        {
            //TotalDataCnt ++;
            Debug.WriteLine("导航到页面：" + TargetPage + "/" + TotalPageCnt);
        }

        protected override async Task OnSendAsync(object? sender)
        {
            new ValidationResult("错误", ["Notice"]).IsValid();

            Debug.WriteLine("发送方法：");
           
            await Task.CompletedTask;
        }

    }
}
