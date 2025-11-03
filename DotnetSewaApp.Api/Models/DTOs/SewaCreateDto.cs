namespace DotnetSewaApp.Api.Models.DTOs;

public class SewaCreateDto
{
    public string NamaPenyewa { get; set; } = string.Empty;
    public string Barang { get; set; } = string.Empty;
    public DateTime TanggalSewa { get; set; }
    public int DurasiHari { get; set; }
}