using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;

namespace ParkingManagement.Web.Services;

public class CsvService
{
    private static CsvConfiguration Config => new(CultureInfo.InvariantCulture)
    {
        Delimiter = ",",
        HasHeaderRecord = true,
        MissingFieldFound = null,
        HeaderValidated = null
    };

    public byte[] Export<T>(IEnumerable<T> records)
    {
        using var memoryStream = new MemoryStream();
        // UTF-8 BOM để Excel hiển thị đúng tiếng Việt
        memoryStream.Write(System.Text.Encoding.UTF8.GetPreamble());
        using (var writer = new StreamWriter(memoryStream, System.Text.Encoding.UTF8, leaveOpen: true))
        using (var csv = new CsvWriter(writer, Config))
        {
            csv.WriteRecords(records);
        }
        return memoryStream.ToArray();
    }

    public List<T> Import<T>(Stream fileStream) where T : class
    {
        using var reader = new StreamReader(fileStream, System.Text.Encoding.UTF8);
        using var csv = new CsvReader(reader, Config);
        return csv.GetRecords<T>().ToList();
    }
}
