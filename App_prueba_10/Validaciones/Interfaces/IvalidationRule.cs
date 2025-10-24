namespace App_prueba_10.Validaciones;

public interface IvalidationRule<T>
{
    string ValidationMessage { get; }
    bool Check(T value);
}