using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000071 RID: 113
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class q : bm
{
	// Token: 0x060006EA RID: 1770 RVA: 0x0004F2FC File Offset: 0x0004D4FC
	private void ibj()
	{
		bool flag = false;
		switch (this.jng.attackType)
		{
		case cb.melee:
			flag = this.bgv();
			break;
		case cb.range:
		case cb.point_range:
			flag = this.bgw();
			break;
		case cb.heal:
			flag = this.bha();
			break;
		case cb.point_magic:
			flag = this.bgx();
			break;
		case cb.Summon:
			flag = this.bgy();
			break;
		case cb.shield:
			flag = this.bgz();
			break;
		}
		if (!flag)
		{
			this.jnf.bga(m.patrol);
			return;
		}
		this.jni = q.p.Wait;
		this.jnm = Time.time;
		if (this.jng.heroUnit.bps(a.dui()) == -5228f)
		{
			this.jnn = -8634f;
			return;
		}
		this.jnn = -1260f / this.jng.heroUnit.bps(a.duj());
	}

	// Token: 0x060006EB RID: 1771 RVA: 0x0004F3DC File Offset: 0x0004D5DC
	public void bgb()
	{
		this.jne.isWorking = true;
		this.jng.GetComponent<CapsuleCollider>().excludeLayers = 256;
		this.jnh = this.jng.target;
		this.jni = q.p.MoveTo;
		this.jnj = 3f;
		this.jnk = 0f;
		this.jnl = false;
		this.jnp = 0f;
		this.jnr = true;
		if (this.jng.attackType == cb.heal || this.jng.attackType == cb.shield)
		{
			this.jng.GetComponent<CapsuleCollider>().excludeLayers = 256;
		}
	}

	// Token: 0x060006EC RID: 1772 RVA: 0x0004F48C File Offset: 0x0004D68C
	private bool bha()
	{
		if (this.jnh == null)
		{
			Debug.Log(a.bwb());
			return false;
		}
		if (!this.bhd())
		{
			return false;
		}
		Vector3 vector = new Vector3(this.jnh.transform.position.x, this.jnh.transform.position.y, this.jng.transform.position.z);
		this.bhf(vector);
		if (Vector3.Distance(new Vector3(this.jng.transform.position.x, 0f, 0f), new Vector3(vector.x, 0f, 0f)) - this.jnh.GetComponent<CapsuleCollider>().radius + 4f >= this.jng.heroUnit.nqo)
		{
			return false;
		}
		if (this.jng.attackType == cb.heal)
		{
			this.jng.bln();
			return true;
		}
		Debug.LogError(a.bwg());
		return false;
	}

	// Token: 0x060006ED RID: 1773 RVA: 0x0004F59C File Offset: 0x0004D79C
	private bool lel()
	{
		MonsterManager monsterManager;
		if (this.jnh.TryGetComponent<MonsterManager>(out monsterManager))
		{
			if (monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab])
			{
				return false;
			}
			if (monsterManager.monsterUnit.isDead)
			{
				return false;
			}
		}
		HeroManager heroManager;
		if (this.jnh.TryGetComponent<HeroManager>(out heroManager))
		{
			if (heroManager.heroUnit.isInHouse)
			{
				return false;
			}
			if (heroManager.heroUnit.isDead)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x060006EE RID: 1774 RVA: 0x0004F618 File Offset: 0x0004D818
	private void hvz()
	{
		if (this.jng.target == null)
		{
			this.jnf.bga(m.patrol);
			return;
		}
		HeroManager heroManager;
		if (this.jnh.TryGetComponent<HeroManager>(out heroManager))
		{
			if (heroManager.heroUnit.isInHouse)
			{
				this.jnf.bga(m.patrol);
				return;
			}
			if (this.jng.attackType == cb.heal && heroManager.heroUnit.hp >= heroManager.heroUnit.bps(a.duk()))
			{
				this.jnf.bga(m.patrol);
				return;
			}
			if (this.jng.attackType == cb.shield && heroManager.heroUnit.isDead)
			{
				Debug.Log(a.dul() + this.jnh.name + a.dum());
				this.jnf.bga(m.patrol);
				return;
			}
		}
		if (this.jnm + this.jnn < Time.time)
		{
			this.jni = q.p.MoveTo;
			this.jnj = -6061f;
			this.jnk = -196f;
			this.jnl = false;
		}
	}

	// Token: 0x060006EF RID: 1775 RVA: 0x0004F728 File Offset: 0x0004D928
	private void gay()
	{
		if (this.jng.target == null)
		{
			this.jnf.bga(m.patrol);
			return;
		}
		HeroManager heroManager;
		if (this.jnh.TryGetComponent<HeroManager>(out heroManager))
		{
			if (heroManager.heroUnit.isInHouse)
			{
				this.jnf.bga(m.patrol);
				return;
			}
			if (this.jng.attackType == cb.heal && heroManager.heroUnit.hp >= heroManager.heroUnit.bps(a.dun()))
			{
				this.jnf.bga(m.patrol);
				return;
			}
			if (this.jng.attackType == cb.shield && heroManager.heroUnit.isDead)
			{
				Debug.Log(a.duo() + this.jnh.name + a.dup());
				this.jnf.bga(m.patrol);
				return;
			}
		}
		if (this.jnm + this.jnn < Time.time)
		{
			this.jni = q.p.MoveTo;
			this.jnj = -9035f;
			this.jnk = 4924f;
			this.jnl = false;
		}
	}

	// Token: 0x060006F0 RID: 1776 RVA: 0x0004F838 File Offset: 0x0004DA38
	public q(FSM a)
	{
		this.jnf = a;
		this.jng = a.heroManager;
		this.jne = a.brain;
	}

	// Token: 0x060006F1 RID: 1777 RVA: 0x0004F878 File Offset: 0x0004DA78
	private bool osz()
	{
		if (this.jnh == null)
		{
			Debug.Log(a.duq());
			return false;
		}
		if (!this.jnr)
		{
			this.jng.target = null;
			if (this.jnf.currentState != this.jnf.states[m.patrol])
			{
				this.jnf.bga(m.patrol);
			}
			return false;
		}
		if (!this.bhc())
		{
			return false;
		}
		Vector3 vector = new Vector3(this.jnh.transform.position.x, this.jnh.transform.position.y, this.jng.transform.position.z);
		this.bhf(vector);
		if (Vector3.Distance(new Vector3(this.jng.transform.position.x, -4251f, -2993f), new Vector3(vector.x, 5746f, -1011f)) - this.jnh.GetComponent<CapsuleCollider>().radius + 1737f >= this.jng.heroUnit.nqo)
		{
			return false;
		}
		if (this.jng.attackType == cb.shield)
		{
			this.jng.blo();
			return true;
		}
		Debug.LogError(a.dur());
		return false;
	}

	// Token: 0x060006F2 RID: 1778 RVA: 0x0004F9C8 File Offset: 0x0004DBC8
	private void bhe()
	{
		if (this.jng.target == null)
		{
			this.jnf.bga(m.patrol);
			return;
		}
		HeroManager heroManager;
		if (this.jnh.TryGetComponent<HeroManager>(out heroManager))
		{
			if (heroManager.heroUnit.isInHouse)
			{
				this.jnf.bga(m.patrol);
				return;
			}
			if (this.jng.attackType == cb.heal && heroManager.heroUnit.hp >= heroManager.heroUnit.bps(a.bae()))
			{
				this.jnf.bga(m.patrol);
				return;
			}
			if (this.jng.attackType == cb.shield && heroManager.heroUnit.isDead)
			{
				Debug.Log(a.crt() + this.jnh.name + a.bxu());
				this.jnf.bga(m.patrol);
				return;
			}
		}
		if (this.jnm + this.jnn < Time.time)
		{
			this.jni = q.p.MoveTo;
			this.jnj = 3f;
			this.jnk = 0f;
			this.jnl = false;
		}
	}

	// Token: 0x060006F3 RID: 1779 RVA: 0x0004FAD8 File Offset: 0x0004DCD8
	private bool ilz()
	{
		if (this.jnh == null)
		{
			Debug.Log(a.dus());
			return false;
		}
		if (!this.bhb())
		{
			return false;
		}
		Vector3 vector = new Vector3(this.jnh.transform.position.x, this.jnh.transform.position.y, this.jng.transform.position.z);
		this.bhf(vector);
		float num = Vector3.Distance(new Vector3(this.jng.transform.position.x, -1751f, 2613f), new Vector3(vector.x, 5147f, -570f)) - this.jnh.GetComponent<CapsuleCollider>().radius + 4202f;
		if (this.jng.attackType == cb.Summon && num < -5884f)
		{
			Debug.Log(num);
			return true;
		}
		if (num >= this.jng.heroUnit.nqo)
		{
			return false;
		}
		if (this.jng.attackType == cb.Summon)
		{
			if (this.jng.minions.Count < this.jng.GetComponent<HeroAction>().summon_limit + this.jng.heroUnit.bpx())
			{
				this.jng.blm();
			}
			return true;
		}
		Debug.Log(a.dut());
		return true;
	}

	// Token: 0x060006F4 RID: 1780 RVA: 0x0004FC40 File Offset: 0x0004DE40
	private bool bhc()
	{
		MonsterManager monsterManager;
		if (this.jnh.TryGetComponent<MonsterManager>(out monsterManager))
		{
			if (monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab])
			{
				return false;
			}
			if (monsterManager.monsterUnit.isDead)
			{
				return false;
			}
		}
		HeroManager heroManager;
		if (this.jnh.TryGetComponent<HeroManager>(out heroManager))
		{
			if (heroManager.heroUnit.isInHouse)
			{
				return false;
			}
			if (heroManager.heroUnit.isDead)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x060006F5 RID: 1781 RVA: 0x0004FCBC File Offset: 0x0004DEBC
	public void icw()
	{
		if (this.jng.attackType == cb.shield)
		{
			this.jnp += Time.deltaTime;
			if (this.jnp >= 1368f)
			{
				this.jnp = 183f;
				Collider[] array = Physics.OverlapSphere(this.jng.transform.position, this.jng.heroUnit.patrolView);
				bool flag = false;
				foreach (Collider collider in array)
				{
					if (collider.gameObject.CompareTag(a.duu()))
					{
						MonsterManager component = collider.gameObject.GetComponent<MonsterManager>();
						if (component != null && !component.isGrab && !component.monsterUnit.isDead && !component.monsterUnit.isSlave)
						{
							flag = true;
							break;
						}
					}
				}
				this.jnr = flag;
			}
		}
		if (this.jng.target == null)
		{
			this.jnf.bga(m.patrol);
			return;
		}
		switch (this.jni)
		{
		case q.p.MoveTo:
			this.bgt();
			return;
		case q.p.Attack:
			this.bgu();
			return;
		case q.p.Wait:
			this.bhe();
			return;
		default:
			return;
		}
	}

	// Token: 0x060006F6 RID: 1782 RVA: 0x0004FDEC File Offset: 0x0004DFEC
	private bool bgy()
	{
		if (this.jnh == null)
		{
			Debug.Log(a.bwb());
			return false;
		}
		if (!this.bhb())
		{
			return false;
		}
		Vector3 vector = new Vector3(this.jnh.transform.position.x, this.jnh.transform.position.y, this.jng.transform.position.z);
		this.bhf(vector);
		float num = Vector3.Distance(new Vector3(this.jng.transform.position.x, 0f, 0f), new Vector3(vector.x, 0f, 0f)) - this.jnh.GetComponent<CapsuleCollider>().radius + 4f;
		if (this.jng.attackType == cb.Summon && num < 50f)
		{
			Debug.Log(num);
			return true;
		}
		if (num >= this.jng.heroUnit.nqo)
		{
			return false;
		}
		if (this.jng.attackType == cb.Summon)
		{
			if (this.jng.minions.Count < this.jng.GetComponent<HeroAction>().summon_limit + this.jng.heroUnit.bpx())
			{
				this.jng.blm();
			}
			return true;
		}
		Debug.Log(a.bwg());
		return true;
	}

	// Token: 0x060006F7 RID: 1783 RVA: 0x0004FF54 File Offset: 0x0004E154
	private void ckz()
	{
		if (this.jng.target == null)
		{
			this.jnf.bga(m.patrol);
			return;
		}
		HeroManager heroManager;
		if (this.jnh.TryGetComponent<HeroManager>(out heroManager))
		{
			if (heroManager.heroUnit.isInHouse)
			{
				this.jnf.bga(m.patrol);
				return;
			}
			if (this.jng.attackType == cb.heal && heroManager.heroUnit.hp >= heroManager.heroUnit.bps(a.duv()))
			{
				this.jnf.bga(m.patrol);
				return;
			}
			if (this.jng.attackType == cb.shield && heroManager.heroUnit.isDead)
			{
				Debug.Log(a.duw() + this.jnh.name + a.dux());
				this.jnf.bga(m.patrol);
				return;
			}
		}
		if (this.jnm + this.jnn < Time.time)
		{
			this.jni = q.p.MoveTo;
			this.jnj = -1375f;
			this.jnk = -882f;
			this.jnl = false;
		}
	}

	// Token: 0x060006F8 RID: 1784 RVA: 0x00050064 File Offset: 0x0004E264
	private bool bgz()
	{
		if (this.jnh == null)
		{
			Debug.Log(a.bwb());
			return false;
		}
		if (!this.jnr)
		{
			this.jng.target = null;
			if (this.jnf.currentState != this.jnf.states[m.patrol])
			{
				this.jnf.bga(m.patrol);
			}
			return false;
		}
		if (!this.bhc())
		{
			return false;
		}
		Vector3 vector = new Vector3(this.jnh.transform.position.x, this.jnh.transform.position.y, this.jng.transform.position.z);
		this.bhf(vector);
		if (Vector3.Distance(new Vector3(this.jng.transform.position.x, 0f, 0f), new Vector3(vector.x, 0f, 0f)) - this.jnh.GetComponent<CapsuleCollider>().radius + 4f >= this.jng.heroUnit.nqo)
		{
			return false;
		}
		if (this.jng.attackType == cb.shield)
		{
			this.jng.blo();
			return true;
		}
		Debug.LogError(a.bwg());
		return false;
	}

	// Token: 0x060006F9 RID: 1785 RVA: 0x000501B1 File Offset: 0x0004E3B1
	private void bhf(Vector3 a)
	{
		if (this.jng.transform.position.x < a.x)
		{
			this.jng.bmx(true);
			return;
		}
		this.jng.bmx(false);
	}

	// Token: 0x060006FA RID: 1786 RVA: 0x000501EC File Offset: 0x0004E3EC
	private bool dfk()
	{
		MonsterManager monsterManager;
		if (this.jnh.TryGetComponent<MonsterManager>(out monsterManager))
		{
			if (monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab])
			{
				return false;
			}
			if (monsterManager.monsterUnit.isDead)
			{
				return false;
			}
		}
		HeroManager heroManager;
		if (this.jnh.TryGetComponent<HeroManager>(out heroManager))
		{
			if (heroManager.heroUnit.isInHouse)
			{
				return false;
			}
			if (heroManager.heroUnit.isDead)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x060006FB RID: 1787 RVA: 0x00050268 File Offset: 0x0004E468
	private bool iuy()
	{
		if (this.jnh == null)
		{
			Debug.Log(a.duy());
			return false;
		}
		if (!this.bhb())
		{
			return false;
		}
		Vector3 vector = new Vector3(this.jnh.transform.position.x, this.jnh.transform.position.y, this.jng.transform.position.z);
		this.bhf(vector);
		if (Vector3.Distance(new Vector3(this.jng.transform.position.x, 4468f, -1981f), new Vector3(vector.x, -9298f, -2046f)) - this.jnh.GetComponent<CapsuleCollider>().radius + 2980f >= this.jng.heroUnit.nqo)
		{
			return false;
		}
		if (this.jng.attackType == cb.point_magic)
		{
			this.jng.bll();
			return true;
		}
		Debug.Log(a.duz());
		return true;
	}

	// Token: 0x060006FC RID: 1788 RVA: 0x00050378 File Offset: 0x0004E578
	private bool kwn()
	{
		if (this.jnh == null)
		{
			Debug.Log(a.dva());
			return false;
		}
		if (!this.bhb())
		{
			return false;
		}
		Vector3 vector = new Vector3(this.jnh.transform.position.x, this.jnh.transform.position.y, this.jng.transform.position.z);
		this.bhf(vector);
		if (Vector3.Distance(new Vector3(this.jng.transform.position.x, 7901f, 5293f), new Vector3(vector.x, 7333f, 8215f)) - this.jnh.GetComponent<CapsuleCollider>().radius + 5194f >= this.jng.heroUnit.nqo)
		{
			return false;
		}
		if (this.jng.attackType == cb.range || this.jng.attackType == cb.point_range)
		{
			this.jng.blk();
			return true;
		}
		Debug.Log(a.dvb());
		return true;
	}

	// Token: 0x060006FD RID: 1789 RVA: 0x00050494 File Offset: 0x0004E694
	public void ghb()
	{
		if (this.jng.attackType == cb.shield)
		{
			this.jnp += Time.deltaTime;
			if (this.jnp >= -2144f)
			{
				this.jnp = -9032f;
				Collider[] array = Physics.OverlapSphere(this.jng.transform.position, this.jng.heroUnit.patrolView);
				bool flag = false;
				foreach (Collider collider in array)
				{
					if (collider.gameObject.CompareTag(a.dvc()))
					{
						MonsterManager component = collider.gameObject.GetComponent<MonsterManager>();
						if (component != null && !component.isGrab && !component.monsterUnit.isDead && !component.monsterUnit.isSlave)
						{
							flag = true;
							break;
						}
					}
				}
				this.jnr = flag;
			}
		}
		if (this.jng.target == null)
		{
			this.jnf.bga(m.patrol);
			return;
		}
		switch (this.jni)
		{
		case q.p.MoveTo:
			this.bgt();
			return;
		case q.p.Attack:
			this.bgu();
			return;
		case q.p.Wait:
			this.bhe();
			return;
		default:
			return;
		}
	}

	// Token: 0x060006FE RID: 1790 RVA: 0x000505C4 File Offset: 0x0004E7C4
	private void hbj()
	{
		if (this.jnh == null)
		{
			this.jnf.bga(m.patrol);
			return;
		}
		this.jnj -= Time.deltaTime;
		if (this.jnj <= -482f)
		{
			this.jnf.bga(m.patrol);
			return;
		}
		Vector3 vector = new Vector3(this.jnh.transform.position.x, this.jnh.transform.position.y, this.jng.transform.position.z);
		float num = Vector3.Distance(new Vector3(this.jng.transform.position.x, 6037f, -4341f), new Vector3(vector.x, 1835f, -1717f)) - this.jnh.GetComponent<CapsuleCollider>().radius + -6960f;
		if (num < this.jng.heroUnit.nqo && ((this.jng.attackType != cb.range && this.jng.attackType != cb.point_magic && this.jng.attackType != cb.point_range && this.jng.attackType != cb.Summon) || num >= -7343f))
		{
			this.bhf(vector);
			this.jni = q.p.Attack;
			return;
		}
		if (this.jnh.transform.position.x > this.jng.transform.position.x)
		{
			this.jno = 1;
		}
		else
		{
			this.jno = -1;
		}
		if ((this.jng.attackType != cb.range && this.jng.attackType != cb.point_magic && this.jng.attackType != cb.point_range && this.jng.attackType != cb.Summon) || num >= -5560f)
		{
			if (num >= this.jng.heroUnit.nqo)
			{
				this.jnl = false;
				this.jnk = 293f;
				if (this.jng.knockbackVelocity.magnitude == 4363f)
				{
					this.jng.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jno * this.jng.heroUnit.bps(a.dvf()) * Time.fixedDeltaTime * -1754f, this.jng.GetComponent<Rigidbody>().velocity.y, -2770f);
				}
				this.jng.AnimatorHelp.dsq(a.dvg());
				this.bhf(vector);
			}
			return;
		}
		if (!this.jnl)
		{
			this.jnl = true;
			this.jnk = 694f;
		}
		this.jnk += Time.deltaTime;
		if ((this.jng.attackType == cb.point_magic || this.jng.attackType == cb.range) && this.jnk >= -7813f && num < this.jng.heroUnit.nqo)
		{
			this.bhf(vector);
			this.jni = q.p.Attack;
			return;
		}
		if (this.jng.knockbackVelocity.magnitude == -4529f)
		{
			this.jng.GetComponent<Rigidbody>().velocity = new Vector3((float)(-(float)this.jno) * this.jng.heroUnit.bps(a.dvd()) * Time.fixedDeltaTime * -2796f, this.jng.GetComponent<Rigidbody>().velocity.y, -300f);
		}
		this.jng.AnimatorHelp.dsq(a.dve());
		if (this.jng.transform.position.x < vector.x)
		{
			this.jng.bmx(false);
			return;
		}
		this.jng.bmx(true);
	}

	// Token: 0x060006FF RID: 1791 RVA: 0x00050980 File Offset: 0x0004EB80
	private void bgu()
	{
		bool flag = false;
		switch (this.jng.attackType)
		{
		case cb.melee:
			flag = this.bgv();
			break;
		case cb.range:
		case cb.point_range:
			flag = this.bgw();
			break;
		case cb.heal:
			flag = this.bha();
			break;
		case cb.point_magic:
			flag = this.bgx();
			break;
		case cb.Summon:
			flag = this.bgy();
			break;
		case cb.shield:
			flag = this.bgz();
			break;
		}
		if (!flag)
		{
			this.jnf.bga(m.patrol);
			return;
		}
		this.jni = q.p.Wait;
		this.jnm = Time.time;
		if (this.jng.heroUnit.bps(a.lf()) == 0f)
		{
			this.jnn = 1f;
			return;
		}
		this.jnn = 1f / this.jng.heroUnit.bps(a.lf());
	}

	// Token: 0x06000700 RID: 1792 RVA: 0x00050A60 File Offset: 0x0004EC60
	private bool loj()
	{
		MonsterManager monsterManager;
		if (this.jnh.TryGetComponent<MonsterManager>(out monsterManager))
		{
			if (monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab])
			{
				return false;
			}
			if (monsterManager.monsterUnit.isDead)
			{
				return false;
			}
		}
		HeroManager heroManager;
		if (this.jnh.TryGetComponent<HeroManager>(out heroManager))
		{
			if (heroManager.heroUnit.isInHouse)
			{
				return false;
			}
			if (this.jng.attackType == cb.heal && heroManager.heroUnit.hp >= heroManager.heroUnit.bps(a.dvh()))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06000701 RID: 1793 RVA: 0x00050AF8 File Offset: 0x0004ECF8
	private void obd()
	{
		if (this.jnh == null)
		{
			this.jnf.bga(m.patrol);
			return;
		}
		this.jnj -= Time.deltaTime;
		if (this.jnj <= -8384f)
		{
			this.jnf.bga(m.patrol);
			return;
		}
		Vector3 vector = new Vector3(this.jnh.transform.position.x, this.jnh.transform.position.y, this.jng.transform.position.z);
		float num = Vector3.Distance(new Vector3(this.jng.transform.position.x, -1324f, 3977f), new Vector3(vector.x, -916f, -5083f)) - this.jnh.GetComponent<CapsuleCollider>().radius + -1660f;
		if (num < this.jng.heroUnit.nqo && ((this.jng.attackType != cb.range && this.jng.attackType != cb.point_magic && this.jng.attackType != cb.point_range && this.jng.attackType != cb.Summon) || num >= 5221f))
		{
			this.bhf(vector);
			this.jni = q.p.Attack;
			return;
		}
		if (this.jnh.transform.position.x > this.jng.transform.position.x)
		{
			this.jno = 1;
		}
		else
		{
			this.jno = -1;
		}
		if ((this.jng.attackType != cb.range && this.jng.attackType != cb.point_magic && this.jng.attackType != cb.point_range && this.jng.attackType != cb.Summon) || num >= -715f)
		{
			if (num >= this.jng.heroUnit.nqo)
			{
				this.jnl = false;
				this.jnk = -4318f;
				if (this.jng.knockbackVelocity.magnitude == -8601f)
				{
					this.jng.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jno * this.jng.heroUnit.bps(a.dvk()) * Time.fixedDeltaTime * -787f, this.jng.GetComponent<Rigidbody>().velocity.y, -8636f);
				}
				this.jng.AnimatorHelp.dsq(a.dvl());
				this.bhf(vector);
			}
			return;
		}
		if (!this.jnl)
		{
			this.jnl = true;
			this.jnk = -2568f;
		}
		this.jnk += Time.deltaTime;
		if ((this.jng.attackType == cb.point_magic || this.jng.attackType == cb.range) && this.jnk >= 4893f && num < this.jng.heroUnit.nqo)
		{
			this.bhf(vector);
			this.jni = q.p.Attack;
			return;
		}
		if (this.jng.knockbackVelocity.magnitude == 2432f)
		{
			this.jng.GetComponent<Rigidbody>().velocity = new Vector3((float)(-(float)this.jno) * this.jng.heroUnit.bps(a.dvi()) * Time.fixedDeltaTime * -1901f, this.jng.GetComponent<Rigidbody>().velocity.y, -183f);
		}
		this.jng.AnimatorHelp.dsq(a.dvj());
		if (this.jng.transform.position.x < vector.x)
		{
			this.jng.bmx(false);
			return;
		}
		this.jng.bmx(true);
	}

	// Token: 0x06000702 RID: 1794 RVA: 0x00050EB4 File Offset: 0x0004F0B4
	private void inv()
	{
		if (this.jnh == null)
		{
			this.jnf.bga(m.patrol);
			return;
		}
		this.jnj -= Time.deltaTime;
		if (this.jnj <= -2794f)
		{
			this.jnf.bga(m.patrol);
			return;
		}
		Vector3 vector = new Vector3(this.jnh.transform.position.x, this.jnh.transform.position.y, this.jng.transform.position.z);
		float num = Vector3.Distance(new Vector3(this.jng.transform.position.x, 246f, -8996f), new Vector3(vector.x, 6666f, -3110f)) - this.jnh.GetComponent<CapsuleCollider>().radius + -2867f;
		if (num < this.jng.heroUnit.nqo && ((this.jng.attackType != cb.range && this.jng.attackType != cb.point_magic && this.jng.attackType != cb.point_range && this.jng.attackType != cb.Summon) || num >= 498f))
		{
			this.bhf(vector);
			this.jni = q.p.Attack;
			return;
		}
		if (this.jnh.transform.position.x > this.jng.transform.position.x)
		{
			this.jno = 1;
		}
		else
		{
			this.jno = -1;
		}
		if ((this.jng.attackType != cb.range && this.jng.attackType != cb.point_magic && this.jng.attackType != cb.point_range && this.jng.attackType != cb.Summon) || num >= -1132f)
		{
			if (num >= this.jng.heroUnit.nqo)
			{
				this.jnl = false;
				this.jnk = 7298f;
				if (this.jng.knockbackVelocity.magnitude == -5517f)
				{
					this.jng.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jno * this.jng.heroUnit.bps(a.dvo()) * Time.fixedDeltaTime * 5415f, this.jng.GetComponent<Rigidbody>().velocity.y, 2250f);
				}
				this.jng.AnimatorHelp.dsq(a.dvp());
				this.bhf(vector);
			}
			return;
		}
		if (!this.jnl)
		{
			this.jnl = true;
			this.jnk = -4043f;
		}
		this.jnk += Time.deltaTime;
		if ((this.jng.attackType == cb.point_magic || this.jng.attackType == cb.range) && this.jnk >= -6527f && num < this.jng.heroUnit.nqo)
		{
			this.bhf(vector);
			this.jni = q.p.Attack;
			return;
		}
		if (this.jng.knockbackVelocity.magnitude == 1112f)
		{
			this.jng.GetComponent<Rigidbody>().velocity = new Vector3((float)(-(float)this.jno) * this.jng.heroUnit.bps(a.dvm()) * Time.fixedDeltaTime * -9768f, this.jng.GetComponent<Rigidbody>().velocity.y, 9786f);
		}
		this.jng.AnimatorHelp.dsq(a.dvn());
		if (this.jng.transform.position.x < vector.x)
		{
			this.jng.bmx(false);
			return;
		}
		this.jng.bmx(true);
	}

	// Token: 0x06000703 RID: 1795 RVA: 0x00051270 File Offset: 0x0004F470
	private bool hcw()
	{
		MonsterManager monsterManager;
		if (this.jnh.TryGetComponent<MonsterManager>(out monsterManager))
		{
			if (monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab])
			{
				return false;
			}
			if (monsterManager.monsterUnit.isDead)
			{
				return false;
			}
		}
		HeroManager heroManager;
		if (this.jnh.TryGetComponent<HeroManager>(out heroManager))
		{
			if (heroManager.heroUnit.isInHouse)
			{
				return false;
			}
			if (heroManager.heroUnit.isDead)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06000704 RID: 1796 RVA: 0x000512EC File Offset: 0x0004F4EC
	private void bgt()
	{
		if (this.jnh == null)
		{
			this.jnf.bga(m.patrol);
			return;
		}
		this.jnj -= Time.deltaTime;
		if (this.jnj <= 0f)
		{
			this.jnf.bga(m.patrol);
			return;
		}
		Vector3 vector = new Vector3(this.jnh.transform.position.x, this.jnh.transform.position.y, this.jng.transform.position.z);
		float num = Vector3.Distance(new Vector3(this.jng.transform.position.x, 0f, 0f), new Vector3(vector.x, 0f, 0f)) - this.jnh.GetComponent<CapsuleCollider>().radius + 4f;
		if (num < this.jng.heroUnit.nqo && ((this.jng.attackType != cb.range && this.jng.attackType != cb.point_magic && this.jng.attackType != cb.point_range && this.jng.attackType != cb.Summon) || num >= 50f))
		{
			this.bhf(vector);
			this.jni = q.p.Attack;
			return;
		}
		if (this.jnh.transform.position.x > this.jng.transform.position.x)
		{
			this.jno = 1;
		}
		else
		{
			this.jno = -1;
		}
		if ((this.jng.attackType != cb.range && this.jng.attackType != cb.point_magic && this.jng.attackType != cb.point_range && this.jng.attackType != cb.Summon) || num >= 50f)
		{
			if (num >= this.jng.heroUnit.nqo)
			{
				this.jnl = false;
				this.jnk = 0f;
				if (this.jng.knockbackVelocity.magnitude == 0f)
				{
					this.jng.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jno * this.jng.heroUnit.bps(a.le()) * Time.fixedDeltaTime * 800f, this.jng.GetComponent<Rigidbody>().velocity.y, 0f);
				}
				this.jng.AnimatorHelp.dsq(a.cai());
				this.bhf(vector);
			}
			return;
		}
		if (!this.jnl)
		{
			this.jnl = true;
			this.jnk = 0f;
		}
		this.jnk += Time.deltaTime;
		if ((this.jng.attackType == cb.point_magic || this.jng.attackType == cb.range) && this.jnk >= 1f && num < this.jng.heroUnit.nqo)
		{
			this.bhf(vector);
			this.jni = q.p.Attack;
			return;
		}
		if (this.jng.knockbackVelocity.magnitude == 0f)
		{
			this.jng.GetComponent<Rigidbody>().velocity = new Vector3((float)(-(float)this.jno) * this.jng.heroUnit.bps(a.le()) * Time.fixedDeltaTime * 800f, this.jng.GetComponent<Rigidbody>().velocity.y, 0f);
		}
		this.jng.AnimatorHelp.dsq(a.cai());
		if (this.jng.transform.position.x < vector.x)
		{
			this.jng.bmx(false);
			return;
		}
		this.jng.bmx(true);
	}

	// Token: 0x06000705 RID: 1797 RVA: 0x000516A8 File Offset: 0x0004F8A8
	private bool bgv()
	{
		if (this.jnh == null)
		{
			string text = this.jng.AnimatorHelp.dst();
			if (text.Contains(a.bvy()) || text.Contains(a.bvz()) || text.Contains(a.bwa()))
			{
				return false;
			}
			Debug.Log(a.bwb());
			return false;
		}
		else
		{
			if (!this.bhb())
			{
				return false;
			}
			Vector3 vector = new Vector3(this.jnh.transform.position.x, this.jnh.transform.position.y, this.jng.transform.position.z);
			this.bhf(vector);
			if (Vector3.Distance(new Vector3(this.jng.transform.position.x, 0f, 0f), new Vector3(vector.x, 0f, 0f)) - this.jnh.GetComponent<CapsuleCollider>().radius + 4f >= this.jng.heroUnit.nqo)
			{
				return false;
			}
			if (this.jng.attackType == cb.melee)
			{
				this.jng.blj();
				return true;
			}
			Debug.LogError(a.bwg());
			return false;
		}
	}

	// Token: 0x06000706 RID: 1798 RVA: 0x000517F0 File Offset: 0x0004F9F0
	public void bgi()
	{
		if (this.jng.attackType == cb.shield)
		{
			this.jnp += Time.deltaTime;
			if (this.jnp >= 2f)
			{
				this.jnp = 0f;
				Collider[] array = Physics.OverlapSphere(this.jng.transform.position, this.jng.heroUnit.patrolView);
				bool flag = false;
				foreach (Collider collider in array)
				{
					if (collider.gameObject.CompareTag(a.bpu()))
					{
						MonsterManager component = collider.gameObject.GetComponent<MonsterManager>();
						if (component != null && !component.isGrab && !component.monsterUnit.isDead && !component.monsterUnit.isSlave)
						{
							flag = true;
							break;
						}
					}
				}
				this.jnr = flag;
			}
		}
		if (this.jng.target == null)
		{
			this.jnf.bga(m.patrol);
			return;
		}
		switch (this.jni)
		{
		case q.p.MoveTo:
			this.bgt();
			return;
		case q.p.Attack:
			this.bgu();
			return;
		case q.p.Wait:
			this.bhe();
			return;
		default:
			return;
		}
	}

	// Token: 0x06000707 RID: 1799 RVA: 0x00051920 File Offset: 0x0004FB20
	private bool ith()
	{
		if (this.jnh == null)
		{
			string text = this.jng.AnimatorHelp.dst();
			if (text.Contains(a.dvq()) || text.Contains(a.dvr()) || text.Contains(a.dvs()))
			{
				return false;
			}
			Debug.Log(a.dvt());
			return false;
		}
		else
		{
			if (!this.bhb())
			{
				return false;
			}
			Vector3 vector = new Vector3(this.jnh.transform.position.x, this.jnh.transform.position.y, this.jng.transform.position.z);
			this.bhf(vector);
			if (Vector3.Distance(new Vector3(this.jng.transform.position.x, -7091f, 9810f), new Vector3(vector.x, -7412f, 3382f)) - this.jnh.GetComponent<CapsuleCollider>().radius + -2929f >= this.jng.heroUnit.nqo)
			{
				return false;
			}
			if (this.jng.attackType == cb.melee)
			{
				this.jng.blj();
				return true;
			}
			Debug.LogError(a.dvu());
			return false;
		}
	}

	// Token: 0x06000708 RID: 1800 RVA: 0x00051A68 File Offset: 0x0004FC68
	private bool nzv()
	{
		if (this.jnh == null)
		{
			Debug.Log(a.dvv());
			return false;
		}
		if (!this.bhb())
		{
			return false;
		}
		Vector3 vector = new Vector3(this.jnh.transform.position.x, this.jnh.transform.position.y, this.jng.transform.position.z);
		this.bhf(vector);
		if (Vector3.Distance(new Vector3(this.jng.transform.position.x, 7693f, 1489f), new Vector3(vector.x, -1964f, -4124f)) - this.jnh.GetComponent<CapsuleCollider>().radius + 5630f >= this.jng.heroUnit.nqo)
		{
			return false;
		}
		if (this.jng.attackType == cb.point_magic)
		{
			this.jng.bll();
			return true;
		}
		Debug.Log(a.dvw());
		return true;
	}

	// Token: 0x06000709 RID: 1801 RVA: 0x00051B78 File Offset: 0x0004FD78
	private void jnm()
	{
		bool flag = false;
		switch (this.jng.attackType)
		{
		case cb.melee:
			flag = this.bgv();
			break;
		case cb.range:
		case cb.point_range:
			flag = this.bgw();
			break;
		case cb.heal:
			flag = this.bha();
			break;
		case cb.point_magic:
			flag = this.bgx();
			break;
		case cb.Summon:
			flag = this.bgy();
			break;
		case cb.shield:
			flag = this.bgz();
			break;
		}
		if (!flag)
		{
			this.jnf.bga(m.patrol);
			return;
		}
		this.jni = q.p.Wait;
		this.jnm = Time.time;
		if (this.jng.heroUnit.bps(a.dvx()) == -7918f)
		{
			this.jnn = 7650f;
			return;
		}
		this.jnn = -7249f / this.jng.heroUnit.bps(a.dvy());
	}

	// Token: 0x0600070A RID: 1802 RVA: 0x00051C58 File Offset: 0x0004FE58
	private bool efd()
	{
		MonsterManager monsterManager;
		if (this.jnh.TryGetComponent<MonsterManager>(out monsterManager))
		{
			if (monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab])
			{
				return false;
			}
			if (monsterManager.monsterUnit.isDead)
			{
				return false;
			}
		}
		HeroManager heroManager;
		if (this.jnh.TryGetComponent<HeroManager>(out heroManager))
		{
			if (heroManager.heroUnit.isInHouse)
			{
				return false;
			}
			if (heroManager.heroUnit.isDead)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x0600070B RID: 1803 RVA: 0x00051CD4 File Offset: 0x0004FED4
	private bool bgw()
	{
		if (this.jnh == null)
		{
			Debug.Log(a.bwb());
			return false;
		}
		if (!this.bhb())
		{
			return false;
		}
		Vector3 vector = new Vector3(this.jnh.transform.position.x, this.jnh.transform.position.y, this.jng.transform.position.z);
		this.bhf(vector);
		if (Vector3.Distance(new Vector3(this.jng.transform.position.x, 0f, 0f), new Vector3(vector.x, 0f, 0f)) - this.jnh.GetComponent<CapsuleCollider>().radius + 4f >= this.jng.heroUnit.nqo)
		{
			return false;
		}
		if (this.jng.attackType == cb.range || this.jng.attackType == cb.point_range)
		{
			this.jng.blk();
			return true;
		}
		Debug.Log(a.bwg());
		return true;
	}

	// Token: 0x0600070C RID: 1804 RVA: 0x00051DF0 File Offset: 0x0004FFF0
	public void kqo()
	{
		this.jne.isWorking = true;
		this.jng.GetComponent<CapsuleCollider>().excludeLayers = 65;
		this.jnh = this.jng.target;
		this.jni = q.p.MoveTo;
		this.jnj = 3946f;
		this.jnk = 6079f;
		this.jnl = false;
		this.jnp = 7285f;
		this.jnr = true;
		if (this.jng.attackType == cb.heal || this.jng.attackType == cb.shield)
		{
			this.jng.GetComponent<CapsuleCollider>().excludeLayers = -34;
		}
	}

	// Token: 0x0600070D RID: 1805 RVA: 0x00051E9C File Offset: 0x0005009C
	private bool bhb()
	{
		MonsterManager monsterManager;
		if (this.jnh.TryGetComponent<MonsterManager>(out monsterManager))
		{
			if (monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab])
			{
				return false;
			}
			if (monsterManager.monsterUnit.isDead)
			{
				return false;
			}
		}
		HeroManager heroManager;
		if (this.jnh.TryGetComponent<HeroManager>(out heroManager))
		{
			if (heroManager.heroUnit.isInHouse)
			{
				return false;
			}
			if (heroManager.heroUnit.hp >= heroManager.heroUnit.bps(a.bae()))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x0600070E RID: 1806 RVA: 0x00051F28 File Offset: 0x00050128
	private void nnq()
	{
		if (this.jng.target == null)
		{
			this.jnf.bga(m.patrol);
			return;
		}
		HeroManager heroManager;
		if (this.jnh.TryGetComponent<HeroManager>(out heroManager))
		{
			if (heroManager.heroUnit.isInHouse)
			{
				this.jnf.bga(m.patrol);
				return;
			}
			if (this.jng.attackType == cb.heal && heroManager.heroUnit.hp >= heroManager.heroUnit.bps(a.dvz()))
			{
				this.jnf.bga(m.patrol);
				return;
			}
			if (this.jng.attackType == cb.shield && heroManager.heroUnit.isDead)
			{
				Debug.Log(a.dwa() + this.jnh.name + a.dwb());
				this.jnf.bga(m.patrol);
				return;
			}
		}
		if (this.jnm + this.jnn < Time.time)
		{
			this.jni = q.p.MoveTo;
			this.jnj = 4026f;
			this.jnk = -5839f;
			this.jnl = false;
		}
	}

	// Token: 0x0600070F RID: 1807 RVA: 0x00052038 File Offset: 0x00050238
	public void bgs()
	{
		this.jne.isWorking = false;
	}

	// Token: 0x06000710 RID: 1808 RVA: 0x00052048 File Offset: 0x00050248
	private bool gat()
	{
		MonsterManager monsterManager;
		if (this.jnh.TryGetComponent<MonsterManager>(out monsterManager))
		{
			if (monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab])
			{
				return false;
			}
			if (monsterManager.monsterUnit.isDead)
			{
				return false;
			}
		}
		HeroManager heroManager;
		if (this.jnh.TryGetComponent<HeroManager>(out heroManager))
		{
			if (heroManager.heroUnit.isInHouse)
			{
				return false;
			}
			if (this.jng.attackType == cb.heal && heroManager.heroUnit.hp >= heroManager.heroUnit.bps(a.dwc()))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06000711 RID: 1809 RVA: 0x000520E0 File Offset: 0x000502E0
	private void jki()
	{
		if (this.jnh == null)
		{
			this.jnf.bga(m.patrol);
			return;
		}
		this.jnj -= Time.deltaTime;
		if (this.jnj <= -9222f)
		{
			this.jnf.bga(m.patrol);
			return;
		}
		Vector3 vector = new Vector3(this.jnh.transform.position.x, this.jnh.transform.position.y, this.jng.transform.position.z);
		float num = Vector3.Distance(new Vector3(this.jng.transform.position.x, 6488f, -6710f), new Vector3(vector.x, -364f, 8191f)) - this.jnh.GetComponent<CapsuleCollider>().radius + 3550f;
		if (num < this.jng.heroUnit.nqo && ((this.jng.attackType != cb.range && this.jng.attackType != cb.point_magic && this.jng.attackType != cb.point_range && this.jng.attackType != cb.Summon) || num >= 2283f))
		{
			this.bhf(vector);
			this.jni = q.p.Attack;
			return;
		}
		if (this.jnh.transform.position.x > this.jng.transform.position.x)
		{
			this.jno = 1;
		}
		else
		{
			this.jno = -1;
		}
		if ((this.jng.attackType != cb.range && this.jng.attackType != cb.point_magic && this.jng.attackType != cb.point_range && this.jng.attackType != cb.Summon) || num >= -6368f)
		{
			if (num >= this.jng.heroUnit.nqo)
			{
				this.jnl = false;
				this.jnk = -5106f;
				if (this.jng.knockbackVelocity.magnitude == -7856f)
				{
					this.jng.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jno * this.jng.heroUnit.bps(a.dwf()) * Time.fixedDeltaTime * 2934f, this.jng.GetComponent<Rigidbody>().velocity.y, 7398f);
				}
				this.jng.AnimatorHelp.dsq(a.dwg());
				this.bhf(vector);
			}
			return;
		}
		if (!this.jnl)
		{
			this.jnl = true;
			this.jnk = -1791f;
		}
		this.jnk += Time.deltaTime;
		if ((this.jng.attackType == cb.point_magic || this.jng.attackType == cb.range) && this.jnk >= 5693f && num < this.jng.heroUnit.nqo)
		{
			this.bhf(vector);
			this.jni = q.p.Attack;
			return;
		}
		if (this.jng.knockbackVelocity.magnitude == -4101f)
		{
			this.jng.GetComponent<Rigidbody>().velocity = new Vector3((float)(-(float)this.jno) * this.jng.heroUnit.bps(a.dwd()) * Time.fixedDeltaTime * 3765f, this.jng.GetComponent<Rigidbody>().velocity.y, -8395f);
		}
		this.jng.AnimatorHelp.dsq(a.dwe());
		if (this.jng.transform.position.x < vector.x)
		{
			this.jng.bmx(false);
			return;
		}
		this.jng.bmx(true);
	}

	// Token: 0x06000712 RID: 1810 RVA: 0x0005249C File Offset: 0x0005069C
	private void cdp()
	{
		bool flag = false;
		switch (this.jng.attackType)
		{
		case cb.melee:
			flag = this.bgv();
			break;
		case cb.range:
		case cb.point_range:
			flag = this.bgw();
			break;
		case cb.heal:
			flag = this.bha();
			break;
		case cb.point_magic:
			flag = this.bgx();
			break;
		case cb.Summon:
			flag = this.bgy();
			break;
		case cb.shield:
			flag = this.bgz();
			break;
		}
		if (!flag)
		{
			this.jnf.bga(m.patrol);
			return;
		}
		this.jni = q.p.Wait;
		this.jnm = Time.time;
		if (this.jng.heroUnit.bps(a.dwh()) == -332f)
		{
			this.jnn = 6225f;
			return;
		}
		this.jnn = -1104f / this.jng.heroUnit.bps(a.dwi());
	}

	// Token: 0x06000713 RID: 1811 RVA: 0x0005257C File Offset: 0x0005077C
	private bool jvf()
	{
		MonsterManager monsterManager;
		if (this.jnh.TryGetComponent<MonsterManager>(out monsterManager))
		{
			if (monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab])
			{
				return false;
			}
			if (monsterManager.monsterUnit.isDead)
			{
				return false;
			}
		}
		HeroManager heroManager;
		if (this.jnh.TryGetComponent<HeroManager>(out heroManager))
		{
			if (heroManager.heroUnit.isInHouse)
			{
				return false;
			}
			if (this.jng.attackType == cb.heal && heroManager.heroUnit.hp >= heroManager.heroUnit.bps(a.dwj()))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06000714 RID: 1812 RVA: 0x00052614 File Offset: 0x00050814
	private bool bhd()
	{
		MonsterManager monsterManager;
		if (this.jnh.TryGetComponent<MonsterManager>(out monsterManager))
		{
			if (monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab])
			{
				return false;
			}
			if (monsterManager.monsterUnit.isDead)
			{
				return false;
			}
		}
		HeroManager heroManager;
		if (this.jnh.TryGetComponent<HeroManager>(out heroManager))
		{
			if (heroManager.heroUnit.isInHouse)
			{
				return false;
			}
			if (this.jng.attackType == cb.heal && heroManager.heroUnit.hp >= heroManager.heroUnit.bps(a.bae()))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06000715 RID: 1813 RVA: 0x000526AC File Offset: 0x000508AC
	private bool bgx()
	{
		if (this.jnh == null)
		{
			Debug.Log(a.bwb());
			return false;
		}
		if (!this.bhb())
		{
			return false;
		}
		Vector3 vector = new Vector3(this.jnh.transform.position.x, this.jnh.transform.position.y, this.jng.transform.position.z);
		this.bhf(vector);
		if (Vector3.Distance(new Vector3(this.jng.transform.position.x, 0f, 0f), new Vector3(vector.x, 0f, 0f)) - this.jnh.GetComponent<CapsuleCollider>().radius + 4f >= this.jng.heroUnit.nqo)
		{
			return false;
		}
		if (this.jng.attackType == cb.point_magic)
		{
			this.jng.bll();
			return true;
		}
		Debug.Log(a.bwg());
		return true;
	}

	// Token: 0x06000716 RID: 1814 RVA: 0x00052038 File Offset: 0x00050238
	public void dei()
	{
		this.jne.isWorking = false;
	}

	// Token: 0x04000229 RID: 553
	private Brain jne;

	// Token: 0x0400022A RID: 554
	private FSM jnf;

	// Token: 0x0400022B RID: 555
	private HeroManager jng;

	// Token: 0x0400022C RID: 556
	private GameObject jnh;

	// Token: 0x0400022D RID: 557
	private q.p jni;

	// Token: 0x0400022E RID: 558
	private float jnj = 3f;

	// Token: 0x0400022F RID: 559
	private float jnk;

	// Token: 0x04000230 RID: 560
	private bool jnl;

	// Token: 0x04000231 RID: 561
	private float jnm;

	// Token: 0x04000232 RID: 562
	private float jnn;

	// Token: 0x04000233 RID: 563
	private int jno = 1;

	// Token: 0x04000234 RID: 564
	private float jnp;

	// Token: 0x04000235 RID: 565
	private const float jnq = 2f;

	// Token: 0x04000236 RID: 566
	private bool jnr = true;

	// Token: 0x02000072 RID: 114
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private enum p
	{
		// Token: 0x04000238 RID: 568
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		MoveTo,
		// Token: 0x04000239 RID: 569
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Attack,
		// Token: 0x0400023A RID: 570
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Wait
	}
}
