using System;
using System.Collections.Generic;

namespace demo6.Models
{
    public partial class User
    {
        public int Id { get; set; }
        public int RoleId { get; set; }
        public string Surname { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string Patronymic { get; set; } = null!;
        public string UserData => $"{Surname} {Name} {Patronymic} ({Role.Name})";
        public string Fio => $"{Surname} {Name} {Patronymic}";
        public string Login { get; set; } = null!;
        public string Password { get; set; } = null!;

        public virtual Role Role { get; set; } = null!;
    }
}
