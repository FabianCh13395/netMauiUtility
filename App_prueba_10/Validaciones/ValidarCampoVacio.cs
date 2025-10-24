using System.Text.RegularExpressions;

namespace App_prueba_10.Validaciones;

public class ValidarCampoVacio<T>:IvalidationRule<T>
{
    public string ValidationMessage { get; set; } = "El campo no puede estar vacío.";
    public bool Check(T value)
    {
        if(value==null)return false;
        var str = value as string;
        return !string.IsNullOrEmpty(str);
    }
}

public class EmailRule<T> : IvalidationRule<string>
{
    public string ValidationMessage { get; set; } = "El email no tiene un formato válido.";

    public bool Check(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return false;

        return Regex.IsMatch(value, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
    }
}

public class PasswordRule<T> : IvalidationRule<T>
{
    public string ValidationMessage { get; set; }

    public bool Check(T value)
    {
        if (value == null)
            return false;

        var password = value as string;
        // Al menos 8 caracteres, una mayúscula, un número y un símbolo
        return Regex.IsMatch(password ?? "", @"^(?=.*[A-Z])(?=.*\d)(?=.*[^\w\d\s]).{8,}$");
    }
}