using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;

// Token: 0x02000111 RID: 273
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class MenuDataManager : MonoBehaviour
{
	// Token: 0x17000093 RID: 147
	// (get) Token: 0x06001476 RID: 5238 RVA: 0x000B5145 File Offset: 0x000B3345
	// (set) Token: 0x06001477 RID: 5239 RVA: 0x000B514C File Offset: 0x000B334C
	public static MenuDataManager kfu { get; private set; }

	// Token: 0x06001478 RID: 5240 RVA: 0x000B5154 File Offset: 0x000B3354
	public int cmf()
	{
		return this.decorateDataList.Count(new Func<DecorateData, bool>(MenuDataManager.<>c.<>9.cjn));
	}

	// Token: 0x06001479 RID: 5241 RVA: 0x000B514C File Offset: 0x000B334C
	[CompilerGenerated]
	private static void glj(MenuDataManager a)
	{
		MenuDataManager.<kfu>k__BackingField = a;
	}

	// Token: 0x0600147A RID: 5242 RVA: 0x000B5180 File Offset: 0x000B3380
	public void bra()
	{
		string text = DebugController.kdy.item_ID_input.GetComponent<TMP_InputField>().text;
		int num;
		if (text == a.jdz() || !int.TryParse(text, out num))
		{
			UIController.oac.fde(a.jea(), a.jeb(), null, -8365f);
			return;
		}
		int num2;
		if (DebugController.kdy.item_quantity_input.GetComponent<TMP_InputField>().text == a.jec())
		{
			num2 = 1;
		}
		else
		{
			try
			{
				num2 = int.Parse(DebugController.kdy.item_quantity_input.GetComponent<TMP_InputField>().text);
			}
			catch
			{
				UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.jed(), null), a.jee(), null, -9225f);
				return;
			}
		}
		if (num2 <= 0)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.jef(), null), a.jeg(), null, 9581f);
			return;
		}
		if (int.Parse(text) < 85)
		{
			UIController.oac.fde(a.jeh(), a.jei(), null, 6631f);
			return;
		}
		bool flag = false;
		ks ks = kt.gju(num.ToString());
		if (ks != null)
		{
			this.cke(ks.lzg.ToString(), num2);
			flag = true;
		}
		if (!flag)
		{
			UIController.oac.fde(a.jej(), a.jek(), null, 5464f);
			return;
		}
		GameObject pnInventory = UIController.oac.pnInventory;
		if (pnInventory == null)
		{
			return;
		}
		PnInventory component = pnInventory.GetComponent<PnInventory>();
		if (component == null)
		{
			return;
		}
		component.ewv();
	}

	// Token: 0x0600147B RID: 5243 RVA: 0x000B5310 File Offset: 0x000B3510
	public Dictionary<int, CodexData> bdy()
	{
		return this.kfv;
	}

	// Token: 0x0600147C RID: 5244 RVA: 0x000B5318 File Offset: 0x000B3518
	public bool ws(int a)
	{
		if (this.pnDecorateData.c_tablet + a > this.pnDecorateData.nui)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.jel(), null), a.jem(), null, -3097f);
			return false;
		}
		return true;
	}

	// Token: 0x0600147D RID: 5245 RVA: 0x000B536C File Offset: 0x000B356C
	public bool cki(int a)
	{
		if (this.pnDecorateData.c_tablet + a > this.pnDecorateData.nui)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.jen(), null), a.es(), null, 0f);
			return false;
		}
		return true;
	}

	// Token: 0x0600147E RID: 5246 RVA: 0x000B53C0 File Offset: 0x000B35C0
	public void cke(string a, int b)
	{
		if (this.inventoryDataDict.ContainsKey(a))
		{
			Dictionary<string, int> dictionary = this.inventoryDataDict;
			dictionary[a] += b;
		}
		else
		{
			this.inventoryDataDict[a] = b;
		}
		GameObject pnInventory = UIController.oac.pnInventory;
		if (pnInventory == null)
		{
			return;
		}
		PnInventory component = pnInventory.GetComponent<PnInventory>();
		if (component == null)
		{
			return;
		}
		component.ewv();
	}

	// Token: 0x0600147F RID: 5247 RVA: 0x000B5424 File Offset: 0x000B3624
	public CodexData hkm(int a)
	{
		CodexData codexData;
		if (this.kfv.TryGetValue(a, out codexData))
		{
			return codexData;
		}
		Debug.LogError(a.ToString() + a.jeo());
		return null;
	}

	// Token: 0x06001480 RID: 5248 RVA: 0x000B545C File Offset: 0x000B365C
	public void jkp()
	{
		this.pnDecorateData = new PnDecorateData();
		this.pnDecorateData.cmd();
		this.genMonsterData = new GenMonsterData();
		this.genMonsterData.cks();
		this.kfv = new Dictionary<int, CodexData>();
		for (int i = 0; i < kg.gdh().Count; i++)
		{
			CodexData codexData = new CodexData();
			codexData.hero_id = int.Parse(kg.gdh()[i].lwb);
			codexData.quality = 0;
			codexData.is_unlock = false;
			this.kfv[codexData.hero_id] = codexData;
		}
		this.autoGenMonsterData = new AutoGenMonsterData();
		this.autoGenMonsterData.cla();
		this.decorateDataList = new List<DecorateData>();
		for (int j = 0; j < ld.gpy().Count; j++)
		{
			if (ld.gpy()[j].mcf != a.jep())
			{
				string[] array = ld.gpy()[j].mcf.Split('\u0001', StringSplitOptions.None);
				for (int k = 0; k < array.Length; k++)
				{
					MenuDataManager.dp dp = new MenuDataManager.dp();
					dp.kfp = array[k];
					if (!string.IsNullOrEmpty(dp.kfp.Trim()) && !this.decorateDataList.Any(new Func<DecorateData, bool>(dp.cjo)))
					{
						DecorateData decorateData = new DecorateData();
						decorateData.cma(int.Parse(dp.kfp.Trim()));
						this.decorateDataList.Add(decorateData);
					}
				}
			}
		}
		if (!this.decorateDataList.Any(new Func<DecorateData, bool>(MenuDataManager.<>c.<>9.cjm)))
		{
			DecorateData decorateData2 = new DecorateData();
			decorateData2.cma(38);
			this.decorateDataList.Add(decorateData2);
		}
		this.monsterDropDict = new Dictionary<string, bool>();
		for (int l = 0; l < ld.gpy().Count; l++)
		{
			if (ld.gpy()[l].mcf != a.jeq())
			{
				foreach (string text in ld.gpy()[l].mcf.Split((char)(-12), StringSplitOptions.None))
				{
					if (!string.IsNullOrEmpty(text.Trim()))
					{
						string text2 = ld.gpy()[l].mbk + a.jer() + text.Trim();
						if (!this.monsterDropDict.ContainsKey(text2))
						{
							this.monsterDropDict.Add(text2, false);
						}
					}
				}
			}
		}
		this.inventoryDataDict = new Dictionary<string, int>();
		this.bar_data = new DecorateBarData();
	}

	// Token: 0x06001481 RID: 5249 RVA: 0x000B5710 File Offset: 0x000B3910
	public void ckk()
	{
		this.pnDecorateData.c_tablet = 0;
		foreach (DecorateData decorateData in this.decorateDataList)
		{
			if (decorateData.is_build)
			{
				this.pnDecorateData.c_tablet += decorateData.nug;
			}
		}
	}

	// Token: 0x06001482 RID: 5250 RVA: 0x000B5154 File Offset: 0x000B3354
	public int ckh()
	{
		return this.decorateDataList.Count(new Func<DecorateData, bool>(MenuDataManager.<>c.<>9.cjn));
	}

	// Token: 0x06001483 RID: 5251 RVA: 0x000B5788 File Offset: 0x000B3988
	public void ckf(string a, int b)
	{
		int num = Mathf.Min(b, this.inventoryDataDict[a]);
		if (num <= 0)
		{
			return;
		}
		Debug.Log(string.Format(a.jes(), num, a));
		Dictionary<string, int> dictionary = this.inventoryDataDict;
		dictionary[a] -= num;
		if (MenuDataManager.kfu.inventoryDataDict[a] <= 0)
		{
			this.inventoryDataDict.Remove(a);
		}
		GameObject pnInventory = UIController.oac.pnInventory;
		if (pnInventory == null)
		{
			return;
		}
		PnInventory component = pnInventory.GetComponent<PnInventory>();
		if (component == null)
		{
			return;
		}
		component.ewv();
	}

	// Token: 0x06001484 RID: 5252 RVA: 0x000B581C File Offset: 0x000B3A1C
	public void ckl()
	{
		foreach (DecorateData decorateData in this.decorateDataList)
		{
			decorateData.clv();
		}
	}

	// Token: 0x06001485 RID: 5253 RVA: 0x000B586C File Offset: 0x000B3A6C
	public void hqm()
	{
		foreach (DecorateData decorateData in this.decorateDataList)
		{
			decorateData.clv();
		}
	}

	// Token: 0x06001486 RID: 5254 RVA: 0x000B58BC File Offset: 0x000B3ABC
	public void ckd()
	{
		string text = DebugController.kdy.item_ID_input.GetComponent<TMP_InputField>().text;
		int num;
		if (text == a.s() || !int.TryParse(text, out num))
		{
			UIController.oac.fde(a.jet(), a.es(), null, 0f);
			return;
		}
		int num2;
		if (DebugController.kdy.item_quantity_input.GetComponent<TMP_InputField>().text == a.s())
		{
			num2 = 1;
		}
		else
		{
			try
			{
				num2 = int.Parse(DebugController.kdy.item_quantity_input.GetComponent<TMP_InputField>().text);
			}
			catch
			{
				UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.jeu(), null), a.es(), null, 0f);
				return;
			}
		}
		if (num2 <= 0)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.jev(), null), a.es(), null, 0f);
			return;
		}
		if (int.Parse(text) < 9100)
		{
			UIController.oac.fde(a.jew(), a.es(), null, 0f);
			return;
		}
		bool flag = false;
		ks ks = kt.gju(num.ToString());
		if (ks != null)
		{
			this.cke(ks.lzg.ToString(), num2);
			flag = true;
		}
		if (!flag)
		{
			UIController.oac.fde(a.jex(), a.es(), null, 0f);
			return;
		}
		GameObject pnInventory = UIController.oac.pnInventory;
		if (pnInventory == null)
		{
			return;
		}
		PnInventory component = pnInventory.GetComponent<PnInventory>();
		if (component == null)
		{
			return;
		}
		component.ewv();
	}

	// Token: 0x06001487 RID: 5255 RVA: 0x000B5A50 File Offset: 0x000B3C50
	public void ckj(int a)
	{
		this.pnDecorateData.c_tablet += a;
	}

	// Token: 0x06001488 RID: 5256 RVA: 0x000B5A65 File Offset: 0x000B3C65
	public void nle()
	{
		this.genMonsterData.ckt();
	}

	// Token: 0x06001489 RID: 5257 RVA: 0x000B5A74 File Offset: 0x000B3C74
	public bool irg(int a)
	{
		if (this.pnDecorateData.c_tablet + a > this.pnDecorateData.nui)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.jey(), null), a.jez(), null, -7627f);
			return false;
		}
		return true;
	}

	// Token: 0x0600148A RID: 5258 RVA: 0x000B5AC8 File Offset: 0x000B3CC8
	public bool ime(int a)
	{
		if (this.pnDecorateData.c_tablet + a > this.pnDecorateData.nui)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.jfa(), null), a.jfb(), null, 5753f);
			return false;
		}
		return true;
	}

	// Token: 0x0600148B RID: 5259 RVA: 0x000B5145 File Offset: 0x000B3345
	[CompilerGenerated]
	public static MenuDataManager vw()
	{
		return MenuDataManager.<kfu>k__BackingField;
	}

	// Token: 0x0600148C RID: 5260 RVA: 0x000B5B1C File Offset: 0x000B3D1C
	public void etw()
	{
		this.pnDecorateData = new PnDecorateData();
		this.pnDecorateData.cmd();
		this.genMonsterData = new GenMonsterData();
		this.genMonsterData.cks();
		this.kfv = new Dictionary<int, CodexData>();
		for (int i = 0; i < kg.gdh().Count; i++)
		{
			CodexData codexData = new CodexData();
			codexData.hero_id = int.Parse(kg.gdh()[i].lwb);
			codexData.quality = 0;
			codexData.is_unlock = false;
			this.kfv[codexData.hero_id] = codexData;
		}
		this.autoGenMonsterData = new AutoGenMonsterData();
		this.autoGenMonsterData.cla();
		this.decorateDataList = new List<DecorateData>();
		for (int j = 0; j < ld.gpy().Count; j++)
		{
			if (ld.gpy()[j].mcf != a.jfc())
			{
				string[] array = ld.gpy()[j].mcf.Split('S', StringSplitOptions.None);
				for (int k = 0; k < array.Length; k++)
				{
					MenuDataManager.dp dp = new MenuDataManager.dp();
					dp.kfp = array[k];
					if (!string.IsNullOrEmpty(dp.kfp.Trim()) && !this.decorateDataList.Any(new Func<DecorateData, bool>(dp.cjo)))
					{
						DecorateData decorateData = new DecorateData();
						decorateData.cma(int.Parse(dp.kfp.Trim()));
						this.decorateDataList.Add(decorateData);
					}
				}
			}
		}
		if (!this.decorateDataList.Any(new Func<DecorateData, bool>(MenuDataManager.<>c.<>9.cjm)))
		{
			DecorateData decorateData2 = new DecorateData();
			decorateData2.cma(-63);
			this.decorateDataList.Add(decorateData2);
		}
		this.monsterDropDict = new Dictionary<string, bool>();
		for (int l = 0; l < ld.gpy().Count; l++)
		{
			if (ld.gpy()[l].mcf != a.jfd())
			{
				foreach (string text in ld.gpy()[l].mcf.Split('5', StringSplitOptions.None))
				{
					if (!string.IsNullOrEmpty(text.Trim()))
					{
						string text2 = ld.gpy()[l].mbk + a.jfe() + text.Trim();
						if (!this.monsterDropDict.ContainsKey(text2))
						{
							this.monsterDropDict.Add(text2, false);
						}
					}
				}
			}
		}
		this.inventoryDataDict = new Dictionary<string, int>();
		this.bar_data = new DecorateBarData();
	}

	// Token: 0x0600148D RID: 5261 RVA: 0x000B514C File Offset: 0x000B334C
	[CompilerGenerated]
	private static void dvx(MenuDataManager a)
	{
		MenuDataManager.<kfu>k__BackingField = a;
	}

	// Token: 0x0600148E RID: 5262 RVA: 0x000B514C File Offset: 0x000B334C
	[CompilerGenerated]
	private static void ccd(MenuDataManager a)
	{
		MenuDataManager.<kfu>k__BackingField = a;
	}

	// Token: 0x0600148F RID: 5263 RVA: 0x000B5DD4 File Offset: 0x000B3FD4
	public void djz()
	{
		MenuDataManager.ds ds = new MenuDataManager.ds();
		string text = DebugController.kdy.btn_decor_input.GetComponent<TMP_InputField>().text;
		if (text == a.jff() || !int.TryParse(text, out ds.kfs))
		{
			UIController.oac.fde(a.jfg(), a.jfh(), null, -174f);
			return;
		}
		bool flag = false;
		DecorateData decorateData = this.decorateDataList.FirstOrDefault(new Func<DecorateData, bool>(ds.cjr));
		if (decorateData != null)
		{
			if (decorateData.is_unlock)
			{
				decorateData.is_created = true;
			}
			else
			{
				decorateData.is_unlock = true;
				if (RedDotManager.khg != null)
				{
					string text2 = string.Format(a.jfi(), ds.kfs);
					RedDotManager.khg.cpf(text2, a.jfj());
					RedDotManager.khg.TriggerRedDot(text2);
					Debug.Log(string.Format(a.jfk(), ds.kfs));
				}
			}
			flag = true;
			UIController.oac.pnDecorate.GetComponent<PnDecorate>().eog();
		}
		if (!flag)
		{
			UIController.oac.fde(a.jfl(), a.jfm(), null, 4325f);
			return;
		}
	}

	// Token: 0x06001490 RID: 5264 RVA: 0x000B5EFC File Offset: 0x000B40FC
	public void ivw()
	{
		this.pnDecorateData = new PnDecorateData();
		this.pnDecorateData.cmd();
		this.genMonsterData = new GenMonsterData();
		this.genMonsterData.cks();
		this.kfv = new Dictionary<int, CodexData>();
		for (int i = 0; i < kg.gdh().Count; i++)
		{
			CodexData codexData = new CodexData();
			codexData.hero_id = int.Parse(kg.gdh()[i].lwb);
			codexData.quality = 0;
			codexData.is_unlock = false;
			this.kfv[codexData.hero_id] = codexData;
		}
		this.autoGenMonsterData = new AutoGenMonsterData();
		this.autoGenMonsterData.cla();
		this.decorateDataList = new List<DecorateData>();
		for (int j = 0; j < ld.gpy().Count; j++)
		{
			if (ld.gpy()[j].mcf != a.jfn())
			{
				string[] array = ld.gpy()[j].mcf.Split('\u0014', StringSplitOptions.None);
				for (int k = 0; k < array.Length; k++)
				{
					MenuDataManager.dp dp = new MenuDataManager.dp();
					dp.kfp = array[k];
					if (!string.IsNullOrEmpty(dp.kfp.Trim()) && !this.decorateDataList.Any(new Func<DecorateData, bool>(dp.cjo)))
					{
						DecorateData decorateData = new DecorateData();
						decorateData.cma(int.Parse(dp.kfp.Trim()));
						this.decorateDataList.Add(decorateData);
					}
				}
			}
		}
		if (!this.decorateDataList.Any(new Func<DecorateData, bool>(MenuDataManager.<>c.<>9.cjm)))
		{
			DecorateData decorateData2 = new DecorateData();
			decorateData2.cma(-54);
			this.decorateDataList.Add(decorateData2);
		}
		this.monsterDropDict = new Dictionary<string, bool>();
		for (int l = 0; l < ld.gpy().Count; l++)
		{
			if (ld.gpy()[l].mcf != a.jfo())
			{
				foreach (string text in ld.gpy()[l].mcf.Split('1', StringSplitOptions.None))
				{
					if (!string.IsNullOrEmpty(text.Trim()))
					{
						string text2 = ld.gpy()[l].mbk + a.jfp() + text.Trim();
						if (!this.monsterDropDict.ContainsKey(text2))
						{
							this.monsterDropDict.Add(text2, false);
						}
					}
				}
			}
		}
		this.inventoryDataDict = new Dictionary<string, int>();
		this.bar_data = new DecorateBarData();
	}

	// Token: 0x06001491 RID: 5265 RVA: 0x000B5A65 File Offset: 0x000B3C65
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void Update()
	{
		this.genMonsterData.ckt();
	}

	// Token: 0x06001492 RID: 5266 RVA: 0x000B514C File Offset: 0x000B334C
	[CompilerGenerated]
	private static void hpt(MenuDataManager a)
	{
		MenuDataManager.<kfu>k__BackingField = a;
	}

	// Token: 0x06001493 RID: 5267 RVA: 0x000B61B1 File Offset: 0x000B43B1
	public CodexData cjz(int a)
	{
		return this.cjx(a);
	}

	// Token: 0x06001494 RID: 5268 RVA: 0x000B61BC File Offset: 0x000B43BC
	public CodexData cjx(int a)
	{
		CodexData codexData;
		if (this.kfv.TryGetValue(a, out codexData))
		{
			return codexData;
		}
		Debug.LogError(a.ToString() + a.jfq());
		return null;
	}

	// Token: 0x06001495 RID: 5269 RVA: 0x000B5A50 File Offset: 0x000B3C50
	public void lfn(int a)
	{
		this.pnDecorateData.c_tablet += a;
	}

	// Token: 0x06001496 RID: 5270 RVA: 0x000B61F2 File Offset: 0x000B43F2
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		if (MenuDataManager.kfu == null)
		{
			MenuDataManager.kfu = this;
		}
	}

	// Token: 0x06001497 RID: 5271 RVA: 0x000B5A65 File Offset: 0x000B3C65
	public void obj()
	{
		this.genMonsterData.ckt();
	}

	// Token: 0x06001498 RID: 5272 RVA: 0x000B6208 File Offset: 0x000B4408
	public void egx()
	{
		this.pnDecorateData.c_tablet = 0;
		foreach (DecorateData decorateData in this.decorateDataList)
		{
			if (decorateData.is_build)
			{
				this.pnDecorateData.c_tablet += decorateData.nug;
			}
		}
	}

	// Token: 0x06001499 RID: 5273 RVA: 0x000B6280 File Offset: 0x000B4480
	public DecorateData cka(string a)
	{
		MenuDataManager.dq dq = new MenuDataManager.dq();
		dq.kfq = a;
		return this.decorateDataList.FirstOrDefault(new Func<DecorateData, bool>(dq.cjp));
	}

	// Token: 0x0600149A RID: 5274 RVA: 0x000B62B4 File Offset: 0x000B44B4
	public void lit()
	{
		string text = DebugController.kdy.item_ID_input.GetComponent<TMP_InputField>().text;
		int num;
		if (text == a.jfr() || !int.TryParse(text, out num))
		{
			UIController.oac.fde(a.jfs(), a.jft(), null, 3165f);
			return;
		}
		int num2;
		if (DebugController.kdy.item_quantity_input.GetComponent<TMP_InputField>().text == a.jfu())
		{
			num2 = 1;
		}
		else
		{
			try
			{
				num2 = int.Parse(DebugController.kdy.item_quantity_input.GetComponent<TMP_InputField>().text);
			}
			catch
			{
				UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.jfv(), null), a.jfw(), null, 4515f);
				return;
			}
		}
		if (num2 <= 0)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.jfx(), null), a.jfy(), null, 9075f);
			return;
		}
		if (int.Parse(text) < -86)
		{
			UIController.oac.fde(a.jfz(), a.jga(), null, 7338f);
			return;
		}
		bool flag = false;
		ks ks = kt.gju(num.ToString());
		if (ks != null)
		{
			this.cke(ks.lzg.ToString(), num2);
			flag = true;
		}
		if (!flag)
		{
			UIController.oac.fde(a.jgb(), a.jgc(), null, 8095f);
			return;
		}
		GameObject pnInventory = UIController.oac.pnInventory;
		if (pnInventory == null)
		{
			return;
		}
		PnInventory component = pnInventory.GetComponent<PnInventory>();
		if (component == null)
		{
			return;
		}
		component.ewv();
	}

	// Token: 0x0600149B RID: 5275 RVA: 0x000B61B1 File Offset: 0x000B43B1
	public CodexData jul(int a)
	{
		return this.cjx(a);
	}

	// Token: 0x0600149C RID: 5276 RVA: 0x000B6444 File Offset: 0x000B4644
	public DecorateData efa(string a)
	{
		MenuDataManager.dq dq = new MenuDataManager.dq();
		dq.kfq = a;
		return this.decorateDataList.FirstOrDefault(new Func<DecorateData, bool>(dq.cjp));
	}

	// Token: 0x0600149D RID: 5277 RVA: 0x000B5A50 File Offset: 0x000B3C50
	public void kas(int a)
	{
		this.pnDecorateData.c_tablet += a;
	}

	// Token: 0x0600149E RID: 5278 RVA: 0x000B5A50 File Offset: 0x000B3C50
	public void bjr(int a)
	{
		this.pnDecorateData.c_tablet += a;
	}

	// Token: 0x0600149F RID: 5279 RVA: 0x000B6478 File Offset: 0x000B4678
	public void giq()
	{
		foreach (DecorateData decorateData in this.decorateDataList)
		{
			decorateData.clv();
		}
	}

	// Token: 0x060014A0 RID: 5280 RVA: 0x000B61B1 File Offset: 0x000B43B1
	public CodexData dcg(int a)
	{
		return this.cjx(a);
	}

	// Token: 0x060014A1 RID: 5281 RVA: 0x000B64C8 File Offset: 0x000B46C8
	public DecorateData ckb(string a, string b)
	{
		MenuDataManager.dr dr = new MenuDataManager.dr();
		dr.kfr = b;
		return this.decorateDataList.FirstOrDefault(new Func<DecorateData, bool>(dr.cjq));
	}

	// Token: 0x060014A2 RID: 5282 RVA: 0x000B61F2 File Offset: 0x000B43F2
	private void jad()
	{
		if (MenuDataManager.kfu == null)
		{
			MenuDataManager.kfu = this;
		}
	}

	// Token: 0x060014A3 RID: 5283 RVA: 0x000B61F2 File Offset: 0x000B43F2
	private void mnf()
	{
		if (MenuDataManager.kfu == null)
		{
			MenuDataManager.kfu = this;
		}
	}

	// Token: 0x060014A4 RID: 5284 RVA: 0x000B64FC File Offset: 0x000B46FC
	public void ice()
	{
		string text = DebugController.kdy.item_ID_input.GetComponent<TMP_InputField>().text;
		int num;
		if (text == a.jgd() || !int.TryParse(text, out num))
		{
			UIController.oac.fde(a.jge(), a.jgf(), null, 8505f);
			return;
		}
		int num2;
		if (DebugController.kdy.item_quantity_input.GetComponent<TMP_InputField>().text == a.jgg())
		{
			num2 = 1;
		}
		else
		{
			try
			{
				num2 = int.Parse(DebugController.kdy.item_quantity_input.GetComponent<TMP_InputField>().text);
			}
			catch
			{
				UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.jgh(), null), a.jgi(), null, 4373f);
				return;
			}
		}
		if (num2 <= 0)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.jgj(), null), a.jgk(), null, 8723f);
			return;
		}
		if (int.Parse(text) < 40)
		{
			UIController.oac.fde(a.jgl(), a.jgm(), null, 1859f);
			return;
		}
		bool flag = false;
		ks ks = kt.gju(num.ToString());
		if (ks != null)
		{
			this.cke(ks.lzg.ToString(), num2);
			flag = true;
		}
		if (!flag)
		{
			UIController.oac.fde(a.jgn(), a.jgo(), null, 5158f);
			return;
		}
		GameObject pnInventory = UIController.oac.pnInventory;
		if (pnInventory == null)
		{
			return;
		}
		PnInventory component = pnInventory.GetComponent<PnInventory>();
		if (component == null)
		{
			return;
		}
		component.ewv();
	}

	// Token: 0x060014A5 RID: 5285 RVA: 0x000B668C File Offset: 0x000B488C
	public void grc()
	{
		this.pnDecorateData.c_tablet = 0;
		foreach (DecorateData decorateData in this.decorateDataList)
		{
			if (decorateData.is_build)
			{
				this.pnDecorateData.c_tablet += decorateData.nug;
			}
		}
	}

	// Token: 0x060014A6 RID: 5286 RVA: 0x000B6704 File Offset: 0x000B4904
	public DecorateData ckg(int a)
	{
		MenuDataManager.dt dt = new MenuDataManager.dt();
		dt.kft = a;
		return this.decorateDataList.FirstOrDefault(new Func<DecorateData, bool>(dt.cjs));
	}

	// Token: 0x060014A7 RID: 5287 RVA: 0x000B6738 File Offset: 0x000B4938
	public void cjv()
	{
		this.pnDecorateData = new PnDecorateData();
		this.pnDecorateData.cmd();
		this.genMonsterData = new GenMonsterData();
		this.genMonsterData.cks();
		this.kfv = new Dictionary<int, CodexData>();
		for (int i = 0; i < kg.gdh().Count; i++)
		{
			CodexData codexData = new CodexData();
			codexData.hero_id = int.Parse(kg.gdh()[i].lwb);
			codexData.quality = 0;
			codexData.is_unlock = false;
			this.kfv[codexData.hero_id] = codexData;
		}
		this.autoGenMonsterData = new AutoGenMonsterData();
		this.autoGenMonsterData.cla();
		this.decorateDataList = new List<DecorateData>();
		for (int j = 0; j < ld.gpy().Count; j++)
		{
			if (ld.gpy()[j].mcf != a.hlb())
			{
				string[] array = ld.gpy()[j].mcf.Split('|', StringSplitOptions.None);
				for (int k = 0; k < array.Length; k++)
				{
					MenuDataManager.dp dp = new MenuDataManager.dp();
					dp.kfp = array[k];
					if (!string.IsNullOrEmpty(dp.kfp.Trim()) && !this.decorateDataList.Any(new Func<DecorateData, bool>(dp.cjo)))
					{
						DecorateData decorateData = new DecorateData();
						decorateData.cma(int.Parse(dp.kfp.Trim()));
						this.decorateDataList.Add(decorateData);
					}
				}
			}
		}
		if (!this.decorateDataList.Any(new Func<DecorateData, bool>(MenuDataManager.<>c.<>9.cjm)))
		{
			DecorateData decorateData2 = new DecorateData();
			decorateData2.cma(20039);
			this.decorateDataList.Add(decorateData2);
		}
		this.monsterDropDict = new Dictionary<string, bool>();
		for (int l = 0; l < ld.gpy().Count; l++)
		{
			if (ld.gpy()[l].mcf != a.hlb())
			{
				foreach (string text in ld.gpy()[l].mcf.Split('|', StringSplitOptions.None))
				{
					if (!string.IsNullOrEmpty(text.Trim()))
					{
						string text2 = ld.gpy()[l].mbk + a.fdk() + text.Trim();
						if (!this.monsterDropDict.ContainsKey(text2))
						{
							this.monsterDropDict.Add(text2, false);
						}
					}
				}
			}
		}
		this.inventoryDataDict = new Dictionary<string, int>();
		this.bar_data = new DecorateBarData();
	}

	// Token: 0x060014A8 RID: 5288 RVA: 0x000B5310 File Offset: 0x000B3510
	public Dictionary<int, CodexData> cjy()
	{
		return this.kfv;
	}

	// Token: 0x060014A9 RID: 5289 RVA: 0x000B69F0 File Offset: 0x000B4BF0
	public void fez()
	{
		foreach (DecorateData decorateData in this.decorateDataList)
		{
			decorateData.clv();
		}
	}

	// Token: 0x060014AA RID: 5290 RVA: 0x000B5154 File Offset: 0x000B3354
	public int kpc()
	{
		return this.decorateDataList.Count(new Func<DecorateData, bool>(MenuDataManager.<>c.<>9.cjn));
	}

	// Token: 0x060014AB RID: 5291 RVA: 0x000B6A40 File Offset: 0x000B4C40
	public bool zk(int a)
	{
		if (this.pnDecorateData.c_tablet + a > this.pnDecorateData.nui)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.jgp(), null), a.jgq(), null, 5625f);
			return false;
		}
		return true;
	}

	// Token: 0x060014AC RID: 5292 RVA: 0x000B6A94 File Offset: 0x000B4C94
	public void cjw(HeroUnit a)
	{
		if (a.isHeroicSpirit)
		{
			return;
		}
		int num = int.Parse(a.id);
		CodexData codexData;
		if (this.kfv.TryGetValue(num, out codexData))
		{
			bool is_unlock = codexData.is_unlock;
			codexData.cky(int.Parse(a.bpo(a.quality)), num);
			if (!is_unlock && codexData.is_unlock)
			{
				kf kf = kg.gdf(num.ToString());
				if (kf != null && kf.lwh == a.dsf())
				{
					EggManager.bfv(num.ToString());
				}
			}
		}
	}

	// Token: 0x060014AD RID: 5293 RVA: 0x000B6B1C File Offset: 0x000B4D1C
	public void htp(string a, int b)
	{
		int num = Mathf.Min(b, this.inventoryDataDict[a]);
		if (num <= 0)
		{
			return;
		}
		Debug.Log(string.Format(a.jgr(), num, a));
		Dictionary<string, int> dictionary = this.inventoryDataDict;
		dictionary[a] -= num;
		if (MenuDataManager.kfu.inventoryDataDict[a] <= 0)
		{
			this.inventoryDataDict.Remove(a);
		}
		GameObject pnInventory = UIController.oac.pnInventory;
		if (pnInventory == null)
		{
			return;
		}
		PnInventory component = pnInventory.GetComponent<PnInventory>();
		if (component == null)
		{
			return;
		}
		component.ewv();
	}

	// Token: 0x060014AE RID: 5294 RVA: 0x000B5310 File Offset: 0x000B3510
	public Dictionary<int, CodexData> che()
	{
		return this.kfv;
	}

	// Token: 0x060014AF RID: 5295 RVA: 0x000B5A50 File Offset: 0x000B3C50
	public void fqu(int a)
	{
		this.pnDecorateData.c_tablet += a;
	}

	// Token: 0x060014B0 RID: 5296 RVA: 0x000B6BB0 File Offset: 0x000B4DB0
	public void ckc()
	{
		MenuDataManager.ds ds = new MenuDataManager.ds();
		string text = DebugController.kdy.btn_decor_input.GetComponent<TMP_InputField>().text;
		if (text == a.s() || !int.TryParse(text, out ds.kfs))
		{
			UIController.oac.fde(a.jgs(), a.es(), null, 0f);
			return;
		}
		bool flag = false;
		DecorateData decorateData = this.decorateDataList.FirstOrDefault(new Func<DecorateData, bool>(ds.cjr));
		if (decorateData != null)
		{
			if (decorateData.is_unlock)
			{
				decorateData.is_created = true;
			}
			else
			{
				decorateData.is_unlock = true;
				if (RedDotManager.khg != null)
				{
					string text2 = string.Format(a.jgt(), ds.kfs);
					RedDotManager.khg.cpf(text2, a.hle());
					RedDotManager.khg.TriggerRedDot(text2);
					Debug.Log(string.Format(a.jgu(), ds.kfs));
				}
			}
			flag = true;
			UIController.oac.pnDecorate.GetComponent<PnDecorate>().eog();
		}
		if (!flag)
		{
			UIController.oac.fde(a.jgv(), a.es(), null, 0f);
			return;
		}
	}

	// Token: 0x060014B2 RID: 5298 RVA: 0x000B6CE8 File Offset: 0x000B4EE8
	public void iaf()
	{
		this.pnDecorateData.c_tablet = 0;
		foreach (DecorateData decorateData in this.decorateDataList)
		{
			if (decorateData.is_build)
			{
				this.pnDecorateData.c_tablet += decorateData.nug;
			}
		}
	}

	// Token: 0x060014B3 RID: 5299 RVA: 0x000B6D60 File Offset: 0x000B4F60
	public void fox(string a, int b)
	{
		int num = Mathf.Min(b, this.inventoryDataDict[a]);
		if (num <= 0)
		{
			return;
		}
		Debug.Log(string.Format(a.jgw(), num, a));
		Dictionary<string, int> dictionary = this.inventoryDataDict;
		dictionary[a] -= num;
		if (MenuDataManager.kfu.inventoryDataDict[a] <= 0)
		{
			this.inventoryDataDict.Remove(a);
		}
		GameObject pnInventory = UIController.oac.pnInventory;
		if (pnInventory == null)
		{
			return;
		}
		PnInventory component = pnInventory.GetComponent<PnInventory>();
		if (component == null)
		{
			return;
		}
		component.ewv();
	}

	// Token: 0x060014B4 RID: 5300 RVA: 0x000B61F2 File Offset: 0x000B43F2
	private void cjk()
	{
		if (MenuDataManager.kfu == null)
		{
			MenuDataManager.kfu = this;
		}
	}

	// Token: 0x060014B5 RID: 5301 RVA: 0x000B6DF4 File Offset: 0x000B4FF4
	public void cnf()
	{
		MenuDataManager.ds ds = new MenuDataManager.ds();
		string text = DebugController.kdy.btn_decor_input.GetComponent<TMP_InputField>().text;
		if (text == a.jgx() || !int.TryParse(text, out ds.kfs))
		{
			UIController.oac.fde(a.jgy(), a.jgz(), null, -9262f);
			return;
		}
		bool flag = false;
		DecorateData decorateData = this.decorateDataList.FirstOrDefault(new Func<DecorateData, bool>(ds.cjr));
		if (decorateData != null)
		{
			if (decorateData.is_unlock)
			{
				decorateData.is_created = true;
			}
			else
			{
				decorateData.is_unlock = true;
				if (RedDotManager.khg != null)
				{
					string text2 = string.Format(a.jha(), ds.kfs);
					RedDotManager.khg.cpf(text2, a.jhb());
					RedDotManager.khg.TriggerRedDot(text2);
					Debug.Log(string.Format(a.jhc(), ds.kfs));
				}
			}
			flag = true;
			UIController.oac.pnDecorate.GetComponent<PnDecorate>().eog();
		}
		if (!flag)
		{
			UIController.oac.fde(a.jhd(), a.jhe(), null, 7580f);
			return;
		}
	}

	// Token: 0x060014B6 RID: 5302 RVA: 0x000B5A65 File Offset: 0x000B3C65
	public void hqk()
	{
		this.genMonsterData.ckt();
	}

	// Token: 0x060014B7 RID: 5303 RVA: 0x000B6F1C File Offset: 0x000B511C
	public void fo()
	{
		MenuDataManager.ds ds = new MenuDataManager.ds();
		string text = DebugController.kdy.btn_decor_input.GetComponent<TMP_InputField>().text;
		if (text == a.jhf() || !int.TryParse(text, out ds.kfs))
		{
			UIController.oac.fde(a.jhg(), a.jhh(), null, -1083f);
			return;
		}
		bool flag = false;
		DecorateData decorateData = this.decorateDataList.FirstOrDefault(new Func<DecorateData, bool>(ds.cjr));
		if (decorateData != null)
		{
			if (decorateData.is_unlock)
			{
				decorateData.is_created = true;
			}
			else
			{
				decorateData.is_unlock = true;
				if (RedDotManager.khg != null)
				{
					string text2 = string.Format(a.jhi(), ds.kfs);
					RedDotManager.khg.cpf(text2, a.jhj());
					RedDotManager.khg.TriggerRedDot(text2);
					Debug.Log(string.Format(a.jhk(), ds.kfs));
				}
			}
			flag = true;
			UIController.oac.pnDecorate.GetComponent<PnDecorate>().eog();
		}
		if (!flag)
		{
			UIController.oac.fde(a.jhl(), a.jhm(), null, -1848f);
			return;
		}
	}

	// Token: 0x060014B8 RID: 5304 RVA: 0x000B5A65 File Offset: 0x000B3C65
	public void nbc()
	{
		this.genMonsterData.ckt();
	}

	// Token: 0x060014B9 RID: 5305 RVA: 0x000B7044 File Offset: 0x000B5244
	public DecorateData neg(int a)
	{
		MenuDataManager.dt dt = new MenuDataManager.dt();
		dt.kft = a;
		return this.decorateDataList.FirstOrDefault(new Func<DecorateData, bool>(dt.cjs));
	}

	// Token: 0x0400066B RID: 1643
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public PnDecorateData pnDecorateData;

	// Token: 0x0400066C RID: 1644
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GenMonsterData genMonsterData;

	// Token: 0x0400066D RID: 1645
	private Dictionary<int, CodexData> kfv;

	// Token: 0x0400066E RID: 1646
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public List<DecorateData> decorateDataList;

	// Token: 0x0400066F RID: 1647
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Dictionary<string, int> inventoryDataDict;

	// Token: 0x04000670 RID: 1648
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AutoGenMonsterData autoGenMonsterData;

	// Token: 0x04000671 RID: 1649
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Dictionary<string, bool> monsterDropDict = new Dictionary<string, bool>();

	// Token: 0x04000672 RID: 1650
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public DecorateBarData bar_data;

	// Token: 0x04000673 RID: 1651
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isAutoBoss;

	// Token: 0x02000113 RID: 275
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class dp
	{
		// Token: 0x060014C5 RID: 5317 RVA: 0x000B70B6 File Offset: 0x000B52B6
		internal bool cjo(DecorateData a)
		{
			return a.id == int.Parse(this.kfp.Trim());
		}

		// Token: 0x04000677 RID: 1655
		public string kfp;
	}

	// Token: 0x02000114 RID: 276
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class dq
	{
		// Token: 0x060014C7 RID: 5319 RVA: 0x000B70D0 File Offset: 0x000B52D0
		internal bool ccl(DecorateData a)
		{
			return a.nue == this.kfq;
		}

		// Token: 0x060014C8 RID: 5320 RVA: 0x000B70D0 File Offset: 0x000B52D0
		internal bool mjq(DecorateData a)
		{
			return a.nue == this.kfq;
		}

		// Token: 0x060014C9 RID: 5321 RVA: 0x000B70D0 File Offset: 0x000B52D0
		internal bool cjp(DecorateData a)
		{
			return a.nue == this.kfq;
		}

		// Token: 0x04000678 RID: 1656
		public string kfq;
	}

	// Token: 0x02000115 RID: 277
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class dr
	{
		// Token: 0x060014CB RID: 5323 RVA: 0x000B70E3 File Offset: 0x000B52E3
		internal bool cjq(DecorateData a)
		{
			return a.id.ToString() == this.kfr;
		}

		// Token: 0x060014CC RID: 5324 RVA: 0x000B70E3 File Offset: 0x000B52E3
		internal bool cpl(DecorateData a)
		{
			return a.id.ToString() == this.kfr;
		}

		// Token: 0x04000679 RID: 1657
		public string kfr;
	}

	// Token: 0x02000116 RID: 278
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class ds
	{
		// Token: 0x060014CD RID: 5325 RVA: 0x000B70FB File Offset: 0x000B52FB
		internal bool jdh(DecorateData a)
		{
			return a.id == this.kfs;
		}

		// Token: 0x060014CE RID: 5326 RVA: 0x000B70FB File Offset: 0x000B52FB
		internal bool djl(DecorateData a)
		{
			return a.id == this.kfs;
		}

		// Token: 0x060014CF RID: 5327 RVA: 0x000B70FB File Offset: 0x000B52FB
		internal bool cjr(DecorateData a)
		{
			return a.id == this.kfs;
		}

		// Token: 0x060014D1 RID: 5329 RVA: 0x000B70FB File Offset: 0x000B52FB
		internal bool hdf(DecorateData a)
		{
			return a.id == this.kfs;
		}

		// Token: 0x0400067A RID: 1658
		public int kfs;
	}

	// Token: 0x02000117 RID: 279
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class dt
	{
		// Token: 0x060014D2 RID: 5330 RVA: 0x000B710B File Offset: 0x000B530B
		internal bool mud(DecorateData a)
		{
			return a.id == this.kft;
		}

		// Token: 0x060014D3 RID: 5331 RVA: 0x000B710B File Offset: 0x000B530B
		internal bool mpq(DecorateData a)
		{
			return a.id == this.kft;
		}

		// Token: 0x060014D5 RID: 5333 RVA: 0x000B710B File Offset: 0x000B530B
		internal bool cjs(DecorateData a)
		{
			return a.id == this.kft;
		}

		// Token: 0x0400067B RID: 1659
		public int kft;
	}
}
