#nullable disable

/**
 * Steamless - Copyright (c) 2015 - 2024 atom0s [atom0s@live.com]
 *
 * This work is licensed under the Creative Commons Attribution-NonCommercial-NoDerivatives 4.0 International License.
 * To view a copy of this license, visit http://creativecommons.org/licenses/by-nc-nd/4.0/ or send a letter to
 * Creative Commons, PO Box 1866, Mountain View, CA 94042, USA.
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
    using Avalonia.Input;
    using Avalonia.Interactivity;
    using Avalonia.Threading;
    using Avalonia.VisualTree;
    using Controls;
    using Host.Model;
    using Steamless.ViewModel;
    using System;
    using System.Collections.Specialized;

    /// <summary>
    /// The main page. Both of its flyouts animate through <see cref="FlyoutMotion"/>, and the log
    /// follows its own items, so the page holds no flyout state.
    /// </summary>
    public partial class MainView : UserControl
    {
        private readonly double m_FieldHeight;
        private MainWindowViewModel m_ViewModel;
        private bool m_ScrollPending;
        private bool m_InputLayoutPending;

        /// <summary>
        /// Where the swap is heading. The Height property itself reads the animated value mid
        /// fold, so the log fit needs the target or it would size against the frame.
        /// </summary>
        private double m_InputSwapTarget;

        public MainView()
        {
            this.InitializeComponent();

            this.m_FieldHeight = this.InputSwap.Height;
            this.m_InputSwapTarget = this.m_FieldHeight;

            // The log takes the height the sections above leave. A star row cannot do that here:
            // a scroll viewer measures its content with unlimited space, so the row would hand
            // the log its full content height instead.
            this.SectionScroll.SizeChanged += (_, _) => this.FitLog(animate: false);
            this.Loaded += (_, _) =>
            {
                this.UpdateInputSwap();
                this.FitLog();

                // The first fit can run before the viewer reports a viewport; one post-layout
                // pass covers that, so a fresh window never keeps the log at its floor.
                Dispatcher.UIThread.Post(() => this.FitLog(), DispatcherPriority.Background);
            };
        }

        protected override void OnDataContextChanged(EventArgs e)
        {
            base.OnDataContextChanged(e);

            if (this.m_ViewModel != null)
            {
                ((INotifyCollectionChanged)this.m_ViewModel.Log).CollectionChanged -= this.OnLogCollectionChanged;
                ((INotifyCollectionChanged)this.m_ViewModel.Inputs).CollectionChanged -= this.OnInputsCollectionChanged;
            }

            this.m_ViewModel = this.DataContext as MainWindowViewModel;

            if (this.m_ViewModel != null)
            {
                ((INotifyCollectionChanged)this.m_ViewModel.Log).CollectionChanged += this.OnLogCollectionChanged;
                ((INotifyCollectionChanged)this.m_ViewModel.Inputs).CollectionChanged += this.OnInputsCollectionChanged;
            }

            this.UpdateInputSwap();
            this.FitLog();
        }

        private void OnLogCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            // A run can add a burst of lines before the dispatcher gets a turn, so one pending
            // scroll is enough; scrolling on every add would queue a post per line.
            if (e.Action != NotifyCollectionChangedAction.Add || this.m_ScrollPending)
                return;

            this.m_ScrollPending = true;
            Dispatcher.UIThread.Post(() =>
            {
                this.m_ScrollPending = false;

                var last = this.LogList.ItemCount - 1;
                if (last >= 0)
                    this.LogList.ScrollIntoView(last);
            }, DispatcherPriority.Background);
        }

        private void OnInputsCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (this.m_InputLayoutPending)
                return;

            this.m_InputLayoutPending = true;
            Dispatcher.UIThread.Post(() =>
            {
                this.m_InputLayoutPending = false;
                this.UpdateInputSwap();
                this.FitLog();
            }, DispatcherPriority.Background);
        }

        /// <summary>
        /// Moves the input area between the field and the card. The card is measured without the
        /// swap's height limit, because the clip would otherwise cap its target at the height it is
        /// growing from.
        /// </summary>
        private void UpdateInputSwap()
        {
            if (this.m_ViewModel == null)
                return;

            if (!this.m_ViewModel.IsMultiInput)
            {
                this.m_InputSwapTarget = this.m_FieldHeight;
            }
            else
            {
                var width = this.InputSwap.Bounds.Width;
                if (width <= 0)
                    return;

                this.InputCard.Measure(new Size(width, double.PositiveInfinity));
                this.m_InputSwapTarget = this.InputCard.DesiredSize.Height;
            }

            this.InputSwap.Height = this.m_InputSwapTarget;
        }

        private void FitLog(bool animate = true)
        {
            var viewport = this.SectionScroll.Viewport.Height;
            if (viewport <= 0)
                return;

            var used = 0.0;

            foreach (var child in this.SectionStack.Children)
            {
                if (child == this.LogGroup)
                    continue;

                var childHeight = child.Bounds.Height;

                if (child == this.InputGroup)
                    childHeight += this.m_InputSwapTarget - this.InputSwap.Bounds.Height;

                used += childHeight + child.Margin.Top + child.Margin.Bottom;
            }

            var height = Math.Max(
                this.LogGroup.MinHeight,
                viewport - used - this.LogGroup.Margin.Top - this.LogGroup.Margin.Bottom);

            var current = this.LogGroup.Height;

            if (!double.IsNaN(current) && Math.Abs(current - height) <= 0.5)
                return;

            if (animate)
            {
                this.LogGroup.Height = height;
                return;
            }

            // A live resize must not restart the height transition on every frame.
            var transitions = this.LogGroup.Transitions;
            this.LogGroup.Transitions = null;
            this.LogGroup.Height = height;
            this.LogGroup.Transitions = transitions;
        }

        private void RemoveInput_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Control)?.DataContext is InputItem item)
                this.m_ViewModel?.RemoveInput(item);
        }

        private async void InputPath_LostFocus(object sender, RoutedEventArgs e)
        {
            if (this.m_ViewModel != null)
                await this.m_ViewModel.CommitInputPathAsync();
        }

        private async void InputPath_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter)
                return;

            e.Handled = true;

            if (this.m_ViewModel != null)
                await this.m_ViewModel.CommitInputPathAsync();
        }

        private void InputPicker_FileRequested(object sender, EventArgs e)
        {
            if (sender is InputPicker picker && picker.Owner != null)
                this.PickFile(picker.Owner);
        }

        private void InputPicker_FolderRequested(object sender, EventArgs e)
        {
            if (sender is InputPicker picker && picker.Owner != null)
                this.PickFolder(picker.Owner);
        }

        private void PickFile(Control flyoutOwner)
        {
            FlyoutMotion.Close(flyoutOwner);

            if (this.DataContext is MainWindowViewModel vm)
                vm.SelectFileCommand.Execute(null);
        }

        private void PickFolder(Control flyoutOwner)
        {
            FlyoutMotion.Close(flyoutOwner);

            if (this.DataContext is MainWindowViewModel vm)
                vm.SelectFolderCommand.Execute(null);
        }

        private void PluginList_PointerReleased(object sender, PointerReleasedEventArgs e)
        {
            // A pick ends the interaction, the same way a click outside the flyout does.
            if ((e.Source as Visual)?.FindAncestorOfType<ListBoxItem>(true) != null)
                FlyoutMotion.Close(this.PluginButton);
        }

        private void PluginList_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key is Key.Escape or Key.Enter or Key.Space)
                FlyoutMotion.Close(this.PluginButton);
        }

        private void PluginList_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key is Key.Enter or Key.Space)
                FlyoutMotion.Close(this.PluginButton);
        }
    }
}
