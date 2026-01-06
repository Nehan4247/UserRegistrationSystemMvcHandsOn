using DAL.Interfaces;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    public class Repository : IRepository
    {
        public readonly UserDetailDbContext _db;
        public Repository(UserDetailDbContext db)
        {
            _db = db;
        }

        public bool AddUser(UserDetails userDetail)
        {
            if (userDetail == null) { return false; }
            _db.Users.Add(userDetail);
            _db.SaveChanges();
            return true;
        }

        public bool EditUser(UserDetails userDetail)
        {
            if(userDetail == null) { return false; }
            _db.Users.Update(userDetail);
            _db.SaveChanges(true);
            return true;
        }
        public UserDetails GetUser(int Id)
        {
            return _db.Users.Find(Id);
        }
        public List<UserDetails> GetUsersList()
        {
            return _db.Users.ToList();
        }

        
        
    }
}
