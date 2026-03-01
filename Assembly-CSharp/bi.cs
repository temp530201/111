using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200007C RID: 124
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class bi : bm
{
	// Token: 0x060007A0 RID: 1952 RVA: 0x0005B900 File Offset: 0x00059B00
	public bi(FSM a)
	{
		this.jqq = a;
		this.jqr = a.heroManager;
		this.jqp = a.brain;
	}

	// Token: 0x060007A1 RID: 1953 RVA: 0x0005B934 File Offset: 0x00059B34
	public void bgi()
	{
		if (this.jqv)
		{
			if (this.bhv())
			{
				this.jqq.bga(m.fight);
			}
			return;
		}
		if (this.bhu())
		{
			this.jqv = true;
			this.jqu = Time.time;
			return;
		}
		this.jqr.target = null;
		this.jqq.bga(m.patrol);
	}

	// Token: 0x060007A2 RID: 1954 RVA: 0x0005B994 File Offset: 0x00059B94
	private bool bhv()
	{
		if (this.jqr.target == null)
		{
			this.jqq.bga(m.patrol);
			return false;
		}
		MonsterManager monsterManager;
		if (this.jqs.TryGetComponent<MonsterManager>(out monsterManager))
		{
			if (monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab])
			{
				this.jqr.target = null;
				this.jqq.bga(m.patrol);
				return false;
			}
			if (monsterManager.monsterUnit.isDead)
			{
				this.jqr.target = null;
				this.jqq.bga(m.patrol);
				return false;
			}
		}
		HeroManager heroManager;
		if (this.jqs.TryGetComponent<HeroManager>(out heroManager))
		{
			if (heroManager.heroUnit.isInHouse)
			{
				this.jqr.target = null;
				this.jqq.bga(m.patrol);
				return false;
			}
			if (this.jqr.attackType == cb.heal && heroManager.heroUnit.hp >= heroManager.heroUnit.bps(a.bae()))
			{
				this.jqr.target = null;
				this.jqq.bga(m.patrol);
				return false;
			}
			if (this.jqr.attackType == cb.shield && heroManager.heroUnit.isDead)
			{
				this.jqr.target = null;
				this.jqq.bga(m.patrol);
				return false;
			}
		}
		return this.jqu + this.jqt < Time.time;
	}

	// Token: 0x060007A3 RID: 1955 RVA: 0x0005BAFC File Offset: 0x00059CFC
	public void jzp()
	{
		if (this.jqv)
		{
			if (this.bhv())
			{
				this.jqq.bga(m.fight);
			}
			return;
		}
		if (this.bhu())
		{
			this.jqv = true;
			this.jqu = Time.time;
			return;
		}
		this.jqr.target = null;
		this.jqq.bga(m.patrol);
	}

	// Token: 0x060007A4 RID: 1956 RVA: 0x0005BB5C File Offset: 0x00059D5C
	public void evs()
	{
		if (this.jqv)
		{
			if (this.bhv())
			{
				this.jqq.bga(m.fight);
			}
			return;
		}
		if (this.bhu())
		{
			this.jqv = true;
			this.jqu = Time.time;
			return;
		}
		this.jqr.target = null;
		this.jqq.bga(m.patrol);
	}

	// Token: 0x060007A5 RID: 1957 RVA: 0x0005BBBC File Offset: 0x00059DBC
	private bool hnq()
	{
		if (this.jqr.target == null)
		{
			this.jqq.bga(m.patrol);
			return false;
		}
		MonsterManager monsterManager;
		if (this.jqs.TryGetComponent<MonsterManager>(out monsterManager))
		{
			if (monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab])
			{
				this.jqr.target = null;
				this.jqq.bga(m.patrol);
				return false;
			}
			if (monsterManager.monsterUnit.isDead)
			{
				this.jqr.target = null;
				this.jqq.bga(m.patrol);
				return false;
			}
		}
		HeroManager heroManager;
		if (this.jqs.TryGetComponent<HeroManager>(out heroManager))
		{
			if (heroManager.heroUnit.isInHouse)
			{
				this.jqr.target = null;
				this.jqq.bga(m.patrol);
				return false;
			}
			if (this.jqr.attackType == cb.heal && heroManager.heroUnit.hp >= heroManager.heroUnit.bps(a.edm()))
			{
				this.jqr.target = null;
				this.jqq.bga(m.patrol);
				return false;
			}
			if (this.jqr.attackType == cb.shield && heroManager.heroUnit.isDead)
			{
				this.jqr.target = null;
				this.jqq.bga(m.patrol);
				return false;
			}
		}
		return this.jqu + this.jqt < Time.time;
	}

	// Token: 0x060007A6 RID: 1958 RVA: 0x0005BD24 File Offset: 0x00059F24
	public void bao()
	{
		this.jqp.isWorking = true;
		if (this.jqr.target != null)
		{
			this.jqs = this.jqr.target;
		}
		if (this.jqs == null)
		{
			Debug.Log(a.edn());
			this.jqq.bga(m.patrol);
			return;
		}
		this.jqv = false;
	}

	// Token: 0x060007A7 RID: 1959 RVA: 0x0005BD90 File Offset: 0x00059F90
	public void idi()
	{
		if (this.jqv)
		{
			if (this.bhv())
			{
				this.jqq.bga(m.fight);
			}
			return;
		}
		if (this.bhu())
		{
			this.jqv = true;
			this.jqu = Time.time;
			return;
		}
		this.jqr.target = null;
		this.jqq.bga(m.patrol);
	}

	// Token: 0x060007A8 RID: 1960 RVA: 0x0005BDF0 File Offset: 0x00059FF0
	private bool jiu()
	{
		if (this.jqr.target == null)
		{
			this.jqq.bga(m.patrol);
			return false;
		}
		MonsterManager monsterManager;
		if (this.jqs.TryGetComponent<MonsterManager>(out monsterManager))
		{
			if (monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab])
			{
				this.jqr.target = null;
				this.jqq.bga(m.patrol);
				return false;
			}
			if (monsterManager.monsterUnit.isDead)
			{
				this.jqr.target = null;
				this.jqq.bga(m.patrol);
				return false;
			}
		}
		HeroManager heroManager;
		if (this.jqs.TryGetComponent<HeroManager>(out heroManager))
		{
			if (heroManager.heroUnit.isInHouse)
			{
				this.jqr.target = null;
				this.jqq.bga(m.patrol);
				return false;
			}
			if (this.jqr.attackType == cb.heal && heroManager.heroUnit.hp >= heroManager.heroUnit.bps(a.edo()))
			{
				this.jqr.target = null;
				this.jqq.bga(m.patrol);
				return false;
			}
			if (this.jqr.attackType == cb.shield && heroManager.heroUnit.isDead)
			{
				this.jqr.target = null;
				this.jqq.bga(m.patrol);
				return false;
			}
		}
		return this.jqu + this.jqt < Time.time;
	}

	// Token: 0x060007A9 RID: 1961 RVA: 0x0005BF58 File Offset: 0x0005A158
	private bool jdw()
	{
		if (this.jqr.target == null)
		{
			this.jqq.bga(m.patrol);
			return false;
		}
		MonsterManager monsterManager;
		if (this.jqs.TryGetComponent<MonsterManager>(out monsterManager))
		{
			if (monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab])
			{
				this.jqr.target = null;
				this.jqq.bga(m.patrol);
				return false;
			}
			if (monsterManager.monsterUnit.isDead)
			{
				this.jqr.target = null;
				this.jqq.bga(m.patrol);
				return false;
			}
		}
		HeroManager heroManager;
		if (this.jqs.TryGetComponent<HeroManager>(out heroManager))
		{
			if (heroManager.heroUnit.isInHouse)
			{
				this.jqr.target = null;
				this.jqq.bga(m.patrol);
				return false;
			}
			if (this.jqr.attackType == cb.heal && heroManager.heroUnit.hp >= heroManager.heroUnit.bps(a.edp()))
			{
				this.jqr.target = null;
				this.jqq.bga(m.patrol);
				return false;
			}
			if (this.jqr.attackType == cb.shield && heroManager.heroUnit.isDead)
			{
				this.jqr.target = null;
				this.jqq.bga(m.patrol);
				return false;
			}
		}
		return this.jqu + this.jqt < Time.time;
	}

	// Token: 0x060007AA RID: 1962 RVA: 0x0005C0C0 File Offset: 0x0005A2C0
	public void jif()
	{
		if (this.jqv)
		{
			if (this.bhv())
			{
				this.jqq.bga(m.fight);
			}
			return;
		}
		if (this.bhu())
		{
			this.jqv = true;
			this.jqu = Time.time;
			return;
		}
		this.jqr.target = null;
		this.jqq.bga(m.patrol);
	}

	// Token: 0x060007AB RID: 1963 RVA: 0x0005C120 File Offset: 0x0005A320
	private bool jvw()
	{
		if (this.jqr.target == null)
		{
			this.jqq.bga(m.patrol);
			return false;
		}
		MonsterManager monsterManager;
		if (this.jqs.TryGetComponent<MonsterManager>(out monsterManager))
		{
			if (monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab])
			{
				this.jqr.target = null;
				this.jqq.bga(m.patrol);
				return false;
			}
			if (monsterManager.monsterUnit.isDead)
			{
				this.jqr.target = null;
				this.jqq.bga(m.patrol);
				return false;
			}
		}
		HeroManager heroManager;
		if (this.jqs.TryGetComponent<HeroManager>(out heroManager))
		{
			if (heroManager.heroUnit.isInHouse)
			{
				this.jqr.target = null;
				this.jqq.bga(m.patrol);
				return false;
			}
			if (this.jqr.attackType == cb.heal && heroManager.heroUnit.hp >= heroManager.heroUnit.bps(a.edq()))
			{
				this.jqr.target = null;
				this.jqq.bga(m.patrol);
				return false;
			}
			if (this.jqr.attackType == cb.shield && heroManager.heroUnit.isDead)
			{
				this.jqr.target = null;
				this.jqq.bga(m.patrol);
				return false;
			}
		}
		return this.jqu + this.jqt < Time.time;
	}

	// Token: 0x060007AC RID: 1964 RVA: 0x0005C286 File Offset: 0x0005A486
	public void bgs()
	{
		this.jqp.isWorking = false;
		this.jqv = false;
	}

	// Token: 0x060007AD RID: 1965 RVA: 0x0005C29C File Offset: 0x0005A49C
	public void bgb()
	{
		this.jqp.isWorking = true;
		if (this.jqr.target != null)
		{
			this.jqs = this.jqr.target;
		}
		if (this.jqs == null)
		{
			Debug.Log(a.bvx());
			this.jqq.bga(m.patrol);
			return;
		}
		this.jqv = false;
	}

	// Token: 0x060007AE RID: 1966 RVA: 0x0005C286 File Offset: 0x0005A486
	public void kcn()
	{
		this.jqp.isWorking = false;
		this.jqv = false;
	}

	// Token: 0x060007AF RID: 1967 RVA: 0x0005C308 File Offset: 0x0005A508
	private bool bhu()
	{
		if (this.jqs == null)
		{
			Debug.Log(a.bwb());
			return false;
		}
		MonsterManager monsterManager;
		if (this.jqs.TryGetComponent<MonsterManager>(out monsterManager))
		{
			if (monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab])
			{
				Debug.Log(a.bwc() + this.jqs.name + a.bwd());
				return false;
			}
			if (monsterManager.monsterUnit.isDead)
			{
				Debug.LogWarning(a.bwc() + this.jqs.name + a.bxu());
				return false;
			}
		}
		HeroManager heroManager;
		if (this.jqs.TryGetComponent<HeroManager>(out heroManager))
		{
			if (heroManager.heroUnit.isInHouse)
			{
				Debug.Log(a.bwc() + this.jqs.name + a.bwe());
				return false;
			}
			if (this.jqr.attackType == cb.heal && heroManager.heroUnit.hp >= heroManager.heroUnit.bps(a.bae()))
			{
				Debug.Log(string.Format(a.bwf(), this.jqs.name, heroManager.heroUnit.hp, heroManager.heroUnit.bps(a.bae())));
				return false;
			}
			if (this.jqr.attackType == cb.shield && heroManager.heroUnit.isDead)
			{
				Debug.Log(a.bwc() + this.jqs.name + a.bxu());
				return false;
			}
		}
		if (this.jqs.transform.position.x > this.jqr.transform.position.x)
		{
			this.jqr.bmx(true);
		}
		else
		{
			this.jqr.bmx(false);
		}
		this.jqr.AnimatorHelp.dsq(a.ccn());
		return true;
	}

	// Token: 0x04000286 RID: 646
	private Brain jqp;

	// Token: 0x04000287 RID: 647
	private FSM jqq;

	// Token: 0x04000288 RID: 648
	private HeroManager jqr;

	// Token: 0x04000289 RID: 649
	private GameObject jqs;

	// Token: 0x0400028A RID: 650
	private float jqt = 1f;

	// Token: 0x0400028B RID: 651
	private float jqu;

	// Token: 0x0400028C RID: 652
	private bool jqv;
}
