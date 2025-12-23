class Program
{
    static Random rnd = new Random();

    static void Main(string[] args)
    {
        string[] weaponNames = { "Flamberge", "Excalibur", "Crossbow", "Longsword", "Magic Staff" };
        string[] enemyNames = { "Barbarian", "Orc", "Undead", "Evil Wizard", "Troll" };
        int[] healAmounts = { 5, 20, 45 };

        Console.WriteLine("Welcome, warrior!\nWhat is your name?");
        string name = Console.ReadLine();

        // Create player
        Weapon playerWeapon = new Weapon(weaponNames[rnd.Next(weaponNames.Length)], rnd.Next(10, 50));
        Player player = new Player(name, 100, playerWeapon, healAmounts[rnd.Next(healAmounts.Length)]);

        Console.WriteLine($"\nYour name is {player.Name}!");
        Console.WriteLine($"Your weapon: {player.Weapon.Name} ({player.Weapon.Damage} damage)");
        Console.WriteLine($"Your health: {player.Health}HP\n");

        // Game loop
        while (player.IsAlive)
        {
            // Create enemy
            Weapon enemyWeapon = new Weapon(weaponNames[rnd.Next(weaponNames.Length)], rnd.Next(10, 50));
            Enemy enemy = new Enemy(enemyNames[rnd.Next(enemyNames.Length)], rnd.Next(40, 80), enemyWeapon);

            Console.WriteLine($"You encountered {enemy.Name} ({enemy.Health}HP) with weapon {enemy.Weapon.Name}");

            // Battle with enemy
            while (enemy.IsAlive && player.IsAlive)
            {
                Console.WriteLine("\nYour actions:");
                Console.WriteLine("1. Attack");
                Console.WriteLine("2. Skip turn");
                Console.WriteLine("3. Heal");
                Console.Write("> ");

                switch (Console.ReadLine())
                {
                    case "1":
                        player.Attack(enemy);
                        if (enemy.IsAlive) enemy.Attack(player);
                        break;
                    case "2":
                        Console.WriteLine("You skipped your turn");
                        if (enemy.IsAlive) enemy.Attack(player);
                        break;
                    case "3":
                        player.Heal();
                        if (enemy.IsAlive) enemy.Attack(player);
                        break;
                }
            }

            if (player.IsAlive)
            {
                player.Score += 10;
                Console.WriteLine($"You won! Score: {player.Score}\n");
            }
        }

        Console.WriteLine("Game over! You died...");
    }
}

class Character
{
    public string Name { get; }
    public int Health { get; protected set; }
    public int MaxHealth { get; }
    public bool IsAlive => Health > 0;

    public Character(string name, int health)
    {
        Name = name;
        Health = health;
        MaxHealth = health;
    }

    public void TakeDamage(int damage)
    {
        Health -= damage;
        if (Health < 0) Health = 0;
    }
}

class Player : Character
{
    public Weapon Weapon { get; }
    public int Score { get; set; }
    private int healAmount;

    public Player(string name, int health, Weapon weapon, int healAmount)
        : base(name, health)
    {
        Weapon = weapon;
        this.healAmount = healAmount;
    }

    public void Attack(Enemy enemy)
    {
        Console.WriteLine($"{Name} attacks {enemy.Name}!");
        enemy.TakeDamage(Weapon.Damage);
        Console.WriteLine($"Enemy has {enemy.Health}HP, you have {Health}HP");
    }

    public void Heal()
    {
        if (Health < MaxHealth)
        {
            Health += healAmount;
            if (Health > MaxHealth) Health = MaxHealth;
            Console.WriteLine($"You healed {healAmount}HP. Now you have {Health}HP");
        }
        else
        {
            Console.WriteLine("You're already at full health!");
        }
    }
}

class Enemy : Character
{
    public Weapon Weapon { get; }

    public Enemy(string name, int health, Weapon weapon)
        : base(name, health)
    {
        Weapon = weapon;
    }

    public void Attack(Player player)
    {
        Console.WriteLine($"{Name} attacks you!");
        player.TakeDamage(Weapon.Damage);
        Console.WriteLine($"Enemy has {Health}HP, you have {player.Health}HP");
    }
}

class Weapon
{
    public string Name { get; }
    public int Damage { get; }

    public Weapon(string name, int damage)
    {
        Name = name;
        Damage = damage;
    }
}