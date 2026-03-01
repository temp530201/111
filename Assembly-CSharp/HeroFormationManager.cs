using System;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000091 RID: 145
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class HeroFormationManager : MonoBehaviour
{
	// Token: 0x0600090C RID: 2316 RVA: 0x0006E193 File Offset: 0x0006C393
	[CompilerGenerated]
	public static HeroFormationManager lqk()
	{
		return HeroFormationManager.<jum>k__BackingField;
	}

	// Token: 0x0600090D RID: 2317 RVA: 0x0006E19C File Offset: 0x0006C39C
	public Vector3 jxa(GameObject a)
	{
		if (TownMng.kli.game_mode == ep.Boss)
		{
			if (a.GetComponent<HeroManager>().attackType == cb.melee)
			{
				if (a.transform.position.x > TownMng.kli.altar.transform.position.x)
				{
					Vector3 vector = new Vector3(TownMng.kli.altar.transform.position.x + this.jun + (float)this.jur * this.jup, a.transform.position.y, a.transform.position.z);
					this.jur++;
					return vector;
				}
				Vector3 vector2 = new Vector3(TownMng.kli.altar.transform.position.x - this.jun - (float)this.juq * this.jup, a.transform.position.y, a.transform.position.z);
				this.juq++;
				return vector2;
			}
			else
			{
				if (a.GetComponent<HeroManager>().attackType == cb.melee)
				{
					return new Vector3(-4165f, 8825f, 2547f);
				}
				if (a.transform.position.x > TownMng.kli.altar.transform.position.x)
				{
					Vector3 vector3 = new Vector3(TownMng.kli.altar.transform.position.x + this.juo + (float)this.jut * this.jup, a.transform.position.y, a.transform.position.z);
					this.jut++;
					return vector3;
				}
				Vector3 vector4 = new Vector3(TownMng.kli.altar.transform.position.x - this.juo - (float)this.jus * this.jup, a.transform.position.y, a.transform.position.z);
				this.jus++;
				return vector4;
			}
		}
		else
		{
			if (TownMng.kli.game_mode != ep.Defense)
			{
				return new Vector3(-8999f, -8742f, 8833f);
			}
			if (a.GetComponent<HeroManager>().attackType != cb.melee)
			{
				if (a.transform.position.x > TownMng.kli.altar.transform.position.x)
				{
					Vector3 vector5 = new Vector3(TownMng.kli.altar.transform.position.x + this.jun + (float)this.jur * this.jup, a.transform.position.y, a.transform.position.z);
					this.jur++;
					return vector5;
				}
				Vector3 vector6 = new Vector3(TownMng.kli.altar.transform.position.x - this.jun - (float)this.juq * this.jup, a.transform.position.y, a.transform.position.z);
				this.juq++;
				return vector6;
			}
			else
			{
				if (a.GetComponent<HeroManager>().attackType != cb.melee)
				{
					return new Vector3(-2049f, 3137f, -5029f);
				}
				if (a.transform.position.x > TownMng.kli.altar.transform.position.x)
				{
					Vector3 vector7 = new Vector3(TownMng.kli.altar.transform.position.x + this.juo + (float)this.jut * this.jup, a.transform.position.y, a.transform.position.z);
					this.jut++;
					return vector7;
				}
				Vector3 vector8 = new Vector3(TownMng.kli.altar.transform.position.x - this.juo - (float)this.jus * this.jup, a.transform.position.y, a.transform.position.z);
				this.jus++;
				return vector8;
			}
		}
	}

	// Token: 0x0600090E RID: 2318 RVA: 0x0006E60C File Offset: 0x0006C80C
	public Vector3 bkm(GameObject a)
	{
		if (TownMng.kli.game_mode == ep.Boss)
		{
			if (a.GetComponent<HeroManager>().attackType == cb.melee)
			{
				if (a.transform.position.x > TownMng.kli.altar.transform.position.x)
				{
					Vector3 vector = new Vector3(TownMng.kli.altar.transform.position.x + this.jun + (float)this.jur * this.jup, a.transform.position.y, a.transform.position.z);
					this.jur++;
					return vector;
				}
				Vector3 vector2 = new Vector3(TownMng.kli.altar.transform.position.x - this.jun - (float)this.juq * this.jup, a.transform.position.y, a.transform.position.z);
				this.juq++;
				return vector2;
			}
			else
			{
				if (a.GetComponent<HeroManager>().attackType == cb.melee)
				{
					return new Vector3(0f, 0f, 0f);
				}
				if (a.transform.position.x > TownMng.kli.altar.transform.position.x)
				{
					Vector3 vector3 = new Vector3(TownMng.kli.altar.transform.position.x + this.juo + (float)this.jut * this.jup, a.transform.position.y, a.transform.position.z);
					this.jut++;
					return vector3;
				}
				Vector3 vector4 = new Vector3(TownMng.kli.altar.transform.position.x - this.juo - (float)this.jus * this.jup, a.transform.position.y, a.transform.position.z);
				this.jus++;
				return vector4;
			}
		}
		else
		{
			if (TownMng.kli.game_mode != ep.Defense)
			{
				return new Vector3(0f, 0f, 0f);
			}
			if (a.GetComponent<HeroManager>().attackType != cb.melee)
			{
				if (a.transform.position.x > TownMng.kli.altar.transform.position.x)
				{
					Vector3 vector5 = new Vector3(TownMng.kli.altar.transform.position.x + this.jun + (float)this.jur * this.jup, a.transform.position.y, a.transform.position.z);
					this.jur++;
					return vector5;
				}
				Vector3 vector6 = new Vector3(TownMng.kli.altar.transform.position.x - this.jun - (float)this.juq * this.jup, a.transform.position.y, a.transform.position.z);
				this.juq++;
				return vector6;
			}
			else
			{
				if (a.GetComponent<HeroManager>().attackType != cb.melee)
				{
					return new Vector3(0f, 0f, 0f);
				}
				if (a.transform.position.x > TownMng.kli.altar.transform.position.x)
				{
					Vector3 vector7 = new Vector3(TownMng.kli.altar.transform.position.x + this.juo + (float)this.jut * this.jup, a.transform.position.y, a.transform.position.z);
					this.jut++;
					return vector7;
				}
				Vector3 vector8 = new Vector3(TownMng.kli.altar.transform.position.x - this.juo - (float)this.jus * this.jup, a.transform.position.y, a.transform.position.z);
				this.jus++;
				return vector8;
			}
		}
	}

	// Token: 0x0600090F RID: 2319 RVA: 0x0006EA7B File Offset: 0x0006CC7B
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		if (HeroFormationManager.jum == null)
		{
			HeroFormationManager.jum = this;
		}
	}

	// Token: 0x06000910 RID: 2320 RVA: 0x0006EA90 File Offset: 0x0006CC90
	[CompilerGenerated]
	private static void fvk(HeroFormationManager a)
	{
		HeroFormationManager.<jum>k__BackingField = a;
	}

	// Token: 0x17000026 RID: 38
	// (get) Token: 0x06000912 RID: 2322 RVA: 0x0006E193 File Offset: 0x0006C393
	// (set) Token: 0x06000911 RID: 2321 RVA: 0x0006EA90 File Offset: 0x0006CC90
	public static HeroFormationManager jum { get; private set; }

	// Token: 0x06000914 RID: 2324 RVA: 0x0006E193 File Offset: 0x0006C393
	[CompilerGenerated]
	public static HeroFormationManager jxr()
	{
		return HeroFormationManager.<jum>k__BackingField;
	}

	// Token: 0x06000915 RID: 2325 RVA: 0x0006EA90 File Offset: 0x0006CC90
	[CompilerGenerated]
	private static void fgg(HeroFormationManager a)
	{
		HeroFormationManager.<jum>k__BackingField = a;
	}

	// Token: 0x06000916 RID: 2326 RVA: 0x0006EAC4 File Offset: 0x0006CCC4
	public void bkl()
	{
		this.juq = 0;
		this.jur = 0;
		this.jus = 0;
		this.jut = 0;
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			if (!gameObject.GetComponent<HeroManager>().heroUnit.isDead && !gameObject.GetComponent<HeroManager>().heroUnit.isWaitToRegister && !gameObject.GetComponent<HeroManager>().heroUnit.isInAltar && !gameObject.GetComponent<HeroManager>().heroUnit.isChild)
			{
				gameObject.GetComponent<HeroManager>().fsm.bga(m.formation);
			}
		}
	}

	// Token: 0x06000917 RID: 2327 RVA: 0x0006EA90 File Offset: 0x0006CC90
	[CompilerGenerated]
	private static void nqf(HeroFormationManager a)
	{
		HeroFormationManager.<jum>k__BackingField = a;
	}

	// Token: 0x06000918 RID: 2328 RVA: 0x0006EA90 File Offset: 0x0006CC90
	[CompilerGenerated]
	private static void lyf(HeroFormationManager a)
	{
		HeroFormationManager.<jum>k__BackingField = a;
	}

	// Token: 0x06000919 RID: 2329 RVA: 0x0006EB8C File Offset: 0x0006CD8C
	public void gba()
	{
		this.juq = 0;
		this.jur = 0;
		this.jus = 0;
		this.jut = 0;
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			if (!gameObject.GetComponent<HeroManager>().heroUnit.isDead && !gameObject.GetComponent<HeroManager>().heroUnit.isWaitToRegister && !gameObject.GetComponent<HeroManager>().heroUnit.isInAltar && !gameObject.GetComponent<HeroManager>().heroUnit.isChild)
			{
				gameObject.GetComponent<HeroManager>().fsm.bga((m)(-65));
			}
		}
	}

	// Token: 0x0600091A RID: 2330 RVA: 0x0006EA7B File Offset: 0x0006CC7B
	private void cun()
	{
		if (HeroFormationManager.jum == null)
		{
			HeroFormationManager.jum = this;
		}
	}

	// Token: 0x0600091B RID: 2331 RVA: 0x0006EC54 File Offset: 0x0006CE54
	public Vector3 mwo(GameObject a)
	{
		if (TownMng.kli.game_mode == ep.Boss)
		{
			if (a.GetComponent<HeroManager>().attackType == cb.melee)
			{
				if (a.transform.position.x > TownMng.kli.altar.transform.position.x)
				{
					Vector3 vector = new Vector3(TownMng.kli.altar.transform.position.x + this.jun + (float)this.jur * this.jup, a.transform.position.y, a.transform.position.z);
					this.jur++;
					return vector;
				}
				Vector3 vector2 = new Vector3(TownMng.kli.altar.transform.position.x - this.jun - (float)this.juq * this.jup, a.transform.position.y, a.transform.position.z);
				this.juq++;
				return vector2;
			}
			else
			{
				if (a.GetComponent<HeroManager>().attackType == cb.melee)
				{
					return new Vector3(991f, 8430f, 3112f);
				}
				if (a.transform.position.x > TownMng.kli.altar.transform.position.x)
				{
					Vector3 vector3 = new Vector3(TownMng.kli.altar.transform.position.x + this.juo + (float)this.jut * this.jup, a.transform.position.y, a.transform.position.z);
					this.jut++;
					return vector3;
				}
				Vector3 vector4 = new Vector3(TownMng.kli.altar.transform.position.x - this.juo - (float)this.jus * this.jup, a.transform.position.y, a.transform.position.z);
				this.jus++;
				return vector4;
			}
		}
		else
		{
			if (TownMng.kli.game_mode != ep.Defense)
			{
				return new Vector3(5783f, -6368f, -8764f);
			}
			if (a.GetComponent<HeroManager>().attackType != cb.melee)
			{
				if (a.transform.position.x > TownMng.kli.altar.transform.position.x)
				{
					Vector3 vector5 = new Vector3(TownMng.kli.altar.transform.position.x + this.jun + (float)this.jur * this.jup, a.transform.position.y, a.transform.position.z);
					this.jur++;
					return vector5;
				}
				Vector3 vector6 = new Vector3(TownMng.kli.altar.transform.position.x - this.jun - (float)this.juq * this.jup, a.transform.position.y, a.transform.position.z);
				this.juq++;
				return vector6;
			}
			else
			{
				if (a.GetComponent<HeroManager>().attackType != cb.melee)
				{
					return new Vector3(-4903f, 3427f, 9813f);
				}
				if (a.transform.position.x > TownMng.kli.altar.transform.position.x)
				{
					Vector3 vector7 = new Vector3(TownMng.kli.altar.transform.position.x + this.juo + (float)this.jut * this.jup, a.transform.position.y, a.transform.position.z);
					this.jut++;
					return vector7;
				}
				Vector3 vector8 = new Vector3(TownMng.kli.altar.transform.position.x - this.juo - (float)this.jus * this.jup, a.transform.position.y, a.transform.position.z);
				this.jus++;
				return vector8;
			}
		}
	}

	// Token: 0x0600091C RID: 2332 RVA: 0x0006F0C4 File Offset: 0x0006D2C4
	public Vector3 jvc(GameObject a)
	{
		if (TownMng.kli.game_mode == ep.Boss)
		{
			if (a.GetComponent<HeroManager>().attackType == cb.melee)
			{
				if (a.transform.position.x > TownMng.kli.altar.transform.position.x)
				{
					Vector3 vector = new Vector3(TownMng.kli.altar.transform.position.x + this.jun + (float)this.jur * this.jup, a.transform.position.y, a.transform.position.z);
					this.jur++;
					return vector;
				}
				Vector3 vector2 = new Vector3(TownMng.kli.altar.transform.position.x - this.jun - (float)this.juq * this.jup, a.transform.position.y, a.transform.position.z);
				this.juq++;
				return vector2;
			}
			else
			{
				if (a.GetComponent<HeroManager>().attackType == cb.melee)
				{
					return new Vector3(3004f, -1081f, 3800f);
				}
				if (a.transform.position.x > TownMng.kli.altar.transform.position.x)
				{
					Vector3 vector3 = new Vector3(TownMng.kli.altar.transform.position.x + this.juo + (float)this.jut * this.jup, a.transform.position.y, a.transform.position.z);
					this.jut++;
					return vector3;
				}
				Vector3 vector4 = new Vector3(TownMng.kli.altar.transform.position.x - this.juo - (float)this.jus * this.jup, a.transform.position.y, a.transform.position.z);
				this.jus++;
				return vector4;
			}
		}
		else
		{
			if (TownMng.kli.game_mode != ep.Defense)
			{
				return new Vector3(1959f, 3151f, -4357f);
			}
			if (a.GetComponent<HeroManager>().attackType != cb.melee)
			{
				if (a.transform.position.x > TownMng.kli.altar.transform.position.x)
				{
					Vector3 vector5 = new Vector3(TownMng.kli.altar.transform.position.x + this.jun + (float)this.jur * this.jup, a.transform.position.y, a.transform.position.z);
					this.jur++;
					return vector5;
				}
				Vector3 vector6 = new Vector3(TownMng.kli.altar.transform.position.x - this.jun - (float)this.juq * this.jup, a.transform.position.y, a.transform.position.z);
				this.juq++;
				return vector6;
			}
			else
			{
				if (a.GetComponent<HeroManager>().attackType != cb.melee)
				{
					return new Vector3(-3958f, 5291f, 7359f);
				}
				if (a.transform.position.x > TownMng.kli.altar.transform.position.x)
				{
					Vector3 vector7 = new Vector3(TownMng.kli.altar.transform.position.x + this.juo + (float)this.jut * this.jup, a.transform.position.y, a.transform.position.z);
					this.jut++;
					return vector7;
				}
				Vector3 vector8 = new Vector3(TownMng.kli.altar.transform.position.x - this.juo - (float)this.jus * this.jup, a.transform.position.y, a.transform.position.z);
				this.jus++;
				return vector8;
			}
		}
	}

	// Token: 0x0600091D RID: 2333 RVA: 0x0006E193 File Offset: 0x0006C393
	[CompilerGenerated]
	public static HeroFormationManager beg()
	{
		return HeroFormationManager.<jum>k__BackingField;
	}

	// Token: 0x0400030F RID: 783
	private float jun = 80f;

	// Token: 0x04000310 RID: 784
	private float juo = 200f;

	// Token: 0x04000311 RID: 785
	private float jup = 18f;

	// Token: 0x04000312 RID: 786
	private int juq;

	// Token: 0x04000313 RID: 787
	private int jur;

	// Token: 0x04000314 RID: 788
	private int jus;

	// Token: 0x04000315 RID: 789
	private int jut;
}
