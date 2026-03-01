using System;
using System.Collections.Generic;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000B5 RID: 181
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class DecorateBar : DecorateController
{
	// Token: 0x06000D22 RID: 3362 RVA: 0x000898E0 File Offset: 0x00087AE0
	public virtual void nuc()
	{
		this.bve();
		this.bvd();
	}

	// Token: 0x17000050 RID: 80
	// (get) Token: 0x06000D23 RID: 3363 RVA: 0x000898EE File Offset: 0x00087AEE
	// (set) Token: 0x06000D43 RID: 3395 RVA: 0x00089A02 File Offset: 0x00087C02
	public List<string> nrs
	{
		get
		{
			if (MenuDataManager.kfu.bar_data == null)
			{
				MenuDataManager.kfu.bar_data = new DecorateBarData();
			}
			return MenuDataManager.kfu.bar_data.residents;
		}
		set
		{
			if (MenuDataManager.kfu.bar_data == null)
			{
				MenuDataManager.kfu.bar_data = new DecorateBarData();
			}
			MenuDataManager.kfu.bar_data.residents = value;
		}
	}

	// Token: 0x06000D24 RID: 3364 RVA: 0x0008991A File Offset: 0x00087B1A
	public string lqs()
	{
		return this.data.clw()[1];
	}

	// Token: 0x06000D25 RID: 3365 RVA: 0x0008991A File Offset: 0x00087B1A
	public string fky()
	{
		return this.data.clw()[1];
	}

	// Token: 0x06000D26 RID: 3366 RVA: 0x00089929 File Offset: 0x00087B29
	public void buz(GameObject a)
	{
		gi.dtl(base.gameObject, a.bcb());
		this.bvb(a);
	}

	// Token: 0x06000D27 RID: 3367 RVA: 0x000049F8 File Offset: 0x00002BF8
	public virtual void dx()
	{
	}

	// Token: 0x06000D28 RID: 3368 RVA: 0x00089944 File Offset: 0x00087B44
	public void bvb(GameObject a)
	{
		if (a == null)
		{
			Debug.LogError(a.fwi());
			return;
		}
		HeroManager component = a.GetComponent<HeroManager>();
		if (component == null || component.heroUnit == null)
		{
			Debug.LogError(a.fwj());
			return;
		}
		string guid = component.heroUnit.guid;
		if (string.IsNullOrEmpty(guid))
		{
			Debug.LogError(a.fwk());
			return;
		}
		int num = this.nrs.IndexOf(guid);
		if (num == -1)
		{
			Debug.LogWarning(a.fwl() + guid + a.fwm());
			return;
		}
		this.nrs.RemoveAt(num);
		Debug.Log(string.Format(a.fwn(), guid, this.nrs.Count));
	}

	// Token: 0x1700004F RID: 79
	// (get) Token: 0x06000D29 RID: 3369 RVA: 0x0008991A File Offset: 0x00087B1A
	public string nrr
	{
		get
		{
			return this.data.clw()[1];
		}
	}

	// Token: 0x06000D2A RID: 3370 RVA: 0x000899FA File Offset: 0x00087BFA
	public virtual void fas()
	{
		this.bve();
	}

	// Token: 0x06000D2B RID: 3371 RVA: 0x00089A02 File Offset: 0x00087C02
	public void dbj(List<string> a)
	{
		if (MenuDataManager.kfu.bar_data == null)
		{
			MenuDataManager.kfu.bar_data = new DecorateBarData();
		}
		MenuDataManager.kfu.bar_data.residents = a;
	}

	// Token: 0x06000D2C RID: 3372 RVA: 0x000898EE File Offset: 0x00087AEE
	public List<string> fai()
	{
		if (MenuDataManager.kfu.bar_data == null)
		{
			MenuDataManager.kfu.bar_data = new DecorateBarData();
		}
		return MenuDataManager.kfu.bar_data.residents;
	}

	// Token: 0x06000D2D RID: 3373 RVA: 0x00089A2F File Offset: 0x00087C2F
	public void ir(GameObject a)
	{
		gi.dtl(base.gameObject, a.fwo());
		this.bvb(a);
	}

	// Token: 0x06000D2E RID: 3374 RVA: 0x00089A48 File Offset: 0x00087C48
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public override void RecycleBuilding()
	{
		base.RecycleBuilding();
	}

	// Token: 0x06000D2F RID: 3375 RVA: 0x000049F8 File Offset: 0x00002BF8
	public virtual void mdo()
	{
	}

	// Token: 0x06000D30 RID: 3376 RVA: 0x00089A50 File Offset: 0x00087C50
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public override void Update()
	{
		base.Update();
	}

	// Token: 0x06000D31 RID: 3377 RVA: 0x00089A58 File Offset: 0x00087C58
	public void buy(GameObject a)
	{
		gi.dtl(base.gameObject, a.bcb());
		this.bva(a);
	}

	// Token: 0x06000D32 RID: 3378 RVA: 0x00089A71 File Offset: 0x00087C71
	public void nqh(GameObject a)
	{
		gi.dtl(base.gameObject, a.fwp());
		this.bva(a);
	}

	// Token: 0x06000D33 RID: 3379 RVA: 0x00089A8C File Offset: 0x00087C8C
	public void bva(GameObject a)
	{
		if (a == null)
		{
			Debug.LogError(a.fwq());
			return;
		}
		HeroManager component = a.GetComponent<HeroManager>();
		if (component == null || component.heroUnit == null)
		{
			Debug.LogError(a.fwr());
			return;
		}
		string guid = component.heroUnit.guid;
		if (string.IsNullOrEmpty(guid))
		{
			Debug.LogError(a.fws());
			return;
		}
		if (this.nrs.Contains(guid))
		{
			Debug.LogError(a.fwt() + guid + a.fwu());
			return;
		}
		this.nrs.Add(guid);
		Debug.Log(string.Format(a.fwv(), guid, this.nrs.Count));
		this.bvc();
	}

	// Token: 0x06000D34 RID: 3380 RVA: 0x00089B48 File Offset: 0x00087D48
	private void bvc()
	{
		if (TownMng.kli == null)
		{
			Debug.LogWarning(a.fww());
			return;
		}
		for (int i = this.nrs.Count - 1; i >= 0; i--)
		{
			string text = this.nrs[i];
			if (string.IsNullOrEmpty(text))
			{
				this.nrs.RemoveAt(i);
				Debug.Log(string.Format(a.fwx(), i));
			}
			else if (TownMng.kli.czk(text) == null)
			{
				this.nrs.RemoveAt(i);
				Debug.Log(a.fwy() + text + a.fwz());
			}
		}
	}

	// Token: 0x06000D35 RID: 3381 RVA: 0x000049F8 File Offset: 0x00002BF8
	public override void bve()
	{
	}

	// Token: 0x06000D36 RID: 3382 RVA: 0x00089BF1 File Offset: 0x00087DF1
	public override void bux(DecorateData a, bool b = true)
	{
		base.bux(a, b);
		if (MenuDataManager.kfu.bar_data == null)
		{
			MenuDataManager.kfu.bar_data = new DecorateBarData();
		}
		Debug.Log(a.fxa());
	}

	// Token: 0x06000D37 RID: 3383 RVA: 0x00089C20 File Offset: 0x00087E20
	public void ong(GameObject a)
	{
		if (a == null)
		{
			Debug.LogError(a.fxb());
			return;
		}
		HeroManager component = a.GetComponent<HeroManager>();
		if (component == null || component.heroUnit == null)
		{
			Debug.LogError(a.fxc());
			return;
		}
		string guid = component.heroUnit.guid;
		if (string.IsNullOrEmpty(guid))
		{
			Debug.LogError(a.fxd());
			return;
		}
		if (this.nrs.Contains(guid))
		{
			Debug.LogError(a.fxe() + guid + a.fxf());
			return;
		}
		this.nrs.Add(guid);
		Debug.Log(string.Format(a.fxg(), guid, this.nrs.Count));
		this.bvc();
	}

	// Token: 0x06000D38 RID: 3384 RVA: 0x00089CD9 File Offset: 0x00087ED9
	public virtual void fgf(DecorateData a, bool b = true)
	{
		base.bux(a, b);
		if (MenuDataManager.kfu.bar_data == null)
		{
			MenuDataManager.kfu.bar_data = new DecorateBarData();
		}
		Debug.Log(a.fxh());
	}

	// Token: 0x06000D3A RID: 3386 RVA: 0x000898E0 File Offset: 0x00087AE0
	public override void bvf()
	{
		this.bve();
		this.bvd();
	}

	// Token: 0x06000D3B RID: 3387 RVA: 0x00089A48 File Offset: 0x00087C48
	public virtual void gvd()
	{
		base.RecycleBuilding();
	}

	// Token: 0x06000D3C RID: 3388 RVA: 0x00089D10 File Offset: 0x00087F10
	public void lfl(GameObject a)
	{
		gi.dtl(base.gameObject, a.fxi());
		this.bvb(a);
	}

	// Token: 0x06000D3D RID: 3389 RVA: 0x000898EE File Offset: 0x00087AEE
	public List<string> hja()
	{
		if (MenuDataManager.kfu.bar_data == null)
		{
			MenuDataManager.kfu.bar_data = new DecorateBarData();
		}
		return MenuDataManager.kfu.bar_data.residents;
	}

	// Token: 0x06000D3E RID: 3390 RVA: 0x00089D29 File Offset: 0x00087F29
	public void cbg(GameObject a)
	{
		gi.dtl(base.gameObject, a.fxj());
		this.bva(a);
	}

	// Token: 0x06000D3F RID: 3391 RVA: 0x00089D42 File Offset: 0x00087F42
	public void nsu(GameObject a)
	{
		gi.dtl(base.gameObject, a.fxk());
		this.bva(a);
	}

	// Token: 0x06000D40 RID: 3392 RVA: 0x00089A48 File Offset: 0x00087C48
	public virtual void bvh()
	{
		base.RecycleBuilding();
	}

	// Token: 0x06000D41 RID: 3393 RVA: 0x000899FA File Offset: 0x00087BFA
	public virtual void itg()
	{
		this.bve();
	}

	// Token: 0x06000D42 RID: 3394 RVA: 0x00089A48 File Offset: 0x00087C48
	public virtual void blz()
	{
		base.RecycleBuilding();
	}

	// Token: 0x06000D44 RID: 3396 RVA: 0x000898EE File Offset: 0x00087AEE
	public List<string> kkb()
	{
		if (MenuDataManager.kfu.bar_data == null)
		{
			MenuDataManager.kfu.bar_data = new DecorateBarData();
		}
		return MenuDataManager.kfu.bar_data.residents;
	}

	// Token: 0x06000D45 RID: 3397 RVA: 0x000898E0 File Offset: 0x00087AE0
	public virtual void mur()
	{
		this.bve();
		this.bvd();
	}

	// Token: 0x06000D46 RID: 3398 RVA: 0x000049F8 File Offset: 0x00002BF8
	public virtual void brb()
	{
	}

	// Token: 0x06000D47 RID: 3399 RVA: 0x000049F8 File Offset: 0x00002BF8
	public virtual void jul()
	{
	}

	// Token: 0x06000D48 RID: 3400 RVA: 0x00089D5B File Offset: 0x00087F5B
	public virtual void kau(DecorateData a, bool b = true)
	{
		base.bux(a, b);
		if (MenuDataManager.kfu.bar_data == null)
		{
			MenuDataManager.kfu.bar_data = new DecorateBarData();
		}
		Debug.Log(a.fxl());
	}

	// Token: 0x06000D49 RID: 3401 RVA: 0x000899FA File Offset: 0x00087BFA
	public override void bvd()
	{
		this.bve();
	}

	// Token: 0x06000D4A RID: 3402 RVA: 0x000898E0 File Offset: 0x00087AE0
	public virtual void erk()
	{
		this.bve();
		this.bvd();
	}

	// Token: 0x06000D4B RID: 3403 RVA: 0x00089D8C File Offset: 0x00087F8C
	public void bhe(GameObject a)
	{
		if (a == null)
		{
			Debug.LogError(a.fxm());
			return;
		}
		HeroManager component = a.GetComponent<HeroManager>();
		if (component == null || component.heroUnit == null)
		{
			Debug.LogError(a.fxn());
			return;
		}
		string guid = component.heroUnit.guid;
		if (string.IsNullOrEmpty(guid))
		{
			Debug.LogError(a.fxo());
			return;
		}
		if (this.nrs.Contains(guid))
		{
			Debug.LogError(a.fxp() + guid + a.fxq());
			return;
		}
		this.nrs.Add(guid);
		Debug.Log(string.Format(a.fxr(), guid, this.nrs.Count));
		this.bvc();
	}
}
