using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace inovasyapitest.Models.Masterdata
{
    public class TenantConfigModel : BaseModel
    {
        [Key]
        public string TenantConfigId { get; set; }
        public string TenantId { get; set; }

        public string? BotUserId { get; set; }

        /// <summary>
        /// Alamat Pengiriman
        /// </summary>
        /// <value></value>
        public string UkuranKertasAlamatPengiriman { get; set; }

        /// <summary>
        /// Label from Kurir
        /// </summary>
        /// <value></value>
        public string UkuranKertasLabelPengiriman { get; set; }

        public string UkuranKertasPesananPenjualan { get; set; }

        public string UkuranKertasInvoicePenjualan { get; set; }

        [ForeignKey("TenantId")]
        public virtual TenantModel? Tenant { get; set; }
    }
}