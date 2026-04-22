namespace TaxApp.MAUI.Services;

/// <summary>
/// Thin wrapper around MAUI's MediaPicker for camera capture.
/// </summary>
public class CameraService
{
    public async Task<FileResult?> CaptureAsync()
    {
        if (!MediaPicker.Default.IsCaptureSupported) return null;
        try
        {
            return await MediaPicker.Default.CapturePhotoAsync();
        }
        catch (PermissionException)
        {
            return null;
        }
    }

    public async Task<FileResult?> PickAsync()
    {
        try
        {
            return await MediaPicker.Default.PickPhotoAsync();
        }
        catch
        {
            return null;
        }
    }
}