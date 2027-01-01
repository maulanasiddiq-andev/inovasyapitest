using AutoMapper;
using inovasyapitest.Constants;
using inovasyapitest.Dtos.Masterdata;
using inovasyapitest.Dtos.Requests;
using inovasyapitest.Dtos.Response;
using inovasyapitest.Models;
using inovasyapitest.Models.Masterdata;
using Microsoft.EntityFrameworkCore;
using inovasyapitest.Extensions;

namespace inovasyapitest.Repositories.Masterdata
{
    public class PelangganRepository
    {
        private readonly AzPosDBContext dBContext;
        private readonly IMapper imapper;
        private readonly string userId = "";
        private readonly string tenantId = "";
        public PelangganRepository(
            AzPosDBContext dBContext,
            IMapper imapper,
            IHttpContextAccessor httpContextAccessor
        )
        {
            if (httpContextAccessor != null)
            {
                userId = httpContextAccessor.HttpContext?.GetUserId() ?? "";
                tenantId = httpContextAccessor.HttpContext?.GetTenantId() ?? "";
            }

            this.dBContext = dBContext;
            this.imapper = imapper;
        }
        
        public async Task<SearchSortPagingResponseDto> SearchSortFilterPagingAsync(PelangganSearchSortFilterPagingDto searchFilter)
        {
            IQueryable<PelangganModel> listPelangganQuery = dBContext.Pelanggan
                .Where(a => a.TenantId.Equals(tenantId))
                .AsQueryable();

            #region Filtering
            if (string.IsNullOrEmpty(searchFilter.RecordStatus))
            {
                listPelangganQuery = listPelangganQuery.Where(a => a.RecordStatus.Equals(RecordStatusConstant.Active)).AsQueryable();
            }
            else if (searchFilter.RecordStatus.ToLower() == RecordStatusConstant.ActiveInActive.ToLower())
            {
                listPelangganQuery = listPelangganQuery.Where(a => a.RecordStatus.ToLower().Equals(RecordStatusConstant.Active.ToLower()) || a.RecordStatus.ToLower().Equals(RecordStatusConstant.InActive.ToLower())).AsQueryable();
            }
            else if (searchFilter.RecordStatus.ToLower() != RecordStatusConstant.All.ToLower())
            {
                listPelangganQuery = listPelangganQuery.Where(a => a.RecordStatus.ToLower().Equals(searchFilter.RecordStatus.ToLower())).AsQueryable();
            }

            if (searchFilter.FilterSales != null && searchFilter.FilterSales.Any())
            {
                var filterSalesIds = searchFilter.FilterSales.Select(a => a.FilterId).ToList();
                listPelangganQuery = listPelangganQuery.Where(a => filterSalesIds.Contains(a.KaryawanId)).AsQueryable();
            }

            if (searchFilter.FilterGroupPelanggan != null && searchFilter.FilterGroupPelanggan.Any())
            {
                var filterGroupPelangganIds = searchFilter.FilterGroupPelanggan.Select(a => a.FilterId).ToList();
                listPelangganQuery = listPelangganQuery.Where(a => filterGroupPelangganIds.Contains(a.GroupPelangganId)).AsQueryable();
            }

            if (searchFilter.FilterTipePelanggan != null && searchFilter.FilterTipePelanggan.Any())
            {
                var filterTipePelangganIds = searchFilter.FilterTipePelanggan.Select(a => a.FilterId).ToList();
                listPelangganQuery = listPelangganQuery.Where(a => filterTipePelangganIds.Contains(a.TipePelangganId)).AsQueryable();
            }
            #endregion

            #region searching
            if (!string.IsNullOrEmpty(searchFilter.Search))
            {
                List<string> searchs = searchFilter.Search.ToLower().Split(",").ToList();

                foreach (var item in searchs)
                {
                    string search = item.TrimStart();

                    listPelangganQuery = listPelangganQuery.Where(a => a.Nama.ToLower().Contains(search) ||
                                            a.TipePelanggan.Nama.ToLower().Contains(search) ||
                                            a.GroupPelanggan.Nama.ToLower().Contains(search) ||
                                            a.Alamat.ToLower().Contains(search) ||
                                            a.Deskripsi.ToLower().Contains(search) ||
                                            a.Wilayah.Provinsi.ToLower().Contains(search) ||
                                            a.Wilayah.KabupatenKota.ToLower().Contains(search) ||
                                            a.Wilayah.Kecamatan.ToLower().Contains(search) ||
                                            a.Wilayah.Kelurahan.ToLower().Contains(search) ||
                                            a.NoHp.ToLower().Contains(search) ||
                                            a.Kode.ToLower().Contains(search) ||
                                            a.KodeRef.ToLower().Contains(search))
                                            .AsQueryable();
                }
            }
            #endregion

            #region ordering

            string? sortBy = searchFilter.SortBy;
            string? sortDir = searchFilter.SortDir;

            //Set default ordering
            if (string.IsNullOrEmpty(sortDir))
                sortDir = "asc";

            if (string.IsNullOrEmpty(sortBy))
                sortBy = "nama";

            sortDir = sortDir.ToLower();
            sortBy = sortBy.ToLower();

            switch (sortBy)
            {
                case "nama":
                    if (sortDir == "asc")
                    {
                        listPelangganQuery = listPelangganQuery.OrderBy(a => a.Nama)
                            .ThenBy(a => a.PelangganId).AsQueryable();
                    }
                    else
                    {
                        listPelangganQuery = listPelangganQuery.OrderByDescending(a => a.Nama)
                            .ThenBy(a => a.PelangganId).AsQueryable();
                    }
                    break;
                case "kode":
                    if (sortDir == "asc")
                    {
                        listPelangganQuery = listPelangganQuery.OrderBy(a => a.CreatedTime)
                            .ThenBy(a => a.PelangganId).AsQueryable();
                    }
                    else
                    {
                        listPelangganQuery = listPelangganQuery.OrderByDescending(a => a.CreatedTime)
                            .ThenBy(a => a.PelangganId).AsQueryable();
                    }
                    break;
                case "sales":
                    if (sortDir == "asc")
                    {
                        listPelangganQuery = listPelangganQuery.OrderBy(a => a.Karyawan.Nama)
                            .ThenBy(a => a.PelangganId).AsQueryable();
                    }
                    else
                    {
                        listPelangganQuery = listPelangganQuery.OrderByDescending(a => a.Karyawan.Nama)
                            .ThenBy(a => a.PelangganId).AsQueryable();
                    }
                    break;
                case "tipepelanggan":
                    if (sortDir == "asc")
                    {
                        listPelangganQuery = listPelangganQuery.OrderBy(a => a.TipePelanggan.Nama)
                            .ThenBy(a => a.PelangganId).AsQueryable();
                    }
                    else
                    {
                        listPelangganQuery = listPelangganQuery.OrderByDescending(a => a.TipePelanggan.Nama)
                            .ThenBy(a => a.PelangganId).AsQueryable();
                    }
                    break;
                case "grouppelanggan":
                    if (sortDir == "asc")
                    {
                        listPelangganQuery = listPelangganQuery.OrderBy(a => a.GroupPelanggan.Nama)
                            .ThenBy(a => a.PelangganId).AsQueryable();
                    }
                    else
                    {
                        listPelangganQuery = listPelangganQuery.OrderByDescending(a => a.GroupPelanggan.Nama)
                            .ThenBy(a => a.PelangganId).AsQueryable();
                    }
                    break;
                case "recordstatus":
                    if (sortDir == "asc")
                    {
                        listPelangganQuery = listPelangganQuery.OrderBy(a => a.RecordStatus)
                            .ThenBy(a => a.PelangganId).AsQueryable();
                    }
                    else
                    {
                        listPelangganQuery = listPelangganQuery.OrderByDescending(a => a.RecordStatus)
                            .ThenBy(a => a.PelangganId).AsQueryable();
                    }
                    break;
            }
            #endregion

            #region total item
            int totalItem = 0;
            if (searchFilter.IsCount)
                totalItem = await listPelangganQuery.CountAsync();


            #endregion

            #region mappingObject
            int skip = searchFilter.PageIndex * searchFilter.PageSize;
            int take = searchFilter.PageSize;

            List<PelangganModel> pelanggans = await listPelangganQuery
                .Skip(skip).Take(take)
                .Include(a => a.GroupPelanggan)
                .Include(a => a.TipePelanggan)
                .Include(a => a.Karyawan)
                .Include(a => a.Wilayah)
                .ToListAsync();

            SearchSortPagingResponseDto objectResult = new()
            {
                TotalItem = totalItem,
                CurrentPage = searchFilter.PageIndex,
                PageSize = searchFilter.PageSize
            };

            if (searchFilter.IsValueDisPlay)
            {
                List<ValueDisplayDto> pelangganDtos = imapper.Map<List<ValueDisplayDto>>(pelanggans);
                objectResult.Items = pelangganDtos;
            }
            else
            {
                List<PelangganDto> pelangganDtos = imapper.Map<List<PelangganDto>>(pelanggans);
                objectResult.Items = pelangganDtos;
            }
            #endregion

            return objectResult;
        }    
    }
}