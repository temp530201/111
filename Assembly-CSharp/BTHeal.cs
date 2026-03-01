using System;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200004C RID: 76
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTHeal : BehaviorDesigner.Runtime.Tasks.Action
{
	// Token: 0x060004B7 RID: 1207 RVA: 0x0002D53C File Offset: 0x0002B73C
	private GameObject bdm()
	{
		GameObject gameObject = null;
		float num = float.MaxValue;
		foreach (GameObject gameObject2 in TownMng.kli.monsters)
		{
			if (!gameObject2.GetComponent<MonsterManager>().monsterUnit.isDead && !gameObject2.GetComponent<MonsterManager>().monsterUnit.isSlave)
			{
				float num2 = Vector3.Distance(this.transform.position, gameObject2.transform.position);
				if (num2 < num)
				{
					num = num2;
					gameObject = gameObject2;
				}
			}
		}
		return gameObject;
	}

	// Token: 0x060004B8 RID: 1208 RVA: 0x0002D5E0 File Offset: 0x0002B7E0
	private GameObject kjf()
	{
		GameObject gameObject = null;
		float num = 1497f;
		foreach (GameObject gameObject2 in TownMng.kli.monsters)
		{
			if (!gameObject2.GetComponent<MonsterManager>().monsterUnit.isDead && !gameObject2.GetComponent<MonsterManager>().monsterUnit.isSlave)
			{
				float num2 = Vector3.Distance(this.transform.position, gameObject2.transform.position);
				if (num2 < num)
				{
					num = num2;
					gameObject = gameObject2;
				}
			}
		}
		return gameObject;
	}

	// Token: 0x060004B9 RID: 1209 RVA: 0x0002D684 File Offset: 0x0002B884
	public virtual void hxk()
	{
		base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.cfo());
		base.GetComponent<Collider>().excludeLayers = 10;
		base.GetComponent<HeroManager>().bmj(FXController.ntt.fx_emoji_dead);
	}

	// Token: 0x060004BA RID: 1210 RVA: 0x0002D6CD File Offset: 0x0002B8CD
	[CompilerGenerated]
	private void jha()
	{
		Debug.Log(a.cfp());
		this.jhv = true;
		base.GetComponent<Collider>().excludeLayers = -29;
		global::UnityEngine.Object.Destroy(base.GetComponent<HeroManager>().emoji);
	}

	// Token: 0x060004BB RID: 1211 RVA: 0x0002D702 File Offset: 0x0002B902
	[CompilerGenerated]
	private void bdn()
	{
		Debug.Log(a.cfq());
		this.jhv = true;
		base.GetComponent<Collider>().excludeLayers = 256;
		global::UnityEngine.Object.Destroy(base.GetComponent<HeroManager>().emoji);
	}

	// Token: 0x060004BC RID: 1212 RVA: 0x0002D73C File Offset: 0x0002B93C
	public virtual TaskStatus ocv()
	{
		if (!this.jhw && base.GetComponent<HeroManager>().heroUnit.hp >= base.GetComponent<HeroManager>().heroUnit.bps(a.cfr()))
		{
			Debug.Log(a.cfs());
			this.jhw = true;
			base.GetComponent<HeroManager>().AnimatorHelp.dsv(a.cft(), new global::System.Action(this.bdn), true);
		}
		if (this.jhv)
		{
			base.GetComponent<HeroManager>().heroUnit.isDead = false;
			if (TownMng.kli.game_mode == ep.Normal)
			{
				base.GetComponent<HeroManager>().fsm.bga(m.patrol);
			}
			else
			{
				GameObject gameObject = this.bdm();
				if (gameObject != null)
				{
					base.GetComponent<HeroManager>().target = gameObject;
					base.GetComponent<HeroManager>().fsm.bga(m.fight);
				}
				else
				{
					base.GetComponent<HeroManager>().fsm.bga((m)(-13));
				}
			}
		}
		return TaskStatus.Running;
	}

	// Token: 0x060004BD RID: 1213 RVA: 0x0002D828 File Offset: 0x0002BA28
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnStart()
	{
		base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.cfu());
		base.GetComponent<Collider>().excludeLayers = 768;
		base.GetComponent<HeroManager>().bmj(FXController.ntt.fx_emoji_dead);
	}

	// Token: 0x060004BE RID: 1214 RVA: 0x0002D874 File Offset: 0x0002BA74
	public virtual void fqd()
	{
		base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.cfv());
		base.GetComponent<Collider>().excludeLayers = -65;
		base.GetComponent<HeroManager>().bmj(FXController.ntt.fx_emoji_dead);
	}

	// Token: 0x060004C0 RID: 1216 RVA: 0x0002D8EC File Offset: 0x0002BAEC
	public virtual TaskStatus ev()
	{
		if (!this.jhw && base.GetComponent<HeroManager>().heroUnit.hp >= base.GetComponent<HeroManager>().heroUnit.bps(a.cfw()))
		{
			Debug.Log(a.cfx());
			this.jhw = true;
			base.GetComponent<HeroManager>().AnimatorHelp.dsv(a.cfy(), new global::System.Action(this.bdn), true);
		}
		if (this.jhv)
		{
			base.GetComponent<HeroManager>().heroUnit.isDead = false;
			if (TownMng.kli.game_mode == ep.Normal)
			{
				base.GetComponent<HeroManager>().fsm.bga(m.patrol);
			}
			else
			{
				GameObject gameObject = this.bdm();
				if (gameObject != null)
				{
					base.GetComponent<HeroManager>().target = gameObject;
					base.GetComponent<HeroManager>().fsm.bga(m.fight);
				}
				else
				{
					base.GetComponent<HeroManager>().fsm.bga(m.fight_ready);
				}
			}
		}
		return TaskStatus.Running;
	}

	// Token: 0x060004C1 RID: 1217 RVA: 0x0002D9D8 File Offset: 0x0002BBD8
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		if (!this.jhw && base.GetComponent<HeroManager>().heroUnit.hp >= base.GetComponent<HeroManager>().heroUnit.bps(a.bae()))
		{
			Debug.Log(a.cfz());
			this.jhw = true;
			base.GetComponent<HeroManager>().AnimatorHelp.dsv(a.cga(), new global::System.Action(this.bdn), true);
		}
		if (this.jhv)
		{
			base.GetComponent<HeroManager>().heroUnit.isDead = false;
			if (TownMng.kli.game_mode == ep.Normal)
			{
				base.GetComponent<HeroManager>().fsm.bga(m.patrol);
			}
			else
			{
				GameObject gameObject = this.bdm();
				if (gameObject != null)
				{
					base.GetComponent<HeroManager>().target = gameObject;
					base.GetComponent<HeroManager>().fsm.bga(m.fight);
				}
				else
				{
					base.GetComponent<HeroManager>().fsm.bga(m.formation);
				}
			}
		}
		return TaskStatus.Running;
	}

	// Token: 0x060004C2 RID: 1218 RVA: 0x0002DAC1 File Offset: 0x0002BCC1
	[CompilerGenerated]
	private void cnk()
	{
		Debug.Log(a.cgb());
		this.jhv = true;
		base.GetComponent<Collider>().excludeLayers = -59;
		global::UnityEngine.Object.Destroy(base.GetComponent<HeroManager>().emoji);
	}

	// Token: 0x060004C3 RID: 1219 RVA: 0x0002DAF6 File Offset: 0x0002BCF6
	[CompilerGenerated]
	private void kxx()
	{
		Debug.Log(a.cgc());
		this.jhv = true;
		base.GetComponent<Collider>().excludeLayers = 40;
		global::UnityEngine.Object.Destroy(base.GetComponent<HeroManager>().emoji);
	}

	// Token: 0x060004C4 RID: 1220 RVA: 0x0002DB2C File Offset: 0x0002BD2C
	private GameObject cno()
	{
		GameObject gameObject = null;
		float num = -5772f;
		foreach (GameObject gameObject2 in TownMng.kli.monsters)
		{
			if (!gameObject2.GetComponent<MonsterManager>().monsterUnit.isDead && !gameObject2.GetComponent<MonsterManager>().monsterUnit.isSlave)
			{
				float num2 = Vector3.Distance(this.transform.position, gameObject2.transform.position);
				if (num2 < num)
				{
					num = num2;
					gameObject = gameObject2;
				}
			}
		}
		return gameObject;
	}

	// Token: 0x060004C5 RID: 1221 RVA: 0x0002DBD0 File Offset: 0x0002BDD0
	public virtual TaskStatus mix()
	{
		if (!this.jhw && base.GetComponent<HeroManager>().heroUnit.hp >= base.GetComponent<HeroManager>().heroUnit.bps(a.cgd()))
		{
			Debug.Log(a.cge());
			this.jhw = true;
			base.GetComponent<HeroManager>().AnimatorHelp.dsv(a.cgf(), new global::System.Action(this.bdn), true);
		}
		if (this.jhv)
		{
			base.GetComponent<HeroManager>().heroUnit.isDead = false;
			if (TownMng.kli.game_mode == ep.Normal)
			{
				base.GetComponent<HeroManager>().fsm.bga(m.patrol);
			}
			else
			{
				GameObject gameObject = this.bdm();
				if (gameObject != null)
				{
					base.GetComponent<HeroManager>().target = gameObject;
					base.GetComponent<HeroManager>().fsm.bga(m.fight);
				}
				else
				{
					base.GetComponent<HeroManager>().fsm.bga((m)(-48));
				}
			}
		}
		return TaskStatus.Running;
	}

	// Token: 0x060004C6 RID: 1222 RVA: 0x0002DCBC File Offset: 0x0002BEBC
	private GameObject fpx()
	{
		GameObject gameObject = null;
		float num = 7171f;
		foreach (GameObject gameObject2 in TownMng.kli.monsters)
		{
			if (!gameObject2.GetComponent<MonsterManager>().monsterUnit.isDead && !gameObject2.GetComponent<MonsterManager>().monsterUnit.isSlave)
			{
				float num2 = Vector3.Distance(this.transform.position, gameObject2.transform.position);
				if (num2 < num)
				{
					num = num2;
					gameObject = gameObject2;
				}
			}
		}
		return gameObject;
	}

	// Token: 0x060004C7 RID: 1223 RVA: 0x0002DD60 File Offset: 0x0002BF60
	private GameObject oip()
	{
		GameObject gameObject = null;
		float num = 9509f;
		foreach (GameObject gameObject2 in TownMng.kli.monsters)
		{
			if (!gameObject2.GetComponent<MonsterManager>().monsterUnit.isDead && !gameObject2.GetComponent<MonsterManager>().monsterUnit.isSlave)
			{
				float num2 = Vector3.Distance(this.transform.position, gameObject2.transform.position);
				if (num2 < num)
				{
					num = num2;
					gameObject = gameObject2;
				}
			}
		}
		return gameObject;
	}

	// Token: 0x060004C8 RID: 1224 RVA: 0x0002DE04 File Offset: 0x0002C004
	[CompilerGenerated]
	private void nhc()
	{
		Debug.Log(a.cgg());
		this.jhv = true;
		base.GetComponent<Collider>().excludeLayers = -14;
		global::UnityEngine.Object.Destroy(base.GetComponent<HeroManager>().emoji);
	}

	// Token: 0x04000153 RID: 339
	public SharedVector3 jhl;

	// Token: 0x04000154 RID: 340
	public SharedVector3 jhm;

	// Token: 0x04000155 RID: 341
	public SharedVector3 jhn;

	// Token: 0x04000156 RID: 342
	public SharedVector3 jho;

	// Token: 0x04000157 RID: 343
	public SharedVector3 jhp;

	// Token: 0x04000158 RID: 344
	public SharedInt jhq;

	// Token: 0x04000159 RID: 345
	private int jhr = -1;

	// Token: 0x0400015A RID: 346
	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	private Vector3 targetPosition;

	// Token: 0x0400015B RID: 347
	private float jhs = 1.5f;

	// Token: 0x0400015C RID: 348
	private float jht = 10f;

	// Token: 0x0400015D RID: 349
	private int jhu = 1;

	// Token: 0x0400015E RID: 350
	private bool jhv;

	// Token: 0x0400015F RID: 351
	private bool jhw;
}
