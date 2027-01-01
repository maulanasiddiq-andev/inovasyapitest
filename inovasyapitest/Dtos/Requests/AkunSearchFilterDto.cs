using inovasyapitest.Dtos.Filter;

namespace inovasyapitest.Dtos.Requests
{
    public class AkunSearchFilterDto : SearchSortFilterPagingDto
    {
        public AkunSearchFilterDto()
        {
            IsValueDisPlay = true;
            ExceptAkunIds = new List<string>();
        }

        public bool IsForPenjualan { get; set; }
        public bool IsForPembelian { get; set; }
        public bool IsForCashIn { get; set; }
        public bool IsForCashOut { get; set; }
        public List<IdDisplayFilterDto>? FilterJenisAkun { get; set; }
        public List<IdDisplayFilterDto>? FilterSubAkun { get; set; }
        public List<string> ExceptAkunIds { get; set; }
    }
}