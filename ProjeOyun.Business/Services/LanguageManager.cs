using ProjeOyun.Entities.Models.Abstract;

namespace ProjeOyun.Business.Services
{
    public static class LanguageManager
    {
        public const string Turkish = "TR";

        public const string English = "EN";

        private static readonly Dictionary<string, string> TrTexts = new()
        {
            ["resource.rage"] = "Öfke",
            ["resource.mana"] = "Mana",
            ["resource.stamina"] = "Dayanıklılık",
            ["resource.focus"] = "Odak",
            ["resource.energy"] = "Enerji",

            ["skill.barbarian.1"] = "Balta Darbesi",
            ["skill.barbarian.2"] = "Yıkıcı Savurma",
            ["skill.paladin.1"] = "Kutsal Darbe",
            ["skill.paladin.2"] = "Işığın Dokunuşu",
            ["skill.fighter.1"] = "Çift Kılıç Darbesi",
            ["skill.fighter.2"] = "Savunma Duruşu",
            ["skill.druid.1"] = "Doğa Pençesi",
            ["skill.druid.2"] = "Yaşam Pınarı",
            ["skill.ranger.1"] = "Keskin Ok",
            ["skill.ranger.2"] = "Zehirli Ok",
            ["skill.rogue.1"] = "Gölge Hançeri",
            ["skill.rogue.2"] = "Zehirli Bıçak",
            ["skill.wizard.1"] = "Ateş Topu",
            ["skill.wizard.2"] = "Buz Mızrağı",

            ["action.basic_attack"] = "Normal Saldırı",
            ["action.shield"] = "Kalkan Aç",
            ["action.free"] = "Ücretsiz",
            ["action.cd_short"] = "CD: {0} tur",
            ["action.basic_sub"] = "{0} Hasar",
            ["action.barb2_sub"] = "1 tur bekleme",
            ["action.pal1_sub"] = "20 Mana",
            ["action.pal2_sub"] = "35 Mana • +31 Can",
            ["action.pal_shield_sub"] = "25 Mana • +20 Kalkan",
            ["action.fgt1_sub"] = "25 Dayanıklılık",
            ["action.fgt2_sub"] = "30 Day. • +20 Kalkan",
            ["action.dru1_sub"] = "20 Mana",
            ["action.dru2_sub"] = "35 Mana • +35 Can",
            ["action.rng1_sub"] = "25 Odak",
            ["action.rng2_sub"] = "26 Odak • Zehir",
            ["action.rog1_sub"] = "23 Enerji",
            ["action.rog2_sub"] = "23 Enerji • Zehir",
            ["action.wiz1_sub"] = "34 Mana • Zırh Deler",
            ["action.wiz2_sub"] = "30 Mana • Zırh Deler",

            ["role.barbarian"] = "Öfke Savaşçısı",
            ["role.paladin"] = "Kutsal Muhafız",
            ["role.fighter"] = "Usta Düellocu",
            ["role.druid"] = "Doğa Büyücüsü",
            ["role.ranger"] = "Keskin Nişancı",
            ["role.rogue"] = "Gölge Suikastçısı",
            ["role.wizard"] = "Element Büyücüsü",

            ["sum.barbarian.1"] = "25 hasar (Öfke Patlaması'nda +%50)",
            ["sum.barbarian.2"] = "32 hasar • 1 tur bekleme",
            ["pas.barbarian.title"] = "ÖFKE PATLAMASI",
            ["pas.barbarian.desc"] = "Hasar aldıkça +25 Öfke; 100 Öfke'de 2 tur +%50 hasar.",

            ["sum.paladin.1"] = "32 hasar • 20 Mana",
            ["sum.paladin.2"] = "+31 Can • 35 Mana",
            ["pas.paladin.title"] = "KUTSAL KALKAN & ŞİFA",
            ["pas.paladin.desc"] = "25 Mana ile +20 Kalkan açar ve kendisini iyileştirir.",

            ["sum.fighter.1"] = "34 hasar • 25 Day.",
            ["sum.fighter.2"] = "+20 Kalkan & +8 bonus • 30 Day.",
            ["pas.fighter.title"] = "SAVUNMA DURUŞU",
            ["pas.fighter.desc"] = "Kalkan sonrası sonraki saldırıya +8 bonus hasar eklenir.",

            ["sum.druid.1"] = "33 hasar • 20 Mana",
            ["sum.druid.2"] = "+35 Can • 35 Mana",
            ["pas.druid.title"] = "DOĞA ŞİFACISI",
            ["pas.druid.desc"] = "Hafif zırh, yüksek Mana ve en güçlü şifa büyüsüne sahiptir.",

            ["sum.ranger.1"] = "39 hasar • %5 ıskalama • 25 Odak",
            ["sum.ranger.2"] = "22 hasar + 3 tur zehir • 26 Odak",
            ["pas.ranger.title"] = "İSABET & ZEHİRLİ OK",
            ["pas.ranger.desc"] = "Keskin Ok 39 sabit vurur; Zehirli Ok zırhı yok sayan zehir bırakır.",

            ["sum.rogue.1"] = "28 hasar • %35 kritik • 23 Enerji",
            ["sum.rogue.2"] = "20 hasar + 3 tur zehir • 23 Enerji",
            ["pas.rogue.title"] = "SIYRILMA (DODGE)",
            ["pas.rogue.desc"] = "%16 ihtimalle saldırıdan sıyrılır (0 hasar). Kritik ve zehir odaklıdır.",

            ["sum.wizard.1"] = "38 zırh delen büyü • 34 Mana",
            ["sum.wizard.2"] = "27 zırh delen + %15 stun • 30 Mana",
            ["pas.wizard.title"] = "BUZ & YIKIM",
            ["pas.wizard.desc"] = "Büyüleri zırhı deler; tur başı +16 Mana yeniler.",

            ["ui.app_title"] = "RPG ARENA",
            ["ui.select_subtitle"] = "Şampiyonunu seç, oyun modunu belirle ve arenada yerini al",
            ["ui.select_window"] = "RPG Arena — Kahraman Seçimi",
            ["ui.choose_fighter"] = "SAVAŞÇINI SEÇ",
            ["ui.hero_summary"] = "KAHRAMAN ÖZETİ",
            ["ui.abilities"] = "YETENEKLER",
            ["ui.hero_name_label"] = "KAHRAMAN ADI (İSTEĞE BAĞLI)",
            ["ui.hero_name_placeholder"] = "Boş bırakılırsa sınıf adı kullanılır",
            ["ui.game_mode"] = "OYUN MODU",
            ["ui.mode_single"] = "Tek Maç",
            ["ui.mode_single_desc"] = "Rakibini kendin seç ve tek karşılaşmada kozlarını paylaş.",
            ["ui.mode_tournament"] = "3 Turluk Turnuva",
            ["ui.mode_tournament_desc"] = "3 farklı rastgele rakiple art arda savaş. Her tur sonu %50 can yenilenir.",
            ["ui.choose_enemy"] = "RAKİBİNİ SEÇ",
            ["ui.tournament_random_info"] = "✦ 3 rastgele rakip gelecek",
            ["ui.enter_arena"] = "ARENAYA GİR",
            ["ui.stat_hp"] = "Can",
            ["ui.stat_armor"] = "Zırh",
            ["ui.stat_attack"] = "Saldırı Gücü",
            ["ui.unarmored"] = "0 (Zırhsız)",
            ["ui.mini_stat"] = "Can {0}  •  Zırh {1}  •  {2} {3}",
            ["ui.selected_enemy"] = "Seçili: {0}  •  Can {1}  •  Zırh {2}  •  {3} {4}",

            ["ui.arena_window"] = "RPG Arena — Savaş Alanı",
            ["ui.turn_player"] = "TUR {0}  —  SIRA SİZDE",
            ["ui.turn_enemy"] = "TUR {0}  —  RAKİP DÜŞÜNÜYOR...",
            ["ui.turn_stunned"] = "TUR {0}  —  SERSEMLEDİNİZ!",
            ["ui.battle_over"] = "SAVAŞ SONA ERDİ",
            ["ui.badge_tournament"] = "✦ Turnuva Maçı {0}/{1}",
            ["ui.badge_single"] = "Tek Maç",
            ["ui.label_player"] = "OYUNCU",
            ["ui.label_enemy"] = "RAKİP",
            ["ui.label_hp_bar"] = "CAN (HP)",
            ["ui.label_stats_line"] = "🛡 Zırh: {0}      ⚔ Saldırı Gücü: {1}",
            ["ui.actions_title"] = "HAMLELER",
            ["ui.log_title"] = "SAVAŞ GÜNLÜĞÜ",
            ["ui.status_shield"] = "🛡 Kalkan: {0}",
            ["ui.status_poison"] = "☠ Zehir ({0} tur)",
            ["ui.status_stunned"] = "❄ SERSEMLEMİŞ",
            ["ui.status_rage"] = "🔥 Öfke Patlaması ({0} tur)",
            ["ui.status_bonus"] = "+{0} Bonus Hasar",
            ["ui.result_round_win"] = "{0}. TURU KAZANDIN!",
            ["ui.result_next_hint"] = "{0}\n\nHazır olduğunda sıradaki maça geçebilirsin.",
            ["ui.result_champion"] = "TURNUVA ŞAMPİYONU!",
            ["ui.result_victory"] = "ZAFER!",
            ["ui.result_defeat"] = "MAĞLUBİYET",
            ["ui.result_single_win"] = "Tebrikler! {0}, {1} rakibini {2}. turda mağlup etti!",
            ["ui.result_single_lose"] = "{0}, {1} karşısında {2}. turda yenildi.",
            ["ui.btn_next_enemy"] = "SONRAKİ RAKİP",
            ["ui.btn_play_again"] = "Tekrar Oyna",
            ["ui.btn_back_select"] = "Karakter Seçimine Dön",

            ["enemy.prefix"] = "Rakip {0}",
            ["log.turn_prefix"] = "[Tur {0}] {1}",
            ["log.battle_started"] = "Savaş başladı! {0} ({1}) vs {2} ({3}).",
            ["log.battle_ended"] = "Savaş sona erdi! Kazanan: {0} ({1}).",
            ["log.battle_already_ended"] = "Savaş zaten sona erdi.",
            ["log.not_player_turn"] = "Hamle sırası oyuncuda değil.",
            ["log.not_enemy_turn"] = "Hamle sırası rakipte değil.",
            ["log.invalid_move"] = "Geçersiz hamle tipi: {0}.",
            ["log.stun_skipped"] = "{0} sersemlediği için bu tur hamle yapamadı!",
            ["log.dodge_bonus"] = "({0} saldırıdan sıyrıldı - Dodge!)",
            ["log.dead_cannot_attack"] = "{0} hayatta olmadığı için saldıramaz.",
            ["log.dead_cannot_use_ability"] = "{0} hayatta olmadığı için yetenek kullanamaz.",
            ["log.dead_cannot_shield"] = "{0} hayatta olmadığı için kalkan açamaz.",
            ["log.dead_cannot_heal"] = "{0} hayatta olmadığı için iyileştirme yapamaz.",
            ["log.target_already_defeated"] = "{0} zaten yenildi.",
            ["log.defeated"] = "{0} yenildi!",
            ["log.basic_attack"] = "{0}, {1} karakterine normal saldırıyla {2} hasar verdi.",
            ["log.basic_attack_rage"] = "{0}, {1} karakterine normal saldırıyla (Öfke Patlaması) {2} hasar verdi.",
            ["log.basic_attack_bonus"] = "{0}, {1} karakterine normal saldırıyla (+{3} duruş bonusu) {2} hasar verdi.",
            ["log.ability_damage"] = "{0}, {1} ile {2} karakterine {3} hasar verdi.",
            ["log.ability_damage_rage"] = "{0}, {1} (Öfke Patlaması) ile {2} karakterine {3} hasar verdi.",
            ["log.ability_damage_bonus"] = "{0}, {1} (+{4} duruş bonusu) ile {2} karakterine {3} hasar verdi.",
            ["log.ability_damage_crit"] = "{0}, {1} ile {2} karakterine {3} hasar verdi. KRİTİK!",
            ["log.ability_fixed_damage"] = "{0}, {1} ile {2} karakterine {3} sabit hasar verdi.",
            ["log.ability_spell_damage"] = "{0}, {1} ile {2} karakterine {3} büyü hasarı verdi.",
            ["log.ability_piercing_damage"] = "{0}, {1} ile {2} karakterine {3} zırh delen hasar verdi.",
            ["log.ability_missed"] = "{0}, {1} fırlattı ancak hedefi ıskaladı!",
            ["log.ability_cooldown"] = "{0} bekleme süresinde! (Kalan: {1} tur).",
            ["log.poison_tick"] = "{0} zehirden {1} gerçek hasar aldı (kalan zehir: {2} tur).",
            ["log.poison_defeated"] = "{0} zehir nedeniyle yenildi!",
            ["log.poison_applied"] = "{0} zehirlendi ({1} tur boyunca tur başı {2} gerçek hasar).",
            ["log.rage_active"] = "{0} Öfke Patlaması içinde! (Kalan: {1} tur, +%50 hasar).",
            ["log.rage_ended"] = "{0} karakterinin Öfke Patlaması sona erdi ve Öfke sıfırlandı.",
            ["log.resource_regen"] = "{0} tur başında {1} {2} yeniledi.",
            ["log.not_enough_resource"] = "{0}, {1} için yeterli {3} kaynağına sahip değil ({2} gerekli).",
            ["log.shield_activated"] = "{0} kutsal kalkan açtı (+{1} Kalkan, toplam: {2}).",
            ["log.defensive_stance"] = "{0}, Savunma Duruşu aldı (+{1} Kalkan, sonraki saldırıya +{2} bonus hasar).",
            ["log.healed"] = "{0}, {1} ile {2} karakterine +{3} Can kazandırdı.",
            ["log.stun_applied"] = "{0} donarak sersemledi!",
            ["log.not_shieldable"] = "{0} kalkan kullanabilen bir sınıf değil.",

            ["log.tournament_no_game"] = "Aktif bir oyun bulunamadı.",
            ["log.tournament_already_won"] = "Turnuva zaferle tamamlandı!",
            ["log.tournament_already_lost"] = "Turnuva yenilgiyle sona erdi.",
            ["log.tournament_in_progress"] = "Mevcut savaş henüz sona ermedi.",
            ["log.tournament_eliminated"] = "{0} {1}. turda elendi. Turnuva sona erdi.",
            ["log.tournament_won_single"] = "Tebrikler! {0} tek maçı kazandı!",
            ["log.tournament_champion"] = "Tebrikler! {0} 3 turluk turnuvanın şampiyonu oldu!",
            ["log.tournament_round_advance"] = "{0} {1}. turu kazandı! +{2} Can yenilendi, zehir ve sersemleme etkileri temizlendi. {3}. tur rakibi: {4} ({5})."
        };

        private static readonly Dictionary<string, string> EnTexts = new()
        {
            ["resource.rage"] = "Rage",
            ["resource.mana"] = "Mana",
            ["resource.stamina"] = "Stamina",
            ["resource.focus"] = "Focus",
            ["resource.energy"] = "Energy",

            ["skill.barbarian.1"] = "Axe Strike",
            ["skill.barbarian.2"] = "Devastating Swing",
            ["skill.paladin.1"] = "Holy Strike",
            ["skill.paladin.2"] = "Touch of Light",
            ["skill.fighter.1"] = "Twin Blade Strike",
            ["skill.fighter.2"] = "Defensive Stance",
            ["skill.druid.1"] = "Nature Claw",
            ["skill.druid.2"] = "Life Spring",
            ["skill.ranger.1"] = "Sharp Arrow",
            ["skill.ranger.2"] = "Poison Arrow",
            ["skill.rogue.1"] = "Shadow Dagger",
            ["skill.rogue.2"] = "Poisoned Blade",
            ["skill.wizard.1"] = "Fireball",
            ["skill.wizard.2"] = "Frost Lance",

            ["action.basic_attack"] = "Basic Attack",
            ["action.shield"] = "Raise Shield",
            ["action.free"] = "Free",
            ["action.cd_short"] = "CD: {0} turn",
            ["action.basic_sub"] = "{0} Damage",
            ["action.barb2_sub"] = "1-turn cooldown",
            ["action.pal1_sub"] = "20 Mana",
            ["action.pal2_sub"] = "35 Mana • +31 HP",
            ["action.pal_shield_sub"] = "25 Mana • +20 Shield",
            ["action.fgt1_sub"] = "25 Stamina",
            ["action.fgt2_sub"] = "30 Stam. • +20 Shield",
            ["action.dru1_sub"] = "20 Mana",
            ["action.dru2_sub"] = "35 Mana • +35 HP",
            ["action.rng1_sub"] = "25 Focus",
            ["action.rng2_sub"] = "26 Focus • Poison",
            ["action.rog1_sub"] = "23 Energy",
            ["action.rog2_sub"] = "23 Energy • Poison",
            ["action.wiz1_sub"] = "34 Mana • Pierces Armor",
            ["action.wiz2_sub"] = "30 Mana • Pierces Armor",

            ["role.barbarian"] = "Rage Bruiser",
            ["role.paladin"] = "Holy Guardian",
            ["role.fighter"] = "Master Duelist",
            ["role.druid"] = "Nature Mage",
            ["role.ranger"] = "Sharpshooter",
            ["role.rogue"] = "Shadow Assassin",
            ["role.wizard"] = "Elemental Mage",

            ["sum.barbarian.1"] = "25 dmg (+50% in Rage Burst)",
            ["sum.barbarian.2"] = "32 dmg • 1-turn cooldown",
            ["pas.barbarian.title"] = "RAGE BURST",
            ["pas.barbarian.desc"] = "+25 Rage per hit taken; at 100 Rage, +50% dmg for 2 turns.",

            ["sum.paladin.1"] = "32 dmg • 20 Mana",
            ["sum.paladin.2"] = "+31 HP • 35 Mana",
            ["pas.paladin.title"] = "HOLY SHIELD & HEAL",
            ["pas.paladin.desc"] = "Raises a +20 shield for 25 Mana and heals in danger.",

            ["sum.fighter.1"] = "34 dmg • 25 Stamina",
            ["sum.fighter.2"] = "+20 Shield & +8 bonus • 30 Stam.",
            ["pas.fighter.title"] = "DEFENSIVE STANCE",
            ["pas.fighter.desc"] = "Raising shield adds +8 bonus dmg to the next attack.",

            ["sum.druid.1"] = "33 dmg • 20 Mana",
            ["sum.druid.2"] = "+35 HP • 35 Mana",
            ["pas.druid.title"] = "NATURE HEALER",
            ["pas.druid.desc"] = "Light armor, deep Mana pool, and the strongest heal.",

            ["sum.ranger.1"] = "39 dmg • 5% miss • 25 Focus",
            ["sum.ranger.2"] = "22 dmg + 3-turn poison • 26 Focus",
            ["pas.ranger.title"] = "PRECISION & VENOM",
            ["pas.ranger.desc"] = "Sharp Arrow hits for 39; Poison Arrow ignores armor.",

            ["sum.rogue.1"] = "28 dmg • 35% crit • 23 Energy",
            ["sum.rogue.2"] = "20 dmg + 3-turn poison • 23 Energy",
            ["pas.rogue.title"] = "EVASION (DODGE)",
            ["pas.rogue.desc"] = "16% dodge chance for 0 dmg. Crits & poison pressure.",

            ["sum.wizard.1"] = "38 armor-piercing • 34 Mana",
            ["sum.wizard.2"] = "27 piercing + 15% stun • 30 Mana",
            ["pas.wizard.title"] = "FROST & DESTRUCTION",
            ["pas.wizard.desc"] = "Spells pierce armor; +16 Mana regen per turn.",

            ["ui.app_title"] = "RPG ARENA",
            ["ui.select_subtitle"] = "Choose your champion, pick a game mode, and enter the arena",
            ["ui.select_window"] = "RPG Arena — Hero Selection",
            ["ui.choose_fighter"] = "CHOOSE YOUR FIGHTER",
            ["ui.hero_summary"] = "HERO SUMMARY",
            ["ui.abilities"] = "ABILITIES",
            ["ui.hero_name_label"] = "HERO NAME (OPTIONAL)",
            ["ui.hero_name_placeholder"] = "Leave blank to use class name",
            ["ui.game_mode"] = "GAME MODE",
            ["ui.mode_single"] = "Single Match",
            ["ui.mode_single_desc"] = "Pick your own rival and duel in a single showdown.",
            ["ui.mode_tournament"] = "3-Round Tournament",
            ["ui.mode_tournament_desc"] = "Battle 3 distinct random rivals in a row. Heals 50% HP after each win.",
            ["ui.choose_enemy"] = "CHOOSE YOUR RIVAL",
            ["ui.tournament_random_info"] = "✦ 3 random rivals will appear",
            ["ui.enter_arena"] = "ENTER ARENA",
            ["ui.stat_hp"] = "Health",
            ["ui.stat_armor"] = "Armor",
            ["ui.stat_attack"] = "Attack Power",
            ["ui.unarmored"] = "0 (Unarmored)",
            ["ui.mini_stat"] = "HP {0}  •  Armor {1}  •  {2} {3}",
            ["ui.selected_enemy"] = "Selected: {0}  •  HP {1}  •  Armor {2}  •  {3} {4}",

            ["ui.arena_window"] = "RPG Arena — Battleground",
            ["ui.turn_player"] = "TURN {0}  —  YOUR TURN",
            ["ui.turn_enemy"] = "TURN {0}  —  ENEMY THINKING...",
            ["ui.turn_stunned"] = "TURN {0}  —  STUNNED!",
            ["ui.battle_over"] = "BATTLE ENDED",
            ["ui.badge_tournament"] = "✦ Tournament Match {0}/{1}",
            ["ui.badge_single"] = "Single Match",
            ["ui.label_player"] = "PLAYER",
            ["ui.label_enemy"] = "ENEMY",
            ["ui.label_hp_bar"] = "HEALTH (HP)",
            ["ui.label_stats_line"] = "🛡 Armor: {0}      ⚔ Attack Power: {1}",
            ["ui.actions_title"] = "ACTIONS",
            ["ui.log_title"] = "BATTLE LOG",
            ["ui.status_shield"] = "🛡 Shield: {0}",
            ["ui.status_poison"] = "☠ Poison ({0}t)",
            ["ui.status_stunned"] = "❄ STUNNED",
            ["ui.status_rage"] = "🔥 Rage Burst ({0}t)",
            ["ui.status_bonus"] = "+{0} Bonus Damage",
            ["ui.result_round_win"] = "ROUND {0} VICTORY!",
            ["ui.result_next_hint"] = "{0}\n\nProceed to the next rival when you are ready.",
            ["ui.result_champion"] = "TOURNAMENT CHAMPION!",
            ["ui.result_victory"] = "VICTORY!",
            ["ui.result_defeat"] = "DEFEAT",
            ["ui.result_single_win"] = "Congratulations! {0} defeated {1} on turn {2}!",
            ["ui.result_single_lose"] = "{0} was defeated by {1} on turn {2}.",
            ["ui.btn_next_enemy"] = "NEXT RIVAL",
            ["ui.btn_play_again"] = "Play Again",
            ["ui.btn_back_select"] = "Back to Hero Select",

            ["enemy.prefix"] = "Enemy {0}",
            ["log.turn_prefix"] = "[Turn {0}] {1}",
            ["log.battle_started"] = "Battle started! {0} ({1}) vs {2} ({3}).",
            ["log.battle_ended"] = "Battle ended! Winner: {0} ({1}).",
            ["log.battle_already_ended"] = "The battle has already ended.",
            ["log.not_player_turn"] = "It is not the player's turn.",
            ["log.not_enemy_turn"] = "It is not the enemy's turn.",
            ["log.invalid_move"] = "Invalid move type: {0}.",
            ["log.stun_skipped"] = "{0} is stunned and could not act this turn!",
            ["log.dodge_bonus"] = "({0} dodged the attack - Dodge!)",
            ["log.dead_cannot_attack"] = "{0} cannot attack while defeated.",
            ["log.dead_cannot_use_ability"] = "{0} cannot use abilities while defeated.",
            ["log.dead_cannot_shield"] = "{0} cannot raise a shield while defeated.",
            ["log.dead_cannot_heal"] = "{0} cannot heal while defeated.",
            ["log.target_already_defeated"] = "{0} is already defeated.",
            ["log.defeated"] = "{0} has been defeated!",
            ["log.basic_attack"] = "{0} hit {1} with a basic attack for {2} damage.",
            ["log.basic_attack_rage"] = "{0} hit {1} with a basic attack (Rage Burst) for {2} damage.",
            ["log.basic_attack_bonus"] = "{0} hit {1} with a basic attack (+{3} stance bonus) for {2} damage.",
            ["log.ability_damage"] = "{0} used {1} on {2} for {3} damage.",
            ["log.ability_damage_rage"] = "{0} used {1} (Rage Burst) on {2} for {3} damage.",
            ["log.ability_damage_bonus"] = "{0} used {1} (+{4} stance bonus) on {2} for {3} damage.",
            ["log.ability_damage_crit"] = "{0} used {1} on {2} for {3} damage. CRITICAL!",
            ["log.ability_fixed_damage"] = "{0} hit {2} with {1} for {3} fixed damage.",
            ["log.ability_spell_damage"] = "{0} cast {1} on {2} for {3} spell damage.",
            ["log.ability_piercing_damage"] = "{0} pierced {2} with {1} for {3} armor-piercing damage.",
            ["log.ability_missed"] = "{0} fired {1} but missed the target!",
            ["log.ability_cooldown"] = "{0} is on cooldown! ({1} turn left).",
            ["log.poison_tick"] = "{0} took {1} true poison damage ({2} turns remaining).",
            ["log.poison_defeated"] = "{0} succumbed to poison!",
            ["log.poison_applied"] = "{0} is poisoned ({1} turns of {2} true damage per turn).",
            ["log.rage_active"] = "{0} is in Rage Burst! ({1} turns left, +50% damage).",
            ["log.rage_ended"] = "{0}'s Rage Burst ended and Rage has reset.",
            ["log.resource_regen"] = "{0} restored {1} {2} at turn start.",
            ["log.not_enough_resource"] = "{0} does not have enough {3} for {1} ({2} required).",
            ["log.shield_activated"] = "{0} raised a sacred shield (+{1} Shield, total: {2}).",
            ["log.defensive_stance"] = "{0} entered Defensive Stance (+{1} Shield, +{2} bonus damage on next attack).",
            ["log.healed"] = "{0} used {1} on {2} for +{3} HP.",
            ["log.stun_applied"] = "{0} is frozen solid and stunned!",
            ["log.not_shieldable"] = "{0} cannot use a shield.",

            ["log.tournament_no_game"] = "No active game found.",
            ["log.tournament_already_won"] = "Tournament already won!",
            ["log.tournament_already_lost"] = "Tournament ended in defeat.",
            ["log.tournament_in_progress"] = "The current battle is not over yet.",
            ["log.tournament_eliminated"] = "{0} was eliminated in round {1}. Tournament over.",
            ["log.tournament_won_single"] = "Congratulations! {0} won the single match!",
            ["log.tournament_champion"] = "Congratulations! {0} is the 3-round tournament champion!",
            ["log.tournament_round_advance"] = "{0} won round {1}! Restored +{2} HP and cleansed poison and stun. Round {3} rival: {4} ({5})."
        };

        public static event Action? LanguageChanged;

        public static string CurrentLanguage { get; private set; } = English;

        static LanguageManager()
        {
            Character.TextFormatter = GetText;
        }

        public static void EnsureInitialized()
        {
            Character.TextFormatter ??= GetText;
        }

        public static void SetLanguage(string language)
        {
            string normalized = string.Equals(language?.Trim(), Turkish, StringComparison.OrdinalIgnoreCase)
                ? Turkish
                : English;

            if (CurrentLanguage == normalized)
            {
                return;
            }

            CurrentLanguage = normalized;
            LanguageChanged?.Invoke();
        }

        public static void ToggleLanguage()
        {
            SetLanguage(CurrentLanguage == Turkish ? English : Turkish);
        }

        public static string GetText(string key)
        {
            Dictionary<string, string> dict = CurrentLanguage == Turkish ? TrTexts : EnTexts;
            if (dict.TryGetValue(key, out string? value))
            {
                return value;
            }

            if (EnTexts.TryGetValue(key, out string? fallback))
            {
                return fallback;
            }

            return key;
        }

        public static string GetText(string key, params object[] args)
        {
            string template = GetText(key);
            if (args.Length == 0)
            {
                return template;
            }

            object[] resolved = new object[args.Length];
            for (int i = 0; i < args.Length; i++)
            {
                resolved[i] = args[i] is LocalizedKey lk ? GetText(lk.Key) : args[i];
            }

            return string.Format(template, resolved);
        }
    }
}
