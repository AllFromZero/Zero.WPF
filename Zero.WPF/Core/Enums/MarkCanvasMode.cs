namespace Zero.WPF.Core.Enums
{
    /// <summary>
    /// 画布操作模式
    /// </summary>
    public enum MarkCanvasMode
    {
        /// <summary>选择/编辑模式（默认）</summary>
        Select = 0,
        /// <summary>添加标记模式</summary>
        Add = 1,
        /// <summary>手形平移模式</summary>
        Pan = 2,
        /// <summary>删除操作</summary>
        Delete = 3
    }
}