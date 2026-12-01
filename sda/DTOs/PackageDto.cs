namespace sda.DTOs
{
    public class PackageDto
    {
        public string name { get; set; } = string.Empty;
    }

    public class CreatePackageDto
    {
        public string? name { get; set; }
    }
}