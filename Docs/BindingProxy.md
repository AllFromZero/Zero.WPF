# BindingProxy 绑定代理

## 属性

Data：用于绑定资源

## 使用示例

首先在Resource中添加资源，并绑定Data

```Csharp
    <Window.Resources>
        <ResourceDictionary>
            <mvvm:BindingProxy x:Key="proxy" Data="{Binding}"/>
        </ResourceDictionary>
    </Window.Resources>
```

然后在对应控件中将绑定的属性源改为静态属性并绑定到proxy，进一步通过Data去绑定具体数据。

```Csharp
    <DataGrid>
        <DataGrid.Columns>
            <DataGridCheckBoxColumn Header="Column1" Visibility="{Binding Data.IsColumn1,Source={StaticResource proxy},Converter={StaticResource Zero.Converter.BooleanToVisibility}}"/>
        </DataGrid.Columns>
    </DataGrid>
```
