using VatChecker.Models.Entities;

namespace VatChecker.Models.DTO;

public class VatResponse
{
    public bool Valid { get; set; }        
    public bool Saved { get; set; }       
    public CustomerInfo? CustomerInfo { get; set; } 
}
