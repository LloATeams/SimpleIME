using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using WpfButton = System.Windows.Controls.Button;
using WpfControl = System.Windows.Controls.Control;
using WpfBrushes = System.Windows.Media.Brushes;
using WpfColor = System.Windows.Media.Color;
using WpfHorizontalAlignment = System.Windows.HorizontalAlignment;
using WpfVerticalAlignment = System.Windows.VerticalAlignment;

namespace GeoGwoIME
{
    public partial class InputWindow : Window
    {
        private readonly PinyinIME _ime;
        private readonly DispatcherTimer _hideTimer;
        private bool _isChineseMode = true;
        private bool _isFullWidth = false;
        private bool _isVisible = false;
        
        // For drag functionality
        private System.Windows.Point _lastMousePosition;
        private bool _isDragging;

        public InputWindow(PinyinIME ime)
        {
            InitializeComponent();
            _ime = ime;
            
            // Setup hide timer
            _hideTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(5) };
            _hideTimer.Tick += (s, e) => HideWindow();
            
            // Wire up IME events
            _ime.CandidatesChanged += OnCandidatesChanged;
            _ime.InputChanged += OnInputChanged;
            
            // Add candidate button style
            AddCandidateButtonStyle();
            
            // Position window at bottom center
            PositionWindow();
        }

        private void Window_Deactivated(object? sender, EventArgs e)
        {
            // Optionally hide when losing focus
            // HideWindow();
        }

        private void AddCandidateButtonStyle()
        {
            var style = new Style(typeof(WpfButton));
            style.Setters.Add(new Setter(WpfControl.BackgroundProperty, WpfBrushes.Transparent));
            style.Setters.Add(new Setter(WpfControl.BorderThicknessProperty, new Thickness(0)));
            style.Setters.Add(new Setter(WpfControl.PaddingProperty, new Thickness(8, 4, 8, 4)));
            style.Setters.Add(new Setter(WpfControl.MarginProperty, new Thickness(2)));
            style.Setters.Add(new Setter(WpfControl.FontSizeProperty, 14.0));
            style.Setters.Add(new Setter(WpfControl.ForegroundProperty, new SolidColorBrush(WpfColor.FromRgb(26, 26, 26))));
            
            var template = new ControlTemplate(typeof(WpfButton));
            var borderFactory = new FrameworkElementFactory(typeof(Border));
            borderFactory.Name = "border";
            borderFactory.SetValue(Border.BackgroundProperty, WpfBrushes.Transparent);
            borderFactory.SetValue(Border.CornerRadiusProperty, new CornerRadius(4));
            borderFactory.SetValue(Border.PaddingProperty, new Thickness(8, 4, 8, 4));
            
            var contentPresenter = new FrameworkElementFactory(typeof(ContentPresenter));
            contentPresenter.SetValue(ContentPresenter.HorizontalAlignmentProperty, WpfHorizontalAlignment.Center);
            contentPresenter.SetValue(ContentPresenter.VerticalAlignmentProperty, WpfVerticalAlignment.Center);
            borderFactory.AppendChild(contentPresenter);
            
            template.VisualTree = borderFactory;
            
            var hoverTrigger = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
            hoverTrigger.Setters.Add(new Setter(WpfControl.BackgroundProperty, new SolidColorBrush(WpfColor.FromRgb(243, 243, 243))));
            template.Triggers.Add(hoverTrigger);
            
            var pressedTrigger = new Trigger { Property = System.Windows.Controls.Primitives.ButtonBase.IsPressedProperty, Value = true };
            pressedTrigger.Setters.Add(new Setter(WpfControl.BackgroundProperty, new SolidColorBrush(WpfColor.FromRgb(229, 229, 229))));
            template.Triggers.Add(pressedTrigger);
            
            style.Setters.Add(new Setter(WpfControl.TemplateProperty, template));
            
            Resources.Add("CandidateButtonStyle", style);
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // Setup global mouse hook for capturing keys when window is hidden
            MouseLeftButtonDown += (s, args) =>
            {
                if (args.LeftButton == MouseButtonState.Pressed)
                {
                    _isDragging = true;
                    _lastMousePosition = args.GetPosition(this);
                    DragMove();
                }
            };
            
            MouseLeftButtonUp += (s, args) =>
            {
                _isDragging = false;
            };
            
            MouseMove += (s, args) =>
            {
                if (_isDragging)
                {
                    var currentPosition = args.GetPosition(this);
                    var diff = currentPosition - _lastMousePosition;
                    Left += diff.X;
                    Top += diff.Y;
                }
            };
            
            // Start hidden, will show when input starts
            HideWindow();
        }

        private void PositionWindow()
        {
            // Get screen dimensions
            var screenWidth = SystemParameters.PrimaryScreenWidth;
            var screenHeight = SystemParameters.PrimaryScreenHeight;
            
            // Position at bottom center with margin
            Left = (screenWidth - Width) / 2;
            Top = screenHeight - Height - 100;
        }

        public void ShowWindow()
        {
            PositionWindow();
            if (!IsVisible)
            {
                Show();
            }
            Activate();
            Topmost = true;
            _isVisible = true;
            _hideTimer.Stop();
            if (string.IsNullOrEmpty(Title) || !Title.StartsWith("GeoGwo"))
            {
                Title = "GeoGwo输入法";
            }
        }

        public void HideWindow()
        {
            if (IsVisible)
            {
                Hide();
            }
            _isVisible = false;
        }

        private void ResetHideTimer()
        {
            _hideTimer.Stop();
            _hideTimer.Start();
        }

        private void OnCandidatesChanged(object? sender, EventArgs e)
        {
            try
            {
                Dispatcher.Invoke(() =>
                {
                    UpdateCandidateDisplay();
                    if (_ime.Candidates.Count > 0 && !IsVisible)
                    {
                        ShowWindow();
                    }
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[Error] OnCandidatesChanged: {ex.Message}");
            }
        }

        private void OnInputChanged(object? sender, EventArgs e)
        {
            try
            {
                Dispatcher.Invoke(() =>
                {
                    UpdateInputDisplay();
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[Error] OnInputChanged: {ex.Message}");
            }
        }

        public void UpdateCandidates(List<CandidateWord> candidates)
        {
            try
            {
                Dispatcher.Invoke(() =>
                {
                    _ime.Candidates.Clear();
                    foreach (var c in candidates)
                    {
                        _ime.Candidates.Add(c);
                    }
                    UpdateCandidateDisplay();
                    if (candidates.Count > 0)
                    {
                        ShowWindow();
                    }
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[Error] UpdateCandidates: {ex.Message}");
            }
        }

        public void UpdateInput(string input)
        {
            Dispatcher.Invoke(() =>
            {
                InputDisplay.Text = input;
            });
        }

        private void UpdateCandidateDisplay()
        {
            var candidates = _ime.Candidates;
            
            if (candidates.Count == 0)
            {
                CandidateList.Visibility = Visibility.Collapsed;
                EmptyState.Visibility = Visibility.Visible;
                
                if (!string.IsNullOrEmpty(_ime.PinyinInput))
                {
                    PinyinDisplay.Text = _ime.PinyinInput + ":";
                    PinyinDisplay.Visibility = Visibility.Visible;
                }
                else
                {
                    PinyinDisplay.Visibility = Visibility.Collapsed;
                }
            }
            else
            {
                CandidateList.Visibility = Visibility.Visible;
                EmptyState.Visibility = Visibility.Collapsed;
                
                PinyinDisplay.Text = _ime.PinyinInput + ":";
                PinyinDisplay.Visibility = Visibility.Visible;
                
                // Create display items with number prefix
                var displayItems = new List<string>();
                for (int i = 0; i < Math.Min(candidates.Count, 9); i++)
                {
                    displayItems.Add($"{i + 1}. {candidates[i].Text}");
                }
                
                CandidateList.ItemsSource = displayItems;
            }
        }

        private void UpdateInputDisplay()
        {
            if (!string.IsNullOrEmpty(_ime.PinyinInput))
            {
                PinyinDisplay.Text = _ime.PinyinInput + ":";
                PinyinDisplay.Visibility = Visibility.Visible;
            }
            else
            {
                PinyinDisplay.Visibility = Visibility.Collapsed;
            }
        }

        private void CandidateButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is WpfButton button && button.Content is string content)
            {
                var parts = content.Split('.');
                if (parts.Length > 1 && int.TryParse(parts[0], out int index))
                {
                    _ime.SelectCandidate(index - 1);
                }
            }
        }

        private void Window_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            // Handle number keys for candidate selection
            if (e.Key >= Key.D1 && e.Key <= Key.D9)
            {
                var index = e.Key - Key.D1;
                _ime.SelectCandidate(index);
                e.Handled = true;
            }
            else if (e.Key >= Key.NumPad1 && e.Key <= Key.NumPad9)
            {
                var index = e.Key - Key.NumPad1;
                _ime.SelectCandidate(index);
                e.Handled = true;
            }
            else if (e.Key == Key.Space)
            {
                _ime.ProcessKey(' ');
                e.Handled = true;
            }
            else if (e.Key == Key.Back)
            {
                _ime.ProcessKey('\b');
                e.Handled = true;
            }
            else if (e.Key == Key.Escape)
            {
                _ime.ProcessKey('\x1B');
                HideWindow();
                e.Handled = true;
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            HideWindow();
        }

        public void ToggleMode()
        {
            _isChineseMode = !_isChineseMode;
            ModeText.Text = _isChineseMode ? "中" : "英";
        }

        public void ToggleFullWidth()
        {
            _isFullWidth = !_isFullWidth;
        }

        public void TogglePunctuation()
        {
            // Toggle between Chinese and English punctuation
        }

        public void SetTitle(string title)
        {
            Title = title;
        }
    }
}
