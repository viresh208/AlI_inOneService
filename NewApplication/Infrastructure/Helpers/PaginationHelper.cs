namespace StudyConfigurationWizard.Infrastructure.Helpers
{
    public class PaginationHelper
    {
        public static (List<T> Items, int TotalCount) Paginate<T>(
        IEnumerable<T> query,
        int pageNumber,
        int pageSize)
        {
            // Get the total count of items
            var totalCount = query.Count();

            // Fetch the paginated data
            var items = query
                .Skip((pageNumber)*pageSize)
                .Take(pageSize)
                .ToList();

            return (items, totalCount);
        }
    }
}
