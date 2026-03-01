using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000058 RID: 88
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTMonsterPatrol_theif : BehaviorDesigner.Runtime.Tasks.Action
{
	// Token: 0x0600053F RID: 1343 RVA: 0x00033F4C File Offset: 0x0003214C
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		if (base.GetComponent<MonsterManager>().posNowMark != null)
		{
			base.GetComponent<MonsterManager>().posNowMark.transform.position = this.jjj;
		}
		else
		{
			base.GetComponent<MonsterManager>().posNowMark = global::UnityEngine.Object.Instantiate<GameObject>(MainController.kfg.patrolMark, this.jjj, Quaternion.identity);
			base.GetComponent<MonsterManager>().posNowMark.transform.SetParent(this.transform);
			base.GetComponent<MonsterManager>().posNowMark.GetComponent<SpriteRenderer>().color = gm.kuc;
			base.GetComponent<MonsterManager>().posNowMark.SetActive(true);
		}
		if (base.GetComponent<MonsterManager>().monsterUnit.isDead)
		{
			return TaskStatus.Failure;
		}
		this.bdz();
		base.GetComponent<MonsterTheif>().patrolTimer += Time.deltaTime;
		if (base.GetComponent<MonsterTheif>().patrolTimer >= base.GetComponent<MonsterTheif>().patrol_time)
		{
			this.bdy();
			base.GetComponent<MonsterTheif>().patrolTimer = 0f;
			return TaskStatus.Running;
		}
		if (this.jjn == -1)
		{
			base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.bpw());
			this.jjq -= Time.deltaTime;
			if (this.jjq <= 0f)
			{
				this.jjq = global::UnityEngine.Random.Range(1f, 2f);
				this.jjn++;
			}
			return TaskStatus.Running;
		}
		if (Vector3.Distance(this.transform.position, new Vector3(this.jjj.x, this.transform.position.y, this.transform.position.z)) < 5f)
		{
			base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.bpw());
			this.jjq -= Time.deltaTime;
			if (this.jjq <= 0f)
			{
				this.jjq = global::UnityEngine.Random.Range(1f, 2f);
				this.jjn++;
				this.jjr = 10f;
				this.jjl = this.jjj;
				this.jjj = this.jjk;
				this.jjk = this.jjl;
			}
		}
		else
		{
			if (this.jjj.x > this.transform.position.x)
			{
				this.jjs = 1;
			}
			else
			{
				this.jjs = -1;
			}
			if (base.GetComponent<MonsterManager>().knockbackVelocity.magnitude == 0f)
			{
				base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jjs * base.GetComponent<MonsterManager>().monsterUnit.bps(a.le()) * Time.fixedDeltaTime * 450f, base.GetComponent<Rigidbody>().velocity.y, 0f);
			}
			if (this.transform.position.x < this.jjj.x)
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
		this.jjr -= Time.deltaTime;
		if (this.jjr <= 0f)
		{
			this.jjn++;
			this.jjr = 10f;
		}
		if (this.jjn >= 1)
		{
			this.jjn = 0;
			return TaskStatus.Running;
		}
		return TaskStatus.Running;
	}

	// Token: 0x06000540 RID: 1344 RVA: 0x000342F4 File Offset: 0x000324F4
	public virtual TaskStatus grg()
	{
		if (base.GetComponent<MonsterManager>().posNowMark != null)
		{
			base.GetComponent<MonsterManager>().posNowMark.transform.position = this.jjj;
		}
		else
		{
			base.GetComponent<MonsterManager>().posNowMark = global::UnityEngine.Object.Instantiate<GameObject>(MainController.kfg.patrolMark, this.jjj, Quaternion.identity);
			base.GetComponent<MonsterManager>().posNowMark.transform.SetParent(this.transform);
			base.GetComponent<MonsterManager>().posNowMark.GetComponent<SpriteRenderer>().color = gm.kuc;
			base.GetComponent<MonsterManager>().posNowMark.SetActive(true);
		}
		if (base.GetComponent<MonsterManager>().monsterUnit.isDead)
		{
			return TaskStatus.Failure;
		}
		this.bdz();
		base.GetComponent<MonsterTheif>().patrolTimer += Time.deltaTime;
		if (base.GetComponent<MonsterTheif>().patrolTimer >= base.GetComponent<MonsterTheif>().patrol_time)
		{
			this.bdy();
			base.GetComponent<MonsterTheif>().patrolTimer = -5770f;
			return TaskStatus.Running;
		}
		if (this.jjn == -1)
		{
			base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.cjj());
			this.jjq -= Time.deltaTime;
			if (this.jjq <= 2887f)
			{
				this.jjq = global::UnityEngine.Random.Range(-7848f, -8897f);
				this.jjn++;
			}
			return TaskStatus.Running;
		}
		if (Vector3.Distance(this.transform.position, new Vector3(this.jjj.x, this.transform.position.y, this.transform.position.z)) < -6391f)
		{
			base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.cjk());
			this.jjq -= Time.deltaTime;
			if (this.jjq <= 5501f)
			{
				this.jjq = global::UnityEngine.Random.Range(-663f, 5803f);
				this.jjn++;
				this.jjr = 6552f;
				this.jjl = this.jjj;
				this.jjj = this.jjk;
				this.jjk = this.jjl;
			}
		}
		else
		{
			if (this.jjj.x > this.transform.position.x)
			{
				this.jjs = 1;
			}
			else
			{
				this.jjs = -1;
			}
			if (base.GetComponent<MonsterManager>().knockbackVelocity.magnitude == -8164f)
			{
				base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jjs * base.GetComponent<MonsterManager>().monsterUnit.bps(a.cjl()) * Time.fixedDeltaTime * 9539f, base.GetComponent<Rigidbody>().velocity.y, 3568f);
			}
			if (this.transform.position.x < this.jjj.x)
			{
				this.transform.localScale = new Vector3(-3480f, -7706f, -2351f);
				base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.cjm());
			}
			else
			{
				this.transform.localScale = new Vector3(-2226f, 5619f, 6848f);
				base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.cjn());
			}
		}
		this.jjr -= Time.deltaTime;
		if (this.jjr <= 2846f)
		{
			this.jjn++;
			this.jjr = -4829f;
		}
		if (this.jjn >= 1)
		{
			this.jjn = 0;
			return TaskStatus.Running;
		}
		return TaskStatus.Running;
	}

	// Token: 0x06000541 RID: 1345 RVA: 0x0003469C File Offset: 0x0003289C
	private void bdx()
	{
		GameObject gameObject = null;
		float num = float.MaxValue;
		foreach (GameObject gameObject2 in TownMng.kli.buildings)
		{
			if (gameObject2.GetComponent<BuildingController>().buildingUnit.tax > 0)
			{
				float num2 = Vector3.Distance(this.transform.position, gameObject2.transform.position);
				if (num2 < num)
				{
					num = num2;
					gameObject = gameObject2;
				}
			}
		}
		if (gameObject != null)
		{
			base.GetComponent<MonsterManager>().target = gameObject;
			base.GetComponent<CapsuleCollider>().excludeLayers = 768;
			base.GetComponent<MonsterManager>().fsm.bhy(bn.fight);
			return;
		}
		base.GetComponent<MonsterManager>().fsm.bhy(bn.patrol);
	}

	// Token: 0x06000542 RID: 1346 RVA: 0x0003477C File Offset: 0x0003297C
	public virtual void lol()
	{
		this.jjo = new Vector3[2];
		if (this.transform.position.x < TownMng.kli.altar.transform.position.x)
		{
			this.jjo[0] = this.transform.Find(a.cjo()).position + new Vector3(global::UnityEngine.Random.Range(-8770f, -2342f), -3002f, -8450f);
			this.jjo[1] = this.transform.Find(a.cjp()).position + new Vector3(global::UnityEngine.Random.Range(3678f, 5478f), -2696f, 7046f);
		}
		else
		{
			this.jjo[0] = this.transform.Find(a.cjq()).position + new Vector3(global::UnityEngine.Random.Range(5779f, -7862f), -52f, 1241f);
			this.jjo[1] = this.transform.Find(a.cjr()).position + new Vector3(global::UnityEngine.Random.Range(3566f, -4318f), -3577f, -4457f);
		}
		if (this.jjo[0].x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + base.GetComponent<CapsuleCollider>().radius + -9176f)
		{
			this.jjo[0].x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(-3, -2);
		}
		if (this.jjo[0].x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - base.GetComponent<CapsuleCollider>().radius - 6109f)
		{
			this.jjo[0].x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(-94, -6);
		}
		if (this.jjo[1].x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + base.GetComponent<CapsuleCollider>().radius + 9819f)
		{
			this.jjo[1].x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(-36, -44);
		}
		if (this.jjo[1].x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - base.GetComponent<CapsuleCollider>().radius - 1462f)
		{
			this.jjo[1].x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(-85, 42);
		}
		if (global::UnityEngine.Random.Range(-7352f, 2378f) < -6967f)
		{
			this.jjj = this.jjo[0];
			this.jjk = this.jjo[1];
		}
		else
		{
			this.jjj = this.jjo[1];
			this.jjk = this.jjo[0];
		}
		base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.cjs());
	}

	// Token: 0x06000543 RID: 1347 RVA: 0x00034B44 File Offset: 0x00032D44
	public void bdz()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			this.jjt = FXController.ntt.chc(FXController.ntt.fx_run_smoke, this.transform);
			global::UnityEngine.Object.Destroy(this.jjt, 2f);
			base.GetComponent<CapsuleCollider>().excludeLayers = 768;
			base.GetComponent<MonsterManager>().fsm.bhy(bn.escape);
		}
	}

	// Token: 0x06000545 RID: 1349 RVA: 0x00034BE8 File Offset: 0x00032DE8
	public virtual void hns()
	{
		this.jjo = new Vector3[2];
		if (this.transform.position.x < TownMng.kli.altar.transform.position.x)
		{
			this.jjo[0] = this.transform.Find(a.cjt()).position + new Vector3(global::UnityEngine.Random.Range(2897f, 8680f), 48f, 8321f);
			this.jjo[1] = this.transform.Find(a.cju()).position + new Vector3(global::UnityEngine.Random.Range(-497f, -9391f), -5143f, -1825f);
		}
		else
		{
			this.jjo[0] = this.transform.Find(a.cjv()).position + new Vector3(global::UnityEngine.Random.Range(-4739f, -1089f), 975f, -6942f);
			this.jjo[1] = this.transform.Find(a.cjw()).position + new Vector3(global::UnityEngine.Random.Range(4882f, 8140f), -3784f, -6887f);
		}
		if (this.jjo[0].x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + base.GetComponent<CapsuleCollider>().radius + -1869f)
		{
			this.jjo[0].x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(-63, 13);
		}
		if (this.jjo[0].x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - base.GetComponent<CapsuleCollider>().radius - 4499f)
		{
			this.jjo[0].x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(15, -65);
		}
		if (this.jjo[1].x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + base.GetComponent<CapsuleCollider>().radius + -4491f)
		{
			this.jjo[1].x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(-97, -20);
		}
		if (this.jjo[1].x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - base.GetComponent<CapsuleCollider>().radius - -6891f)
		{
			this.jjo[1].x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(15, -93);
		}
		if (global::UnityEngine.Random.Range(-7665f, 5802f) < -1771f)
		{
			this.jjj = this.jjo[0];
			this.jjk = this.jjo[1];
		}
		else
		{
			this.jjj = this.jjo[1];
			this.jjk = this.jjo[0];
		}
		base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.cjx());
	}

	// Token: 0x06000546 RID: 1350 RVA: 0x00034FB0 File Offset: 0x000331B0
	private void bdy()
	{
		GameObject gameObject = null;
		float num = 0f;
		foreach (GameObject gameObject2 in TownMng.kli.buildings)
		{
			BuildingController component = gameObject2.GetComponent<BuildingController>();
			if (component.buildingUnit.tax > 0 && component.buildingUnit.npo > 0)
			{
				float num2 = (float)component.buildingUnit.tax / (float)component.buildingUnit.npo;
				if (num2 > num)
				{
					num = num2;
					gameObject = gameObject2;
				}
			}
		}
		if (gameObject != null)
		{
			base.GetComponent<MonsterManager>().target = gameObject;
			base.GetComponent<CapsuleCollider>().excludeLayers = 768;
			base.GetComponent<MonsterManager>().fsm.bhy(bn.fight);
			return;
		}
		base.GetComponent<MonsterManager>().fsm.bhy(bn.patrol);
	}

	// Token: 0x06000547 RID: 1351 RVA: 0x000350A4 File Offset: 0x000332A4
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnStart()
	{
		this.jjo = new Vector3[2];
		if (this.transform.position.x < TownMng.kli.altar.transform.position.x)
		{
			this.jjo[0] = this.transform.Find(a.bpi()).position + new Vector3(global::UnityEngine.Random.Range(-150f, 400f), 0f, 0f);
			this.jjo[1] = this.transform.Find(a.bpj()).position + new Vector3(global::UnityEngine.Random.Range(-150f, 50f), 0f, 0f);
		}
		else
		{
			this.jjo[0] = this.transform.Find(a.bpi()).position + new Vector3(global::UnityEngine.Random.Range(-50f, 150f), 0f, 0f);
			this.jjo[1] = this.transform.Find(a.bpj()).position + new Vector3(global::UnityEngine.Random.Range(-400f, 150f), 0f, 0f);
		}
		if (this.jjo[0].x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + base.GetComponent<CapsuleCollider>().radius + 5f)
		{
			this.jjo[0].x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(100, 400);
		}
		if (this.jjo[0].x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - base.GetComponent<CapsuleCollider>().radius - 5f)
		{
			this.jjo[0].x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(100, 400);
		}
		if (this.jjo[1].x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + base.GetComponent<CapsuleCollider>().radius + 5f)
		{
			this.jjo[1].x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(100, 400);
		}
		if (this.jjo[1].x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - base.GetComponent<CapsuleCollider>().radius - 5f)
		{
			this.jjo[1].x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(100, 400);
		}
		if (global::UnityEngine.Random.Range(0f, 1f) < 0.5f)
		{
			this.jjj = this.jjo[0];
			this.jjk = this.jjo[1];
		}
		else
		{
			this.jjj = this.jjo[1];
			this.jjk = this.jjo[0];
		}
		base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.bpk());
	}

	// Token: 0x06000548 RID: 1352 RVA: 0x00035478 File Offset: 0x00033678
	private void gec()
	{
		GameObject gameObject = null;
		float num = -2191f;
		foreach (GameObject gameObject2 in TownMng.kli.buildings)
		{
			BuildingController component = gameObject2.GetComponent<BuildingController>();
			if (component.buildingUnit.tax > 0 && component.buildingUnit.npo > 0)
			{
				float num2 = (float)component.buildingUnit.tax / (float)component.buildingUnit.npo;
				if (num2 > num)
				{
					num = num2;
					gameObject = gameObject2;
				}
			}
		}
		if (gameObject != null)
		{
			base.GetComponent<MonsterManager>().target = gameObject;
			base.GetComponent<CapsuleCollider>().excludeLayers = 51;
			base.GetComponent<MonsterManager>().fsm.bhy(bn.fight);
			return;
		}
		base.GetComponent<MonsterManager>().fsm.bhy(bn.patrol);
	}

	// Token: 0x06000549 RID: 1353 RVA: 0x00035568 File Offset: 0x00033768
	public virtual TaskStatus hfd()
	{
		if (base.GetComponent<MonsterManager>().posNowMark != null)
		{
			base.GetComponent<MonsterManager>().posNowMark.transform.position = this.jjj;
		}
		else
		{
			base.GetComponent<MonsterManager>().posNowMark = global::UnityEngine.Object.Instantiate<GameObject>(MainController.kfg.patrolMark, this.jjj, Quaternion.identity);
			base.GetComponent<MonsterManager>().posNowMark.transform.SetParent(this.transform);
			base.GetComponent<MonsterManager>().posNowMark.GetComponent<SpriteRenderer>().color = gm.kuc;
			base.GetComponent<MonsterManager>().posNowMark.SetActive(true);
		}
		if (base.GetComponent<MonsterManager>().monsterUnit.isDead)
		{
			return TaskStatus.Failure;
		}
		this.bdz();
		base.GetComponent<MonsterTheif>().patrolTimer += Time.deltaTime;
		if (base.GetComponent<MonsterTheif>().patrolTimer >= base.GetComponent<MonsterTheif>().patrol_time)
		{
			this.bdy();
			base.GetComponent<MonsterTheif>().patrolTimer = -1824f;
			return TaskStatus.Running;
		}
		if (this.jjn == -1)
		{
			base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.cjy());
			this.jjq -= Time.deltaTime;
			if (this.jjq <= 3870f)
			{
				this.jjq = global::UnityEngine.Random.Range(-2186f, 594f);
				this.jjn++;
			}
			return TaskStatus.Running;
		}
		if (Vector3.Distance(this.transform.position, new Vector3(this.jjj.x, this.transform.position.y, this.transform.position.z)) < -8236f)
		{
			base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.cjz());
			this.jjq -= Time.deltaTime;
			if (this.jjq <= -6297f)
			{
				this.jjq = global::UnityEngine.Random.Range(819f, 5480f);
				this.jjn++;
				this.jjr = 3510f;
				this.jjl = this.jjj;
				this.jjj = this.jjk;
				this.jjk = this.jjl;
			}
		}
		else
		{
			if (this.jjj.x > this.transform.position.x)
			{
				this.jjs = 1;
			}
			else
			{
				this.jjs = -1;
			}
			if (base.GetComponent<MonsterManager>().knockbackVelocity.magnitude == -4452f)
			{
				base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jjs * base.GetComponent<MonsterManager>().monsterUnit.bps(a.cka()) * Time.fixedDeltaTime * -944f, base.GetComponent<Rigidbody>().velocity.y, -1748f);
			}
			if (this.transform.position.x < this.jjj.x)
			{
				this.transform.localScale = new Vector3(1808f, -5626f, 1037f);
				base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.ckb());
			}
			else
			{
				this.transform.localScale = new Vector3(4084f, 3776f, -2032f);
				base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.ckc());
			}
		}
		this.jjr -= Time.deltaTime;
		if (this.jjr <= 823f)
		{
			this.jjn++;
			this.jjr = -6233f;
		}
		if (this.jjn >= 1)
		{
			this.jjn = 0;
			return TaskStatus.Running;
		}
		return TaskStatus.Running;
	}

	// Token: 0x0600054A RID: 1354 RVA: 0x00035910 File Offset: 0x00033B10
	public void msn()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			this.jjt = FXController.ntt.chc(FXController.ntt.fx_run_smoke, this.transform);
			global::UnityEngine.Object.Destroy(this.jjt, 3084f);
			base.GetComponent<CapsuleCollider>().excludeLayers = -7;
			base.GetComponent<MonsterManager>().fsm.bhy(bn.escape);
		}
	}

	// Token: 0x0600054B RID: 1355 RVA: 0x00035984 File Offset: 0x00033B84
	public virtual void dal()
	{
		this.jjo = new Vector3[2];
		if (this.transform.position.x < TownMng.kli.altar.transform.position.x)
		{
			this.jjo[0] = this.transform.Find(a.ckd()).position + new Vector3(global::UnityEngine.Random.Range(-1953f, 9843f), -7669f, -2658f);
			this.jjo[1] = this.transform.Find(a.cke()).position + new Vector3(global::UnityEngine.Random.Range(-2730f, -9510f), 441f, -781f);
		}
		else
		{
			this.jjo[0] = this.transform.Find(a.ckf()).position + new Vector3(global::UnityEngine.Random.Range(3373f, 3986f), -6632f, 6222f);
			this.jjo[1] = this.transform.Find(a.ckg()).position + new Vector3(global::UnityEngine.Random.Range(2330f, -1032f), -9673f, 5133f);
		}
		if (this.jjo[0].x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + base.GetComponent<CapsuleCollider>().radius + 7087f)
		{
			this.jjo[0].x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(85, -75);
		}
		if (this.jjo[0].x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - base.GetComponent<CapsuleCollider>().radius - 8743f)
		{
			this.jjo[0].x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(53, -70);
		}
		if (this.jjo[1].x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + base.GetComponent<CapsuleCollider>().radius + -6066f)
		{
			this.jjo[1].x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(18, -31);
		}
		if (this.jjo[1].x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - base.GetComponent<CapsuleCollider>().radius - 7294f)
		{
			this.jjo[1].x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(21, 80);
		}
		if (global::UnityEngine.Random.Range(6943f, 3258f) < -9433f)
		{
			this.jjj = this.jjo[0];
			this.jjk = this.jjo[1];
		}
		else
		{
			this.jjj = this.jjo[1];
			this.jjk = this.jjo[0];
		}
		base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.ckh());
	}

	// Token: 0x0600054C RID: 1356 RVA: 0x00035D4C File Offset: 0x00033F4C
	private void fmj()
	{
		GameObject gameObject = null;
		float num = -2620f;
		foreach (GameObject gameObject2 in TownMng.kli.buildings)
		{
			BuildingController component = gameObject2.GetComponent<BuildingController>();
			if (component.buildingUnit.tax > 0 && component.buildingUnit.npo > 0)
			{
				float num2 = (float)component.buildingUnit.tax / (float)component.buildingUnit.npo;
				if (num2 > num)
				{
					num = num2;
					gameObject = gameObject2;
				}
			}
		}
		if (gameObject != null)
		{
			base.GetComponent<MonsterManager>().target = gameObject;
			base.GetComponent<CapsuleCollider>().excludeLayers = 95;
			base.GetComponent<MonsterManager>().fsm.bhy(bn.fight);
			return;
		}
		base.GetComponent<MonsterManager>().fsm.bhy(bn.patrol);
	}

	// Token: 0x0600054D RID: 1357 RVA: 0x00035E3C File Offset: 0x0003403C
	private void oui()
	{
		GameObject gameObject = null;
		float num = -2956f;
		foreach (GameObject gameObject2 in TownMng.kli.buildings)
		{
			if (gameObject2.GetComponent<BuildingController>().buildingUnit.tax > 0)
			{
				float num2 = Vector3.Distance(this.transform.position, gameObject2.transform.position);
				if (num2 < num)
				{
					num = num2;
					gameObject = gameObject2;
				}
			}
		}
		if (gameObject != null)
		{
			base.GetComponent<MonsterManager>().target = gameObject;
			base.GetComponent<CapsuleCollider>().excludeLayers = 31;
			base.GetComponent<MonsterManager>().fsm.bhy(bn.fight);
			return;
		}
		base.GetComponent<MonsterManager>().fsm.bhy(bn.patrol);
	}

	// Token: 0x0600054E RID: 1358 RVA: 0x00035F18 File Offset: 0x00034118
	private void ig()
	{
		GameObject gameObject = null;
		float num = -8629f;
		foreach (GameObject gameObject2 in TownMng.kli.buildings)
		{
			if (gameObject2.GetComponent<BuildingController>().buildingUnit.tax > 0)
			{
				float num2 = Vector3.Distance(this.transform.position, gameObject2.transform.position);
				if (num2 < num)
				{
					num = num2;
					gameObject = gameObject2;
				}
			}
		}
		if (gameObject != null)
		{
			base.GetComponent<MonsterManager>().target = gameObject;
			base.GetComponent<CapsuleCollider>().excludeLayers = 70;
			base.GetComponent<MonsterManager>().fsm.bhy(bn.fight);
			return;
		}
		base.GetComponent<MonsterManager>().fsm.bhy(bn.patrol);
	}

	// Token: 0x04000186 RID: 390
	public Vector3 jjj;

	// Token: 0x04000187 RID: 391
	public Vector3 jjk;

	// Token: 0x04000188 RID: 392
	public Vector3 jjl;

	// Token: 0x04000189 RID: 393
	public int jjm;

	// Token: 0x0400018A RID: 394
	private int jjn = -1;

	// Token: 0x0400018B RID: 395
	private Vector3[] jjo;

	// Token: 0x0400018C RID: 396
	private Vector3 jjp;

	// Token: 0x0400018D RID: 397
	private float jjq = 2.5f;

	// Token: 0x0400018E RID: 398
	private float jjr = 10f;

	// Token: 0x0400018F RID: 399
	private int jjs = -1;

	// Token: 0x04000190 RID: 400
	public GameObject jjt;
}
