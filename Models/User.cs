namespace Models
{
    // todo: add model into table
    // for now we just use in-memory list to store data
    public class User
    {
        public int UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
    }
}
