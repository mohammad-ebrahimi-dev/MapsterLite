using MapsterLite;
namespace Test
{
public class UserDto
{
    public string Name { get; set; }
    public string Password { get; set; }
}
public class Program
{
    public static void Main()
    {
        var test = new UserDto { Name = "Admin", Password = "test" };
            var mapper = new Mapper();
            var dto = mapper.Map<UserDto>(test);
            Console.WriteLine($"{dto.Name}{dto.Password}");

    }
}

}
