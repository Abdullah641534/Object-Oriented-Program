namespace JOJO_Coffee_Management_System.User
{
    public class UserService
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
