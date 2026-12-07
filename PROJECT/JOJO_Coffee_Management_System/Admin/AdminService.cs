namespace JOJO_Coffee_Management_System.Admin
{
    public class AdminService
    {
        private AdminRepo _repo;

        public AdminService(AdminRepo repo)
        {
            _repo = repo;
        }

        public bool CheckLogin(string user, int pass)
        {
            AdminModel admin = _repo.GetAdmin();
            return admin.Username == user && admin.Password == pass;
        }
    }
}
