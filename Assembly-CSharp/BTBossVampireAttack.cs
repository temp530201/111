using System;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000038 RID: 56
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTBossVampireAttack : BehaviorDesigner.Runtime.Tasks.Action
{
	// Token: 0x06000419 RID: 1049 RVA: 0x0001FF40 File Offset: 0x0001E140
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnStart()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			this.jeu = base.GetComponent<MonsterManager>().target;
		}
		base.GetComponent<MonsterManager>().target == null;
		this.jet = base.GetComponent<MonsterManager>().monsterUnit.bps(a.lf());
	}

	// Token: 0x0600041A RID: 1050 RVA: 0x0001CA1C File Offset: 0x0001AC1C
	public void bde()
	{
		MonsterManager component = base.GetComponent<MonsterManager>();
		component.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
		component.AnimatorHelp.dsr(a.boh(), -1, 0f);
	}

	// Token: 0x0600041B RID: 1051 RVA: 0x0001FFA4 File Offset: 0x0001E1A4
	public void cbp()
	{
		BTBossVampireAttack.l l = new BTBossVampireAttack.l();
		l.jes = this;
		l.jer = base.GetComponent<MonsterManager>();
		if (l.jer.weapon_col == null)
		{
			Debug.LogError(this.gameObject.name + a.bqa());
			return;
		}
		if (l.jer.monsterUnit.isDead)
		{
			return;
		}
		l.jer.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
		l.jer.weapon_col.enabled = true;
		l.jer.AnimatorHelp.dsv(a.bqb(), new global::System.Action(l.bdb), false);
	}

	// Token: 0x0600041C RID: 1052 RVA: 0x00020054 File Offset: 0x0001E254
	public void bdd()
	{
		BTBossVampireAttack.l l = new BTBossVampireAttack.l();
		l.jes = this;
		l.jer = base.GetComponent<MonsterManager>();
		if (l.jer.weapon_col == null)
		{
			Debug.LogError(this.gameObject.name + a.bob());
			return;
		}
		if (l.jer.monsterUnit.isDead)
		{
			return;
		}
		l.jer.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
		l.jer.weapon_col.enabled = true;
		l.jer.AnimatorHelp.dsv(a.boz(), new global::System.Action(l.bdb), false);
	}

	// Token: 0x0600041D RID: 1053 RVA: 0x00020104 File Offset: 0x0001E304
	private bool bdc()
	{
		int num = 0;
		int num2 = 0;
		foreach (Collider collider in Physics.OverlapSphere(this.transform.position, this.jew))
		{
			if (collider.gameObject.CompareTag(a.boo()))
			{
				HeroManager component = collider.gameObject.GetComponent<HeroManager>();
				if (component != null && !component.heroUnit.isDead && !component.heroUnit.isInHouse && component.isGround && !component.heroUnit.isInAltar && !component.heroUnit.isWaitToRegister)
				{
					if (component.attackType == cb.melee)
					{
						num++;
					}
					else if (component.attackType == cb.range || component.attackType == cb.point_magic || component.attackType == cb.point_range)
					{
						num2++;
					}
				}
			}
		}
		return num > num2;
	}

	// Token: 0x0600041E RID: 1054 RVA: 0x000201EC File Offset: 0x0001E3EC
	private bool mhx()
	{
		int num = 0;
		int num2 = 0;
		foreach (Collider collider in Physics.OverlapSphere(this.transform.position, this.jew))
		{
			if (collider.gameObject.CompareTag(a.bqc()))
			{
				HeroManager component = collider.gameObject.GetComponent<HeroManager>();
				if (component != null && !component.heroUnit.isDead && !component.heroUnit.isInHouse && component.isGround && !component.heroUnit.isInAltar && !component.heroUnit.isWaitToRegister)
				{
					if (component.attackType == cb.melee)
					{
						num++;
					}
					else if (component.attackType == cb.range || component.attackType == cb.point_magic || component.attackType == cb.point_range)
					{
						num2++;
					}
				}
			}
		}
		return num > num2;
	}

	// Token: 0x0600041F RID: 1055 RVA: 0x000202D4 File Offset: 0x0001E4D4
	public virtual void jep()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			this.jeu = base.GetComponent<MonsterManager>().target;
		}
		base.GetComponent<MonsterManager>().target == null;
		this.jet = base.GetComponent<MonsterManager>().monsterUnit.bps(a.bqd());
	}

	// Token: 0x06000421 RID: 1057 RVA: 0x00020358 File Offset: 0x0001E558
	public virtual void lqd()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			this.jeu = base.GetComponent<MonsterManager>().target;
		}
		base.GetComponent<MonsterManager>().target == null;
		this.jet = base.GetComponent<MonsterManager>().monsterUnit.bps(a.bqe());
	}

	// Token: 0x06000422 RID: 1058 RVA: 0x000203BC File Offset: 0x0001E5BC
	public void eru()
	{
		BTBossVampireAttack.l l = new BTBossVampireAttack.l();
		l.jes = this;
		l.jer = base.GetComponent<MonsterManager>();
		if (l.jer.weapon_col == null)
		{
			Debug.LogError(this.gameObject.name + a.bqf());
			return;
		}
		if (l.jer.monsterUnit.isDead)
		{
			return;
		}
		l.jer.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
		l.jer.weapon_col.enabled = true;
		l.jer.AnimatorHelp.dsv(a.bqg(), new global::System.Action(l.bdb), false);
	}

	// Token: 0x06000423 RID: 1059 RVA: 0x0002046C File Offset: 0x0001E66C
	private bool kwm()
	{
		int num = 0;
		int num2 = 0;
		foreach (Collider collider in Physics.OverlapSphere(this.transform.position, this.jew))
		{
			if (collider.gameObject.CompareTag(a.bqh()))
			{
				HeroManager component = collider.gameObject.GetComponent<HeroManager>();
				if (component != null && !component.heroUnit.isDead && !component.heroUnit.isInHouse && component.isGround && !component.heroUnit.isInAltar && !component.heroUnit.isWaitToRegister)
				{
					if (component.attackType == cb.melee)
					{
						num++;
					}
					else if (component.attackType == cb.range || component.attackType == cb.point_magic || component.attackType == cb.point_range)
					{
						num2++;
					}
				}
			}
		}
		return num > num2;
	}

	// Token: 0x06000424 RID: 1060 RVA: 0x00020554 File Offset: 0x0001E754
	public void fvh()
	{
		BTBossVampireAttack.k k = new BTBossVampireAttack.k();
		k.jeq = this;
		k.jep = base.GetComponent<MonsterManager>();
		GameObject gameObject = null;
		float num = 6513f;
		foreach (Collider collider in Physics.OverlapSphere(this.transform.position, this.jew))
		{
			if (collider.gameObject.CompareTag(a.bqi()))
			{
				HeroManager component = collider.gameObject.GetComponent<HeroManager>();
				if (component != null && !component.heroUnit.isDead && !component.heroUnit.isInHouse && component.isGround && !component.heroUnit.isInAltar && !component.heroUnit.isWaitToRegister)
				{
					float num2 = Vector3.Distance(this.transform.position, collider.transform.position);
					if (num2 > num)
					{
						num = num2;
						gameObject = collider.gameObject;
					}
				}
			}
		}
		Debug.Log(a.bqj() + num.ToString() + a.bqk() + gameObject.name);
		if (gameObject != null && Vector3.Distance(this.transform.position, gameObject.transform.position) <= 486f)
		{
			Debug.Log(a.bql());
			return;
		}
		if (gameObject != null)
		{
			base.GetComponent<MonsterAction>().teleportObj = gameObject;
		}
		k.jep.AnimatorHelp.dsv(a.bqm(), new global::System.Action(k.bda), false);
	}

	// Token: 0x06000425 RID: 1061 RVA: 0x000206E8 File Offset: 0x0001E8E8
	public void koa()
	{
		BTBossVampireAttack.l l = new BTBossVampireAttack.l();
		l.jes = this;
		l.jer = base.GetComponent<MonsterManager>();
		if (l.jer.weapon_col == null)
		{
			Debug.LogError(this.gameObject.name + a.bqn());
			return;
		}
		if (l.jer.monsterUnit.isDead)
		{
			return;
		}
		l.jer.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
		l.jer.weapon_col.enabled = true;
		l.jer.AnimatorHelp.dsv(a.bqo(), new global::System.Action(l.bdb), false);
	}

	// Token: 0x06000426 RID: 1062 RVA: 0x00020798 File Offset: 0x0001E998
	private bool ojf()
	{
		int num = 0;
		int num2 = 0;
		foreach (Collider collider in Physics.OverlapSphere(this.transform.position, this.jew))
		{
			if (collider.gameObject.CompareTag(a.bqp()))
			{
				HeroManager component = collider.gameObject.GetComponent<HeroManager>();
				if (component != null && !component.heroUnit.isDead && !component.heroUnit.isInHouse && component.isGround && !component.heroUnit.isInAltar && !component.heroUnit.isWaitToRegister)
				{
					if (component.attackType == cb.melee)
					{
						num++;
					}
					else if (component.attackType == cb.range || component.attackType == cb.point_magic || component.attackType == cb.point_range)
					{
						num2++;
					}
				}
			}
		}
		return num > num2;
	}

	// Token: 0x06000427 RID: 1063 RVA: 0x00020880 File Offset: 0x0001EA80
	public void cvt()
	{
		BTBossVampireAttack.k k = new BTBossVampireAttack.k();
		k.jeq = this;
		k.jep = base.GetComponent<MonsterManager>();
		GameObject gameObject = null;
		float num = 7146f;
		foreach (Collider collider in Physics.OverlapSphere(this.transform.position, this.jew))
		{
			if (collider.gameObject.CompareTag(a.bqq()))
			{
				HeroManager component = collider.gameObject.GetComponent<HeroManager>();
				if (component != null && !component.heroUnit.isDead && !component.heroUnit.isInHouse && component.isGround && !component.heroUnit.isInAltar && !component.heroUnit.isWaitToRegister)
				{
					float num2 = Vector3.Distance(this.transform.position, collider.transform.position);
					if (num2 > num)
					{
						num = num2;
						gameObject = collider.gameObject;
					}
				}
			}
		}
		Debug.Log(a.bqr() + num.ToString() + a.bqs() + gameObject.name);
		if (gameObject != null && Vector3.Distance(this.transform.position, gameObject.transform.position) <= 5617f)
		{
			Debug.Log(a.bqt());
			return;
		}
		if (gameObject != null)
		{
			base.GetComponent<MonsterAction>().teleportObj = gameObject;
		}
		k.jep.AnimatorHelp.dsv(a.bqu(), new global::System.Action(k.bda), false);
	}

	// Token: 0x06000428 RID: 1064 RVA: 0x00020A14 File Offset: 0x0001EC14
	public void bdf()
	{
		BTBossVampireAttack.k k = new BTBossVampireAttack.k();
		k.jeq = this;
		k.jep = base.GetComponent<MonsterManager>();
		GameObject gameObject = null;
		float num = 0f;
		foreach (Collider collider in Physics.OverlapSphere(this.transform.position, this.jew))
		{
			if (collider.gameObject.CompareTag(a.boo()))
			{
				HeroManager component = collider.gameObject.GetComponent<HeroManager>();
				if (component != null && !component.heroUnit.isDead && !component.heroUnit.isInHouse && component.isGround && !component.heroUnit.isInAltar && !component.heroUnit.isWaitToRegister)
				{
					float num2 = Vector3.Distance(this.transform.position, collider.transform.position);
					if (num2 > num)
					{
						num = num2;
						gameObject = collider.gameObject;
					}
				}
			}
		}
		Debug.Log(a.bqv() + num.ToString() + a.bqw() + gameObject.name);
		if (gameObject != null && Vector3.Distance(this.transform.position, gameObject.transform.position) <= 30f)
		{
			Debug.Log(a.bqx());
			return;
		}
		if (gameObject != null)
		{
			base.GetComponent<MonsterAction>().teleportObj = gameObject;
		}
		k.jep.AnimatorHelp.dsv(a.bqy(), new global::System.Action(k.bda), false);
	}

	// Token: 0x06000429 RID: 1065 RVA: 0x00020BA8 File Offset: 0x0001EDA8
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		if (base.GetComponent<MonsterManager>().monsterUnit.isDead)
		{
			return TaskStatus.Running;
		}
		float num = Time.time - this.jex;
		bool flag = num < this.jey;
		Debug.Log(a.bop() + (this.jey - num).ToString());
		if (this.jeu == null)
		{
			base.GetComponent<MonsterManager>().target = null;
			return TaskStatus.Failure;
		}
		if (this.jeu != base.GetComponent<MonsterManager>().target)
		{
			this.jeu = base.GetComponent<MonsterManager>().target;
			return TaskStatus.Running;
		}
		if (this.jeu.GetComponent<HeroManager>() != null)
		{
			HeroManager component = this.jeu.GetComponent<HeroManager>();
			if (!component.heroUnit.isCrystal)
			{
				if (this.jeu == null || component.nqi == null || component.heroUnit.isInHouse || component.fsm.currentState == component.fsm.states[m.build] || component.heroUnit.isDead || component.isGrab || component.heroUnit.isInAltar || component.heroUnit.isWaitToRegister || component.heroUnit.isChild)
				{
					base.GetComponent<MonsterManager>().target = null;
					return TaskStatus.Failure;
				}
			}
			else if (this.jeu == null || component.heroUnit.hp <= 0f)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
		}
		else if (this.jeu.GetComponent<MonsterManager>() != null)
		{
			MonsterManager component2 = this.jeu.GetComponent<MonsterManager>();
			if (component2.fsm.currentState == component2.fsm.states[bn.grab] || component2.monsterUnit.isDead)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
			if (!base.GetComponent<MonsterManager>().monsterUnit.isCharm && !component2.monsterUnit.isCharm)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
		}
		else if (this.jeu.GetComponent<MinionManager>() != null)
		{
			MinionManager component3 = this.jeu.GetComponent<MinionManager>();
			if (component3.currentState == cm.Dead || component3.currentState == cm.Born || component3.minionUnit.hp <= 0f)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
		}
		Vector3 vector = new Vector3(this.jeu.transform.position.x, this.jeu.transform.position.y, this.transform.position.z);
		if (this.jeu.transform.position.x > this.transform.position.x)
		{
			this.transform.localScale = new Vector3(1f, 1f, 1f);
		}
		else
		{
			this.transform.localScale = new Vector3(-1f, 1f, 1f);
		}
		if (Vector3.Distance(new Vector3(this.transform.position.x, 0f, 0f), new Vector3(vector.x, 0f, 0f)) - this.jeu.GetComponent<CapsuleCollider>().radius + 4f >= this.transform.GetComponent<MonsterManager>().monsterUnit.attackRange)
		{
			return TaskStatus.Running;
		}
		if (flag)
		{
			base.GetComponent<MonsterManager>().attackType = cb.point_magic;
			this.bdd();
			return TaskStatus.Success;
		}
		bool flag2 = this.bdc();
		bool flag3;
		if (global::UnityEngine.Random.value < 0.2f)
		{
			flag3 = flag2;
		}
		else
		{
			flag3 = !flag2;
		}
		if (flag3)
		{
			this.bdd();
			return TaskStatus.Success;
		}
		this.bdf();
		this.jex = Time.time;
		return TaskStatus.Success;
	}

	// Token: 0x0600042A RID: 1066 RVA: 0x00020F98 File Offset: 0x0001F198
	public void fia()
	{
		BTBossVampireAttack.k k = new BTBossVampireAttack.k();
		k.jeq = this;
		k.jep = base.GetComponent<MonsterManager>();
		GameObject gameObject = null;
		float num = -4266f;
		foreach (Collider collider in Physics.OverlapSphere(this.transform.position, this.jew))
		{
			if (collider.gameObject.CompareTag(a.bqz()))
			{
				HeroManager component = collider.gameObject.GetComponent<HeroManager>();
				if (component != null && !component.heroUnit.isDead && !component.heroUnit.isInHouse && component.isGround && !component.heroUnit.isInAltar && !component.heroUnit.isWaitToRegister)
				{
					float num2 = Vector3.Distance(this.transform.position, collider.transform.position);
					if (num2 > num)
					{
						num = num2;
						gameObject = collider.gameObject;
					}
				}
			}
		}
		Debug.Log(a.bra() + num.ToString() + a.brb() + gameObject.name);
		if (gameObject != null && Vector3.Distance(this.transform.position, gameObject.transform.position) <= 5884f)
		{
			Debug.Log(a.brc());
			return;
		}
		if (gameObject != null)
		{
			base.GetComponent<MonsterAction>().teleportObj = gameObject;
		}
		k.jep.AnimatorHelp.dsv(a.brd(), new global::System.Action(k.bda), false);
	}

	// Token: 0x04000108 RID: 264
	public SharedFloat jet;

	// Token: 0x04000109 RID: 265
	private GameObject jeu;

	// Token: 0x0400010A RID: 266
	private int jev;

	// Token: 0x0400010B RID: 267
	public float jew = 500f;

	// Token: 0x0400010C RID: 268
	private float jex;

	// Token: 0x0400010D RID: 269
	public float jey = 3f;

	// Token: 0x02000039 RID: 57
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class k
	{
		// Token: 0x0600042C RID: 1068 RVA: 0x0002112C File Offset: 0x0001F32C
		internal void dyr()
		{
			if (this.jep.weapon_col == null)
			{
				Debug.LogError(this.jeq.gameObject.name + a.bpy());
				return;
			}
			this.jep.weapon_col.enabled = false;
			this.jep.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x00021194 File Offset: 0x0001F394
		internal void bda()
		{
			if (this.jep.weapon_col == null)
			{
				Debug.LogError(this.jeq.gameObject.name + a.bob());
				return;
			}
			this.jep.weapon_col.enabled = false;
			this.jep.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
		}

		// Token: 0x0400010E RID: 270
		public MonsterManager jep;

		// Token: 0x0400010F RID: 271
		public BTBossVampireAttack jeq;
	}

	// Token: 0x0200003A RID: 58
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class l
	{
		// Token: 0x0600042F RID: 1071 RVA: 0x000211FC File Offset: 0x0001F3FC
		internal void bdb()
		{
			if (this.jer.weapon_col == null)
			{
				Debug.LogError(this.jes.gameObject.name + a.bob());
				return;
			}
			this.jer.weapon_col.enabled = false;
			this.jer.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x00021264 File Offset: 0x0001F464
		internal void koz()
		{
			if (this.jer.weapon_col == null)
			{
				Debug.LogError(this.jes.gameObject.name + a.bpz());
				return;
			}
			this.jer.weapon_col.enabled = false;
			this.jer.weapon_col.GetComponent<MonsterWeaponCol>().ResetTriggers();
		}

		// Token: 0x04000110 RID: 272
		public MonsterManager jer;

		// Token: 0x04000111 RID: 273
		public BTBossVampireAttack jes;
	}
}
