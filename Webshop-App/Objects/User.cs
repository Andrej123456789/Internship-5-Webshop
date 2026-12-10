using System;
using System.Collections.Generic;
using System.Text;

namespace Webshop_App.Objects
{
    public class User
    {
        public Guid id { get; init; }
        public string name { get; set; }
        public string surname { get; set; }
        public DateOnly birth { get; set; }
        public string email { get; set; }

        public User(string name, string surname, DateOnly birth, string email)
        {
            id = Guid.NewGuid();
            this.name = name;
            this.surname = surname;
            this.birth = birth;
            this.email = email;
        }
    }
}
