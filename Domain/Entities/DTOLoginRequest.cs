using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class DTOLoginRequest
    {
        public string Usuario { get; set; } = "";
        public string Password { get; set; } = "";
    }
}
