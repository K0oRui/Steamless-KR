/**
 * Steamless - Copyright (c) 2015 - 2024 atom0s [atom0s@live.com]
 *
 * This work is licensed under the Creative Commons Attribution-NonCommercial-NoDerivatives 4.0 International License.
 * To view a copy of this license, visit http://creativecommons.org/licenses/by-nc-nd/4.0/
 *
 * By using Steamless, you agree to the above license and its terms.
 *
 *      Attribution - You must give appropriate credit, provide a link to the license and indicate if changes were
 *                    made. You must do so in any reasonable manner, but not in any way that suggests the licensor
 *                    endorses you or your use.
 *
 *   Non-Commercial - You may not use the material (Steamless) for commercial purposes.
 *
 *   No-Derivatives - If you remix, transform, or build upon the material (Steamless), you may not distribute the
 *                    modified material. You are, however, allowed to submit the modified works back to the original
 *                    Steamless project in attempt to have it added to the original project.
 *
 * You may not apply legal terms or technological measures that legally restrict others
 * from doing anything the license permits.
 *
 * No warranties are given.
 */
namespace Steamless.View
{
    using Avalonia;
    using Avalonia.Controls;
    using Avalonia.Controls.Primitives;
    using Avalonia.Input;
    using Avalonia.Interactivity;
    using Avalonia.Platform.Storage;
    using Avalonia.Threading;
    using Avalonia.VisualTree;
    using Steamless.Presentation;
    using Steamless.ViewModel;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Runtime.InteropServices;

    public partial class MainWindow : ShadUI.Window
    {
        public MainWindow()
        {
            this.InitializeComponent();

            this.ContentRoot.AddHandler(PointerPressedEvent, this.OnContentRootEdgeTunnel, RoutingStrategies.Tunnel);

            // ShadUI widens the thumb only while the pointer is inside the scroller. A thumb
            // drag captures the pointer and leaves the scroller, which narrows the bar under the
            // finger; pin the wide state for as long as the thumb is held.
            this.AddHandler(PointerPressedEvent, this.OnScrollBarThumbPressed, RoutingStrategies.Tunnel, handledEventsToo: true);
            this.AddHandler(PointerReleasedEvent, this.OnScrollBarThumbReleased, RoutingStrategies.Tunnel, handledEventsToo: true);
            this.AddHandler(PointerCaptureLostEvent, this.OnScrollBarCaptureLost, RoutingStrategies.Bubble, handledEventsToo: true);

            this.DataContext = App.ViewModel;
            App.ViewModel.PropertyChanged += this.OnViewModelPropertyChanged;

            this.UpdateWindowStateVisuals();
            this.Opened += this.OnWindowOpened;

            // A fast start can reach the main state before this window subscribes.
            if (App.ViewModel.ShowMainView)
                this.CreateMainView();
        }

        private ScrollBar? m_PinnedScrollBar;

        private void OnScrollBarThumbPressed(object? sender, PointerPressedEventArgs e)
        {
            if ((e.Source as Visual)?.FindAncestorOfType<Thumb>(true) is not { } thumb)
                return;

            var bar = thumb.FindAncestorOfType<ScrollBar>(true);
            if (bar == null || bar == this.m_PinnedScrollBar)
                return;

            this.ReleasePinnedScrollBar();
            this.m_PinnedScrollBar = bar;
            bar.SetValue(ScrollBar.AllowAutoHideProperty, true);
        }

        private void OnScrollBarThumbReleased(object? sender, PointerReleasedEventArgs e)
        {
            this.ReleasePinnedScrollBar();
        }

        private void OnScrollBarCaptureLost(object? sender, PointerCaptureLostEventArgs e)
        {
            this.ReleasePinnedScrollBar();
        }

        private void ReleasePinnedScrollBar()
        {
            if (this.m_PinnedScrollBar is { } bar)
            {
                bar.ClearValue(ScrollBar.AllowAutoHideProperty);
                this.m_PinnedScrollBar = null;
            }
        }

        private void OnWindowOpened(object? sender, EventArgs e)
        {
            // Build behind the splash, after the first frame, instead of during its fade.
            Dispatcher.UIThread.Post(this.CreateMainView, DispatcherPriority.Background);
        }

        /// <summary>
        /// The main view is built once the splash is up. Building it at startup made the first
        /// window wait for a full visual tree that the splash was covering anyway.
        /// </summary>
        private void CreateMainView()
        {
            this.MainHost.Content ??= new MainView();
        }

        /// <summary>
        /// The About page is built on first use. Most runs never open it, so parsing and laying out
        /// that view at startup would be wasted work. The host fades in either way.
        /// </summary>
        private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(MainWindowViewModel.ShowSplashView))
            {
                if (!App.ViewModel.ShowSplashView)
                    this.RemoveSplashWhenFaded();
                return;
            }

            if (e.PropertyName != nameof(MainWindowViewModel.ShowAboutViewPanel))
                return;

            if (App.ViewModel.ShowAboutViewPanel && this.AboutHost.Content == null)
                this.AboutHost.Content = new AboutView();
        }

        /// <summary>
        /// The splash holds an indeterminate progress bar, which keeps animating at 60 fps even
        /// after the view fades out. Removing it once the fade ends stops that work and frees its
        /// visual tree. The splash is never needed again.
        /// </summary>
        private void RemoveSplashWhenFaded()
        {
            DispatcherTimer.RunOnce(() =>
            {
                if (this.SplashHost.Parent is Panel parent)
                    parent.Children.Remove(this.SplashHost);
            }, ShellMotion.Slow);
        }

        protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
        {
            base.OnApplyTemplate(e);

            // ShadUI insets the window by 8px when maximized; that leaves a transparent
            // frame around the window because this app uses a transparent root.
            if (e.NameScope.Find<Border>("PART_WindowRoot") is { } windowRoot)
                windowRoot.Margin = default;
        }

        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            base.OnPropertyChanged(change);

            if (change.Property == WindowStateProperty)
                this.UpdateWindowStateVisuals();
        }

        protected override void OnOpened(EventArgs e)
        {
            base.OnOpened(e);

            // The software renderer presents black for the first frame. Keep the window
            // transparent until that frame has been painted.
            DispatcherTimer.RunOnce(() => this.Opacity = 1, TimeSpan.FromMilliseconds(60));

            // These window attributes are Windows-only; the GUI also builds and runs on Linux.
            if (!OperatingSystem.IsWindows())
                return;

            var handle = this.TryGetPlatformHandle()?.Handle ?? IntPtr.Zero;
            if (handle == IntPtr.Zero)
                return;

            // Windows 11 draws a 1px frame around every window. Remove it and let the
            // app-drawn rounded corners define the shape.
            var noBorder = unchecked((int)0xFFFFFFFE);
            _ = DwmSetWindowAttribute(handle, 34, ref noBorder, sizeof(int));

            var round = 2;
            _ = DwmSetWindowAttribute(handle, 33, ref round, sizeof(int));
        }

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

        private void UpdateWindowStateVisuals()
        {
            var maximized = this.WindowState is WindowState.Maximized or WindowState.FullScreen;

            if (this.ContentRoot != null)
                this.ContentRoot.CornerRadius = maximized ? default : new CornerRadius(8);

            if (this.TitleBar != null)
                this.TitleBar.Margin = maximized ? new Thickness(16, 0, 16, 0) : default;

            if (this.MaximizeIcon != null)
                this.MaximizeIcon.IsVisible = !maximized;

            if (this.RestoreIcon != null)
                this.RestoreIcon.IsVisible = maximized;
        }

        private const double ResizeBorderDips = 5;

        /// <summary>
        /// The right edge gets a narrower band: the page scroll bar runs along it, and only the
        /// outer few pixels can go to resizing without taking the bar's own presses.
        /// </summary>
        private const double EastResizeBorder = 3;

        private static readonly Cursor WestEastCursor = new Cursor(StandardCursorType.SizeWestEast);
        private static readonly Cursor NorthSouthCursor = new Cursor(StandardCursorType.SizeNorthSouth);
        private static readonly Cursor NorthWestSouthEastCursor = new Cursor(StandardCursorType.TopLeftCorner);
        private static readonly Cursor NorthEastSouthWestCursor = new Cursor(StandardCursorType.TopRightCorner);

        private void ContentRoot_PointerPressed(object? sender, PointerPressedEventArgs e)
        {
            if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
                return;

            // The window keeps its client area inside the frame, so the frame hands out no resize
            // border and the app has to start the drag from the edge band itself.
            var edge = this.GetResizeEdge(e.GetPosition(this));
            if (edge != null)
            {
                this.BeginResizeDrag(edge.Value, e);
                e.Handled = true;
                return;
            }

            if ((e.Source as Visual)?.FindAncestorOfType<TextBox>(true) != null)
                return;

            this.FocusManager?.Focus(null, NavigationMethod.Unspecified, KeyModifiers.None);
        }

        private void OnContentRootEdgeTunnel(object? sender, PointerPressedEventArgs e)
        {
            if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
                return;

            if ((e.Source as Visual)?.FindAncestorOfType<ScrollBar>(true) != null)
                return;

            var edge = this.GetResizeEdge(e.GetPosition(this));
            if (edge is not (WindowEdge.East or WindowEdge.NorthEast or WindowEdge.SouthEast))
                return;

            this.BeginResizeDrag(edge.Value, e);
            e.Handled = true;
        }

        private void ContentRoot_PointerMoved(object? sender, PointerEventArgs e)
        {
            if ((e.Source as Visual)?.FindAncestorOfType<ScrollBar>(true) != null)
            {
                this.UpdateEdgeCursor(null);
                return;
            }

            this.UpdateEdgeCursor(this.GetResizeEdge(e.GetPosition(this)));
        }

        private WindowEdge? GetResizeEdge(Point position)
        {
            var bounds = this.Bounds;
            if (bounds.Width <= 0 || bounds.Height <= 0)
                return null;

            var west = position.X <= ResizeBorderDips;
            var east = position.X >= bounds.Width - EastResizeBorder;
            var north = position.Y <= ResizeBorderDips;
            var south = position.Y >= bounds.Height - ResizeBorderDips;

            if (north && west)
                return WindowEdge.NorthWest;
            if (north && east)
                return WindowEdge.NorthEast;
            if (south && west)
                return WindowEdge.SouthWest;
            if (south && east)
                return WindowEdge.SouthEast;
            if (west)
                return WindowEdge.West;
            if (east)
                return WindowEdge.East;
            if (north)
                return WindowEdge.North;
            if (south)
                return WindowEdge.South;

            return null;
        }

        private void UpdateEdgeCursor(WindowEdge? edge)
        {
            var cursor = edge switch
            {
                WindowEdge.NorthWest or WindowEdge.SouthEast => MainWindow.NorthWestSouthEastCursor,
                WindowEdge.NorthEast or WindowEdge.SouthWest => MainWindow.NorthEastSouthWestCursor,
                WindowEdge.West or WindowEdge.East => MainWindow.WestEastCursor,
                WindowEdge.North or WindowEdge.South => MainWindow.NorthSouthCursor,
                _ => null
            };

            if (!ReferenceEquals(this.Cursor, cursor))
                this.Cursor = cursor;
        }

        private void ContentRoot_DragOver(object? sender, DragEventArgs e)
        {
            e.DragEffects = e.DataTransfer.Contains(DataFormat.File) ? DragDropEffects.Copy : DragDropEffects.None;
            e.Handled = true;
        }

        private async void ContentRoot_Drop(object? sender, DragEventArgs e)
        {
            e.Handled = true;

            var items = e.DataTransfer.TryGetFiles();
            if (items == null)
                return;

            var paths = new List<(string Path, bool IsFolder)>();

            foreach (var item in items)
            {
                var path = item.TryGetLocalPath();
                if (!string.IsNullOrEmpty(path))
                    paths.Add((path, item is IStorageFolder));
            }

            if (this.DataContext is MainWindowViewModel vm)
            {
                await vm.CommitInputPathAsync();
                vm.AddInputs(paths);
            }
        }

        private void TitleBar_PointerPressed(object? sender, PointerPressedEventArgs e)
        {
            if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
                return;

            if ((e.Source as Visual)?.FindAncestorOfType<Button>(true) != null)
                return;

            if (e.ClickCount == 2)
            {
                this.ToggleMaximized();
                return;
            }

            if (this.WindowState == WindowState.Normal)
                this.BeginMoveDrag(e);
        }

        private void Minimize_Click(object? sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void Maximize_Click(object? sender, RoutedEventArgs e)
        {
            this.ToggleMaximized();
        }

        private void Close_Click(object? sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void ToggleMaximized()
        {
            if (!this.CanResize)
                return;

            this.WindowState = this.WindowState == WindowState.Maximized
                ? WindowState.Normal
                : WindowState.Maximized;
        }

        protected override void OnClosing(WindowClosingEventArgs e)
        {
            if (this.DataContext is MainWindowViewModel vm)
                vm.Shutdown();

            base.OnClosing(e);
        }
    }
}
