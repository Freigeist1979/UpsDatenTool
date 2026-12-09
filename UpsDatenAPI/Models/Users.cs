namespace UpsDatenAPI.Models
{
    public class Users
    {
        public string UserName
        {
            get;
            set;
        } = string.Empty;
        public Guid Id
        {
            get;
            set;
        }
        public string EmailId
        {
            get;
            set;
        } = string.Empty;
        public string Password
        {
            get;
            set;
        } = string.Empty;
    }
}
