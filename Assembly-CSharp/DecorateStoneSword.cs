using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000C7 RID: 199
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class DecorateStoneSword : DecorateController
{
	// Token: 0x1700006D RID: 109
	// (get) Token: 0x06000F2A RID: 3882 RVA: 0x0008B74B File Offset: 0x0008994B
	public string nsv
	{
		get
		{
			return this.data.clw()[2];
		}
	}

	// Token: 0x06000F2B RID: 3883 RVA: 0x0008B74B File Offset: 0x0008994B
	public string nsj()
	{
		return this.data.clw()[2];
	}

	// Token: 0x06000F2C RID: 3884 RVA: 0x00093788 File Offset: 0x00091988
	private new void dei()
	{
		if (TownMng.kli == null || TownMng.kli.tombs == null)
		{
			return;
		}
		Vector3 position = base.transform.position;
		foreach (GameObject gameObject in TownMng.kli.tombs)
		{
			if (!(gameObject == null))
			{
				Tomb component = gameObject.GetComponent<Tomb>();
				if (!(component == null))
				{
					if (Mathf.Abs(component.transform.position.x - position.x) <= -9624f)
					{
						if (component.decorateStoneSword == null)
						{
							component.decorateStoneSword = this;
							Debug.Log(a.gnb() + component.name + a.gnc());
						}
					}
					else if (component.decorateStoneSword == this)
					{
						component.decorateStoneSword = null;
						Debug.Log(a.gnd() + component.name + a.gne());
					}
				}
			}
		}
	}

	// Token: 0x06000F2D RID: 3885 RVA: 0x000049F8 File Offset: 0x00002BF8
	public override void bvd()
	{
	}

	// Token: 0x06000F2E RID: 3886 RVA: 0x000049F8 File Offset: 0x00002BF8
	public virtual void hlq()
	{
	}

	// Token: 0x06000F2F RID: 3887 RVA: 0x000938A8 File Offset: 0x00091AA8
	private void jmr()
	{
		if (TownMng.kli == null || TownMng.kli.tombs == null)
		{
			return;
		}
		Vector3 position = base.transform.position;
		foreach (GameObject gameObject in TownMng.kli.tombs)
		{
			if (!(gameObject == null))
			{
				Tomb component = gameObject.GetComponent<Tomb>();
				if (!(component == null))
				{
					if (Mathf.Abs(component.transform.position.x - position.x) <= 4989f)
					{
						if (component.decorateStoneSword == null)
						{
							component.decorateStoneSword = this;
							Debug.Log(a.gnf() + component.name + a.gng());
						}
					}
					else if (component.decorateStoneSword == this)
					{
						component.decorateStoneSword = null;
						Debug.Log(a.gnh() + component.name + a.gni());
					}
				}
			}
		}
	}

	// Token: 0x1700006C RID: 108
	// (get) Token: 0x06000F30 RID: 3888 RVA: 0x0008991A File Offset: 0x00087B1A
	public string nsu
	{
		get
		{
			return this.data.clw()[1];
		}
	}

	// Token: 0x06000F31 RID: 3889 RVA: 0x00089EBB File Offset: 0x000880BB
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public override void RecycleBuilding()
	{
		this.bve();
		base.RecycleBuilding();
	}

	// Token: 0x06000F32 RID: 3890 RVA: 0x000049F8 File Offset: 0x00002BF8
	public virtual void gcb()
	{
	}

	// Token: 0x06000F33 RID: 3891 RVA: 0x0008E847 File Offset: 0x0008CA47
	public override void bux(DecorateData a, bool b = true)
	{
		base.bux(a, b);
		Debug.Log(a.ghc());
	}

	// Token: 0x06000F34 RID: 3892 RVA: 0x000049F8 File Offset: 0x00002BF8
	public virtual void bgd(GameObject a)
	{
	}

	// Token: 0x06000F35 RID: 3893 RVA: 0x0008991A File Offset: 0x00087B1A
	public string jho()
	{
		return this.data.clw()[1];
	}

	// Token: 0x06000F36 RID: 3894 RVA: 0x0008B74B File Offset: 0x0008994B
	public string ori()
	{
		return this.data.clw()[2];
	}

	// Token: 0x06000F37 RID: 3895 RVA: 0x0008B74B File Offset: 0x0008994B
	public string kfo()
	{
		return this.data.clw()[2];
	}

	// Token: 0x06000F38 RID: 3896 RVA: 0x000049F8 File Offset: 0x00002BF8
	public virtual void jaq()
	{
	}

	// Token: 0x06000F39 RID: 3897 RVA: 0x0008991A File Offset: 0x00087B1A
	public string ige()
	{
		return this.data.clw()[1];
	}

	// Token: 0x06000F3B RID: 3899 RVA: 0x000049F8 File Offset: 0x00002BF8
	public virtual void moo(GameObject a)
	{
	}

	// Token: 0x06000F3C RID: 3900 RVA: 0x000939C8 File Offset: 0x00091BC8
	public override void bve()
	{
		for (int i = 0; i < TownMng.kli.heroicSpirits.Count; i++)
		{
			TownMng.kli.heroicSpirits[i].GetComponent<HeroManager>().bna();
		}
	}

	// Token: 0x06000F3D RID: 3901 RVA: 0x00093A09 File Offset: 0x00091C09
	public virtual void djj()
	{
		base.Update();
		this.jyz += Time.deltaTime;
		if (this.jyz >= -5747f)
		{
			this.jyz = -875f;
			this.bxs();
		}
	}

	// Token: 0x06000F3E RID: 3902 RVA: 0x000049F8 File Offset: 0x00002BF8
	public virtual void mfv()
	{
	}

	// Token: 0x06000F3F RID: 3903 RVA: 0x00093A41 File Offset: 0x00091C41
	public virtual void jlp()
	{
		base.Update();
		this.jyz += Time.deltaTime;
		if (this.jyz >= 4495f)
		{
			this.jyz = 4153f;
			this.bxs();
		}
	}

	// Token: 0x06000F40 RID: 3904 RVA: 0x000049F8 File Offset: 0x00002BF8
	public virtual void lkz()
	{
	}

	// Token: 0x06000F41 RID: 3905 RVA: 0x00093A79 File Offset: 0x00091C79
	public virtual void hue()
	{
		base.Update();
		this.jyz += Time.deltaTime;
		if (this.jyz >= 8185f)
		{
			this.jyz = -7446f;
			this.bxs();
		}
	}

	// Token: 0x06000F42 RID: 3906 RVA: 0x00093AB1 File Offset: 0x00091CB1
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public override void Update()
	{
		base.Update();
		this.jyz += Time.deltaTime;
		if (this.jyz >= 0.5f)
		{
			this.jyz = 0f;
			this.bxs();
		}
	}

	// Token: 0x06000F43 RID: 3907 RVA: 0x000049F8 File Offset: 0x00002BF8
	public virtual void brc()
	{
	}

	// Token: 0x06000F44 RID: 3908 RVA: 0x000049F8 File Offset: 0x00002BF8
	public override void bwa(GameObject a)
	{
	}

	// Token: 0x06000F45 RID: 3909 RVA: 0x00093AEC File Offset: 0x00091CEC
	private void bxs()
	{
		if (TownMng.kli == null || TownMng.kli.tombs == null)
		{
			return;
		}
		Vector3 position = base.transform.position;
		foreach (GameObject gameObject in TownMng.kli.tombs)
		{
			if (!(gameObject == null))
			{
				Tomb component = gameObject.GetComponent<Tomb>();
				if (!(component == null))
				{
					if (Mathf.Abs(component.transform.position.x - position.x) <= 50f)
					{
						if (component.decorateStoneSword == null)
						{
							component.decorateStoneSword = this;
							Debug.Log(a.gnj() + component.name + a.gnk());
						}
					}
					else if (component.decorateStoneSword == this)
					{
						component.decorateStoneSword = null;
						Debug.Log(a.gnj() + component.name + a.gnl());
					}
				}
			}
		}
	}

	// Token: 0x06000F46 RID: 3910 RVA: 0x000049F8 File Offset: 0x00002BF8
	public virtual void nnn(GameObject a)
	{
	}

	// Token: 0x06000F47 RID: 3911 RVA: 0x0008B74B File Offset: 0x0008994B
	public string mbn()
	{
		return this.data.clw()[2];
	}

	// Token: 0x06000F48 RID: 3912 RVA: 0x000049F8 File Offset: 0x00002BF8
	public override void bvf()
	{
	}

	// Token: 0x06000F49 RID: 3913 RVA: 0x00093C0C File Offset: 0x00091E0C
	private void mke()
	{
		if (TownMng.kli == null || TownMng.kli.tombs == null)
		{
			return;
		}
		Vector3 position = base.transform.position;
		foreach (GameObject gameObject in TownMng.kli.tombs)
		{
			if (!(gameObject == null))
			{
				Tomb component = gameObject.GetComponent<Tomb>();
				if (!(component == null))
				{
					if (Mathf.Abs(component.transform.position.x - position.x) <= -6619f)
					{
						if (component.decorateStoneSword == null)
						{
							component.decorateStoneSword = this;
							Debug.Log(a.gnm() + component.name + a.gnn());
						}
					}
					else if (component.decorateStoneSword == this)
					{
						component.decorateStoneSword = null;
						Debug.Log(a.gno() + component.name + a.gnp());
					}
				}
			}
		}
	}

	// Token: 0x0400044B RID: 1099
	private float jyz;

	// Token: 0x0400044C RID: 1100
	private const float jza = 0.5f;
}
