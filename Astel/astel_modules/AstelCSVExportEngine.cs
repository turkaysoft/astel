using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace Astel.astel_modules
{
    public enum AstelCsvExportFormat
    {
        Standard,
        Firefox,
        ApplePasswords
    }

    public sealed class AstelCsvExportEntry
    {
        public string Service { get; private set; }
        public string Url { get; private set; }
        public string Username { get; private set; }
        public string Password { get; private set; }
        public string Note { get; private set; }

        public AstelCsvExportEntry(string service, string url, string username, string password, string note)
        {
            Service = service ?? string.Empty;
            Url = url ?? string.Empty;
            Username = username ?? string.Empty;
            Password = password ?? string.Empty;
            Note = note ?? string.Empty;
        }
    }

    public sealed class AstelCsvExportResult
    {
        public int ExportedCount { get; private set; }
        public int SkippedCount { get; private set; }

        internal AstelCsvExportResult(int exportedCount, int skippedCount)
        {
            ExportedCount = exportedCount;
            SkippedCount = skippedCount;
        }
    }

    public static class AstelCSVExportEngine
    {
        private const string StandardHeader = "name,url,username,password,note";
        private const string FirefoxHeader = "url,username,password,httpRealm,formActionOrigin,guid,timeCreated,timeLastUsed,timePasswordChanged";
        private const string ApplePasswordsHeader = "Title,URL,Username,Password,Notes,OTPAuth";

        public static AstelCsvExportResult Write(IEnumerable<AstelCsvExportEntry> entries, AstelCsvExportFormat format,
            TextWriter output, CancellationToken token)
        {
            if (entries == null)
                throw new ArgumentNullException(nameof(entries));
            if (output == null)
                throw new ArgumentNullException(nameof(output));
            token.ThrowIfCancellationRequested();

            string header;
            switch (format)
            {
                case AstelCsvExportFormat.Standard:
                    header = StandardHeader;
                    break;
                case AstelCsvExportFormat.Firefox:
                    header = FirefoxHeader;
                    break;
                case AstelCsvExportFormat.ApplePasswords:
                    header = ApplePasswordsHeader;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(format));
            }

            output.WriteLine(header);
            int exportedCount = 0;
            int skippedCount = 0;
            foreach (AstelCsvExportEntry entry in entries)
            {
                token.ThrowIfCancellationRequested();
                if (entry == null)
                    continue;

                if (!CanExportEntry(entry, format))
                {
                    skippedCount++;
                    continue;
                }

                string[] fields;
                switch (format)
                {
                    case AstelCsvExportFormat.Firefox:
                        fields = new[]{
                            EscapeCsv(entry.Url),
                            EscapeCsv(entry.Username),
                            EscapeCsv(entry.Password),
                            string.Empty,
                            string.Empty,
                            EscapeCsv(Guid.NewGuid().ToString()),
                            string.Empty,
                            string.Empty,
                            string.Empty
                        };
                        break;
                    case AstelCsvExportFormat.ApplePasswords:
                        fields = new[]{
                            EscapeCsv(entry.Service),
                            EscapeCsv(entry.Url),
                            EscapeCsv(entry.Username),
                            EscapeCsv(entry.Password),
                            EscapeCsv(entry.Note),
                            string.Empty
                        };
                        break;
                    default:
                        fields = new[]{
                            EscapeCsv(entry.Service),
                            EscapeCsv(entry.Url),
                            EscapeCsv(entry.Username),
                            EscapeCsv(entry.Password),
                            EscapeCsv(entry.Note)
                        };
                        break;
                }

                output.WriteLine(string.Join(",", fields));
                exportedCount++;
            }

            token.ThrowIfCancellationRequested();
            return new AstelCsvExportResult(exportedCount, skippedCount);
        }

        public static bool CanExportEntry(AstelCsvExportEntry entry, AstelCsvExportFormat format)
        {
            if (format != AstelCsvExportFormat.Standard && format != AstelCsvExportFormat.Firefox &&
                format != AstelCsvExportFormat.ApplePasswords)
                throw new ArgumentOutOfRangeException(nameof(format));
            return entry != null && (format != AstelCsvExportFormat.Firefox ||
                (IsValidFirefoxUrl(entry.Url) && !string.IsNullOrWhiteSpace(entry.Username) &&
                 !string.IsNullOrEmpty(entry.Password)));
        }

        private static string EscapeCsv(string value)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            // Password-manager transfer formats preserve literal values; spreadsheet use is unsafe.
            if (value.Contains(",") || value.Contains("\"") || value.Contains("\n") || value.Contains("\r"))
            {
                value = value.Replace("\"", "\"\"");
                return "\"" + value + "\"";
            }
            return value;
        }

        private static bool IsValidFirefoxUrl(string value)
        {
            return Uri.TryCreate(value, UriKind.Absolute, out Uri uri) &&
                (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
        }
    }
}