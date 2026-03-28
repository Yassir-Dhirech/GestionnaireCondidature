using Microsoft.AspNetCore.Mvc;

namespace GestionCandidatures.Extensions;

public static class ControllerToastExtensions
{
    private const string ToastTypeKey = "Toast.Type";
    private const string ToastTitleKey = "Toast.Title";
    private const string ToastMessageKey = "Toast.Message";

    public static void SetToastSuccess(this Controller controller, string message, string title = "Succes")
    {
        SetToast(controller, "success", title, message);
    }

    public static void SetToastWarning(this Controller controller, string message, string title = "Attention")
    {
        SetToast(controller, "warning", title, message);
    }

    public static void SetToastError(this Controller controller, string message, string title = "Erreur")
    {
        SetToast(controller, "danger", title, message);
    }

    private static void SetToast(Controller controller, string type, string title, string message)
    {
        controller.TempData[ToastTypeKey] = type;
        controller.TempData[ToastTitleKey] = title;
        controller.TempData[ToastMessageKey] = message;
    }
}

