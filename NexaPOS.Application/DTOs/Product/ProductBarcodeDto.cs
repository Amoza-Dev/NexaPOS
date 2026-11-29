namespace NexaPOS.Application.DTOs.Product;

public class ProductBarcodeDto
{
    public Guid? Id { get; set; }

    public required string Name { get; set; }

    public required string Barcode { get; set; }
}