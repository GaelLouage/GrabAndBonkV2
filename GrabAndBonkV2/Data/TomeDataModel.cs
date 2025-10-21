using GrabAndBonkV2.Helpers;
using Harmony;
using Il2Cpp;
using Il2CppAssets.Scripts._Data.Tomes;
using Il2CppAssets.Scripts.Menu.Shop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrabAndBonkV2.Data
{
    public class TomeDataModel
    {
        public static Dictionary<ETome, Action> GetAllTomesToMap()
        {
            return new Dictionary<ETome, Action>
            {
                { ETome.Agility, () =>  MyPlayerHelpers.ChangeStat(EStat.MoveSpeedMultiplier) },
                { ETome.Armor, () => MyPlayerHelpers.ChangeStat(EStat.Armor) },
                { ETome.Attraction, () => MyPlayerHelpers.ChangeStat(EStat.PickupRange) },
                { ETome.Blood, () => MyPlayerHelpers.ChangeStat(EStat.Lifesteal) },
                { ETome.Bounce, () => MyPlayerHelpers.ChangeStat(EStat.ProjectileBounces) },
                { ETome.Cooldown, () => MyPlayerHelpers.ChangeStat(EStat.AttackSpeed) },
                { ETome.Damage, () => MyPlayerHelpers.ChangeStat(EStat.DamageMultiplier) },
                { ETome.Duration, () => MyPlayerHelpers.ChangeStat(EStat.DurationMultiplier) },
                { ETome.Evasion, () => MyPlayerHelpers.ChangeStat(EStat.Evasion) },
                { ETome.Golden, () => MyPlayerHelpers.ChangeStat(EStat.GoldIncreaseMultiplier) },
                { ETome.Health, () => MyPlayerHelpers.ChangeStat(EStat.MaxHealth) },
                { ETome.Knockback, () => MyPlayerHelpers.ChangeStat(EStat.KnockbackMultiplier) },
                { ETome.Luck, () => MyPlayerHelpers.ChangeStat(EStat.Luck) },
                { ETome.Precision, () => MyPlayerHelpers.ChangeStat(EStat.CritDamage) },
                { ETome.ProjectileSpeed, () => MyPlayerHelpers.ChangeStat(EStat.ProjectileSpeedMultiplier) },
                { ETome.Quantity, () => MyPlayerHelpers.ChangeStat(EStat.Projectiles) },
                { ETome.Regeneration, () => MyPlayerHelpers.ChangeStat(EStat.HealthRegen) },
                { ETome.Shield, () => MyPlayerHelpers.ChangeStat(EStat.Shield) },
                { ETome.Size, () => MyPlayerHelpers.ChangeStat(EStat.SizeMultiplier) },
                { ETome.Thorns, () => MyPlayerHelpers.ChangeStat(EStat.Thorns) },
                { ETome.Xp, () => MyPlayerHelpers.ChangeStat(EStat.XpIncreaseMultiplier) },

                // Special behavior tomes
                { ETome.Chaos, RandomStatIncrease },
                { ETome.Gambler, RandomStatIncrease },
                { ETome.Hoarder, RandomStatIncrease },
                { ETome.Cursed, ApplyCursedEffects },
                { ETome.Balance, () => { /* TODO: Define custom Balance behavior */ } }
            };
        }
        private static void ApplyCursedEffects()
        {
            var cursedStats = new[]
            {
                EStat.EnemyAmountMultiplier,
                EStat.EnemyHpMultiplier,
                EStat.EnemySpeedMultiplier,
                EStat.EnemyDamageMultiplier
            };

            foreach (var stat in cursedStats)
            {
                MyPlayerHelpers.ChangeStat(stat);
            }
        }

        private static void RandomStatIncrease()
        {
            var random = new System.Random();
            var eStats = Enum.GetValues(typeof(EStat))
                             .Cast<EStat>()
                             .Where(x => x != EStat.Unused0)
                             .ToList();

            int next = random.Next(eStats.Count);
            MyPlayerHelpers.ChangeStat(eStats[next]);
        }
    }
}
