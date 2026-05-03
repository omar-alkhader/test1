namespace WebApplication1.Models
{
    public class User
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public User()
        {

        }
        public User(string FirstName, string LastName)
        {
            this.FirstName = FirstName;
            this.LastName = LastName;
        }
        public override string ToString()
        {
            
            return $"{FirstName} {LastName}";
        }
    }
}
