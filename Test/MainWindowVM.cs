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
    public class TagToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // 根据 Tag 的值返回不同的颜色
            return value?.ToString() switch
            {
                "A" => Brushes.Red,
                "B" => Brushes.Green,
                "C" => Brushes.Blue,
                _ => Brushes.LimeGreen // 默认颜色
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
    public partial class MainWindowVM : ZeroNavigationViewModel
    {
        public ObservableCollection<CompareOperator> CompareOperators { get; set; } = [.. Enum.GetValues<CompareOperator>()];

        [ObservableProperty]
        public partial CompareOperator CompareOperator { get; set; }
 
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

        #region Mark
        public ObservableCollection<MarkItem> Marks { get; } = new();
        public ObservableCollection<string> Tags { get; } = ["A", "B", "C"];

        [ObservableProperty]
        public partial MarkItem? SelectedMark { get; set; }
        [ObservableProperty]
        public partial string? SelectedTag { get; set; }

        [ObservableProperty]
        public partial ImageSource? MyImage { get; set; }


        #endregion Mark

    }
}
