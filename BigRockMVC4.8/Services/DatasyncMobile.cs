using BigRockMVC4._8.Models;
using Dapper;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace BigRockMVC4._8.Services
{
    public class DatasyncMobile
    {

        private readonly string _connectionString;

        public DatasyncMobile()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["BigRockSqldatasync_mobile"]?.ConnectionString;

            if (string.IsNullOrEmpty(_connectionString))
            {
                throw new InvalidOperationException("Connection string 'YourConnectionStringName' not found in web.config");
            }
        }

        public async Task<List<PhoneManagerSettings>> GetPhoneManagerSettingsAsync(string deviceowner)
        {
            if (string.IsNullOrWhiteSpace(deviceowner))
            {
                throw new ArgumentException("Device owner cannot be null or empty", nameof(deviceowner));
            }

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    var query = @"SELECT [Id], [DeviceOwner], [FileUploadMaxLimit], [isUpdateNeeded], [CallRecByTerm]
                         FROM [dbo].[PhoneManagerSettings] 
                         WHERE [DeviceOwner] = @DeviceOwner";

                    var result = await connection.QueryAsync<PhoneManagerSettings>(
                        query,
                        new { DeviceOwner = deviceowner }
                    );

                    return result.ToList();
                }
            }
            catch (Exception ex)
            {
                //AppLogger.LogError(ex, $"GET-UPL-SIZE-EX: Files size failed to retrieve for {deviceowner}");
                throw;
            }
        }
    }
}