using Microsoft.AnalysisServices.AdomdClient;
using TabularCube.Models;
using System.Text;

namespace TabularCube.Services
{
    public class CubeQueryService
    {
        public List<Dictionary<string, object>> RunQuery(DaxQueryRequest request)
        {
            var result = new List<Dictionary<string, object>>();
            var connStr = $"Data Source={request.Server};";

            using var conn = new AdomdConnection(connStr);
            conn.Open();

            var cmd = conn.CreateCommand();
            cmd.CommandText = request.Query;

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var row = new Dictionary<string, object>();
                for (int i = 0; i < reader.FieldCount; i++)
                    row[reader.GetName(i)] = reader.GetValue(i);
                result.Add(row);
            }

            return result;
        }

        public string ConvertToCsv(List<Dictionary<string, object>> data)
        {
            var sb = new StringBuilder();
            if (data.Count == 0) return "";

            var headers = data[0].Keys;
            sb.AppendLine(string.Join(",", headers));

            foreach (var row in data)
            {
                var values = headers.Select(h => row[h]?.ToString()?.Replace(",", " "));
                sb.AppendLine(string.Join(",", values));
            }

            return sb.ToString();
        }

        public string LoadDaxQuery(string filePath, string employeeId)
        {
            var template = File.ReadAllText(filePath);
            return template.Replace("\"__EMPLOYEE_ID__\"", $"\"{employeeId}\"");
        }

    }
}
