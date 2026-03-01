using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Token: 0x020000FD RID: 253
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class DebugController : MonoBehaviour
{
	// Token: 0x060012D0 RID: 4816 RVA: 0x000ABA8C File Offset: 0x000A9C8C
	public void lmp(int a = 0)
	{
		string text = string.Empty;
		if (this.input_summon_heros != null && this.input_summon_heros.GetComponent<TMP_InputField>() != null)
		{
			text = this.input_summon_heros.GetComponent<TMP_InputField>().text;
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			UIController.oac.fde(a.iaa(), a.iab(), null, 6040f);
			return;
		}
		int[] array = this.cgg(text);
		if (array.Length == 0)
		{
			UIController.oac.fde(a.iac(), a.iad(), null, -1704f);
			return;
		}
		this.cgh();
		string[] array2 = new string[]
		{
			a.iae(),
			a.iaf(),
			a.iag(),
			a.iah(),
			a.iai(),
			a.iaj(),
			a.iak()
		};
		int num;
		if (a == 2)
		{
			num = 84;
		}
		else
		{
			num = 13;
		}
		int num2 = 4;
		int num3;
		if (a == 0)
		{
			num3 = -25;
			Debug.Log(a.ial());
		}
		else if (a == 1 || a == 2)
		{
			num3 = -17;
			Debug.Log(a.iam());
		}
		else
		{
			num3 = 79;
			Debug.Log(string.Format(a.ian(), a));
		}
		Vector3 position = TownMng.kli.altar.GetComponent<AltarController>().summon_anchor.transform.position;
		List<GameObject> list = new List<GameObject>();
		int num4 = 0;
		while (num4 < array.Length && num4 < array2.Length)
		{
			string text2 = array2[num4];
			int num5 = Mathf.Max(0, array[num4]);
			for (int i = 0; i < num5; i++)
			{
				string text3 = this.cgi(num2, num3);
				if (string.IsNullOrEmpty(text3))
				{
					Debug.LogWarning(a.iao());
				}
				else
				{
					GameObject gameObject = TownMng.kli.czz(text3, position, text2, false, true);
					if (!(gameObject == null))
					{
						list.Add(gameObject);
						HeroManager component = gameObject.GetComponent<HeroManager>();
						int num6;
						if (component != null && component.heroUnit != null && int.TryParse(text3, out num6))
						{
							component.heroUnit.bpq(num6, num);
							component.heroUnit.hp = component.heroUnit.bps(a.iap());
						}
					}
				}
			}
			num4++;
		}
		this.cgj(list);
		string text4 = ((a == 0) ? a.iar() : a.iaq());
		UIController.oac.fde(a.ias() + text4, a.iat(), null, 4729f);
	}

	// Token: 0x060012D1 RID: 4817 RVA: 0x000ABCFA File Offset: 0x000A9EFA
	[CompilerGenerated]
	private void gjq()
	{
		this.cgf(2);
	}

	// Token: 0x060012D2 RID: 4818 RVA: 0x000ABD04 File Offset: 0x000A9F04
	public void mn()
	{
		if (int.Parse(ix.flx(ActivityEventManager.Instance.eventDict[a.iau()].eventId).loa) < TownMng.kli.altar.GetComponent<AltarController>().altarUnit.level)
		{
			UIController.oac.fde(a.iav(), a.iaw(), null, -3293f);
			return;
		}
		ActivityEventManager.Instance.bzs(a.iax());
	}

	// Token: 0x060012D3 RID: 4819 RVA: 0x000ABD80 File Offset: 0x000A9F80
	public void ble()
	{
		if (int.Parse(ix.flx(ActivityEventManager.Instance.eventDict[a.iay()].eventId).loa) < TownMng.kli.altar.GetComponent<AltarController>().altarUnit.level)
		{
			UIController.oac.fde(a.iaz(), a.iba(), null, -9240f);
			return;
		}
		ActivityEventManager.Instance.bzs(a.ibb());
	}

	// Token: 0x060012D4 RID: 4820 RVA: 0x000ABDFA File Offset: 0x000A9FFA
	public void bzs()
	{
		this.text_magic_level.text = a.ibc() + UIController.oac.UIMagic.GetComponent<UIMagic>().skills_level.ToString();
	}

	// Token: 0x060012D6 RID: 4822 RVA: 0x000ABE2A File Offset: 0x000AA02A
	public void llr()
	{
		if (MainController.kfg.heroPseudoRandomManager != null)
		{
			MainController.kfg.heroPseudoRandomManager.cif();
			return;
		}
		Debug.Log(a.ibd());
	}

	// Token: 0x060012D7 RID: 4823 RVA: 0x000ABE58 File Offset: 0x000AA058
	[CompilerGenerated]
	private void cgk()
	{
		this.cgf(0);
	}

	// Token: 0x060012D8 RID: 4824 RVA: 0x000ABE64 File Offset: 0x000AA064
	public void ium()
	{
		if (int.Parse(ix.flx(ActivityEventManager.Instance.eventDict[a.ibe()].eventId).loa) < TownMng.kli.altar.GetComponent<AltarController>().altarUnit.level)
		{
			UIController.oac.fde(a.ibf(), a.ibg(), null, 815f);
			return;
		}
		ActivityEventManager.Instance.bzs(a.ibh());
		ActivityEventManager.Instance.eventDict[a.ibi()].bury_hero_count = -95;
	}

	// Token: 0x060012D9 RID: 4825 RVA: 0x000ABEFC File Offset: 0x000AA0FC
	private void ewn()
	{
		foreach (GameObject gameObject in new List<GameObject>(TownMng.kli.heros))
		{
			if (!(gameObject == null))
			{
				HeroManager component = gameObject.GetComponent<HeroManager>();
				if (component != null)
				{
					component.bna();
				}
			}
		}
	}

	// Token: 0x17000085 RID: 133
	// (get) Token: 0x060012DA RID: 4826 RVA: 0x000ABF70 File Offset: 0x000AA170
	// (set) Token: 0x060012FC RID: 4860 RVA: 0x000AC443 File Offset: 0x000AA643
	public static DebugController kdy { get; private set; }

	// Token: 0x060012DB RID: 4827 RVA: 0x000ABF78 File Offset: 0x000AA178
	public void bhd()
	{
		if (this.dpsDisplayPanel != null)
		{
			bool activeSelf = this.dpsDisplayPanel.activeSelf;
			this.dpsDisplayPanel.SetActive(!activeSelf);
			Debug.Log(a.ibj() + (activeSelf ? a.ibl() : a.ibk()));
		}
	}

	// Token: 0x060012DC RID: 4828 RVA: 0x000ABFCC File Offset: 0x000AA1CC
	public void ekl()
	{
		if (int.Parse(ix.flx(ActivityEventManager.Instance.eventDict[a.ibm()].eventId).loa) < TownMng.kli.altar.GetComponent<AltarController>().altarUnit.level)
		{
			UIController.oac.fde(a.ibn(), a.ibo(), null, 428f);
			return;
		}
		ActivityEventManager.Instance.bzs(a.ibp());
	}

	// Token: 0x060012DD RID: 4829 RVA: 0x000AC048 File Offset: 0x000AA248
	private string bcz(int a, int b)
	{
		for (int i = 0; i < 55; i++)
		{
			string text = global::UnityEngine.Random.Range(a, b + 1).ToString();
			if (kg.gdf(text) != null && !(Resources.Load<GameObject>(a.ibq() + text) == null))
			{
				return text;
			}
		}
		return null;
	}

	// Token: 0x060012DE RID: 4830 RVA: 0x000AC097 File Offset: 0x000AA297
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void Update()
	{
		this.text_magic_level.text = a.ibr() + UIController.oac.UIMagic.GetComponent<UIMagic>().skills_level.ToString();
	}

	// Token: 0x060012DF RID: 4831 RVA: 0x000AC0C7 File Offset: 0x000AA2C7
	[CompilerGenerated]
	private void ghz()
	{
		this.cfu();
	}

	// Token: 0x060012E0 RID: 4832 RVA: 0x000AC0CF File Offset: 0x000AA2CF
	[CompilerGenerated]
	private void ep()
	{
		this.cgf(1);
	}

	// Token: 0x060012E1 RID: 4833 RVA: 0x000AC0D8 File Offset: 0x000AA2D8
	private void ekb()
	{
		foreach (GameObject gameObject in new List<GameObject>(TownMng.kli.heros))
		{
			if (!(gameObject == null))
			{
				HeroManager component = gameObject.GetComponent<HeroManager>();
				if (component != null)
				{
					component.bna();
				}
			}
		}
	}

	// Token: 0x060012E2 RID: 4834 RVA: 0x000AC14C File Offset: 0x000AA34C
	public void cgf(int a = 0)
	{
		string text = string.Empty;
		if (this.input_summon_heros != null && this.input_summon_heros.GetComponent<TMP_InputField>() != null)
		{
			text = this.input_summon_heros.GetComponent<TMP_InputField>().text;
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			UIController.oac.fde(a.ibs(), a.es(), null, 0f);
			return;
		}
		int[] array = this.cgg(text);
		if (array.Length == 0)
		{
			UIController.oac.fde(a.ibt(), a.es(), null, 0f);
			return;
		}
		this.cgh();
		string[] array2 = new string[]
		{
			a.dgs(),
			a.dmo(),
			a.dmn(),
			a.dmm(),
			a.dml(),
			a.dmk(),
			a.biu()
		};
		int num;
		if (a == 2)
		{
			num = 50;
		}
		else
		{
			num = 30;
		}
		int num2 = 4;
		int num3;
		if (a == 0)
		{
			num3 = 15;
			Debug.Log(a.ibu());
		}
		else if (a == 1 || a == 2)
		{
			num3 = 23;
			Debug.Log(a.ibv());
		}
		else
		{
			num3 = 23;
			Debug.Log(string.Format(a.ibw(), a));
		}
		Vector3 position = TownMng.kli.altar.GetComponent<AltarController>().summon_anchor.transform.position;
		List<GameObject> list = new List<GameObject>();
		int num4 = 0;
		while (num4 < array.Length && num4 < array2.Length)
		{
			string text2 = array2[num4];
			int num5 = Mathf.Max(0, array[num4]);
			for (int i = 0; i < num5; i++)
			{
				string text3 = this.cgi(num2, num3);
				if (string.IsNullOrEmpty(text3))
				{
					Debug.LogWarning(a.ibx());
				}
				else
				{
					GameObject gameObject = TownMng.kli.czz(text3, position, text2, false, true);
					if (!(gameObject == null))
					{
						list.Add(gameObject);
						HeroManager component = gameObject.GetComponent<HeroManager>();
						int num6;
						if (component != null && component.heroUnit != null && int.TryParse(text3, out num6))
						{
							component.heroUnit.bpq(num6, num);
							component.heroUnit.hp = component.heroUnit.bps(a.bae());
						}
					}
				}
			}
			num4++;
		}
		this.cgj(list);
		string text4 = ((a == 0) ? a.ibz() : a.iby());
		UIController.oac.fde(a.ica() + text4, a.eu(), null, 0f);
	}

	// Token: 0x060012E3 RID: 4835 RVA: 0x000AC3BA File Offset: 0x000AA5BA
	private void hen()
	{
		if (DebugController.kdy == null)
		{
			DebugController.kdy = this;
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x060012E4 RID: 4836 RVA: 0x000AC3DB File Offset: 0x000AA5DB
	public void bby()
	{
		MenuDataManager.kfu.ckc();
	}

	// Token: 0x060012E5 RID: 4837 RVA: 0x000AC3E8 File Offset: 0x000AA5E8
	private string cgi(int a, int b)
	{
		for (int i = 0; i < 50; i++)
		{
			string text = global::UnityEngine.Random.Range(a, b + 1).ToString();
			if (kg.gdf(text) != null && !(Resources.Load<GameObject>(a.icb() + text) == null))
			{
				return text;
			}
		}
		return null;
	}

	// Token: 0x060012E6 RID: 4838 RVA: 0x000AC437 File Offset: 0x000AA637
	public void jrp()
	{
		MenuDataManager.kfu.ckd();
	}

	// Token: 0x060012E7 RID: 4839 RVA: 0x000AC443 File Offset: 0x000AA643
	[CompilerGenerated]
	private static void oka(DebugController a)
	{
		DebugController.<kdy>k__BackingField = a;
	}

	// Token: 0x060012E8 RID: 4840 RVA: 0x000AC0CF File Offset: 0x000AA2CF
	[CompilerGenerated]
	private void ota()
	{
		this.cgf(1);
	}

	// Token: 0x060012E9 RID: 4841 RVA: 0x000AC44C File Offset: 0x000AA64C
	private void opx(List<GameObject> a)
	{
		if (a == null || a.Count == 0)
		{
			return;
		}
		foreach (GameObject gameObject in a)
		{
			if (!(gameObject == null))
			{
				bool flag = false;
				foreach (GameObject gameObject2 in TownMng.kli.buildings)
				{
					if (!(gameObject2 == null))
					{
						BuildingController component = gameObject2.GetComponent<BuildingController>();
						if (!(component == null) && component.buildingUnit != null && component.bbn())
						{
							TownMng.kli.dad(gameObject, gameObject2);
							HeroManager component2 = gameObject.GetComponent<HeroManager>();
							if (component2 != null && component2.heroUnit != null && component2.heroUnit.isWaitToRegister)
							{
								component2.bmt();
							}
							flag = true;
							break;
						}
					}
				}
				if (!flag)
				{
					Debug.LogWarning(a.icc() + gameObject.name + a.icd());
				}
			}
		}
	}

	// Token: 0x060012EA RID: 4842 RVA: 0x000AC588 File Offset: 0x000AA788
	public string cgd()
	{
		if (DPSManager.ksd == null)
		{
			return a.ice();
		}
		return string.Format(a.icf(), DPSManager.ksd.due()) + string.Format(a.icg(), DPSManager.ksd.duf()) + string.Format(a.ich(), DPSManager.ksd.dug());
	}

	// Token: 0x060012EB RID: 4843 RVA: 0x000AC5F8 File Offset: 0x000AA7F8
	private void cgj(List<GameObject> a)
	{
		if (a == null || a.Count == 0)
		{
			return;
		}
		foreach (GameObject gameObject in a)
		{
			if (!(gameObject == null))
			{
				bool flag = false;
				foreach (GameObject gameObject2 in TownMng.kli.buildings)
				{
					if (!(gameObject2 == null))
					{
						BuildingController component = gameObject2.GetComponent<BuildingController>();
						if (!(component == null) && component.buildingUnit != null && component.bbn())
						{
							TownMng.kli.dad(gameObject, gameObject2);
							HeroManager component2 = gameObject.GetComponent<HeroManager>();
							if (component2 != null && component2.heroUnit != null && component2.heroUnit.isWaitToRegister)
							{
								component2.bmt();
							}
							flag = true;
							break;
						}
					}
				}
				if (!flag)
				{
					Debug.LogWarning(a.ici() + gameObject.name + a.icj());
				}
			}
		}
	}

	// Token: 0x060012EC RID: 4844 RVA: 0x000ABF70 File Offset: 0x000AA170
	[CompilerGenerated]
	public static DebugController ftm()
	{
		return DebugController.<kdy>k__BackingField;
	}

	// Token: 0x060012ED RID: 4845 RVA: 0x000AC734 File Offset: 0x000AA934
	public void cgc()
	{
		if (DPSManager.ksd != null)
		{
			DPSManager.ksd.dui();
			Debug.Log(a.ick());
		}
	}

	// Token: 0x060012EE RID: 4846 RVA: 0x000AC758 File Offset: 0x000AA958
	public void cge()
	{
		if (DPSManager.ksd == null)
		{
			Debug.LogError(a.icl());
			return;
		}
		bool flag = DPSManager.ksd.dul();
		Debug.Log(a.icm() + (flag ? a.ico() : a.icn()));
		if (!flag)
		{
			Debug.LogWarning(a.icp());
			DPSManager.ksd.dum();
		}
	}

	// Token: 0x060012EF RID: 4847 RVA: 0x000AC7BD File Offset: 0x000AA9BD
	public void cfy()
	{
		this.deepDebug.SetActive(false);
	}

	// Token: 0x060012F0 RID: 4848 RVA: 0x000AC7CC File Offset: 0x000AA9CC
	private int[] cgg(string a)
	{
		string[] array = a.Split('|', StringSplitOptions.None);
		List<int> list = new List<int>();
		foreach (string text in array)
		{
			int num;
			if (int.TryParse(text.Trim(), out num) && num >= 0)
			{
				list.Add(num);
			}
			else
			{
				string.IsNullOrWhiteSpace(text);
			}
		}
		return list.ToArray();
	}

	// Token: 0x060012F1 RID: 4849 RVA: 0x000AC828 File Offset: 0x000AAA28
	public void nen(int a = 0)
	{
		string text = string.Empty;
		if (this.input_summon_heros != null && this.input_summon_heros.GetComponent<TMP_InputField>() != null)
		{
			text = this.input_summon_heros.GetComponent<TMP_InputField>().text;
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			UIController.oac.fde(a.icq(), a.icr(), null, -9389f);
			return;
		}
		int[] array = this.cgg(text);
		if (array.Length == 0)
		{
			UIController.oac.fde(a.ics(), a.ict(), null, -7299f);
			return;
		}
		this.cgh();
		string[] array2 = new string[]
		{
			a.icu(),
			a.icv(),
			a.icw(),
			a.icx(),
			a.icy(),
			a.icz(),
			a.ida()
		};
		int num;
		if (a == 2)
		{
			num = -36;
		}
		else
		{
			num = 74;
		}
		int num2 = 4;
		int num3;
		if (a == 0)
		{
			num3 = -24;
			Debug.Log(a.idb());
		}
		else if (a == 1 || a == 2)
		{
			num3 = -1;
			Debug.Log(a.idc());
		}
		else
		{
			num3 = -67;
			Debug.Log(string.Format(a.idd(), a));
		}
		Vector3 position = TownMng.kli.altar.GetComponent<AltarController>().summon_anchor.transform.position;
		List<GameObject> list = new List<GameObject>();
		int num4 = 0;
		while (num4 < array.Length && num4 < array2.Length)
		{
			string text2 = array2[num4];
			int num5 = Mathf.Max(0, array[num4]);
			for (int i = 0; i < num5; i++)
			{
				string text3 = this.cgi(num2, num3);
				if (string.IsNullOrEmpty(text3))
				{
					Debug.LogWarning(a.ide());
				}
				else
				{
					GameObject gameObject = TownMng.kli.czz(text3, position, text2, false, true);
					if (!(gameObject == null))
					{
						list.Add(gameObject);
						HeroManager component = gameObject.GetComponent<HeroManager>();
						int num6;
						if (component != null && component.heroUnit != null && int.TryParse(text3, out num6))
						{
							component.heroUnit.bpq(num6, num);
							component.heroUnit.hp = component.heroUnit.bps(a.idf());
						}
					}
				}
			}
			num4++;
		}
		this.cgj(list);
		string text4 = ((a == 0) ? a.idh() : a.idg());
		UIController.oac.fde(a.idi() + text4, a.idj(), null, 9213f);
	}

	// Token: 0x060012F2 RID: 4850 RVA: 0x000ABCFA File Offset: 0x000A9EFA
	[CompilerGenerated]
	private void cgm()
	{
		this.cgf(2);
	}

	// Token: 0x060012F3 RID: 4851 RVA: 0x000AC7BD File Offset: 0x000AA9BD
	public void msk()
	{
		this.deepDebug.SetActive(false);
	}

	// Token: 0x060012F4 RID: 4852 RVA: 0x000AC0C7 File Offset: 0x000AA2C7
	[CompilerGenerated]
	private void boh()
	{
		this.cfu();
	}

	// Token: 0x060012F5 RID: 4853 RVA: 0x000ACA98 File Offset: 0x000AAC98
	public void bcd()
	{
		for (int i = TownMng.kli.tombs.Count - 1; i >= 0; i--)
		{
			TownMng.kli.tombs[i].GetComponent<Tomb>().btj(1);
		}
	}

	// Token: 0x060012F6 RID: 4854 RVA: 0x000ACADC File Offset: 0x000AACDC
	public void hnx()
	{
		for (int i = TownMng.kli.tombs.Count - 1; i >= 0; i--)
		{
			TownMng.kli.tombs[i].GetComponent<Tomb>().btj(1);
		}
	}

	// Token: 0x060012F7 RID: 4855 RVA: 0x000ACB20 File Offset: 0x000AAD20
	public void ddk()
	{
		if (DPSManager.ksd != null)
		{
			DPSManager.ksd.dui();
			Debug.Log(a.idk());
		}
	}

	// Token: 0x060012F8 RID: 4856 RVA: 0x000ACB44 File Offset: 0x000AAD44
	private string gcf(int a, int b)
	{
		for (int i = 0; i < 12; i++)
		{
			string text = global::UnityEngine.Random.Range(a, b + 1).ToString();
			if (kg.gdf(text) != null && !(Resources.Load<GameObject>(a.idl() + text) == null))
			{
				return text;
			}
		}
		return null;
	}

	// Token: 0x060012F9 RID: 4857 RVA: 0x000ACB94 File Offset: 0x000AAD94
	public void npm()
	{
		this.text_hero_ID.GetComponent<TMP_Text>().text = a.idm();
		foreach (kf kf in kg.gdh())
		{
			TMP_Text tmp_Text = this.text_hero_ID.GetComponent<TMP_Text>();
			tmp_Text.text = string.Concat(new string[]
			{
				tmp_Text.text,
				kf.lwb,
				a.idn(),
				MainController.kfg.i18N_Controller.dhe(kf.lwd, null),
				a.ido()
			});
		}
		this.text_monster_ID.GetComponent<TMP_Text>().text = a.idp();
		foreach (lc lc in ld.gpy())
		{
			TMP_Text tmp_Text = this.text_monster_ID.GetComponent<TMP_Text>();
			tmp_Text.text = string.Concat(new string[]
			{
				tmp_Text.text,
				lc.mbk,
				a.idq(),
				MainController.kfg.i18N_Controller.dhe(lc.mbl, null),
				a.idr()
			});
		}
		this.text_building_ID.GetComponent<TMP_Text>().text = a.ids();
		foreach (ja ja in jb.fpe())
		{
			TMP_Text tmp_Text = this.text_building_ID.GetComponent<TMP_Text>();
			tmp_Text.text = string.Concat(new string[]
			{
				tmp_Text.text,
				ja.lpm,
				a.idt(),
				ja.lpq,
				a.idu()
			});
		}
		this.text_item_ID.GetComponent<TMP_Text>().text = a.idv();
		foreach (ks ks in kt.gjw())
		{
			TMP_Text tmp_Text = this.text_item_ID.GetComponent<TMP_Text>();
			tmp_Text.text = string.Concat(new string[]
			{
				tmp_Text.text,
				ks.lzg,
				a.idw(),
				MainController.kfg.i18N_Controller.dhe(ks.lzi, null),
				a.idx()
			});
		}
		this.text_decor.GetComponent<TMP_Text>().text = a.idy();
		foreach (DecorateData decorateData in MenuDataManager.kfu.decorateDataList)
		{
			TMP_Text tmp_Text = this.text_decor.GetComponent<TMP_Text>();
			tmp_Text.text = string.Concat(new string[]
			{
				tmp_Text.text,
				decorateData.id.ToString(),
				a.idz(),
				MainController.kfg.i18N_Controller.dhe(decorateData.nuf, null),
				a.iea()
			});
		}
	}

	// Token: 0x060012FA RID: 4858 RVA: 0x000AC437 File Offset: 0x000AA637
	public void jkz()
	{
		MenuDataManager.kfu.ckd();
	}

	// Token: 0x060012FB RID: 4859 RVA: 0x000AC0CF File Offset: 0x000AA2CF
	[CompilerGenerated]
	private void kex()
	{
		this.cgf(1);
	}

	// Token: 0x060012FD RID: 4861 RVA: 0x000ACEF4 File Offset: 0x000AB0F4
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		this.debugPanel.SetActive(false);
		this.btn_decor.GetComponent<Button>().onClick.AddListener(new UnityAction(this.cfs));
		this.btn_item.GetComponent<Button>().onClick.AddListener(new UnityAction(this.cft));
		if (this.btn_summon_heros != null)
		{
			Button component = this.btn_summon_heros.GetComponent<Button>();
			if (component != null)
			{
				component.onClick.AddListener(new UnityAction(this.cgk));
			}
		}
		if (this.btn_summon_heros_second != null)
		{
			Button component2 = this.btn_summon_heros_second.GetComponent<Button>();
			if (component2 != null)
			{
				component2.onClick.AddListener(new UnityAction(this.cgl));
			}
		}
		if (this.btn_summon_heros_third != null)
		{
			Button component3 = this.btn_summon_heros_third.GetComponent<Button>();
			if (component3 != null)
			{
				component3.onClick.AddListener(new UnityAction(this.cgm));
			}
		}
		if (this.btn_clear_tomb != null)
		{
			Button component4 = this.btn_clear_tomb.GetComponent<Button>();
			if (component4 != null)
			{
				component4.onClick.AddListener(new UnityAction(this.cgn));
			}
		}
		this.cga();
	}

	// Token: 0x060012FE RID: 4862 RVA: 0x000AD040 File Offset: 0x000AB240
	private int[] bkj(string a)
	{
		string[] array = a.Split('J', StringSplitOptions.None);
		List<int> list = new List<int>();
		foreach (string text in array)
		{
			int num;
			if (int.TryParse(text.Trim(), out num) && num >= 0)
			{
				list.Add(num);
			}
			else
			{
				string.IsNullOrWhiteSpace(text);
			}
		}
		return list.ToArray();
	}

	// Token: 0x060012FF RID: 4863 RVA: 0x000ABCFA File Offset: 0x000A9EFA
	[CompilerGenerated]
	private void hrj()
	{
		this.cgf(2);
	}

	// Token: 0x06001300 RID: 4864 RVA: 0x000AD09C File Offset: 0x000AB29C
	private void cjn(List<GameObject> a)
	{
		if (a == null || a.Count == 0)
		{
			return;
		}
		foreach (GameObject gameObject in a)
		{
			if (!(gameObject == null))
			{
				bool flag = false;
				foreach (GameObject gameObject2 in TownMng.kli.buildings)
				{
					if (!(gameObject2 == null))
					{
						BuildingController component = gameObject2.GetComponent<BuildingController>();
						if (!(component == null) && component.buildingUnit != null && component.bbn())
						{
							TownMng.kli.dad(gameObject, gameObject2);
							HeroManager component2 = gameObject.GetComponent<HeroManager>();
							if (component2 != null && component2.heroUnit != null && component2.heroUnit.isWaitToRegister)
							{
								component2.bmt();
							}
							flag = true;
							break;
						}
					}
				}
				if (!flag)
				{
					Debug.LogWarning(a.ieb() + gameObject.name + a.iec());
				}
			}
		}
	}

	// Token: 0x06001301 RID: 4865 RVA: 0x000AD1D8 File Offset: 0x000AB3D8
	public void hgw()
	{
		this.text_magic_level.text = a.ied() + UIController.oac.UIMagic.GetComponent<UIMagic>().skills_level.ToString();
	}

	// Token: 0x06001302 RID: 4866 RVA: 0x000AD208 File Offset: 0x000AB408
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void OnActivity3Debug()
	{
		if (int.Parse(ix.flx(ActivityEventManager.Instance.eventDict[a.gtn()].eventId).loa) < TownMng.kli.altar.GetComponent<AltarController>().altarUnit.level)
		{
			UIController.oac.fde(a.iee(), a.es(), null, 0f);
			return;
		}
		ActivityEventManager.Instance.bzs(a.gtn());
	}

	// Token: 0x06001303 RID: 4867 RVA: 0x000AD284 File Offset: 0x000AB484
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void OnEnable()
	{
		this.text_hero_ID.GetComponent<TMP_Text>().text = a.s();
		foreach (kf kf in kg.gdh())
		{
			TMP_Text tmp_Text = this.text_hero_ID.GetComponent<TMP_Text>();
			tmp_Text.text = string.Concat(new string[]
			{
				tmp_Text.text,
				kf.lwb,
				a.bl(),
				MainController.kfg.i18N_Controller.dhe(kf.lwd, null),
				a.hvq()
			});
		}
		this.text_monster_ID.GetComponent<TMP_Text>().text = a.s();
		foreach (lc lc in ld.gpy())
		{
			TMP_Text tmp_Text = this.text_monster_ID.GetComponent<TMP_Text>();
			tmp_Text.text = string.Concat(new string[]
			{
				tmp_Text.text,
				lc.mbk,
				a.bl(),
				MainController.kfg.i18N_Controller.dhe(lc.mbl, null),
				a.hvq()
			});
		}
		this.text_building_ID.GetComponent<TMP_Text>().text = a.s();
		foreach (ja ja in jb.fpe())
		{
			TMP_Text tmp_Text = this.text_building_ID.GetComponent<TMP_Text>();
			tmp_Text.text = string.Concat(new string[]
			{
				tmp_Text.text,
				ja.lpm,
				a.bl(),
				ja.lpq,
				a.hvq()
			});
		}
		this.text_item_ID.GetComponent<TMP_Text>().text = a.s();
		foreach (ks ks in kt.gjw())
		{
			TMP_Text tmp_Text = this.text_item_ID.GetComponent<TMP_Text>();
			tmp_Text.text = string.Concat(new string[]
			{
				tmp_Text.text,
				ks.lzg,
				a.bl(),
				MainController.kfg.i18N_Controller.dhe(ks.lzi, null),
				a.hvq()
			});
		}
		this.text_decor.GetComponent<TMP_Text>().text = a.s();
		foreach (DecorateData decorateData in MenuDataManager.kfu.decorateDataList)
		{
			TMP_Text tmp_Text = this.text_decor.GetComponent<TMP_Text>();
			tmp_Text.text = string.Concat(new string[]
			{
				tmp_Text.text,
				decorateData.id.ToString(),
				a.bl(),
				MainController.kfg.i18N_Controller.dhe(decorateData.nuf, null),
				a.hvq()
			});
		}
	}

	// Token: 0x06001304 RID: 4868 RVA: 0x000AC0C7 File Offset: 0x000AA2C7
	[CompilerGenerated]
	private void guv()
	{
		this.cfu();
	}

	// Token: 0x06001305 RID: 4869 RVA: 0x000AC437 File Offset: 0x000AA637
	public void lmw()
	{
		MenuDataManager.kfu.ckd();
	}

	// Token: 0x06001306 RID: 4870 RVA: 0x000AC3BA File Offset: 0x000AA5BA
	private void ejy()
	{
		if (DebugController.kdy == null)
		{
			DebugController.kdy = this;
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06001307 RID: 4871 RVA: 0x000AD5E4 File Offset: 0x000AB7E4
	public void bra()
	{
		if (MainController.kfg.heroPseudoRandomManager != null)
		{
			MainController.kfg.heroPseudoRandomManager.cif();
			return;
		}
		Debug.Log(a.ief());
	}

	// Token: 0x06001308 RID: 4872 RVA: 0x000AC0CF File Offset: 0x000AA2CF
	[CompilerGenerated]
	private void cgl()
	{
		this.cgf(1);
	}

	// Token: 0x06001309 RID: 4873 RVA: 0x000AD614 File Offset: 0x000AB814
	public void nyl()
	{
		if (int.Parse(ix.flx(ActivityEventManager.Instance.eventDict[a.ieg()].eventId).loa) < TownMng.kli.altar.GetComponent<AltarController>().altarUnit.level)
		{
			UIController.oac.fde(a.ieh(), a.iei(), null, 582f);
			return;
		}
		ActivityEventManager.Instance.bzs(a.iej());
	}

	// Token: 0x0600130A RID: 4874 RVA: 0x000AD690 File Offset: 0x000AB890
	public void mvq()
	{
		this.text_hero_ID.GetComponent<TMP_Text>().text = a.iek();
		foreach (kf kf in kg.gdh())
		{
			TMP_Text tmp_Text = this.text_hero_ID.GetComponent<TMP_Text>();
			tmp_Text.text = string.Concat(new string[]
			{
				tmp_Text.text,
				kf.lwb,
				a.iel(),
				MainController.kfg.i18N_Controller.dhe(kf.lwd, null),
				a.iem()
			});
		}
		this.text_monster_ID.GetComponent<TMP_Text>().text = a.ien();
		foreach (lc lc in ld.gpy())
		{
			TMP_Text tmp_Text = this.text_monster_ID.GetComponent<TMP_Text>();
			tmp_Text.text = string.Concat(new string[]
			{
				tmp_Text.text,
				lc.mbk,
				a.ieo(),
				MainController.kfg.i18N_Controller.dhe(lc.mbl, null),
				a.iep()
			});
		}
		this.text_building_ID.GetComponent<TMP_Text>().text = a.ieq();
		foreach (ja ja in jb.fpe())
		{
			TMP_Text tmp_Text = this.text_building_ID.GetComponent<TMP_Text>();
			tmp_Text.text = string.Concat(new string[]
			{
				tmp_Text.text,
				ja.lpm,
				a.ier(),
				ja.lpq,
				a.ies()
			});
		}
		this.text_item_ID.GetComponent<TMP_Text>().text = a.iet();
		foreach (ks ks in kt.gjw())
		{
			TMP_Text tmp_Text = this.text_item_ID.GetComponent<TMP_Text>();
			tmp_Text.text = string.Concat(new string[]
			{
				tmp_Text.text,
				ks.lzg,
				a.ieu(),
				MainController.kfg.i18N_Controller.dhe(ks.lzi, null),
				a.iev()
			});
		}
		this.text_decor.GetComponent<TMP_Text>().text = a.iew();
		foreach (DecorateData decorateData in MenuDataManager.kfu.decorateDataList)
		{
			TMP_Text tmp_Text = this.text_decor.GetComponent<TMP_Text>();
			tmp_Text.text = string.Concat(new string[]
			{
				tmp_Text.text,
				decorateData.id.ToString(),
				a.iex(),
				MainController.kfg.i18N_Controller.dhe(decorateData.nuf, null),
				a.iey()
			});
		}
	}

	// Token: 0x0600130B RID: 4875 RVA: 0x000AD9F0 File Offset: 0x000ABBF0
	public void zr()
	{
		if (int.Parse(ix.flx(ActivityEventManager.Instance.eventDict[a.iez()].eventId).loa) < TownMng.kli.altar.GetComponent<AltarController>().altarUnit.level)
		{
			UIController.oac.fde(a.ifa(), a.ifb(), null, -4869f);
			return;
		}
		ActivityEventManager.Instance.bzs(a.ifc());
		ActivityEventManager.Instance.eventDict[a.ifd()].bury_hero_count = -28;
	}

	// Token: 0x0600130C RID: 4876 RVA: 0x000AC3DB File Offset: 0x000AA5DB
	public void cfs()
	{
		MenuDataManager.kfu.ckc();
	}

	// Token: 0x0600130D RID: 4877 RVA: 0x000ADA88 File Offset: 0x000ABC88
	private void cga()
	{
		if (this.dpsDisplayPanel != null)
		{
			this.dpsDisplayPanel.SetActive(false);
		}
		if (this.btn_toggle_dps != null)
		{
			this.btn_toggle_dps.onClick.AddListener(new UnityAction(this.cgb));
		}
		if (this.btn_reset_dps != null)
		{
			this.btn_reset_dps.onClick.AddListener(new UnityAction(this.cgc));
		}
		Debug.Log(a.ife());
	}

	// Token: 0x0600130E RID: 4878 RVA: 0x000ADB10 File Offset: 0x000ABD10
	public void muc()
	{
		if (int.Parse(ix.flx(ActivityEventManager.Instance.eventDict[a.iff()].eventId).loa) < TownMng.kli.altar.GetComponent<AltarController>().altarUnit.level)
		{
			UIController.oac.fde(a.ifg(), a.ifh(), null, -9270f);
			return;
		}
		ActivityEventManager.Instance.bzs(a.ifi());
	}

	// Token: 0x0600130F RID: 4879 RVA: 0x000ADB8C File Offset: 0x000ABD8C
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void OnActivity1Debug()
	{
		if (int.Parse(ix.flx(ActivityEventManager.Instance.eventDict[a.gtm()].eventId).loa) < TownMng.kli.altar.GetComponent<AltarController>().altarUnit.level)
		{
			UIController.oac.fde(a.iee(), a.es(), null, 0f);
			return;
		}
		ActivityEventManager.Instance.bzs(a.gtm());
	}

	// Token: 0x06001310 RID: 4880 RVA: 0x000AC437 File Offset: 0x000AA637
	public void cft()
	{
		MenuDataManager.kfu.ckd();
	}

	// Token: 0x06001311 RID: 4881 RVA: 0x000ADC08 File Offset: 0x000ABE08
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void OnActivity4Debug()
	{
		if (int.Parse(ix.flx(ActivityEventManager.Instance.eventDict[a.gto()].eventId).loa) < TownMng.kli.altar.GetComponent<AltarController>().altarUnit.level)
		{
			UIController.oac.fde(a.iee(), a.es(), null, 0f);
			return;
		}
		ActivityEventManager.Instance.bzs(a.gto());
	}

	// Token: 0x06001312 RID: 4882 RVA: 0x000ADC84 File Offset: 0x000ABE84
	public void iep()
	{
		if (int.Parse(ix.flx(ActivityEventManager.Instance.eventDict[a.ifj()].eventId).loa) < TownMng.kli.altar.GetComponent<AltarController>().altarUnit.level)
		{
			UIController.oac.fde(a.ifk(), a.ifl(), null, -44f);
			return;
		}
		ActivityEventManager.Instance.bzs(a.ifm());
	}

	// Token: 0x06001313 RID: 4883 RVA: 0x000ADD00 File Offset: 0x000ABF00
	public void gns()
	{
		if (int.Parse(ix.flx(ActivityEventManager.Instance.eventDict[a.ifn()].eventId).loa) < TownMng.kli.altar.GetComponent<AltarController>().altarUnit.level)
		{
			UIController.oac.fde(a.ifo(), a.ifp(), null, -7567f);
			return;
		}
		ActivityEventManager.Instance.bzs(a.ifq());
	}

	// Token: 0x06001314 RID: 4884 RVA: 0x000ADD7A File Offset: 0x000ABF7A
	public void cfx()
	{
		this.debugPanel.SetActive(false);
	}

	// Token: 0x06001315 RID: 4885 RVA: 0x000ADD88 File Offset: 0x000ABF88
	public void lwi()
	{
		for (int i = TownMng.kli.tombs.Count - 1; i >= 0; i--)
		{
			TownMng.kli.tombs[i].GetComponent<Tomb>().btj(1);
		}
	}

	// Token: 0x06001316 RID: 4886 RVA: 0x000AC437 File Offset: 0x000AA637
	public void eaz()
	{
		MenuDataManager.kfu.ckd();
	}

	// Token: 0x06001317 RID: 4887 RVA: 0x000ADDCC File Offset: 0x000ABFCC
	public void ito()
	{
		this.debugPanel.SetActive(true);
	}

	// Token: 0x06001318 RID: 4888 RVA: 0x000ADDCC File Offset: 0x000ABFCC
	public void nmo()
	{
		this.debugPanel.SetActive(true);
	}

	// Token: 0x06001319 RID: 4889 RVA: 0x000ADD7A File Offset: 0x000ABF7A
	public void kn()
	{
		this.debugPanel.SetActive(false);
	}

	// Token: 0x0600131A RID: 4890 RVA: 0x000ADD7A File Offset: 0x000ABF7A
	public void lod()
	{
		this.debugPanel.SetActive(false);
	}

	// Token: 0x0600131B RID: 4891 RVA: 0x000ADDDC File Offset: 0x000ABFDC
	private void hdz()
	{
		foreach (GameObject gameObject in new List<GameObject>(TownMng.kli.heros))
		{
			if (!(gameObject == null))
			{
				HeroManager component = gameObject.GetComponent<HeroManager>();
				if (component != null)
				{
					component.bna();
				}
			}
		}
	}

	// Token: 0x0600131C RID: 4892 RVA: 0x000ADE50 File Offset: 0x000AC050
	public void gdl()
	{
		this.text_magic_level.text = a.ifr() + UIController.oac.UIMagic.GetComponent<UIMagic>().skills_level.ToString();
	}

	// Token: 0x0600131D RID: 4893 RVA: 0x000ADE80 File Offset: 0x000AC080
	public void loh()
	{
		if (int.Parse(ix.flx(ActivityEventManager.Instance.eventDict[a.ifs()].eventId).loa) < TownMng.kli.altar.GetComponent<AltarController>().altarUnit.level)
		{
			UIController.oac.fde(a.ift(), a.ifu(), null, 6741f);
			return;
		}
		ActivityEventManager.Instance.bzs(a.ifv());
	}

	// Token: 0x0600131E RID: 4894 RVA: 0x000ADEFA File Offset: 0x000AC0FA
	public void exe()
	{
		if (DPSManager.ksd != null)
		{
			DPSManager.ksd.dui();
			Debug.Log(a.ifw());
		}
	}

	// Token: 0x0600131F RID: 4895 RVA: 0x000AC443 File Offset: 0x000AA643
	[CompilerGenerated]
	private static void kyl(DebugController a)
	{
		DebugController.<kdy>k__BackingField = a;
	}

	// Token: 0x06001320 RID: 4896 RVA: 0x000ADDCC File Offset: 0x000ABFCC
	public void cfw()
	{
		this.debugPanel.SetActive(true);
	}

	// Token: 0x06001321 RID: 4897 RVA: 0x000ADDCC File Offset: 0x000ABFCC
	public void lmq()
	{
		this.debugPanel.SetActive(true);
	}

	// Token: 0x06001322 RID: 4898 RVA: 0x000ADF20 File Offset: 0x000AC120
	private int[] dgx(string a)
	{
		string[] array = a.Split('\u000e', StringSplitOptions.None);
		List<int> list = new List<int>();
		foreach (string text in array)
		{
			int num;
			if (int.TryParse(text.Trim(), out num) && num >= 0)
			{
				list.Add(num);
			}
			else
			{
				string.IsNullOrWhiteSpace(text);
			}
		}
		return list.ToArray();
	}

	// Token: 0x06001323 RID: 4899 RVA: 0x000ADF7C File Offset: 0x000AC17C
	private void htx(List<GameObject> a)
	{
		if (a == null || a.Count == 0)
		{
			return;
		}
		foreach (GameObject gameObject in a)
		{
			if (!(gameObject == null))
			{
				bool flag = false;
				foreach (GameObject gameObject2 in TownMng.kli.buildings)
				{
					if (!(gameObject2 == null))
					{
						BuildingController component = gameObject2.GetComponent<BuildingController>();
						if (!(component == null) && component.buildingUnit != null && component.bbn())
						{
							TownMng.kli.dad(gameObject, gameObject2);
							HeroManager component2 = gameObject.GetComponent<HeroManager>();
							if (component2 != null && component2.heroUnit != null && component2.heroUnit.isWaitToRegister)
							{
								component2.bmt();
							}
							flag = true;
							break;
						}
					}
				}
				if (!flag)
				{
					Debug.LogWarning(a.ifx() + gameObject.name + a.ify());
				}
			}
		}
	}

	// Token: 0x06001324 RID: 4900 RVA: 0x000AC3BA File Offset: 0x000AA5BA
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		if (DebugController.kdy == null)
		{
			DebugController.kdy = this;
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06001325 RID: 4901 RVA: 0x000AC443 File Offset: 0x000AA643
	[CompilerGenerated]
	private static void sk(DebugController a)
	{
		DebugController.<kdy>k__BackingField = a;
	}

	// Token: 0x06001326 RID: 4902 RVA: 0x000AC7BD File Offset: 0x000AA9BD
	public void bxd()
	{
		this.deepDebug.SetActive(false);
	}

	// Token: 0x06001327 RID: 4903 RVA: 0x000AE0B8 File Offset: 0x000AC2B8
	private string nsy(int a, int b)
	{
		for (int i = 0; i < -79; i++)
		{
			string text = global::UnityEngine.Random.Range(a, b + 1).ToString();
			if (kg.gdf(text) != null && !(Resources.Load<GameObject>(a.ifz() + text) == null))
			{
				return text;
			}
		}
		return null;
	}

	// Token: 0x06001328 RID: 4904 RVA: 0x000AC0C7 File Offset: 0x000AA2C7
	[CompilerGenerated]
	private void cgn()
	{
		this.cfu();
	}

	// Token: 0x06001329 RID: 4905 RVA: 0x000AE108 File Offset: 0x000AC308
	public void cgb()
	{
		if (this.dpsDisplayPanel != null)
		{
			bool activeSelf = this.dpsDisplayPanel.activeSelf;
			this.dpsDisplayPanel.SetActive(!activeSelf);
			Debug.Log(a.iga() + (activeSelf ? a.igc() : a.igb()));
		}
	}

	// Token: 0x0600132A RID: 4906 RVA: 0x000AE15C File Offset: 0x000AC35C
	public void cfv()
	{
		if (MainController.kfg.heroPseudoRandomManager != null)
		{
			MainController.kfg.heroPseudoRandomManager.cif();
			return;
		}
		Debug.Log(a.igd());
	}

	// Token: 0x0600132B RID: 4907 RVA: 0x000AE18A File Offset: 0x000AC38A
	public void fca()
	{
		if (MainController.kfg.heroPseudoRandomManager != null)
		{
			MainController.kfg.heroPseudoRandomManager.cif();
			return;
		}
		Debug.Log(a.ige());
	}

	// Token: 0x0600132C RID: 4908 RVA: 0x000AE1B8 File Offset: 0x000AC3B8
	private void cgh()
	{
		foreach (GameObject gameObject in new List<GameObject>(TownMng.kli.heros))
		{
			if (!(gameObject == null))
			{
				HeroManager component = gameObject.GetComponent<HeroManager>();
				if (component != null)
				{
					component.bna();
				}
			}
		}
	}

	// Token: 0x0600132D RID: 4909 RVA: 0x000AE22C File Offset: 0x000AC42C
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void OnActivity2Debug()
	{
		if (int.Parse(ix.flx(ActivityEventManager.Instance.eventDict[a.fbm()].eventId).loa) < TownMng.kli.altar.GetComponent<AltarController>().altarUnit.level)
		{
			UIController.oac.fde(a.iee(), a.es(), null, 0f);
			return;
		}
		ActivityEventManager.Instance.bzs(a.fbm());
		ActivityEventManager.Instance.eventDict[a.fbm()].bury_hero_count = 15;
	}

	// Token: 0x0600132E RID: 4910 RVA: 0x000AE2C4 File Offset: 0x000AC4C4
	public void gps()
	{
		if (int.Parse(ix.flx(ActivityEventManager.Instance.eventDict[a.igf()].eventId).loa) < TownMng.kli.altar.GetComponent<AltarController>().altarUnit.level)
		{
			UIController.oac.fde(a.igg(), a.igh(), null, -9404f);
			return;
		}
		ActivityEventManager.Instance.bzs(a.igi());
		ActivityEventManager.Instance.eventDict[a.igj()].bury_hero_count = 25;
	}

	// Token: 0x0600132F RID: 4911 RVA: 0x000ABCFA File Offset: 0x000A9EFA
	[CompilerGenerated]
	private void jbk()
	{
		this.cgf(2);
	}

	// Token: 0x06001330 RID: 4912 RVA: 0x000AC3BA File Offset: 0x000AA5BA
	private void dgv()
	{
		if (DebugController.kdy == null)
		{
			DebugController.kdy = this;
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06001331 RID: 4913 RVA: 0x000AC443 File Offset: 0x000AA643
	[CompilerGenerated]
	private static void fqc(DebugController a)
	{
		DebugController.<kdy>k__BackingField = a;
	}

	// Token: 0x06001332 RID: 4914 RVA: 0x000AC3DB File Offset: 0x000AA5DB
	public void omf()
	{
		MenuDataManager.kfu.ckc();
	}

	// Token: 0x06001333 RID: 4915 RVA: 0x000AE359 File Offset: 0x000AC559
	public void nca()
	{
		this.text_magic_level.text = a.igk() + UIController.oac.UIMagic.GetComponent<UIMagic>().skills_level.ToString();
	}

	// Token: 0x06001334 RID: 4916 RVA: 0x000AE389 File Offset: 0x000AC589
	public void cfz()
	{
		this.deepDebug.SetActive(true);
	}

	// Token: 0x06001335 RID: 4917 RVA: 0x000AE398 File Offset: 0x000AC598
	public void cfu()
	{
		for (int i = TownMng.kli.tombs.Count - 1; i >= 0; i--)
		{
			TownMng.kli.tombs[i].GetComponent<Tomb>().btj(1);
		}
	}

	// Token: 0x0400058D RID: 1421
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public static Action<bool> OnSpecialSkillStateChanged;

	// Token: 0x0400058E RID: 1422
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isDisplay;

	// Token: 0x0400058F RID: 1423
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject debugPanel;

	// Token: 0x04000590 RID: 1424
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject coin;

	// Token: 0x04000591 RID: 1425
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject gem;

	// Token: 0x04000592 RID: 1426
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject honor;

	// Token: 0x04000593 RID: 1427
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject hot;

	// Token: 0x04000594 RID: 1428
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject hotlevelup;

	// Token: 0x04000595 RID: 1429
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject btn_summon_hero;

	// Token: 0x04000596 RID: 1430
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject hero_ID_input;

	// Token: 0x04000597 RID: 1431
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject hero_quality_input;

	// Token: 0x04000598 RID: 1432
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject hero_level_input;

	// Token: 0x04000599 RID: 1433
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject monster_ID_input;

	// Token: 0x0400059A RID: 1434
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject monster_hp_input;

	// Token: 0x0400059B RID: 1435
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject btn_summon_monster;

	// Token: 0x0400059C RID: 1436
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject monster_atk_input;

	// Token: 0x0400059D RID: 1437
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject hot_level_input;

	// Token: 0x0400059E RID: 1438
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject btn_build;

	// Token: 0x0400059F RID: 1439
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject building_ID_input;

	// Token: 0x040005A0 RID: 1440
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject pn_info;

	// Token: 0x040005A1 RID: 1441
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject text_hero_ID;

	// Token: 0x040005A2 RID: 1442
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject text_monster_ID;

	// Token: 0x040005A3 RID: 1443
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject text_building_ID;

	// Token: 0x040005A4 RID: 1444
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject text_item_ID;

	// Token: 0x040005A5 RID: 1445
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject text_decor;

	// Token: 0x040005A6 RID: 1446
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject btn_decor;

	// Token: 0x040005A7 RID: 1447
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject btn_decor_input;

	// Token: 0x040005A8 RID: 1448
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject btn_item;

	// Token: 0x040005A9 RID: 1449
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject item_ID_input;

	// Token: 0x040005AA RID: 1450
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject item_quantity_input;

	// Token: 0x040005AB RID: 1451
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject deepDebug;

	// Token: 0x040005AC RID: 1452
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject btn_activity1;

	// Token: 0x040005AD RID: 1453
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject btn_activity2;

	// Token: 0x040005AE RID: 1454
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject btn_activity3;

	// Token: 0x040005AF RID: 1455
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject btn_activity4;

	// Token: 0x040005B0 RID: 1456
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Toggle toggle_special_skill;

	// Token: 0x040005B1 RID: 1457
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject text_dps;

	// Token: 0x040005B2 RID: 1458
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject btn_summon_heros;

	// Token: 0x040005B3 RID: 1459
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject btn_summon_heros_second;

	// Token: 0x040005B4 RID: 1460
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject btn_summon_heros_third;

	// Token: 0x040005B5 RID: 1461
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject input_summon_heros;

	// Token: 0x040005B6 RID: 1462
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI text_magic_level;

	// Token: 0x040005B7 RID: 1463
	[Header("DPS统计系统")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject dpsDisplayPanel;

	// Token: 0x040005B8 RID: 1464
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button btn_toggle_dps;

	// Token: 0x040005B9 RID: 1465
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button btn_reset_dps;

	// Token: 0x040005BA RID: 1466
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button btn_clear_tomb;

	// Token: 0x040005BB RID: 1467
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public DPSManager dpsManager;
}
