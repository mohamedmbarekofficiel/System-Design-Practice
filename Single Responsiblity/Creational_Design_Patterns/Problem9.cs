// Implement interface IPrototype<T> with T Clone()
public interface IPrototype<T>
{
    public T Clone();
}
// Provided classes. Complete only the clone() bodies marked TODO.
public class Enemy : IPrototype<Enemy> {
    private string type;
    private int health;
    private int speed;
    private List<string> loot;

    public Enemy(string type, int health, int speed, List<string> loot) {
        this.type = type;
        this.health = health;
        this.speed = speed;
        this.loot = loot;
    }

    public string GetEnemyType() {
        return type;
    }

    public int GetHealth() {
        return health;
    }

    public int GetSpeed() {
        return speed;
    }

    public List<string> GetLoot() {
        return loot;
    }

    public void AddLoot(string item) {
        loot.Add(item);
    }

    public void TakeDamage(int amount) {
        health = Math.Max(0, health - amount);
    }

    public string Describe() {
        return type + " (hp " + health + ", speed " + speed + ") loot [" + string.Join(", ", loot) + "]";
    }

    public Enemy Clone() {
        // TODO: Return a new Enemy with the same type, health and speed and its own copy of the loot list.
        return new Enemy(type, health, speed, loot.ToList());
    }
}

// Provided judge-facing facade. Do not modify.
public class EnemySpawner {
    private Dictionary<string, Enemy> prototypes = new Dictionary<string, Enemy>();
    private Dictionary<string, Enemy> instances = new Dictionary<string, Enemy>();

    public EnemySpawner() {
    }

    public bool RegisterPrototype(string name, string type, int health, int speed) {
        if (name == "" || health <= 0 || prototypes.ContainsKey(name)) {
            return false;
        }
        prototypes[name] = new Enemy(type, health, speed, new List<string>());
        return true;
    }

    public bool AddLoot(string name, string item) {
        Enemy prototype;
        if (!prototypes.TryGetValue(name, out prototype)) {
            return false;
        }
        prototype.AddLoot(item);
        return true;
    }

    public bool Spawn(string name, string id) {
        Enemy prototype;
        if (!prototypes.TryGetValue(name, out prototype) || id == "" || instances.ContainsKey(id)) {
            return false;
        }
        Enemy copy = prototype.Clone();
        if (copy == null) {
            return false;
        }
        instances[id] = copy;
        return true;
    }

    public bool Damage(string id, int amount) {
        Enemy enemy;
        if (!instances.TryGetValue(id, out enemy) || amount <= 0) {
            return false;
        }
        enemy.TakeDamage(amount);
        return true;
    }

    public bool AddInstanceLoot(string id, string item) {
        Enemy enemy;
        if (!instances.TryGetValue(id, out enemy)) {
            return false;
        }
        enemy.AddLoot(item);
        return true;
    }

    public string Describe(string id) {
        Enemy enemy;
        return instances.TryGetValue(id, out enemy) ? enemy.Describe() : "MISSING";
    }

    public string DescribePrototype(string name) {
        Enemy prototype;
        return prototypes.TryGetValue(name, out prototype) ? prototype.Describe() : "MISSING";
    }

    public int InstanceCount() {
        return instances.Count;
    }
}

/**
 * Your EnemySpawner object will be instantiated and called as such:
 * EnemySpawner obj = new EnemySpawner();
 * bool param_1 = obj.RegisterPrototype(name, type, health, speed);
 * bool param_2 = obj.AddLoot(name, item);
 * bool param_3 = obj.Spawn(name, id);
 * bool param_4 = obj.Damage(id, amount);
 * bool param_5 = obj.AddInstanceLoot(id, item);
 * string param_6 = obj.Describe(id);
 * string param_7 = obj.DescribePrototype(name);
 * int param_8 = obj.InstanceCount();
 */