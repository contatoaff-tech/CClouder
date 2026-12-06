using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CClouder;

namespace CClouder.Services.Interfaces
{
    public interface ICleanerService
    {
        Task<(List<Category> categories, ulong totalSize, int totalCount)> ScanCategoriesAsync(
            List<string> selectedCategoryIds,
            Action<object>? onProgress = null,
            CancellationToken ct = default);

        Task<(ulong freedBytes, int freedCount, List<string> errors)> CleanSelectedAsync(
            List<Item> items,
            DateTime? cutoff = null,
            CancellationToken ct = default);

        List<Category> BuildDefaultCategories();
        Item? ResolveCleanItem(string id);
    }
}