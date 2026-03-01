using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000047 RID: 71
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTFightShield : BehaviorDesigner.Runtime.Tasks.Action
{
	// Token: 0x06000498 RID: 1176 RVA: 0x0002ACD8 File Offset: 0x00028ED8
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnStart()
	{
		if (base.GetComponent<HeroManager>().target != null)
		{
			this.jhb = base.GetComponent<HeroManager>().target;
		}
		if (base.GetComponent<HeroManager>().target == null)
		{
			Debug.Log(a.bvx());
		}
		this.jha = base.GetComponent<HeroManager>().heroUnit.bps(a.lf());
	}

	// Token: 0x06000499 RID: 1177 RVA: 0x0002AD48 File Offset: 0x00028F48
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		if (this.jhb == null)
		{
			Debug.Log(a.bwb());
			return TaskStatus.Failure;
		}
		MonsterManager monsterManager;
		if (this.jhb.TryGetComponent<MonsterManager>(out monsterManager))
		{
			if (monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab])
			{
				Debug.Log(a.bwc() + this.jhb.name + a.bwd());
				return TaskStatus.Failure;
			}
			if (monsterManager.monsterUnit.isDead)
			{
				Debug.LogWarning(a.bwc() + this.jhb.name + a.bxu());
				return TaskStatus.Failure;
			}
		}
		HeroManager heroManager;
		if (this.jhb.TryGetComponent<HeroManager>(out heroManager))
		{
			if (heroManager.heroUnit.isInHouse)
			{
				Debug.Log(a.bwc() + this.jhb.name + a.bwe());
				return TaskStatus.Failure;
			}
			if (heroManager.heroUnit.isDead)
			{
				Debug.Log(a.bwc() + this.jhb.name + a.bxu());
				return TaskStatus.Failure;
			}
		}
		Vector3 vector = new Vector3(this.jhb.transform.position.x, this.jhb.transform.position.y, this.transform.position.z);
		if (this.jhb.transform.position.x > this.transform.position.x)
		{
			this.transform.Find(a.bsh()).localScale = new Vector3(1f, 1f, 1f);
		}
		else
		{
			this.transform.Find(a.bsh()).localScale = new Vector3(-1f, 1f, 1f);
		}
		if (Vector3.Distance(new Vector3(this.transform.position.x, 0f, 0f), new Vector3(vector.x, 0f, 0f)) - this.jhb.GetComponent<CapsuleCollider>().radius + 4f >= this.transform.GetComponent<HeroManager>().heroUnit.nqo)
		{
			return TaskStatus.Running;
		}
		if (this.transform.GetComponent<HeroManager>().attackType == cb.shield)
		{
			base.GetComponent<HeroManager>().blo();
			return TaskStatus.Success;
		}
		Debug.LogError(a.bwg());
		return TaskStatus.Failure;
	}

	// Token: 0x0600049A RID: 1178 RVA: 0x0002AFA8 File Offset: 0x000291A8
	public virtual void nkt()
	{
		if (base.GetComponent<HeroManager>().target != null)
		{
			this.jhb = base.GetComponent<HeroManager>().target;
		}
		if (base.GetComponent<HeroManager>().target == null)
		{
			Debug.Log(a.cco());
		}
		this.jha = base.GetComponent<HeroManager>().heroUnit.bps(a.ccp());
	}

	// Token: 0x0600049B RID: 1179 RVA: 0x0002B018 File Offset: 0x00029218
	public virtual void kjv()
	{
		if (base.GetComponent<HeroManager>().target != null)
		{
			this.jhb = base.GetComponent<HeroManager>().target;
		}
		if (base.GetComponent<HeroManager>().target == null)
		{
			Debug.Log(a.ccq());
		}
		this.jha = base.GetComponent<HeroManager>().heroUnit.bps(a.ccr());
	}

	// Token: 0x0600049D RID: 1181 RVA: 0x0002B088 File Offset: 0x00029288
	public virtual void cjn()
	{
		if (base.GetComponent<HeroManager>().target != null)
		{
			this.jhb = base.GetComponent<HeroManager>().target;
		}
		if (base.GetComponent<HeroManager>().target == null)
		{
			Debug.Log(a.ccs());
		}
		this.jha = base.GetComponent<HeroManager>().heroUnit.bps(a.cct());
	}

	// Token: 0x04000148 RID: 328
	public SharedFloat jha;

	// Token: 0x04000149 RID: 329
	private GameObject jhb;
}
