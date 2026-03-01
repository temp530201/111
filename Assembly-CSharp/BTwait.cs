using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000063 RID: 99
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTwait : BehaviorDesigner.Runtime.Tasks.Action
{
	// Token: 0x060005A4 RID: 1444 RVA: 0x0003DBE8 File Offset: 0x0003BDE8
	public virtual void lck()
	{
		this.jle = 2750f / base.GetComponent<HeroManager>().heroUnit.bps(a.crp());
	}

	// Token: 0x060005A5 RID: 1445 RVA: 0x0003DC0C File Offset: 0x0003BE0C
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnStart()
	{
		if (base.GetComponent<HeroManager>().heroUnit.bps(a.lf()) == 0f)
		{
			this.jle = 1f;
		}
		else
		{
			this.jle = 1f / base.GetComponent<HeroManager>().heroUnit.bps(a.lf());
		}
		this.jlg = Time.time;
		this.jlf = this.jle;
	}

	// Token: 0x060005A6 RID: 1446 RVA: 0x0003DC7C File Offset: 0x0003BE7C
	public virtual TaskStatus olo()
	{
		if (base.GetComponent<HeroManager>().target == null)
		{
			return TaskStatus.Failure;
		}
		GameObject target = base.GetComponent<HeroManager>().target;
		HeroManager heroManager;
		if (target.TryGetComponent<HeroManager>(out heroManager))
		{
			if (heroManager.heroUnit.isInHouse)
			{
				return TaskStatus.Failure;
			}
			if (base.GetComponent<HeroManager>().attackType == cb.heal && heroManager.heroUnit.hp >= heroManager.heroUnit.bps(a.crq()))
			{
				return TaskStatus.Failure;
			}
			if (base.GetComponent<HeroManager>().attackType == cb.shield && heroManager.heroUnit.isDead)
			{
				Debug.Log(a.crr() + target.name + a.crs());
				return TaskStatus.Failure;
			}
		}
		if (this.jlg + this.jlf < Time.time)
		{
			base.GetComponent<HeroManager>().fsm.bga(m.fight);
			return TaskStatus.Success;
		}
		return TaskStatus.Running;
	}

	// Token: 0x060005A7 RID: 1447 RVA: 0x0003DD54 File Offset: 0x0003BF54
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		if (base.GetComponent<HeroManager>().target == null)
		{
			return TaskStatus.Failure;
		}
		GameObject target = base.GetComponent<HeroManager>().target;
		HeroManager heroManager;
		if (target.TryGetComponent<HeroManager>(out heroManager))
		{
			if (heroManager.heroUnit.isInHouse)
			{
				return TaskStatus.Failure;
			}
			if (base.GetComponent<HeroManager>().attackType == cb.heal && heroManager.heroUnit.hp >= heroManager.heroUnit.bps(a.bae()))
			{
				return TaskStatus.Failure;
			}
			if (base.GetComponent<HeroManager>().attackType == cb.shield && heroManager.heroUnit.isDead)
			{
				Debug.Log(a.crt() + target.name + a.bxu());
				return TaskStatus.Failure;
			}
		}
		if (this.jlg + this.jlf < Time.time)
		{
			base.GetComponent<HeroManager>().fsm.bga(m.fight);
			return TaskStatus.Success;
		}
		return TaskStatus.Running;
	}

	// Token: 0x060005A8 RID: 1448 RVA: 0x0003DE2A File Offset: 0x0003C02A
	public virtual void jgn()
	{
		this.jle = -1226f / base.GetComponent<HeroManager>().heroUnit.bps(a.cru());
	}

	// Token: 0x060005A9 RID: 1449 RVA: 0x0003DE4D File Offset: 0x0003C04D
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnPause(bool paused)
	{
		if (paused)
		{
			this.jlh = Time.time;
			return;
		}
		this.jlg += Time.time - this.jlh;
	}

	// Token: 0x060005AA RID: 1450 RVA: 0x0003DE77 File Offset: 0x0003C077
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnReset()
	{
		this.jle = 1f / base.GetComponent<HeroManager>().heroUnit.bps(a.lf());
	}

	// Token: 0x060005AB RID: 1451 RVA: 0x0003DE9A File Offset: 0x0003C09A
	public virtual void jsk()
	{
		this.jle = -6931f / base.GetComponent<HeroManager>().heroUnit.bps(a.crv());
	}

	// Token: 0x060005AC RID: 1452 RVA: 0x0003DEC0 File Offset: 0x0003C0C0
	public virtual TaskStatus jdq()
	{
		if (base.GetComponent<HeroManager>().target == null)
		{
			return TaskStatus.Failure;
		}
		GameObject target = base.GetComponent<HeroManager>().target;
		HeroManager heroManager;
		if (target.TryGetComponent<HeroManager>(out heroManager))
		{
			if (heroManager.heroUnit.isInHouse)
			{
				return TaskStatus.Failure;
			}
			if (base.GetComponent<HeroManager>().attackType == cb.heal && heroManager.heroUnit.hp >= heroManager.heroUnit.bps(a.crw()))
			{
				return TaskStatus.Failure;
			}
			if (base.GetComponent<HeroManager>().attackType == cb.shield && heroManager.heroUnit.isDead)
			{
				Debug.Log(a.crx() + target.name + a.cry());
				return TaskStatus.Failure;
			}
		}
		if (this.jlg + this.jlf < Time.time)
		{
			base.GetComponent<HeroManager>().fsm.bga(m.fight);
			return TaskStatus.Success;
		}
		return TaskStatus.Running;
	}

	// Token: 0x060005AD RID: 1453 RVA: 0x0003DF96 File Offset: 0x0003C196
	public virtual void klp()
	{
		this.jle = -6433f / base.GetComponent<HeroManager>().heroUnit.bps(a.crz());
	}

	// Token: 0x040001B6 RID: 438
	private float jle = 1f;

	// Token: 0x040001B7 RID: 439
	private float jlf;

	// Token: 0x040001B8 RID: 440
	private float jlg;

	// Token: 0x040001B9 RID: 441
	private float jlh;
}
