namespace StudentManagement.UI.Helpers
{
    public class PaginatedList<T>
    {
        public List<T> Items { get; set; }
        public int PageIndex { get; set; }
        public int TotalPages { get; set; }
        public int TotalItems { get; set; }

        public bool HasPreviousPage => PageIndex > 1;
        public bool HasNextPage => PageIndex < TotalPages;

        public PaginatedList(List<T> items, int count,
            int pageIndex, int pageSize)
        {
            Items = items;
            PageIndex = pageIndex;
            TotalItems = count;
            TotalPages = (int)Math.Ceiling(
                count / (double)pageSize);
        }

        public static PaginatedList<T> Create(
            List<T> source, int pageIndex, int pageSize)
        {
            var count = source.Count;
            var items = source
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return new PaginatedList<T>(
                items, count, pageIndex, pageSize);
        }
    }
}