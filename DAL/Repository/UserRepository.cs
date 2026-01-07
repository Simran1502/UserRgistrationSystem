using DAL.Interface;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repository
{
    public class UserRepository : IRepository
    {
        public readonly UserDetailDbContext _context;

        public UserRepository()
        {
            _context = new UserDetailDbContext();
        }

        public bool AddUser(UserDetail user)
        {
            try
            {
                _context.UserDetails.Add(user);
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public List<UserDetail> GetAllUsers()
        {
            return _context.UserDetails.ToList();
        }

        public UserDetail GetUserById(int id)
        {
            return _context.UserDetails.Find(id);
        }

        public bool UpdateUser(UserDetail user)
        {
            try
            {
                _context.UserDetails.Update(user);
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
