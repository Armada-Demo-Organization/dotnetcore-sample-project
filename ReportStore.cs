using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace DotnetCoreSonar
{
    /// <summary>
    /// Reads stored reports. Added on a branch so the pull request has findings
    /// of its own.
    /// </summary>
    public class ReportStore
    {
        private const string ConnectionString = "Server=localhost;Database=reports;User Id=sa;";

        public List<string> Find(string title)
        {
            var hits = new List<string>();
            var connection = new SqlConnection(ConnectionString);

            try
            {
                connection.Open();
                // The caller's text goes straight into the query.
                var command = new SqlCommand(
                    "SELECT body FROM reports WHERE title = '" + title + "'", connection);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        hits.Add(reader.GetString(0));
                    }
                }
            }
            catch (Exception)
            {
            }

            return hits;
        }
    }
}
