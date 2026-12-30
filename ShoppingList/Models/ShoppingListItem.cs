using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ShoppingList.Models;

public class ShoppingListItem : INotifyPropertyChanged
{
    private string _name = "";
    private int _amount;
    private string _unit = "sztuk";
    private bool _status = false;

    public event PropertyChangedEventHandler? PropertyChanged;

    public string Name
    {
        get => _name;
        set
        {
            if (_name == value) return;
            _name = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Name)));
        }
    }

    public int Amount
    {
        get => _amount;
        set
        {
            if (_amount == value) return;
            _amount = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Amount)));
        }
    }
    public string Unit
    {
        get => _unit;
        set
        {
            if (_unit == value) return;
            _unit = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Unit)));
        }
    }

    public bool Status
    {
        get => _status;
        set
        {
            if (_status == value) return;
            _status = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Status)));
        }
    }
}