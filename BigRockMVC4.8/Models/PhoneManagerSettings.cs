using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace BigRockMVC4._8.Models
{
    public class PhoneManagerSettings
    {
        public int Id { get; set; }
        public string DeviceOwner { get; set; }
        public int FileUploadMaxLimit { get; set; }
        public bool isUpdateNeeded { get; set; }        
        public string CallRecByTerm { get; set; }
    }
}