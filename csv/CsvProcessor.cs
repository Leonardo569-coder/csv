using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace csv
{
    // Utility class that demonstrates multiple CSV operations: parse, read, write, detect delimiter,
    // validate, infer types, streaming async read and simple statistics.
    public static class CsvProcessor
    {
        public static string[] DefaultDelimiters = new[] { ",", ";", "\t", "|" };

        public static string[] ParseLine(string line, char delimiter = ',', char quote = '"')
        {
            var values = new List<string>();
            if (line == null) return values.ToArray();

            var current = new StringBuilder();
            bool inQuotes = false;
            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (c == quote)
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == quote)
                    {
                        // double quote -> escaped quote
                        current.Append(quote);
                        i++; // skip next
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (c == delimiter && !inQuotes)
                {
                    values.Add(current.ToString());
                    current.Clear();
                }
                else
                {
                    current.Append(c);
                }
            }
            values.Add(current.ToString());
            return values.ToArray();
        }

        public static IEnumerable<string[]> ReadRows(TextReader reader, char delimiter = ',', char quote = '"')
        {
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                yield return ParseLine(line, delimiter, quote);
            }
        }

        public static DataTable ReadToDataTable(string path, Encoding encoding, char delimiter = ',', char quote = '"', bool hasHeader = true)
        {
            using var sr = new StreamReader(path, encoding);
            return ReadToDataTable(sr, delimiter, quote, hasHeader);
        }

        public static DataTable ReadToDataTable(TextReader reader, char delimiter = ',', char quote = '"', bool hasHeader = true)
        {
            var dt = new DataTable();
            using var e = ReadRows(reader, delimiter, quote).GetEnumerator();
            if (!e.MoveNext()) return dt;
            var first = e.Current;
            if (hasHeader)
            {
                foreach (var h in first)
                {
                    var name = string.IsNullOrWhiteSpace(h) ? "Column" + dt.Columns.Count : h;
                    dt.Columns.Add(name);
                }
            }
            else
            {
                for (int i = 0; i < first.Length; i++) dt.Columns.Add("Column" + i);
                dt.Rows.Add(first);
            }

            while (e.MoveNext())
            {
                var row = dt.NewRow();
                var cols = e.Current;
                for (int i = 0; i < dt.Columns.Count && i < cols.Length; i++) row[i] = cols[i];
                dt.Rows.Add(row);
            }
            return dt;
        }

        public static void WriteCsv(TextWriter writer, DataTable table, char delimiter = ',', char quote = '"')
        {
            // header
            var header = string.Join(delimiter, table.Columns.Cast<DataColumn>().Select(c => QuoteIfNeeded(c.ColumnName, delimiter, quote)));
            writer.WriteLine(header);
            foreach (DataRow r in table.Rows)
            {
                var fields = table.Columns.Cast<DataColumn>().Select(c => QuoteIfNeeded(Convert.ToString(r[c]) ?? string.Empty, delimiter, quote));
                writer.WriteLine(string.Join(delimiter, fields));
            }
        }

        public static string QuoteIfNeeded(string value, char delimiter, char quote)
        {
            bool need = value.Contains(delimiter) || value.Contains(quote) || value.Contains('\n') || value.Contains('\r');
            if (!need) return value;
            var escaped = value.Replace(quote.ToString(), new string(quote, 2));
            return quote + escaped + quote;
        }

        public static string DetectDelimiter(string path, Encoding encoding)
        {
            using var sr = new StreamReader(path, encoding);
            var sample = new List<string>();
            for (int i = 0; i < 10 && !sr.EndOfStream; i++) sample.Add(sr.ReadLine());
            var scores = new Dictionary<string, int>();
            foreach (var d in DefaultDelimiters)
            {
                int score = 0;
                foreach (var line in sample)
                {
                    var parts = ParseLine(line, d[0]);
                    if (parts.Length > 1) score += parts.Length;
                }
                scores[d] = score;
            }
            return scores.OrderByDescending(kv => kv.Value).First().Key;
        }

        public static List<string> ValidateCsv(string path, Encoding encoding, char delimiter = ',', char quote = '"')
        {
            var errors = new List<string>();
            using var sr = new StreamReader(path, encoding);
            int lineNo = 0;
            int expected = -1;
            string line;
            while ((line = sr.ReadLine()) != null)
            {
                lineNo++;
                try
                {
                    var parts = ParseLine(line, delimiter, quote);
                    if (expected == -1) expected = parts.Length;
                    else if (parts.Length != expected) errors.Add($"Línea {lineNo}: columnas {parts.Length} (esperado {expected})");
                }
                catch (Exception ex)
                {
                    errors.Add($"Línea {lineNo}: excepción {ex.Message}");
                }
            }
            return errors;
        }

        public static Dictionary<string, string> InferColumnTypes(DataTable table, int sampleRows = 100)
        {
            var result = new Dictionary<string, string>();
            foreach (DataColumn col in table.Columns)
            {
                bool allInt = true, allDouble = true, allDate = true;
                int checkedRows = 0;
                foreach (DataRow r in table.Rows)
                {
                    if (checkedRows++ >= sampleRows) break;
                    var s = Convert.ToString(r[col]) ?? string.Empty;
                    if (!int.TryParse(s, out _)) allInt = false;
                    if (!double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out _)) allDouble = false;
                    if (!DateTime.TryParse(s, out _)) allDate = false;
                }
                if (allInt) result[col.ColumnName] = "int";
                else if (allDouble) result[col.ColumnName] = "double";
                else if (allDate) result[col.ColumnName] = "datetime";
                else result[col.ColumnName] = "string";
            }
            return result;
        }

        public static async Task<DataTable> ReadToDataTableAsync(string path, Encoding encoding, char delimiter, char quote, bool hasHeader, IProgress<int>? progress = null, CancellationToken ct = default)
        {
            return await Task.Run(() =>
            {
                using var fs = File.OpenRead(path);
                using var sr = new StreamReader(fs, encoding);
                var dt = new DataTable();
                string? line = null;
                int lineNo = 0;
                while ((line = sr.ReadLine()) != null)
                {
                    ct.ThrowIfCancellationRequested();
                    var parts = ParseLine(line, delimiter, quote);
                    if (lineNo == 0)
                    {
                        if (hasHeader)
                        {
                            foreach (var h in parts)
                                dt.Columns.Add(string.IsNullOrWhiteSpace(h) ? "Column" + dt.Columns.Count : h);
                        }
                        else
                        {
                            for (int i = 0; i < parts.Length; i++)
                                dt.Columns.Add("Column" + i);
                            var r = dt.NewRow();
                            for (int i = 0; i < parts.Length; i++) r[i] = parts[i];
                            dt.Rows.Add(r);
                        }
                    }
                    else
                    {
                        var r = dt.NewRow();
                        for (int i = 0; i < dt.Columns.Count && i < parts.Length; i++) r[i] = parts[i];
                        dt.Rows.Add(r);
                    }
                    lineNo++;
                    if (lineNo % 100 == 0) progress?.Report(lineNo);
                }
                progress?.Report(lineNo);
                return dt;
            }, ct);
        }
    }
}
