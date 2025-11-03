namespace DotnetSewaApp.Api.Models.DTOs;

public class SewaReadDto
{
    public int Id { get; set; }
    public string NamaPenyewa { get; set; } = string.Empty;
    public string Barang { get; set; } = string.Empty;
    public DateTime TanggalSewa { get; set; }
    public int DurasiHari { get; set; }
}