using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000048 RID: 72
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTFightSummon : BehaviorDesigner.Runtime.Tasks.Action
{
	// Token: 0x0600049F RID: 1183 RVA: 0x0002B0F8 File Offset: 0x000292F8
	public virtual void fgg()
	{
		if (base.GetComponent<HeroManager>().target != null)
		{
			this.jhd = base.GetComponent<HeroManager>().target;
		}
		if (base.GetComponent<HeroManager>().target == null)
		{
			Debug.Log(a.ccu());
		}
		this.jhc = base.GetComponent<HeroManager>().heroUnit.nqr;
	}

	// Token: 0x060004A0 RID: 1184 RVA: 0x0002B164 File Offset: 0x00029364
	public virtual TaskStatus bu()
	{
		if (this.jhd == null)
		{
			Debug.Log(a.ccv());
			return TaskStatus.Failure;
		}
		MonsterManager monsterManager;
		if (this.jhd.TryGetComponent<MonsterManager>(out monsterManager))
		{
			if (monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab])
			{
				Debug.Log(a.ccw() + this.jhd.name + a.ccx());
				return TaskStatus.Failure;
			}
			if (monsterManager.monsterUnit.isDead)
			{
				Debug.LogWarning(a.ccy() + this.jhd.name + a.ccz());
				return TaskStatus.Failure;
			}
		}
		HeroManager heroManager;
		if (this.jhd.TryGetComponent<HeroManager>(out heroManager))
		{
			if (heroManager.heroUnit.isInHouse)
			{
				Debug.Log(a.cda() + this.jhd.name + a.cdb());
				return TaskStatus.Failure;
			}
			if (heroManager.heroUnit.hp >= heroManager.heroUnit.bps(a.cdc()))
			{
				Debug.Log(string.Format(a.cdd(), this.jhd.name, heroManager.heroUnit.hp, heroManager.heroUnit.bps(a.cde())));
				return TaskStatus.Failure;
			}
		}
		Vector3 vector = new Vector3(this.jhd.transform.position.x, this.jhd.transform.position.y, this.transform.position.z);
		if (this.jhd.transform.position.x > this.transform.position.x)
		{
			this.transform.Find(a.cdf()).localScale = new Vector3(-7492f, 9698f, 7673f);
		}
		else
		{
			this.transform.Find(a.cdg()).localScale = new Vector3(9213f, -7638f, -7367f);
		}
		if (this.transform.GetComponent<HeroManager>().attackType == cb.Summon && Vector3.Distance(new Vector3(this.transform.position.x, -8905f, 2352f), new Vector3(vector.x, 528f, -8400f)) - this.jhd.GetComponent<CapsuleCollider>().radius + 2265f < -6229f)
		{
			Debug.Log(Vector3.Distance(new Vector3(this.transform.position.x, 9807f, 8736f), new Vector3(vector.x, -8562f, 1918f)) - this.jhd.GetComponent<CapsuleCollider>().radius + -9420f);
			return TaskStatus.Success;
		}
		if (Vector3.Distance(new Vector3(this.transform.position.x, -9359f, -8853f), new Vector3(vector.x, -5246f, 4912f)) - this.jhd.GetComponent<CapsuleCollider>().radius + -428f >= this.transform.GetComponent<HeroManager>().heroUnit.nqo)
		{
			return TaskStatus.Running;
		}
		if (this.transform.GetComponent<HeroManager>().attackType == cb.Summon)
		{
			if (this.transform.GetComponent<HeroManager>().minions.Count < base.GetComponent<HeroAction>().summon_limit)
			{
				base.GetComponent<HeroManager>().blm();
			}
			return TaskStatus.Success;
		}
		Debug.Log(a.cdh());
		return TaskStatus.Success;
	}

	// Token: 0x060004A1 RID: 1185 RVA: 0x0002B4E0 File Offset: 0x000296E0
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnStart()
	{
		if (base.GetComponent<HeroManager>().target != null)
		{
			this.jhd = base.GetComponent<HeroManager>().target;
		}
		if (base.GetComponent<HeroManager>().target == null)
		{
			Debug.Log(a.bvx());
		}
		this.jhc = base.GetComponent<HeroManager>().heroUnit.nqr;
	}

	// Token: 0x060004A2 RID: 1186 RVA: 0x0002B54C File Offset: 0x0002974C
	public virtual TaskStatus jlp()
	{
		if (this.jhd == null)
		{
			Debug.Log(a.cdi());
			return TaskStatus.Failure;
		}
		MonsterManager monsterManager;
		if (this.jhd.TryGetComponent<MonsterManager>(out monsterManager))
		{
			if (monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab])
			{
				Debug.Log(a.cdj() + this.jhd.name + a.cdk());
				return TaskStatus.Failure;
			}
			if (monsterManager.monsterUnit.isDead)
			{
				Debug.LogWarning(a.cdl() + this.jhd.name + a.cdm());
				return TaskStatus.Failure;
			}
		}
		HeroManager heroManager;
		if (this.jhd.TryGetComponent<HeroManager>(out heroManager))
		{
			if (heroManager.heroUnit.isInHouse)
			{
				Debug.Log(a.cdn() + this.jhd.name + a.cdo());
				return TaskStatus.Failure;
			}
			if (heroManager.heroUnit.hp >= heroManager.heroUnit.bps(a.cdp()))
			{
				Debug.Log(string.Format(a.cdq(), this.jhd.name, heroManager.heroUnit.hp, heroManager.heroUnit.bps(a.cdr())));
				return TaskStatus.Failure;
			}
		}
		Vector3 vector = new Vector3(this.jhd.transform.position.x, this.jhd.transform.position.y, this.transform.position.z);
		if (this.jhd.transform.position.x > this.transform.position.x)
		{
			this.transform.Find(a.cds()).localScale = new Vector3(7396f, -1362f, -1383f);
		}
		else
		{
			this.transform.Find(a.cdt()).localScale = new Vector3(7854f, -5914f, 9108f);
		}
		if (this.transform.GetComponent<HeroManager>().attackType == cb.Summon && Vector3.Distance(new Vector3(this.transform.position.x, 1992f, 777f), new Vector3(vector.x, 8306f, -3153f)) - this.jhd.GetComponent<CapsuleCollider>().radius + 5837f < -1034f)
		{
			Debug.Log(Vector3.Distance(new Vector3(this.transform.position.x, -4518f, -1905f), new Vector3(vector.x, -3491f, 3290f)) - this.jhd.GetComponent<CapsuleCollider>().radius + 6749f);
			return TaskStatus.Success;
		}
		if (Vector3.Distance(new Vector3(this.transform.position.x, 6520f, 8326f), new Vector3(vector.x, -64f, 3456f)) - this.jhd.GetComponent<CapsuleCollider>().radius + -8987f >= this.transform.GetComponent<HeroManager>().heroUnit.nqo)
		{
			return TaskStatus.Running;
		}
		if (this.transform.GetComponent<HeroManager>().attackType == cb.Summon)
		{
			if (this.transform.GetComponent<HeroManager>().minions.Count < base.GetComponent<HeroAction>().summon_limit)
			{
				base.GetComponent<HeroManager>().blm();
			}
			return TaskStatus.Success;
		}
		Debug.Log(a.cdu());
		return TaskStatus.Success;
	}

	// Token: 0x060004A3 RID: 1187 RVA: 0x0002B8C8 File Offset: 0x00029AC8
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		if (this.jhd == null)
		{
			Debug.Log(a.bwb());
			return TaskStatus.Failure;
		}
		MonsterManager monsterManager;
		if (this.jhd.TryGetComponent<MonsterManager>(out monsterManager))
		{
			if (monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab])
			{
				Debug.Log(a.bwc() + this.jhd.name + a.bwd());
				return TaskStatus.Failure;
			}
			if (monsterManager.monsterUnit.isDead)
			{
				Debug.LogWarning(a.bwc() + this.jhd.name + a.bxu());
				return TaskStatus.Failure;
			}
		}
		HeroManager heroManager;
		if (this.jhd.TryGetComponent<HeroManager>(out heroManager))
		{
			if (heroManager.heroUnit.isInHouse)
			{
				Debug.Log(a.bwc() + this.jhd.name + a.bwe());
				return TaskStatus.Failure;
			}
			if (heroManager.heroUnit.hp >= heroManager.heroUnit.bps(a.bae()))
			{
				Debug.Log(string.Format(a.bwf(), this.jhd.name, heroManager.heroUnit.hp, heroManager.heroUnit.bps(a.bae())));
				return TaskStatus.Failure;
			}
		}
		Vector3 vector = new Vector3(this.jhd.transform.position.x, this.jhd.transform.position.y, this.transform.position.z);
		if (this.jhd.transform.position.x > this.transform.position.x)
		{
			this.transform.Find(a.bsh()).localScale = new Vector3(1f, 1f, 1f);
		}
		else
		{
			this.transform.Find(a.bsh()).localScale = new Vector3(-1f, 1f, 1f);
		}
		if (this.transform.GetComponent<HeroManager>().attackType == cb.Summon && Vector3.Distance(new Vector3(this.transform.position.x, 0f, 0f), new Vector3(vector.x, 0f, 0f)) - this.jhd.GetComponent<CapsuleCollider>().radius + 4f < 50f)
		{
			Debug.Log(Vector3.Distance(new Vector3(this.transform.position.x, 0f, 0f), new Vector3(vector.x, 0f, 0f)) - this.jhd.GetComponent<CapsuleCollider>().radius + 4f);
			return TaskStatus.Success;
		}
		if (Vector3.Distance(new Vector3(this.transform.position.x, 0f, 0f), new Vector3(vector.x, 0f, 0f)) - this.jhd.GetComponent<CapsuleCollider>().radius + 4f >= this.transform.GetComponent<HeroManager>().heroUnit.nqo)
		{
			return TaskStatus.Running;
		}
		if (this.transform.GetComponent<HeroManager>().attackType == cb.Summon)
		{
			if (this.transform.GetComponent<HeroManager>().minions.Count < base.GetComponent<HeroAction>().summon_limit)
			{
				base.GetComponent<HeroManager>().blm();
			}
			return TaskStatus.Success;
		}
		Debug.Log(a.bwg());
		return TaskStatus.Success;
	}

	// Token: 0x060004A4 RID: 1188 RVA: 0x0002BC44 File Offset: 0x00029E44
	public virtual void ibt()
	{
		if (base.GetComponent<HeroManager>().target != null)
		{
			this.jhd = base.GetComponent<HeroManager>().target;
		}
		if (base.GetComponent<HeroManager>().target == null)
		{
			Debug.Log(a.cdv());
		}
		this.jhc = base.GetComponent<HeroManager>().heroUnit.nqr;
	}

	// Token: 0x060004A5 RID: 1189 RVA: 0x0002BCB0 File Offset: 0x00029EB0
	public virtual void mga()
	{
		if (base.GetComponent<HeroManager>().target != null)
		{
			this.jhd = base.GetComponent<HeroManager>().target;
		}
		if (base.GetComponent<HeroManager>().target == null)
		{
			Debug.Log(a.cdw());
		}
		this.jhc = base.GetComponent<HeroManager>().heroUnit.nqr;
	}

	// Token: 0x0400014A RID: 330
	public SharedFloat jhc;

	// Token: 0x0400014B RID: 331
	private GameObject jhd;
}
