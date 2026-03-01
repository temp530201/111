using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Token: 0x0200023B RID: 571
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class PnInventory : MonoBehaviour
{
	// Token: 0x06002F5F RID: 12127 RVA: 0x00176640 File Offset: 0x00174840
	private void fcx()
	{
		Dictionary<string, int> inventoryDataDict = MenuDataManager.kfu.inventoryDataDict;
		this.liv.Clear();
		foreach (KeyValuePair<string, int> keyValuePair in inventoryDataDict)
		{
			this.liv[keyValuePair.Key] = keyValuePair.Value;
		}
	}

	// Token: 0x06002F60 RID: 12128 RVA: 0x001766B4 File Offset: 0x001748B4
	private void ode()
	{
		foreach (object obj in this.content)
		{
			global::UnityEngine.Object.Destroy(((Transform)obj).gameObject);
		}
		this.liu.Clear();
		this.lit = null;
		this.liv.Clear();
		foreach (KeyValuePair<string, int> keyValuePair in MenuDataManager.kfu.inventoryDataDict)
		{
			this.ewz(keyValuePair.Key);
		}
		Debug.Log(string.Format(a.war(), this.liu.Count));
	}

	// Token: 0x06002F61 RID: 12129 RVA: 0x00176798 File Offset: 0x00174998
	private int hwd(float a)
	{
		if (a < 479f)
		{
			return 1;
		}
		if (a < 9719f)
		{
			return 5;
		}
		if (a < -1746f)
		{
			return -71;
		}
		if (a < -5028f)
		{
			return -32;
		}
		return -11;
	}

	// Token: 0x06002F62 RID: 12130 RVA: 0x001767C8 File Offset: 0x001749C8
	public void fe()
	{
		foreach (BarInventoryItem barInventoryItem in this.liu)
		{
			if (barInventoryItem != null)
			{
				barInventoryItem.efi();
			}
		}
		this.exm();
	}

	// Token: 0x06002F63 RID: 12131 RVA: 0x0017682C File Offset: 0x00174A2C
	private void csb()
	{
		this.ljd = true;
		this.lje = Time.time;
		this.ljf = Time.time;
	}

	// Token: 0x06002F64 RID: 12132 RVA: 0x0017684C File Offset: 0x00174A4C
	private void dpp()
	{
		Dictionary<string, int> inventoryDataDict = MenuDataManager.kfu.inventoryDataDict;
		this.liv.Clear();
		foreach (KeyValuePair<string, int> keyValuePair in inventoryDataDict)
		{
			this.liv[keyValuePair.Key] = keyValuePair.Value;
		}
	}

	// Token: 0x06002F65 RID: 12133 RVA: 0x001768C0 File Offset: 0x00174AC0
	private void eio()
	{
		Dictionary<string, int> inventoryDataDict = MenuDataManager.kfu.inventoryDataDict;
		this.liv.Clear();
		foreach (KeyValuePair<string, int> keyValuePair in inventoryDataDict)
		{
			this.liv[keyValuePair.Key] = keyValuePair.Value;
		}
	}

	// Token: 0x06002F66 RID: 12134 RVA: 0x00176934 File Offset: 0x00174B34
	public void ihx()
	{
		base.gameObject.SetActive(true);
		this.ewv();
	}

	// Token: 0x06002F67 RID: 12135 RVA: 0x00176948 File Offset: 0x00174B48
	private void exb()
	{
		this.liw = true;
		this.lix = Time.time;
		this.liy = Time.time;
	}

	// Token: 0x06002F68 RID: 12136 RVA: 0x00176934 File Offset: 0x00174B34
	public void ewu()
	{
		base.gameObject.SetActive(true);
		this.ewv();
	}

	// Token: 0x06002F69 RID: 12137 RVA: 0x00176967 File Offset: 0x00174B67
	public void lal()
	{
		this.ewy();
	}

	// Token: 0x06002F6A RID: 12138 RVA: 0x0017696F File Offset: 0x00174B6F
	public void exi()
	{
		if (!this.ljd)
		{
			this.exj(1);
		}
	}

	// Token: 0x06002F6B RID: 12139 RVA: 0x00176934 File Offset: 0x00174B34
	public void oou()
	{
		base.gameObject.SetActive(true);
		this.ewv();
	}

	// Token: 0x06002F6C RID: 12140 RVA: 0x00176980 File Offset: 0x00174B80
	private int fpc(float a)
	{
		if (a < 8539f)
		{
			return 1;
		}
		if (a < 5711f)
		{
			return 5;
		}
		if (a < -5896f)
		{
			return -10;
		}
		if (a < -7436f)
		{
			return -52;
		}
		return 76;
	}

	// Token: 0x06002F6D RID: 12141 RVA: 0x001769B0 File Offset: 0x00174BB0
	private void ewz(string a)
	{
		BarInventoryItem component = global::UnityEngine.Object.Instantiate<GameObject>(this.inventory_item_prefab, this.content).GetComponent<BarInventoryItem>();
		component.itemID = a;
		component.parentInventory = this;
		component.efh();
		component.efi();
		this.liu.Add(component);
		Dictionary<string, int> inventoryDataDict = MenuDataManager.kfu.inventoryDataDict;
		if (inventoryDataDict.ContainsKey(a))
		{
			this.liv[a] = inventoryDataDict[a];
		}
	}

	// Token: 0x06002F6E RID: 12142 RVA: 0x00176A24 File Offset: 0x00174C24
	private void exe(int a)
	{
		int num = (int)TownMng.kli.nvn;
		int num2 = 10 * a;
		if (num < num2)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lpw(), null), a.es(), null, 0f);
			return;
		}
		if (TownMng.kli.dbe(a.bis(), num2, a.s()))
		{
			TownMng.kli.AddCoin(30000 * a);
			Debug.Log(string.Format(a.was(), num2, 30000 * a));
		}
	}

	// Token: 0x06002F6F RID: 12143 RVA: 0x0017682C File Offset: 0x00174A2C
	private void exg()
	{
		this.ljd = true;
		this.lje = Time.time;
		this.ljf = Time.time;
	}

	// Token: 0x06002F70 RID: 12144 RVA: 0x00176AB8 File Offset: 0x00174CB8
	private void mwi(int a)
	{
		int num = (int)TownMng.kli.nvn;
		int num2 = -97 * a;
		if (num < num2)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.wat(), null), a.wau(), null, -1950f);
			return;
		}
		if (TownMng.kli.dbe(a.wav(), num2, a.waw()))
		{
			TownMng.kli.AddCoin(37 * a);
			Debug.Log(string.Format(a.wax(), num2, -70 * a));
		}
	}

	// Token: 0x06002F71 RID: 12145 RVA: 0x00176B46 File Offset: 0x00174D46
	private void cfh()
	{
		this.liw = false;
	}

	// Token: 0x06002F72 RID: 12146 RVA: 0x00176B50 File Offset: 0x00174D50
	private void exj(int a)
	{
		if (TownMng.kli.altar == null)
		{
			Debug.LogError(a.way());
			return;
		}
		AltarController component = TownMng.kli.altar.GetComponent<AltarController>();
		if (component == null || component.altarUnit == null)
		{
			Debug.LogError(a.waz());
			return;
		}
		AltarUnit altarUnit = component.altarUnit;
		if (altarUnit.current_rite_count >= altarUnit.npe)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.wba(), null), a.es(), null, 0f);
			return;
		}
		int num = altarUnit.npe - altarUnit.current_rite_count;
		int num2 = Mathf.Min(a, num);
		int num3 = (int)TownMng.kli.nvn;
		int num4 = 10 * num2;
		if (num3 < num4)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.lpw(), null), a.es(), null, 0f);
			return;
		}
		if (TownMng.kli.dbe(a.bis(), num4, a.s()))
		{
			for (int i = 0; i < num2; i++)
			{
				altarUnit.zx();
			}
			Debug.Log(string.Format(a.wbb(), new object[] { num4, num2, altarUnit.current_rite_count, altarUnit.npe }));
			if (UIController.oac.pnAltarRite != null)
			{
				PnAltarRite component2 = UIController.oac.pnAltarRite.GetComponent<PnAltarRite>();
				if (component2 == null)
				{
					return;
				}
				component2.uy();
			}
		}
	}

	// Token: 0x06002F73 RID: 12147 RVA: 0x00176CDC File Offset: 0x00174EDC
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void init()
	{
		this.ewv();
		if (this.btn_exchange_coin != null)
		{
			this.btn_exchange_coin.onClick.AddListener(new UnityAction(this.exd));
			InfoMouseEvent infoMouseEvent = this.btn_exchange_coin.GetComponent<InfoMouseEvent>();
			if (infoMouseEvent == null)
			{
				infoMouseEvent = this.btn_exchange_coin.gameObject.AddComponent<InfoMouseEvent>();
			}
			infoMouseEvent.OnPointerDownChanged += this.exb;
			infoMouseEvent.OnPointerUpChanged += this.exc;
			infoMouseEvent.OnExitChanged += this.exc;
		}
		if (this.btn_exchange_rite != null)
		{
			this.btn_exchange_rite.onClick.AddListener(new UnityAction(this.exi));
			InfoMouseEvent infoMouseEvent2 = this.btn_exchange_rite.GetComponent<InfoMouseEvent>();
			if (infoMouseEvent2 == null)
			{
				infoMouseEvent2 = this.btn_exchange_rite.gameObject.AddComponent<InfoMouseEvent>();
			}
			infoMouseEvent2.OnPointerDownChanged += this.exg;
			infoMouseEvent2.OnPointerUpChanged += this.exh;
			infoMouseEvent2.OnExitChanged += this.exh;
		}
	}

	// Token: 0x06002F74 RID: 12148 RVA: 0x00176DFC File Offset: 0x00174FFC
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		if (this.liw)
		{
			float num = Time.time - this.lix;
			if (num >= this.liz)
			{
				int num2 = this.exf(num);
				if (Time.time - this.liy >= this.lja)
				{
					this.liy = Time.time;
					this.exe(num2);
				}
			}
		}
		if (this.ljd)
		{
			float num3 = Time.time - this.lje;
			if (num3 >= this.liz)
			{
				int num4 = this.exk(num3);
				if (Time.time - this.ljf >= this.lja)
				{
					this.ljf = Time.time;
					this.exj(num4);
				}
			}
		}
	}

	// Token: 0x06002F75 RID: 12149 RVA: 0x00176EA4 File Offset: 0x001750A4
	private void chw()
	{
		Dictionary<string, int> inventoryDataDict = MenuDataManager.kfu.inventoryDataDict;
		foreach (BarInventoryItem barInventoryItem in this.liu)
		{
			if (!(barInventoryItem == null))
			{
				string itemID = barInventoryItem.itemID;
				if (inventoryDataDict.ContainsKey(itemID))
				{
					int num = inventoryDataDict[itemID];
					if (!this.liv.ContainsKey(itemID) || this.liv[itemID] != num)
					{
						barInventoryItem.efi();
						this.liv[itemID] = num;
					}
				}
			}
		}
	}

	// Token: 0x06002F76 RID: 12150 RVA: 0x00176F50 File Offset: 0x00175150
	private void ewy()
	{
		Dictionary<string, int> inventoryDataDict = MenuDataManager.kfu.inventoryDataDict;
		List<BarInventoryItem> list = new List<BarInventoryItem>();
		foreach (BarInventoryItem barInventoryItem in this.liu)
		{
			if (barInventoryItem == null || !inventoryDataDict.ContainsKey(barInventoryItem.itemID))
			{
				list.Add(barInventoryItem);
			}
		}
		foreach (BarInventoryItem barInventoryItem2 in list)
		{
			if (barInventoryItem2 != null)
			{
				if (this.lit == barInventoryItem2)
				{
					this.lit = null;
				}
				this.liu.Remove(barInventoryItem2);
				global::UnityEngine.Object.Destroy(barInventoryItem2.gameObject);
			}
		}
		using (Dictionary<string, int>.Enumerator enumerator2 = inventoryDataDict.GetEnumerator())
		{
			while (enumerator2.MoveNext())
			{
				PnInventory.ih ih = new PnInventory.ih();
				ih.lis = enumerator2.Current;
				if (!this.liu.Exists(new Predicate<BarInventoryItem>(ih.ewr)))
				{
					this.ewz(ih.lis.Key);
				}
			}
		}
		this.exa();
	}

	// Token: 0x06002F77 RID: 12151 RVA: 0x001770B4 File Offset: 0x001752B4
	private void jue()
	{
		foreach (object obj in this.content)
		{
			global::UnityEngine.Object.Destroy(((Transform)obj).gameObject);
		}
		this.liu.Clear();
		this.lit = null;
		this.liv.Clear();
		foreach (KeyValuePair<string, int> keyValuePair in MenuDataManager.kfu.inventoryDataDict)
		{
			this.ewz(keyValuePair.Key);
		}
		Debug.Log(string.Format(a.wbc(), this.liu.Count));
	}

	// Token: 0x06002F78 RID: 12152 RVA: 0x00177198 File Offset: 0x00175398
	public void hxp()
	{
		foreach (BarInventoryItem barInventoryItem in this.liu)
		{
			if (barInventoryItem != null)
			{
				barInventoryItem.efi();
			}
		}
		this.exm();
	}

	// Token: 0x06002F79 RID: 12153 RVA: 0x001771FC File Offset: 0x001753FC
	public void ijd()
	{
		if (this.lit != null)
		{
			this.lit.efk();
		}
		this.lit = null;
	}

	// Token: 0x06002F7A RID: 12154 RVA: 0x0017721E File Offset: 0x0017541E
	public void jqa(BarInventoryItem a)
	{
		if (this.lit != null && this.lit != a)
		{
			this.lit.efk();
		}
		this.lit = a;
	}

	// Token: 0x06002F7B RID: 12155 RVA: 0x00176934 File Offset: 0x00174B34
	public void lyo()
	{
		base.gameObject.SetActive(true);
		this.ewv();
	}

	// Token: 0x06002F7C RID: 12156 RVA: 0x0017724E File Offset: 0x0017544E
	public void exd()
	{
		if (!this.liw)
		{
			this.exe(1);
		}
	}

	// Token: 0x06002F7D RID: 12157 RVA: 0x00177260 File Offset: 0x00175460
	private void juo()
	{
		Dictionary<string, int> inventoryDataDict = MenuDataManager.kfu.inventoryDataDict;
		foreach (BarInventoryItem barInventoryItem in this.liu)
		{
			if (!(barInventoryItem == null))
			{
				string itemID = barInventoryItem.itemID;
				if (inventoryDataDict.ContainsKey(itemID))
				{
					int num = inventoryDataDict[itemID];
					if (!this.liv.ContainsKey(itemID) || this.liv[itemID] != num)
					{
						barInventoryItem.efi();
						this.liv[itemID] = num;
					}
				}
			}
		}
	}

	// Token: 0x06002F7E RID: 12158 RVA: 0x0017730C File Offset: 0x0017550C
	private void cqu(string a)
	{
		BarInventoryItem component = global::UnityEngine.Object.Instantiate<GameObject>(this.inventory_item_prefab, this.content).GetComponent<BarInventoryItem>();
		component.itemID = a;
		component.parentInventory = this;
		component.efh();
		component.efi();
		this.liu.Add(component);
		Dictionary<string, int> inventoryDataDict = MenuDataManager.kfu.inventoryDataDict;
		if (inventoryDataDict.ContainsKey(a))
		{
			this.liv[a] = inventoryDataDict[a];
		}
	}

	// Token: 0x06002F7F RID: 12159 RVA: 0x00176B46 File Offset: 0x00174D46
	private void bnf()
	{
		this.liw = false;
	}

	// Token: 0x06002F80 RID: 12160 RVA: 0x00177380 File Offset: 0x00175580
	private void exa()
	{
		Dictionary<string, int> inventoryDataDict = MenuDataManager.kfu.inventoryDataDict;
		foreach (BarInventoryItem barInventoryItem in this.liu)
		{
			if (!(barInventoryItem == null))
			{
				string itemID = barInventoryItem.itemID;
				if (inventoryDataDict.ContainsKey(itemID))
				{
					int num = inventoryDataDict[itemID];
					if (!this.liv.ContainsKey(itemID) || this.liv[itemID] != num)
					{
						barInventoryItem.efi();
						this.liv[itemID] = num;
					}
				}
			}
		}
	}

	// Token: 0x06002F81 RID: 12161 RVA: 0x0017742C File Offset: 0x0017562C
	public void oec()
	{
		this.ewv();
		if (this.btn_exchange_coin != null)
		{
			this.btn_exchange_coin.onClick.AddListener(new UnityAction(this.exd));
			InfoMouseEvent infoMouseEvent = this.btn_exchange_coin.GetComponent<InfoMouseEvent>();
			if (infoMouseEvent == null)
			{
				infoMouseEvent = this.btn_exchange_coin.gameObject.AddComponent<InfoMouseEvent>();
			}
			infoMouseEvent.OnPointerDownChanged += this.exb;
			infoMouseEvent.OnPointerUpChanged += this.exc;
			infoMouseEvent.OnExitChanged += this.exc;
		}
		if (this.btn_exchange_rite != null)
		{
			this.btn_exchange_rite.onClick.AddListener(new UnityAction(this.exi));
			InfoMouseEvent infoMouseEvent2 = this.btn_exchange_rite.GetComponent<InfoMouseEvent>();
			if (infoMouseEvent2 == null)
			{
				infoMouseEvent2 = this.btn_exchange_rite.gameObject.AddComponent<InfoMouseEvent>();
			}
			infoMouseEvent2.OnPointerDownChanged += this.exg;
			infoMouseEvent2.OnPointerUpChanged += this.exh;
			infoMouseEvent2.OnExitChanged += this.exh;
		}
	}

	// Token: 0x06002F82 RID: 12162 RVA: 0x0017724E File Offset: 0x0017544E
	public void dtf()
	{
		if (!this.liw)
		{
			this.exe(1);
		}
	}

	// Token: 0x06002F83 RID: 12163 RVA: 0x0017754C File Offset: 0x0017574C
	private void jch(int a)
	{
		int num = (int)TownMng.kli.nvn;
		int num2 = -50 * a;
		if (num < num2)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.wbd(), null), a.wbe(), null, 8978f);
			return;
		}
		if (TownMng.kli.dbe(a.wbf(), num2, a.wbg()))
		{
			TownMng.kli.AddCoin(-48 * a);
			Debug.Log(string.Format(a.wbh(), num2, -94 * a));
		}
	}

	// Token: 0x06002F84 RID: 12164 RVA: 0x001775DC File Offset: 0x001757DC
	private void mjx()
	{
		foreach (object obj in this.content)
		{
			global::UnityEngine.Object.Destroy(((Transform)obj).gameObject);
		}
		this.liu.Clear();
		this.lit = null;
		this.liv.Clear();
		foreach (KeyValuePair<string, int> keyValuePair in MenuDataManager.kfu.inventoryDataDict)
		{
			this.ewz(keyValuePair.Key);
		}
		Debug.Log(string.Format(a.wbi(), this.liu.Count));
	}

	// Token: 0x06002F85 RID: 12165 RVA: 0x00176948 File Offset: 0x00174B48
	private void gub()
	{
		this.liw = true;
		this.lix = Time.time;
		this.liy = Time.time;
	}

	// Token: 0x06002F86 RID: 12166 RVA: 0x001776C0 File Offset: 0x001758C0
	public void kfb()
	{
		foreach (BarInventoryItem barInventoryItem in this.liu)
		{
			if (barInventoryItem != null)
			{
				barInventoryItem.efi();
			}
		}
		this.exm();
	}

	// Token: 0x06002F87 RID: 12167 RVA: 0x001771FC File Offset: 0x001753FC
	public void nsp()
	{
		if (this.lit != null)
		{
			this.lit.efk();
		}
		this.lit = null;
	}

	// Token: 0x06002F88 RID: 12168 RVA: 0x00176967 File Offset: 0x00174B67
	public void ltv()
	{
		this.ewy();
	}

	// Token: 0x06002F89 RID: 12169 RVA: 0x001771FC File Offset: 0x001753FC
	public void ewt()
	{
		if (this.lit != null)
		{
			this.lit.efk();
		}
		this.lit = null;
	}

	// Token: 0x06002F8A RID: 12170 RVA: 0x00177724 File Offset: 0x00175924
	private void ldy(string a)
	{
		BarInventoryItem component = global::UnityEngine.Object.Instantiate<GameObject>(this.inventory_item_prefab, this.content).GetComponent<BarInventoryItem>();
		component.itemID = a;
		component.parentInventory = this;
		component.efh();
		component.efi();
		this.liu.Add(component);
		Dictionary<string, int> inventoryDataDict = MenuDataManager.kfu.inventoryDataDict;
		if (inventoryDataDict.ContainsKey(a))
		{
			this.liv[a] = inventoryDataDict[a];
		}
	}

	// Token: 0x06002F8B RID: 12171 RVA: 0x00176B46 File Offset: 0x00174D46
	private void mfy()
	{
		this.liw = false;
	}

	// Token: 0x06002F8C RID: 12172 RVA: 0x0017721E File Offset: 0x0017541E
	public void oox(BarInventoryItem a)
	{
		if (this.lit != null && this.lit != a)
		{
			this.lit.efk();
		}
		this.lit = a;
	}

	// Token: 0x06002F8D RID: 12173 RVA: 0x00177795 File Offset: 0x00175995
	private int exk(float a)
	{
		if (a < 1f)
		{
			return 1;
		}
		if (a < 2f)
		{
			return 5;
		}
		if (a < 4f)
		{
			return 10;
		}
		if (a < 6f)
		{
			return 20;
		}
		return 50;
	}

	// Token: 0x06002F8F RID: 12175 RVA: 0x00176948 File Offset: 0x00174B48
	private void hyy()
	{
		this.liw = true;
		this.lix = Time.time;
		this.liy = Time.time;
	}

	// Token: 0x06002F90 RID: 12176 RVA: 0x001777F8 File Offset: 0x001759F8
	private void mst(int a)
	{
		if (TownMng.kli.altar == null)
		{
			Debug.LogError(a.wbj());
			return;
		}
		AltarController component = TownMng.kli.altar.GetComponent<AltarController>();
		if (component == null || component.altarUnit == null)
		{
			Debug.LogError(a.wbk());
			return;
		}
		AltarUnit altarUnit = component.altarUnit;
		if (altarUnit.current_rite_count >= altarUnit.npe)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.wbl(), null), a.wbm(), null, 4132f);
			return;
		}
		int num = altarUnit.npe - altarUnit.current_rite_count;
		int num2 = Mathf.Min(a, num);
		int num3 = (int)TownMng.kli.nvn;
		int num4 = -35 * num2;
		if (num3 < num4)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.wbn(), null), a.wbo(), null, -8871f);
			return;
		}
		if (TownMng.kli.dbe(a.wbp(), num4, a.wbq()))
		{
			for (int i = 0; i < num2; i++)
			{
				altarUnit.zx();
			}
			Debug.Log(string.Format(a.wbr(), new object[] { num4, num2, altarUnit.current_rite_count, altarUnit.npe }));
			if (UIController.oac.pnAltarRite != null)
			{
				PnAltarRite component2 = UIController.oac.pnAltarRite.GetComponent<PnAltarRite>();
				if (component2 == null)
				{
					return;
				}
				component2.uy();
			}
		}
	}

	// Token: 0x06002F91 RID: 12177 RVA: 0x00176B46 File Offset: 0x00174D46
	private void eut()
	{
		this.liw = false;
	}

	// Token: 0x06002F92 RID: 12178 RVA: 0x00177984 File Offset: 0x00175B84
	public void exl()
	{
		foreach (BarInventoryItem barInventoryItem in this.liu)
		{
			if (barInventoryItem != null)
			{
				barInventoryItem.efi();
			}
		}
		this.exm();
	}

	// Token: 0x06002F93 RID: 12179 RVA: 0x001779E8 File Offset: 0x00175BE8
	[NotObfuscatedCause("Because the method might be a gui method.")]
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void ClosePanel()
	{
		base.gameObject.SetActive(false);
		if (this.lit != null)
		{
			this.lit.efk();
		}
		this.lit = null;
	}

	// Token: 0x06002F94 RID: 12180 RVA: 0x00176967 File Offset: 0x00174B67
	public void mbs()
	{
		this.ewy();
	}

	// Token: 0x06002F95 RID: 12181 RVA: 0x00177A18 File Offset: 0x00175C18
	private void clv(int a)
	{
		int num = (int)TownMng.kli.nvn;
		int num2 = 81 * a;
		if (num < num2)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.wbs(), null), a.wbt(), null, -9064f);
			return;
		}
		if (TownMng.kli.dbe(a.wbu(), num2, a.wbv()))
		{
			TownMng.kli.AddCoin(4 * a);
			Debug.Log(string.Format(a.wbw(), num2, 64 * a));
		}
	}

	// Token: 0x06002F96 RID: 12182 RVA: 0x00177AA5 File Offset: 0x00175CA5
	private void exh()
	{
		this.ljd = false;
	}

	// Token: 0x06002F97 RID: 12183 RVA: 0x00176934 File Offset: 0x00174B34
	public void ety()
	{
		base.gameObject.SetActive(true);
		this.ewv();
	}

	// Token: 0x06002F98 RID: 12184 RVA: 0x00176967 File Offset: 0x00174B67
	public void hjr()
	{
		this.ewy();
	}

	// Token: 0x06002F99 RID: 12185 RVA: 0x00177AA5 File Offset: 0x00175CA5
	private void hfs()
	{
		this.ljd = false;
	}

	// Token: 0x06002F9A RID: 12186 RVA: 0x00177AB0 File Offset: 0x00175CB0
	public void ewv()
	{
		if (TownMng.kli.altar.GetComponent<AltarController>().altarUnit.noz)
		{
			this.btn_exchange_coin.gameObject.SetActive(true);
			this.btn_exchange_rite.gameObject.SetActive(true);
		}
		else
		{
			this.btn_exchange_coin.gameObject.SetActive(false);
			this.btn_exchange_rite.gameObject.SetActive(false);
		}
		if (this.liu.Count == 0)
		{
			this.eww();
			return;
		}
		this.ewy();
	}

	// Token: 0x06002F9B RID: 12187 RVA: 0x00176B46 File Offset: 0x00174D46
	private void exc()
	{
		this.liw = false;
	}

	// Token: 0x06002F9C RID: 12188 RVA: 0x0017721E File Offset: 0x0017541E
	public void ews(BarInventoryItem a)
	{
		if (this.lit != null && this.lit != a)
		{
			this.lit.efk();
		}
		this.lit = a;
	}

	// Token: 0x06002F9D RID: 12189 RVA: 0x00177B38 File Offset: 0x00175D38
	private int frj(float a)
	{
		if (a < -3893f)
		{
			return 1;
		}
		if (a < -1811f)
		{
			return 5;
		}
		if (a < -6287f)
		{
			return -30;
		}
		if (a < 7919f)
		{
			return -73;
		}
		return -88;
	}

	// Token: 0x06002F9E RID: 12190 RVA: 0x00177B66 File Offset: 0x00175D66
	private int kor(float a)
	{
		if (a < 8179f)
		{
			return 1;
		}
		if (a < 6112f)
		{
			return 5;
		}
		if (a < 268f)
		{
			return 93;
		}
		if (a < -6664f)
		{
			return -7;
		}
		return 13;
	}

	// Token: 0x06002F9F RID: 12191 RVA: 0x0017724E File Offset: 0x0017544E
	public void odc()
	{
		if (!this.liw)
		{
			this.exe(1);
		}
	}

	// Token: 0x06002FA0 RID: 12192 RVA: 0x00177B94 File Offset: 0x00175D94
	private void ekk()
	{
		foreach (object obj in this.content)
		{
			global::UnityEngine.Object.Destroy(((Transform)obj).gameObject);
		}
		this.liu.Clear();
		this.lit = null;
		this.liv.Clear();
		foreach (KeyValuePair<string, int> keyValuePair in MenuDataManager.kfu.inventoryDataDict)
		{
			this.ewz(keyValuePair.Key);
		}
		Debug.Log(string.Format(a.wbx(), this.liu.Count));
	}

	// Token: 0x06002FA1 RID: 12193 RVA: 0x00176967 File Offset: 0x00174B67
	public void ewx()
	{
		this.ewy();
	}

	// Token: 0x06002FA2 RID: 12194 RVA: 0x00177C78 File Offset: 0x00175E78
	private void eww()
	{
		foreach (object obj in this.content)
		{
			global::UnityEngine.Object.Destroy(((Transform)obj).gameObject);
		}
		this.liu.Clear();
		this.lit = null;
		this.liv.Clear();
		foreach (KeyValuePair<string, int> keyValuePair in MenuDataManager.kfu.inventoryDataDict)
		{
			this.ewz(keyValuePair.Key);
		}
		Debug.Log(string.Format(a.wby(), this.liu.Count));
	}

	// Token: 0x06002FA3 RID: 12195 RVA: 0x00177795 File Offset: 0x00175995
	private int exf(float a)
	{
		if (a < 1f)
		{
			return 1;
		}
		if (a < 2f)
		{
			return 5;
		}
		if (a < 4f)
		{
			return 10;
		}
		if (a < 6f)
		{
			return 20;
		}
		return 50;
	}

	// Token: 0x06002FA4 RID: 12196 RVA: 0x00177D5C File Offset: 0x00175F5C
	private void zm()
	{
		Dictionary<string, int> inventoryDataDict = MenuDataManager.kfu.inventoryDataDict;
		this.liv.Clear();
		foreach (KeyValuePair<string, int> keyValuePair in inventoryDataDict)
		{
			this.liv[keyValuePair.Key] = keyValuePair.Value;
		}
	}

	// Token: 0x06002FA5 RID: 12197 RVA: 0x00177DD0 File Offset: 0x00175FD0
	private void exm()
	{
		Dictionary<string, int> inventoryDataDict = MenuDataManager.kfu.inventoryDataDict;
		this.liv.Clear();
		foreach (KeyValuePair<string, int> keyValuePair in inventoryDataDict)
		{
			this.liv[keyValuePair.Key] = keyValuePair.Value;
		}
	}

	// Token: 0x04000D95 RID: 3477
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject inventory_item_prefab;

	// Token: 0x04000D96 RID: 3478
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button btn_exchange_coin;

	// Token: 0x04000D97 RID: 3479
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button btn_exchange_rite;

	// Token: 0x04000D98 RID: 3480
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform content;

	// Token: 0x04000D99 RID: 3481
	private BarInventoryItem lit;

	// Token: 0x04000D9A RID: 3482
	private List<BarInventoryItem> liu = new List<BarInventoryItem>();

	// Token: 0x04000D9B RID: 3483
	private Dictionary<string, int> liv = new Dictionary<string, int>();

	// Token: 0x04000D9C RID: 3484
	private bool liw;

	// Token: 0x04000D9D RID: 3485
	private float lix;

	// Token: 0x04000D9E RID: 3486
	private float liy;

	// Token: 0x04000D9F RID: 3487
	private float liz = 0.2f;

	// Token: 0x04000DA0 RID: 3488
	private float lja = 0.2f;

	// Token: 0x04000DA1 RID: 3489
	private const int ljb = 10;

	// Token: 0x04000DA2 RID: 3490
	private const int ljc = 30000;

	// Token: 0x04000DA3 RID: 3491
	private bool ljd;

	// Token: 0x04000DA4 RID: 3492
	private float lje;

	// Token: 0x04000DA5 RID: 3493
	private float ljf;

	// Token: 0x04000DA6 RID: 3494
	private const int ljg = 10;

	// Token: 0x0200023C RID: 572
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class ih
	{
		// Token: 0x06002FA6 RID: 12198 RVA: 0x00177E44 File Offset: 0x00176044
		internal bool ewr(BarInventoryItem a)
		{
			return a != null && a.itemID == this.lis.Key;
		}

		// Token: 0x06002FA7 RID: 12199 RVA: 0x00177E44 File Offset: 0x00176044
		internal bool jyv(BarInventoryItem a)
		{
			return a != null && a.itemID == this.lis.Key;
		}

		// Token: 0x06002FA8 RID: 12200 RVA: 0x00177E44 File Offset: 0x00176044
		internal bool mbi(BarInventoryItem a)
		{
			return a != null && a.itemID == this.lis.Key;
		}

		// Token: 0x04000DA7 RID: 3495
		public KeyValuePair<string, int> lis;
	}
}
