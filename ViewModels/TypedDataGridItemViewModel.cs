using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace EremexDataGridVirtualizingIssue.ViewModels;

public partial class TypedDataGridItemViewModel : ObservableObject
{
    [ObservableProperty] private Type _type;
    [ObservableProperty] private string _name;
    [ObservableProperty] private object _value;

    public TypedDataGridItemViewModel(Type type, string name, object value)
    {
        _type = type;
        _name = name;
        _value = value;
    }
}