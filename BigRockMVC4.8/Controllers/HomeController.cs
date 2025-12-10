using BigRockMVC4._8.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace BigRockMVC4._8.Controllers
{
    [RoutePrefix("api/phonemanager")]
    public class DataSyncController : ApiController
    {
        private readonly DatasyncMobile _datasyncMobile;

        public DataSyncController()
        {
            _datasyncMobile = new DatasyncMobile();
        }


        /// <summary>
        /// Gets phone manager settings for a specific device owner
        /// </summary>
        /// <param name="deviceOwner">The device owner identifier</param>
        /// <returns>List of phone manager settings</returns>
        [HttpPost]
        [Route("settings/{deviceOwner}")]
        public async Task<IHttpActionResult> GetPhoneManagerSettings(string deviceOwner)
        {
            if (string.IsNullOrWhiteSpace(deviceOwner))
            {
                return BadRequest("Device owner cannot be null or empty");
            }

            try
            {
                var settings = await _datasyncMobile.GetPhoneManagerSettingsAsync(deviceOwner);

                if (settings == null || settings.Count == 0)
                {
                    return NotFound();
                }

                return Ok(settings);
            }
            catch (Exception ex)
            {
                // Log the exception if needed
                return InternalServerError(ex);
            }
        }
    }
}
