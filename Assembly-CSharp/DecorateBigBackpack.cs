using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000B6 RID: 182
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class DecorateBigBackpack : DecorateController
{
	// Token: 0x06000D4C RID: 3404 RVA: 0x00089A50 File Offset: 0x00087C50
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public override void Update()
	{
		base.Update();
	}

	// Token: 0x17000054 RID: 84
	// (get) Token: 0x06000D5D RID: 3421 RVA: 0x00089E75 File Offset: 0x00088075
	// (set) Token: 0x06000D4D RID: 3405 RVA: 0x00089E45 File Offset: 0x00088045
	public bool nrw
	{
		get
		{
			if (this.data.big_backpack_data == null)
			{
				this.data.big_backpack_data = new DecorateBigBackpackData();
			}
			return this.data.big_backpack_data.isJoinEgg;
		}
		set
		{
			if (this.data.big_backpack_data == null)
			{
				this.data.big_backpack_data = new DecorateBigBackpackData();
			}
			this.data.big_backpack_data.isJoinEgg = value;
		}
	}

	// Token: 0x06000D4E RID: 3406 RVA: 0x00089E75 File Offset: 0x00088075
	public bool law()
	{
		if (this.data.big_backpack_data == null)
		{
			this.data.big_backpack_data = new DecorateBigBackpackData();
		}
		return this.data.big_backpack_data.isJoinEgg;
	}

	// Token: 0x17000052 RID: 82
	// (get) Token: 0x06000D4F RID: 3407 RVA: 0x00089EA4 File Offset: 0x000880A4
	private string[] nru
	{
		get
		{
			return this.data.clw()[2].Split('|', StringSplitOptions.None);
		}
	}

	// Token: 0x06000D50 RID: 3408 RVA: 0x00089EBB File Offset: 0x000880BB
	public virtual void cqw()
	{
		this.bve();
		base.RecycleBuilding();
	}

	// Token: 0x06000D51 RID: 3409 RVA: 0x00089ECC File Offset: 0x000880CC
	public override void bve()
	{
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			for (int i = 0; i < this.nrt.Length; i++)
			{
				if (!string.IsNullOrEmpty(this.nrt[i]) && i < this.nru.Length && i < this.nrv.Length && !string.IsNullOrEmpty(this.nru[i]) && !string.IsNullOrEmpty(this.nrv[i]) && this.nrt[i] == gameObject.GetComponent<HeroManager>().heroUnit.id)
				{
					gameObject.GetComponent<HeroManager>().blz(new SpecialAbility(this.nru[i], float.Parse(this.nrv[i]), int.Parse(this.data.lv.ToString()), a.s(), a.s()));
				}
			}
		}
		foreach (GameObject gameObject2 in TownMng.kli.heroicSpirits)
		{
			for (int j = 0; j < this.nrt.Length; j++)
			{
				if (!string.IsNullOrEmpty(this.nrt[j]) && j < this.nru.Length && j < this.nrv.Length && !string.IsNullOrEmpty(this.nru[j]) && !string.IsNullOrEmpty(this.nrv[j]) && this.nrt[j] == gameObject2.GetComponent<HeroManager>().heroUnit.id)
				{
					gameObject2.GetComponent<HeroManager>().blz(new SpecialAbility(this.nru[j], float.Parse(this.nrv[j]), int.Parse(this.data.lv.ToString()), a.s(), a.s()));
				}
			}
		}
		Debug.Log(a.fxs());
	}

	// Token: 0x06000D52 RID: 3410 RVA: 0x0008A110 File Offset: 0x00088310
	public void bvm()
	{
		this.nrw = true;
	}

	// Token: 0x06000D53 RID: 3411 RVA: 0x0008A11C File Offset: 0x0008831C
	public float hrv()
	{
		string text = this.data.clw()[4];
		if (string.IsNullOrEmpty(text))
		{
			Debug.LogError(a.fxt());
			return -3161f;
		}
		return -8221f + float.Parse(text) / 1905f;
	}

	// Token: 0x17000051 RID: 81
	// (get) Token: 0x06000D55 RID: 3413 RVA: 0x0008A161 File Offset: 0x00088361
	private string[] nrt
	{
		get
		{
			return this.data.clw()[1].Split('|', StringSplitOptions.None);
		}
	}

	// Token: 0x06000D56 RID: 3414 RVA: 0x0008A178 File Offset: 0x00088378
	public float isn()
	{
		string text = this.data.clw()[4];
		if (string.IsNullOrEmpty(text))
		{
			Debug.LogError(a.fxu());
			return 3920f;
		}
		return -5564f + float.Parse(text) / 5150f;
	}

	// Token: 0x06000D57 RID: 3415 RVA: 0x0008A1C0 File Offset: 0x000883C0
	public float kqk()
	{
		string text = this.data.clw()[4];
		if (string.IsNullOrEmpty(text))
		{
			Debug.LogError(a.fxv());
			return 485f;
		}
		return -6560f + float.Parse(text) / -7901f;
	}

	// Token: 0x06000D58 RID: 3416 RVA: 0x0008A208 File Offset: 0x00088408
	public override void bvd()
	{
		this.bve();
		if (!this.nrw)
		{
			Debug.Log(a.fxw());
			return;
		}
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			for (int i = 0; i < this.nrt.Length; i++)
			{
				if (!string.IsNullOrEmpty(this.nrt[i]) && i < this.nru.Length && i < this.nrv.Length)
				{
					if (string.IsNullOrEmpty(this.nru[i]) || string.IsNullOrEmpty(this.nrv[i]))
					{
						Debug.LogError(string.Concat(new string[]
						{
							a.fxx(),
							this.nrt[i],
							a.fxy(),
							this.nru[i],
							a.fxz(),
							this.nrv[i]
						}));
					}
					else if (this.nrt[i] == gameObject.GetComponent<HeroManager>().heroUnit.id)
					{
						gameObject.GetComponent<HeroManager>().bly(new SpecialAbility(this.nru[i], float.Parse(this.nrv[i]), int.Parse(this.data.lv.ToString()), a.s(), a.s()));
						Debug.Log(a.fee() + gameObject.GetComponent<HeroManager>().heroUnit.id + a.fya() + this.nru[i]);
					}
				}
			}
		}
		foreach (GameObject gameObject2 in TownMng.kli.heroicSpirits)
		{
			for (int j = 0; j < this.nrt.Length; j++)
			{
				if (!string.IsNullOrEmpty(this.nrt[j]) && j < this.nru.Length && j < this.nrv.Length && !string.IsNullOrEmpty(this.nru[j]) && !string.IsNullOrEmpty(this.nrv[j]) && this.nrt[j] == gameObject2.GetComponent<HeroManager>().heroUnit.id)
				{
					gameObject2.GetComponent<HeroManager>().bly(new SpecialAbility(this.nru[j], float.Parse(this.nrv[j]), int.Parse(this.data.lv.ToString()), a.s(), a.s()));
					Debug.Log(a.fyb() + gameObject2.GetComponent<HeroManager>().heroUnit.id + a.fya() + this.nru[j]);
				}
			}
		}
		Debug.Log(a.fyc());
	}

	// Token: 0x06000D59 RID: 3417 RVA: 0x00089E45 File Offset: 0x00088045
	public void hro(bool a)
	{
		if (this.data.big_backpack_data == null)
		{
			this.data.big_backpack_data = new DecorateBigBackpackData();
		}
		this.data.big_backpack_data.isJoinEgg = a;
	}

	// Token: 0x06000D5A RID: 3418 RVA: 0x0008A528 File Offset: 0x00088728
	public override void bux(DecorateData a, bool b = true)
	{
		base.bux(a, b);
		Debug.Log(a.fyd());
	}

	// Token: 0x06000D5B RID: 3419 RVA: 0x0008A53C File Offset: 0x0008873C
	public void bvn()
	{
		this.nrw = false;
	}

	// Token: 0x06000D5C RID: 3420 RVA: 0x0008A545 File Offset: 0x00088745
	private string[] ic()
	{
		return this.data.clw()[2].Split('<', StringSplitOptions.None);
	}

	// Token: 0x06000D5E RID: 3422 RVA: 0x00089EBB File Offset: 0x000880BB
	public virtual void ijn()
	{
		this.bve();
		base.RecycleBuilding();
	}

	// Token: 0x06000D5F RID: 3423 RVA: 0x00089E75 File Offset: 0x00088075
	public bool cqt()
	{
		if (this.data.big_backpack_data == null)
		{
			this.data.big_backpack_data = new DecorateBigBackpackData();
		}
		return this.data.big_backpack_data.isJoinEgg;
	}

	// Token: 0x17000055 RID: 85
	// (get) Token: 0x06000D60 RID: 3424 RVA: 0x0008A55C File Offset: 0x0008875C
	public float nrx
	{
		get
		{
			string text = this.data.clw()[4];
			if (string.IsNullOrEmpty(text))
			{
				Debug.LogError(a.fye());
				return 1f;
			}
			return 1f + float.Parse(text) / 100f;
		}
	}

	// Token: 0x06000D61 RID: 3425 RVA: 0x00089E45 File Offset: 0x00088045
	public void blr(bool a)
	{
		if (this.data.big_backpack_data == null)
		{
			this.data.big_backpack_data = new DecorateBigBackpackData();
		}
		this.data.big_backpack_data.isJoinEgg = a;
	}

	// Token: 0x06000D62 RID: 3426 RVA: 0x0008A5A1 File Offset: 0x000887A1
	public virtual void jxf()
	{
		base.bvo();
	}

	// Token: 0x06000D63 RID: 3427 RVA: 0x0008A5AC File Offset: 0x000887AC
	public virtual void bes()
	{
		this.bve();
		if (!this.nrw)
		{
			Debug.Log(a.fyf());
			return;
		}
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			for (int i = 0; i < this.nrt.Length; i++)
			{
				if (!string.IsNullOrEmpty(this.nrt[i]) && i < this.nru.Length && i < this.nrv.Length)
				{
					if (string.IsNullOrEmpty(this.nru[i]) || string.IsNullOrEmpty(this.nrv[i]))
					{
						Debug.LogError(string.Concat(new string[]
						{
							a.fyg(),
							this.nrt[i],
							a.fyh(),
							this.nru[i],
							a.fyi(),
							this.nrv[i]
						}));
					}
					else if (this.nrt[i] == gameObject.GetComponent<HeroManager>().heroUnit.id)
					{
						gameObject.GetComponent<HeroManager>().bly(new SpecialAbility(this.nru[i], float.Parse(this.nrv[i]), int.Parse(this.data.lv.ToString()), a.fyj(), a.fyk()));
						Debug.Log(a.fyl() + gameObject.GetComponent<HeroManager>().heroUnit.id + a.fym() + this.nru[i]);
					}
				}
			}
		}
		foreach (GameObject gameObject2 in TownMng.kli.heroicSpirits)
		{
			for (int j = 0; j < this.nrt.Length; j++)
			{
				if (!string.IsNullOrEmpty(this.nrt[j]) && j < this.nru.Length && j < this.nrv.Length && !string.IsNullOrEmpty(this.nru[j]) && !string.IsNullOrEmpty(this.nrv[j]) && this.nrt[j] == gameObject2.GetComponent<HeroManager>().heroUnit.id)
				{
					gameObject2.GetComponent<HeroManager>().bly(new SpecialAbility(this.nru[j], float.Parse(this.nrv[j]), int.Parse(this.data.lv.ToString()), a.fyn(), a.fyo()));
					Debug.Log(a.fyp() + gameObject2.GetComponent<HeroManager>().heroUnit.id + a.fyq() + this.nru[j]);
				}
			}
		}
		Debug.Log(a.fyr());
	}

	// Token: 0x06000D64 RID: 3428 RVA: 0x00089A50 File Offset: 0x00087C50
	public virtual void iki()
	{
		base.Update();
	}

	// Token: 0x06000D65 RID: 3429 RVA: 0x0008A8CC File Offset: 0x00088ACC
	public virtual void gri()
	{
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			for (int i = 0; i < this.nrt.Length; i++)
			{
				if (!string.IsNullOrEmpty(this.nrt[i]) && i < this.nru.Length && i < this.nrv.Length && !string.IsNullOrEmpty(this.nru[i]) && !string.IsNullOrEmpty(this.nrv[i]) && this.nrt[i] == gameObject.GetComponent<HeroManager>().heroUnit.id)
				{
					gameObject.GetComponent<HeroManager>().blz(new SpecialAbility(this.nru[i], float.Parse(this.nrv[i]), int.Parse(this.data.lv.ToString()), a.fys(), a.fyt()));
				}
			}
		}
		foreach (GameObject gameObject2 in TownMng.kli.heroicSpirits)
		{
			for (int j = 0; j < this.nrt.Length; j++)
			{
				if (!string.IsNullOrEmpty(this.nrt[j]) && j < this.nru.Length && j < this.nrv.Length && !string.IsNullOrEmpty(this.nru[j]) && !string.IsNullOrEmpty(this.nrv[j]) && this.nrt[j] == gameObject2.GetComponent<HeroManager>().heroUnit.id)
				{
					gameObject2.GetComponent<HeroManager>().blz(new SpecialAbility(this.nru[j], float.Parse(this.nrv[j]), int.Parse(this.data.lv.ToString()), a.fyu(), a.fyv()));
				}
			}
		}
		Debug.Log(a.fyw());
	}

	// Token: 0x06000D66 RID: 3430 RVA: 0x0008AB10 File Offset: 0x00088D10
	public virtual void bak()
	{
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			for (int i = 0; i < this.nrt.Length; i++)
			{
				if (!string.IsNullOrEmpty(this.nrt[i]) && i < this.nru.Length && i < this.nrv.Length && !string.IsNullOrEmpty(this.nru[i]) && !string.IsNullOrEmpty(this.nrv[i]) && this.nrt[i] == gameObject.GetComponent<HeroManager>().heroUnit.id)
				{
					gameObject.GetComponent<HeroManager>().blz(new SpecialAbility(this.nru[i], float.Parse(this.nrv[i]), int.Parse(this.data.lv.ToString()), a.fyx(), a.fyy()));
				}
			}
		}
		foreach (GameObject gameObject2 in TownMng.kli.heroicSpirits)
		{
			for (int j = 0; j < this.nrt.Length; j++)
			{
				if (!string.IsNullOrEmpty(this.nrt[j]) && j < this.nru.Length && j < this.nrv.Length && !string.IsNullOrEmpty(this.nru[j]) && !string.IsNullOrEmpty(this.nrv[j]) && this.nrt[j] == gameObject2.GetComponent<HeroManager>().heroUnit.id)
				{
					gameObject2.GetComponent<HeroManager>().blz(new SpecialAbility(this.nru[j], float.Parse(this.nrv[j]), int.Parse(this.data.lv.ToString()), a.fyz(), a.fza()));
				}
			}
		}
		Debug.Log(a.fzb());
	}

	// Token: 0x06000D67 RID: 3431 RVA: 0x0008AD54 File Offset: 0x00088F54
	public virtual void mjw()
	{
		this.bve();
		if (!this.nrw)
		{
			Debug.Log(a.fzc());
			return;
		}
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			for (int i = 0; i < this.nrt.Length; i++)
			{
				if (!string.IsNullOrEmpty(this.nrt[i]) && i < this.nru.Length && i < this.nrv.Length)
				{
					if (string.IsNullOrEmpty(this.nru[i]) || string.IsNullOrEmpty(this.nrv[i]))
					{
						Debug.LogError(string.Concat(new string[]
						{
							a.fzd(),
							this.nrt[i],
							a.fze(),
							this.nru[i],
							a.fzf(),
							this.nrv[i]
						}));
					}
					else if (this.nrt[i] == gameObject.GetComponent<HeroManager>().heroUnit.id)
					{
						gameObject.GetComponent<HeroManager>().bly(new SpecialAbility(this.nru[i], float.Parse(this.nrv[i]), int.Parse(this.data.lv.ToString()), a.fzg(), a.fzh()));
						Debug.Log(a.fzi() + gameObject.GetComponent<HeroManager>().heroUnit.id + a.fzj() + this.nru[i]);
					}
				}
			}
		}
		foreach (GameObject gameObject2 in TownMng.kli.heroicSpirits)
		{
			for (int j = 0; j < this.nrt.Length; j++)
			{
				if (!string.IsNullOrEmpty(this.nrt[j]) && j < this.nru.Length && j < this.nrv.Length && !string.IsNullOrEmpty(this.nru[j]) && !string.IsNullOrEmpty(this.nrv[j]) && this.nrt[j] == gameObject2.GetComponent<HeroManager>().heroUnit.id)
				{
					gameObject2.GetComponent<HeroManager>().bly(new SpecialAbility(this.nru[j], float.Parse(this.nrv[j]), int.Parse(this.data.lv.ToString()), a.fzk(), a.fzl()));
					Debug.Log(a.fzm() + gameObject2.GetComponent<HeroManager>().heroUnit.id + a.fzn() + this.nru[j]);
				}
			}
		}
		Debug.Log(a.fzo());
	}

	// Token: 0x06000D68 RID: 3432 RVA: 0x00089EBB File Offset: 0x000880BB
	public virtual void mif()
	{
		this.bve();
		base.RecycleBuilding();
	}

	// Token: 0x06000D69 RID: 3433 RVA: 0x0008B074 File Offset: 0x00089274
	private string[] yl()
	{
		return this.data.clw()[2].Split((char)(-21), StringSplitOptions.None);
	}

	// Token: 0x06000D6A RID: 3434 RVA: 0x0008B08C File Offset: 0x0008928C
	public float omo()
	{
		string text = this.data.clw()[4];
		if (string.IsNullOrEmpty(text))
		{
			Debug.LogError(a.fzp());
			return -5976f;
		}
		return 286f + float.Parse(text) / 8661f;
	}

	// Token: 0x06000D6B RID: 3435 RVA: 0x0008A5A1 File Offset: 0x000887A1
	public override void bvo()
	{
		base.bvo();
	}

	// Token: 0x06000D6C RID: 3436 RVA: 0x0008B0D4 File Offset: 0x000892D4
	public virtual void lkg()
	{
		this.bve();
		if (!this.nrw)
		{
			Debug.Log(a.fzq());
			return;
		}
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			for (int i = 0; i < this.nrt.Length; i++)
			{
				if (!string.IsNullOrEmpty(this.nrt[i]) && i < this.nru.Length && i < this.nrv.Length)
				{
					if (string.IsNullOrEmpty(this.nru[i]) || string.IsNullOrEmpty(this.nrv[i]))
					{
						Debug.LogError(string.Concat(new string[]
						{
							a.fzr(),
							this.nrt[i],
							a.fzs(),
							this.nru[i],
							a.fzt(),
							this.nrv[i]
						}));
					}
					else if (this.nrt[i] == gameObject.GetComponent<HeroManager>().heroUnit.id)
					{
						gameObject.GetComponent<HeroManager>().bly(new SpecialAbility(this.nru[i], float.Parse(this.nrv[i]), int.Parse(this.data.lv.ToString()), a.fzu(), a.fzv()));
						Debug.Log(a.fzw() + gameObject.GetComponent<HeroManager>().heroUnit.id + a.fzx() + this.nru[i]);
					}
				}
			}
		}
		foreach (GameObject gameObject2 in TownMng.kli.heroicSpirits)
		{
			for (int j = 0; j < this.nrt.Length; j++)
			{
				if (!string.IsNullOrEmpty(this.nrt[j]) && j < this.nru.Length && j < this.nrv.Length && !string.IsNullOrEmpty(this.nru[j]) && !string.IsNullOrEmpty(this.nrv[j]) && this.nrt[j] == gameObject2.GetComponent<HeroManager>().heroUnit.id)
				{
					gameObject2.GetComponent<HeroManager>().bly(new SpecialAbility(this.nru[j], float.Parse(this.nrv[j]), int.Parse(this.data.lv.ToString()), a.fzy(), a.fzz()));
					Debug.Log(a.gaa() + gameObject2.GetComponent<HeroManager>().heroUnit.id + a.gab() + this.nru[j]);
				}
			}
		}
		Debug.Log(a.gac());
	}

	// Token: 0x06000D6D RID: 3437 RVA: 0x0008B3F4 File Offset: 0x000895F4
	private string[] gyn()
	{
		return this.data.clw()[1].Split('\a', StringSplitOptions.None);
	}

	// Token: 0x06000D6E RID: 3438 RVA: 0x0008A5A1 File Offset: 0x000887A1
	public virtual void egr()
	{
		base.bvo();
	}

	// Token: 0x06000D6F RID: 3439 RVA: 0x00089E45 File Offset: 0x00088045
	public void kcg(bool a)
	{
		if (this.data.big_backpack_data == null)
		{
			this.data.big_backpack_data = new DecorateBigBackpackData();
		}
		this.data.big_backpack_data.isJoinEgg = a;
	}

	// Token: 0x06000D70 RID: 3440 RVA: 0x0008B40C File Offset: 0x0008960C
	public virtual void np()
	{
		this.bve();
		if (!this.nrw)
		{
			Debug.Log(a.gad());
			return;
		}
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			for (int i = 0; i < this.nrt.Length; i++)
			{
				if (!string.IsNullOrEmpty(this.nrt[i]) && i < this.nru.Length && i < this.nrv.Length)
				{
					if (string.IsNullOrEmpty(this.nru[i]) || string.IsNullOrEmpty(this.nrv[i]))
					{
						Debug.LogError(string.Concat(new string[]
						{
							a.gae(),
							this.nrt[i],
							a.gaf(),
							this.nru[i],
							a.gag(),
							this.nrv[i]
						}));
					}
					else if (this.nrt[i] == gameObject.GetComponent<HeroManager>().heroUnit.id)
					{
						gameObject.GetComponent<HeroManager>().bly(new SpecialAbility(this.nru[i], float.Parse(this.nrv[i]), int.Parse(this.data.lv.ToString()), a.gah(), a.gai()));
						Debug.Log(a.gaj() + gameObject.GetComponent<HeroManager>().heroUnit.id + a.gak() + this.nru[i]);
					}
				}
			}
		}
		foreach (GameObject gameObject2 in TownMng.kli.heroicSpirits)
		{
			for (int j = 0; j < this.nrt.Length; j++)
			{
				if (!string.IsNullOrEmpty(this.nrt[j]) && j < this.nru.Length && j < this.nrv.Length && !string.IsNullOrEmpty(this.nru[j]) && !string.IsNullOrEmpty(this.nrv[j]) && this.nrt[j] == gameObject2.GetComponent<HeroManager>().heroUnit.id)
				{
					gameObject2.GetComponent<HeroManager>().bly(new SpecialAbility(this.nru[j], float.Parse(this.nrv[j]), int.Parse(this.data.lv.ToString()), a.gal(), a.gam()));
					Debug.Log(a.gan() + gameObject2.GetComponent<HeroManager>().heroUnit.id + a.gao() + this.nru[j]);
				}
			}
		}
		Debug.Log(a.gap());
	}

	// Token: 0x17000053 RID: 83
	// (get) Token: 0x06000D71 RID: 3441 RVA: 0x0008B72C File Offset: 0x0008992C
	private string[] nrv
	{
		get
		{
			return this.data.clw()[3].Split('|', StringSplitOptions.None);
		}
	}

	// Token: 0x06000D72 RID: 3442 RVA: 0x00089EBB File Offset: 0x000880BB
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public override void RecycleBuilding()
	{
		this.bve();
		base.RecycleBuilding();
	}
}
