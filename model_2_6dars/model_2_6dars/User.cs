namespace model_2_6dars;

public class User
{
    Guid UserId { get; set; }
    private string name;
    public string Name
    {
        get { return name; }
        set { name = value; }
    }
    private string surename;
    private string email;
    public string Email
    {
        get { return email; }
        set { email = value; }
    }
    private string password;

    public string Password
    {
        get { return password; }
        set { password = value; }
    }

    public string Surename
    {
        get { return surename; }
        set { surename = value; }
    }



}
