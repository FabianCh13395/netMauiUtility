using CommunityToolkit.Maui.Views;

namespace App_prueba_10.Services.Interfaces;

public interface IPopupService
{
    void Init(Page page);
    void ClosePopup(Popup popup);
    void ShowPopup(Popup popup);
}