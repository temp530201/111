using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000C6 RID: 198
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class DecorateSpecialAbility : DecorateController
{
	// Token: 0x17000069 RID: 105
	// (get) Token: 0x06000F0E RID: 3854 RVA: 0x0008A161 File Offset: 0x00088361
	private string[] nsr
	{
		get
		{
			return this.data.clw()[1].Split('|', StringSplitOptions.None);
		}
	}

	// Token: 0x06000F0F RID: 3855 RVA: 0x000898E0 File Offset: 0x00087AE0
	public virtual void kio()
	{
		this.bve();
		this.bvd();
	}

	// Token: 0x06000F10 RID: 3856 RVA: 0x0008A545 File Offset: 0x00088745
	private string[] hyj()
	{
		return this.data.clw()[2].Split('<', StringSplitOptions.None);
	}

	// Token: 0x06000F11 RID: 3857 RVA: 0x000898E0 File Offset: 0x00087AE0
	public virtual void dzc()
	{
		this.bve();
		this.bvd();
	}

	// Token: 0x06000F12 RID: 3858 RVA: 0x00092B00 File Offset: 0x00090D00
	public override void bvd()
	{
		this.bve();
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			for (int i = 0; i < this.nsr.Length; i++)
			{
				if (!string.IsNullOrEmpty(this.nsr[i]) && i < this.nss.Length && i < this.nst.Length)
				{
					if (string.IsNullOrEmpty(this.nss[i]) || string.IsNullOrEmpty(this.nst[i]))
					{
						Debug.LogError(string.Concat(new string[]
						{
							a.fxx(),
							this.nsr[i],
							a.fxy(),
							this.nss[i],
							a.fxz(),
							this.nst[i]
						}));
					}
					else if (this.nsr[i] == gameObject.GetComponent<HeroManager>().heroUnit.id)
					{
						gameObject.GetComponent<HeroManager>().bly(new SpecialAbility(this.nss[i], float.Parse(this.nst[i]), int.Parse(this.data.lv.ToString()), a.s(), a.s()));
					}
				}
			}
		}
		foreach (GameObject gameObject2 in TownMng.kli.heroicSpirits)
		{
			for (int j = 0; j < this.nsr.Length; j++)
			{
				if (!string.IsNullOrEmpty(this.nsr[j]) && j < this.nss.Length && j < this.nst.Length && !string.IsNullOrEmpty(this.nss[j]) && !string.IsNullOrEmpty(this.nst[j]) && this.nsr[j] == gameObject2.GetComponent<HeroManager>().heroUnit.id)
				{
					gameObject2.GetComponent<HeroManager>().bly(new SpecialAbility(this.nss[j], float.Parse(this.nst[j]), int.Parse(this.data.lv.ToString()), a.s(), a.s()));
				}
			}
		}
	}

	// Token: 0x06000F13 RID: 3859 RVA: 0x00092DA0 File Offset: 0x00090FA0
	public virtual void kas(DecorateData a, bool b = true)
	{
		base.bux(a, b);
		Debug.Log(a.gmk());
	}

	// Token: 0x06000F14 RID: 3860 RVA: 0x000049F8 File Offset: 0x00002BF8
	public override void bwa(GameObject a)
	{
	}

	// Token: 0x06000F15 RID: 3861 RVA: 0x00089EBB File Offset: 0x000880BB
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public override void RecycleBuilding()
	{
		this.bve();
		base.RecycleBuilding();
	}

	// Token: 0x06000F16 RID: 3862 RVA: 0x00092DB4 File Offset: 0x00090FB4
	private string[] lwo()
	{
		return this.data.clw()[1].Split('\u0014', StringSplitOptions.None);
	}

	// Token: 0x06000F17 RID: 3863 RVA: 0x000898E0 File Offset: 0x00087AE0
	public virtual void ibn()
	{
		this.bve();
		this.bvd();
	}

	// Token: 0x06000F18 RID: 3864 RVA: 0x000898E0 File Offset: 0x00087AE0
	public virtual void orz()
	{
		this.bve();
		this.bvd();
	}

	// Token: 0x06000F19 RID: 3865 RVA: 0x00092DCB File Offset: 0x00090FCB
	private string[] mjo()
	{
		return this.data.clw()[1].Split('\v', StringSplitOptions.None);
	}

	// Token: 0x06000F1A RID: 3866 RVA: 0x00089A50 File Offset: 0x00087C50
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public override void Update()
	{
		base.Update();
	}

	// Token: 0x06000F1B RID: 3867 RVA: 0x000898E0 File Offset: 0x00087AE0
	public override void bvf()
	{
		this.bve();
		this.bvd();
	}

	// Token: 0x1700006A RID: 106
	// (get) Token: 0x06000F1C RID: 3868 RVA: 0x00089EA4 File Offset: 0x000880A4
	private string[] nss
	{
		get
		{
			return this.data.clw()[2].Split('|', StringSplitOptions.None);
		}
	}

	// Token: 0x06000F1D RID: 3869 RVA: 0x00092DE4 File Offset: 0x00090FE4
	public virtual void mbs()
	{
		this.bve();
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			for (int i = 0; i < this.nsr.Length; i++)
			{
				if (!string.IsNullOrEmpty(this.nsr[i]) && i < this.nss.Length && i < this.nst.Length)
				{
					if (string.IsNullOrEmpty(this.nss[i]) || string.IsNullOrEmpty(this.nst[i]))
					{
						Debug.LogError(string.Concat(new string[]
						{
							a.gml(),
							this.nsr[i],
							a.gmm(),
							this.nss[i],
							a.gmn(),
							this.nst[i]
						}));
					}
					else if (this.nsr[i] == gameObject.GetComponent<HeroManager>().heroUnit.id)
					{
						gameObject.GetComponent<HeroManager>().bly(new SpecialAbility(this.nss[i], float.Parse(this.nst[i]), int.Parse(this.data.lv.ToString()), a.gmo(), a.gmp()));
					}
				}
			}
		}
		foreach (GameObject gameObject2 in TownMng.kli.heroicSpirits)
		{
			for (int j = 0; j < this.nsr.Length; j++)
			{
				if (!string.IsNullOrEmpty(this.nsr[j]) && j < this.nss.Length && j < this.nst.Length && !string.IsNullOrEmpty(this.nss[j]) && !string.IsNullOrEmpty(this.nst[j]) && this.nsr[j] == gameObject2.GetComponent<HeroManager>().heroUnit.id)
				{
					gameObject2.GetComponent<HeroManager>().bly(new SpecialAbility(this.nss[j], float.Parse(this.nst[j]), int.Parse(this.data.lv.ToString()), a.gmq(), a.gmr()));
				}
			}
		}
	}

	// Token: 0x06000F1E RID: 3870 RVA: 0x00093084 File Offset: 0x00091284
	public virtual void etf()
	{
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			for (int i = 0; i < this.nsr.Length; i++)
			{
				if (!string.IsNullOrEmpty(this.nsr[i]) && i < this.nss.Length && i < this.nst.Length && !string.IsNullOrEmpty(this.nss[i]) && !string.IsNullOrEmpty(this.nst[i]) && this.nsr[i] == gameObject.GetComponent<HeroManager>().heroUnit.id)
				{
					gameObject.GetComponent<HeroManager>().blz(new SpecialAbility(this.nss[i], float.Parse(this.nst[i]), int.Parse(this.data.lv.ToString()), a.gms(), a.gmt()));
				}
			}
		}
		foreach (GameObject gameObject2 in TownMng.kli.heroicSpirits)
		{
			for (int j = 0; j < this.nsr.Length; j++)
			{
				if (!string.IsNullOrEmpty(this.nsr[j]) && j < this.nss.Length && j < this.nst.Length && !string.IsNullOrEmpty(this.nss[j]) && !string.IsNullOrEmpty(this.nst[j]) && this.nsr[j] == gameObject2.GetComponent<HeroManager>().heroUnit.id)
				{
					gameObject2.GetComponent<HeroManager>().blz(new SpecialAbility(this.nss[j], float.Parse(this.nst[j]), int.Parse(this.data.lv.ToString()), a.gmu(), a.gmv()));
				}
			}
		}
	}

	// Token: 0x06000F1F RID: 3871 RVA: 0x000932BC File Offset: 0x000914BC
	private string[] npl()
	{
		return this.data.clw()[2].Split((char)(-47), StringSplitOptions.None);
	}

	// Token: 0x06000F20 RID: 3872 RVA: 0x0008E847 File Offset: 0x0008CA47
	public override void bux(DecorateData a, bool b = true)
	{
		base.bux(a, b);
		Debug.Log(a.ghc());
	}

	// Token: 0x06000F22 RID: 3874 RVA: 0x000932D3 File Offset: 0x000914D3
	private string[] khx()
	{
		return this.data.clw()[1].Split((char)(-59), StringSplitOptions.None);
	}

	// Token: 0x06000F23 RID: 3875 RVA: 0x000932EC File Offset: 0x000914EC
	public virtual void edq()
	{
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			for (int i = 0; i < this.nsr.Length; i++)
			{
				if (!string.IsNullOrEmpty(this.nsr[i]) && i < this.nss.Length && i < this.nst.Length && !string.IsNullOrEmpty(this.nss[i]) && !string.IsNullOrEmpty(this.nst[i]) && this.nsr[i] == gameObject.GetComponent<HeroManager>().heroUnit.id)
				{
					gameObject.GetComponent<HeroManager>().blz(new SpecialAbility(this.nss[i], float.Parse(this.nst[i]), int.Parse(this.data.lv.ToString()), a.gmw(), a.gmx()));
				}
			}
		}
		foreach (GameObject gameObject2 in TownMng.kli.heroicSpirits)
		{
			for (int j = 0; j < this.nsr.Length; j++)
			{
				if (!string.IsNullOrEmpty(this.nsr[j]) && j < this.nss.Length && j < this.nst.Length && !string.IsNullOrEmpty(this.nss[j]) && !string.IsNullOrEmpty(this.nst[j]) && this.nsr[j] == gameObject2.GetComponent<HeroManager>().heroUnit.id)
				{
					gameObject2.GetComponent<HeroManager>().blz(new SpecialAbility(this.nss[j], float.Parse(this.nst[j]), int.Parse(this.data.lv.ToString()), a.gmy(), a.gmz()));
				}
			}
		}
	}

	// Token: 0x06000F24 RID: 3876 RVA: 0x00089A50 File Offset: 0x00087C50
	public virtual void ikj()
	{
		base.Update();
	}

	// Token: 0x06000F25 RID: 3877 RVA: 0x00089A50 File Offset: 0x00087C50
	public virtual void ocs()
	{
		base.Update();
	}

	// Token: 0x06000F26 RID: 3878 RVA: 0x00093524 File Offset: 0x00091724
	private string[] jgf()
	{
		return this.data.clw()[1].Split('\u0001', StringSplitOptions.None);
	}

	// Token: 0x06000F27 RID: 3879 RVA: 0x0009353C File Offset: 0x0009173C
	public override void bve()
	{
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			for (int i = 0; i < this.nsr.Length; i++)
			{
				if (!string.IsNullOrEmpty(this.nsr[i]) && i < this.nss.Length && i < this.nst.Length && !string.IsNullOrEmpty(this.nss[i]) && !string.IsNullOrEmpty(this.nst[i]) && this.nsr[i] == gameObject.GetComponent<HeroManager>().heroUnit.id)
				{
					gameObject.GetComponent<HeroManager>().blz(new SpecialAbility(this.nss[i], float.Parse(this.nst[i]), int.Parse(this.data.lv.ToString()), a.s(), a.s()));
				}
			}
		}
		foreach (GameObject gameObject2 in TownMng.kli.heroicSpirits)
		{
			for (int j = 0; j < this.nsr.Length; j++)
			{
				if (!string.IsNullOrEmpty(this.nsr[j]) && j < this.nss.Length && j < this.nst.Length && !string.IsNullOrEmpty(this.nss[j]) && !string.IsNullOrEmpty(this.nst[j]) && this.nsr[j] == gameObject2.GetComponent<HeroManager>().heroUnit.id)
				{
					gameObject2.GetComponent<HeroManager>().blz(new SpecialAbility(this.nss[j], float.Parse(this.nst[j]), int.Parse(this.data.lv.ToString()), a.s(), a.s()));
				}
			}
		}
	}

	// Token: 0x1700006B RID: 107
	// (get) Token: 0x06000F28 RID: 3880 RVA: 0x0008B72C File Offset: 0x0008992C
	private string[] nst
	{
		get
		{
			return this.data.clw()[3].Split('|', StringSplitOptions.None);
		}
	}

	// Token: 0x06000F29 RID: 3881 RVA: 0x00093774 File Offset: 0x00091974
	public virtual void irg(DecorateData a, bool b = true)
	{
		base.bux(a, b);
		Debug.Log(a.gna());
	}
}
