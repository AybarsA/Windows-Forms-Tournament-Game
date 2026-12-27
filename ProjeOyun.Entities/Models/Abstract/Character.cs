using ProjeOyun.Entities.Interfaces;

namespace ProjeOyun.Entities.Models.Abstract
{
    public sealed record LocalizedKey(string Key);

    public sealed record LocalizedSegment(string Key, object[] Args);

    public abstract class Character
    {
        protected const int DefaultPoisonDamage = 8;

        private static List<LocalizedSegment>? _capturedSegments;

        public static Func<string, object[], string>? TextFormatter { get; set; }

        private int _health;
        private int _maxHealth;
        private int _armor;
        private int _attackPower;
        private int _resourceValue;
        private int _maxResourceValue;
        private int _poisonTurns;

        public string Name { get; protected set; }

        public string ClassName { get; protected set; }

        public string ResourceKey { get; protected set; }

        public string ResourceName => ResolveArgument(new LocalizedKey(ResourceKey));

        public int MaxHealth
        {
            get => _maxHealth;
            protected set => _maxHealth = Math.Max(1, value);
        }

        public int Health
        {
            get => _health;
            private set => _health = Math.Clamp(value, 0, MaxHealth);
        }

        public int Armor
        {
            get => _armor;
            set => _armor = Math.Max(0, value);
        }

        public int AttackPower
        {
            get => _attackPower;
            set => _attackPower = Math.Max(0, value);
        }

        public int MaxResourceValue
        {
            get => _maxResourceValue;
            protected set => _maxResourceValue = Math.Max(0, value);
        }

        public int ResourceValue
        {
            get => _resourceValue;
            protected set => _resourceValue = Math.Clamp(value, 0, MaxResourceValue);
        }

        public int PoisonTurns
        {
            get => _poisonTurns;
            set => _poisonTurns = Math.Max(0, value);
        }

        public bool IsStunned { get; set; }

        public bool IsAlive => Health > 0;

        public static void BeginLogCapture() => _capturedSegments = new List<LocalizedSegment>();

        public static List<LocalizedSegment> EndLogCapture()
        {
            List<LocalizedSegment> result = _capturedSegments ?? new List<LocalizedSegment>();
            _capturedSegments = null;
            return result;
        }

        protected static string FormatText(string key, params object[] args)
        {
            _capturedSegments?.Add(new LocalizedSegment(key, args));
            return FormatImmediate(key, args);
        }

        public static string FormatImmediate(string key, params object[] args)
        {
            object[] resolvedArgs = new object[args.Length];
            for (int i = 0; i < args.Length; i++)
            {
                resolvedArgs[i] = args[i] is LocalizedKey lk ? ResolveArgument(lk) : args[i];
            }

            if (TextFormatter is not null)
            {
                return TextFormatter(key, resolvedArgs);
            }

            return resolvedArgs.Length > 0 ? $"{key}: {string.Join(", ", resolvedArgs)}" : key;
        }

        private static string ResolveArgument(LocalizedKey lk)
        {
            return TextFormatter is not null ? TextFormatter(lk.Key, []) : lk.Key;
        }

        protected Character(
            string name,
            string className,
            int maxHealth,
            int armor,
            int attackPower,
            string resourceKey,
            int maxResourceValue,
            int? initialResource = null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            ArgumentException.ThrowIfNullOrWhiteSpace(className);
            ArgumentException.ThrowIfNullOrWhiteSpace(resourceKey);

            Name = name;
            ClassName = className;
            MaxHealth = maxHealth;
            Health = MaxHealth;
            Armor = armor;
            AttackPower = attackPower;
            ResourceKey = resourceKey;
            MaxResourceValue = maxResourceValue;
            ResourceValue = initialResource ?? MaxResourceValue;
        }

        public virtual int TakeDamage(int amount)
        {
            if (amount <= 0 || !IsAlive)
            {
                return 0;
            }

            int remainingDamage = Armor == 0 ? amount : Math.Max(1, amount - Armor);

            if (this is IShieldable shieldable && shieldable.ShieldPoints > 0)
            {
                int absorbed = Math.Min(shieldable.ShieldPoints, remainingDamage);
                shieldable.ShieldPoints -= absorbed;
                remainingDamage -= absorbed;
            }

            int previousHealth = Health;
            Health -= remainingDamage;
            return previousHealth - Health;
        }

        public virtual int TakeArmorPiercingDamage(int amount)
        {
            if (amount <= 0 || !IsAlive)
            {
                return 0;
            }

            int remainingDamage = amount;

            if (this is IShieldable shieldable && shieldable.ShieldPoints > 0)
            {
                int absorbed = Math.Min(shieldable.ShieldPoints, remainingDamage);
                shieldable.ShieldPoints -= absorbed;
                remainingDamage -= absorbed;
            }

            int previousHealth = Health;
            Health -= remainingDamage;
            return previousHealth - Health;
        }

        public virtual int RestoreHealth(int amount)
        {
            if (amount <= 0 || !IsAlive)
            {
                return 0;
            }

            int previousHealth = Health;
            Health += amount;
            return Health - previousHealth;
        }

        protected virtual void ModifyResource(int delta)
        {
            ResourceValue += delta;
        }

        public virtual string BasicAttack(Character target)
        {
            ArgumentNullException.ThrowIfNull(target);

            if (!IsAlive)
            {
                return FormatText("log.dead_cannot_attack", Name);
            }

            if (!target.IsAlive)
            {
                return FormatText("log.target_already_defeated", target.Name);
            }

            int damage = target.TakeDamage(AttackPower);
            string message = FormatText("log.basic_attack", Name, target.Name, damage);

            if (!target.IsAlive)
            {
                message += " " + FormatText("log.defeated", target.Name);
            }

            return message;
        }

        public virtual string OnTurnStart()
        {
            if (!IsAlive)
            {
                return string.Empty;
            }

            List<string> messages = new();

            if (PoisonTurns > 0)
            {
                int previousHealth = Health;
                Health -= DefaultPoisonDamage;
                int poisonDamage = previousHealth - Health;
                PoisonTurns--;

                messages.Add(FormatText("log.poison_tick", Name, poisonDamage, PoisonTurns));

                if (!IsAlive)
                {
                    messages.Add(FormatText("log.poison_defeated", Name));
                }
            }

            return string.Join(" ", messages);
        }

        public abstract string SpecialAbility1(Character target);

        public abstract string SpecialAbility2(Character target);

        public abstract string[] GetAbilityNames();
    }
}
