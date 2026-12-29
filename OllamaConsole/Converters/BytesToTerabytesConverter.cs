using System.Globalization;
using System.Windows.Data;

namespace OllamaConsole.Converters
{
    public class BytesToBytesConverter : IValueConverter
    {
        public const double BytesInKiloByte = 1024.0;
        public const double BytesInMegaByte = BytesInKiloByte * 1024.0;
        public const double BytesInGigaByte = BytesInMegaByte * 1024.0;

        public const string KiloBytes = "KB";
        public const string MegaBytes = "MB";
        public const string GigaBytes = "GB";

        public required double ConversionFactor { get; set; } = BytesInKiloByte;
        public required string Suffix { get; set; } = KiloBytes;

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is long bytes)
            {
                double tb = bytes / ConversionFactor;
                return $"{tb:0.##} {Suffix}";
            }
            return $"0 {Suffix}";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
