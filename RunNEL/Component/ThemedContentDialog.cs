using Microsoft.UI.Xaml.Controls;
using RunNEL.Manager;

namespace RunNEL;

public class ThemedContentDialog : ContentDialog
{
    public ThemedContentDialog()
    {
        RequestedTheme = SettingManager.Instance.GetAppTheme();
    }
}
