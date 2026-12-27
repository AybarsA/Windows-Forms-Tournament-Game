using ProjeOyun.Business.Services;

namespace ProjeOyun
{
    internal sealed record CharacterVisualInfo(
        CharacterType Type,
        string RoleKey,
        string Symbol,
        Color AccentColor,
        Color ResourceColor,
        string Ability1SummaryKey,
        string Ability2SummaryKey,
        string PassiveTitleKey,
        string PassiveDescKey);

    internal static class CharacterVisualData
    {
        private static readonly Dictionary<CharacterType, CharacterVisualInfo> Items = new()
        {
            [CharacterType.Barbarian] = new(
                CharacterType.Barbarian,
                "role.barbarian",
                "⚔",
                Color.FromArgb(204, 102, 54),
                MedievalTheme.ResourceRage,
                "sum.barbarian.1",
                "sum.barbarian.2",
                "pas.barbarian.title",
                "pas.barbarian.desc"),

            [CharacterType.Paladin] = new(
                CharacterType.Paladin,
                "role.paladin",
                "✚",
                Color.FromArgb(218, 178, 86),
                MedievalTheme.ResourceMana,
                "sum.paladin.1",
                "sum.paladin.2",
                "pas.paladin.title",
                "pas.paladin.desc"),

            [CharacterType.Fighter] = new(
                CharacterType.Fighter,
                "role.fighter",
                "🛡",
                Color.FromArgb(166, 154, 132),
                MedievalTheme.ResourceNature,
                "sum.fighter.1",
                "sum.fighter.2",
                "pas.fighter.title",
                "pas.fighter.desc"),

            [CharacterType.Druid] = new(
                CharacterType.Druid,
                "role.druid",
                "✦",
                Color.FromArgb(92, 158, 104),
                MedievalTheme.ResourceMana,
                "sum.druid.1",
                "sum.druid.2",
                "pas.druid.title",
                "pas.druid.desc"),

            [CharacterType.Ranger] = new(
                CharacterType.Ranger,
                "role.ranger",
                "➶",
                Color.FromArgb(136, 166, 92),
                MedievalTheme.ResourceNature,
                "sum.ranger.1",
                "sum.ranger.2",
                "pas.ranger.title",
                "pas.ranger.desc"),

            [CharacterType.Rogue] = new(
                CharacterType.Rogue,
                "role.rogue",
                "🗡",
                Color.FromArgb(162, 138, 120),
                MedievalTheme.ResourceNature,
                "sum.rogue.1",
                "sum.rogue.2",
                "pas.rogue.title",
                "pas.rogue.desc"),

            [CharacterType.Wizard] = new(
                CharacterType.Wizard,
                "role.wizard",
                "❄",
                Color.FromArgb(98, 148, 196),
                MedievalTheme.ResourceMana,
                "sum.wizard.1",
                "sum.wizard.2",
                "pas.wizard.title",
                "pas.wizard.desc")
        };

        private static readonly string[] SupportedExtensions = [".jpg", ".jpeg", ".png"];
        private static readonly Dictionary<CharacterType, Image?> PortraitCache = new();

        public static CharacterVisualInfo Get(CharacterType type) => Items[type];

        public static Image? LoadPortrait(CharacterType type)
        {
            if (PortraitCache.TryGetValue(type, out Image? cached))
            {
                return cached;
            }

            string assetsDir = Path.Combine(AppContext.BaseDirectory, "Assets");
            Image? loaded = null;

            foreach (string ext in SupportedExtensions)
            {
                string filePath = Path.Combine(assetsDir, $"{type}{ext}");
                if (!File.Exists(filePath))
                {
                    continue;
                }

                try
                {
                    byte[] bytes = File.ReadAllBytes(filePath);
                    using MemoryStream stream = new(bytes);
                    using Image temp = Image.FromStream(stream);
                    loaded = new Bitmap(temp);
                    break;
                }
                catch
                {
                    loaded = null;
                }
            }

            PortraitCache[type] = loaded;
            return loaded;
        }
    }
}
