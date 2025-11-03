namespace DotnetSewaApp.Api.Models;

public class Sewa
{
    public int Id { get; set; }
    public string NamaPenyewa { get; set; } = string.Empty;
    public string Barang { get; set; } = string.Empty;
    private DateTime _tanggalSewa;
    public DateTime TanggalSewa
    {
        get => _tanggalSewa;
        set => _tanggalSewa = DateTime.SpecifyKind(value, DateTimeKind.Utc);
    }
    public int DurasiHari { get; set; }
}