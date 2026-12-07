using System.IO;
using GameFrame.Config;
using GameFrame.Config.Gen;
using NUnit.Framework;
using UnityEngine;

namespace GameFrame.MVC.Tests
{
    public class ConfigLoaderTests
    {
        private static string ConfigBytesDir =>
            Path.GetFullPath(Path.Combine(Application.dataPath, "Resources", "Configs"));

        [Test]
        public void ConfigModel_LoadsAllStarterTables_AndResolvesRefsAndPolymorphism()
        {
            using var context = new MVCContext();
            var configModel = new ConfigModel(new FileConfigLoader(ConfigBytesDir));
            context.RegisterModel(configModel);
            context.Initialize();

            Assert.IsTrue(configModel.IsLoaded);
            var tables = configModel.RequireTables();

            // 1. 单行全局配置表
            var global = tables.TbGlobalConfig;
            Assert.AreEqual(22.0f, global.RollStaminaCost, 0.0001f);
            Assert.AreEqual(0.32f, global.RollInvulnerableSeconds, 0.0001f);
            Assert.AreEqual(0.18f, global.ParryWindowSeconds, 0.0001f);
            Assert.AreEqual(3, global.DefaultFlaskCharges);
            Assert.AreEqual(4, global.DefaultCharmNotches);

            // 2. 武器表 + 外键自动解析（关联道具 + 关联招式列表）
            var sword = tables.TbWeapon.Get(2001);
            Assert.IsNotNull(sword);
            Assert.AreEqual(42, sword.BaseDamage);
            Assert.AreEqual(DamageType.Physical, sword.DamageType);
            Assert.AreEqual(ScalingGrade.C, sword.Scaling.Strength);
            Assert.AreEqual(ScalingGrade.None, sword.Scaling.Intelligence);
            Assert.IsNotNull(sword.Id_Ref);
            Assert.AreEqual("旧铁直剑", sword.Id_Ref.Name);
            Assert.AreEqual(3, sword.AttackActionIds_Ref.Count);
            Assert.AreEqual("直剑轻击一段", sword.AttackActionIds_Ref[0].Name);

            // 3. 护符表 + 多态效果解析
            var poiseCharm = tables.TbCharm.Get(3001);
            Assert.AreEqual(2, poiseCharm.NotchCost);
            Assert.AreEqual(2, poiseCharm.Effects.Count);

            var statEffect = poiseCharm.Effects[0] as StatModifierEffect;
            Assert.IsNotNull(statEffect);
            Assert.AreEqual(StatType.MaxHp, statEffect.Stat);
            Assert.AreEqual(40f, statEffect.FlatBonus, 0.0001f);
            Assert.AreEqual(0.1f, statEffect.PercentBonus, 0.0001f);

            var rollEffect = poiseCharm.Effects[1] as ModifyRollEffect;
            Assert.IsNotNull(rollEffect);
            Assert.AreEqual(0.85f, rollEffect.StaminaCostMultiplier, 0.0001f);

            var parryCharm = tables.TbCharm.Get(3002);
            var parryEffect = parryCharm.Effects[0] as OnParryHealEffect;
            Assert.IsNotNull(parryEffect);
            Assert.AreEqual(25, parryEffect.HealHp);

            // 4. 敌人表 + Boss 掉落外键解析
            var boss = tables.TbEnemy.Get(20001);
            Assert.IsTrue(boss.IsBoss);
            Assert.AreEqual(1450, boss.MaxHp);
            Assert.AreEqual(2, boss.Drops.Count);
            Assert.AreEqual("钟楼锈钥匙", boss.Drops[0].ItemId_Ref.Name);

            // 5. 篝火表 + 多态解锁条件与外键解析
            var bonfire1 = tables.TbBonfire.Get(1);
            Assert.IsInstanceOf<AlwaysUnlocked>(bonfire1.UnlockCondition);

            var bonfire2 = tables.TbBonfire.Get(2);
            var keyCond = bonfire2.UnlockCondition as RequireKeyItem;
            Assert.IsNotNull(keyCond);
            Assert.AreEqual("钟楼锈钥匙", keyCond.ItemId_Ref.Name);

            var bonfire3 = tables.TbBonfire.Get(3);
            var bossCond = bonfire3.UnlockCondition as RequireDefeatedEnemy;
            Assert.IsNotNull(bossCond);
            Assert.AreEqual("钟楼守卫者·阿什", bossCond.EnemyId_Ref.Name);

            var bonfire4 = tables.TbBonfire.Get(4);
            var abilityCond = bonfire4.UnlockCondition as RequireAbility;
            Assert.IsNotNull(abilityCond);
            Assert.AreEqual(AbilityType.DoubleJump, abilityCond.Ability);
        }

        [Test]
        public void ResourcesConfigLoader_LoadsFromUnityResources()
        {
            var loader = new ResourcesConfigLoader("Configs");
            var tables = new Tables(loader.LoadByteBuf);

            Assert.IsNotNull(tables.TbGlobalConfig);
            Assert.Greater(tables.TbItem.DataList.Count, 0);
            Assert.Greater(tables.TbWeapon.DataList.Count, 0);
        }
    }
}
