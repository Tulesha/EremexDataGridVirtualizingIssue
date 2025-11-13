using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Metadata;
using Eremex.AvaloniaUI.Controls.DataControl.Visuals;

namespace EremexDataGridVirtualizingIssue.Views;

public class DataGridItemTypedDataTemplateFactory : IDataTemplate
{
    [Content] public Dictionary<string, IDataTemplate> Templates { get; } = new();

    public Control? Build(object? param)
    {
        Control? control = new TextBlock { Text = "Not Found:" };
        if (param is CellData cellData)
        {
            var type = cellData.Value?.GetType();
            if (type == typeof(int))
            {
                control = Templates["Integer"].Build(param);
            }
            else if (type == typeof(string))
            {
                control = Templates["String"].Build(param);
            }
            else if (type == typeof(bool))
            {
                control = Templates["Boolean"].Build(param);
            }
        }

        return control;
    }

    public bool Match(object? data)
    {
        return data is CellData;
    }
}