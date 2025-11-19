public class Player
{
    public string PlayerName;
    public int Level;
    public int Health;

    public Player()
    {
        Console.WriteLine("Default constructor called");
    }

    public Player(string name, int lvl, int hp)
    {
        PlayerName = name;
        Level = lvl;
        Health = hp;
    }
}