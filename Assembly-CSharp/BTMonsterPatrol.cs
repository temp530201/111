using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000057 RID: 87
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTMonsterPatrol : BehaviorDesigner.Runtime.Tasks.Action
{
	// Token: 0x06000532 RID: 1330 RVA: 0x0001F1BB File Offset: 0x0001D3BB
	public void ddy()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			base.GetComponent<MonsterManager>().fsm.bhy(bn.fight);
		}
	}

	// Token: 0x06000533 RID: 1331 RVA: 0x00032864 File Offset: 0x00030A64
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		if (base.GetComponent<MonsterManager>().posNowMark != null)
		{
			base.GetComponent<MonsterManager>().posNowMark.transform.position = this.jiz;
		}
		else
		{
			base.GetComponent<MonsterManager>().posNowMark = global::UnityEngine.Object.Instantiate<GameObject>(MainController.kfg.patrolMark, this.jiz, Quaternion.identity);
			base.GetComponent<MonsterManager>().posNowMark.transform.SetParent(this.transform);
			base.GetComponent<MonsterManager>().posNowMark.GetComponent<SpriteRenderer>().color = gm.kuc;
			base.GetComponent<MonsterManager>().posNowMark.SetActive(true);
		}
		if (base.GetComponent<MonsterManager>().monsterUnit.isDead)
		{
			return TaskStatus.Failure;
		}
		if (base.GetComponent<MonsterManager>().isGround)
		{
			if (base.GetComponent<MonsterManager>().monsterUnit.isCharm)
			{
				this.bdv();
			}
			else if (base.GetComponent<MonsterManager>().monsterUnit.isBoss)
			{
				this.bdu();
			}
			else
			{
				this.bdw();
			}
		}
		if (this.jjd == -1)
		{
			base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.bpw());
			this.jjg -= Time.deltaTime;
			if (this.jjg <= 0f)
			{
				this.jjg = global::UnityEngine.Random.Range(1f, 2f);
				this.jjd++;
			}
			return TaskStatus.Running;
		}
		if (Vector3.Distance(this.transform.position, new Vector3(this.jiz.x, this.transform.position.y, this.transform.position.z)) < 5f)
		{
			base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.bpw());
			this.jjg -= Time.deltaTime;
			if (this.jjg <= 0f)
			{
				this.jjg = global::UnityEngine.Random.Range(1f, 2f);
				this.jjd++;
				this.jjh = 10f;
				this.jjb = this.jiz;
				this.jiz = this.jja;
				this.jja = this.jjb;
			}
		}
		else
		{
			if (this.jiz.x > this.transform.position.x)
			{
				this.jji = 1;
			}
			else
			{
				this.jji = -1;
			}
			if (base.GetComponent<MonsterManager>().knockbackVelocity.magnitude == 0f)
			{
				base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jji * base.GetComponent<MonsterManager>().monsterUnit.bps(a.le()) * Time.fixedDeltaTime * 450f, base.GetComponent<Rigidbody>().velocity.y, 0f);
			}
			if (this.transform.position.x < this.jiz.x)
			{
				this.transform.localScale = new Vector3(1f, 1f, 1f);
				base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.bpk());
			}
			else
			{
				this.transform.localScale = new Vector3(-1f, 1f, 1f);
				base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.bpk());
			}
		}
		this.jjh -= Time.deltaTime;
		if (this.jjh <= 0f)
		{
			this.jjd++;
			this.jjh = 10f;
		}
		if (this.jjd >= 1)
		{
			this.jjd = 0;
			return TaskStatus.Running;
		}
		return TaskStatus.Running;
	}

	// Token: 0x06000534 RID: 1332 RVA: 0x0001F1BB File Offset: 0x0001D3BB
	public void bdw()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			base.GetComponent<MonsterManager>().fsm.bhy(bn.fight);
		}
	}

	// Token: 0x06000535 RID: 1333 RVA: 0x00032C08 File Offset: 0x00030E08
	public virtual TaskStatus lgj()
	{
		if (base.GetComponent<MonsterManager>().posNowMark != null)
		{
			base.GetComponent<MonsterManager>().posNowMark.transform.position = this.jiz;
		}
		else
		{
			base.GetComponent<MonsterManager>().posNowMark = global::UnityEngine.Object.Instantiate<GameObject>(MainController.kfg.patrolMark, this.jiz, Quaternion.identity);
			base.GetComponent<MonsterManager>().posNowMark.transform.SetParent(this.transform);
			base.GetComponent<MonsterManager>().posNowMark.GetComponent<SpriteRenderer>().color = gm.kuc;
			base.GetComponent<MonsterManager>().posNowMark.SetActive(true);
		}
		if (base.GetComponent<MonsterManager>().monsterUnit.isDead)
		{
			return TaskStatus.Failure;
		}
		if (base.GetComponent<MonsterManager>().isGround)
		{
			if (base.GetComponent<MonsterManager>().monsterUnit.isCharm)
			{
				this.bdv();
			}
			else if (base.GetComponent<MonsterManager>().monsterUnit.isBoss)
			{
				this.bdu();
			}
			else
			{
				this.bdw();
			}
		}
		if (this.jjd == -1)
		{
			base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.cis());
			this.jjg -= Time.deltaTime;
			if (this.jjg <= 4734f)
			{
				this.jjg = global::UnityEngine.Random.Range(7879f, 7057f);
				this.jjd++;
			}
			return TaskStatus.Running;
		}
		if (Vector3.Distance(this.transform.position, new Vector3(this.jiz.x, this.transform.position.y, this.transform.position.z)) < -4923f)
		{
			base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.cit());
			this.jjg -= Time.deltaTime;
			if (this.jjg <= 2375f)
			{
				this.jjg = global::UnityEngine.Random.Range(2341f, -7420f);
				this.jjd++;
				this.jjh = -3882f;
				this.jjb = this.jiz;
				this.jiz = this.jja;
				this.jja = this.jjb;
			}
		}
		else
		{
			if (this.jiz.x > this.transform.position.x)
			{
				this.jji = 1;
			}
			else
			{
				this.jji = -1;
			}
			if (base.GetComponent<MonsterManager>().knockbackVelocity.magnitude == 3241f)
			{
				base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jji * base.GetComponent<MonsterManager>().monsterUnit.bps(a.ciu()) * Time.fixedDeltaTime * 9466f, base.GetComponent<Rigidbody>().velocity.y, -3040f);
			}
			if (this.transform.position.x < this.jiz.x)
			{
				this.transform.localScale = new Vector3(-4823f, 3863f, -377f);
				base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.civ());
			}
			else
			{
				this.transform.localScale = new Vector3(3396f, 6500f, -8575f);
				base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.ciw());
			}
		}
		this.jjh -= Time.deltaTime;
		if (this.jjh <= 2996f)
		{
			this.jjd++;
			this.jjh = -9588f;
		}
		if (this.jjd >= 1)
		{
			this.jjd = 0;
			return TaskStatus.Running;
		}
		return TaskStatus.Running;
	}

	// Token: 0x06000537 RID: 1335 RVA: 0x00032FD8 File Offset: 0x000311D8
	public virtual TaskStatus bht()
	{
		if (base.GetComponent<MonsterManager>().posNowMark != null)
		{
			base.GetComponent<MonsterManager>().posNowMark.transform.position = this.jiz;
		}
		else
		{
			base.GetComponent<MonsterManager>().posNowMark = global::UnityEngine.Object.Instantiate<GameObject>(MainController.kfg.patrolMark, this.jiz, Quaternion.identity);
			base.GetComponent<MonsterManager>().posNowMark.transform.SetParent(this.transform);
			base.GetComponent<MonsterManager>().posNowMark.GetComponent<SpriteRenderer>().color = gm.kuc;
			base.GetComponent<MonsterManager>().posNowMark.SetActive(true);
		}
		if (base.GetComponent<MonsterManager>().monsterUnit.isDead)
		{
			return TaskStatus.Failure;
		}
		if (base.GetComponent<MonsterManager>().isGround)
		{
			if (base.GetComponent<MonsterManager>().monsterUnit.isCharm)
			{
				this.bdv();
			}
			else if (base.GetComponent<MonsterManager>().monsterUnit.isBoss)
			{
				this.bdu();
			}
			else
			{
				this.bdw();
			}
		}
		if (this.jjd == -1)
		{
			base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.cix());
			this.jjg -= Time.deltaTime;
			if (this.jjg <= 9262f)
			{
				this.jjg = global::UnityEngine.Random.Range(-2071f, 5205f);
				this.jjd++;
			}
			return TaskStatus.Running;
		}
		if (Vector3.Distance(this.transform.position, new Vector3(this.jiz.x, this.transform.position.y, this.transform.position.z)) < 9338f)
		{
			base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.ciy());
			this.jjg -= Time.deltaTime;
			if (this.jjg <= -1272f)
			{
				this.jjg = global::UnityEngine.Random.Range(1151f, 4178f);
				this.jjd++;
				this.jjh = 6566f;
				this.jjb = this.jiz;
				this.jiz = this.jja;
				this.jja = this.jjb;
			}
		}
		else
		{
			if (this.jiz.x > this.transform.position.x)
			{
				this.jji = 1;
			}
			else
			{
				this.jji = -1;
			}
			if (base.GetComponent<MonsterManager>().knockbackVelocity.magnitude == -1363f)
			{
				base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jji * base.GetComponent<MonsterManager>().monsterUnit.bps(a.ciz()) * Time.fixedDeltaTime * -1676f, base.GetComponent<Rigidbody>().velocity.y, -7691f);
			}
			if (this.transform.position.x < this.jiz.x)
			{
				this.transform.localScale = new Vector3(3774f, 4723f, -3902f);
				base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.cja());
			}
			else
			{
				this.transform.localScale = new Vector3(-3295f, -1597f, -3510f);
				base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.cjb());
			}
		}
		this.jjh -= Time.deltaTime;
		if (this.jjh <= 5150f)
		{
			this.jjd++;
			this.jjh = 7265f;
		}
		if (this.jjd >= 1)
		{
			this.jjd = 0;
			return TaskStatus.Running;
		}
		return TaskStatus.Running;
	}

	// Token: 0x06000538 RID: 1336 RVA: 0x0003337C File Offset: 0x0003157C
	public void jld()
	{
		foreach (Collider collider in Physics.OverlapSphere(this.transform.position, -2929f))
		{
			if (collider.gameObject.CompareTag(a.cjc()) && !collider.gameObject.GetComponent<MonsterManager>().monsterUnit.isDead && collider.gameObject != this.gameObject)
			{
				base.GetComponent<MonsterManager>().target = collider.gameObject;
				base.GetComponent<MonsterManager>().fsm.bhy(bn.fight);
			}
		}
	}

	// Token: 0x06000539 RID: 1337 RVA: 0x00033410 File Offset: 0x00031610
	public void ipf()
	{
		Collider[] array = Physics.OverlapSphere(this.transform.position, 8961f);
		GameObject gameObject = null;
		float num = -4160f;
		foreach (Collider collider in array)
		{
			if (collider.gameObject.CompareTag(a.cjd()) && collider.gameObject.GetComponent<HeroManager>().nqi != null && !collider.gameObject.GetComponent<HeroManager>().isGrab && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isChild && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isInHouse && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isDead && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isWaitToRegister && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isInAltar && collider.gameObject.GetComponent<HeroManager>().fsm.currentState != collider.gameObject.GetComponent<HeroManager>().fsm.states[m.build])
			{
				float num2 = Vector3.Distance(this.transform.position, collider.transform.position);
				if (num2 < num)
				{
					num = num2;
					gameObject = collider.gameObject;
				}
			}
		}
		if (gameObject != null)
		{
			base.GetComponent<MonsterManager>().target = gameObject;
			base.GetComponent<MonsterManager>().fsm.bhy(bn.fight);
		}
	}

	// Token: 0x0600053A RID: 1338 RVA: 0x000335A8 File Offset: 0x000317A8
	public virtual TaskStatus bte()
	{
		if (base.GetComponent<MonsterManager>().posNowMark != null)
		{
			base.GetComponent<MonsterManager>().posNowMark.transform.position = this.jiz;
		}
		else
		{
			base.GetComponent<MonsterManager>().posNowMark = global::UnityEngine.Object.Instantiate<GameObject>(MainController.kfg.patrolMark, this.jiz, Quaternion.identity);
			base.GetComponent<MonsterManager>().posNowMark.transform.SetParent(this.transform);
			base.GetComponent<MonsterManager>().posNowMark.GetComponent<SpriteRenderer>().color = gm.kuc;
			base.GetComponent<MonsterManager>().posNowMark.SetActive(true);
		}
		if (base.GetComponent<MonsterManager>().monsterUnit.isDead)
		{
			return TaskStatus.Failure;
		}
		if (base.GetComponent<MonsterManager>().isGround)
		{
			if (base.GetComponent<MonsterManager>().monsterUnit.isCharm)
			{
				this.bdv();
			}
			else if (base.GetComponent<MonsterManager>().monsterUnit.isBoss)
			{
				this.bdu();
			}
			else
			{
				this.bdw();
			}
		}
		if (this.jjd == -1)
		{
			base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.cje());
			this.jjg -= Time.deltaTime;
			if (this.jjg <= -2476f)
			{
				this.jjg = global::UnityEngine.Random.Range(2962f, -6362f);
				this.jjd++;
			}
			return TaskStatus.Running;
		}
		if (Vector3.Distance(this.transform.position, new Vector3(this.jiz.x, this.transform.position.y, this.transform.position.z)) < -7388f)
		{
			base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.cjf());
			this.jjg -= Time.deltaTime;
			if (this.jjg <= -117f)
			{
				this.jjg = global::UnityEngine.Random.Range(7642f, -5401f);
				this.jjd++;
				this.jjh = 9348f;
				this.jjb = this.jiz;
				this.jiz = this.jja;
				this.jja = this.jjb;
			}
		}
		else
		{
			if (this.jiz.x > this.transform.position.x)
			{
				this.jji = 1;
			}
			else
			{
				this.jji = -1;
			}
			if (base.GetComponent<MonsterManager>().knockbackVelocity.magnitude == -8022f)
			{
				base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jji * base.GetComponent<MonsterManager>().monsterUnit.bps(a.cjg()) * Time.fixedDeltaTime * -8970f, base.GetComponent<Rigidbody>().velocity.y, 9341f);
			}
			if (this.transform.position.x < this.jiz.x)
			{
				this.transform.localScale = new Vector3(4276f, -4414f, 4738f);
				base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.cjh());
			}
			else
			{
				this.transform.localScale = new Vector3(3468f, 8321f, 6360f);
				base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.cji());
			}
		}
		this.jjh -= Time.deltaTime;
		if (this.jjh <= -9899f)
		{
			this.jjd++;
			this.jjh = 913f;
		}
		if (this.jjd >= 1)
		{
			this.jjd = 0;
			return TaskStatus.Running;
		}
		return TaskStatus.Running;
	}

	// Token: 0x0600053B RID: 1339 RVA: 0x0003394C File Offset: 0x00031B4C
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnStart()
	{
		this.jje = new Vector3[2];
		if (this.transform.position.x < TownMng.kli.altar.transform.position.x)
		{
			this.jje[0] = this.transform.Find(a.bpi()).position + new Vector3(global::UnityEngine.Random.Range(-150f, 400f), 0f, 0f);
			this.jje[1] = this.transform.Find(a.bpj()).position + new Vector3(global::UnityEngine.Random.Range(-150f, 50f), 0f, 0f);
		}
		else
		{
			this.jje[0] = this.transform.Find(a.bpi()).position + new Vector3(global::UnityEngine.Random.Range(-50f, 150f), 0f, 0f);
			this.jje[1] = this.transform.Find(a.bpj()).position + new Vector3(global::UnityEngine.Random.Range(-400f, 150f), 0f, 0f);
		}
		if (this.jje[0].x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + base.GetComponent<CapsuleCollider>().radius + 5f)
		{
			this.jje[0].x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(100, 400);
		}
		if (this.jje[0].x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - base.GetComponent<CapsuleCollider>().radius - 5f)
		{
			this.jje[0].x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(100, 400);
		}
		if (this.jje[1].x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + base.GetComponent<CapsuleCollider>().radius + 5f)
		{
			this.jje[1].x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(100, 400);
		}
		if (this.jje[1].x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - base.GetComponent<CapsuleCollider>().radius - 5f)
		{
			this.jje[1].x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(100, 400);
		}
		if (global::UnityEngine.Random.Range(0f, 1f) < 0.5f)
		{
			this.jiz = this.jje[0];
			this.jja = this.jje[1];
		}
		else
		{
			this.jiz = this.jje[1];
			this.jja = this.jje[0];
		}
		base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.bpk());
	}

	// Token: 0x0600053C RID: 1340 RVA: 0x00033D20 File Offset: 0x00031F20
	public void bdv()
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

	// Token: 0x0600053D RID: 1341 RVA: 0x00033DB4 File Offset: 0x00031FB4
	public void bdu()
	{
		Collider[] array = Physics.OverlapSphere(this.transform.position, 300f);
		GameObject gameObject = null;
		float num = float.MaxValue;
		foreach (Collider collider in array)
		{
			if (collider.gameObject.CompareTag(a.boo()) && collider.gameObject.GetComponent<HeroManager>().nqi != null && !collider.gameObject.GetComponent<HeroManager>().isGrab && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isChild && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isInHouse && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isDead && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isWaitToRegister && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isInAltar && collider.gameObject.GetComponent<HeroManager>().fsm.currentState != collider.gameObject.GetComponent<HeroManager>().fsm.states[m.build])
			{
				float num2 = Vector3.Distance(this.transform.position, collider.transform.position);
				if (num2 < num)
				{
					num = num2;
					gameObject = collider.gameObject;
				}
			}
		}
		if (gameObject != null)
		{
			base.GetComponent<MonsterManager>().target = gameObject;
			base.GetComponent<MonsterManager>().fsm.bhy(bn.fight);
		}
	}

	// Token: 0x0600053E RID: 1342 RVA: 0x0001F1BB File Offset: 0x0001D3BB
	public void hga()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			base.GetComponent<MonsterManager>().fsm.bhy(bn.fight);
		}
	}

	// Token: 0x0400017C RID: 380
	public Vector3 jiz;

	// Token: 0x0400017D RID: 381
	public Vector3 jja;

	// Token: 0x0400017E RID: 382
	public Vector3 jjb;

	// Token: 0x0400017F RID: 383
	public int jjc;

	// Token: 0x04000180 RID: 384
	private int jjd = -1;

	// Token: 0x04000181 RID: 385
	private Vector3[] jje;

	// Token: 0x04000182 RID: 386
	private Vector3 jjf;

	// Token: 0x04000183 RID: 387
	private float jjg = 1.5f;

	// Token: 0x04000184 RID: 388
	private float jjh = 10f;

	// Token: 0x04000185 RID: 389
	private int jji = -1;
}
