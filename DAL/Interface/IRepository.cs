using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interface
{
    public interface IRepository
    {
        public bool AddUser(UserDetail user);
        List<UserDetail> GetAllUsers();
        UserDetail GetUserById(int id);
        bool UpdateUser(UserDetail user);
    }
}
