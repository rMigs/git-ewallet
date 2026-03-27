using System;
using System.Collections.Generic;
using System.Text;

namespace EWallet
{
    public class UserManager
    {
        private const string userFilePath = "../../users.db";
        private List<Users> Users { get; set; }

        public UserManager()
        {
            this.ReadUsersFromFile();
        }

        public bool AddUser(Users user)
        {
            if (this.Users.Any(u => u.PhoneNum == user.PhoneNum))
            {
                return false;
            }

            this.Users.Add(user);

            this.UsersToFile();

            return true;
        }

        public Users LoginUser(string phoneNum, string password)
        {
            Users user = this.Users.Find(u => u.PhoneNum == phoneNum && u.Password == password);
            return user;
        }

        private void ReadUsersFromFile()
        {
            if (File.Exists(userFilePath))
            {
                string fileContent = File.ReadAllText(userFilePath);
                this.Users = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Users>>(fileContent);
            }
            else
            {
                this.Users = new List<Users>();
            }
        }

        private void UsersToFile()
        {
            string fileContent = Newtonsoft.Json.JsonConvert.SerializeObject(this.Users);
            File.WriteAllText(userFilePath, fileContent);
        }
    }
}
