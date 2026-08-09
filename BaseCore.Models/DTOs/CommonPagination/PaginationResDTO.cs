namespace BaseCore.Models.DTOs.CommonPagination
{
    public abstract class PaginationResDTO<T>
         where T : class
    {
        public int TotalRecord { get; set; }

        public IEnumerable<T> Records { get; set; }
    }
}
