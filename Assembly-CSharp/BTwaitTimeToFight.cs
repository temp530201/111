using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000064 RID: 100
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTwaitTimeToFight : BehaviorDesigner.Runtime.Tasks.Action
{
	// Token: 0x060005AF RID: 1455 RVA: 0x0003DFCC File Offset: 0x0003C1CC
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnPause(bool paused)
	{
		if (paused)
		{
			this.jll = Time.time;
			return;
		}
		this.jlk += Time.time - this.jll;
	}

	// Token: 0x060005B0 RID: 1456 RVA: 0x0003DFF6 File Offset: 0x0003C1F6
	public virtual void clq()
	{
		this.jli = -9675f / base.GetComponent<HeroManager>().heroUnit.nqr;
	}

	// Token: 0x060005B2 RID: 1458 RVA: 0x0003E027 File Offset: 0x0003C227
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnReset()
	{
		this.jli = 1f / base.GetComponent<HeroManager>().heroUnit.nqr;
	}

	// Token: 0x060005B3 RID: 1459 RVA: 0x0003E045 File Offset: 0x0003C245
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnStart()
	{
		this.jli = 1f;
		this.jlk = Time.time;
		this.jlj = this.jli;
	}

	// Token: 0x060005B4 RID: 1460 RVA: 0x0003E069 File Offset: 0x0003C269
	public virtual void far()
	{
		this.jli = -2612f / base.GetComponent<HeroManager>().heroUnit.nqr;
	}

	// Token: 0x060005B5 RID: 1461 RVA: 0x0003E088 File Offset: 0x0003C288
	public virtual TaskStatus fji()
	{
		if (base.GetComponent<HeroManager>().target == null)
		{
			Debug.Log(a.csa());
			return TaskStatus.Failure;
		}
		GameObject target = base.GetComponent<HeroManager>().target;
		MonsterManager monsterManager;
		if (target.TryGetComponent<MonsterManager>(out monsterManager))
		{
			if (monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab])
			{
				Debug.Log(a.csb() + target.name + a.csc());
				return TaskStatus.Failure;
			}
			if (monsterManager.monsterUnit.isDead)
			{
				return TaskStatus.Failure;
			}
		}
		HeroManager heroManager;
		if (target.TryGetComponent<HeroManager>(out heroManager))
		{
			if (heroManager.heroUnit.isInHouse)
			{
				Debug.Log(a.csd() + target.name + a.cse());
				return TaskStatus.Failure;
			}
			if (base.GetComponent<HeroManager>().attackType == cb.heal && heroManager.heroUnit.hp >= heroManager.heroUnit.bps(a.csf()))
			{
				Debug.Log(a.csg() + target.name + a.csh());
				return TaskStatus.Failure;
			}
			if (base.GetComponent<HeroManager>().attackType == cb.shield && heroManager.heroUnit.isDead)
			{
				Debug.Log(a.csi() + target.name + a.csj());
				return TaskStatus.Failure;
			}
		}
		if (this.jlk + this.jlj < Time.time)
		{
			base.GetComponent<HeroManager>().fsm.bga(m.fight);
			return TaskStatus.Success;
		}
		return TaskStatus.Running;
	}

	// Token: 0x060005B6 RID: 1462 RVA: 0x0003DFCC File Offset: 0x0003C1CC
	public virtual void oc(bool paused)
	{
		if (paused)
		{
			this.jll = Time.time;
			return;
		}
		this.jlk += Time.time - this.jll;
	}

	// Token: 0x060005B7 RID: 1463 RVA: 0x0003E1EF File Offset: 0x0003C3EF
	public virtual void otk()
	{
		this.jli = 7721f;
		this.jlk = Time.time;
		this.jlj = this.jli;
	}

	// Token: 0x060005B8 RID: 1464 RVA: 0x0003E213 File Offset: 0x0003C413
	public virtual void efj()
	{
		this.jli = -5952f / base.GetComponent<HeroManager>().heroUnit.nqr;
	}

	// Token: 0x060005B9 RID: 1465 RVA: 0x0003DFCC File Offset: 0x0003C1CC
	public virtual void hrz(bool paused)
	{
		if (paused)
		{
			this.jll = Time.time;
			return;
		}
		this.jlk += Time.time - this.jll;
	}

	// Token: 0x060005BA RID: 1466 RVA: 0x0003DFCC File Offset: 0x0003C1CC
	public virtual void bjo(bool paused)
	{
		if (paused)
		{
			this.jll = Time.time;
			return;
		}
		this.jlk += Time.time - this.jll;
	}

	// Token: 0x060005BB RID: 1467 RVA: 0x0003E231 File Offset: 0x0003C431
	public virtual void bwj()
	{
		this.jli = 6736f;
		this.jlk = Time.time;
		this.jlj = this.jli;
	}

	// Token: 0x060005BC RID: 1468 RVA: 0x0003E258 File Offset: 0x0003C458
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		if (base.GetComponent<HeroManager>().target == null)
		{
			Debug.Log(a.csk());
			return TaskStatus.Failure;
		}
		GameObject target = base.GetComponent<HeroManager>().target;
		MonsterManager monsterManager;
		if (target.TryGetComponent<MonsterManager>(out monsterManager))
		{
			if (monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab])
			{
				Debug.Log(a.crt() + target.name + a.bwd());
				return TaskStatus.Failure;
			}
			if (monsterManager.monsterUnit.isDead)
			{
				return TaskStatus.Failure;
			}
		}
		HeroManager heroManager;
		if (target.TryGetComponent<HeroManager>(out heroManager))
		{
			if (heroManager.heroUnit.isInHouse)
			{
				Debug.Log(a.crt() + target.name + a.bwe());
				return TaskStatus.Failure;
			}
			if (base.GetComponent<HeroManager>().attackType == cb.heal && heroManager.heroUnit.hp >= heroManager.heroUnit.bps(a.bae()))
			{
				Debug.Log(a.crt() + target.name + a.csl());
				return TaskStatus.Failure;
			}
			if (base.GetComponent<HeroManager>().attackType == cb.shield && heroManager.heroUnit.isDead)
			{
				Debug.Log(a.crt() + target.name + a.bxu());
				return TaskStatus.Failure;
			}
		}
		if (this.jlk + this.jlj < Time.time)
		{
			base.GetComponent<HeroManager>().fsm.bga(m.fight);
			return TaskStatus.Success;
		}
		return TaskStatus.Running;
	}

	// Token: 0x060005BD RID: 1469 RVA: 0x0003DFCC File Offset: 0x0003C1CC
	public virtual void hai(bool paused)
	{
		if (paused)
		{
			this.jll = Time.time;
			return;
		}
		this.jlk += Time.time - this.jll;
	}

	// Token: 0x040001BA RID: 442
	private float jli = 1f;

	// Token: 0x040001BB RID: 443
	private float jlj;

	// Token: 0x040001BC RID: 444
	private float jlk;

	// Token: 0x040001BD RID: 445
	private float jll;
}
