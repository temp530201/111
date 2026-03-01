using System;
using System.Collections.Generic;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200015A RID: 346
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class UnlockCondition : MonoBehaviour
{
	// Token: 0x0400080F RID: 2063
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public List<UnlockCondition.MonsterUnlockData> monsterUnlockDataList = new List<UnlockCondition.MonsterUnlockData>();

	// Token: 0x0200015B RID: 347
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	public enum ez
	{
		// Token: 0x04000811 RID: 2065
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Level,
		// Token: 0x04000812 RID: 2066
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Honor,
		// Token: 0x04000813 RID: 2067
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		AccumulatedHonor,
		// Token: 0x04000814 RID: 2068
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Coin,
		// Token: 0x04000815 RID: 2069
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		AccumulatedCoin,
		// Token: 0x04000816 RID: 2070
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Hot,
		// Token: 0x04000817 RID: 2071
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Time,
		// Token: 0x04000818 RID: 2072
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		MonsterIdInTown,
		// Token: 0x04000819 RID: 2073
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		MonstersInTown,
		// Token: 0x0400081A RID: 2074
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Building,
		// Token: 0x0400081B RID: 2075
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		MonsterIdPurchaseCost,
		// Token: 0x0400081C RID: 2076
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		MonsterIdKilled,
		// Token: 0x0400081D RID: 2077
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		MonstersKilled,
		// Token: 0x0400081E RID: 2078
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		MonstersPurchaseCost,
		// Token: 0x0400081F RID: 2079
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		BossKilled,
		// Token: 0x04000820 RID: 2080
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		RiteCount,
		// Token: 0x04000821 RID: 2081
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		DecorateCount,
		// Token: 0x04000822 RID: 2082
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		DefenseEggCount,
		// Token: 0x04000823 RID: 2083
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		DecorateIdOwned,
		// Token: 0x04000824 RID: 2084
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		HeroCountByLevel,
		// Token: 0x04000825 RID: 2085
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		AccumulatedMagicUse,
		// Token: 0x04000826 RID: 2086
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		UnlockedMonsterCount,
		// Token: 0x04000827 RID: 2087
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		UnlockedGenMonsterLevel,
		// Token: 0x04000828 RID: 2088
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		AccumulatedEvent,
		// Token: 0x04000829 RID: 2089
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		CatchGoblin,
		// Token: 0x0400082A RID: 2090
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		GoblinKilled,
		// Token: 0x0400082B RID: 2091
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		BlessedHeroCount,
		// Token: 0x0400082C RID: 2092
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		BlessRiteCount,
		// Token: 0x0400082D RID: 2093
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		RedQualityCount,
		// Token: 0x0400082E RID: 2094
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		OrangeQualityCount
	}

	// Token: 0x0200015C RID: 348
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	[Serializable]
	public class Unit_Condition
	{
		// Token: 0x06001BC2 RID: 7106 RVA: 0x000E6C8D File Offset: 0x000E4E8D
		public string mpt()
		{
			return jh.fre(this.condition_id).lqv;
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06001BC4 RID: 7108 RVA: 0x000E6C9F File Offset: 0x000E4E9F
		public float nvt
		{
			get
			{
				return float.Parse(jh.fre(this.condition_id).lqu);
			}
		}

		// Token: 0x06001BC5 RID: 7109 RVA: 0x000E6CB6 File Offset: 0x000E4EB6
		public UnlockCondition.ez ono()
		{
			return (UnlockCondition.ez)Enum.Parse(typeof(UnlockCondition.ez), jh.fre(this.condition_id).lqs);
		}

		// Token: 0x06001BC6 RID: 7110 RVA: 0x000E6CDC File Offset: 0x000E4EDC
		public string dfn()
		{
			return jh.fre(this.condition_id).lqt;
		}

		// Token: 0x06001BC7 RID: 7111 RVA: 0x000E6CB6 File Offset: 0x000E4EB6
		public UnlockCondition.ez eqa()
		{
			return (UnlockCondition.ez)Enum.Parse(typeof(UnlockCondition.ez), jh.fre(this.condition_id).lqs);
		}

		// Token: 0x06001BC8 RID: 7112 RVA: 0x000E6C8D File Offset: 0x000E4E8D
		public string dwi()
		{
			return jh.fre(this.condition_id).lqv;
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06001BC9 RID: 7113 RVA: 0x000E6CDC File Offset: 0x000E4EDC
		public string nvs
		{
			get
			{
				return jh.fre(this.condition_id).lqt;
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06001BCA RID: 7114 RVA: 0x000E6CB6 File Offset: 0x000E4EB6
		public UnlockCondition.ez nvr
		{
			get
			{
				return (UnlockCondition.ez)Enum.Parse(typeof(UnlockCondition.ez), jh.fre(this.condition_id).lqs);
			}
		}

		// Token: 0x06001BCB RID: 7115 RVA: 0x000E6C9F File Offset: 0x000E4E9F
		public float bba()
		{
			return float.Parse(jh.fre(this.condition_id).lqu);
		}

		// Token: 0x06001BCC RID: 7116 RVA: 0x000E6C9F File Offset: 0x000E4E9F
		public float kqe()
		{
			return float.Parse(jh.fre(this.condition_id).lqu);
		}

		// Token: 0x06001BCD RID: 7117 RVA: 0x000E6C9F File Offset: 0x000E4E9F
		public float mvy()
		{
			return float.Parse(jh.fre(this.condition_id).lqu);
		}

		// Token: 0x06001BCE RID: 7118 RVA: 0x000E6C8D File Offset: 0x000E4E8D
		public string oqs()
		{
			return jh.fre(this.condition_id).lqv;
		}

		// Token: 0x06001BCF RID: 7119 RVA: 0x000E6CB6 File Offset: 0x000E4EB6
		public UnlockCondition.ez olc()
		{
			return (UnlockCondition.ez)Enum.Parse(typeof(UnlockCondition.ez), jh.fre(this.condition_id).lqs);
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06001BD0 RID: 7120 RVA: 0x000E6C8D File Offset: 0x000E4E8D
		public string nvu
		{
			get
			{
				return jh.fre(this.condition_id).lqv;
			}
		}

		// Token: 0x06001BD1 RID: 7121 RVA: 0x000E6C9F File Offset: 0x000E4E9F
		public float cln()
		{
			return float.Parse(jh.fre(this.condition_id).lqu);
		}

		// Token: 0x0400082F RID: 2095
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public string condition_id;

		// Token: 0x04000830 RID: 2096
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public float current_value;
	}

	// Token: 0x0200015D RID: 349
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	[Serializable]
	public class MonsterUnlockData
	{
		// Token: 0x06001BD2 RID: 7122 RVA: 0x000E6CF0 File Offset: 0x000E4EF0
		public bool itp()
		{
			foreach (UnlockCondition.Unit_Condition unit_Condition in this.conditions)
			{
				switch (unit_Condition.nvr)
				{
				case UnlockCondition.ez.Level:
					unit_Condition.current_value = (float)TownMng.kli.town_level;
					if ((float)TownMng.kli.town_level < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.Honor:
					unit_Condition.current_value = (float)TownMng.kli.nvn;
					if ((float)TownMng.kli.nvn < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.AccumulatedHonor:
					unit_Condition.current_value = (float)TownMng.kli.townData.AccumulatedHonorGet;
					if ((float)TownMng.kli.townData.AccumulatedHonorGet < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.Coin:
					unit_Condition.current_value = (float)TownMng.kli.nvo;
					if ((float)TownMng.kli.nvo < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.AccumulatedCoin:
					unit_Condition.current_value = (float)TownMng.kli.townData.AccumulatedCoinGet;
					if ((float)TownMng.kli.townData.AccumulatedCoinGet < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.Hot:
					unit_Condition.current_value = TownMng.kli.nvk;
					if (TownMng.kli.nvk < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.Time:
					unit_Condition.current_value = TownMng.kli.nvj;
					if (TownMng.kli.nvj < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.MonsterIdInTown:
				{
					int num = 0;
					using (List<GameObject>.Enumerator enumerator2 = TownMng.kli.monsters.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							if (enumerator2.Current.GetComponent<MonsterManager>().monsterID == unit_Condition.nvs)
							{
								num++;
							}
						}
					}
					unit_Condition.current_value = (float)num;
					if ((float)num < unit_Condition.nvt)
					{
						return false;
					}
					break;
				}
				case UnlockCondition.ez.MonstersInTown:
					unit_Condition.current_value = (float)TownMng.kli.czv();
					if ((float)TownMng.kli.czv() < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.Building:
					unit_Condition.current_value = (float)TownMng.kli.czn();
					if ((float)TownMng.kli.czn() < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.MonsterIdPurchaseCost:
					if (!TownMng.kli.townData.AccumulatedMonsterIdPurchaseCost.ContainsKey(unit_Condition.nvs))
					{
						TownMng.kli.townData.AccumulatedMonsterIdPurchaseCost[unit_Condition.nvs] = 0;
					}
					unit_Condition.current_value = (float)TownMng.kli.townData.AccumulatedMonsterIdPurchaseCost[unit_Condition.nvs];
					if ((float)TownMng.kli.townData.AccumulatedMonsterIdPurchaseCost[unit_Condition.nvs] < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.MonsterIdKilled:
					if (!TownMng.kli.townData.AccumulatedMonsterIdKilled.ContainsKey(unit_Condition.nvs))
					{
						TownMng.kli.townData.AccumulatedMonsterIdKilled[unit_Condition.nvs] = 0;
					}
					unit_Condition.current_value = (float)TownMng.kli.townData.AccumulatedMonsterIdKilled[unit_Condition.nvs];
					if ((float)TownMng.kli.townData.AccumulatedMonsterIdKilled[unit_Condition.nvs] < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.MonstersKilled:
					unit_Condition.current_value = (float)TownMng.kli.townData.AccumulatedMonsterKilled;
					if ((float)TownMng.kli.townData.AccumulatedMonsterKilled < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.BossKilled:
					unit_Condition.current_value = (float)TownMng.kli.townData.AccumulatedBossKilled;
					if ((float)TownMng.kli.townData.AccumulatedBossKilled < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.RiteCount:
					unit_Condition.current_value = (float)TownMng.kli.townData.AccumulatedRiteCount;
					if ((float)TownMng.kli.townData.AccumulatedRiteCount < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.DecorateCount:
					unit_Condition.current_value = (float)MenuDataManager.kfu.ckh();
					if ((float)MenuDataManager.kfu.ckh() < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.DefenseEggCount:
					unit_Condition.current_value = (float)TownMng.kli.townData.AccumulatedDefenseEggCount;
					if ((float)TownMng.kli.townData.AccumulatedDefenseEggCount < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.DecorateIdOwned:
					unit_Condition.current_value = (float)(MenuDataManager.kfu.ckg(int.Parse(unit_Condition.nvs)).is_unlock ? 1 : 0);
					if (unit_Condition.current_value == -5032f)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.HeroCountByLevel:
					unit_Condition.current_value = (float)TownMng.kli.dae(int.Parse(unit_Condition.nvs));
					if ((float)TownMng.kli.dae(int.Parse(unit_Condition.nvs)) < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.AccumulatedMagicUse:
					unit_Condition.current_value = (float)TownMng.kli.townData.AccumulatedMagicUse;
					if ((float)TownMng.kli.townData.AccumulatedMagicUse < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.UnlockedMonsterCount:
					unit_Condition.current_value = (float)TownMng.kli.czo();
					if ((float)TownMng.kli.czo() < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.UnlockedGenMonsterLevel:
					unit_Condition.current_value = (float)MenuDataManager.kfu.autoGenMonsterData.clc();
					if ((float)MenuDataManager.kfu.autoGenMonsterData.clc() < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.AccumulatedEvent:
					unit_Condition.current_value = (float)TownMng.kli.townData.AccumulatedEvent;
					if ((float)TownMng.kli.townData.AccumulatedEvent < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.CatchGoblin:
					unit_Condition.current_value = (float)TownMng.kli.townData.CatchGoblin;
					if ((float)TownMng.kli.townData.CatchGoblin < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.GoblinKilled:
					unit_Condition.current_value = (float)TownMng.kli.townData.GoblinKilled;
					if ((float)TownMng.kli.townData.GoblinKilled < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.BlessedHeroCount:
					unit_Condition.current_value = (float)TownMng.kli.townData.BlessedHeroCount;
					if ((float)TownMng.kli.townData.BlessedHeroCount < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.BlessRiteCount:
					unit_Condition.current_value = (float)TownMng.kli.townData.BlessRiteCount;
					if ((float)TownMng.kli.townData.BlessRiteCount < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.RedQualityCount:
					unit_Condition.current_value = (float)TownMng.kli.townData.RedQualityCount;
					if ((float)TownMng.kli.townData.RedQualityCount < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.OrangeQualityCount:
					unit_Condition.current_value = (float)(TownMng.kli.townData.OrangeQualityCount + TownMng.kli.townData.RedQualityCount);
					if ((float)(TownMng.kli.townData.OrangeQualityCount + TownMng.kli.townData.RedQualityCount) < unit_Condition.nvt)
					{
						return false;
					}
					break;
				}
			}
			return true;
		}

		// Token: 0x06001BD4 RID: 7124 RVA: 0x000E7514 File Offset: 0x000E5714
		public bool csz()
		{
			foreach (UnlockCondition.Unit_Condition unit_Condition in this.conditions)
			{
				switch (unit_Condition.nvr)
				{
				case UnlockCondition.ez.Level:
					unit_Condition.current_value = (float)TownMng.kli.town_level;
					if ((float)TownMng.kli.town_level < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.Honor:
					unit_Condition.current_value = (float)TownMng.kli.nvn;
					if ((float)TownMng.kli.nvn < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.AccumulatedHonor:
					unit_Condition.current_value = (float)TownMng.kli.townData.AccumulatedHonorGet;
					if ((float)TownMng.kli.townData.AccumulatedHonorGet < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.Coin:
					unit_Condition.current_value = (float)TownMng.kli.nvo;
					if ((float)TownMng.kli.nvo < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.AccumulatedCoin:
					unit_Condition.current_value = (float)TownMng.kli.townData.AccumulatedCoinGet;
					if ((float)TownMng.kli.townData.AccumulatedCoinGet < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.Hot:
					unit_Condition.current_value = TownMng.kli.nvk;
					if (TownMng.kli.nvk < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.Time:
					unit_Condition.current_value = TownMng.kli.nvj;
					if (TownMng.kli.nvj < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.MonsterIdInTown:
				{
					int num = 0;
					using (List<GameObject>.Enumerator enumerator2 = TownMng.kli.monsters.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							if (enumerator2.Current.GetComponent<MonsterManager>().monsterID == unit_Condition.nvs)
							{
								num++;
							}
						}
					}
					unit_Condition.current_value = (float)num;
					if ((float)num < unit_Condition.nvt)
					{
						return false;
					}
					break;
				}
				case UnlockCondition.ez.MonstersInTown:
					unit_Condition.current_value = (float)TownMng.kli.czv();
					if ((float)TownMng.kli.czv() < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.Building:
					unit_Condition.current_value = (float)TownMng.kli.czn();
					if ((float)TownMng.kli.czn() < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.MonsterIdPurchaseCost:
					if (!TownMng.kli.townData.AccumulatedMonsterIdPurchaseCost.ContainsKey(unit_Condition.nvs))
					{
						TownMng.kli.townData.AccumulatedMonsterIdPurchaseCost[unit_Condition.nvs] = 0;
					}
					unit_Condition.current_value = (float)TownMng.kli.townData.AccumulatedMonsterIdPurchaseCost[unit_Condition.nvs];
					if ((float)TownMng.kli.townData.AccumulatedMonsterIdPurchaseCost[unit_Condition.nvs] < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.MonsterIdKilled:
					if (!TownMng.kli.townData.AccumulatedMonsterIdKilled.ContainsKey(unit_Condition.nvs))
					{
						TownMng.kli.townData.AccumulatedMonsterIdKilled[unit_Condition.nvs] = 0;
					}
					unit_Condition.current_value = (float)TownMng.kli.townData.AccumulatedMonsterIdKilled[unit_Condition.nvs];
					if ((float)TownMng.kli.townData.AccumulatedMonsterIdKilled[unit_Condition.nvs] < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.MonstersKilled:
					unit_Condition.current_value = (float)TownMng.kli.townData.AccumulatedMonsterKilled;
					if ((float)TownMng.kli.townData.AccumulatedMonsterKilled < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.BossKilled:
					unit_Condition.current_value = (float)TownMng.kli.townData.AccumulatedBossKilled;
					if ((float)TownMng.kli.townData.AccumulatedBossKilled < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.RiteCount:
					unit_Condition.current_value = (float)TownMng.kli.townData.AccumulatedRiteCount;
					if ((float)TownMng.kli.townData.AccumulatedRiteCount < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.DecorateCount:
					unit_Condition.current_value = (float)MenuDataManager.kfu.ckh();
					if ((float)MenuDataManager.kfu.ckh() < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.DefenseEggCount:
					unit_Condition.current_value = (float)TownMng.kli.townData.AccumulatedDefenseEggCount;
					if ((float)TownMng.kli.townData.AccumulatedDefenseEggCount < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.DecorateIdOwned:
					unit_Condition.current_value = (float)(MenuDataManager.kfu.ckg(int.Parse(unit_Condition.nvs)).is_unlock ? 1 : 0);
					if (unit_Condition.current_value == -1346f)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.HeroCountByLevel:
					unit_Condition.current_value = (float)TownMng.kli.dae(int.Parse(unit_Condition.nvs));
					if ((float)TownMng.kli.dae(int.Parse(unit_Condition.nvs)) < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.AccumulatedMagicUse:
					unit_Condition.current_value = (float)TownMng.kli.townData.AccumulatedMagicUse;
					if ((float)TownMng.kli.townData.AccumulatedMagicUse < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.UnlockedMonsterCount:
					unit_Condition.current_value = (float)TownMng.kli.czo();
					if ((float)TownMng.kli.czo() < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.UnlockedGenMonsterLevel:
					unit_Condition.current_value = (float)MenuDataManager.kfu.autoGenMonsterData.clc();
					if ((float)MenuDataManager.kfu.autoGenMonsterData.clc() < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.AccumulatedEvent:
					unit_Condition.current_value = (float)TownMng.kli.townData.AccumulatedEvent;
					if ((float)TownMng.kli.townData.AccumulatedEvent < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.CatchGoblin:
					unit_Condition.current_value = (float)TownMng.kli.townData.CatchGoblin;
					if ((float)TownMng.kli.townData.CatchGoblin < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.GoblinKilled:
					unit_Condition.current_value = (float)TownMng.kli.townData.GoblinKilled;
					if ((float)TownMng.kli.townData.GoblinKilled < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.BlessedHeroCount:
					unit_Condition.current_value = (float)TownMng.kli.townData.BlessedHeroCount;
					if ((float)TownMng.kli.townData.BlessedHeroCount < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.BlessRiteCount:
					unit_Condition.current_value = (float)TownMng.kli.townData.BlessRiteCount;
					if ((float)TownMng.kli.townData.BlessRiteCount < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.RedQualityCount:
					unit_Condition.current_value = (float)TownMng.kli.townData.RedQualityCount;
					if ((float)TownMng.kli.townData.RedQualityCount < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.OrangeQualityCount:
					unit_Condition.current_value = (float)(TownMng.kli.townData.OrangeQualityCount + TownMng.kli.townData.RedQualityCount);
					if ((float)(TownMng.kli.townData.OrangeQualityCount + TownMng.kli.townData.RedQualityCount) < unit_Condition.nvt)
					{
						return false;
					}
					break;
				}
			}
			return true;
		}

		// Token: 0x06001BD5 RID: 7125 RVA: 0x000E7D24 File Offset: 0x000E5F24
		public bool dbz()
		{
			foreach (UnlockCondition.Unit_Condition unit_Condition in this.conditions)
			{
				switch (unit_Condition.nvr)
				{
				case UnlockCondition.ez.Level:
					unit_Condition.current_value = (float)TownMng.kli.town_level;
					if ((float)TownMng.kli.town_level < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.Honor:
					unit_Condition.current_value = (float)TownMng.kli.nvn;
					if ((float)TownMng.kli.nvn < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.AccumulatedHonor:
					unit_Condition.current_value = (float)TownMng.kli.townData.AccumulatedHonorGet;
					if ((float)TownMng.kli.townData.AccumulatedHonorGet < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.Coin:
					unit_Condition.current_value = (float)TownMng.kli.nvo;
					if ((float)TownMng.kli.nvo < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.AccumulatedCoin:
					unit_Condition.current_value = (float)TownMng.kli.townData.AccumulatedCoinGet;
					if ((float)TownMng.kli.townData.AccumulatedCoinGet < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.Hot:
					unit_Condition.current_value = TownMng.kli.nvk;
					if (TownMng.kli.nvk < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.Time:
					unit_Condition.current_value = TownMng.kli.nvj;
					if (TownMng.kli.nvj < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.MonsterIdInTown:
				{
					int num = 0;
					using (List<GameObject>.Enumerator enumerator2 = TownMng.kli.monsters.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							if (enumerator2.Current.GetComponent<MonsterManager>().monsterID == unit_Condition.nvs)
							{
								num++;
							}
						}
					}
					unit_Condition.current_value = (float)num;
					if ((float)num < unit_Condition.nvt)
					{
						return false;
					}
					break;
				}
				case UnlockCondition.ez.MonstersInTown:
					unit_Condition.current_value = (float)TownMng.kli.czv();
					if ((float)TownMng.kli.czv() < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.Building:
					unit_Condition.current_value = (float)TownMng.kli.czn();
					if ((float)TownMng.kli.czn() < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.MonsterIdPurchaseCost:
					if (!TownMng.kli.townData.AccumulatedMonsterIdPurchaseCost.ContainsKey(unit_Condition.nvs))
					{
						TownMng.kli.townData.AccumulatedMonsterIdPurchaseCost[unit_Condition.nvs] = 0;
					}
					unit_Condition.current_value = (float)TownMng.kli.townData.AccumulatedMonsterIdPurchaseCost[unit_Condition.nvs];
					if ((float)TownMng.kli.townData.AccumulatedMonsterIdPurchaseCost[unit_Condition.nvs] < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.MonsterIdKilled:
					if (!TownMng.kli.townData.AccumulatedMonsterIdKilled.ContainsKey(unit_Condition.nvs))
					{
						TownMng.kli.townData.AccumulatedMonsterIdKilled[unit_Condition.nvs] = 0;
					}
					unit_Condition.current_value = (float)TownMng.kli.townData.AccumulatedMonsterIdKilled[unit_Condition.nvs];
					if ((float)TownMng.kli.townData.AccumulatedMonsterIdKilled[unit_Condition.nvs] < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.MonstersKilled:
					unit_Condition.current_value = (float)TownMng.kli.townData.AccumulatedMonsterKilled;
					if ((float)TownMng.kli.townData.AccumulatedMonsterKilled < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.BossKilled:
					unit_Condition.current_value = (float)TownMng.kli.townData.AccumulatedBossKilled;
					if ((float)TownMng.kli.townData.AccumulatedBossKilled < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.RiteCount:
					unit_Condition.current_value = (float)TownMng.kli.townData.AccumulatedRiteCount;
					if ((float)TownMng.kli.townData.AccumulatedRiteCount < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.DecorateCount:
					unit_Condition.current_value = (float)MenuDataManager.kfu.ckh();
					if ((float)MenuDataManager.kfu.ckh() < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.DefenseEggCount:
					unit_Condition.current_value = (float)TownMng.kli.townData.AccumulatedDefenseEggCount;
					if ((float)TownMng.kli.townData.AccumulatedDefenseEggCount < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.DecorateIdOwned:
					unit_Condition.current_value = (float)(MenuDataManager.kfu.ckg(int.Parse(unit_Condition.nvs)).is_unlock ? 1 : 0);
					if (unit_Condition.current_value == 0f)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.HeroCountByLevel:
					unit_Condition.current_value = (float)TownMng.kli.dae(int.Parse(unit_Condition.nvs));
					if ((float)TownMng.kli.dae(int.Parse(unit_Condition.nvs)) < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.AccumulatedMagicUse:
					unit_Condition.current_value = (float)TownMng.kli.townData.AccumulatedMagicUse;
					if ((float)TownMng.kli.townData.AccumulatedMagicUse < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.UnlockedMonsterCount:
					unit_Condition.current_value = (float)TownMng.kli.czo();
					if ((float)TownMng.kli.czo() < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.UnlockedGenMonsterLevel:
					unit_Condition.current_value = (float)MenuDataManager.kfu.autoGenMonsterData.clc();
					if ((float)MenuDataManager.kfu.autoGenMonsterData.clc() < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.AccumulatedEvent:
					unit_Condition.current_value = (float)TownMng.kli.townData.AccumulatedEvent;
					if ((float)TownMng.kli.townData.AccumulatedEvent < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.CatchGoblin:
					unit_Condition.current_value = (float)TownMng.kli.townData.CatchGoblin;
					if ((float)TownMng.kli.townData.CatchGoblin < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.GoblinKilled:
					unit_Condition.current_value = (float)TownMng.kli.townData.GoblinKilled;
					if ((float)TownMng.kli.townData.GoblinKilled < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.BlessedHeroCount:
					unit_Condition.current_value = (float)TownMng.kli.townData.BlessedHeroCount;
					if ((float)TownMng.kli.townData.BlessedHeroCount < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.BlessRiteCount:
					unit_Condition.current_value = (float)TownMng.kli.townData.BlessRiteCount;
					if ((float)TownMng.kli.townData.BlessRiteCount < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.RedQualityCount:
					unit_Condition.current_value = (float)TownMng.kli.townData.RedQualityCount;
					if ((float)TownMng.kli.townData.RedQualityCount < unit_Condition.nvt)
					{
						return false;
					}
					break;
				case UnlockCondition.ez.OrangeQualityCount:
					unit_Condition.current_value = (float)(TownMng.kli.townData.OrangeQualityCount + TownMng.kli.townData.RedQualityCount);
					if ((float)(TownMng.kli.townData.OrangeQualityCount + TownMng.kli.townData.RedQualityCount) < unit_Condition.nvt)
					{
						return false;
					}
					break;
				}
			}
			return true;
		}

		// Token: 0x04000831 RID: 2097
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public string monster_id;

		// Token: 0x04000832 RID: 2098
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public List<UnlockCondition.Unit_Condition> conditions = new List<UnlockCondition.Unit_Condition>();
	}
}
