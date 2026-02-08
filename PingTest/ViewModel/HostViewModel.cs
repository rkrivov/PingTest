using Microsoft.Toolkit.Uwp.Notifications;
using PingTest.Commands;
using PingTest.Utils;
using System.Windows;
using System.Windows.Media;

namespace PingTest.ViewModel
{
    public class HostViewModel : ViewModelBase
    {
        private readonly Guid id = Guid.NewGuid();
        private readonly int orderIndex = 0;
        private Brush foreground = Brushes.Black;
        private Brush background = Brushes.WhiteSmoke;
        private string message = string.Empty;
        private string hostNameOrAddress = string.Empty;
        private string caption = string.Empty;
        private string imageSrc = string.Empty;
        private bool isEnabled = true;
        private FontWeight fontWeight = FontWeights.Normal;
        private DateTime lastRefresh = DateTime.MinValue;
        private TimeSpan timeSpan;
        private Timer? timer = null;

        private readonly DelegateCommand refreshCommand;

        public Guid Id
        {
            get
            {
                return id;
            }
        }

        public int OrderIndex
        {
            get
            {
                return orderIndex;
            }
        }

        public Brush Foreground
        {
            get
            {
                return foreground;
            }
            set
            {
                foreground = value;
                OnProperyChanged();
            }
        }

        public Brush Background
        {
            get
            {
                return background;
            }

            set
            {
                background = value;
                OnProperyChanged();
            }
        }
        public string Message
        {
            get
            {
                return message;
            }
            set
            {
                message = value;
                OnProperyChanged();
            }
        }
        public string HostNameOrAddress
        {
            get
            {
                return hostNameOrAddress;
            }
            set
            {
                hostNameOrAddress = value;
                OnProperyChanged();
            }
        }
        public string Caption
        {
            get
            {
                return caption;
            }
            set
            {
                caption = value;
                OnProperyChanged();
            }
        }
        public string ImageSrc
        {
            get
            {
                return imageSrc;
            }
            set
            {
                imageSrc = value;
                OnProperyChanged();
            }
        }
        public bool IsEnabled
        {
            get
            {
                return isEnabled;
            }
            set
            {
                isEnabled = value;
                OnProperyChanged();
            }
        }
        public FontWeight FontWeight
        {
            get
            {
                return fontWeight;
            }
            set
            {
                fontWeight = value;
                OnProperyChanged();
            }
        }
        public DateTime LastRefresh
        {
            get
            {
                return lastRefresh;
            }
            set
            {
                lastRefresh = value;
                OnProperyChanged();
            }
        }

        public TimeSpan TimeSpan
        {
            get
            {
                return timeSpan;
            }
            set
            {
                timeSpan = value;
                OnProperyChanged();
            }
        }

        public DelegateCommand RefreshCommand
        {
            get
            {
                return refreshCommand;
            }
        }

        public HostViewModel()
        {
            refreshCommand = new DelegateCommand(parm =>
            {
                Refresh();
            });
        }

        public HostViewModel(int orderIndex)
        {
            this.orderIndex = orderIndex;

            refreshCommand = new DelegateCommand(parm =>
            {
                Refresh();
            });
        }

        private void StartTimer(Boolean paused)
        {
            timer?.Dispose();
            timer = null;

            var timeSpan = new TimeSpan(0, 2, 30);
            var period = timeSpan.TotalMilliseconds;

            TimerCallback tm = new TimerCallback(RefreshTimerCallback);

            timer = new Timer(tm, this, paused ? (int)period : 0, (int)period);
        }

        private void StopTimer()
        {
            if (timer is not null)
            {
                timer.Dispose();
                timer = null;
            }
        }

        private static void ShowToast(string caption, string message)
        {
            // Requires Microsoft.Toolkit.Uwp.Notifications NuGet package version 7.0 or greater
            new ToastContentBuilder()
                // .AddArgument("action", "viewConversation")
                // .AddArgument("conversationId", 9813)
                .AddText(caption)
                .AddText(message)
                .Show(); // Not seeing the Show() method? Make sure you have version 7.0, and if you're using .NET 6 (or later), then your TFM must be net6.0-windows10.0.17763.0 or greater

        }

        private void DoRefresh()
        {
            IsEnabled = false;
            Message = $"Ping... ";
            FontWeight = FontWeights.Normal;

            Foreground = Brushes.Gray;
            Background = Brushes.WhiteSmoke;

            PingHelper.CheckPingAsync(hostNameOrAddress).ContinueWith(task =>
            {
                if (task.IsFaulted)
                {
                    Message = $"Exception: {task.Exception.Message}";
                    Foreground = Brushes.LightGoldenrodYellow;
                    Background = Brushes.LightCoral;
                    ImageSrc = string.Empty;
                    FontWeight = FontWeights.Bold;
                    ShowToast("Exception", task.Exception.Message);
                }
                else
                {
                    if (task.Result.IsSuccess)
                    {
                        Message = task.Result.Data ?? string.Empty;
                        Foreground = Brushes.Green;
                        Background = Brushes.Transparent;
                        ImageSrc = string.Empty;
                        FontWeight = FontWeights.Medium;

                    }
                    else
                    {
                        Message = task.Result.Data ?? task.Result.Message;
                        Foreground = Brushes.LightYellow;
                        Background = Brushes.LightCoral;
                        ImageSrc = string.Empty;
                        FontWeight = FontWeights.Bold;

                        ShowToast("Ping failed", $"Ping {caption} ({hostNameOrAddress}) failed: {message}!");
                    }
                }

                IsEnabled = true;
                TimeSpan = LastRefresh == DateTime.MinValue ? TimeSpan.Zero : DateTime.Now - LastRefresh;
                LastRefresh = DateTime.Now;
            });
        }

        public void Refresh()
        {
            StopTimer();
            StartTimer(false);
        }

        private static void RefreshTimerCallback(object? obj)
        {
            if (obj is HostViewModel hostViewModel)
            {
                hostViewModel.DoRefresh();
            }
        }

        public override bool Equals(object? obj)
        {
            if (obj is null)
            {
                return false;
            }

            if (obj is HostViewModel hostViewModel)
            {
                if (hostViewModel.id.Equals(this.id))
                {
                    return true;
                }

                if (hostNameOrAddress.Equals(hostViewModel.hostNameOrAddress))
                {
                    return true;
                }
            }

            if (obj is Guid guid)
            {
                if (id.Equals(guid))
                {
                    return true;
                }
            }

            if (obj is string address)
            {
                if (hostNameOrAddress.Equals(address))
                {
                    return true;
                }
            }

            return false;
        }

        public override int GetHashCode()
        {
            int ret = base.GetHashCode();

            ret += id.GetHashCode();

            if (!string.IsNullOrEmpty(caption))
            {
                ret += caption.GetHashCode();
            }

            if (!string.IsNullOrEmpty(hostNameOrAddress))
            {
                ret += hostNameOrAddress.GetHashCode();
            }

            return ret;
        }
    }
}
