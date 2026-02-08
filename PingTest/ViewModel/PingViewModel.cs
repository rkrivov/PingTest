using PingTest.Commands;
using PingTest.Utils;
using System.Collections.ObjectModel;
using System.Net;
using System.Windows;

namespace PingTest.ViewModel
{
    public class PingViewModel : ViewModelBase
    {
        private ObservableCollection<HostViewModel> hostViewModels = new();
        public ObservableCollection<HostViewModel> HostViewModels
        {
            get
            {
                return hostViewModels;
            }
            set
            {
                hostViewModels = value;
                OnProperyChanged();
            }
        }

        private string address = string.Empty;
        public string Address
        {
            get
            {
                return address;
            }
            set
            {
                address = value;
                OnProperyChanged();
            }
        }

        private bool isEnabled = true;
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

        private string statusMessage = string.Empty;
        public string StatusMessage
        {
            get
            {
                return statusMessage;
            }
            set
            {
                statusMessage = value;
                OnProperyChanged();
            }
        }

        private readonly DelegateCommand cLearCommand;
        public DelegateCommand ClearCommand
        {
            get
            {
                return cLearCommand;
            }
        }

        private DelegateCommand addCommand;
        public DelegateCommand AddCommand
        {
            get
            {
                return addCommand;
            }
        }

        private readonly DelegateCommand refreshCommand;
        public DelegateCommand RefreshCommand
        {
            get
            {
                return refreshCommand;
            }
        }

        private readonly DelegateCommand deleteCommand;
        public DelegateCommand DeleteCommand
        {
            get
            {
                return deleteCommand;
            }
        }

        public PingViewModel()
        {
            cLearCommand = new DelegateCommand(parm =>
            {
                HostViewModels.Clear();
            });

            addCommand = new DelegateCommand(parm =>
            {
                Add(SysSequence.NextValue, parm as string ?? string.Empty);
            });

            deleteCommand = new DelegateCommand(parm =>
            {
                Remove(parm as string ?? string.Empty);
            });

            refreshCommand = new DelegateCommand(parm =>
            {
                Refresh();
            });
        }

        /*
        public void Load()
        {
            /.*
            DatabaseAccessObject.Repository.CreateTable()
                .ContinueWith(task =>
                {
                    if (task.IsCompleted)
                    {
                        DatabaseAccessObject.Repository.GetEntities().ContinueWith(task =>
                        {
                            if (task.IsFaulted)
                            {
                                StatusMessage = $"Exception: {task.Exception.Message}";
                            }
                            else
                            {
                                var results = task.Result?.ToList() ?? new List<HostEntity>();

                                foreach (var entity in results)
                                {
                                    AppendAddress(entity.Caption, entity.HostOrAddress);
                                }
                            }
                        });
                    }
                });
            *./
        }
        */

        async private Task SaveAsync()
        {
            /*
            await DatabaseAccessObject.Repository.CreateTable();

            foreach (var item in HostViewModels)
            {
                var entity = new HostEntity
                {
                    Caption = item.Caption,
                    HostOrAddress = item.HostNameOrAddress
                };

                await DatabaseAccessObject.Repository.InsertOrUpdate(entity);
            }
            */
        }

        /*
        public void Save()
        {
            // SaveAsync().Wait();
        }
        */

        public void Refresh()
        {
            IsEnabled = false;

            try
            {
                StatusMessage = "Refreshing...";
                int size = HostViewModels.Count;

                for (int idx = 0; idx < size; idx++)
                {
                    HostViewModel hostViewModel = hostViewModels[idx];

                    if (hostViewModel.IsEnabled)
                    {
                        hostViewModel.Refresh();
                    }
                }
            }
            finally
            {
                StatusMessage = string.Empty;
                IsEnabled = true;
            }
        }

        private void AppendAddress(int orderIndex, string caption, string address)
        {
            var itemsList = hostViewModels.ToList();
            var item = itemsList.Count > 0
                ? itemsList.FirstOrDefault(item => item.HostNameOrAddress.Equals(address))
                : null;

            if (item == null)
            {
                var hostViewModel = new HostViewModel(orderIndex)
                {
                    HostNameOrAddress = address,
                    Caption = caption.ToUpper()
                };

                Application.Current.Dispatcher.Invoke(() =>
                {
                    ObservableCollection<HostViewModel> newCollection = new ObservableCollection<HostViewModel>(hostViewModels);

                    newCollection.Add(hostViewModel);
                    HostViewModels.Clear();

                    HostViewModels = new ObservableCollection<HostViewModel>(newCollection.OrderBy(item => item.OrderIndex));
                });

                hostViewModel.Refresh();
            }
        }

        public void Add(int orderIndex, string hostOrAddress)
        {
            StatusMessage = string.Empty;

            if (string.IsNullOrEmpty(hostOrAddress))
            {
                throw new ArgumentNullException(nameof(hostOrAddress));
            }

            Dns.GetHostAddressesAsync(hostOrAddress).ContinueWith(task =>
            {
                if (task.IsFaulted)
                {
                    StatusMessage = $"Exception: {task.Exception.Message}";
                }
                else
                {
                    if (task.Result.Length > 0)
                    {
                        foreach (IPAddress address in task.Result)
                        {
                            AppendAddress(orderIndex, hostOrAddress, address.ToString());
                        }
                    }
                    else
                    {
                        AppendAddress(orderIndex, hostOrAddress, hostOrAddress);
                    }
                }
            });
        }
        public void Add(int orderIndex, string caption, string address)
        {
            if (string.IsNullOrEmpty(address))
            {
                throw new ArgumentNullException(nameof(address));
            }

            AppendAddress(orderIndex, caption, address);
        }

        public void AddDefault()
        {
            Add(int.MaxValue, Address);
        }

        public void Remove(string address)
        {
            if (string.IsNullOrEmpty(address))
            {
                throw new ArgumentNullException(nameof(address));
            }

            var item = HostViewModels.FirstOrDefault(item => item.HostNameOrAddress.Equals(address));

            if (item is not null)
            {
                HostViewModels.Remove(item);
            }
        }
    }
}
