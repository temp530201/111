using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000054 RID: 84
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTMonsterMagicAttack : BehaviorDesigner.Runtime.Tasks.Action
{
	// Token: 0x06000519 RID: 1305 RVA: 0x00030A2C File Offset: 0x0002EC2C
	private float bds(GameObject a, Vector3 b)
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

	// Token: 0x0600051A RID: 1306 RVA: 0x00030A98 File Offset: 0x0002EC98
	public virtual TaskStatus mxo()
	{
		if (base.GetComponent<MonsterManager>().monsterUnit.isDead)
		{
			return TaskStatus.Running;
		}
		if (this.jis == null)
		{
			base.GetComponent<MonsterManager>().target = null;
			return TaskStatus.Failure;
		}
		if (this.jis != base.GetComponent<MonsterManager>().target)
		{
			this.jis = base.GetComponent<MonsterManager>().target;
			return TaskStatus.Running;
		}
		HeroManager heroManager;
		if (this.jis.TryGetComponent<HeroManager>(out heroManager))
		{
			if (!heroManager.heroUnit.isCrystal)
			{
				if (this.jis == null || heroManager.nqi == null || heroManager.heroUnit.isInHouse || heroManager.fsm.currentState == heroManager.fsm.states[m.build] || heroManager.heroUnit.isDead || heroManager.isGrab || heroManager.heroUnit.isInAltar || heroManager.heroUnit.isWaitToRegister || heroManager.heroUnit.isChild)
				{
					base.GetComponent<MonsterManager>().target = null;
					return TaskStatus.Failure;
				}
			}
			else if (this.jis == null || heroManager.heroUnit.hp <= 8255f)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
		}
		else if (this.jis.GetComponent<MonsterManager>() != null)
		{
			MonsterManager component = this.jis.GetComponent<MonsterManager>();
			if (component.fsm.currentState == component.fsm.states[bn.grab] || component.monsterUnit.isDead)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
			Debug.Log(a.cia() + base.GetComponent<MonsterManager>().monsterUnit.isCharm.ToString() + a.cib() + component.monsterUnit.isCharm.ToString());
			if (!base.GetComponent<MonsterManager>().monsterUnit.isCharm && !component.monsterUnit.isCharm)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
		}
		else if (this.jis.GetComponent<MinionManager>() != null)
		{
			MinionManager component2 = this.jis.GetComponent<MinionManager>();
			if (component2.currentState == cm.Dead || component2.currentState == cm.Born || component2.minionUnit.hp <= 7310f)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
		}
		Vector3 vector = new Vector3(this.jis.transform.position.x, this.jis.transform.position.y, this.transform.position.z);
		if (this.jis.transform.position.x > this.transform.position.x)
		{
			this.transform.localScale = new Vector3(6005f, 5702f, -1339f);
		}
		else
		{
			this.transform.localScale = new Vector3(1517f, 2551f, 5386f);
		}
		float num = this.bds(this.jis, vector);
		if (this.transform.GetComponent<MonsterManager>().attackType == cb.point_magic && num < this.transform.GetComponent<MonsterManager>().monsterUnit.nearAttackRange)
		{
			Debug.Log(num);
			return TaskStatus.Success;
		}
		if (num > this.transform.GetComponent<MonsterManager>().monsterUnit.attackRange)
		{
			return TaskStatus.Running;
		}
		if (this.transform.GetComponent<MonsterManager>().attackType == cb.point_magic)
		{
			base.GetComponent<MonsterManager>().der();
			return TaskStatus.Success;
		}
		Debug.LogError(a.cic());
		return TaskStatus.Success;
	}

	// Token: 0x0600051B RID: 1307 RVA: 0x00030E34 File Offset: 0x0002F034
	public virtual void lxu()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			this.jis = base.GetComponent<MonsterManager>().target;
		}
		base.GetComponent<MonsterManager>().target == null;
		this.jir = base.GetComponent<MonsterManager>().monsterUnit.bps(a.cid());
	}

	// Token: 0x0600051C RID: 1308 RVA: 0x00030E98 File Offset: 0x0002F098
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnStart()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			this.jis = base.GetComponent<MonsterManager>().target;
		}
		base.GetComponent<MonsterManager>().target == null;
		this.jir = base.GetComponent<MonsterManager>().monsterUnit.bps(a.lf());
	}

	// Token: 0x0600051D RID: 1309 RVA: 0x00030EFC File Offset: 0x0002F0FC
	private float htn(GameObject a, Vector3 b)
	{
		float num = Vector3.Distance(new Vector3(this.transform.position.x, 1061f, 1322f), new Vector3(b.x, -7207f, 4845f));
		CapsuleCollider capsuleCollider;
		if (a.TryGetComponent<CapsuleCollider>(out capsuleCollider))
		{
			num = num - capsuleCollider.radius + -345f;
		}
		else
		{
			num += 1186f;
		}
		return num;
	}

	// Token: 0x0600051E RID: 1310 RVA: 0x00030F68 File Offset: 0x0002F168
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		if (base.GetComponent<MonsterManager>().monsterUnit.isDead)
		{
			return TaskStatus.Running;
		}
		if (this.jis == null)
		{
			base.GetComponent<MonsterManager>().target = null;
			return TaskStatus.Failure;
		}
		if (this.jis != base.GetComponent<MonsterManager>().target)
		{
			this.jis = base.GetComponent<MonsterManager>().target;
			return TaskStatus.Running;
		}
		HeroManager heroManager;
		if (this.jis.TryGetComponent<HeroManager>(out heroManager))
		{
			if (!heroManager.heroUnit.isCrystal)
			{
				if (this.jis == null || heroManager.nqi == null || heroManager.heroUnit.isInHouse || heroManager.fsm.currentState == heroManager.fsm.states[m.build] || heroManager.heroUnit.isDead || heroManager.isGrab || heroManager.heroUnit.isInAltar || heroManager.heroUnit.isWaitToRegister || heroManager.heroUnit.isChild)
				{
					base.GetComponent<MonsterManager>().target = null;
					return TaskStatus.Failure;
				}
			}
			else if (this.jis == null || heroManager.heroUnit.hp <= 0f)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
		}
		else if (this.jis.GetComponent<MonsterManager>() != null)
		{
			MonsterManager component = this.jis.GetComponent<MonsterManager>();
			if (component.fsm.currentState == component.fsm.states[bn.grab] || component.monsterUnit.isDead)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
			Debug.Log(a.cie() + base.GetComponent<MonsterManager>().monsterUnit.isCharm.ToString() + a.cif() + component.monsterUnit.isCharm.ToString());
			if (!base.GetComponent<MonsterManager>().monsterUnit.isCharm && !component.monsterUnit.isCharm)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
		}
		else if (this.jis.GetComponent<MinionManager>() != null)
		{
			MinionManager component2 = this.jis.GetComponent<MinionManager>();
			if (component2.currentState == cm.Dead || component2.currentState == cm.Born || component2.minionUnit.hp <= 0f)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
		}
		Vector3 vector = new Vector3(this.jis.transform.position.x, this.jis.transform.position.y, this.transform.position.z);
		if (this.jis.transform.position.x > this.transform.position.x)
		{
			this.transform.localScale = new Vector3(1f, 1f, 1f);
		}
		else
		{
			this.transform.localScale = new Vector3(-1f, 1f, 1f);
		}
		float num = this.bds(this.jis, vector);
		if (this.transform.GetComponent<MonsterManager>().attackType == cb.point_magic && num < this.transform.GetComponent<MonsterManager>().monsterUnit.nearAttackRange)
		{
			Debug.Log(num);
			return TaskStatus.Success;
		}
		if (num > this.transform.GetComponent<MonsterManager>().monsterUnit.attackRange)
		{
			return TaskStatus.Running;
		}
		if (this.transform.GetComponent<MonsterManager>().attackType == cb.point_magic)
		{
			base.GetComponent<MonsterManager>().der();
			return TaskStatus.Success;
		}
		Debug.LogError(a.cig());
		return TaskStatus.Success;
	}

	// Token: 0x0600051F RID: 1311 RVA: 0x00031304 File Offset: 0x0002F504
	public virtual void lvr()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			this.jis = base.GetComponent<MonsterManager>().target;
		}
		base.GetComponent<MonsterManager>().target == null;
		this.jir = base.GetComponent<MonsterManager>().monsterUnit.bps(a.cih());
	}

	// Token: 0x06000520 RID: 1312 RVA: 0x00031368 File Offset: 0x0002F568
	private float kfq(GameObject a, Vector3 b)
	{
		float num = Vector3.Distance(new Vector3(this.transform.position.x, -9709f, 1601f), new Vector3(b.x, -5090f, 4434f));
		CapsuleCollider capsuleCollider;
		if (a.TryGetComponent<CapsuleCollider>(out capsuleCollider))
		{
			num = num - capsuleCollider.radius + 5398f;
		}
		else
		{
			num += 9607f;
		}
		return num;
	}

	// Token: 0x06000521 RID: 1313 RVA: 0x000313D4 File Offset: 0x0002F5D4
	public virtual TaskStatus eni()
	{
		if (base.GetComponent<MonsterManager>().monsterUnit.isDead)
		{
			return TaskStatus.Running;
		}
		if (this.jis == null)
		{
			base.GetComponent<MonsterManager>().target = null;
			return TaskStatus.Failure;
		}
		if (this.jis != base.GetComponent<MonsterManager>().target)
		{
			this.jis = base.GetComponent<MonsterManager>().target;
			return TaskStatus.Running;
		}
		HeroManager heroManager;
		if (this.jis.TryGetComponent<HeroManager>(out heroManager))
		{
			if (!heroManager.heroUnit.isCrystal)
			{
				if (this.jis == null || heroManager.nqi == null || heroManager.heroUnit.isInHouse || heroManager.fsm.currentState == heroManager.fsm.states[m.build] || heroManager.heroUnit.isDead || heroManager.isGrab || heroManager.heroUnit.isInAltar || heroManager.heroUnit.isWaitToRegister || heroManager.heroUnit.isChild)
				{
					base.GetComponent<MonsterManager>().target = null;
					return TaskStatus.Failure;
				}
			}
			else if (this.jis == null || heroManager.heroUnit.hp <= -2623f)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
		}
		else if (this.jis.GetComponent<MonsterManager>() != null)
		{
			MonsterManager component = this.jis.GetComponent<MonsterManager>();
			if (component.fsm.currentState == component.fsm.states[bn.grab] || component.monsterUnit.isDead)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
			Debug.Log(a.cii() + base.GetComponent<MonsterManager>().monsterUnit.isCharm.ToString() + a.cij() + component.monsterUnit.isCharm.ToString());
			if (!base.GetComponent<MonsterManager>().monsterUnit.isCharm && !component.monsterUnit.isCharm)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
		}
		else if (this.jis.GetComponent<MinionManager>() != null)
		{
			MinionManager component2 = this.jis.GetComponent<MinionManager>();
			if (component2.currentState == cm.Dead || component2.currentState == cm.Born || component2.minionUnit.hp <= -3985f)
			{
				base.GetComponent<MonsterManager>().target = null;
				return TaskStatus.Failure;
			}
		}
		Vector3 vector = new Vector3(this.jis.transform.position.x, this.jis.transform.position.y, this.transform.position.z);
		if (this.jis.transform.position.x > this.transform.position.x)
		{
			this.transform.localScale = new Vector3(8619f, -8365f, 5858f);
		}
		else
		{
			this.transform.localScale = new Vector3(-1441f, -9815f, 7773f);
		}
		float num = this.bds(this.jis, vector);
		if (this.transform.GetComponent<MonsterManager>().attackType == cb.point_magic && num < this.transform.GetComponent<MonsterManager>().monsterUnit.nearAttackRange)
		{
			Debug.Log(num);
			return TaskStatus.Success;
		}
		if (num > this.transform.GetComponent<MonsterManager>().monsterUnit.attackRange)
		{
			return TaskStatus.Running;
		}
		if (this.transform.GetComponent<MonsterManager>().attackType == cb.point_magic)
		{
			base.GetComponent<MonsterManager>().der();
			return TaskStatus.Success;
		}
		Debug.LogError(a.cik());
		return TaskStatus.Success;
	}

	// Token: 0x06000522 RID: 1314 RVA: 0x00031770 File Offset: 0x0002F970
	private float ocu(GameObject a, Vector3 b)
	{
		float num = Vector3.Distance(new Vector3(this.transform.position.x, -6903f, -209f), new Vector3(b.x, 1809f, -3503f));
		CapsuleCollider capsuleCollider;
		if (a.TryGetComponent<CapsuleCollider>(out capsuleCollider))
		{
			num = num - capsuleCollider.radius + 3316f;
		}
		else
		{
			num += 2555f;
		}
		return num;
	}

	// Token: 0x06000523 RID: 1315 RVA: 0x000317DC File Offset: 0x0002F9DC
	private float fdu(GameObject a, Vector3 b)
	{
		float num = Vector3.Distance(new Vector3(this.transform.position.x, -6236f, 4928f), new Vector3(b.x, -8699f, -7765f));
		CapsuleCollider capsuleCollider;
		if (a.TryGetComponent<CapsuleCollider>(out capsuleCollider))
		{
			num = num - capsuleCollider.radius + -7945f;
		}
		else
		{
			num += 7712f;
		}
		return num;
	}

	// Token: 0x04000174 RID: 372
	public SharedFloat jir;

	// Token: 0x04000175 RID: 373
	private GameObject jis;
}
