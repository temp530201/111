using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000042 RID: 66
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTFightHeal : BehaviorDesigner.Runtime.Tasks.Action
{
	// Token: 0x06000475 RID: 1141 RVA: 0x000276FC File Offset: 0x000258FC
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		if (this.jgn == null)
		{
			Debug.Log(a.bwb());
			return TaskStatus.Failure;
		}
		MonsterManager monsterManager;
		if (this.jgn.TryGetComponent<MonsterManager>(out monsterManager))
		{
			if (monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab])
			{
				Debug.Log(a.bwc() + this.jgn.name + a.bwd());
				return TaskStatus.Failure;
			}
			if (monsterManager.monsterUnit.isDead)
			{
				Debug.LogWarning(a.bwc() + this.jgn.name + a.bxu());
				return TaskStatus.Failure;
			}
		}
		HeroManager heroManager;
		if (this.jgn.TryGetComponent<HeroManager>(out heroManager))
		{
			if (heroManager.heroUnit.isInHouse)
			{
				Debug.Log(a.bwc() + this.jgn.name + a.bwe());
				return TaskStatus.Failure;
			}
			if (heroManager.heroUnit.hp >= heroManager.heroUnit.nqk)
			{
				return TaskStatus.Failure;
			}
		}
		Vector3 vector = new Vector3(this.jgn.transform.position.x, this.jgn.transform.position.y, this.transform.position.z);
		if (this.jgn.transform.position.x > this.transform.position.x)
		{
			this.transform.Find(a.bsh()).localScale = new Vector3(1f, 1f, 1f);
		}
		else
		{
			this.transform.Find(a.bsh()).localScale = new Vector3(-1f, 1f, 1f);
		}
		if (Vector3.Distance(new Vector3(this.transform.position.x, 0f, 0f), new Vector3(vector.x, 0f, 0f)) - this.jgn.GetComponent<CapsuleCollider>().radius + 4f >= this.transform.GetComponent<HeroManager>().heroUnit.nqo)
		{
			return TaskStatus.Running;
		}
		if (this.transform.GetComponent<HeroManager>().attackType == cb.heal)
		{
			base.GetComponent<HeroManager>().bln();
			return TaskStatus.Success;
		}
		Debug.LogError(a.bwg());
		return TaskStatus.Failure;
	}

	// Token: 0x06000477 RID: 1143 RVA: 0x00027948 File Offset: 0x00025B48
	public virtual TaskStatus un()
	{
		if (this.jgn == null)
		{
			Debug.Log(a.bxv());
			return TaskStatus.Failure;
		}
		MonsterManager monsterManager;
		if (this.jgn.TryGetComponent<MonsterManager>(out monsterManager))
		{
			if (monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab])
			{
				Debug.Log(a.bxw() + this.jgn.name + a.bxx());
				return TaskStatus.Failure;
			}
			if (monsterManager.monsterUnit.isDead)
			{
				Debug.LogWarning(a.bxy() + this.jgn.name + a.bxz());
				return TaskStatus.Failure;
			}
		}
		HeroManager heroManager;
		if (this.jgn.TryGetComponent<HeroManager>(out heroManager))
		{
			if (heroManager.heroUnit.isInHouse)
			{
				Debug.Log(a.bya() + this.jgn.name + a.byb());
				return TaskStatus.Failure;
			}
			if (heroManager.heroUnit.hp >= heroManager.heroUnit.nqk)
			{
				return TaskStatus.Failure;
			}
		}
		Vector3 vector = new Vector3(this.jgn.transform.position.x, this.jgn.transform.position.y, this.transform.position.z);
		if (this.jgn.transform.position.x > this.transform.position.x)
		{
			this.transform.Find(a.byc()).localScale = new Vector3(-4562f, 8356f, -7795f);
		}
		else
		{
			this.transform.Find(a.byd()).localScale = new Vector3(6047f, 6141f, -8476f);
		}
		if (Vector3.Distance(new Vector3(this.transform.position.x, -6763f, -9455f), new Vector3(vector.x, -1332f, -6215f)) - this.jgn.GetComponent<CapsuleCollider>().radius + -101f >= this.transform.GetComponent<HeroManager>().heroUnit.nqo)
		{
			return TaskStatus.Running;
		}
		if (this.transform.GetComponent<HeroManager>().attackType == cb.heal)
		{
			base.GetComponent<HeroManager>().bln();
			return TaskStatus.Success;
		}
		Debug.LogError(a.bye());
		return TaskStatus.Failure;
	}

	// Token: 0x06000478 RID: 1144 RVA: 0x00027B94 File Offset: 0x00025D94
	public virtual void jhs()
	{
		if (base.GetComponent<HeroManager>().target != null)
		{
			this.jgn = base.GetComponent<HeroManager>().target;
		}
		if (base.GetComponent<HeroManager>().target == null)
		{
			Debug.Log(a.byf());
		}
		this.jgm = base.GetComponent<HeroManager>().heroUnit.bps(a.byg());
	}

	// Token: 0x06000479 RID: 1145 RVA: 0x00027C04 File Offset: 0x00025E04
	public virtual void esq()
	{
		if (base.GetComponent<HeroManager>().target != null)
		{
			this.jgn = base.GetComponent<HeroManager>().target;
		}
		if (base.GetComponent<HeroManager>().target == null)
		{
			Debug.Log(a.byh());
		}
		this.jgm = base.GetComponent<HeroManager>().heroUnit.bps(a.byi());
	}

	// Token: 0x0600047A RID: 1146 RVA: 0x00027C74 File Offset: 0x00025E74
	public virtual void buu()
	{
		if (base.GetComponent<HeroManager>().target != null)
		{
			this.jgn = base.GetComponent<HeroManager>().target;
		}
		if (base.GetComponent<HeroManager>().target == null)
		{
			Debug.Log(a.byj());
		}
		this.jgm = base.GetComponent<HeroManager>().heroUnit.bps(a.byk());
	}

	// Token: 0x0600047B RID: 1147 RVA: 0x00027CE4 File Offset: 0x00025EE4
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnStart()
	{
		if (base.GetComponent<HeroManager>().target != null)
		{
			this.jgn = base.GetComponent<HeroManager>().target;
		}
		if (base.GetComponent<HeroManager>().target == null)
		{
			Debug.Log(a.bvx());
		}
		this.jgm = base.GetComponent<HeroManager>().heroUnit.bps(a.lf());
	}

	// Token: 0x0600047C RID: 1148 RVA: 0x00027D54 File Offset: 0x00025F54
	public virtual TaskStatus fpv()
	{
		if (this.jgn == null)
		{
			Debug.Log(a.byl());
			return TaskStatus.Failure;
		}
		MonsterManager monsterManager;
		if (this.jgn.TryGetComponent<MonsterManager>(out monsterManager))
		{
			if (monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab])
			{
				Debug.Log(a.bym() + this.jgn.name + a.byn());
				return TaskStatus.Failure;
			}
			if (monsterManager.monsterUnit.isDead)
			{
				Debug.LogWarning(a.byo() + this.jgn.name + a.byp());
				return TaskStatus.Failure;
			}
		}
		HeroManager heroManager;
		if (this.jgn.TryGetComponent<HeroManager>(out heroManager))
		{
			if (heroManager.heroUnit.isInHouse)
			{
				Debug.Log(a.byq() + this.jgn.name + a.byr());
				return TaskStatus.Failure;
			}
			if (heroManager.heroUnit.hp >= heroManager.heroUnit.nqk)
			{
				return TaskStatus.Failure;
			}
		}
		Vector3 vector = new Vector3(this.jgn.transform.position.x, this.jgn.transform.position.y, this.transform.position.z);
		if (this.jgn.transform.position.x > this.transform.position.x)
		{
			this.transform.Find(a.bys()).localScale = new Vector3(-4162f, -4369f, -2584f);
		}
		else
		{
			this.transform.Find(a.byt()).localScale = new Vector3(-8640f, -5368f, 9041f);
		}
		if (Vector3.Distance(new Vector3(this.transform.position.x, 1352f, 3815f), new Vector3(vector.x, -3214f, -4236f)) - this.jgn.GetComponent<CapsuleCollider>().radius + -2445f >= this.transform.GetComponent<HeroManager>().heroUnit.nqo)
		{
			return TaskStatus.Running;
		}
		if (this.transform.GetComponent<HeroManager>().attackType == cb.heal)
		{
			base.GetComponent<HeroManager>().bln();
			return TaskStatus.Success;
		}
		Debug.LogError(a.byu());
		return TaskStatus.Failure;
	}

	// Token: 0x0600047D RID: 1149 RVA: 0x00027FA0 File Offset: 0x000261A0
	public virtual TaskStatus bqr()
	{
		if (this.jgn == null)
		{
			Debug.Log(a.byv());
			return TaskStatus.Failure;
		}
		MonsterManager monsterManager;
		if (this.jgn.TryGetComponent<MonsterManager>(out monsterManager))
		{
			if (monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab])
			{
				Debug.Log(a.byw() + this.jgn.name + a.byx());
				return TaskStatus.Failure;
			}
			if (monsterManager.monsterUnit.isDead)
			{
				Debug.LogWarning(a.byy() + this.jgn.name + a.byz());
				return TaskStatus.Failure;
			}
		}
		HeroManager heroManager;
		if (this.jgn.TryGetComponent<HeroManager>(out heroManager))
		{
			if (heroManager.heroUnit.isInHouse)
			{
				Debug.Log(a.bza() + this.jgn.name + a.bzb());
				return TaskStatus.Failure;
			}
			if (heroManager.heroUnit.hp >= heroManager.heroUnit.nqk)
			{
				return TaskStatus.Failure;
			}
		}
		Vector3 vector = new Vector3(this.jgn.transform.position.x, this.jgn.transform.position.y, this.transform.position.z);
		if (this.jgn.transform.position.x > this.transform.position.x)
		{
			this.transform.Find(a.bzc()).localScale = new Vector3(-3990f, -5127f, -4548f);
		}
		else
		{
			this.transform.Find(a.bzd()).localScale = new Vector3(6246f, -2020f, -5732f);
		}
		if (Vector3.Distance(new Vector3(this.transform.position.x, 8400f, 5395f), new Vector3(vector.x, -9963f, -1059f)) - this.jgn.GetComponent<CapsuleCollider>().radius + -8617f >= this.transform.GetComponent<HeroManager>().heroUnit.nqo)
		{
			return TaskStatus.Running;
		}
		if (this.transform.GetComponent<HeroManager>().attackType == cb.heal)
		{
			base.GetComponent<HeroManager>().bln();
			return TaskStatus.Success;
		}
		Debug.LogError(a.bze());
		return TaskStatus.Failure;
	}

	// Token: 0x0400013A RID: 314
	public SharedFloat jgm;

	// Token: 0x0400013B RID: 315
	private GameObject jgn;
}
