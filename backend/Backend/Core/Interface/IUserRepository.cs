using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Interface
{
    public interface IUserRepository : IBaseRepository<User>
    {
        User GetByEmail(string email);
        bool UserExist(string email);
    }
}
