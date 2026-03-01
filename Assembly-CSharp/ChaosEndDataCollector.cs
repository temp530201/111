using System;
using System.Collections.Generic;
using System.IO;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using Newtonsoft.Json;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000F1 RID: 241
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class ChaosEndDataCollector : MonoBehaviour
{
	// Token: 0x0600129B RID: 4763 RVA: 0x000A9DB8 File Offset: 0x000A7FB8
	private string jsd()
	{
		string text;
		try
		{
			double num = GameTime.kek / (double)GameTime.GameTimeScale / -4485.0;
			DateTime dateTime = new DateTime(40, 1, 1, 0, 0, 0);
			text = dateTime.AddHours(num).ToString(a.hvk());
		}
		catch (Exception ex)
		{
			Debug.LogError(a.hvl() + ex.Message);
			text = a.hvm();
		}
		return text;
	}

	// Token: 0x0600129C RID: 4764 RVA: 0x000A9E34 File Offset: 0x000A8034
	public void cfc(bool? a = null)
	{
		try
		{
			ChaosEndDataCollector.ChaosEndRecord chaosEndRecord = new ChaosEndDataCollector.ChaosEndRecord();
			chaosEndRecord.slotId = this.cfl();
			chaosEndRecord.hotLevel = TownMng.kli.nvm - 1;
			chaosEndRecord.totalCoins = (int)TownMng.kli.nvo;
			chaosEndRecord.summonCount = TownMng.kli.townData.AccumulatedSummonHeroCount;
			chaosEndRecord.sacrificeCount = TownMng.kli.townData.sacrifice_hero_count;
			chaosEndRecord.recordTime = DateTime.Now.ToString(a.hvn());
			chaosEndRecord.gameTime = this.cfd();
			chaosEndRecord.gameModeInfo = this.cfe(a);
			chaosEndRecord.currentHero = this.cff();
			chaosEndRecord.buildings = this.cfg();
			chaosEndRecord.decorates = this.cfh();
			chaosEndRecord.builtDecorates = this.cfi();
			this.cfj(chaosEndRecord);
			Debug.Log(string.Format(a.hvo(), chaosEndRecord.slotId));
		}
		catch (Exception ex)
		{
			Debug.LogError(a.hvp() + ex.Message + a.hvq() + ex.StackTrace);
		}
	}

	// Token: 0x0600129D RID: 4765 RVA: 0x000A9F58 File Offset: 0x000A8158
	private string dxy()
	{
		if (MainController.kfg != null && MainController.kfg.saveManager != null)
		{
			string user_id = MainController.kfg.saveManager.user_id;
			return Path.Combine(Application.persistentDataPath, user_id);
		}
		return Application.persistentDataPath;
	}

	// Token: 0x0600129E RID: 4766 RVA: 0x000A9FA8 File Offset: 0x000A81A8
	private ChaosEndDataCollector.HeroInfo cff()
	{
		ChaosEndDataCollector.HeroInfo heroInfo = new ChaosEndDataCollector.HeroInfo();
		if (TownMng.kli.heros != null && TownMng.kli.heros.Count > 0)
		{
			GameObject gameObject = TownMng.kli.heros[0];
			if (gameObject != null)
			{
				HeroManager component = gameObject.GetComponent<HeroManager>();
				if (component != null && component.heroUnit != null)
				{
					heroInfo.id = component.heroUnit.id;
					heroInfo.name = MainController.kfg.i18N_Controller.dhe(component.heroUnit.heroName, null);
					heroInfo.level = component.heroUnit.level;
					heroInfo.quality = component.heroUnit.quality;
					return heroInfo;
				}
			}
		}
		heroInfo.id = a.hvr();
		heroInfo.name = a.hvs();
		heroInfo.level = 0;
		heroInfo.quality = a.hvt();
		return heroInfo;
	}

	// Token: 0x0600129F RID: 4767 RVA: 0x000AA090 File Offset: 0x000A8290
	private List<ChaosEndDataCollector.BuildingInfo> cfg()
	{
		List<ChaosEndDataCollector.BuildingInfo> list = new List<ChaosEndDataCollector.BuildingInfo>();
		if (TownMng.kli.buildings != null)
		{
			foreach (GameObject gameObject in TownMng.kli.buildings)
			{
				if (gameObject != null)
				{
					BuildingController component = gameObject.GetComponent<BuildingController>();
					if (component != null && component.buildingUnit != null)
					{
						ChaosEndDataCollector.BuildingInfo buildingInfo = new ChaosEndDataCollector.BuildingInfo();
						buildingInfo.id = component.buildingUnit.id;
						ja ja = jb.fpc(buildingInfo.id.ToString());
						if (ja != null)
						{
							buildingInfo.name = ja.lpq;
						}
						else
						{
							buildingInfo.name = a.hvu();
						}
						buildingInfo.level = component.buildingUnit.level;
						list.Add(buildingInfo);
					}
				}
			}
		}
		return list;
	}

	// Token: 0x060012A0 RID: 4768 RVA: 0x000AA188 File Offset: 0x000A8388
	private List<ChaosEndDataCollector.DecorateInfo> cfh()
	{
		List<ChaosEndDataCollector.DecorateInfo> list = new List<ChaosEndDataCollector.DecorateInfo>();
		if (MenuDataManager.kfu != null && MenuDataManager.kfu.decorateDataList != null)
		{
			foreach (DecorateData decorateData in MenuDataManager.kfu.decorateDataList)
			{
				if (decorateData != null && decorateData.is_created)
				{
					list.Add(new ChaosEndDataCollector.DecorateInfo
					{
						id = decorateData.id,
						name = MainController.kfg.i18N_Controller.dhe(decorateData.nuf, null),
						level = decorateData.lv
					});
				}
			}
		}
		return list;
	}

	// Token: 0x060012A1 RID: 4769 RVA: 0x000AA24C File Offset: 0x000A844C
	private List<ChaosEndDataCollector.BuildingInfo> hlc()
	{
		List<ChaosEndDataCollector.BuildingInfo> list = new List<ChaosEndDataCollector.BuildingInfo>();
		if (TownMng.kli.buildings != null)
		{
			foreach (GameObject gameObject in TownMng.kli.buildings)
			{
				if (gameObject != null)
				{
					BuildingController component = gameObject.GetComponent<BuildingController>();
					if (component != null && component.buildingUnit != null)
					{
						ChaosEndDataCollector.BuildingInfo buildingInfo = new ChaosEndDataCollector.BuildingInfo();
						buildingInfo.id = component.buildingUnit.id;
						ja ja = jb.fpc(buildingInfo.id.ToString());
						if (ja != null)
						{
							buildingInfo.name = ja.lpq;
						}
						else
						{
							buildingInfo.name = a.hvv();
						}
						buildingInfo.level = component.buildingUnit.level;
						list.Add(buildingInfo);
					}
				}
			}
		}
		return list;
	}

	// Token: 0x060012A2 RID: 4770 RVA: 0x000AA344 File Offset: 0x000A8544
	private List<ChaosEndDataCollector.DecorateInfo> hvf()
	{
		List<ChaosEndDataCollector.DecorateInfo> list = new List<ChaosEndDataCollector.DecorateInfo>();
		if (MenuDataManager.kfu != null && MenuDataManager.kfu.decorateDataList != null)
		{
			foreach (DecorateData decorateData in MenuDataManager.kfu.decorateDataList)
			{
				if (decorateData != null && decorateData.is_build)
				{
					list.Add(new ChaosEndDataCollector.DecorateInfo
					{
						id = decorateData.id,
						name = MainController.kfg.i18N_Controller.dhe(decorateData.nuf, null),
						level = decorateData.lv
					});
				}
			}
		}
		return list;
	}

	// Token: 0x060012A3 RID: 4771 RVA: 0x000AA408 File Offset: 0x000A8608
	private ChaosEndDataCollector.HeroInfo esb()
	{
		ChaosEndDataCollector.HeroInfo heroInfo = new ChaosEndDataCollector.HeroInfo();
		if (TownMng.kli.heros != null && TownMng.kli.heros.Count > 0)
		{
			GameObject gameObject = TownMng.kli.heros[0];
			if (gameObject != null)
			{
				HeroManager component = gameObject.GetComponent<HeroManager>();
				if (component != null && component.heroUnit != null)
				{
					heroInfo.id = component.heroUnit.id;
					heroInfo.name = MainController.kfg.i18N_Controller.dhe(component.heroUnit.heroName, null);
					heroInfo.level = component.heroUnit.level;
					heroInfo.quality = component.heroUnit.quality;
					return heroInfo;
				}
			}
		}
		heroInfo.id = a.hvw();
		heroInfo.name = a.hvx();
		heroInfo.level = 0;
		heroInfo.quality = a.hvy();
		return heroInfo;
	}

	// Token: 0x060012A4 RID: 4772 RVA: 0x000AA4F0 File Offset: 0x000A86F0
	private string cfk()
	{
		if (MainController.kfg != null && MainController.kfg.saveManager != null)
		{
			string user_id = MainController.kfg.saveManager.user_id;
			return Path.Combine(Application.persistentDataPath, user_id);
		}
		return Application.persistentDataPath;
	}

	// Token: 0x060012A5 RID: 4773 RVA: 0x000AA540 File Offset: 0x000A8740
	private List<ChaosEndDataCollector.DecorateInfo> ntu()
	{
		List<ChaosEndDataCollector.DecorateInfo> list = new List<ChaosEndDataCollector.DecorateInfo>();
		if (MenuDataManager.kfu != null && MenuDataManager.kfu.decorateDataList != null)
		{
			foreach (DecorateData decorateData in MenuDataManager.kfu.decorateDataList)
			{
				if (decorateData != null && decorateData.is_build)
				{
					list.Add(new ChaosEndDataCollector.DecorateInfo
					{
						id = decorateData.id,
						name = MainController.kfg.i18N_Controller.dhe(decorateData.nuf, null),
						level = decorateData.lv
					});
				}
			}
		}
		return list;
	}

	// Token: 0x060012A6 RID: 4774 RVA: 0x000AA604 File Offset: 0x000A8804
	private string okk()
	{
		if (MainController.kfg != null && MainController.kfg.saveManager != null)
		{
			string user_id = MainController.kfg.saveManager.user_id;
			return Path.Combine(Application.persistentDataPath, user_id);
		}
		return Application.persistentDataPath;
	}

	// Token: 0x060012A8 RID: 4776 RVA: 0x000AA654 File Offset: 0x000A8854
	private List<ChaosEndDataCollector.DecorateInfo> cfi()
	{
		List<ChaosEndDataCollector.DecorateInfo> list = new List<ChaosEndDataCollector.DecorateInfo>();
		if (MenuDataManager.kfu != null && MenuDataManager.kfu.decorateDataList != null)
		{
			foreach (DecorateData decorateData in MenuDataManager.kfu.decorateDataList)
			{
				if (decorateData != null && decorateData.is_build)
				{
					list.Add(new ChaosEndDataCollector.DecorateInfo
					{
						id = decorateData.id,
						name = MainController.kfg.i18N_Controller.dhe(decorateData.nuf, null),
						level = decorateData.lv
					});
				}
			}
		}
		return list;
	}

	// Token: 0x060012A9 RID: 4777 RVA: 0x000AA718 File Offset: 0x000A8918
	private ChaosEndDataCollector.GameModeInfo cfe(bool? a)
	{
		ChaosEndDataCollector.GameModeInfo gameModeInfo = new ChaosEndDataCollector.GameModeInfo();
		gameModeInfo.mode = TownMng.kli.game_mode.ToString();
		if (a != null)
		{
			gameModeInfo.result = (a.Value ? a.hwa() : a.hvz());
		}
		else if (TownMng.kli.game_mode == ep.Normal)
		{
			gameModeInfo.result = a.hvr();
		}
		else if (TownMng.kli.boss_time_remain > 0f)
		{
			gameModeInfo.result = a.hwa();
		}
		else
		{
			gameModeInfo.result = a.hvz();
		}
		gameModeInfo.bossTimeRemain = TownMng.kli.boss_time_remain;
		return gameModeInfo;
	}

	// Token: 0x060012AA RID: 4778 RVA: 0x000AA7BF File Offset: 0x000A89BF
	private int cfl()
	{
		if (MainController.kfg != null && MainController.kfg.saveManager != null)
		{
			return MainController.kfg.saveManager.currentSlot;
		}
		Debug.LogWarning(a.hwb());
		return 0;
	}

	// Token: 0x060012AB RID: 4779 RVA: 0x000AA7FC File Offset: 0x000A89FC
	private ChaosEndDataCollector.HeroInfo cmr()
	{
		ChaosEndDataCollector.HeroInfo heroInfo = new ChaosEndDataCollector.HeroInfo();
		if (TownMng.kli.heros != null && TownMng.kli.heros.Count > 0)
		{
			GameObject gameObject = TownMng.kli.heros[0];
			if (gameObject != null)
			{
				HeroManager component = gameObject.GetComponent<HeroManager>();
				if (component != null && component.heroUnit != null)
				{
					heroInfo.id = component.heroUnit.id;
					heroInfo.name = MainController.kfg.i18N_Controller.dhe(component.heroUnit.heroName, null);
					heroInfo.level = component.heroUnit.level;
					heroInfo.quality = component.heroUnit.quality;
					return heroInfo;
				}
			}
		}
		heroInfo.id = a.hwc();
		heroInfo.name = a.hwd();
		heroInfo.level = 0;
		heroInfo.quality = a.hwe();
		return heroInfo;
	}

	// Token: 0x060012AC RID: 4780 RVA: 0x000AA8E4 File Offset: 0x000A8AE4
	private ChaosEndDataCollector.HeroInfo gbc()
	{
		ChaosEndDataCollector.HeroInfo heroInfo = new ChaosEndDataCollector.HeroInfo();
		if (TownMng.kli.heros != null && TownMng.kli.heros.Count > 0)
		{
			GameObject gameObject = TownMng.kli.heros[0];
			if (gameObject != null)
			{
				HeroManager component = gameObject.GetComponent<HeroManager>();
				if (component != null && component.heroUnit != null)
				{
					heroInfo.id = component.heroUnit.id;
					heroInfo.name = MainController.kfg.i18N_Controller.dhe(component.heroUnit.heroName, null);
					heroInfo.level = component.heroUnit.level;
					heroInfo.quality = component.heroUnit.quality;
					return heroInfo;
				}
			}
		}
		heroInfo.id = a.hwf();
		heroInfo.name = a.hwg();
		heroInfo.level = 0;
		heroInfo.quality = a.hwh();
		return heroInfo;
	}

	// Token: 0x060012AD RID: 4781 RVA: 0x000AA9CC File Offset: 0x000A8BCC
	private string jlj()
	{
		string text;
		try
		{
			double num = GameTime.kek / (double)GameTime.GameTimeScale / 8300.0;
			DateTime dateTime = new DateTime(13, 1, 1, 0, 0, 0);
			text = dateTime.AddHours(num).ToString(a.hwi());
		}
		catch (Exception ex)
		{
			Debug.LogError(a.hwj() + ex.Message);
			text = a.hwk();
		}
		return text;
	}

	// Token: 0x060012AE RID: 4782 RVA: 0x000AAA48 File Offset: 0x000A8C48
	private void cfj(ChaosEndDataCollector.ChaosEndRecord a)
	{
		try
		{
			string text = this.cfk();
			string text2 = string.Format(a.hwl(), a.hwm(), a.slotId);
			string text3 = Path.Combine(text, text2);
			ChaosEndDataCollector.DataCollectionContainer dataCollectionContainer;
			if (File.Exists(text3))
			{
				dataCollectionContainer = JsonConvert.DeserializeObject<ChaosEndDataCollector.DataCollectionContainer>(File.ReadAllText(text3));
				if (dataCollectionContainer == null)
				{
					dataCollectionContainer = new ChaosEndDataCollector.DataCollectionContainer();
				}
			}
			else
			{
				dataCollectionContainer = new ChaosEndDataCollector.DataCollectionContainer();
			}
			dataCollectionContainer.records.Add(a);
			string text4 = JsonConvert.SerializeObject(dataCollectionContainer, Formatting.Indented);
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			File.WriteAllText(text3, text4);
			Debug.Log(a.hwn() + text3);
		}
		catch (Exception ex)
		{
			Debug.LogError(a.hwo() + ex.Message + a.hvq() + ex.StackTrace);
		}
	}

	// Token: 0x060012AF RID: 4783 RVA: 0x000AAB18 File Offset: 0x000A8D18
	private string dxn()
	{
		string text;
		try
		{
			double num = GameTime.kek / (double)GameTime.GameTimeScale / 361.0;
			DateTime dateTime = new DateTime(-71, 1, 1, 0, 0, 0);
			text = dateTime.AddHours(num).ToString(a.hwp());
		}
		catch (Exception ex)
		{
			Debug.LogError(a.hwq() + ex.Message);
			text = a.hwr();
		}
		return text;
	}

	// Token: 0x060012B0 RID: 4784 RVA: 0x000AAB94 File Offset: 0x000A8D94
	private string emr()
	{
		string text;
		try
		{
			double num = GameTime.kek / (double)GameTime.GameTimeScale / 601.0;
			DateTime dateTime = new DateTime(32, 1, 1, 0, 0, 0);
			text = dateTime.AddHours(num).ToString(a.hws());
		}
		catch (Exception ex)
		{
			Debug.LogError(a.hwt() + ex.Message);
			text = a.hwu();
		}
		return text;
	}

	// Token: 0x060012B1 RID: 4785 RVA: 0x000AAC10 File Offset: 0x000A8E10
	private string cfd()
	{
		string text;
		try
		{
			double num = GameTime.kek / (double)GameTime.GameTimeScale / 3600.0;
			DateTime dateTime = new DateTime(2000, 1, 1, 0, 0, 0);
			text = dateTime.AddHours(num).ToString(a.hwv());
		}
		catch (Exception ex)
		{
			Debug.LogError(a.hww() + ex.Message);
			text = a.hvt();
		}
		return text;
	}

	// Token: 0x060012B2 RID: 4786 RVA: 0x000AAC90 File Offset: 0x000A8E90
	private void fs(ChaosEndDataCollector.ChaosEndRecord a)
	{
		try
		{
			string text = this.cfk();
			string text2 = string.Format(a.hwx(), a.hwy(), a.slotId);
			string text3 = Path.Combine(text, text2);
			ChaosEndDataCollector.DataCollectionContainer dataCollectionContainer;
			if (File.Exists(text3))
			{
				dataCollectionContainer = JsonConvert.DeserializeObject<ChaosEndDataCollector.DataCollectionContainer>(File.ReadAllText(text3));
				if (dataCollectionContainer == null)
				{
					dataCollectionContainer = new ChaosEndDataCollector.DataCollectionContainer();
				}
			}
			else
			{
				dataCollectionContainer = new ChaosEndDataCollector.DataCollectionContainer();
			}
			dataCollectionContainer.records.Add(a);
			string text4 = JsonConvert.SerializeObject(dataCollectionContainer, Formatting.Indented);
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			File.WriteAllText(text3, text4);
			Debug.Log(a.hwz() + text3);
		}
		catch (Exception ex)
		{
			Debug.LogError(a.hxa() + ex.Message + a.hxb() + ex.StackTrace);
		}
	}

	// Token: 0x060012B3 RID: 4787 RVA: 0x000AAD60 File Offset: 0x000A8F60
	private void efn(ChaosEndDataCollector.ChaosEndRecord a)
	{
		try
		{
			string text = this.cfk();
			string text2 = string.Format(a.hxc(), a.hxd(), a.slotId);
			string text3 = Path.Combine(text, text2);
			ChaosEndDataCollector.DataCollectionContainer dataCollectionContainer;
			if (File.Exists(text3))
			{
				dataCollectionContainer = JsonConvert.DeserializeObject<ChaosEndDataCollector.DataCollectionContainer>(File.ReadAllText(text3));
				if (dataCollectionContainer == null)
				{
					dataCollectionContainer = new ChaosEndDataCollector.DataCollectionContainer();
				}
			}
			else
			{
				dataCollectionContainer = new ChaosEndDataCollector.DataCollectionContainer();
			}
			dataCollectionContainer.records.Add(a);
			string text4 = JsonConvert.SerializeObject(dataCollectionContainer, Formatting.Indented);
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			File.WriteAllText(text3, text4);
			Debug.Log(a.hxe() + text3);
		}
		catch (Exception ex)
		{
			Debug.LogError(a.hxf() + ex.Message + a.hxg() + ex.StackTrace);
		}
	}

	// Token: 0x060012B4 RID: 4788 RVA: 0x000AAE30 File Offset: 0x000A9030
	private void fc(ChaosEndDataCollector.ChaosEndRecord a)
	{
		try
		{
			string text = this.cfk();
			string text2 = string.Format(a.hxh(), a.hxi(), a.slotId);
			string text3 = Path.Combine(text, text2);
			ChaosEndDataCollector.DataCollectionContainer dataCollectionContainer;
			if (File.Exists(text3))
			{
				dataCollectionContainer = JsonConvert.DeserializeObject<ChaosEndDataCollector.DataCollectionContainer>(File.ReadAllText(text3));
				if (dataCollectionContainer == null)
				{
					dataCollectionContainer = new ChaosEndDataCollector.DataCollectionContainer();
				}
			}
			else
			{
				dataCollectionContainer = new ChaosEndDataCollector.DataCollectionContainer();
			}
			dataCollectionContainer.records.Add(a);
			string text4 = JsonConvert.SerializeObject(dataCollectionContainer, Formatting.Indented);
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			File.WriteAllText(text3, text4);
			Debug.Log(a.hxj() + text3);
		}
		catch (Exception ex)
		{
			Debug.LogError(a.hxk() + ex.Message + a.hxl() + ex.StackTrace);
		}
	}

	// Token: 0x060012B5 RID: 4789 RVA: 0x000AAF00 File Offset: 0x000A9100
	private List<ChaosEndDataCollector.DecorateInfo> dea()
	{
		List<ChaosEndDataCollector.DecorateInfo> list = new List<ChaosEndDataCollector.DecorateInfo>();
		if (MenuDataManager.kfu != null && MenuDataManager.kfu.decorateDataList != null)
		{
			foreach (DecorateData decorateData in MenuDataManager.kfu.decorateDataList)
			{
				if (decorateData != null && decorateData.is_created)
				{
					list.Add(new ChaosEndDataCollector.DecorateInfo
					{
						id = decorateData.id,
						name = MainController.kfg.i18N_Controller.dhe(decorateData.nuf, null),
						level = decorateData.lv
					});
				}
			}
		}
		return list;
	}

	// Token: 0x060012B6 RID: 4790 RVA: 0x000AAFC4 File Offset: 0x000A91C4
	private ChaosEndDataCollector.GameModeInfo nth(bool? a)
	{
		ChaosEndDataCollector.GameModeInfo gameModeInfo = new ChaosEndDataCollector.GameModeInfo();
		gameModeInfo.mode = TownMng.kli.game_mode.ToString();
		if (a != null)
		{
			gameModeInfo.result = (a.Value ? a.hxn() : a.hxm());
		}
		else if (TownMng.kli.game_mode == ep.Normal)
		{
			gameModeInfo.result = a.hxo();
		}
		else if (TownMng.kli.boss_time_remain > 346f)
		{
			gameModeInfo.result = a.hxp();
		}
		else
		{
			gameModeInfo.result = a.hxq();
		}
		gameModeInfo.bossTimeRemain = TownMng.kli.boss_time_remain;
		return gameModeInfo;
	}

	// Token: 0x04000565 RID: 1381
	private const string kdw = "DataCollection_Slot";

	// Token: 0x020000F2 RID: 242
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	[Serializable]
	public class ChaosEndRecord
	{
		// Token: 0x04000566 RID: 1382
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public int slotId;

		// Token: 0x04000567 RID: 1383
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public int hotLevel;

		// Token: 0x04000568 RID: 1384
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public string recordTime;

		// Token: 0x04000569 RID: 1385
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public string gameTime;

		// Token: 0x0400056A RID: 1386
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public ChaosEndDataCollector.GameModeInfo gameModeInfo;

		// Token: 0x0400056B RID: 1387
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public int totalCoins;

		// Token: 0x0400056C RID: 1388
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public ChaosEndDataCollector.HeroInfo currentHero;

		// Token: 0x0400056D RID: 1389
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public int summonCount;

		// Token: 0x0400056E RID: 1390
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public int sacrificeCount;

		// Token: 0x0400056F RID: 1391
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public List<ChaosEndDataCollector.BuildingInfo> buildings;

		// Token: 0x04000570 RID: 1392
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public List<ChaosEndDataCollector.DecorateInfo> decorates;

		// Token: 0x04000571 RID: 1393
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public List<ChaosEndDataCollector.DecorateInfo> builtDecorates;
	}

	// Token: 0x020000F3 RID: 243
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	[Serializable]
	public class GameModeInfo
	{
		// Token: 0x04000572 RID: 1394
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public string mode;

		// Token: 0x04000573 RID: 1395
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public string result;

		// Token: 0x04000574 RID: 1396
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public float bossTimeRemain;
	}

	// Token: 0x020000F4 RID: 244
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	[Serializable]
	public class HeroInfo
	{
		// Token: 0x04000575 RID: 1397
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public string id;

		// Token: 0x04000576 RID: 1398
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public string name;

		// Token: 0x04000577 RID: 1399
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public int level;

		// Token: 0x04000578 RID: 1400
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public string quality;
	}

	// Token: 0x020000F5 RID: 245
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	[Serializable]
	public class BuildingInfo
	{
		// Token: 0x04000579 RID: 1401
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public int id;

		// Token: 0x0400057A RID: 1402
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public string name;

		// Token: 0x0400057B RID: 1403
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public int level;
	}

	// Token: 0x020000F6 RID: 246
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	[Serializable]
	public class DecorateInfo
	{
		// Token: 0x0400057C RID: 1404
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public int id;

		// Token: 0x0400057D RID: 1405
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public string name;

		// Token: 0x0400057E RID: 1406
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public int level;
	}

	// Token: 0x020000F7 RID: 247
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	[Serializable]
	public class DataCollectionContainer
	{
		// Token: 0x0400057F RID: 1407
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public List<ChaosEndDataCollector.ChaosEndRecord> records = new List<ChaosEndDataCollector.ChaosEndRecord>();
	}
}
