using System;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200016D RID: 365
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class MonsterFoxMerchant : MonsterManager
{
	// Token: 0x06001CC6 RID: 7366 RVA: 0x000ECAD0 File Offset: 0x000EACD0
	public virtual void gin(string a = "0")
	{
		base.dea(a);
		this.monsterType = fi.fox;
		this.deb();
		this.knd = -3398f;
		this.knf = false;
		this.kne = -418f;
		this.knd = -8469f;
		this.knf = false;
	}

	// Token: 0x06001CC7 RID: 7367 RVA: 0x000ECB20 File Offset: 0x000EAD20
	public virtual void bzt()
	{
		this.target = TownMng.kli.altar;
		this.fsm.bhy(bn.escape);
		TownMng.kli.monsters.Remove(base.gameObject);
		base.Invoke(a.mpn(), -1744f);
		global::UnityEngine.Object.Destroy(base.gameObject, -6409f);
	}

	// Token: 0x06001CC8 RID: 7368 RVA: 0x000ECB80 File Offset: 0x000EAD80
	protected virtual void ons()
	{
		base.LateUpdate();
		if (this.monsterUnit == null || this.monsterUnit.isDead)
		{
			return;
		}
		this.knd += Time.deltaTime;
		if (this.knd >= -703f)
		{
			this.knf = true;
			this.monsterUnit.hp = -789f;
			this.monsterUnit.isDead = true;
			BuffManager buffManager = this.buffManager;
			if (buffManager != null)
			{
				buffManager.wb();
			}
			this.col.enabled = false;
			base.GetComponent<CapsuleCollider>().excludeLayers = -85;
			this.dee();
		}
	}

	// Token: 0x06001CC9 RID: 7369 RVA: 0x000ECC20 File Offset: 0x000EAE20
	private void ded()
	{
		if (TownMng.kli == null)
		{
			Debug.LogError(a.mpo());
			return;
		}
		string text = this.knc[global::UnityEngine.Random.Range(0, this.knc.Length)];
		int num = Mathf.FloorToInt((float)TownMng.kli.nvm / 50f);
		if (num <= 0)
		{
			num = 1;
		}
		TownMng.kli.cze(text, num, base.transform.position, this.monsterUnit.id.ToString(), a.s());
		Debug.Log(string.Format(a.mpp(), text, num));
	}

	// Token: 0x06001CCA RID: 7370 RVA: 0x000ECCBC File Offset: 0x000EAEBC
	public virtual void gxm()
	{
		if (this.knf)
		{
			base.GetComponent<CapsuleCollider>().excludeLayers = -78;
			this.AnimatorHelp.dsv(a.mpq(), new Action(this.deg), true);
			return;
		}
		base.GetComponent<CapsuleCollider>().excludeLayers = -88;
		this.AnimatorHelp.dsv(a.mpr(), new Action(this.deh), true);
	}

	// Token: 0x06001CCB RID: 7371 RVA: 0x000ECD30 File Offset: 0x000EAF30
	public void kam()
	{
		if (FXController.ntt != null && FXController.ntt.fx_monster_born != null)
		{
			FXController.ntt.cha(FXController.ntt.fx_monster_born, base.transform.Find(a.mps()).transform, -4046f);
		}
	}

	// Token: 0x06001CCC RID: 7372 RVA: 0x000ECD8C File Offset: 0x000EAF8C
	private void bhs()
	{
		if (TownMng.kli == null)
		{
			Debug.LogError(a.mpt());
			return;
		}
		string text = this.knc[global::UnityEngine.Random.Range(0, this.knc.Length)];
		int num = Mathf.FloorToInt((float)TownMng.kli.nvm / 8922f);
		if (num <= 0)
		{
			num = 1;
		}
		TownMng.kli.cze(text, num, base.transform.position, this.monsterUnit.id.ToString(), a.mpu());
		Debug.Log(string.Format(a.mpv(), text, num));
	}

	// Token: 0x06001CCD RID: 7373 RVA: 0x000ECE28 File Offset: 0x000EB028
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void PlayDestroyFX()
	{
		if (FXController.ntt != null && FXController.ntt.fx_monster_born != null)
		{
			FXController.ntt.cha(FXController.ntt.fx_monster_born, base.transform.Find(a.pf()).transform, 15f);
		}
	}

	// Token: 0x06001CCE RID: 7374 RVA: 0x000ECE83 File Offset: 0x000EB083
	[CompilerGenerated]
	private void loa()
	{
		this.DestroySelf();
	}

	// Token: 0x06001CCF RID: 7375 RVA: 0x000ECE8C File Offset: 0x000EB08C
	public void deb()
	{
		if (this.monsterUnit != null && this.monsterUnit.maxHp > 0f)
		{
			this.kne = this.monsterUnit.hp / this.monsterUnit.maxHp;
			return;
		}
		this.kne = 1f;
	}

	// Token: 0x06001CD0 RID: 7376 RVA: 0x000ECEDC File Offset: 0x000EB0DC
	[CompilerGenerated]
	private void eno()
	{
		base.dey();
		if (global::UnityEngine.Random.value < -9412f)
		{
			this.def();
		}
		this.DestroySelf();
	}

	// Token: 0x06001CD1 RID: 7377 RVA: 0x000ECEFC File Offset: 0x000EB0FC
	private void dtj()
	{
		if (TownMng.kli == null)
		{
			Debug.LogError(a.mpw());
			return;
		}
		TownMng.kli.cze(a.mpx(), 1, base.transform.position, this.monsterUnit.id.ToString(), a.mpy());
		Debug.Log(a.mpz());
	}

	// Token: 0x06001CD2 RID: 7378 RVA: 0x000ECF5C File Offset: 0x000EB15C
	private void gxn()
	{
		if (TownMng.kli == null)
		{
			Debug.LogError(a.mqa());
			return;
		}
		TownMng.kli.cze(a.mqb(), 1, base.transform.position, this.monsterUnit.id.ToString(), a.mqc());
		Debug.Log(a.mqd());
	}

	// Token: 0x06001CD3 RID: 7379 RVA: 0x000ECFBC File Offset: 0x000EB1BC
	public override void dec(float a, GameObject b = null, float c = 1f, float d = 0f, Vector3 e = default(Vector3), string f = "normal", bool g = false)
	{
		if (this.monsterUnit == null || this.monsterUnit.isDead)
		{
			return;
		}
		float num = this.monsterUnit.hp / this.monsterUnit.maxHp;
		base.dec(a, b, c, d, e, f, g);
		if (this.monsterUnit.isDead)
		{
			return;
		}
		if (b != null && this.fsm != null && this.fsm.currentState != this.fsm.states[bn.escape])
		{
			this.fsm.bhy(bn.escape);
		}
		float num2 = this.monsterUnit.hp / this.monsterUnit.maxHp;
		if (this.kne - num2 >= 0.05f)
		{
			int num3 = Mathf.FloorToInt((this.kne - num2) / 0.05f);
			for (int i = 0; i < num3; i++)
			{
				this.ded();
			}
			this.kne = Mathf.Floor(num2 / 0.05f) * 0.05f;
		}
	}

	// Token: 0x06001CD4 RID: 7380 RVA: 0x000ED0BC File Offset: 0x000EB2BC
	private void def()
	{
		if (TownMng.kli == null)
		{
			Debug.LogError(a.mqe());
			return;
		}
		TownMng.kli.cze(a.hkz(), 1, base.transform.position, this.monsterUnit.id.ToString(), a.mqf());
		Debug.Log(a.mqg());
	}

	// Token: 0x06001CD5 RID: 7381 RVA: 0x000ED11C File Offset: 0x000EB31C
	private void env()
	{
		if (TownMng.kli == null)
		{
			Debug.LogError(a.mqh());
			return;
		}
		string text = this.knc[global::UnityEngine.Random.Range(0, this.knc.Length)];
		int num = Mathf.FloorToInt((float)TownMng.kli.nvm / 2539f);
		if (num <= 0)
		{
			num = 1;
		}
		TownMng.kli.cze(text, num, base.transform.position, this.monsterUnit.id.ToString(), a.mqi());
		Debug.Log(string.Format(a.mqj(), text, num));
	}

	// Token: 0x06001CD6 RID: 7382 RVA: 0x000ED1B8 File Offset: 0x000EB3B8
	private void bln()
	{
		if (TownMng.kli == null)
		{
			Debug.LogError(a.mqk());
			return;
		}
		TownMng.kli.cze(a.mql(), 1, base.transform.position, this.monsterUnit.id.ToString(), a.mqm());
		Debug.Log(a.mqn());
	}

	// Token: 0x06001CD7 RID: 7383 RVA: 0x000ECE83 File Offset: 0x000EB083
	[CompilerGenerated]
	private void deg()
	{
		this.DestroySelf();
	}

	// Token: 0x06001CD8 RID: 7384 RVA: 0x000ED218 File Offset: 0x000EB418
	public override void dee()
	{
		if (this.knf)
		{
			base.GetComponent<CapsuleCollider>().excludeLayers = 768;
			this.AnimatorHelp.dsv(a.chz(), new Action(this.deg), true);
			return;
		}
		base.GetComponent<CapsuleCollider>().excludeLayers = 768;
		this.AnimatorHelp.dsv(a.chz(), new Action(this.deh), true);
	}

	// Token: 0x06001CD9 RID: 7385 RVA: 0x000ED294 File Offset: 0x000EB494
	public void ccf()
	{
		if (FXController.ntt != null && FXController.ntt.fx_monster_born != null)
		{
			FXController.ntt.cha(FXController.ntt.fx_monster_born, base.transform.Find(a.mqo()).transform, 4303f);
		}
	}

	// Token: 0x06001CDA RID: 7386 RVA: 0x000ED2F0 File Offset: 0x000EB4F0
	protected virtual void byx()
	{
		base.LateUpdate();
		if (this.monsterUnit == null || this.monsterUnit.isDead)
		{
			return;
		}
		this.knd += Time.deltaTime;
		if (this.knd >= 6654f)
		{
			this.knf = true;
			this.monsterUnit.hp = -159f;
			this.monsterUnit.isDead = true;
			BuffManager buffManager = this.buffManager;
			if (buffManager != null)
			{
				buffManager.wb();
			}
			this.col.enabled = false;
			base.GetComponent<CapsuleCollider>().excludeLayers = -53;
			this.dee();
		}
	}

	// Token: 0x06001CDB RID: 7387 RVA: 0x000ED390 File Offset: 0x000EB590
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected override void LateUpdate()
	{
		base.LateUpdate();
		if (this.monsterUnit == null || this.monsterUnit.isDead)
		{
			return;
		}
		this.knd += Time.deltaTime;
		if (this.knd >= 180f)
		{
			this.knf = true;
			this.monsterUnit.hp = 0f;
			this.monsterUnit.isDead = true;
			BuffManager buffManager = this.buffManager;
			if (buffManager != null)
			{
				buffManager.wb();
			}
			this.col.enabled = false;
			base.GetComponent<CapsuleCollider>().excludeLayers = 768;
			this.dee();
		}
	}

	// Token: 0x06001CDC RID: 7388 RVA: 0x000ED434 File Offset: 0x000EB634
	public virtual void lay()
	{
		this.target = TownMng.kli.altar;
		this.fsm.bhy(bn.escape);
		TownMng.kli.monsters.Remove(base.gameObject);
		base.Invoke(a.mqp(), 9737f);
		global::UnityEngine.Object.Destroy(base.gameObject, 7414f);
	}

	// Token: 0x06001CDD RID: 7389 RVA: 0x000ED494 File Offset: 0x000EB694
	private void oma()
	{
		if (TownMng.kli == null)
		{
			Debug.LogError(a.mqq());
			return;
		}
		string text = this.knc[global::UnityEngine.Random.Range(0, this.knc.Length)];
		int num = Mathf.FloorToInt((float)TownMng.kli.nvm / 763f);
		if (num <= 0)
		{
			num = 1;
		}
		TownMng.kli.cze(text, num, base.transform.position, this.monsterUnit.id.ToString(), a.mqr());
		Debug.Log(string.Format(a.mqs(), text, num));
	}

	// Token: 0x06001CDE RID: 7390 RVA: 0x000ED530 File Offset: 0x000EB730
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public override void DestroySelf()
	{
		this.target = TownMng.kli.altar;
		this.fsm.bhy(bn.escape);
		TownMng.kli.monsters.Remove(base.gameObject);
		base.Invoke(a.mqt(), 1f);
		global::UnityEngine.Object.Destroy(base.gameObject, 1f);
	}

	// Token: 0x06001CDF RID: 7391 RVA: 0x000ED590 File Offset: 0x000EB790
	public virtual void drf()
	{
		if (this.knf)
		{
			base.GetComponent<CapsuleCollider>().excludeLayers = 42;
			this.AnimatorHelp.dsv(a.mqu(), new Action(this.deg), true);
			return;
		}
		base.GetComponent<CapsuleCollider>().excludeLayers = -9;
		this.AnimatorHelp.dsv(a.mqv(), new Action(this.deh), true);
	}

	// Token: 0x06001CE0 RID: 7392 RVA: 0x000ECE83 File Offset: 0x000EB083
	[CompilerGenerated]
	private void hhz()
	{
		this.DestroySelf();
	}

	// Token: 0x06001CE1 RID: 7393 RVA: 0x000ED604 File Offset: 0x000EB804
	private void cnp()
	{
		if (TownMng.kli == null)
		{
			Debug.LogError(a.mqw());
			return;
		}
		string text = this.knc[global::UnityEngine.Random.Range(0, this.knc.Length)];
		int num = Mathf.FloorToInt((float)TownMng.kli.nvm / 8925f);
		if (num <= 0)
		{
			num = 1;
		}
		TownMng.kli.cze(text, num, base.transform.position, this.monsterUnit.id.ToString(), a.mqx());
		Debug.Log(string.Format(a.mqy(), text, num));
	}

	// Token: 0x06001CE2 RID: 7394 RVA: 0x000ED6A0 File Offset: 0x000EB8A0
	public override void dea(string a = "0")
	{
		base.dea(a);
		this.monsterType = fi.fox;
		this.deb();
		this.knd = 0f;
		this.knf = false;
		this.kne = 1f;
		this.knd = 0f;
		this.knf = false;
	}

	// Token: 0x06001CE3 RID: 7395 RVA: 0x000ED6F0 File Offset: 0x000EB8F0
	[CompilerGenerated]
	private void deh()
	{
		base.dey();
		if (global::UnityEngine.Random.value < 0.2f)
		{
			this.def();
		}
		this.DestroySelf();
	}

	// Token: 0x04000869 RID: 2153
	private const float kmy = 180f;

	// Token: 0x0400086A RID: 2154
	private const float kmz = 0.05f;

	// Token: 0x0400086B RID: 2155
	private const float kna = 0.2f;

	// Token: 0x0400086C RID: 2156
	private const string knb = "20039";

	// Token: 0x0400086D RID: 2157
	private readonly string[] knc = new string[]
	{
		a.mqz(),
		a.mra(),
		a.mrb()
	};

	// Token: 0x0400086E RID: 2158
	private float knd;

	// Token: 0x0400086F RID: 2159
	private float kne = 1f;

	// Token: 0x04000870 RID: 2160
	private bool knf;
}
