using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Zero.WPF.Models;

namespace Test
{
    // 模拟你的业务数据（菌落）
    public partial class MyColonyData : ObservableObject
    {
        [ObservableProperty] public partial double PosX { get; set; }
        [ObservableProperty] public partial double PosY { get; set; }
        [ObservableProperty] public partial double BoxWidth { get; set; }
        [ObservableProperty] public partial double BoxHeight { get; set; }
        [ObservableProperty] public partial string TypeName { get; set; } = "A";
        [ObservableProperty] public partial int DbId { get; set; }
    }

    // 转换器：标签 → 颜色
    public class TagToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is TagType tag)
            {
                return tag switch
                {
                    TagType.A => Brushes.Red,
                    TagType.B => Brushes.Green,
                    TagType.C => Brushes.Blue,
                    _ => Brushes.Orange
                };
            }
            return Brushes.Orange;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }


    public enum TagType
    { 
        A,
        B,
        C
    }

    public partial class MarkPanelTestVM : ObservableObject
    {
        [ObservableProperty]
        public partial ImageSource? DishImage { get; set; }

        // 直接提供 MarkItem 的集合
        public ObservableCollection<MarkItem> Marks { get; } = new();

        public ObservableCollection<TagType> Tags { get; } = [.. Enum.GetValues<TagType>()];

        [ObservableProperty] public partial TagType? SelectedTag { get; set; } = TagType.C;
        [ObservableProperty] public partial MarkItem? SelectedMark { get; set; }

        public MarkPanelTestVM()
        {
            LoadImage();
        }

        // 当用户画新框时触发
        public void OnMarkCreated(MarkItem newMark)
        {
            // 因为是直接绑定 ObservableCollection<MarkItem>，直接 Add 即可，画布会自动刷新！
            //Marks.Add(newMark);
        }

        private void LoadImage()
        {
            try
            {
                // 1. 换成本地真实的绝对路径
                string imagePath = @"E:\Test\训练照片\菌落总数 2026.11.25\images\2a0d7288-Pic_2026_10_10_094945_1.bmp"; // 请替换为你实际的文件路径

                if (!System.IO.File.Exists(imagePath))
                {
                    // 如果本地没有，这里我用一个网图或者系统内置图标兜底测试一下，排查是不是路径问题
                    DishImage = new BitmapImage(new Uri("E:\\Test\\训练照片\\菌落总数 2026.11.25\\images\\2a0d7288-Pic_2026_10_10_094945_1.bmp"));
                    return;
                }

                // 2. 使用 BitmapImage 加载并强制立刻读取到内存
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(imagePath, UriKind.Absolute);
                bitmap.CacheOption = BitmapCacheOption.OnLoad; // 关键：不要延迟加载
                bitmap.EndInit();
                bitmap.Freeze(); // 冻结对象，允许跨线程使用且提高性能

                DishImage = bitmap;
            }
            catch (Exception ex)
            {
                // 这里可以打个断点看看报什么错
                System.Diagnostics.Debug.WriteLine($"图片加载失败: {ex.Message}");
            }
        }
    }
}
