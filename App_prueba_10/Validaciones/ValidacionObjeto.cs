using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;

namespace App_prueba_10.Validaciones;

public class ValidacionObjeto<T>:INotifyPropertyChanged
{
    private T _value;
    private bool _isValid = true;
    private string _errorMessage;

    public ObservableCollection<IvalidationRule<T>> Validations { get; } = new();
    public T Value
    {
        get => _value;
        set
        {
            if (Equals(_value, value)) return;
            _value = value;
            OnPropertyChanged(nameof(Value));
        }
    }
    public bool IsValid
    {
        get => _isValid;
        private set
        {
            if (_isValid == value) return;
            _isValid = value;
            OnPropertyChanged(nameof(IsValid));
        }
    }
    public string ErrorMessage
    {
        get => _errorMessage;
        private set
        {
            if (_errorMessage != value)
            {
                _errorMessage = value;
                OnPropertyChanged(nameof(ErrorMessage));
            }
        }
    }
    public bool Validate()
    {
        var failedRule = Validations.FirstOrDefault(v => !v.Check(Value));
        if (failedRule != null)
        {
            IsValid = false;
            ErrorMessage = failedRule.ValidationMessage;
        }
        else
        {
            IsValid = true;
            ErrorMessage = string.Empty;
        }
        return IsValid;
    }
    public event PropertyChangedEventHandler? PropertyChanged;
    protected virtual void OnPropertyChanged(string propertyName) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}