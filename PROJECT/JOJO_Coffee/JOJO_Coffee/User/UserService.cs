using System;
using System.Collections.Generic;
using System.Text;

namespace JOJO_Coffee.User
{
    class UserService
    {
        private UserRepo _repo;

        public UserService(UserRepo repo)
        {
            _repo = repo;
        }

        public UserModel GetCurrentUser()
        {
            return _repo.GetUser();
        }
    }
}
