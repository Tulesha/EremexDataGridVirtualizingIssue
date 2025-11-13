using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace EremexDataGridVirtualizingIssue.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly ObservableCollection<TypedDataGridItemViewModel> _items;

    public MainWindowViewModel()
    {
        _items = new ObservableCollection<TypedDataGridItemViewModel>();
        foreach (var i in Enumerable.Range(0, 1000))
        {
            Type type;
            object value;
            if (i % 2 == 0)
            {
                type = typeof(int);
                value = i;
            }
            else if (i % 3 == 0)
            {
                type = typeof(string);
                value = i.ToString();
            }
            else
            {
                type = typeof(bool);
                value = false;
            }

            _items.Add(new TypedDataGridItemViewModel(type,
                $"{type.Name}_{i}",
                value));
        }
    }

    public IEnumerable<TypedDataGridItemViewModel> Items => _items;
}