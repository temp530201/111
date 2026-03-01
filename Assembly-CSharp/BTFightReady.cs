using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000046 RID: 70
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTFightReady : BehaviorDesigner.Runtime.Tasks.Action
{
	// Token: 0x06000493 RID: 1171 RVA: 0x0002A780 File Offset: 0x00028980
	public virtual TaskStatus hiv()
	{
		if (this.jgz == null)
		{
			Debug.Log(a.cbx());
			return TaskStatus.Failure;
		}
		MonsterManager monsterManager;
		if (this.jgz.TryGetComponent<MonsterManager>(out monsterManager))
		{
			if (monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab])
			{
				Debug.Log(a.cby() + this.jgz.name + a.cbz());
				return TaskStatus.Failure;
			}
			if (monsterManager.monsterUnit.isDead)
			{
				Debug.LogWarning(a.cca() + this.jgz.name + a.ccb());
				return TaskStatus.Failure;
			}
		}
		HeroManager heroManager;
		if (this.jgz.TryGetComponent<HeroManager>(out heroManager))
		{
			if (heroManager.heroUnit.isInHouse)
			{
				Debug.Log(a.ccc() + this.jgz.name + a.ccd());
				return TaskStatus.Failure;
			}
			if (base.GetComponent<HeroManager>().attackType == cb.heal && heroManager.heroUnit.hp >= heroManager.heroUnit.bps(a.cce()))
			{
				Debug.Log(string.Format(a.ccf(), this.jgz.name, heroManager.heroUnit.hp, heroManager.heroUnit.bps(a.ccg())));
				return TaskStatus.Failure;
			}
			if (base.GetComponent<HeroManager>().attackType == cb.shield && heroManager.heroUnit.isDead)
			{
				Debug.Log(a.cch() + this.jgz.name + a.cci());
				return TaskStatus.Failure;
			}
		}
		new Vector3(this.jgz.transform.position.x, this.jgz.transform.position.y, this.transform.position.z);
		if (this.jgz.transform.position.x > this.transform.position.x)
		{
			this.transform.Find(a.ccj()).localScale = new Vector3(-3726f, -9851f, -4922f);
		}
		else
		{
			this.transform.Find(a.cck()).localScale = new Vector3(277f, -7774f, 3332f);
		}
		base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.ccl());
		return TaskStatus.Success;
	}

	// Token: 0x06000494 RID: 1172 RVA: 0x0002A9DC File Offset: 0x00028BDC
	public virtual void dil()
	{
		if (base.GetComponent<HeroManager>().target != null)
		{
			this.jgz = base.GetComponent<HeroManager>().target;
		}
		if (base.GetComponent<HeroManager>().target == null)
		{
			Debug.Log(a.ccm());
		}
	}

	// Token: 0x06000495 RID: 1173 RVA: 0x0002AA2C File Offset: 0x00028C2C
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnStart()
	{
		if (base.GetComponent<HeroManager>().target != null)
		{
			this.jgz = base.GetComponent<HeroManager>().target;
		}
		if (base.GetComponent<HeroManager>().target == null)
		{
			Debug.Log(a.bvx());
		}
	}

	// Token: 0x06000497 RID: 1175 RVA: 0x0002AA7C File Offset: 0x00028C7C
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		if (this.jgz == null)
		{
			Debug.Log(a.bwb());
			return TaskStatus.Failure;
		}
		MonsterManager monsterManager;
		if (this.jgz.TryGetComponent<MonsterManager>(out monsterManager))
		{
			if (monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab])
			{
				Debug.Log(a.bwc() + this.jgz.name + a.bwd());
				return TaskStatus.Failure;
			}
			if (monsterManager.monsterUnit.isDead)
			{
				Debug.LogWarning(a.bwc() + this.jgz.name + a.bxu());
				return TaskStatus.Failure;
			}
		}
		HeroManager heroManager;
		if (this.jgz.TryGetComponent<HeroManager>(out heroManager))
		{
			if (heroManager.heroUnit.isInHouse)
			{
				Debug.Log(a.bwc() + this.jgz.name + a.bwe());
				return TaskStatus.Failure;
			}
			if (base.GetComponent<HeroManager>().attackType == cb.heal && heroManager.heroUnit.hp >= heroManager.heroUnit.bps(a.bae()))
			{
				Debug.Log(string.Format(a.bwf(), this.jgz.name, heroManager.heroUnit.hp, heroManager.heroUnit.bps(a.bae())));
				return TaskStatus.Failure;
			}
			if (base.GetComponent<HeroManager>().attackType == cb.shield && heroManager.heroUnit.isDead)
			{
				Debug.Log(a.bwc() + this.jgz.name + a.bxu());
				return TaskStatus.Failure;
			}
		}
		new Vector3(this.jgz.transform.position.x, this.jgz.transform.position.y, this.transform.position.z);
		if (this.jgz.transform.position.x > this.transform.position.x)
		{
			this.transform.Find(a.bsh()).localScale = new Vector3(1f, 1f, 1f);
		}
		else
		{
			this.transform.Find(a.bsh()).localScale = new Vector3(-1f, 1f, 1f);
		}
		base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.ccn());
		return TaskStatus.Success;
	}

	// Token: 0x04000146 RID: 326
	public SharedFloat jgy;

	// Token: 0x04000147 RID: 327
	private GameObject jgz;
}
