public class User
{
    public int Id { get; set; }
    public string Username { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }
    public string FullName { get; set; }
    public string Address { get; set; }
    public decimal Balance { get; set; } = 1000000;
    public DateTime RegistrationDate { get; set; } 
    public List<CartItem> CartItems { get; set; }
    public List<Order> Orders { get; set; }
}
