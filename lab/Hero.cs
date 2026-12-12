public class Hero {
    public string Name { get; private set; }
    public int Health { get; private set; }
    public int MaxHealth { get; private set; }

    public Hero(string name, int maxHealth) {
        if (string.IsNullOrWhiteSpace(name)) {
            Name = "Безымянный";
        } else {
            Name = name.Trim();
        }

        if (maxHealth < 1) {
            MaxHealth = 1;
        } else {
            MaxHealth = maxHealth;
        }

        Health = MaxHealth;
    }

    public void TakeDamage(int amount) {
        if (amount <= 0) {
            return;
        }

        Health -= amount;
        if (Health < 0) {
            Health = 0;
        }
    }

    public void Heal(int amount) {
        if (amount <= 0) {
            return;
        }

        Health += amount;
        if (Health > MaxHealth) {
            Health = MaxHealth;
        }
    }

    public string GetInfo() {
        return $"Герой: {Name}\nЗдоровье: {Health}/{MaxHealth}";
    }
}