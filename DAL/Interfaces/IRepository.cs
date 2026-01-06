using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IRepository
    {
        public bool AddUser(UserDetails userDetail);
        public bool EditUser(UserDetails userDetail);
        public UserDetails GetUser(int id);
        public List<UserDetails> GetUsersList();

    }
}
