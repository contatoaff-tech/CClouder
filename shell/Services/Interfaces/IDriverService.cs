using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CClouder.Services.Interfaces
{
    public interface IDriverService
    {
        Task<List<object>> GetDriversAsync(CancellationToken ct = default);
    }
}