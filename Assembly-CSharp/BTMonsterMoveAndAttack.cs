using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000056 RID: 86
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTMonsterMoveAndAttack : BehaviorDesigner.Runtime.Tasks.Action
{
	// Token: 0x06000528 RID: 1320 RVA: 0x00031F94 File Offset: 0x00030194
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnStart()
	{
		this.jix = 2f;
		if (base.GetComponent<MonsterManager>().target != null)
		{
			this.jiw = base.GetComponent<MonsterManager>().target;
		}
		if (base.GetComponent<MonsterManager>().target == null)
		{
			this.jiw = null;
			Debug.Log(a.bvx());
		}
		this.jiv = base.GetComponent<MonsterManager>().monsterUnit.bps(a.le());
	}

	// Token: 0x06000529 RID: 1321 RVA: 0x00032014 File Offset: 0x00030214
	private float jhh(GameObject a, Vector3 b)
	{
		float num = Vector3.Distance(new Vector3(this.transform.position.x, 5289f, 2043f), new Vector3(b.x, -5008f, 1205f));
		CapsuleCollider capsuleCollider;
		if (a.TryGetComponent<CapsuleCollider>(out capsuleCollider))
		{
			num = num - capsuleCollider.radius + 2010f;
		}
		else
		{
			num += 5670f;
		}
		return num;
	}

	// Token: 0x0600052A RID: 1322 RVA: 0x00032080 File Offset: 0x00030280
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		if (base.GetComponent<MonsterManager>().monsterUnit.isDead)
		{
			return TaskStatus.Running;
		}
		if (this.jiw == null)
		{
			base.GetComponent<MonsterManager>().target = null;
			return TaskStatus.Failure;
		}
		HeroManager heroManager;
		MonsterManager monsterManager;
		MinionManager minionManager;
		if (this.jiw.TryGetComponent<HeroManager>(out heroManager))
		{
			if (!heroManager.heroUnit.isCrystal)
			{
				if (this.jiw == null || heroManager.nqi == null || heroManager.heroUnit.isInHouse || heroManager.fsm.currentState == heroManager.fsm.states[m.build] || heroManager.heroUnit.isDead || heroManager.isGrab || heroManager.heroUnit.isInAltar || heroManager.heroUnit.isWaitToRegister || heroManager.heroUnit.isChild)
				{
					base.GetComponent<MonsterManager>().target = null;
					return TaskStatus.Failure;
				}
			}
			else if (this.jiw == null || heroManager.heroUnit.hp <= 0f)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
		}
		else if (this.jiw.TryGetComponent<MonsterManager>(out monsterManager))
		{
			if (monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab] || monsterManager.monsterUnit.isDead)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
		}
		else if (this.jiw.TryGetComponent<MinionManager>(out minionManager) && (minionManager.currentState == cm.Dead || minionManager.currentState == cm.Born || minionManager.minionUnit.hp <= 0f))
		{
			base.GetComponent<MonsterManager>().target = null;
			return TaskStatus.Failure;
		}
		this.jix -= Time.deltaTime;
		if (this.jix <= 0f)
		{
			Debug.Log(a.cin());
			base.GetComponent<MonsterManager>().target = null;
			return TaskStatus.Failure;
		}
		Vector3 vector = new Vector3(this.jiw.transform.position.x, this.jiw.transform.position.y, this.transform.position.z);
		float num = this.bdt(this.jiw, vector);
		if (num < this.transform.GetComponent<MonsterManager>().monsterUnit.attackRange && ((this.transform.GetComponent<MonsterManager>().attackType != cb.range && this.transform.GetComponent<MonsterManager>().attackType != cb.point_magic) || num >= this.transform.GetComponent<MonsterManager>().monsterUnit.nearAttackRange))
		{
			if (this.transform.position.x < vector.x)
			{
				this.transform.localScale = new Vector3(1f, 1f, 1f);
			}
			else
			{
				this.transform.localScale = new Vector3(-1f, 1f, 1f);
			}
			return TaskStatus.Success;
		}
		if (this.jiw.transform.position.x > this.transform.position.x)
		{
			this.jiy = 1;
		}
		else
		{
			this.jiy = -1;
		}
		if ((this.transform.GetComponent<MonsterManager>().attackType == cb.range || this.transform.GetComponent<MonsterManager>().attackType == cb.point_magic) && num < this.transform.GetComponent<MonsterManager>().monsterUnit.nearAttackRange)
		{
			base.GetComponent<Rigidbody>().velocity = new Vector3((float)(-(float)this.jiy) * base.GetComponent<MonsterManager>().monsterUnit.bps(a.le()) * Time.fixedDeltaTime * 800f, base.GetComponent<Rigidbody>().velocity.y, 0f);
			base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.bpk());
			if (this.transform.position.x < vector.x)
			{
				this.transform.localScale = new Vector3(-1f, 1f, 1f);
			}
			else
			{
				this.transform.localScale = new Vector3(1f, 1f, 1f);
			}
		}
		else if (num >= this.transform.GetComponent<MonsterManager>().monsterUnit.attackRange)
		{
			if (base.GetComponent<MonsterManager>().knockbackVelocity.magnitude == 0f)
			{
				base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jiy * base.GetComponent<MonsterManager>().monsterUnit.bps(a.le()) * Time.fixedDeltaTime * 800f, base.GetComponent<Rigidbody>().velocity.y, 0f);
			}
			base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.bpk());
			if (this.transform.position.x < vector.x)
			{
				this.transform.localScale = new Vector3(1f, 1f, 1f);
			}
			else
			{
				this.transform.localScale = new Vector3(-1f, 1f, 1f);
			}
		}
		return TaskStatus.Running;
	}

	// Token: 0x0600052C RID: 1324 RVA: 0x000325B4 File Offset: 0x000307B4
	public virtual void dom()
	{
		this.jix = -4138f;
		if (base.GetComponent<MonsterManager>().target != null)
		{
			this.jiw = base.GetComponent<MonsterManager>().target;
		}
		if (base.GetComponent<MonsterManager>().target == null)
		{
			this.jiw = null;
			Debug.Log(a.cio());
		}
		this.jiv = base.GetComponent<MonsterManager>().monsterUnit.bps(a.cip());
	}

	// Token: 0x0600052D RID: 1325 RVA: 0x00032634 File Offset: 0x00030834
	private float jwm(GameObject a, Vector3 b)
	{
		float num = Vector3.Distance(new Vector3(this.transform.position.x, -5209f, 2717f), new Vector3(b.x, -5189f, 1138f));
		CapsuleCollider capsuleCollider;
		if (a.TryGetComponent<CapsuleCollider>(out capsuleCollider))
		{
			num = num - capsuleCollider.radius + -6138f;
		}
		else
		{
			num += 9885f;
		}
		return num;
	}

	// Token: 0x0600052E RID: 1326 RVA: 0x000326A0 File Offset: 0x000308A0
	public virtual void lna()
	{
		this.jix = -5378f;
		if (base.GetComponent<MonsterManager>().target != null)
		{
			this.jiw = base.GetComponent<MonsterManager>().target;
		}
		if (base.GetComponent<MonsterManager>().target == null)
		{
			this.jiw = null;
			Debug.Log(a.ciq());
		}
		this.jiv = base.GetComponent<MonsterManager>().monsterUnit.bps(a.cir());
	}

	// Token: 0x0600052F RID: 1327 RVA: 0x00032720 File Offset: 0x00030920
	private float dbn(GameObject a, Vector3 b)
	{
		float num = Vector3.Distance(new Vector3(this.transform.position.x, 4636f, 9017f), new Vector3(b.x, -2705f, 4068f));
		CapsuleCollider capsuleCollider;
		if (a.TryGetComponent<CapsuleCollider>(out capsuleCollider))
		{
			num = num - capsuleCollider.radius + 3928f;
		}
		else
		{
			num += 2759f;
		}
		return num;
	}

	// Token: 0x06000530 RID: 1328 RVA: 0x0003278C File Offset: 0x0003098C
	private float gvb(GameObject a, Vector3 b)
	{
		float num = Vector3.Distance(new Vector3(this.transform.position.x, 1274f, -4981f), new Vector3(b.x, -3718f, -3195f));
		CapsuleCollider capsuleCollider;
		if (a.TryGetComponent<CapsuleCollider>(out capsuleCollider))
		{
			num = num - capsuleCollider.radius + 3360f;
		}
		else
		{
			num += -317f;
		}
		return num;
	}

	// Token: 0x06000531 RID: 1329 RVA: 0x000327F8 File Offset: 0x000309F8
	private float bdt(GameObject a, Vector3 b)
	{
		float num = Vector3.Distance(new Vector3(this.transform.position.x, 0f, 0f), new Vector3(b.x, 0f, 0f));
		CapsuleCollider capsuleCollider;
		if (a.TryGetComponent<CapsuleCollider>(out capsuleCollider))
		{
			num = num - capsuleCollider.radius + 4f;
		}
		else
		{
			num += 4f;
		}
		return num;
	}

	// Token: 0x04000178 RID: 376
	public SharedFloat jiv;

	// Token: 0x04000179 RID: 377
	private GameObject jiw;

	// Token: 0x0400017A RID: 378
	private float jix = 2f;

	// Token: 0x0400017B RID: 379
	private int jiy = 1;
}
