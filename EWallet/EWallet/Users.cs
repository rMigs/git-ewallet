using System;
using System.Collections.Generic;
using System.Text;

namespace EWallet
{
    public class Users
    {
        public Users(string firstName, string lastName, string phoneNum, string password)
        {
            this.FirstName = firstName;
            this.LastName = lastName;
            this.PhoneNum = phoneNum;
            this.Password = password;
        }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNum { get; set; }
        public string Password { get; set; } 


    }
}
