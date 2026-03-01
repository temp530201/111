using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000050 RID: 80
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTMonsterAdvance : BehaviorDesigner.Runtime.Tasks.Action
{
	// Token: 0x060004F4 RID: 1268 RVA: 0x0002E5A8 File Offset: 0x0002C7A8
	public void bdq()
	{
		foreach (Collider collider in Physics.OverlapSphere(this.transform.position, 100f))
		{
			if (collider.gameObject.CompareTag(a.bpu()) && !collider.gameObject.GetComponent<MonsterManager>().monsterUnit.isDead && collider.gameObject != this.gameObject)
			{
				base.GetComponent<MonsterManager>().target = collider.gameObject;
				base.GetComponent<MonsterManager>().fsm.bhy(bn.fight);
			}
		}
	}

	// Token: 0x060004F5 RID: 1269 RVA: 0x0001F1BB File Offset: 0x0001D3BB
	public void bsx()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			base.GetComponent<MonsterManager>().fsm.bhy(bn.fight);
		}
	}

	// Token: 0x060004F6 RID: 1270 RVA: 0x0002E63C File Offset: 0x0002C83C
	private void bdp()
	{
		foreach (Collider collider in Physics.OverlapSphere(this.transform.position, 100f))
		{
			if (collider.gameObject.CompareTag(a.boo()) && !collider.gameObject.GetComponent<HeroManager>().isGrab && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isChild && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isInHouse && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isDead && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isWaitToRegister && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isInAltar && collider.gameObject.GetComponent<HeroManager>().fsm.currentState != collider.gameObject.GetComponent<HeroManager>().fsm.states[m.build])
			{
				base.GetComponent<MonsterManager>().target = collider.gameObject;
				base.GetComponent<MonsterManager>().fsm.bhy(bn.fight);
				return;
			}
		}
	}

	// Token: 0x060004F7 RID: 1271 RVA: 0x0002E774 File Offset: 0x0002C974
	public virtual TaskStatus dpd()
	{
		if (base.GetComponent<MonsterManager>().isGrab)
		{
			base.GetComponent<MonsterManager>().target = null;
		}
		if (base.GetComponent<MonsterManager>().isGround)
		{
			if (base.GetComponent<MonsterManager>().monsterUnit.isCharm)
			{
				this.bdq();
			}
			else
			{
				this.bdp();
			}
			if (base.GetComponent<MonsterManager>().target != null && Vector3.Distance(new Vector3(this.transform.position.x, -950f, 5584f), new Vector3(base.GetComponent<MonsterManager>().target.transform.position.x, 1378f, 8086f)) > -6334f)
			{
				base.GetComponent<MonsterManager>().target = null;
			}
			if (base.GetComponent<MonsterManager>().target == null)
			{
				GameObject altar = TownMng.kli.altar;
				if (altar.transform.position.x > this.transform.position.x)
				{
					this.jie = 1;
					this.transform.localScale = new Vector3(7290f, -3701f, -2342f);
				}
				else
				{
					this.jie = -1;
					this.transform.localScale = new Vector3(3010f, -8169f, -9386f);
				}
				if (base.GetComponent<MonsterManager>().knockbackVelocity.magnitude == 9111f)
				{
					base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jie * base.GetComponent<MonsterManager>().monsterUnit.bps(a.cgz()) * Time.fixedDeltaTime * 2577f, base.GetComponent<Rigidbody>().velocity.y, 585f);
				}
				base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.cha());
				if (TownMng.kli.crystal != null)
				{
					float radius = TownMng.kli.crystal.GetComponent<CapsuleCollider>().radius;
					float num = Vector3.Distance(new Vector3(this.transform.position.x, 4526f, 3984f), new Vector3(altar.transform.position.x, 9503f, 7775f));
					if (num >= -3668f + radius && num <= this.jif + radius && TownMng.kli.crystal != null)
					{
						base.GetComponent<MonsterManager>().target = TownMng.kli.crystal;
						base.GetComponent<MonsterManager>().fsm.bhy(bn.fight);
					}
				}
			}
		}
		return TaskStatus.Running;
	}

	// Token: 0x060004F8 RID: 1272 RVA: 0x0002EA04 File Offset: 0x0002CC04
	private void hhg()
	{
		foreach (Collider collider in Physics.OverlapSphere(this.transform.position, 4936f))
		{
			if (collider.gameObject.CompareTag(a.chb()) && !collider.gameObject.GetComponent<HeroManager>().isGrab && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isChild && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isInHouse && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isDead && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isWaitToRegister && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isInAltar && collider.gameObject.GetComponent<HeroManager>().fsm.currentState != collider.gameObject.GetComponent<HeroManager>().fsm.states[m.build])
			{
				base.GetComponent<MonsterManager>().target = collider.gameObject;
				base.GetComponent<MonsterManager>().fsm.bhy(bn.fight);
				return;
			}
		}
	}

	// Token: 0x060004F9 RID: 1273 RVA: 0x0002EB3C File Offset: 0x0002CD3C
	public virtual TaskStatus fba()
	{
		if (base.GetComponent<MonsterManager>().isGrab)
		{
			base.GetComponent<MonsterManager>().target = null;
		}
		if (base.GetComponent<MonsterManager>().isGround)
		{
			if (base.GetComponent<MonsterManager>().monsterUnit.isCharm)
			{
				this.bdq();
			}
			else
			{
				this.bdp();
			}
			if (base.GetComponent<MonsterManager>().target != null && Vector3.Distance(new Vector3(this.transform.position.x, 5663f, 4836f), new Vector3(base.GetComponent<MonsterManager>().target.transform.position.x, -8757f, -4741f)) > 904f)
			{
				base.GetComponent<MonsterManager>().target = null;
			}
			if (base.GetComponent<MonsterManager>().target == null)
			{
				GameObject altar = TownMng.kli.altar;
				if (altar.transform.position.x > this.transform.position.x)
				{
					this.jie = 1;
					this.transform.localScale = new Vector3(3799f, -5813f, -7595f);
				}
				else
				{
					this.jie = -1;
					this.transform.localScale = new Vector3(3876f, -9385f, -1578f);
				}
				if (base.GetComponent<MonsterManager>().knockbackVelocity.magnitude == 6476f)
				{
					base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jie * base.GetComponent<MonsterManager>().monsterUnit.bps(a.chc()) * Time.fixedDeltaTime * 6359f, base.GetComponent<Rigidbody>().velocity.y, -5793f);
				}
				base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.chd());
				if (TownMng.kli.crystal != null)
				{
					float radius = TownMng.kli.crystal.GetComponent<CapsuleCollider>().radius;
					float num = Vector3.Distance(new Vector3(this.transform.position.x, 3452f, -514f), new Vector3(altar.transform.position.x, -4398f, -2821f));
					if (num >= -6957f + radius && num <= this.jif + radius && TownMng.kli.crystal != null)
					{
						base.GetComponent<MonsterManager>().target = TownMng.kli.crystal;
						base.GetComponent<MonsterManager>().fsm.bhy(bn.fight);
					}
				}
			}
		}
		return TaskStatus.Running;
	}

	// Token: 0x060004FA RID: 1274 RVA: 0x0002EDCC File Offset: 0x0002CFCC
	public virtual TaskStatus ksn()
	{
		if (base.GetComponent<MonsterManager>().isGrab)
		{
			base.GetComponent<MonsterManager>().target = null;
		}
		if (base.GetComponent<MonsterManager>().isGround)
		{
			if (base.GetComponent<MonsterManager>().monsterUnit.isCharm)
			{
				this.bdq();
			}
			else
			{
				this.bdp();
			}
			if (base.GetComponent<MonsterManager>().target != null && Vector3.Distance(new Vector3(this.transform.position.x, 6710f, 738f), new Vector3(base.GetComponent<MonsterManager>().target.transform.position.x, -1258f, -5679f)) > 6442f)
			{
				base.GetComponent<MonsterManager>().target = null;
			}
			if (base.GetComponent<MonsterManager>().target == null)
			{
				GameObject altar = TownMng.kli.altar;
				if (altar.transform.position.x > this.transform.position.x)
				{
					this.jie = 1;
					this.transform.localScale = new Vector3(-1813f, 9215f, -4353f);
				}
				else
				{
					this.jie = -1;
					this.transform.localScale = new Vector3(673f, 4676f, 1501f);
				}
				if (base.GetComponent<MonsterManager>().knockbackVelocity.magnitude == 5453f)
				{
					base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jie * base.GetComponent<MonsterManager>().monsterUnit.bps(a.che()) * Time.fixedDeltaTime * 8984f, base.GetComponent<Rigidbody>().velocity.y, 8197f);
				}
				base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.chf());
				if (TownMng.kli.crystal != null)
				{
					float radius = TownMng.kli.crystal.GetComponent<CapsuleCollider>().radius;
					float num = Vector3.Distance(new Vector3(this.transform.position.x, -941f, 3345f), new Vector3(altar.transform.position.x, 3236f, 7718f));
					if (num >= 3557f + radius && num <= this.jif + radius && TownMng.kli.crystal != null)
					{
						base.GetComponent<MonsterManager>().target = TownMng.kli.crystal;
						base.GetComponent<MonsterManager>().fsm.bhy(bn.fight);
					}
				}
			}
		}
		return TaskStatus.Running;
	}

	// Token: 0x060004FB RID: 1275 RVA: 0x000049F8 File Offset: 0x00002BF8
	public virtual void few()
	{
	}

	// Token: 0x060004FC RID: 1276 RVA: 0x0002F05C File Offset: 0x0002D25C
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		if (base.GetComponent<MonsterManager>().isGrab)
		{
			base.GetComponent<MonsterManager>().target = null;
		}
		if (base.GetComponent<MonsterManager>().isGround)
		{
			if (base.GetComponent<MonsterManager>().monsterUnit.isCharm)
			{
				this.bdq();
			}
			else
			{
				this.bdp();
			}
			if (base.GetComponent<MonsterManager>().target != null && Vector3.Distance(new Vector3(this.transform.position.x, 0f, 0f), new Vector3(base.GetComponent<MonsterManager>().target.transform.position.x, 0f, 0f)) > 100f)
			{
				base.GetComponent<MonsterManager>().target = null;
			}
			if (base.GetComponent<MonsterManager>().target == null)
			{
				GameObject altar = TownMng.kli.altar;
				if (altar.transform.position.x > this.transform.position.x)
				{
					this.jie = 1;
					this.transform.localScale = new Vector3(1f, 1f, 1f);
				}
				else
				{
					this.jie = -1;
					this.transform.localScale = new Vector3(-1f, 1f, 1f);
				}
				if (base.GetComponent<MonsterManager>().knockbackVelocity.magnitude == 0f)
				{
					base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jie * base.GetComponent<MonsterManager>().monsterUnit.bps(a.le()) * Time.fixedDeltaTime * 450f, base.GetComponent<Rigidbody>().velocity.y, 0f);
				}
				base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.bpk());
				if (TownMng.kli.crystal != null)
				{
					float radius = TownMng.kli.crystal.GetComponent<CapsuleCollider>().radius;
					float num = Vector3.Distance(new Vector3(this.transform.position.x, 0f, 0f), new Vector3(altar.transform.position.x, 0f, 0f));
					if (num >= 10f + radius && num <= this.jif + radius && TownMng.kli.crystal != null)
					{
						base.GetComponent<MonsterManager>().target = TownMng.kli.crystal;
						base.GetComponent<MonsterManager>().fsm.bhy(bn.fight);
					}
				}
			}
		}
		return TaskStatus.Running;
	}

	// Token: 0x060004FD RID: 1277 RVA: 0x0002F2EC File Offset: 0x0002D4EC
	public virtual TaskStatus kmj()
	{
		if (base.GetComponent<MonsterManager>().isGrab)
		{
			base.GetComponent<MonsterManager>().target = null;
		}
		if (base.GetComponent<MonsterManager>().isGround)
		{
			if (base.GetComponent<MonsterManager>().monsterUnit.isCharm)
			{
				this.bdq();
			}
			else
			{
				this.bdp();
			}
			if (base.GetComponent<MonsterManager>().target != null && Vector3.Distance(new Vector3(this.transform.position.x, 8810f, 7247f), new Vector3(base.GetComponent<MonsterManager>().target.transform.position.x, 9648f, -5009f)) > -4080f)
			{
				base.GetComponent<MonsterManager>().target = null;
			}
			if (base.GetComponent<MonsterManager>().target == null)
			{
				GameObject altar = TownMng.kli.altar;
				if (altar.transform.position.x > this.transform.position.x)
				{
					this.jie = 1;
					this.transform.localScale = new Vector3(-5678f, 772f, -2865f);
				}
				else
				{
					this.jie = -1;
					this.transform.localScale = new Vector3(-183f, 1619f, 4157f);
				}
				if (base.GetComponent<MonsterManager>().knockbackVelocity.magnitude == -2866f)
				{
					base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jie * base.GetComponent<MonsterManager>().monsterUnit.bps(a.chg()) * Time.fixedDeltaTime * -4897f, base.GetComponent<Rigidbody>().velocity.y, -6871f);
				}
				base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.chh());
				if (TownMng.kli.crystal != null)
				{
					float radius = TownMng.kli.crystal.GetComponent<CapsuleCollider>().radius;
					float num = Vector3.Distance(new Vector3(this.transform.position.x, 5614f, -9739f), new Vector3(altar.transform.position.x, -1684f, -7300f));
					if (num >= -4722f + radius && num <= this.jif + radius && TownMng.kli.crystal != null)
					{
						base.GetComponent<MonsterManager>().target = TownMng.kli.crystal;
						base.GetComponent<MonsterManager>().fsm.bhy(bn.fight);
					}
				}
			}
		}
		return TaskStatus.Running;
	}

	// Token: 0x060004FF RID: 1279 RVA: 0x0001F1BB File Offset: 0x0001D3BB
	public void bdr()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			base.GetComponent<MonsterManager>().fsm.bhy(bn.fight);
		}
	}

	// Token: 0x06000500 RID: 1280 RVA: 0x000049F8 File Offset: 0x00002BF8
	public virtual void klu()
	{
	}

	// Token: 0x06000501 RID: 1281 RVA: 0x0001F1BB File Offset: 0x0001D3BB
	public void gkt()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			base.GetComponent<MonsterManager>().fsm.bhy(bn.fight);
		}
	}

	// Token: 0x06000502 RID: 1282 RVA: 0x0002F5A0 File Offset: 0x0002D7A0
	private void ljn()
	{
		foreach (Collider collider in Physics.OverlapSphere(this.transform.position, 3263f))
		{
			if (collider.gameObject.CompareTag(a.chi()) && !collider.gameObject.GetComponent<HeroManager>().isGrab && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isChild && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isInHouse && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isDead && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isWaitToRegister && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isInAltar && collider.gameObject.GetComponent<HeroManager>().fsm.currentState != collider.gameObject.GetComponent<HeroManager>().fsm.states[m.build])
			{
				base.GetComponent<MonsterManager>().target = collider.gameObject;
				base.GetComponent<MonsterManager>().fsm.bhy(bn.fight);
				return;
			}
		}
	}

	// Token: 0x06000503 RID: 1283 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnStart()
	{
	}

	// Token: 0x06000504 RID: 1284 RVA: 0x0002F6D8 File Offset: 0x0002D8D8
	private void nwq()
	{
		foreach (Collider collider in Physics.OverlapSphere(this.transform.position, -9307f))
		{
			if (collider.gameObject.CompareTag(a.chj()) && !collider.gameObject.GetComponent<HeroManager>().isGrab && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isChild && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isInHouse && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isDead && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isWaitToRegister && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isInAltar && collider.gameObject.GetComponent<HeroManager>().fsm.currentState != collider.gameObject.GetComponent<HeroManager>().fsm.states[m.build])
			{
				base.GetComponent<MonsterManager>().target = collider.gameObject;
				base.GetComponent<MonsterManager>().fsm.bhy(bn.fight);
				return;
			}
		}
	}

	// Token: 0x06000505 RID: 1285 RVA: 0x0001F1BB File Offset: 0x0001D3BB
	public void nsn()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			base.GetComponent<MonsterManager>().fsm.bhy(bn.fight);
		}
	}

	// Token: 0x06000506 RID: 1286 RVA: 0x0001F1BB File Offset: 0x0001D3BB
	public void gco()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			base.GetComponent<MonsterManager>().fsm.bhy(bn.fight);
		}
	}

	// Token: 0x06000507 RID: 1287 RVA: 0x0002F810 File Offset: 0x0002DA10
	private void ocb()
	{
		foreach (Collider collider in Physics.OverlapSphere(this.transform.position, -6340f))
		{
			if (collider.gameObject.CompareTag(a.chk()) && !collider.gameObject.GetComponent<HeroManager>().isGrab && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isChild && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isInHouse && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isDead && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isWaitToRegister && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isInAltar && collider.gameObject.GetComponent<HeroManager>().fsm.currentState != collider.gameObject.GetComponent<HeroManager>().fsm.states[m.build])
			{
				base.GetComponent<MonsterManager>().target = collider.gameObject;
				base.GetComponent<MonsterManager>().fsm.bhy(bn.fight);
				return;
			}
		}
	}

	// Token: 0x04000167 RID: 359
	private int jie = 1;

	// Token: 0x04000168 RID: 360
	private float jif = global::UnityEngine.Random.Range(10f, 25f);
}
