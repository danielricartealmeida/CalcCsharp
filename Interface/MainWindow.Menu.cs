using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace CalcCSharp.Visual;

public partial class MainWindow
{
    private bool isMenuOpen;
    private int menuVersion;

    private void Menu_Click(object sender, RoutedEventArgs e) => ToggleMenu();

    private void ToggleMenu()
    {
        if (isMenuOpen) { CloseMenu(); return; }
        if (isPanelOpen) CloseStepsPanel();
        ++menuVersion;
        isMenuOpen = true;
        MenuBackdrop.Visibility = Visibility.Visible;
        MenuSidebar.Visibility = Visibility.Visible;
        AnimateMenuIcon();
        if (SystemParameters.ClientAreaAnimation)
        {
            MenuOffset.BeginAnimation(TranslateTransform.XProperty,
                new DoubleAnimation(MenuOffset.X, 0, TimeSpan.FromMilliseconds(180))
                {
                    EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
                });
            MenuBackdrop.BeginAnimation(OpacityProperty,
                new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(140)));
        }
        else
        {
            MenuOffset.BeginAnimation(TranslateTransform.XProperty, null);
            MenuOffset.X = 0;
            MenuBackdrop.BeginAnimation(OpacityProperty, null);
            MenuBackdrop.Opacity = 1;
        }
        CloseMenuButton.Focus();
    }

    private void AnimateMenuIcon()
    {
        if (!SystemParameters.ClientAreaAnimation) return;
        MenuIconScale.BeginAnimation(ScaleTransform.ScaleXProperty,
            CreateMotionAnimation((0, 1), (65, 0.62), (200, 1)));
    }

    private void CloseMenu(bool animate = true)
    {
        if (!isMenuOpen && MenuSidebar.Visibility == Visibility.Collapsed) return;
        isMenuOpen = false;
        int version = ++menuVersion;
        if (animate && SystemParameters.ClientAreaAnimation)
        {
            var closeAnimation = new DoubleAnimation(MenuOffset.X, -280,
                TimeSpan.FromMilliseconds(140))
            {
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseIn }
            };
            closeAnimation.Completed += (_, _) =>
            {
                if (version == menuVersion && !isMenuOpen) HideMenu();
            };
            MenuOffset.BeginAnimation(TranslateTransform.XProperty, closeAnimation);
            MenuBackdrop.BeginAnimation(OpacityProperty,
                new DoubleAnimation(0, TimeSpan.FromMilliseconds(140)));
        }
        else HideMenu();
        InputDisplay.Focus();
    }

    private void HideMenu()
    {
        MenuBackdrop.Visibility = Visibility.Collapsed;
        MenuSidebar.Visibility = Visibility.Collapsed;
        MenuOffset.BeginAnimation(TranslateTransform.XProperty, null);
        MenuOffset.X = -280;
        MenuBackdrop.BeginAnimation(OpacityProperty, null);
        MenuBackdrop.Opacity = 1;
    }

    private void MenuBackdrop_Click(object sender, MouseButtonEventArgs e)
    {
        CloseMenu();
        e.Handled = true;
    }

    private void Standard_Click(object sender, RoutedEventArgs e)
    {
        // Choosing the current mode preserves the in-progress calculation.
        CloseMenu();
    }
}
