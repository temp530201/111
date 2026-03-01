using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000BD RID: 189
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class DecorateGeneAbility : DecorateController
{
	// Token: 0x06000E3B RID: 3643 RVA: 0x00089A50 File Offset: 0x00087C50
	public virtual void naf()
	{
		base.Update();
	}

	// Token: 0x06000E3C RID: 3644 RVA: 0x0008B74B File Offset: 0x0008994B
	private string grc()
	{
		return this.data.clw()[2];
	}

	// Token: 0x1700005F RID: 95
	// (get) Token: 0x06000E3D RID: 3645 RVA: 0x0008B98D File Offset: 0x00089B8D
	private string nsh
	{
		get
		{
			return this.data.clw()[3];
		}
	}

	// Token: 0x06000E3E RID: 3646 RVA: 0x0008B98D File Offset: 0x00089B8D
	private string ojj()
	{
		return this.data.clw()[3];
	}

	// Token: 0x06000E3F RID: 3647 RVA: 0x000898E0 File Offset: 0x00087AE0
	public virtual void nqp()
	{
		this.bve();
		this.bvd();
	}

	// Token: 0x06000E40 RID: 3648 RVA: 0x0008E4F4 File Offset: 0x0008C6F4
	public override void bvd()
	{
		this.bve();
		if (string.IsNullOrEmpty(this.nsf) || string.IsNullOrEmpty(this.nsh) || string.IsNullOrEmpty(this.nsg))
		{
			Debug.LogError(string.Concat(new string[]
			{
				a.ggy(),
				this.nsf,
				a.ggz(),
				this.nsh,
				a.gha(),
				this.nsg,
				a.ghb(),
				this.nsi
			}));
			return;
		}
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			if (gameObject.GetComponent<HeroManager>().heroUnit.nqy.Contains(this.nsg))
			{
				gameObject.GetComponent<HeroManager>().bly(new SpecialAbility(this.nsf, float.Parse(this.nsh), int.Parse(this.data.lv.ToString()), this.nsi, a.s()));
			}
		}
		foreach (GameObject gameObject2 in TownMng.kli.heroicSpirits)
		{
			if (gameObject2.GetComponent<HeroManager>().heroUnit.nqy.Contains(this.nsg))
			{
				gameObject2.GetComponent<HeroManager>().bly(new SpecialAbility(this.nsf, float.Parse(this.nsh), int.Parse(this.data.lv.ToString()), this.nsi, a.s()));
			}
		}
	}

	// Token: 0x06000E41 RID: 3649 RVA: 0x0008E6C4 File Offset: 0x0008C8C4
	public override void bve()
	{
		if (string.IsNullOrEmpty(this.nsf) || string.IsNullOrEmpty(this.nsh) || string.IsNullOrEmpty(this.nsg))
		{
			return;
		}
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			if (gameObject.GetComponent<HeroManager>().heroUnit.nqy.Contains(this.nsg))
			{
				gameObject.GetComponent<HeroManager>().blz(new SpecialAbility(this.nsf, float.Parse(this.nsh), int.Parse(this.data.lv.ToString()), this.nsi, a.s()));
			}
		}
		foreach (GameObject gameObject2 in TownMng.kli.heroicSpirits)
		{
			if (gameObject2.GetComponent<HeroManager>().heroUnit.nqy.Contains(this.nsg))
			{
				gameObject2.GetComponent<HeroManager>().blz(new SpecialAbility(this.nsf, float.Parse(this.nsh), int.Parse(this.data.lv.ToString()), this.nsi, a.s()));
			}
		}
	}

	// Token: 0x06000E42 RID: 3650 RVA: 0x00089EBB File Offset: 0x000880BB
	public virtual void ghd()
	{
		this.bve();
		base.RecycleBuilding();
	}

	// Token: 0x06000E43 RID: 3651 RVA: 0x00089A50 File Offset: 0x00087C50
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public override void Update()
	{
		base.Update();
	}

	// Token: 0x06000E44 RID: 3652 RVA: 0x000898E0 File Offset: 0x00087AE0
	public override void bvf()
	{
		this.bve();
		this.bvd();
	}

	// Token: 0x06000E45 RID: 3653 RVA: 0x0008E838 File Offset: 0x0008CA38
	private string bul()
	{
		return this.data.clw()[4];
	}

	// Token: 0x06000E46 RID: 3654 RVA: 0x0008991A File Offset: 0x00087B1A
	private string goq()
	{
		return this.data.clw()[1];
	}

	// Token: 0x06000E47 RID: 3655 RVA: 0x0008991A File Offset: 0x00087B1A
	private string fed()
	{
		return this.data.clw()[1];
	}

	// Token: 0x1700005D RID: 93
	// (get) Token: 0x06000E48 RID: 3656 RVA: 0x0008B74B File Offset: 0x0008994B
	private string nsf
	{
		get
		{
			return this.data.clw()[2];
		}
	}

	// Token: 0x06000E49 RID: 3657 RVA: 0x000049F8 File Offset: 0x00002BF8
	public virtual void klb(GameObject a)
	{
	}

	// Token: 0x06000E4A RID: 3658 RVA: 0x0008B98D File Offset: 0x00089B8D
	private string fxc()
	{
		return this.data.clw()[3];
	}

	// Token: 0x06000E4B RID: 3659 RVA: 0x00089EBB File Offset: 0x000880BB
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public override void RecycleBuilding()
	{
		this.bve();
		base.RecycleBuilding();
	}

	// Token: 0x06000E4C RID: 3660 RVA: 0x0008991A File Offset: 0x00087B1A
	private string nbz()
	{
		return this.data.clw()[1];
	}

	// Token: 0x17000060 RID: 96
	// (get) Token: 0x06000E4D RID: 3661 RVA: 0x0008E838 File Offset: 0x0008CA38
	private string nsi
	{
		get
		{
			return this.data.clw()[4];
		}
	}

	// Token: 0x06000E4F RID: 3663 RVA: 0x000898E0 File Offset: 0x00087AE0
	public virtual void juo()
	{
		this.bve();
		this.bvd();
	}

	// Token: 0x06000E50 RID: 3664 RVA: 0x0008E838 File Offset: 0x0008CA38
	private string njg()
	{
		return this.data.clw()[4];
	}

	// Token: 0x06000E51 RID: 3665 RVA: 0x0008E847 File Offset: 0x0008CA47
	public override void bux(DecorateData a, bool b = true)
	{
		base.bux(a, b);
		Debug.Log(a.ghc());
	}

	// Token: 0x06000E52 RID: 3666 RVA: 0x0008E85C File Offset: 0x0008CA5C
	public virtual void ldn()
	{
		if (string.IsNullOrEmpty(this.nsf) || string.IsNullOrEmpty(this.nsh) || string.IsNullOrEmpty(this.nsg))
		{
			return;
		}
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			if (gameObject.GetComponent<HeroManager>().heroUnit.nqy.Contains(this.nsg))
			{
				gameObject.GetComponent<HeroManager>().blz(new SpecialAbility(this.nsf, float.Parse(this.nsh), int.Parse(this.data.lv.ToString()), this.nsi, a.ghd()));
			}
		}
		foreach (GameObject gameObject2 in TownMng.kli.heroicSpirits)
		{
			if (gameObject2.GetComponent<HeroManager>().heroUnit.nqy.Contains(this.nsg))
			{
				gameObject2.GetComponent<HeroManager>().blz(new SpecialAbility(this.nsf, float.Parse(this.nsh), int.Parse(this.data.lv.ToString()), this.nsi, a.ghe()));
			}
		}
	}

	// Token: 0x06000E53 RID: 3667 RVA: 0x000049F8 File Offset: 0x00002BF8
	public override void bwa(GameObject a)
	{
	}

	// Token: 0x06000E54 RID: 3668 RVA: 0x0008E9D0 File Offset: 0x0008CBD0
	public virtual void dqc(DecorateData a, bool b = true)
	{
		base.bux(a, b);
		Debug.Log(a.ghf());
	}

	// Token: 0x06000E55 RID: 3669 RVA: 0x0008991A File Offset: 0x00087B1A
	private string bhj()
	{
		return this.data.clw()[1];
	}

	// Token: 0x1700005E RID: 94
	// (get) Token: 0x06000E56 RID: 3670 RVA: 0x0008991A File Offset: 0x00087B1A
	private string nsg
	{
		get
		{
			return this.data.clw()[1];
		}
	}

	// Token: 0x06000E57 RID: 3671 RVA: 0x00089A50 File Offset: 0x00087C50
	public virtual void fzx()
	{
		base.Update();
	}
}
