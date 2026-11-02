using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using V.SMART.Shared.Data.FishModel.Master;
using V.SMART.Shared.Data.Master.General;

public class RawFishGRNAllocation
{
    [Key]
    public int RawFishGRNCode { get; set; }

    public int RefFishGRNCode { get; set; }
    [ForeignKey(nameof(RefFishGRNCode))]
    public virtual RawFishGRN? RawFishGRN { get; set; }


    [Required]
    [MaxLength(50)]
    public string GRNNo { get; set; } = string.Empty;

    [Required]
    public DateTime GRNDate { get; set; }


    [Required(ErrorMessage = "Please select supplier category")]
    public int? VendorCategoryCode { get; set; }


    [ForeignKey(nameof(VendorCategoryCode))]
    public virtual VendorCategory? Vendorcategory { get; set; }

    [Required(ErrorMessage = "Please Select the supplier Name!..")]
    public int? SupplierId { get; set; }

    [ForeignKey(nameof(SupplierId))]
    public virtual Vendor? Vendor { get; set; }

    public string Tank { get; set; } = string.Empty;

    public string? VesselRegistrationNo { get; set; }

    [MaxLength(500)]
    public string? PlaceCatchingArea { get; set; }

    [MaxLength(500)]
    public string? CatchingTime { get; set; }


    [MaxLength(100)]
    public string? Plant { get; set; }

    [MaxLength(100)]
    public string? LotNo { get; set; }

    public DateTime? LotDate { get; set; }

    [MaxLength(200)]
    public string? CheckedBy { get; set; }

    [MaxLength(200)]
    public string? VerifiedBy { get; set; }

    [MaxLength(200)]
    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    [MaxLength(200)]
    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual ICollection<RawFishGRNAllocationSub> RawFishGRNAllocationSub { get; set; } = new List<RawFishGRNAllocationSub>();
}
