using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000037 RID: 55
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTBossflowerPatrol : BehaviorDesigner.Runtime.Tasks.Action
{
	// Token: 0x0600040C RID: 1036 RVA: 0x0001EB28 File Offset: 0x0001CD28
	public void fuk()
	{
		foreach (Collider collider in Physics.OverlapSphere(this.transform.position, 9016f))
		{
			if (collider.gameObject.CompareTag(a.bph()) && !collider.gameObject.GetComponent<MonsterManager>().monsterUnit.isDead && collider.gameObject != this.gameObject)
			{
				base.GetComponent<MonsterManager>().target = collider.gameObject;
				base.GetComponent<MonsterManager>().fsm.bhy(bn.fight);
			}
		}
	}

	// Token: 0x0600040D RID: 1037 RVA: 0x0001EBBC File Offset: 0x0001CDBC
	public void bcx()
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

	// Token: 0x0600040E RID: 1038 RVA: 0x0001ED54 File Offset: 0x0001CF54
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnStart()
	{
		this.jek = new Vector3[2];
		if (this.transform.position.x < TownMng.kli.altar.transform.position.x)
		{
			this.jek[0] = this.transform.Find(a.bpi()).position + new Vector3(global::UnityEngine.Random.Range(-150f, 400f), 0f, 0f);
			this.jek[1] = this.transform.Find(a.bpj()).position + new Vector3(global::UnityEngine.Random.Range(-150f, 50f), 0f, 0f);
		}
		else
		{
			this.jek[0] = this.transform.Find(a.bpi()).position + new Vector3(global::UnityEngine.Random.Range(-50f, 150f), 0f, 0f);
			this.jek[1] = this.transform.Find(a.bpj()).position + new Vector3(global::UnityEngine.Random.Range(-400f, 150f), 0f, 0f);
		}
		if (this.jek[0].x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + base.GetComponent<CapsuleCollider>().radius + 5f)
		{
			this.jek[0].x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(100, 400);
		}
		if (this.jek[0].x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - base.GetComponent<CapsuleCollider>().radius - 5f)
		{
			this.jek[0].x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(100, 400);
		}
		if (this.jek[1].x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + base.GetComponent<CapsuleCollider>().radius + 5f)
		{
			this.jek[1].x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(100, 400);
		}
		if (this.jek[1].x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - base.GetComponent<CapsuleCollider>().radius - 5f)
		{
			this.jek[1].x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(100, 400);
		}
		if (global::UnityEngine.Random.Range(0f, 1f) < 0.5f)
		{
			this.jef = this.jek[0];
			this.jeg = this.jek[1];
		}
		else
		{
			this.jef = this.jek[1];
			this.jeg = this.jek[0];
		}
		base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.bpk());
	}

	// Token: 0x0600040F RID: 1039 RVA: 0x0001F128 File Offset: 0x0001D328
	public void del()
	{
		foreach (Collider collider in Physics.OverlapSphere(this.transform.position, -5369f))
		{
			if (collider.gameObject.CompareTag(a.bpl()) && !collider.gameObject.GetComponent<MonsterManager>().monsterUnit.isDead && collider.gameObject != this.gameObject)
			{
				base.GetComponent<MonsterManager>().target = collider.gameObject;
				base.GetComponent<MonsterManager>().fsm.bhy(bn.fight);
			}
		}
	}

	// Token: 0x06000410 RID: 1040 RVA: 0x0001F1BB File Offset: 0x0001D3BB
	public void bcz()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			base.GetComponent<MonsterManager>().fsm.bhy(bn.fight);
		}
	}

	// Token: 0x06000411 RID: 1041 RVA: 0x0001F1E4 File Offset: 0x0001D3E4
	public virtual TaskStatus exy()
	{
		if (base.GetComponent<MonsterManager>().posNowMark != null)
		{
			base.GetComponent<MonsterManager>().posNowMark.transform.position = this.jef;
		}
		else
		{
			base.GetComponent<MonsterManager>().posNowMark = global::UnityEngine.Object.Instantiate<GameObject>(MainController.kfg.patrolMark, this.jef, Quaternion.identity);
			base.GetComponent<MonsterManager>().posNowMark.transform.SetParent(this.transform);
			base.GetComponent<MonsterManager>().posNowMark.GetComponent<SpriteRenderer>().color = gm.kuc;
			base.GetComponent<MonsterManager>().posNowMark.SetActive(true);
		}
		if (base.GetComponent<MonsterManager>().monsterUnit.isDead)
		{
			return TaskStatus.Failure;
		}
		if (base.GetComponent<MonsterManager>().isGround && base.GetComponent<MonsterManager>().target == null)
		{
			this.bcx();
		}
		if (this.jej == -1)
		{
			base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.bpm());
			this.jem -= Time.deltaTime;
			if (this.jem <= -9870f)
			{
				this.jem = global::UnityEngine.Random.Range(7302f, 8519f);
				this.jej++;
			}
			return TaskStatus.Running;
		}
		if (Vector3.Distance(this.transform.position, new Vector3(this.jef.x, this.transform.position.y, this.transform.position.z)) < -233f)
		{
			base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.bpn());
			this.jem -= Time.deltaTime;
			if (this.jem <= 5734f)
			{
				this.jem = global::UnityEngine.Random.Range(-2632f, -8685f);
				this.jej++;
				this.jen = 4620f;
				this.jeh = this.jef;
				this.jef = this.jeg;
				this.jeg = this.jeh;
			}
		}
		else
		{
			if (this.jef.x > this.transform.position.x)
			{
				this.jeo = 1;
			}
			else
			{
				this.jeo = -1;
			}
			base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jeo * base.GetComponent<MonsterManager>().monsterUnit.bps(a.bpo()) * Time.fixedDeltaTime * -5628f, base.GetComponent<Rigidbody>().velocity.y, 8195f);
			if (this.transform.position.x < this.jef.x)
			{
				this.transform.localScale = new Vector3(6773f, -1187f, -6614f);
				base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.bpp());
			}
			else
			{
				this.transform.localScale = new Vector3(-9554f, -3642f, -6959f);
				base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.bpq());
			}
		}
		this.jen -= Time.deltaTime;
		if (this.jen <= 360f)
		{
			this.jej++;
			this.jen = 4834f;
		}
		if (this.jej >= 1)
		{
			this.jej = 0;
			return TaskStatus.Running;
		}
		return TaskStatus.Running;
	}

	// Token: 0x06000412 RID: 1042 RVA: 0x0001F550 File Offset: 0x0001D750
	public void iiv()
	{
		foreach (Collider collider in Physics.OverlapSphere(this.transform.position, -5666f))
		{
			if (collider.gameObject.CompareTag(a.bpr()) && !collider.gameObject.GetComponent<MonsterManager>().monsterUnit.isDead && collider.gameObject != this.gameObject)
			{
				base.GetComponent<MonsterManager>().target = collider.gameObject;
				base.GetComponent<MonsterManager>().fsm.bhy(bn.fight);
			}
		}
	}

	// Token: 0x06000413 RID: 1043 RVA: 0x0001F5E4 File Offset: 0x0001D7E4
	public void ebp()
	{
		Collider[] array = Physics.OverlapSphere(this.transform.position, 4180f);
		GameObject gameObject = null;
		float num = -3058f;
		foreach (Collider collider in array)
		{
			if (collider.gameObject.CompareTag(a.bps()) && collider.gameObject.GetComponent<HeroManager>().nqi != null && !collider.gameObject.GetComponent<HeroManager>().isGrab && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isChild && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isInHouse && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isDead && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isWaitToRegister && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isInAltar && collider.gameObject.GetComponent<HeroManager>().fsm.currentState != collider.gameObject.GetComponent<HeroManager>().fsm.states[m.build])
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

	// Token: 0x06000414 RID: 1044 RVA: 0x0001F77C File Offset: 0x0001D97C
	public void ckb()
	{
		Collider[] array = Physics.OverlapSphere(this.transform.position, -3421f);
		GameObject gameObject = null;
		float num = 5822f;
		foreach (Collider collider in array)
		{
			if (collider.gameObject.CompareTag(a.bpt()) && collider.gameObject.GetComponent<HeroManager>().nqi != null && !collider.gameObject.GetComponent<HeroManager>().isGrab && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isChild && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isInHouse && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isDead && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isWaitToRegister && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isInAltar && collider.gameObject.GetComponent<HeroManager>().fsm.currentState != collider.gameObject.GetComponent<HeroManager>().fsm.states[m.build])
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

	// Token: 0x06000415 RID: 1045 RVA: 0x0001F914 File Offset: 0x0001DB14
	public void bcy()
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

	// Token: 0x06000416 RID: 1046 RVA: 0x0001F9A8 File Offset: 0x0001DBA8
	public void jmi()
	{
		foreach (Collider collider in Physics.OverlapSphere(this.transform.position, 9092f))
		{
			if (collider.gameObject.CompareTag(a.bpv()) && !collider.gameObject.GetComponent<MonsterManager>().monsterUnit.isDead && collider.gameObject != this.gameObject)
			{
				base.GetComponent<MonsterManager>().target = collider.gameObject;
				base.GetComponent<MonsterManager>().fsm.bhy(bn.fight);
			}
		}
	}

	// Token: 0x06000417 RID: 1047 RVA: 0x0001FA3C File Offset: 0x0001DC3C
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		if (base.GetComponent<MonsterManager>().posNowMark != null)
		{
			base.GetComponent<MonsterManager>().posNowMark.transform.position = this.jef;
		}
		else
		{
			base.GetComponent<MonsterManager>().posNowMark = global::UnityEngine.Object.Instantiate<GameObject>(MainController.kfg.patrolMark, this.jef, Quaternion.identity);
			base.GetComponent<MonsterManager>().posNowMark.transform.SetParent(this.transform);
			base.GetComponent<MonsterManager>().posNowMark.GetComponent<SpriteRenderer>().color = gm.kuc;
			base.GetComponent<MonsterManager>().posNowMark.SetActive(true);
		}
		if (base.GetComponent<MonsterManager>().monsterUnit.isDead)
		{
			return TaskStatus.Failure;
		}
		if (base.GetComponent<MonsterManager>().isGround && base.GetComponent<MonsterManager>().target == null)
		{
			this.bcx();
		}
		if (this.jej == -1)
		{
			base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.bpw());
			this.jem -= Time.deltaTime;
			if (this.jem <= 0f)
			{
				this.jem = global::UnityEngine.Random.Range(1f, 2f);
				this.jej++;
			}
			return TaskStatus.Running;
		}
		if (Vector3.Distance(this.transform.position, new Vector3(this.jef.x, this.transform.position.y, this.transform.position.z)) < 5f)
		{
			base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.bpw());
			this.jem -= Time.deltaTime;
			if (this.jem <= 0f)
			{
				this.jem = global::UnityEngine.Random.Range(1f, 2f);
				this.jej++;
				this.jen = 10f;
				this.jeh = this.jef;
				this.jef = this.jeg;
				this.jeg = this.jeh;
			}
		}
		else
		{
			if (this.jef.x > this.transform.position.x)
			{
				this.jeo = 1;
			}
			else
			{
				this.jeo = -1;
			}
			base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jeo * base.GetComponent<MonsterManager>().monsterUnit.bps(a.le()) * Time.fixedDeltaTime * 450f, base.GetComponent<Rigidbody>().velocity.y, 0f);
			if (this.transform.position.x < this.jef.x)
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
		this.jen -= Time.deltaTime;
		if (this.jen <= 0f)
		{
			this.jej++;
			this.jen = 10f;
		}
		if (this.jej >= 1)
		{
			this.jej = 0;
			return TaskStatus.Running;
		}
		return TaskStatus.Running;
	}

	// Token: 0x06000418 RID: 1048 RVA: 0x0001FDA8 File Offset: 0x0001DFA8
	public void ktn()
	{
		Collider[] array = Physics.OverlapSphere(this.transform.position, -4836f);
		GameObject gameObject = null;
		float num = -1957f;
		foreach (Collider collider in array)
		{
			if (collider.gameObject.CompareTag(a.bpx()) && collider.gameObject.GetComponent<HeroManager>().nqi != null && !collider.gameObject.GetComponent<HeroManager>().isGrab && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isChild && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isInHouse && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isDead && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isWaitToRegister && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isInAltar && collider.gameObject.GetComponent<HeroManager>().fsm.currentState != collider.gameObject.GetComponent<HeroManager>().fsm.states[m.build])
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

	// Token: 0x040000FE RID: 254
	public Vector3 jef;

	// Token: 0x040000FF RID: 255
	public Vector3 jeg;

	// Token: 0x04000100 RID: 256
	public Vector3 jeh;

	// Token: 0x04000101 RID: 257
	public int jei;

	// Token: 0x04000102 RID: 258
	private int jej = -1;

	// Token: 0x04000103 RID: 259
	private Vector3[] jek;

	// Token: 0x04000104 RID: 260
	private Vector3 jel;

	// Token: 0x04000105 RID: 261
	private float jem = 1.5f;

	// Token: 0x04000106 RID: 262
	private float jen = 10f;

	// Token: 0x04000107 RID: 263
	private int jeo = -1;
}
