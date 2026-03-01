using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200003B RID: 59
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTBossVampirePatrol : BehaviorDesigner.Runtime.Tasks.Action
{
	// Token: 0x06000431 RID: 1073 RVA: 0x000212CC File Offset: 0x0001F4CC
	public void ocz()
	{
		foreach (Collider collider in Physics.OverlapSphere(this.transform.position, -9143f))
		{
			if (collider.gameObject.CompareTag(a.bre()) && !collider.gameObject.GetComponent<MonsterManager>().monsterUnit.isDead && collider.gameObject != this.gameObject)
			{
				base.GetComponent<MonsterManager>().target = collider.gameObject;
				base.GetComponent<MonsterManager>().fsm.bhy(bn.fight);
			}
		}
	}

	// Token: 0x06000432 RID: 1074 RVA: 0x00021360 File Offset: 0x0001F560
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnStart()
	{
		this.jfe = new Vector3[2];
		if (this.transform.position.x < TownMng.kli.altar.transform.position.x)
		{
			this.jfe[0] = this.transform.Find(a.bpi()).position + new Vector3(global::UnityEngine.Random.Range(-150f, 400f), 0f, 0f);
			this.jfe[1] = this.transform.Find(a.bpj()).position + new Vector3(global::UnityEngine.Random.Range(-150f, 50f), 0f, 0f);
		}
		else
		{
			this.jfe[0] = this.transform.Find(a.bpi()).position + new Vector3(global::UnityEngine.Random.Range(-50f, 150f), 0f, 0f);
			this.jfe[1] = this.transform.Find(a.bpj()).position + new Vector3(global::UnityEngine.Random.Range(-400f, 150f), 0f, 0f);
		}
		if (this.jfe[0].x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + base.GetComponent<CapsuleCollider>().radius + 5f)
		{
			this.jfe[0].x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(100, 400);
		}
		if (this.jfe[0].x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - base.GetComponent<CapsuleCollider>().radius - 5f)
		{
			this.jfe[0].x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(100, 400);
		}
		if (this.jfe[1].x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + base.GetComponent<CapsuleCollider>().radius + 5f)
		{
			this.jfe[1].x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(100, 400);
		}
		if (this.jfe[1].x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - base.GetComponent<CapsuleCollider>().radius - 5f)
		{
			this.jfe[1].x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(100, 400);
		}
		if (global::UnityEngine.Random.Range(0f, 1f) < 0.5f)
		{
			this.jez = this.jfe[0];
			this.jfa = this.jfe[1];
		}
		else
		{
			this.jez = this.jfe[1];
			this.jfa = this.jfe[0];
		}
		base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.bpk());
	}

	// Token: 0x06000433 RID: 1075 RVA: 0x0001F1BB File Offset: 0x0001D3BB
	public void hmh()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			base.GetComponent<MonsterManager>().fsm.bhy(bn.fight);
		}
	}

	// Token: 0x06000434 RID: 1076 RVA: 0x00021734 File Offset: 0x0001F934
	public virtual void ekm()
	{
		this.jfe = new Vector3[2];
		if (this.transform.position.x < TownMng.kli.altar.transform.position.x)
		{
			this.jfe[0] = this.transform.Find(a.brf()).position + new Vector3(global::UnityEngine.Random.Range(554f, -5707f), -2987f, 4448f);
			this.jfe[1] = this.transform.Find(a.brg()).position + new Vector3(global::UnityEngine.Random.Range(-2663f, 6161f), -4551f, 6208f);
		}
		else
		{
			this.jfe[0] = this.transform.Find(a.brh()).position + new Vector3(global::UnityEngine.Random.Range(6209f, -6002f), -5434f, -5196f);
			this.jfe[1] = this.transform.Find(a.bri()).position + new Vector3(global::UnityEngine.Random.Range(94f, 7290f), 3466f, 8197f);
		}
		if (this.jfe[0].x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + base.GetComponent<CapsuleCollider>().radius + 8723f)
		{
			this.jfe[0].x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(38, -59);
		}
		if (this.jfe[0].x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - base.GetComponent<CapsuleCollider>().radius - 4056f)
		{
			this.jfe[0].x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(-75, 95);
		}
		if (this.jfe[1].x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + base.GetComponent<CapsuleCollider>().radius + -5195f)
		{
			this.jfe[1].x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(-15, -52);
		}
		if (this.jfe[1].x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - base.GetComponent<CapsuleCollider>().radius - -7763f)
		{
			this.jfe[1].x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(69, -95);
		}
		if (global::UnityEngine.Random.Range(7452f, -9173f) < -7206f)
		{
			this.jez = this.jfe[0];
			this.jfa = this.jfe[1];
		}
		else
		{
			this.jez = this.jfe[1];
			this.jfa = this.jfe[0];
		}
		base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.brj());
	}

	// Token: 0x06000435 RID: 1077 RVA: 0x00021AFC File Offset: 0x0001FCFC
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		if (base.GetComponent<MonsterManager>().posNowMark != null)
		{
			base.GetComponent<MonsterManager>().posNowMark.transform.position = this.jez;
		}
		else
		{
			base.GetComponent<MonsterManager>().posNowMark = global::UnityEngine.Object.Instantiate<GameObject>(MainController.kfg.patrolMark, this.jez, Quaternion.identity);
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
				this.bdh();
			}
			else if (base.GetComponent<MonsterManager>().monsterUnit.isBoss)
			{
				this.bdg();
			}
			else
			{
				this.bdi();
			}
		}
		if (this.jfd == -1)
		{
			base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.bpw());
			this.jfg -= Time.deltaTime;
			if (this.jfg <= 0f)
			{
				this.jfg = global::UnityEngine.Random.Range(1f, 2f);
				this.jfd++;
			}
			return TaskStatus.Running;
		}
		if (Vector3.Distance(this.transform.position, new Vector3(this.jez.x, this.transform.position.y, this.transform.position.z)) < 5f)
		{
			base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.bpw());
			this.jfg -= Time.deltaTime;
			if (this.jfg <= 0f)
			{
				this.jfg = global::UnityEngine.Random.Range(1f, 2f);
				this.jfd++;
				this.jfh = 10f;
				this.jfb = this.jez;
				this.jez = this.jfa;
				this.jfa = this.jfb;
			}
		}
		else
		{
			if (this.jez.x > this.transform.position.x)
			{
				this.jfi = 1;
			}
			else
			{
				this.jfi = -1;
			}
			base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jfi * base.GetComponent<MonsterManager>().monsterUnit.bps(a.le()) * Time.fixedDeltaTime * 450f, base.GetComponent<Rigidbody>().velocity.y, 0f);
			if (this.transform.position.x < this.jez.x)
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
		this.jfh -= Time.deltaTime;
		if (this.jfh <= 0f)
		{
			this.jfd++;
			this.jfh = 10f;
		}
		if (this.jfd >= 1)
		{
			this.jfd = 0;
			return TaskStatus.Running;
		}
		return TaskStatus.Running;
	}

	// Token: 0x06000436 RID: 1078 RVA: 0x00021E88 File Offset: 0x00020088
	public void bdg()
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

	// Token: 0x06000437 RID: 1079 RVA: 0x00022020 File Offset: 0x00020220
	public void kzn()
	{
		foreach (Collider collider in Physics.OverlapSphere(this.transform.position, 2584f))
		{
			if (collider.gameObject.CompareTag(a.brk()) && !collider.gameObject.GetComponent<MonsterManager>().monsterUnit.isDead && collider.gameObject != this.gameObject)
			{
				base.GetComponent<MonsterManager>().target = collider.gameObject;
				base.GetComponent<MonsterManager>().fsm.bhy(bn.fight);
			}
		}
	}

	// Token: 0x06000438 RID: 1080 RVA: 0x000220B4 File Offset: 0x000202B4
	public void bdh()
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

	// Token: 0x0600043A RID: 1082 RVA: 0x0001F1BB File Offset: 0x0001D3BB
	public void bdi()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			base.GetComponent<MonsterManager>().fsm.bhy(bn.fight);
		}
	}

	// Token: 0x0600043B RID: 1083 RVA: 0x00022174 File Offset: 0x00020374
	public void lvi()
	{
		foreach (Collider collider in Physics.OverlapSphere(this.transform.position, 6209f))
		{
			if (collider.gameObject.CompareTag(a.brl()) && !collider.gameObject.GetComponent<MonsterManager>().monsterUnit.isDead && collider.gameObject != this.gameObject)
			{
				base.GetComponent<MonsterManager>().target = collider.gameObject;
				base.GetComponent<MonsterManager>().fsm.bhy(bn.fight);
			}
		}
	}

	// Token: 0x0600043C RID: 1084 RVA: 0x0001F1BB File Offset: 0x0001D3BB
	public void gfh()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			base.GetComponent<MonsterManager>().fsm.bhy(bn.fight);
		}
	}

	// Token: 0x0600043D RID: 1085 RVA: 0x00022208 File Offset: 0x00020408
	public virtual void otr()
	{
		this.jfe = new Vector3[2];
		if (this.transform.position.x < TownMng.kli.altar.transform.position.x)
		{
			this.jfe[0] = this.transform.Find(a.brm()).position + new Vector3(global::UnityEngine.Random.Range(7505f, -5507f), 2263f, 4474f);
			this.jfe[1] = this.transform.Find(a.brn()).position + new Vector3(global::UnityEngine.Random.Range(7687f, -3226f), 3716f, 5704f);
		}
		else
		{
			this.jfe[0] = this.transform.Find(a.bro()).position + new Vector3(global::UnityEngine.Random.Range(-5015f, -2432f), 2500f, -4605f);
			this.jfe[1] = this.transform.Find(a.brp()).position + new Vector3(global::UnityEngine.Random.Range(406f, 1f), -4557f, 8735f);
		}
		if (this.jfe[0].x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + base.GetComponent<CapsuleCollider>().radius + 1195f)
		{
			this.jfe[0].x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(40, -90);
		}
		if (this.jfe[0].x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - base.GetComponent<CapsuleCollider>().radius - 7767f)
		{
			this.jfe[0].x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(35, -87);
		}
		if (this.jfe[1].x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + base.GetComponent<CapsuleCollider>().radius + 1677f)
		{
			this.jfe[1].x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(90, -51);
		}
		if (this.jfe[1].x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - base.GetComponent<CapsuleCollider>().radius - -400f)
		{
			this.jfe[1].x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(57, -94);
		}
		if (global::UnityEngine.Random.Range(8472f, 2630f) < -1222f)
		{
			this.jez = this.jfe[0];
			this.jfa = this.jfe[1];
		}
		else
		{
			this.jez = this.jfe[1];
			this.jfa = this.jfe[0];
		}
		base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.brq());
	}

	// Token: 0x04000112 RID: 274
	public Vector3 jez;

	// Token: 0x04000113 RID: 275
	public Vector3 jfa;

	// Token: 0x04000114 RID: 276
	public Vector3 jfb;

	// Token: 0x04000115 RID: 277
	public int jfc;

	// Token: 0x04000116 RID: 278
	private int jfd = -1;

	// Token: 0x04000117 RID: 279
	private Vector3[] jfe;

	// Token: 0x04000118 RID: 280
	private Vector3 jff;

	// Token: 0x04000119 RID: 281
	private float jfg = 1.5f;

	// Token: 0x0400011A RID: 282
	private float jfh = 10f;

	// Token: 0x0400011B RID: 283
	private int jfi = -1;
}
