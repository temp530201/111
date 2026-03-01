using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;

// Token: 0x02000248 RID: 584
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class PnStats : MonoBehaviour
{
	// Token: 0x06003116 RID: 12566 RVA: 0x00180514 File Offset: 0x0017E714
	public void hna()
	{
		this.fbd();
	}

	// Token: 0x06003117 RID: 12567 RVA: 0x00117E98 File Offset: 0x00116098
	[NotObfuscatedCause("Because the method might be a gui method.")]
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void ClosePanel()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06003119 RID: 12569 RVA: 0x0018051C File Offset: 0x0017E71C
	public void cop()
	{
		this.text_coin_per_min.text = ZZTool.dxs(TownMng.kli.townData.coin_per_min.ToString(), a.wnc());
		this.text_coin_gain_count.text = ZZTool.dxs(TownMng.kli.townData.AccumulatedCoinGet.ToString(), a.wnd());
		this.text_honor_gain_count.text = ZZTool.dxs(TownMng.kli.townData.AccumulatedHonorGet.ToString(), a.wne());
		this.text_summon_hero_count.text = TownMng.kli.townData.AccumulatedSummonHeroCount.ToString();
		this.text_hero_gain_count.text = TownMng.kli.townData.hero_gain_count.ToString();
		this.text_gold_hero_gain_count.text = TownMng.kli.townData.gold_hero_gain_count.ToString();
		this.text_ur_hero_gain_count.text = TownMng.kli.townData.ur_hero_gain_count.ToString();
		this.text_lr_hero_gain_count.text = TownMng.kli.townData.lr_hero_gain_count.ToString();
		this.text_sacrifice_hero_count.text = TownMng.kli.townData.sacrifice_hero_count.ToString();
		this.text_hero_dead_count.text = TownMng.kli.townData.hero_dead_count.ToString();
		this.text_egg_hatch_count.text = TownMng.kli.townData.egg_hatch_count.ToString();
		this.text_bury_hero_count.text = TownMng.kli.townData.bury_hero_count.ToString();
		this.text_house.text = TownMng.kli.buildings.Count.ToString();
		this.text_decor.text = MenuDataManager.kfu.ckh().ToString();
		this.text_monsterkilled.text = TownMng.kli.townData.AccumulatedMonsterKilled.ToString();
		this.text_boss_summon.text = TownMng.kli.townData.AccumulatedBossSummoned.ToString();
		this.game_time.text = (GameTime.kek / (double)GameTime.GameTimeScale / -2610.0 / -5973.0).ToString(a.wnf()) + a.wng();
	}

	// Token: 0x0600311A RID: 12570 RVA: 0x0018077A File Offset: 0x0017E97A
	public void kxv()
	{
		if (Time.frameCount % 45 == 0)
		{
			this.fbd();
		}
	}

	// Token: 0x0600311B RID: 12571 RVA: 0x0018078C File Offset: 0x0017E98C
	public void ecc()
	{
		base.gameObject.SetActive(true);
		this.fbd();
	}

	// Token: 0x0600311C RID: 12572 RVA: 0x00180514 File Offset: 0x0017E714
	public void kfc()
	{
		this.fbd();
	}

	// Token: 0x0600311D RID: 12573 RVA: 0x0018078C File Offset: 0x0017E98C
	public void fbc()
	{
		base.gameObject.SetActive(true);
		this.fbd();
	}

	// Token: 0x0600311E RID: 12574 RVA: 0x00117E98 File Offset: 0x00116098
	public void hdl()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x0600311F RID: 12575 RVA: 0x001807A0 File Offset: 0x0017E9A0
	public void kuy()
	{
		if (Time.frameCount % -9 == 0)
		{
			this.fbd();
		}
	}

	// Token: 0x06003120 RID: 12576 RVA: 0x0018078C File Offset: 0x0017E98C
	public void fgc()
	{
		base.gameObject.SetActive(true);
		this.fbd();
	}

	// Token: 0x06003121 RID: 12577 RVA: 0x0018078C File Offset: 0x0017E98C
	public void imv()
	{
		base.gameObject.SetActive(true);
		this.fbd();
	}

	// Token: 0x06003122 RID: 12578 RVA: 0x00180514 File Offset: 0x0017E714
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void init()
	{
		this.fbd();
	}

	// Token: 0x06003123 RID: 12579 RVA: 0x001807B2 File Offset: 0x0017E9B2
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void Update()
	{
		if (Time.frameCount % 60 == 0)
		{
			this.fbd();
		}
	}

	// Token: 0x06003124 RID: 12580 RVA: 0x001807C4 File Offset: 0x0017E9C4
	public void jvb()
	{
		this.text_coin_per_min.text = ZZTool.dxs(TownMng.kli.townData.coin_per_min.ToString(), a.wnh());
		this.text_coin_gain_count.text = ZZTool.dxs(TownMng.kli.townData.AccumulatedCoinGet.ToString(), a.wni());
		this.text_honor_gain_count.text = ZZTool.dxs(TownMng.kli.townData.AccumulatedHonorGet.ToString(), a.wnj());
		this.text_summon_hero_count.text = TownMng.kli.townData.AccumulatedSummonHeroCount.ToString();
		this.text_hero_gain_count.text = TownMng.kli.townData.hero_gain_count.ToString();
		this.text_gold_hero_gain_count.text = TownMng.kli.townData.gold_hero_gain_count.ToString();
		this.text_ur_hero_gain_count.text = TownMng.kli.townData.ur_hero_gain_count.ToString();
		this.text_lr_hero_gain_count.text = TownMng.kli.townData.lr_hero_gain_count.ToString();
		this.text_sacrifice_hero_count.text = TownMng.kli.townData.sacrifice_hero_count.ToString();
		this.text_hero_dead_count.text = TownMng.kli.townData.hero_dead_count.ToString();
		this.text_egg_hatch_count.text = TownMng.kli.townData.egg_hatch_count.ToString();
		this.text_bury_hero_count.text = TownMng.kli.townData.bury_hero_count.ToString();
		this.text_house.text = TownMng.kli.buildings.Count.ToString();
		this.text_decor.text = MenuDataManager.kfu.ckh().ToString();
		this.text_monsterkilled.text = TownMng.kli.townData.AccumulatedMonsterKilled.ToString();
		this.text_boss_summon.text = TownMng.kli.townData.AccumulatedBossSummoned.ToString();
		this.game_time.text = (GameTime.kek / (double)GameTime.GameTimeScale / 3651.0 / 1749.0).ToString(a.wnk()) + a.wnl();
	}

	// Token: 0x06003125 RID: 12581 RVA: 0x00180A24 File Offset: 0x0017EC24
	public void fbd()
	{
		this.text_coin_per_min.text = ZZTool.dxs(TownMng.kli.townData.coin_per_min.ToString(), a.sld());
		this.text_coin_gain_count.text = ZZTool.dxs(TownMng.kli.townData.AccumulatedCoinGet.ToString(), a.sld());
		this.text_honor_gain_count.text = ZZTool.dxs(TownMng.kli.townData.AccumulatedHonorGet.ToString(), a.sld());
		this.text_summon_hero_count.text = TownMng.kli.townData.AccumulatedSummonHeroCount.ToString();
		this.text_hero_gain_count.text = TownMng.kli.townData.hero_gain_count.ToString();
		this.text_gold_hero_gain_count.text = TownMng.kli.townData.gold_hero_gain_count.ToString();
		this.text_ur_hero_gain_count.text = TownMng.kli.townData.ur_hero_gain_count.ToString();
		this.text_lr_hero_gain_count.text = TownMng.kli.townData.lr_hero_gain_count.ToString();
		this.text_sacrifice_hero_count.text = TownMng.kli.townData.sacrifice_hero_count.ToString();
		this.text_hero_dead_count.text = TownMng.kli.townData.hero_dead_count.ToString();
		this.text_egg_hatch_count.text = TownMng.kli.townData.egg_hatch_count.ToString();
		this.text_bury_hero_count.text = TownMng.kli.townData.bury_hero_count.ToString();
		this.text_house.text = TownMng.kli.buildings.Count.ToString();
		this.text_decor.text = MenuDataManager.kfu.ckh().ToString();
		this.text_monsterkilled.text = TownMng.kli.townData.AccumulatedMonsterKilled.ToString();
		this.text_boss_summon.text = TownMng.kli.townData.AccumulatedBossSummoned.ToString();
		this.game_time.text = (GameTime.kek / (double)GameTime.GameTimeScale / 60.0 / 60.0).ToString(a.mc()) + a.uce();
	}

	// Token: 0x06003126 RID: 12582 RVA: 0x00180C82 File Offset: 0x0017EE82
	public void yy()
	{
		if (Time.frameCount % -21 == 0)
		{
			this.fbd();
		}
	}

	// Token: 0x06003127 RID: 12583 RVA: 0x00180C82 File Offset: 0x0017EE82
	public void isc()
	{
		if (Time.frameCount % -21 == 0)
		{
			this.fbd();
		}
	}

	// Token: 0x06003128 RID: 12584 RVA: 0x00117E98 File Offset: 0x00116098
	public void kce()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06003129 RID: 12585 RVA: 0x00180514 File Offset: 0x0017E714
	public void irz()
	{
		this.fbd();
	}

	// Token: 0x04000E1C RID: 3612
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI text_coin_per_min;

	// Token: 0x04000E1D RID: 3613
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI text_coin_gain_count;

	// Token: 0x04000E1E RID: 3614
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI text_honor_gain_count;

	// Token: 0x04000E1F RID: 3615
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI text_summon_hero_count;

	// Token: 0x04000E20 RID: 3616
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI text_hero_gain_count;

	// Token: 0x04000E21 RID: 3617
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI text_gold_hero_gain_count;

	// Token: 0x04000E22 RID: 3618
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI text_ur_hero_gain_count;

	// Token: 0x04000E23 RID: 3619
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI text_lr_hero_gain_count;

	// Token: 0x04000E24 RID: 3620
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI text_sacrifice_hero_count;

	// Token: 0x04000E25 RID: 3621
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI text_hero_dead_count;

	// Token: 0x04000E26 RID: 3622
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI text_egg_hatch_count;

	// Token: 0x04000E27 RID: 3623
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI text_bury_hero_count;

	// Token: 0x04000E28 RID: 3624
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI text_house;

	// Token: 0x04000E29 RID: 3625
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI text_decor;

	// Token: 0x04000E2A RID: 3626
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI text_monsterkilled;

	// Token: 0x04000E2B RID: 3627
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI text_boss_summon;

	// Token: 0x04000E2C RID: 3628
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI game_time;
}
