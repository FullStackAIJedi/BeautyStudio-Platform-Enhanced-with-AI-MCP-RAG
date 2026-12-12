namespace Identity.Application.Commands.LoginUser
{ 
    public class LoginSuccessModel
    {
        public LoginSuccessModel(
            int userId, 
            string token, 
            string roleName, 
            int roleLevel)
        {
            UserId = userId;
            Token = token;
            RoleName = roleName;
            RoleLevel = roleLevel;
        }
        public int UserId { get; }
        public string Token { get; }
        public string RoleName { get; }
        public int RoleLevel { get; }
    }
}
