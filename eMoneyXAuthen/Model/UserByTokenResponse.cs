using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eMoneyXAuthen.Model
{
    public class UserByTokenResponse
    {
        public int IdUser { get; set; }
        public string Username { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Email { get; set; }
        public DateTime CreateDate { get; set; }
    }

}
