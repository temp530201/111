using System;
using System.Collections.Generic;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000183 RID: 387
[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[Serializable]
public class GameSaveData
{
	// Token: 0x06001F01 RID: 7937 RVA: 0x000FCB4C File Offset: 0x000FAD4C
	public GameSaveData()
	{
		this.version = Application.version;
		this.townSaveData = new TownSaveData();
		this.houses = new List<BuildingSaveData>();
		this.monsters = new List<MonsterSaveData>();
		this.tombs = new List<TombSaveData>();
		this.heroicSpirits = new List<HeroicSpiritSaveData>();
		this.monsterCanBeUnlockDict = new Dictionary<string, List<bool>>();
		this.saveTime = DateTime.Now.ToString(a.nop());
		this.altar = new AltarSaveData();
		this.settingData = new SettingData();
		this.codexDataDict = new Dictionary<int, CodexData>();
		this.genMonsterData = new GenMonsterData();
		this.pnDecorateData = new PnDecorateData();
		this.decorateDataList = new List<DecorateData>();
		this.monsterDropDict = new Dictionary<string, bool>();
		this.inventoryDataDict = new Dictionary<string, int>();
		this.bar_data = new DecorateBarData();
		this.activityEventData = new ActivityEventSaveData();
		this.heroPseudoRandomDataList = new List<HeroPseudoRandomData>();
	}

	// Token: 0x0400090A RID: 2314
	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is a special name.")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string version;

	// Token: 0x0400090B RID: 2315
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public double gameTime;

	// Token: 0x0400090C RID: 2316
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public TownSaveData townSaveData;

	// Token: 0x0400090D RID: 2317
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public AltarSaveData altar;

	// Token: 0x0400090E RID: 2318
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public List<BuildingSaveData> houses;

	// Token: 0x0400090F RID: 2319
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public List<HeroSaveData> heroes;

	// Token: 0x04000910 RID: 2320
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public List<EggSaveData> eggs;

	// Token: 0x04000911 RID: 2321
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public List<MonsterSaveData> monsters;

	// Token: 0x04000912 RID: 2322
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public List<TombSaveData> tombs;

	// Token: 0x04000913 RID: 2323
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public List<HeroicSpiritSaveData> heroicSpirits;

	// Token: 0x04000914 RID: 2324
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public Dictionary<string, List<bool>> monsterCanBeUnlockDict;

	// Token: 0x04000915 RID: 2325
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public List<UnlockCondition.MonsterUnlockData> monsterUnlockConditions;

	// Token: 0x04000916 RID: 2326
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public GenMonsterData genMonsterData;

	// Token: 0x04000917 RID: 2327
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public PnDecorateData pnDecorateData;

	// Token: 0x04000918 RID: 2328
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public AutoGenMonsterData autoGenMonsterData;

	// Token: 0x04000919 RID: 2329
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public List<DecorateData> decorateDataList;

	// Token: 0x0400091A RID: 2330
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public Dictionary<string, bool> monsterDropDict;

	// Token: 0x0400091B RID: 2331
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public Dictionary<int, CodexData> codexDataDict;

	// Token: 0x0400091C RID: 2332
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public List<Team> teams;

	// Token: 0x0400091D RID: 2333
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public List<FriendshipMng.FriendshipData> friends;

	// Token: 0x0400091E RID: 2334
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public List<ItemUnit> items;

	// Token: 0x0400091F RID: 2335
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public Dictionary<string, int> inventoryDataDict;

	// Token: 0x04000920 RID: 2336
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public DecorateBarData bar_data;

	// Token: 0x04000921 RID: 2337
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public SettingData settingData;

	// Token: 0x04000922 RID: 2338
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string saveTime;

	// Token: 0x04000923 RID: 2339
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public ActivityEventSaveData activityEventData;

	// Token: 0x04000924 RID: 2340
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public List<HeroPseudoRandomData> heroPseudoRandomDataList;

	// Token: 0x04000925 RID: 2341
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public SteamAchievementStatsData steamAchievementStats;
}
