using System.Threading.Tasks;

namespace FrontEnd.Data
{
    public class AuthState
    {
        public UserInfo? CurrentUser { get; private set; }

        public void SetUser(UserInfo user)
        {
            CurrentUser = user;
        }

        public void Logout()
        {
            CurrentUser = null;
        }

        public bool IsAuthenticated => CurrentUser != null;
        public string Role => CurrentUser?.Role ?? "";
    }

    public class UserInfo
    {
        public int UserID { get; set; }
        public string Name { get; set; }
        public string Role { get; set; }
        public string District { get; set; }
        public string Status { get; set; }
    }
}
