using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000BE RID: 190
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class DecorateGlobalAbility : DecorateController
{
	// Token: 0x06000E58 RID: 3672 RVA: 0x0008E9E4 File Offset: 0x0008CBE4
	public override void bve()
	{
		if (string.IsNullOrEmpty(this.nsk) || string.IsNullOrEmpty(this.nsj))
		{
			return;
		}
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			gameObject.GetComponent<HeroManager>().blz(new SpecialAbility(this.nsj, float.Parse(this.nsk), int.Parse(this.data.lv.ToString()), a.s(), a.s()));
		}
		foreach (GameObject gameObject2 in TownMng.kli.heroicSpirits)
		{
			gameObject2.GetComponent<HeroManager>().blz(new SpecialAbility(this.nsj, float.Parse(this.nsk), int.Parse(this.data.lv.ToString()), a.s(), a.s()));
		}
	}

	// Token: 0x06000E59 RID: 3673 RVA: 0x000898E0 File Offset: 0x00087AE0
	public virtual void isj()
	{
		this.bve();
		this.bvd();
	}

	// Token: 0x06000E5A RID: 3674 RVA: 0x0008B74B File Offset: 0x0008994B
	private string fww()
	{
		return this.data.clw()[2];
	}

	// Token: 0x06000E5B RID: 3675 RVA: 0x0008EB0C File Offset: 0x0008CD0C
	public virtual void gxq()
	{
		if (string.IsNullOrEmpty(this.nsk) || string.IsNullOrEmpty(this.nsj))
		{
			return;
		}
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			gameObject.GetComponent<HeroManager>().blz(new SpecialAbility(this.nsj, float.Parse(this.nsk), int.Parse(this.data.lv.ToString()), a.ghg(), a.ghh()));
		}
		foreach (GameObject gameObject2 in TownMng.kli.heroicSpirits)
		{
			gameObject2.GetComponent<HeroManager>().blz(new SpecialAbility(this.nsj, float.Parse(this.nsk), int.Parse(this.data.lv.ToString()), a.ghi(), a.ghj()));
		}
	}

	// Token: 0x06000E5C RID: 3676 RVA: 0x000898E0 File Offset: 0x00087AE0
	public override void bvf()
	{
		this.bve();
		this.bvd();
	}

	// Token: 0x06000E5D RID: 3677 RVA: 0x0008EC34 File Offset: 0x0008CE34
	public override void bvd()
	{
		this.bve();
		if (string.IsNullOrEmpty(this.nsk) || string.IsNullOrEmpty(this.nsj))
		{
			Debug.LogError(a.ghk() + this.nsj + a.gek() + this.nsk);
			return;
		}
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			gameObject.GetComponent<HeroManager>().bly(new SpecialAbility(this.nsj, float.Parse(this.nsk), int.Parse(this.data.lv.ToString()), a.s(), a.s()));
		}
		foreach (GameObject gameObject2 in TownMng.kli.heroicSpirits)
		{
			gameObject2.GetComponent<HeroManager>().bly(new SpecialAbility(this.nsj, float.Parse(this.nsk), int.Parse(this.data.lv.ToString()), a.s(), a.s()));
		}
	}

	// Token: 0x17000061 RID: 97
	// (get) Token: 0x06000E5E RID: 3678 RVA: 0x0008B74B File Offset: 0x0008994B
	private string nsj
	{
		get
		{
			return this.data.clw()[2];
		}
	}

	// Token: 0x06000E5F RID: 3679 RVA: 0x00089A48 File Offset: 0x00087C48
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public override void RecycleBuilding()
	{
		base.RecycleBuilding();
	}

	// Token: 0x06000E60 RID: 3680 RVA: 0x0008ED80 File Offset: 0x0008CF80
	public virtual void cya(DecorateData a, bool b = true)
	{
		base.bux(a, b);
		Debug.Log(a.ghl());
	}

	// Token: 0x06000E61 RID: 3681 RVA: 0x00089A50 File Offset: 0x00087C50
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public override void Update()
	{
		base.Update();
	}

	// Token: 0x06000E62 RID: 3682 RVA: 0x00089A48 File Offset: 0x00087C48
	public virtual void fvs()
	{
		base.RecycleBuilding();
	}

	// Token: 0x06000E63 RID: 3683 RVA: 0x0008ED94 File Offset: 0x0008CF94
	public virtual void hlb(DecorateData a, bool b = true)
	{
		base.bux(a, b);
		Debug.Log(a.ghm());
	}

	// Token: 0x06000E64 RID: 3684 RVA: 0x0008EDA8 File Offset: 0x0008CFA8
	public virtual void eyo()
	{
		if (string.IsNullOrEmpty(this.nsk) || string.IsNullOrEmpty(this.nsj))
		{
			return;
		}
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			gameObject.GetComponent<HeroManager>().blz(new SpecialAbility(this.nsj, float.Parse(this.nsk), int.Parse(this.data.lv.ToString()), a.ghn(), a.gho()));
		}
		foreach (GameObject gameObject2 in TownMng.kli.heroicSpirits)
		{
			gameObject2.GetComponent<HeroManager>().blz(new SpecialAbility(this.nsj, float.Parse(this.nsk), int.Parse(this.data.lv.ToString()), a.ghp(), a.ghq()));
		}
	}

	// Token: 0x06000E65 RID: 3685 RVA: 0x00089A50 File Offset: 0x00087C50
	public virtual void jpt()
	{
		base.Update();
	}

	// Token: 0x06000E66 RID: 3686 RVA: 0x00089A50 File Offset: 0x00087C50
	public virtual void ffo()
	{
		base.Update();
	}

	// Token: 0x06000E67 RID: 3687 RVA: 0x0008B98D File Offset: 0x00089B8D
	private string oic()
	{
		return this.data.clw()[3];
	}

	// Token: 0x06000E68 RID: 3688 RVA: 0x0008EED0 File Offset: 0x0008D0D0
	public virtual void dqt(DecorateData a, bool b = true)
	{
		base.bux(a, b);
		Debug.Log(a.ghr());
	}

	// Token: 0x06000E69 RID: 3689 RVA: 0x0008B74B File Offset: 0x0008994B
	private string kkx()
	{
		return this.data.clw()[2];
	}

	// Token: 0x06000E6A RID: 3690 RVA: 0x0008EEE4 File Offset: 0x0008D0E4
	public virtual void dqv()
	{
		this.bve();
		if (string.IsNullOrEmpty(this.nsk) || string.IsNullOrEmpty(this.nsj))
		{
			Debug.LogError(a.ghs() + this.nsj + a.ght() + this.nsk);
			return;
		}
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			gameObject.GetComponent<HeroManager>().bly(new SpecialAbility(this.nsj, float.Parse(this.nsk), int.Parse(this.data.lv.ToString()), a.ghu(), a.ghv()));
		}
		foreach (GameObject gameObject2 in TownMng.kli.heroicSpirits)
		{
			gameObject2.GetComponent<HeroManager>().bly(new SpecialAbility(this.nsj, float.Parse(this.nsk), int.Parse(this.data.lv.ToString()), a.ghw(), a.ghx()));
		}
	}

	// Token: 0x06000E6B RID: 3691 RVA: 0x000898E0 File Offset: 0x00087AE0
	public virtual void hea()
	{
		this.bve();
		this.bvd();
	}

	// Token: 0x06000E6C RID: 3692 RVA: 0x0008F030 File Offset: 0x0008D230
	public virtual void kts()
	{
		this.bve();
		if (string.IsNullOrEmpty(this.nsk) || string.IsNullOrEmpty(this.nsj))
		{
			Debug.LogError(a.ghy() + this.nsj + a.ghz() + this.nsk);
			return;
		}
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			gameObject.GetComponent<HeroManager>().bly(new SpecialAbility(this.nsj, float.Parse(this.nsk), int.Parse(this.data.lv.ToString()), a.gia(), a.gib()));
		}
		foreach (GameObject gameObject2 in TownMng.kli.heroicSpirits)
		{
			gameObject2.GetComponent<HeroManager>().bly(new SpecialAbility(this.nsj, float.Parse(this.nsk), int.Parse(this.data.lv.ToString()), a.gic(), a.gid()));
		}
	}

	// Token: 0x06000E6D RID: 3693 RVA: 0x0008F17C File Offset: 0x0008D37C
	public virtual void grk()
	{
		this.bve();
		if (string.IsNullOrEmpty(this.nsk) || string.IsNullOrEmpty(this.nsj))
		{
			Debug.LogError(a.gie() + this.nsj + a.gif() + this.nsk);
			return;
		}
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			gameObject.GetComponent<HeroManager>().bly(new SpecialAbility(this.nsj, float.Parse(this.nsk), int.Parse(this.data.lv.ToString()), a.gig(), a.gih()));
		}
		foreach (GameObject gameObject2 in TownMng.kli.heroicSpirits)
		{
			gameObject2.GetComponent<HeroManager>().bly(new SpecialAbility(this.nsj, float.Parse(this.nsk), int.Parse(this.data.lv.ToString()), a.gii(), a.gij()));
		}
	}

	// Token: 0x06000E6F RID: 3695 RVA: 0x0008F2C8 File Offset: 0x0008D4C8
	public override void bux(DecorateData a, bool b = true)
	{
		base.bux(a, b);
		Debug.Log(a.gik());
	}

	// Token: 0x06000E70 RID: 3696 RVA: 0x00089A48 File Offset: 0x00087C48
	public virtual void clt()
	{
		base.RecycleBuilding();
	}

	// Token: 0x06000E71 RID: 3697 RVA: 0x0008F2DC File Offset: 0x0008D4DC
	public virtual void ety()
	{
		if (string.IsNullOrEmpty(this.nsk) || string.IsNullOrEmpty(this.nsj))
		{
			return;
		}
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			gameObject.GetComponent<HeroManager>().blz(new SpecialAbility(this.nsj, float.Parse(this.nsk), int.Parse(this.data.lv.ToString()), a.gil(), a.gim()));
		}
		foreach (GameObject gameObject2 in TownMng.kli.heroicSpirits)
		{
			gameObject2.GetComponent<HeroManager>().blz(new SpecialAbility(this.nsj, float.Parse(this.nsk), int.Parse(this.data.lv.ToString()), a.gin(), a.gio()));
		}
	}

	// Token: 0x17000062 RID: 98
	// (get) Token: 0x06000E72 RID: 3698 RVA: 0x0008B98D File Offset: 0x00089B8D
	private string nsk
	{
		get
		{
			return this.data.clw()[3];
		}
	}

	// Token: 0x06000E73 RID: 3699 RVA: 0x0008F404 File Offset: 0x0008D604
	public virtual void btw()
	{
		this.bve();
		if (string.IsNullOrEmpty(this.nsk) || string.IsNullOrEmpty(this.nsj))
		{
			Debug.LogError(a.gip() + this.nsj + a.giq() + this.nsk);
			return;
		}
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			gameObject.GetComponent<HeroManager>().bly(new SpecialAbility(this.nsj, float.Parse(this.nsk), int.Parse(this.data.lv.ToString()), a.gir(), a.gis()));
		}
		foreach (GameObject gameObject2 in TownMng.kli.heroicSpirits)
		{
			gameObject2.GetComponent<HeroManager>().bly(new SpecialAbility(this.nsj, float.Parse(this.nsk), int.Parse(this.data.lv.ToString()), a.git(), a.giu()));
		}
	}

	// Token: 0x06000E74 RID: 3700 RVA: 0x00089A48 File Offset: 0x00087C48
	public virtual void hjb()
	{
		base.RecycleBuilding();
	}

	// Token: 0x06000E75 RID: 3701 RVA: 0x00089A50 File Offset: 0x00087C50
	public virtual void wd()
	{
		base.Update();
	}

	// Token: 0x06000E76 RID: 3702 RVA: 0x0008B98D File Offset: 0x00089B8D
	private string mfu()
	{
		return this.data.clw()[3];
	}

	// Token: 0x06000E77 RID: 3703 RVA: 0x0008B98D File Offset: 0x00089B8D
	private string lbd()
	{
		return this.data.clw()[3];
	}

	// Token: 0x06000E78 RID: 3704 RVA: 0x0008B98D File Offset: 0x00089B8D
	private string cql()
	{
		return this.data.clw()[3];
	}

	// Token: 0x06000E79 RID: 3705 RVA: 0x00089A50 File Offset: 0x00087C50
	public virtual void kys()
	{
		base.Update();
	}

	// Token: 0x06000E7A RID: 3706 RVA: 0x0008B74B File Offset: 0x0008994B
	private string flr()
	{
		return this.data.clw()[2];
	}
}
