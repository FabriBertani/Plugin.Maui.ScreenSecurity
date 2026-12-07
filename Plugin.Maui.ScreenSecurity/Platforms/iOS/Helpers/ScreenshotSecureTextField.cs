using CoreGraphics;
using UIKit;

namespace Plugin.Maui.ScreenSecurity.Platforms.iOS;

/// <summary>
/// Places the screenshot plate across the window without resizing the field.
/// A full-screen field draws the plate over the live UI. The default left-view rect
/// centers the plate in the field's empty bounds and covers only part of the capture.
/// </summary>
internal sealed class ScreenshotSecureTextField : UITextField
{
    public override CGRect LeftViewRect(CGRect forBounds)
    {
        var bounds = Window?.Bounds ?? CGRect.Empty;

        if (bounds.IsEmpty)
            return forBounds;

        return new CGRect(0, 0, bounds.Width, bounds.Height);
    }
}