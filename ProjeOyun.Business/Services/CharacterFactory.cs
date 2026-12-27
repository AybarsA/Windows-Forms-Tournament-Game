using ProjeOyun.Entities.Models.Abstract;
using ProjeOyun.Entities.Models.Concrete;

namespace ProjeOyun.Business.Services
{
    public enum CharacterType
    {
        Barbarian,
        Paladin,
        Fighter,
        Druid,
        Ranger,
        Rogue,
        Wizard
    }

    public static class CharacterFactory
    {
        private static readonly string[] ClassNames =
        [
            "Barbarian",
            "Paladin",
            "Fighter",
            "Druid",
            "Ranger",
            "Rogue",
            "Wizard"
        ];

        public static Character Create(CharacterType type, string? customName = null)
        {
            LanguageManager.EnsureInitialized();
            string name = string.IsNullOrWhiteSpace(customName) ? type.ToString() : customName.Trim();

            return type switch
            {
                CharacterType.Barbarian => new Barbarian(name),
                CharacterType.Paladin => new Paladin(name),
                CharacterType.Fighter => new Fighter(name),
                CharacterType.Druid => new Druid(name),
                CharacterType.Ranger => new Ranger(name),
                CharacterType.Rogue => new Rogue(name),
                CharacterType.Wizard => new Wizard(name),
                _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Unsupported character class.")
            };
        }

        public static Character Create(string className, string? customName = null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(className);

            if (!Enum.TryParse<CharacterType>(className.Trim(), ignoreCase: true, out CharacterType type))
            {
                throw new ArgumentException($"Invalid character class: '{className}'.", nameof(className));
            }

            return Create(type, customName);
        }

        public static IReadOnlyList<string> GetAllClassNames() => ClassNames;
    }
}
