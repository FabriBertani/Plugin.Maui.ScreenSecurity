using Plugin.Maui.ScreenSecurity.Handlers;
using UIKit;

namespace Plugin.Maui.ScreenSecurity.Platforms.iOS;

internal class ScreenshotProtectionManager
{
    private static UITextField? _secureTextField = null;
    private static UIView? _view = null;
    private static UIWindow? _protectedWindow = null;
    private static bool _isProtectionActive = false;

    internal static void HandleScreenshotProtection(bool enabled, bool throwErrors, UIWindow? window = null)
    {
        try
        {
            SetScreenshotProtection(enabled, throwErrors, window);
        }
        catch (Exception ex)
        {
            ErrorsHandler.HandleException(nameof(HandleScreenshotProtection), throwErrors, ex);
        }
    }

    private static void SetScreenshotProtection(bool preventScreenshot, bool throwErrors, UIWindow? window)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            try
            {
                if (UIDevice.CurrentDevice.CheckSystemVersion(17, 0))
                {
                    if (preventScreenshot)
                    {
                        if (window is null)
                            return;

                        if (_isProtectionActive)
                            return;

                        if (_protectedWindow is not null && _protectedWindow != window)
                            return;

                        var isNewTextField = _secureTextField is null;

                        if (isNewTextField)
                            _secureTextField = new UITextField();

                        var color = IOSHelpers.GetCurrentTheme() == ThemeStyle.Light
                            ? UIColor.White
                            : UIColor.Black;

                        _view = new UIView(window.Bounds)
                        {
                            BackgroundColor = color
                        };

                        _secureTextField!.SecureTextEntry = true;

                        if (isNewTextField)
                        {
                            window.AddSubview(_secureTextField);
                            window.AddSubview(_view);

                            window.Layer.SuperLayer?.AddSublayer(_secureTextField.Layer);
                            _secureTextField.Layer.Sublayers?.Last().AddSublayer(window.Layer);

                            _protectedWindow = window;
                        }
                        else
                        {
                            window.AddSubview(_view);
                        }

                        _secureTextField.LeftView = _view;
                        _secureTextField.LeftViewMode = UITextFieldViewMode.Always;

                        _isProtectionActive = true;
                    }
                    else
                    {
                        RemoveScreenshotProtection();
                    }
                }
                else
                {
                    if (preventScreenshot)
                    {
                        if (window is not null)
                        {
                            if (_isProtectionActive)
                                return;

                            if (_protectedWindow is not null && _protectedWindow != window)
                                return;

                            var isNewTextField = _secureTextField is null;

                            if (isNewTextField)
                            {
                                _secureTextField = new UITextField
                                {
                                    UserInteractionEnabled = false
                                };

                                UIViewController? rootViewController = GetRootPresentedViewController(window);

                                rootViewController?.View?.AddSubview(_secureTextField);
                                window.MakeKeyAndVisible();

                                window.Layer.SuperLayer?.AddSublayer(_secureTextField.Layer);

                                _secureTextField.Layer.Sublayers?[0].AddSublayer(window.Layer);

                                _protectedWindow = window;
                            }

                            _secureTextField!.SecureTextEntry = true;
                            _isProtectionActive = true;
                        }
                    }
                    else
                    {
                        RemoveScreenshotProtection();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorsHandler.HandleException(nameof(SetScreenshotProtection), throwErrors, ex);
            }
        });
    }

    /// <summary>
    /// Disables screenshot protection while keeping the secure UITextField attached.
    /// Removing the field can cause UIKit selection-layout crashes when the app enters background.
    /// </summary>
    private static void RemoveScreenshotProtection()
    {
        var secureTextField = _secureTextField;

        if (secureTextField is null || !_isProtectionActive)
            return;

        secureTextField.SecureTextEntry = false;

        // Detach the background view without removing the secure UITextField.
        secureTextField.LeftView = null;

        var view = _view;

        _view = null;
        _isProtectionActive = false;

        view?.RemoveFromSuperview();
    }

    private static UIViewController? GetRootPresentedViewController(UIWindow window)
    {
        UIViewController? viewController = window.RootViewController;

        while (viewController?.PresentedViewController is not null)
        {
            viewController = viewController.PresentedViewController;
        }

        return viewController;
    }
}