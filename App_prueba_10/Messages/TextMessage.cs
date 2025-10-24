using CommunityToolkit.Mvvm.Messaging.Messages;

namespace App_prueba_10.Messages;

public class TextMessage:ValueChangedMessage<string>
{
    public  TextMessage(string value) : base(value){}
}