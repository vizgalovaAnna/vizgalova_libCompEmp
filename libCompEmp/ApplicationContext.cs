using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace libCompEmp
{
    public class ApplicationContext : IDisposable
    {
        public ObservableCollection<Company> Companies { get; } = new ObservableCollection<Company>();
        private bool _disposed;

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            GC.SuppressFinalize(this);
        }
    }
}