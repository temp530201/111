using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000126 RID: 294
[NotObfuscatedCause("Class: Because the type might be a type called through reflection.")]
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because the type might be a type called through reflection.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class RedDotManager : MonoBehaviour
{
	// Token: 0x060016B8 RID: 5816 RVA: 0x000C30D0 File Offset: 0x000C12D0
	private void bon()
	{
		MainController mainController = MainController.kfg;
		if (((mainController != null) ? mainController.saveManager : null) != null)
		{
			int currentSlot = MainController.kfg.saveManager.currentSlot;
			string text = string.Format(a.jtt(), currentSlot);
			string text2 = JsonUtility.ToJson(new RedDotSaveData
			{
				redDotDataList = this.redDotDataList
			});
			PlayerPrefs.SetString(text, text2);
			PlayerPrefs.Save();
			Debug.Log(string.Format(a.jtu(), currentSlot));
		}
	}

	// Token: 0x060016B9 RID: 5817 RVA: 0x000C3150 File Offset: 0x000C1350
	private void ljk()
	{
		UIController uicontroller = UIController.oac;
		if (((uicontroller != null) ? uicontroller.uIMainMenu : null) != null)
		{
			UIMainMenu component = UIController.oac.uIMainMenu.GetComponent<UIMainMenu>();
			if (!(component != null))
			{
				Debug.LogWarning(a.jtz());
				return;
			}
			if (component.monster_red_point != null)
			{
				int num = this.cpj(a.jtv());
				bool flag = num > 0;
				component.monster_red_point.SetActive(flag);
				Debug.Log(string.Format(a.jtw(), flag, num));
			}
			if (component.decorate_red_point != null)
			{
				int num2 = this.cpj(a.jtx());
				bool flag2 = num2 > 0;
				component.decorate_red_point.SetActive(flag2);
				Debug.Log(string.Format(a.jty(), flag2, num2));
				return;
			}
		}
		else
		{
			Debug.LogWarning(a.jua());
		}
	}

	// Token: 0x060016BA RID: 5818 RVA: 0x000C323C File Offset: 0x000C143C
	private void cpp()
	{
		foreach (string text in this.khi.Keys)
		{
			this.khm.Add(text);
		}
		foreach (string text2 in this.khh.Keys)
		{
			this.khl.Add(text2);
		}
		this.cpl();
	}

	// Token: 0x060016BB RID: 5819 RVA: 0x000C32F0 File Offset: 0x000C14F0
	private void cpd()
	{
		this.khi.Clear();
		foreach (RedDotData redDotData in this.redDotDataList)
		{
			if (!this.khi.ContainsKey(redDotData.category))
			{
				this.khi[redDotData.category] = 0;
			}
			if (redDotData.djd())
			{
				Dictionary<string, int> dictionary = this.khi;
				string category = redDotData.category;
				int num = dictionary[category];
				dictionary[category] = num + 1;
			}
		}
	}

	// Token: 0x060016BC RID: 5820 RVA: 0x000C3394 File Offset: 0x000C1594
	private void cpl()
	{
		if (!this.khn)
		{
			this.khn = true;
			base.StartCoroutine(this.cpm());
		}
	}

	// Token: 0x14000027 RID: 39
	// (add) Token: 0x060016F7 RID: 5879 RVA: 0x000C4D58 File Offset: 0x000C2F58
	// (remove) Token: 0x060016BD RID: 5821 RVA: 0x000C33B4 File Offset: 0x000C15B4
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public static event Action<string> OnCategoryChanged;

	// Token: 0x060016BE RID: 5822 RVA: 0x000C33E8 File Offset: 0x000C15E8
	private void epc()
	{
		try
		{
			MainController mainController = MainController.kfg;
			if (((mainController != null) ? mainController.saveManager : null) != null)
			{
				int currentSlot = MainController.kfg.saveManager.currentSlot;
				string @string = PlayerPrefs.GetString(string.Format(a.jub(), currentSlot), a.juc());
				if (!string.IsNullOrEmpty(@string))
				{
					RedDotSaveData redDotSaveData = JsonUtility.FromJson<RedDotSaveData>(@string);
					if (((redDotSaveData != null) ? redDotSaveData.redDotDataList : null) != null)
					{
						this.redDotDataList = redDotSaveData.redDotDataList;
						Debug.Log(string.Format(a.jud(), currentSlot, this.redDotDataList.Count));
					}
				}
				else
				{
					Debug.Log(string.Format(a.jue(), currentSlot));
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.juf() + ex.Message);
			this.redDotDataList = new List<RedDotData>();
		}
	}

	// Token: 0x060016C0 RID: 5824 RVA: 0x000C3538 File Offset: 0x000C1738
	private void jxi()
	{
		if (this.khj.Count == 0)
		{
			BarMonsterPurchase[] array = global::UnityEngine.Object.FindObjectsOfType<BarMonsterPurchase>();
			this.khj.AddRange(array);
		}
		this.khj.RemoveAll(new Predicate<BarMonsterPurchase>(RedDotManager.<>c.<>9.coo));
		foreach (BarMonsterPurchase barMonsterPurchase in this.khj)
		{
			if (!string.IsNullOrEmpty(barMonsterPurchase.monster_id))
			{
				bool flag = this.cpi(a.jug() + barMonsterPurchase.monster_id);
				if (barMonsterPurchase.red_point != null)
				{
					barMonsterPurchase.red_point.SetActive(flag);
				}
			}
		}
	}

	// Token: 0x060016C1 RID: 5825 RVA: 0x000C360C File Offset: 0x000C180C
	private void cpn(string a)
	{
		UIController uicontroller = UIController.oac;
		if (((uicontroller != null) ? uicontroller.uIMainMenu : null) != null)
		{
			UIMainMenu component = UIController.oac.uIMainMenu.GetComponent<UIMainMenu>();
			if (!(component != null))
			{
				Debug.LogWarning(a.juj());
				return;
			}
			if (!(a == a.gy()))
			{
				if (!(a == a.hle()))
				{
					return;
				}
				if (component.decorate_red_point != null)
				{
					bool flag = this.cpj(a.hle()) > 0;
					component.decorate_red_point.SetActive(flag);
					Debug.Log(string.Format(a.jui(), flag, this.cpj(a.hle())));
					return;
				}
			}
			else if (component.monster_red_point != null)
			{
				bool flag2 = this.cpj(a.gy()) > 0;
				component.monster_red_point.SetActive(flag2);
				Debug.Log(string.Format(a.juh(), flag2, this.cpj(a.gy())));
				return;
			}
		}
		else
		{
			Debug.LogWarning(a.juk());
		}
	}

	// Token: 0x060016C2 RID: 5826 RVA: 0x000C3722 File Offset: 0x000C1922
	public bool fes(string a)
	{
		return this.khh.ContainsKey(a) && this.khh[a].djd();
	}

	// Token: 0x060016C3 RID: 5827 RVA: 0x000C3745 File Offset: 0x000C1945
	private void cpe(string a, int b)
	{
		if (!this.khi.ContainsKey(a))
		{
			this.khi[a] = 0;
		}
		this.khi[a] = Mathf.Max(0, this.khi[a] + b);
	}

	// Token: 0x060016C4 RID: 5828 RVA: 0x000C3782 File Offset: 0x000C1982
	public void odw()
	{
		this.redDotDataList.Clear();
		this.khh.Clear();
		this.khi.Clear();
		this.cpp();
		this.cqa();
		Debug.Log(a.jul());
	}

	// Token: 0x060016C5 RID: 5829 RVA: 0x000C37BB File Offset: 0x000C19BB
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		if (this.kho && Time.time - this.khp >= 2f)
		{
			this.cqa();
			this.kho = false;
		}
	}

	// Token: 0x060016C6 RID: 5830 RVA: 0x000C37E8 File Offset: 0x000C19E8
	private void ia()
	{
		MainController mainController = MainController.kfg;
		if (((mainController != null) ? mainController.saveManager : null) != null)
		{
			int currentSlot = MainController.kfg.saveManager.currentSlot;
			string text = string.Format(a.jum(), currentSlot);
			string text2 = JsonUtility.ToJson(new RedDotSaveData
			{
				redDotDataList = this.redDotDataList
			});
			PlayerPrefs.SetString(text, text2);
			PlayerPrefs.Save();
			Debug.Log(string.Format(a.jun(), currentSlot));
		}
	}

	// Token: 0x060016C7 RID: 5831 RVA: 0x000C3868 File Offset: 0x000C1A68
	public void lly(string a)
	{
		int num = 0;
		List<string> list = new List<string>();
		foreach (RedDotData redDotData in this.redDotDataList)
		{
			if (redDotData.category == a && redDotData.djd())
			{
				redDotData.djf();
				list.Add(redDotData.id);
				num++;
			}
		}
		if (num > 0)
		{
			this.khi[a] = 0;
			foreach (string text in list)
			{
				this.khl.Add(text);
			}
			this.khm.Add(a);
			this.cpl();
			this.cpy();
			Debug.Log(string.Format(a.juo(), a, num));
		}
	}

	// Token: 0x060016C8 RID: 5832 RVA: 0x000C3970 File Offset: 0x000C1B70
	[CompilerGenerated]
	public static void mnq(Action<string> value)
	{
		Action<string> action = RedDotManager.OnCategoryChanged;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> action3 = (Action<string>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<string>>(ref RedDotManager.OnCategoryChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x060016C9 RID: 5833 RVA: 0x000C39A4 File Offset: 0x000C1BA4
	[CompilerGenerated]
	public static void glb(Action<string> value)
	{
		Action<string> action = RedDotManager.OnCategoryChanged;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> action3 = (Action<string>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<string>>(ref RedDotManager.OnCategoryChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x060016CA RID: 5834 RVA: 0x000C39D8 File Offset: 0x000C1BD8
	private void cqd()
	{
		UIController uicontroller = UIController.oac;
		if (((uicontroller != null) ? uicontroller.uIMainMenu : null) != null)
		{
			UIMainMenu component = UIController.oac.uIMainMenu.GetComponent<UIMainMenu>();
			if (!(component != null))
			{
				Debug.LogWarning(a.jur());
				return;
			}
			if (component.monster_red_point != null)
			{
				int num = this.cpj(a.gy());
				bool flag = num > 0;
				component.monster_red_point.SetActive(flag);
				Debug.Log(string.Format(a.jup(), flag, num));
			}
			if (component.decorate_red_point != null)
			{
				int num2 = this.cpj(a.hle());
				bool flag2 = num2 > 0;
				component.decorate_red_point.SetActive(flag2);
				Debug.Log(string.Format(a.juq(), flag2, num2));
				return;
			}
		}
		else
		{
			Debug.LogWarning(a.jus());
		}
	}

	// Token: 0x060016CB RID: 5835 RVA: 0x000C3AC2 File Offset: 0x000C1CC2
	public void cqe()
	{
		this.redDotDataList.Clear();
		this.khh.Clear();
		this.khi.Clear();
		this.cpp();
		this.cqa();
		Debug.Log(a.jut());
	}

	// Token: 0x060016CC RID: 5836 RVA: 0x000C3AFC File Offset: 0x000C1CFC
	private void fgo(string a)
	{
		string text = a.Replace(a.juu(), a.juv());
		bool flag = this.cpi(a);
		this.khj.RemoveAll(new Predicate<BarMonsterPurchase>(RedDotManager.<>c.<>9.com));
		foreach (BarMonsterPurchase barMonsterPurchase in this.khj)
		{
			if (barMonsterPurchase.monster_id == text && barMonsterPurchase.red_point != null)
			{
				barMonsterPurchase.red_point.SetActive(flag);
			}
		}
	}

	// Token: 0x060016CD RID: 5837 RVA: 0x000C3BB4 File Offset: 0x000C1DB4
	private void hwo()
	{
		try
		{
			MainController mainController = MainController.kfg;
			if (((mainController != null) ? mainController.saveManager : null) != null)
			{
				int currentSlot = MainController.kfg.saveManager.currentSlot;
				string @string = PlayerPrefs.GetString(string.Format(a.juw(), currentSlot), a.jux());
				if (!string.IsNullOrEmpty(@string))
				{
					RedDotSaveData redDotSaveData = JsonUtility.FromJson<RedDotSaveData>(@string);
					if (((redDotSaveData != null) ? redDotSaveData.redDotDataList : null) != null)
					{
						this.redDotDataList = redDotSaveData.redDotDataList;
						Debug.Log(string.Format(a.juy(), currentSlot, this.redDotDataList.Count));
					}
				}
				else
				{
					Debug.Log(string.Format(a.juz(), currentSlot));
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.jva() + ex.Message);
			this.redDotDataList = new List<RedDotData>();
		}
	}

	// Token: 0x060016CE RID: 5838 RVA: 0x000C3CA4 File Offset: 0x000C1EA4
	private void lke()
	{
		if (this.kho && Time.time - this.khp >= -6505f)
		{
			this.cqa();
			this.kho = false;
		}
	}

	// Token: 0x060016CF RID: 5839 RVA: 0x000C3CD0 File Offset: 0x000C1ED0
	public void jfd(string a)
	{
		if (this.khh.ContainsKey(a))
		{
			RedDotData redDotData = this.khh[a];
			bool flag = redDotData.djd();
			redDotData.djf();
			bool flag2 = redDotData.djd();
			if (flag != flag2)
			{
				if (!flag2)
				{
					this.cpe(redDotData.category, -1);
				}
				this.cpk(a, redDotData.category);
				this.cpy();
			}
			Debug.Log(a.jvb() + a);
		}
	}

	// Token: 0x060016D0 RID: 5840 RVA: 0x000C3D44 File Offset: 0x000C1F44
	private void gsf(string a)
	{
		UIController uicontroller = UIController.oac;
		if (((uicontroller != null) ? uicontroller.uIMainMenu : null) != null)
		{
			UIMainMenu component = UIController.oac.uIMainMenu.GetComponent<UIMainMenu>();
			if (!(component != null))
			{
				Debug.LogWarning(a.jvk());
				return;
			}
			if (!(a == a.jvc()))
			{
				if (!(a == a.jvd()))
				{
					return;
				}
				if (component.decorate_red_point != null)
				{
					bool flag = this.cpj(a.jvh()) > 0;
					component.decorate_red_point.SetActive(flag);
					Debug.Log(string.Format(a.jvi(), flag, this.cpj(a.jvj())));
					return;
				}
			}
			else if (component.monster_red_point != null)
			{
				bool flag2 = this.cpj(a.jve()) > 0;
				component.monster_red_point.SetActive(flag2);
				Debug.Log(string.Format(a.jvf(), flag2, this.cpj(a.jvg())));
				return;
			}
		}
		else
		{
			Debug.LogWarning(a.jvl());
		}
	}

	// Token: 0x060016D1 RID: 5841 RVA: 0x000C3E5C File Offset: 0x000C205C
	public void nwd(string a)
	{
		if (this.khh.ContainsKey(a))
		{
			RedDotData redDotData = this.khh[a];
			bool flag = redDotData.djd();
			redDotData.djf();
			bool flag2 = redDotData.djd();
			if (flag != flag2)
			{
				if (!flag2)
				{
					this.cpe(redDotData.category, -1);
				}
				this.cpk(a, redDotData.category);
				this.cpy();
			}
			Debug.Log(a.jvm() + a);
		}
	}

	// Token: 0x060016D2 RID: 5842 RVA: 0x000C3ECD File Offset: 0x000C20CD
	public void cps(BarMonsterPurchase a)
	{
		this.khj.Remove(a);
	}

	// Token: 0x060016D3 RID: 5843 RVA: 0x000C3EDC File Offset: 0x000C20DC
	private void kcv()
	{
		if (this.khh.Count == 0)
		{
			this.khh.Clear();
			foreach (RedDotData redDotData in this.redDotDataList)
			{
				this.khh[redDotData.id] = redDotData;
			}
		}
		this.cpd();
	}

	// Token: 0x060016D4 RID: 5844 RVA: 0x000C3F58 File Offset: 0x000C2158
	public void nrz()
	{
		this.khh.Clear();
		this.khi.Clear();
		this.cqb();
		this.cpc();
		Debug.Log(string.Format(a.jvn(), this.redDotDataList.Count));
		this.cqd();
	}

	// Token: 0x060016D5 RID: 5845 RVA: 0x000C3FAC File Offset: 0x000C21AC
	private void cpv(string a)
	{
		string text = a.Replace(a.hld(), a.s());
		bool flag = this.cpi(a);
		this.khk.RemoveAll(new Predicate<BarDecorate>(RedDotManager.<>c.<>9.con));
		foreach (BarDecorate barDecorate in this.khk)
		{
			if (barDecorate.data != null && barDecorate.data.id.ToString() == text && barDecorate.red_point != null)
			{
				barDecorate.red_point.SetActive(flag);
			}
		}
	}

	// Token: 0x060016D6 RID: 5846 RVA: 0x000C4078 File Offset: 0x000C2278
	public void cpz()
	{
		this.cqa();
		this.kho = false;
	}

	// Token: 0x060016D7 RID: 5847 RVA: 0x000C4087 File Offset: 0x000C2287
	public void lkn(BarMonsterPurchase a)
	{
		if (!this.khj.Contains(a))
		{
			this.khj.Add(a);
		}
	}

	// Token: 0x060016D8 RID: 5848 RVA: 0x000C40A4 File Offset: 0x000C22A4
	[CompilerGenerated]
	public static void epf(Action<string> value)
	{
		Action<string> action = RedDotManager.OnRedDotChanged;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> action3 = (Action<string>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<string>>(ref RedDotManager.OnRedDotChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x060016D9 RID: 5849 RVA: 0x000C40D8 File Offset: 0x000C22D8
	public void dpf(string a)
	{
		int num = 0;
		List<string> list = new List<string>();
		foreach (RedDotData redDotData in this.redDotDataList)
		{
			if (redDotData.category == a && redDotData.djd())
			{
				redDotData.djf();
				list.Add(redDotData.id);
				num++;
			}
		}
		if (num > 0)
		{
			this.khi[a] = 0;
			foreach (string text in list)
			{
				this.khl.Add(text);
			}
			this.khm.Add(a);
			this.cpl();
			this.cpy();
			Debug.Log(string.Format(a.jvo(), a, num));
		}
	}

	// Token: 0x060016DA RID: 5850 RVA: 0x000C41E0 File Offset: 0x000C23E0
	private void cpw()
	{
		if (this.khj.Count == 0)
		{
			BarMonsterPurchase[] array = global::UnityEngine.Object.FindObjectsOfType<BarMonsterPurchase>();
			this.khj.AddRange(array);
		}
		this.khj.RemoveAll(new Predicate<BarMonsterPurchase>(RedDotManager.<>c.<>9.coo));
		foreach (BarMonsterPurchase barMonsterPurchase in this.khj)
		{
			if (!string.IsNullOrEmpty(barMonsterPurchase.monster_id))
			{
				bool flag = this.cpi(a.jvp() + barMonsterPurchase.monster_id);
				if (barMonsterPurchase.red_point != null)
				{
					barMonsterPurchase.red_point.SetActive(flag);
				}
			}
		}
	}

	// Token: 0x060016DB RID: 5851 RVA: 0x000C42B4 File Offset: 0x000C24B4
	[CompilerGenerated]
	public static void cvt(Action<string> value)
	{
		Action<string> action = RedDotManager.OnCategoryChanged;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> action3 = (Action<string>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<string>>(ref RedDotManager.OnCategoryChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x060016DC RID: 5852 RVA: 0x000C42E8 File Offset: 0x000C24E8
	private void fqd()
	{
		foreach (string text in this.khi.Keys)
		{
			this.khm.Add(text);
		}
		foreach (string text2 in this.khh.Keys)
		{
			this.khl.Add(text2);
		}
		this.cpl();
	}

	// Token: 0x060016DD RID: 5853 RVA: 0x000C439C File Offset: 0x000C259C
	public void cpr(BarDecorate a)
	{
		if (!this.khk.Contains(a))
		{
			this.khk.Add(a);
		}
	}

	// Token: 0x060016DE RID: 5854 RVA: 0x000C43B8 File Offset: 0x000C25B8
	private void hxb(string a)
	{
		if (a.StartsWith(a.jvq()))
		{
			this.cpu(a);
			return;
		}
		if (a.StartsWith(a.jvr()))
		{
			this.cpv(a);
		}
	}

	// Token: 0x060016DF RID: 5855 RVA: 0x000C439C File Offset: 0x000C259C
	public void mie(BarDecorate a)
	{
		if (!this.khk.Contains(a))
		{
			this.khk.Add(a);
		}
	}

	// Token: 0x060016E0 RID: 5856 RVA: 0x000C43E4 File Offset: 0x000C25E4
	private void oun(string a)
	{
		string text = a.Replace(a.jvs(), a.jvt());
		bool flag = this.cpi(a);
		this.khj.RemoveAll(new Predicate<BarMonsterPurchase>(RedDotManager.<>c.<>9.com));
		foreach (BarMonsterPurchase barMonsterPurchase in this.khj)
		{
			if (barMonsterPurchase.monster_id == text && barMonsterPurchase.red_point != null)
			{
				barMonsterPurchase.red_point.SetActive(flag);
			}
		}
	}

	// Token: 0x060016E1 RID: 5857 RVA: 0x000C449C File Offset: 0x000C269C
	private void cpy()
	{
		this.kho = true;
		this.khp = Time.time;
	}

	// Token: 0x060016E2 RID: 5858 RVA: 0x000C44B0 File Offset: 0x000C26B0
	private void kjg(string a = null, string b = null)
	{
		if (!string.IsNullOrEmpty(a))
		{
			this.khl.Add(a);
		}
		if (!string.IsNullOrEmpty(b))
		{
			this.khm.Add(b);
		}
		this.cpl();
	}

	// Token: 0x060016E3 RID: 5859 RVA: 0x000C44E2 File Offset: 0x000C26E2
	[CompilerGenerated]
	public static RedDotManager noh()
	{
		return RedDotManager.<khg>k__BackingField;
	}

	// Token: 0x14000026 RID: 38
	// (add) Token: 0x0600170F RID: 5903 RVA: 0x000C56AC File Offset: 0x000C38AC
	// (remove) Token: 0x060016E4 RID: 5860 RVA: 0x000C44EC File Offset: 0x000C26EC
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public static event Action<string> OnRedDotChanged;

	// Token: 0x060016E5 RID: 5861 RVA: 0x000C4520 File Offset: 0x000C2720
	[CompilerGenerated]
	public static void gjd(Action<string> value)
	{
		Action<string> action = RedDotManager.OnRedDotChanged;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> action3 = (Action<string>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<string>>(ref RedDotManager.OnRedDotChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x060016E6 RID: 5862 RVA: 0x000C4554 File Offset: 0x000C2754
	[CompilerGenerated]
	public static void cwx(Action<string> value)
	{
		Action<string> action = RedDotManager.OnRedDotChanged;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> action3 = (Action<string>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<string>>(ref RedDotManager.OnRedDotChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x060016E7 RID: 5863 RVA: 0x000C4588 File Offset: 0x000C2788
	private void lac(string a)
	{
		string text = a.Replace(a.jvu(), a.jvv());
		bool flag = this.cpi(a);
		this.khj.RemoveAll(new Predicate<BarMonsterPurchase>(RedDotManager.<>c.<>9.com));
		foreach (BarMonsterPurchase barMonsterPurchase in this.khj)
		{
			if (barMonsterPurchase.monster_id == text && barMonsterPurchase.red_point != null)
			{
				barMonsterPurchase.red_point.SetActive(flag);
			}
		}
	}

	// Token: 0x060016E8 RID: 5864 RVA: 0x000C4640 File Offset: 0x000C2840
	public void cph(string a)
	{
		int num = 0;
		List<string> list = new List<string>();
		foreach (RedDotData redDotData in this.redDotDataList)
		{
			if (redDotData.category == a && redDotData.djd())
			{
				redDotData.djf();
				list.Add(redDotData.id);
				num++;
			}
		}
		if (num > 0)
		{
			this.khi[a] = 0;
			foreach (string text in list)
			{
				this.khl.Add(text);
			}
			this.khm.Add(a);
			this.cpl();
			this.cpy();
			Debug.Log(string.Format(a.jvw(), a, num));
		}
	}

	// Token: 0x060016E9 RID: 5865 RVA: 0x000C4748 File Offset: 0x000C2948
	private void ncd()
	{
		if (this.khk.Count == 0)
		{
			BarDecorate[] array = global::UnityEngine.Object.FindObjectsOfType<BarDecorate>();
			this.khk.AddRange(array);
		}
		this.khk.RemoveAll(new Predicate<BarDecorate>(RedDotManager.<>c.<>9.cop));
		foreach (BarDecorate barDecorate in this.khk)
		{
			if (barDecorate.data != null)
			{
				bool flag = this.cpi(string.Format(a.jvx(), barDecorate.data.id));
				if (barDecorate.red_point != null)
				{
					barDecorate.red_point.SetActive(flag);
				}
			}
		}
	}

	// Token: 0x060016EA RID: 5866 RVA: 0x000C3722 File Offset: 0x000C1922
	public bool iza(string a)
	{
		return this.khh.ContainsKey(a) && this.khh[a].djd();
	}

	// Token: 0x1700009F RID: 159
	// (get) Token: 0x060016EB RID: 5867 RVA: 0x000C44E2 File Offset: 0x000C26E2
	// (set) Token: 0x06001727 RID: 5927 RVA: 0x000C6224 File Offset: 0x000C4424
	public static RedDotManager khg { get; private set; }

	// Token: 0x060016EC RID: 5868 RVA: 0x000C4824 File Offset: 0x000C2A24
	private void hjw()
	{
		if (this.khh.Count == 0)
		{
			this.khh.Clear();
			foreach (RedDotData redDotData in this.redDotDataList)
			{
				this.khh[redDotData.id] = redDotData;
			}
		}
		this.cpd();
	}

	// Token: 0x060016ED RID: 5869 RVA: 0x000C48A0 File Offset: 0x000C2AA0
	private void nuv()
	{
		if (this.khk.Count == 0)
		{
			BarDecorate[] array = global::UnityEngine.Object.FindObjectsOfType<BarDecorate>();
			this.khk.AddRange(array);
		}
		this.khk.RemoveAll(new Predicate<BarDecorate>(RedDotManager.<>c.<>9.cop));
		foreach (BarDecorate barDecorate in this.khk)
		{
			if (barDecorate.data != null)
			{
				bool flag = this.cpi(string.Format(a.jvy(), barDecorate.data.id));
				if (barDecorate.red_point != null)
				{
					barDecorate.red_point.SetActive(flag);
				}
			}
		}
	}

	// Token: 0x060016EE RID: 5870 RVA: 0x000C497C File Offset: 0x000C2B7C
	[CompilerGenerated]
	public static void elh(Action<string> value)
	{
		Action<string> action = RedDotManager.OnCategoryChanged;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> action3 = (Action<string>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<string>>(ref RedDotManager.OnCategoryChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x060016EF RID: 5871 RVA: 0x000C49B0 File Offset: 0x000C2BB0
	private void eiz()
	{
		if (this.khh.Count == 0)
		{
			this.khh.Clear();
			foreach (RedDotData redDotData in this.redDotDataList)
			{
				this.khh[redDotData.id] = redDotData;
			}
		}
		this.cpd();
	}

	// Token: 0x060016F0 RID: 5872 RVA: 0x000C4A2C File Offset: 0x000C2C2C
	private void mte(string a)
	{
		string text = a.Replace(a.jvz(), a.jwa());
		bool flag = this.cpi(a);
		this.khk.RemoveAll(new Predicate<BarDecorate>(RedDotManager.<>c.<>9.con));
		foreach (BarDecorate barDecorate in this.khk)
		{
			if (barDecorate.data != null && barDecorate.data.id.ToString() == text && barDecorate.red_point != null)
			{
				barDecorate.red_point.SetActive(flag);
			}
		}
	}

	// Token: 0x060016F1 RID: 5873 RVA: 0x000C3394 File Offset: 0x000C1594
	private void isq()
	{
		if (!this.khn)
		{
			this.khn = true;
			base.StartCoroutine(this.cpm());
		}
	}

	// Token: 0x060016F2 RID: 5874 RVA: 0x000C4AF8 File Offset: 0x000C2CF8
	public void ewd(string a, string b)
	{
		if (!this.khh.ContainsKey(a))
		{
			RedDotData redDotData = new RedDotData(a, b);
			this.redDotDataList.Add(redDotData);
			this.khh[a] = redDotData;
			if (!this.khi.ContainsKey(b))
			{
				this.khi[b] = 0;
			}
			Debug.Log(a.jwb() + a + a.jwc() + b);
		}
	}

	// Token: 0x060016F3 RID: 5875 RVA: 0x000C4B65 File Offset: 0x000C2D65
	private IEnumerator cpm()
	{
		yield return null;
		foreach (string text in this.khm)
		{
			Action<string> onCategoryChanged = RedDotManager.OnCategoryChanged;
			if (onCategoryChanged != null)
			{
				onCategoryChanged(text);
			}
			this.cpn(text);
		}
		foreach (string text2 in this.khl)
		{
			Action<string> onRedDotChanged = RedDotManager.OnRedDotChanged;
			if (onRedDotChanged != null)
			{
				onRedDotChanged(text2);
			}
			this.cpo(text2);
		}
		this.khl.Clear();
		this.khm.Clear();
		this.khn = false;
		yield break;
	}

	// Token: 0x060016F4 RID: 5876 RVA: 0x000C4B74 File Offset: 0x000C2D74
	public void jug(string id)
	{
		using (RedDotPerformanceMonitor.cqk(a.jwd()))
		{
			if (this.khh.ContainsKey(id))
			{
				RedDotData redDotData = this.khh[id];
				bool flag = redDotData.djd();
				redDotData.dje();
				bool flag2 = redDotData.djd();
				if (flag != flag2)
				{
					if (flag2)
					{
						this.cpe(redDotData.category, 1);
					}
					this.cpk(id, redDotData.category);
					this.cpy();
					Debug.Log(string.Format(a.jwe(), id, redDotData.category, this.cpj(redDotData.category)));
				}
			}
			else
			{
				Debug.LogWarning(a.jwf() + id);
			}
		}
	}

	// Token: 0x060016F5 RID: 5877 RVA: 0x000C4C38 File Offset: 0x000C2E38
	private void gsp()
	{
		this.khi.Clear();
		foreach (RedDotData redDotData in this.redDotDataList)
		{
			if (!this.khi.ContainsKey(redDotData.category))
			{
				this.khi[redDotData.category] = 0;
			}
			if (redDotData.djd())
			{
				Dictionary<string, int> dictionary = this.khi;
				string category = redDotData.category;
				int num = dictionary[category];
				dictionary[category] = num + 1;
			}
		}
	}

	// Token: 0x060016F6 RID: 5878 RVA: 0x000C4CDC File Offset: 0x000C2EDC
	private void eme()
	{
		if (this.khh.Count == 0)
		{
			this.khh.Clear();
			foreach (RedDotData redDotData in this.redDotDataList)
			{
				this.khh[redDotData.id] = redDotData;
			}
		}
		this.cpd();
	}

	// Token: 0x060016F8 RID: 5880 RVA: 0x000C4D8C File Offset: 0x000C2F8C
	private void ftf()
	{
		foreach (string text in this.khi.Keys)
		{
			this.khm.Add(text);
		}
		foreach (string text2 in this.khh.Keys)
		{
			this.khl.Add(text2);
		}
		this.cpl();
	}

	// Token: 0x060016F9 RID: 5881 RVA: 0x000C4E40 File Offset: 0x000C3040
	private void cpc()
	{
		if (this.khh.Count == 0)
		{
			this.khh.Clear();
			foreach (RedDotData redDotData in this.redDotDataList)
			{
				this.khh[redDotData.id] = redDotData;
			}
		}
		this.cpd();
	}

	// Token: 0x060016FA RID: 5882 RVA: 0x000C439C File Offset: 0x000C259C
	public void drx(BarDecorate a)
	{
		if (!this.khk.Contains(a))
		{
			this.khk.Add(a);
		}
	}

	// Token: 0x060016FB RID: 5883 RVA: 0x000C44B0 File Offset: 0x000C26B0
	private void cpk(string a = null, string b = null)
	{
		if (!string.IsNullOrEmpty(a))
		{
			this.khl.Add(a);
		}
		if (!string.IsNullOrEmpty(b))
		{
			this.khm.Add(b);
		}
		this.cpl();
	}

	// Token: 0x060016FC RID: 5884 RVA: 0x000C4EBC File Offset: 0x000C30BC
	public void cpf(string a, string b)
	{
		if (!this.khh.ContainsKey(a))
		{
			RedDotData redDotData = new RedDotData(a, b);
			this.redDotDataList.Add(redDotData);
			this.khh[a] = redDotData;
			if (!this.khi.ContainsKey(b))
			{
				this.khi[b] = 0;
			}
			Debug.Log(a.jwg() + a + a.jwh() + b);
		}
	}

	// Token: 0x060016FD RID: 5885 RVA: 0x000C4F2C File Offset: 0x000C312C
	private void gjw()
	{
		try
		{
			MainController mainController = MainController.kfg;
			if (((mainController != null) ? mainController.saveManager : null) != null)
			{
				int currentSlot = MainController.kfg.saveManager.currentSlot;
				string @string = PlayerPrefs.GetString(string.Format(a.jwi(), currentSlot), a.jwj());
				if (!string.IsNullOrEmpty(@string))
				{
					RedDotSaveData redDotSaveData = JsonUtility.FromJson<RedDotSaveData>(@string);
					if (((redDotSaveData != null) ? redDotSaveData.redDotDataList : null) != null)
					{
						this.redDotDataList = redDotSaveData.redDotDataList;
						Debug.Log(string.Format(a.jwk(), currentSlot, this.redDotDataList.Count));
					}
				}
				else
				{
					Debug.Log(string.Format(a.jwl(), currentSlot));
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.jwm() + ex.Message);
			this.redDotDataList = new List<RedDotData>();
		}
	}

	// Token: 0x060016FE RID: 5886 RVA: 0x000C501C File Offset: 0x000C321C
	public void irt()
	{
		this.redDotDataList.Clear();
		this.khh.Clear();
		this.khi.Clear();
		this.cpp();
		this.cqa();
		Debug.Log(a.jwn());
	}

	// Token: 0x060016FF RID: 5887 RVA: 0x000C3722 File Offset: 0x000C1922
	public bool duc(string a)
	{
		return this.khh.ContainsKey(a) && this.khh[a].djd();
	}

	// Token: 0x06001700 RID: 5888 RVA: 0x000C5058 File Offset: 0x000C3258
	public void itm(string id)
	{
		using (RedDotPerformanceMonitor.cqk(a.jwo()))
		{
			if (this.khh.ContainsKey(id))
			{
				RedDotData redDotData = this.khh[id];
				bool flag = redDotData.djd();
				redDotData.dje();
				bool flag2 = redDotData.djd();
				if (flag != flag2)
				{
					if (flag2)
					{
						this.cpe(redDotData.category, 1);
					}
					this.cpk(id, redDotData.category);
					this.cpy();
					Debug.Log(string.Format(a.jwp(), id, redDotData.category, this.cpj(redDotData.category)));
				}
			}
			else
			{
				Debug.LogWarning(a.jwq() + id);
			}
		}
	}

	// Token: 0x06001701 RID: 5889 RVA: 0x000C511C File Offset: 0x000C331C
	private void lre()
	{
		MainController mainController = MainController.kfg;
		if (((mainController != null) ? mainController.saveManager : null) != null)
		{
			int currentSlot = MainController.kfg.saveManager.currentSlot;
			string text = string.Format(a.jwr(), currentSlot);
			string text2 = JsonUtility.ToJson(new RedDotSaveData
			{
				redDotDataList = this.redDotDataList
			});
			PlayerPrefs.SetString(text, text2);
			PlayerPrefs.Save();
			Debug.Log(string.Format(a.jws(), currentSlot));
		}
	}

	// Token: 0x06001702 RID: 5890 RVA: 0x000C5199 File Offset: 0x000C3399
	private IEnumerator cpb()
	{
		yield return null;
		this.cqd();
		yield break;
	}

	// Token: 0x06001703 RID: 5891 RVA: 0x000C51A8 File Offset: 0x000C33A8
	public void ihn()
	{
		this.redDotDataList.Clear();
		this.khh.Clear();
		this.khi.Clear();
		this.cpp();
		this.cqa();
		Debug.Log(a.jwt());
	}

	// Token: 0x06001704 RID: 5892 RVA: 0x000C3394 File Offset: 0x000C1594
	private void cri()
	{
		if (!this.khn)
		{
			this.khn = true;
			base.StartCoroutine(this.cpm());
		}
	}

	// Token: 0x06001705 RID: 5893 RVA: 0x000C4087 File Offset: 0x000C2287
	public void cpq(BarMonsterPurchase a)
	{
		if (!this.khj.Contains(a))
		{
			this.khj.Add(a);
		}
	}

	// Token: 0x06001706 RID: 5894 RVA: 0x000C51E4 File Offset: 0x000C33E4
	public void cpg(string a)
	{
		if (this.khh.ContainsKey(a))
		{
			RedDotData redDotData = this.khh[a];
			bool flag = redDotData.djd();
			redDotData.djf();
			bool flag2 = redDotData.djd();
			if (flag != flag2)
			{
				if (!flag2)
				{
					this.cpe(redDotData.category, -1);
				}
				this.cpk(a, redDotData.category);
				this.cpy();
			}
			Debug.Log(a.jwu() + a);
		}
	}

	// Token: 0x06001707 RID: 5895 RVA: 0x000C5258 File Offset: 0x000C3458
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void TriggerRedDot(string id)
	{
		using (RedDotPerformanceMonitor.cqk(a.jwv()))
		{
			if (this.khh.ContainsKey(id))
			{
				RedDotData redDotData = this.khh[id];
				bool flag = redDotData.djd();
				redDotData.dje();
				bool flag2 = redDotData.djd();
				if (flag != flag2)
				{
					if (flag2)
					{
						this.cpe(redDotData.category, 1);
					}
					this.cpk(id, redDotData.category);
					this.cpy();
					Debug.Log(string.Format(a.jww(), id, redDotData.category, this.cpj(redDotData.category)));
				}
			}
			else
			{
				Debug.LogWarning(a.jwx() + id);
			}
		}
	}

	// Token: 0x06001708 RID: 5896 RVA: 0x000C531C File Offset: 0x000C351C
	private void cpa()
	{
		this.cqb();
		this.cpc();
		base.StartCoroutine(this.cpb());
	}

	// Token: 0x06001709 RID: 5897 RVA: 0x000C5338 File Offset: 0x000C3538
	public void eam(string a)
	{
		int num = 0;
		List<string> list = new List<string>();
		foreach (RedDotData redDotData in this.redDotDataList)
		{
			if (redDotData.category == a && redDotData.djd())
			{
				redDotData.djf();
				list.Add(redDotData.id);
				num++;
			}
		}
		if (num > 0)
		{
			this.khi[a] = 0;
			foreach (string text in list)
			{
				this.khl.Add(text);
			}
			this.khm.Add(a);
			this.cpl();
			this.cpy();
			Debug.Log(string.Format(a.jwy(), a, num));
		}
	}

	// Token: 0x0600170A RID: 5898 RVA: 0x000C5440 File Offset: 0x000C3640
	private void cjm()
	{
		try
		{
			MainController mainController = MainController.kfg;
			if (((mainController != null) ? mainController.saveManager : null) != null)
			{
				int currentSlot = MainController.kfg.saveManager.currentSlot;
				string @string = PlayerPrefs.GetString(string.Format(a.jwz(), currentSlot), a.jxa());
				if (!string.IsNullOrEmpty(@string))
				{
					RedDotSaveData redDotSaveData = JsonUtility.FromJson<RedDotSaveData>(@string);
					if (((redDotSaveData != null) ? redDotSaveData.redDotDataList : null) != null)
					{
						this.redDotDataList = redDotSaveData.redDotDataList;
						Debug.Log(string.Format(a.jxb(), currentSlot, this.redDotDataList.Count));
					}
				}
				else
				{
					Debug.Log(string.Format(a.jxc(), currentSlot));
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.jxd() + ex.Message);
			this.redDotDataList = new List<RedDotData>();
		}
	}

	// Token: 0x0600170B RID: 5899 RVA: 0x000C5530 File Offset: 0x000C3730
	private void mxi()
	{
		if (this.khj.Count == 0)
		{
			BarMonsterPurchase[] array = global::UnityEngine.Object.FindObjectsOfType<BarMonsterPurchase>();
			this.khj.AddRange(array);
		}
		this.khj.RemoveAll(new Predicate<BarMonsterPurchase>(RedDotManager.<>c.<>9.coo));
		foreach (BarMonsterPurchase barMonsterPurchase in this.khj)
		{
			if (!string.IsNullOrEmpty(barMonsterPurchase.monster_id))
			{
				bool flag = this.cpi(a.jxe() + barMonsterPurchase.monster_id);
				if (barMonsterPurchase.red_point != null)
				{
					barMonsterPurchase.red_point.SetActive(flag);
				}
			}
		}
	}

	// Token: 0x0600170C RID: 5900 RVA: 0x000C5604 File Offset: 0x000C3804
	private void fnv()
	{
		if (RedDotManager.khg == null)
		{
			RedDotManager.khg = this;
			this.cpa();
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x0600170D RID: 5901 RVA: 0x000C439C File Offset: 0x000C259C
	public void bum(BarDecorate a)
	{
		if (!this.khk.Contains(a))
		{
			this.khk.Add(a);
		}
	}

	// Token: 0x0600170E RID: 5902 RVA: 0x000C562C File Offset: 0x000C382C
	private void cqa()
	{
		MainController mainController = MainController.kfg;
		if (((mainController != null) ? mainController.saveManager : null) != null)
		{
			int currentSlot = MainController.kfg.saveManager.currentSlot;
			string text = string.Format(a.jxf(), currentSlot);
			string text2 = JsonUtility.ToJson(new RedDotSaveData
			{
				redDotDataList = this.redDotDataList
			});
			PlayerPrefs.SetString(text, text2);
			PlayerPrefs.Save();
			Debug.Log(string.Format(a.jxg(), currentSlot));
		}
	}

	// Token: 0x06001710 RID: 5904 RVA: 0x000C56E0 File Offset: 0x000C38E0
	private void nce(string a)
	{
		UIController uicontroller = UIController.oac;
		if (((uicontroller != null) ? uicontroller.uIMainMenu : null) != null)
		{
			UIMainMenu component = UIController.oac.uIMainMenu.GetComponent<UIMainMenu>();
			if (!(component != null))
			{
				Debug.LogWarning(a.jxp());
				return;
			}
			if (!(a == a.jxh()))
			{
				if (!(a == a.jxi()))
				{
					return;
				}
				if (component.decorate_red_point != null)
				{
					bool flag = this.cpj(a.jxm()) > 0;
					component.decorate_red_point.SetActive(flag);
					Debug.Log(string.Format(a.jxn(), flag, this.cpj(a.jxo())));
					return;
				}
			}
			else if (component.monster_red_point != null)
			{
				bool flag2 = this.cpj(a.jxj()) > 0;
				component.monster_red_point.SetActive(flag2);
				Debug.Log(string.Format(a.jxk(), flag2, this.cpj(a.jxl())));
				return;
			}
		}
		else
		{
			Debug.LogWarning(a.jxq());
		}
	}

	// Token: 0x06001711 RID: 5905 RVA: 0x000C57F8 File Offset: 0x000C39F8
	[CompilerGenerated]
	public static void mmv(Action<string> value)
	{
		Action<string> action = RedDotManager.OnRedDotChanged;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> action3 = (Action<string>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<string>>(ref RedDotManager.OnRedDotChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001712 RID: 5906 RVA: 0x000C582C File Offset: 0x000C3A2C
	public void bod(string a, string b)
	{
		if (!this.khh.ContainsKey(a))
		{
			RedDotData redDotData = new RedDotData(a, b);
			this.redDotDataList.Add(redDotData);
			this.khh[a] = redDotData;
			if (!this.khi.ContainsKey(b))
			{
				this.khi[b] = 0;
			}
			Debug.Log(a.jxr() + a + a.jxs() + b);
		}
	}

	// Token: 0x06001713 RID: 5907 RVA: 0x000C5899 File Offset: 0x000C3A99
	private void cpo(string a)
	{
		if (a.StartsWith(a.jvp()))
		{
			this.cpu(a);
			return;
		}
		if (a.StartsWith(a.hld()))
		{
			this.cpv(a);
		}
	}

	// Token: 0x06001714 RID: 5908 RVA: 0x000C58C4 File Offset: 0x000C3AC4
	private void cxw(string a)
	{
		UIController uicontroller = UIController.oac;
		if (((uicontroller != null) ? uicontroller.uIMainMenu : null) != null)
		{
			UIMainMenu component = UIController.oac.uIMainMenu.GetComponent<UIMainMenu>();
			if (!(component != null))
			{
				Debug.LogWarning(a.jyb());
				return;
			}
			if (!(a == a.jxt()))
			{
				if (!(a == a.jxu()))
				{
					return;
				}
				if (component.decorate_red_point != null)
				{
					bool flag = this.cpj(a.jxy()) > 0;
					component.decorate_red_point.SetActive(flag);
					Debug.Log(string.Format(a.jxz(), flag, this.cpj(a.jya())));
					return;
				}
			}
			else if (component.monster_red_point != null)
			{
				bool flag2 = this.cpj(a.jxv()) > 0;
				component.monster_red_point.SetActive(flag2);
				Debug.Log(string.Format(a.jxw(), flag2, this.cpj(a.jxx())));
				return;
			}
		}
		else
		{
			Debug.LogWarning(a.jyc());
		}
	}

	// Token: 0x06001715 RID: 5909 RVA: 0x000C59DC File Offset: 0x000C3BDC
	private void kpl(string a)
	{
		string text = a.Replace(a.jyd(), a.jye());
		bool flag = this.cpi(a);
		this.khk.RemoveAll(new Predicate<BarDecorate>(RedDotManager.<>c.<>9.con));
		foreach (BarDecorate barDecorate in this.khk)
		{
			if (barDecorate.data != null && barDecorate.data.id.ToString() == text && barDecorate.red_point != null)
			{
				barDecorate.red_point.SetActive(flag);
			}
		}
	}

	// Token: 0x06001716 RID: 5910 RVA: 0x000C5AA8 File Offset: 0x000C3CA8
	private void ole(string a)
	{
		string text = a.Replace(a.jyf(), a.jyg());
		bool flag = this.cpi(a);
		this.khk.RemoveAll(new Predicate<BarDecorate>(RedDotManager.<>c.<>9.con));
		foreach (BarDecorate barDecorate in this.khk)
		{
			if (barDecorate.data != null && barDecorate.data.id.ToString() == text && barDecorate.red_point != null)
			{
				barDecorate.red_point.SetActive(flag);
			}
		}
	}

	// Token: 0x06001717 RID: 5911 RVA: 0x000C5B74 File Offset: 0x000C3D74
	public void hge(string a)
	{
		int num = 0;
		List<string> list = new List<string>();
		foreach (RedDotData redDotData in this.redDotDataList)
		{
			if (redDotData.category == a && redDotData.djd())
			{
				redDotData.djf();
				list.Add(redDotData.id);
				num++;
			}
		}
		if (num > 0)
		{
			this.khi[a] = 0;
			foreach (string text in list)
			{
				this.khl.Add(text);
			}
			this.khm.Add(a);
			this.cpl();
			this.cpy();
			Debug.Log(string.Format(a.jyh(), a, num));
		}
	}

	// Token: 0x06001718 RID: 5912 RVA: 0x000C3722 File Offset: 0x000C1922
	public bool cpi(string a)
	{
		return this.khh.ContainsKey(a) && this.khh[a].djd();
	}

	// Token: 0x06001719 RID: 5913 RVA: 0x000C5604 File Offset: 0x000C3804
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		if (RedDotManager.khg == null)
		{
			RedDotManager.khg = this;
			this.cpa();
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x0600171A RID: 5914 RVA: 0x000C5C7C File Offset: 0x000C3E7C
	public void cqc()
	{
		this.khh.Clear();
		this.khi.Clear();
		this.cqb();
		this.cpc();
		Debug.Log(string.Format(a.jyi(), this.redDotDataList.Count));
		this.cqd();
	}

	// Token: 0x0600171B RID: 5915 RVA: 0x000C5CD0 File Offset: 0x000C3ED0
	private void cqb()
	{
		try
		{
			MainController mainController = MainController.kfg;
			if (((mainController != null) ? mainController.saveManager : null) != null)
			{
				int currentSlot = MainController.kfg.saveManager.currentSlot;
				string @string = PlayerPrefs.GetString(string.Format(a.jxf(), currentSlot), a.s());
				if (!string.IsNullOrEmpty(@string))
				{
					RedDotSaveData redDotSaveData = JsonUtility.FromJson<RedDotSaveData>(@string);
					if (((redDotSaveData != null) ? redDotSaveData.redDotDataList : null) != null)
					{
						this.redDotDataList = redDotSaveData.redDotDataList;
						Debug.Log(string.Format(a.jyj(), currentSlot, this.redDotDataList.Count));
					}
				}
				else
				{
					Debug.Log(string.Format(a.jyk(), currentSlot));
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.jyl() + ex.Message);
			this.redDotDataList = new List<RedDotData>();
		}
	}

	// Token: 0x0600171C RID: 5916 RVA: 0x000C5DC0 File Offset: 0x000C3FC0
	private void mjt()
	{
		if (this.khk.Count == 0)
		{
			BarDecorate[] array = global::UnityEngine.Object.FindObjectsOfType<BarDecorate>();
			this.khk.AddRange(array);
		}
		this.khk.RemoveAll(new Predicate<BarDecorate>(RedDotManager.<>c.<>9.cop));
		foreach (BarDecorate barDecorate in this.khk)
		{
			if (barDecorate.data != null)
			{
				bool flag = this.cpi(string.Format(a.jym(), barDecorate.data.id));
				if (barDecorate.red_point != null)
				{
					barDecorate.red_point.SetActive(flag);
				}
			}
		}
	}

	// Token: 0x0600171D RID: 5917 RVA: 0x000C44B0 File Offset: 0x000C26B0
	private void mym(string a = null, string b = null)
	{
		if (!string.IsNullOrEmpty(a))
		{
			this.khl.Add(a);
		}
		if (!string.IsNullOrEmpty(b))
		{
			this.khm.Add(b);
		}
		this.cpl();
	}

	// Token: 0x0600171E RID: 5918 RVA: 0x000C5E9C File Offset: 0x000C409C
	public void itt(string a)
	{
		if (this.khh.ContainsKey(a))
		{
			RedDotData redDotData = this.khh[a];
			bool flag = redDotData.djd();
			redDotData.djf();
			bool flag2 = redDotData.djd();
			if (flag != flag2)
			{
				if (!flag2)
				{
					this.cpe(redDotData.category, -1);
				}
				this.cpk(a, redDotData.category);
				this.cpy();
			}
			Debug.Log(a.jyn() + a);
		}
	}

	// Token: 0x0600171F RID: 5919 RVA: 0x000C5F10 File Offset: 0x000C4110
	private void cpx()
	{
		if (this.khk.Count == 0)
		{
			BarDecorate[] array = global::UnityEngine.Object.FindObjectsOfType<BarDecorate>();
			this.khk.AddRange(array);
		}
		this.khk.RemoveAll(new Predicate<BarDecorate>(RedDotManager.<>c.<>9.cop));
		foreach (BarDecorate barDecorate in this.khk)
		{
			if (barDecorate.data != null)
			{
				bool flag = this.cpi(string.Format(a.jgt(), barDecorate.data.id));
				if (barDecorate.red_point != null)
				{
					barDecorate.red_point.SetActive(flag);
				}
			}
		}
	}

	// Token: 0x06001720 RID: 5920 RVA: 0x000C5FEC File Offset: 0x000C41EC
	private void kac()
	{
		if (this.khj.Count == 0)
		{
			BarMonsterPurchase[] array = global::UnityEngine.Object.FindObjectsOfType<BarMonsterPurchase>();
			this.khj.AddRange(array);
		}
		this.khj.RemoveAll(new Predicate<BarMonsterPurchase>(RedDotManager.<>c.<>9.coo));
		foreach (BarMonsterPurchase barMonsterPurchase in this.khj)
		{
			if (!string.IsNullOrEmpty(barMonsterPurchase.monster_id))
			{
				bool flag = this.cpi(a.jyo() + barMonsterPurchase.monster_id);
				if (barMonsterPurchase.red_point != null)
				{
					barMonsterPurchase.red_point.SetActive(flag);
				}
			}
		}
	}

	// Token: 0x06001721 RID: 5921 RVA: 0x000C60C0 File Offset: 0x000C42C0
	private void ean(string a)
	{
		if (a.StartsWith(a.jyp()))
		{
			this.cpu(a);
			return;
		}
		if (a.StartsWith(a.jyq()))
		{
			this.cpv(a);
		}
	}

	// Token: 0x06001722 RID: 5922 RVA: 0x000C439C File Offset: 0x000C259C
	public void cga(BarDecorate a)
	{
		if (!this.khk.Contains(a))
		{
			this.khk.Add(a);
		}
	}

	// Token: 0x06001723 RID: 5923 RVA: 0x000C60EB File Offset: 0x000C42EB
	public void cpt(BarDecorate a)
	{
		this.khk.Remove(a);
	}

	// Token: 0x06001724 RID: 5924 RVA: 0x000C60FA File Offset: 0x000C42FA
	public int cpj(string a)
	{
		if (!this.khi.ContainsKey(a))
		{
			return 0;
		}
		return this.khi[a];
	}

	// Token: 0x06001725 RID: 5925 RVA: 0x000C6118 File Offset: 0x000C4318
	public void jhj()
	{
		this.khh.Clear();
		this.khi.Clear();
		this.cqb();
		this.cpc();
		Debug.Log(string.Format(a.jyr(), this.redDotDataList.Count));
		this.cqd();
	}

	// Token: 0x06001726 RID: 5926 RVA: 0x000C616C File Offset: 0x000C436C
	private void cpu(string a)
	{
		string text = a.Replace(a.jvp(), a.s());
		bool flag = this.cpi(a);
		this.khj.RemoveAll(new Predicate<BarMonsterPurchase>(RedDotManager.<>c.<>9.com));
		foreach (BarMonsterPurchase barMonsterPurchase in this.khj)
		{
			if (barMonsterPurchase.monster_id == text && barMonsterPurchase.red_point != null)
			{
				barMonsterPurchase.red_point.SetActive(flag);
			}
		}
	}

	// Token: 0x06001728 RID: 5928 RVA: 0x000C622C File Offset: 0x000C442C
	[CompilerGenerated]
	public static void jzx(Action<string> value)
	{
		Action<string> action = RedDotManager.OnRedDotChanged;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> action3 = (Action<string>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<string>>(ref RedDotManager.OnRedDotChanged, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001729 RID: 5929 RVA: 0x000C3722 File Offset: 0x000C1922
	public bool dnf(string a)
	{
		return this.khh.ContainsKey(a) && this.khh[a].djd();
	}

	// Token: 0x0600172A RID: 5930 RVA: 0x000C6260 File Offset: 0x000C4460
	private void dxl()
	{
		this.khi.Clear();
		foreach (RedDotData redDotData in this.redDotDataList)
		{
			if (!this.khi.ContainsKey(redDotData.category))
			{
				this.khi[redDotData.category] = 0;
			}
			if (redDotData.djd())
			{
				Dictionary<string, int> dictionary = this.khi;
				string category = redDotData.category;
				int num = dictionary[category];
				dictionary[category] = num + 1;
			}
		}
	}

	// Token: 0x0600172B RID: 5931 RVA: 0x000C6304 File Offset: 0x000C4504
	public void fkm()
	{
		this.redDotDataList.Clear();
		this.khh.Clear();
		this.khi.Clear();
		this.cpp();
		this.cqa();
		Debug.Log(a.jys());
	}

	// Token: 0x040006F3 RID: 1779
	[Header("小红点数据")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public List<RedDotData> redDotDataList = new List<RedDotData>();

	// Token: 0x040006F4 RID: 1780
	private Dictionary<string, RedDotData> khh = new Dictionary<string, RedDotData>();

	// Token: 0x040006F5 RID: 1781
	private Dictionary<string, int> khi = new Dictionary<string, int>();

	// Token: 0x040006F6 RID: 1782
	private List<BarMonsterPurchase> khj = new List<BarMonsterPurchase>();

	// Token: 0x040006F7 RID: 1783
	private List<BarDecorate> khk = new List<BarDecorate>();

	// Token: 0x040006FA RID: 1786
	private HashSet<string> khl = new HashSet<string>();

	// Token: 0x040006FB RID: 1787
	private HashSet<string> khm = new HashSet<string>();

	// Token: 0x040006FC RID: 1788
	private bool khn;

	// Token: 0x040006FD RID: 1789
	private bool kho;

	// Token: 0x040006FE RID: 1790
	private float khp;

	// Token: 0x040006FF RID: 1791
	private const float khq = 2f;
}
