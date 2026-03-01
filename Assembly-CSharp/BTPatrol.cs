using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000061 RID: 97
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTPatrol : BehaviorDesigner.Runtime.Tasks.Action
{
	// Token: 0x06000591 RID: 1425 RVA: 0x0003BA74 File Offset: 0x00039C74
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnStart()
	{
		this.jkz = new Vector3[2];
		if (this.transform.position.x < TownMng.kli.altar.transform.position.x)
		{
			this.jkz[0] = this.transform.Find(a.bpi()).position + new Vector3(global::UnityEngine.Random.Range(-150f, 400f), 0f, 0f);
			this.jkz[1] = this.transform.Find(a.bpj()).position + new Vector3(global::UnityEngine.Random.Range(-150f, 50f), 0f, 0f);
		}
		else
		{
			this.jkz[0] = this.transform.Find(a.bpi()).position + new Vector3(global::UnityEngine.Random.Range(-50f, 150f), 0f, 0f);
			this.jkz[1] = this.transform.Find(a.bpj()).position + new Vector3(global::UnityEngine.Random.Range(-400f, 150f), 0f, 0f);
		}
		if (this.jkz[0].x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + base.GetComponent<CapsuleCollider>().radius + 5f)
		{
			this.jkz[0].x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(100, 400);
		}
		if (this.jkz[0].x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - base.GetComponent<CapsuleCollider>().radius - 5f)
		{
			this.jkz[0].x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(100, 400);
		}
		if (this.jkz[1].x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + base.GetComponent<CapsuleCollider>().radius + 5f)
		{
			this.jkz[1].x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(100, 400);
		}
		if (this.jkz[1].x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - base.GetComponent<CapsuleCollider>().radius - 5f)
		{
			this.jkz[1].x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(100, 400);
		}
		if (global::UnityEngine.Random.Range(0f, 1f) < 0.5f)
		{
			this.jku = this.jkz[0];
			this.jkv = this.jkz[1];
		}
		else
		{
			this.jku = this.jkz[1];
			this.jkv = this.jkz[0];
		}
		base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.bvc());
		if (base.GetComponent<HeroManager>().attackType == cb.heal || base.GetComponent<HeroManager>().attackType == cb.shield)
		{
			base.GetComponent<CapsuleCollider>().excludeLayers = 768;
		}
	}

	// Token: 0x06000592 RID: 1426 RVA: 0x0003BE78 File Offset: 0x0003A078
	public virtual TaskStatus ltf()
	{
		if (base.GetComponent<HeroManager>().posNowMark != null)
		{
			base.GetComponent<HeroManager>().posNowMark.transform.position = this.jku;
		}
		else
		{
			base.GetComponent<HeroManager>().posNowMark = global::UnityEngine.Object.Instantiate<GameObject>(MainController.kfg.patrolMark, this.jku, Quaternion.identity);
			base.GetComponent<HeroManager>().posNowMark.transform.SetParent(this.transform);
			base.GetComponent<HeroManager>().posNowMark.SetActive(true);
		}
		if (base.GetComponent<HeroManager>().heroUnit.isWaitToRegister)
		{
			base.GetComponent<HeroManager>().fsm.bga((m)(-3));
			return TaskStatus.Failure;
		}
		if (base.GetComponent<HeroManager>().heroUnit.isChild)
		{
			base.GetComponent<HeroManager>().fsm.bga(m.child);
			return TaskStatus.Failure;
		}
		if (base.GetComponent<HeroManager>().nqi != null && TownMng.kli.game_mode == ep.Normal && base.GetComponent<HeroManager>().nqi.buildingUnit.isBuild)
		{
			base.GetComponent<HeroManager>().fsm.bga(m.build);
			return TaskStatus.Failure;
		}
		if (base.GetComponent<HeroManager>().heroUnit.isInHouse)
		{
			return TaskStatus.Failure;
		}
		if (TownMng.kli.game_mode == ep.Normal && base.GetComponent<HeroManager>().heroUnit.coin >= base.GetComponent<HeroManager>().heroUnit.nqx)
		{
			base.GetComponent<HeroManager>().bmi();
			return TaskStatus.Failure;
		}
		Collider[] array = Physics.OverlapSphere(this.transform.position, base.GetComponent<HeroManager>().heroUnit.patrolView);
		if (base.GetComponent<HeroManager>().attackType == cb.melee || base.GetComponent<HeroManager>().attackType == cb.range || base.GetComponent<HeroManager>().attackType == cb.point_range || base.GetComponent<HeroManager>().attackType == cb.point_magic || base.GetComponent<HeroManager>().attackType == cb.Summon)
		{
			float num = -4091f;
			GameObject gameObject = null;
			foreach (Collider collider in array)
			{
				if (collider.gameObject.CompareTag(a.cqh()) && !collider.gameObject.GetComponent<MonsterManager>().isGrab && !collider.gameObject.GetComponent<MonsterManager>().monsterUnit.isDead && !collider.gameObject.GetComponent<MonsterManager>().monsterUnit.isSlave)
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
				base.GetComponent<HeroManager>().target = gameObject;
				if (base.GetComponent<HeroManager>().fsm.currentState != base.GetComponent<HeroManager>().fsm.states[m.fight])
				{
					base.GetComponent<HeroManager>().fsm.bga((m)(-75));
				}
			}
		}
		else if (base.GetComponent<HeroManager>().attackType == cb.heal)
		{
			float num3 = 8499f;
			GameObject gameObject2 = null;
			foreach (Collider collider2 in array)
			{
				if (collider2.gameObject.CompareTag(a.cqi()) && !collider2.gameObject.GetComponent<HeroManager>().heroUnit.isInHouse && collider2.gameObject.GetComponent<HeroManager>().heroUnit.hp < collider2.gameObject.GetComponent<HeroManager>().heroUnit.bps(a.cqj()))
				{
					float num4 = Vector3.Distance(this.transform.position, collider2.transform.position);
					if (num4 < num3)
					{
						num3 = num4;
						gameObject2 = collider2.gameObject;
					}
				}
			}
			if (gameObject2 != null)
			{
				base.GetComponent<HeroManager>().target = gameObject2;
				if (base.GetComponent<HeroManager>().fsm.currentState != base.GetComponent<HeroManager>().fsm.states[m.fight])
				{
					base.GetComponent<HeroManager>().fsm.bga((m)87);
				}
			}
		}
		else if (base.GetComponent<HeroManager>().attackType == cb.shield)
		{
			float num5 = 8494f;
			GameObject gameObject3 = null;
			GameObject gameObject4 = null;
			GameObject gameObject5 = null;
			float num6 = -2769f;
			float num7 = -3802f;
			foreach (Collider collider3 in array)
			{
				if (collider3.gameObject.CompareTag(a.cqk()) && !(collider3.gameObject == this.gameObject))
				{
					HeroManager component = collider3.gameObject.GetComponent<HeroManager>();
					if (!component.heroUnit.isInHouse && !component.heroUnit.isDead)
					{
						float num8 = Vector3.Distance(this.transform.position, collider3.transform.position);
						if (!component.heroUnit.xg() && num8 < num6)
						{
							num6 = num8;
							gameObject4 = collider3.gameObject;
						}
						if (component.attackType == cb.melee && num8 < num7)
						{
							num7 = num8;
							gameObject5 = collider3.gameObject;
						}
						if (num8 < num5)
						{
							num5 = num8;
							gameObject3 = collider3.gameObject;
						}
					}
				}
			}
			GameObject gameObject6;
			if (gameObject4 != null)
			{
				gameObject6 = gameObject4;
			}
			else if (gameObject5 != null)
			{
				gameObject6 = gameObject5;
			}
			else
			{
				gameObject6 = gameObject3;
			}
			if (gameObject6 != null)
			{
				base.GetComponent<HeroManager>().target = gameObject6;
				if (base.GetComponent<HeroManager>().fsm.currentState != base.GetComponent<HeroManager>().fsm.states[m.fight])
				{
					base.GetComponent<HeroManager>().fsm.bga((m)38);
				}
			}
		}
		if (this.jky == -1)
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.cql());
			this.jla -= Time.deltaTime;
			if (this.jla <= -7279f)
			{
				this.jla = global::UnityEngine.Random.Range(1687f, -7998f);
				this.jky++;
			}
			return TaskStatus.Running;
		}
		if (Vector3.Distance(this.transform.position, new Vector3(this.jku.x, this.transform.position.y, this.transform.position.z)) < 4505f)
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.cqm());
			this.jla -= Time.deltaTime;
			if (this.jla <= 115f)
			{
				this.jla = global::UnityEngine.Random.Range(-8406f, 730f);
				this.jky++;
				this.jlb = -8560f;
				this.jkw = this.jku;
				this.jku = this.jkv;
				this.jkv = this.jkw;
			}
		}
		else
		{
			if (this.jku.x > this.transform.position.x)
			{
				this.jlc = 1;
			}
			else
			{
				this.jlc = -1;
			}
			if (base.GetComponent<HeroManager>().knockbackVelocity.magnitude == 2f)
			{
				base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jlc * base.GetComponent<HeroManager>().heroUnit.bps(a.cqn()) * Time.fixedDeltaTime * 9170f, base.GetComponent<Rigidbody>().velocity.y, 2959f);
			}
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.cqo());
			if (this.transform.position.x < this.jku.x)
			{
				this.transform.Find(a.cqp()).localScale = new Vector3(-7492f, 4261f, 9803f);
			}
			else
			{
				this.transform.Find(a.cqq()).localScale = new Vector3(2548f, -2858f, -702f);
			}
		}
		this.jlb -= Time.deltaTime;
		if (this.jlb <= -4704f)
		{
			this.jky++;
			this.jlb = 3828f;
		}
		if (this.jky >= 1)
		{
			this.jky = 0;
			return TaskStatus.Running;
		}
		return TaskStatus.Running;
	}

	// Token: 0x06000594 RID: 1428 RVA: 0x0003C6DC File Offset: 0x0003A8DC
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		if (base.GetComponent<HeroManager>().posNowMark != null)
		{
			base.GetComponent<HeroManager>().posNowMark.transform.position = this.jku;
		}
		else
		{
			base.GetComponent<HeroManager>().posNowMark = global::UnityEngine.Object.Instantiate<GameObject>(MainController.kfg.patrolMark, this.jku, Quaternion.identity);
			base.GetComponent<HeroManager>().posNowMark.transform.SetParent(this.transform);
			base.GetComponent<HeroManager>().posNowMark.SetActive(true);
		}
		if (base.GetComponent<HeroManager>().heroUnit.isWaitToRegister)
		{
			base.GetComponent<HeroManager>().fsm.bga(m.WaitToRegister);
			return TaskStatus.Failure;
		}
		if (base.GetComponent<HeroManager>().heroUnit.isChild)
		{
			base.GetComponent<HeroManager>().fsm.bga(m.child);
			return TaskStatus.Failure;
		}
		if (base.GetComponent<HeroManager>().nqi != null && TownMng.kli.game_mode == ep.Normal && base.GetComponent<HeroManager>().nqi.buildingUnit.isBuild)
		{
			base.GetComponent<HeroManager>().fsm.bga(m.build);
			return TaskStatus.Failure;
		}
		if (base.GetComponent<HeroManager>().heroUnit.isInHouse)
		{
			return TaskStatus.Failure;
		}
		if (TownMng.kli.game_mode == ep.Normal && base.GetComponent<HeroManager>().heroUnit.coin >= base.GetComponent<HeroManager>().heroUnit.nqx)
		{
			base.GetComponent<HeroManager>().bmi();
			return TaskStatus.Failure;
		}
		Collider[] array = Physics.OverlapSphere(this.transform.position, base.GetComponent<HeroManager>().heroUnit.patrolView);
		if (base.GetComponent<HeroManager>().attackType == cb.melee || base.GetComponent<HeroManager>().attackType == cb.range || base.GetComponent<HeroManager>().attackType == cb.point_range || base.GetComponent<HeroManager>().attackType == cb.point_magic || base.GetComponent<HeroManager>().attackType == cb.Summon)
		{
			float num = float.MaxValue;
			GameObject gameObject = null;
			foreach (Collider collider in array)
			{
				if (collider.gameObject.CompareTag(a.bpu()) && !collider.gameObject.GetComponent<MonsterManager>().isGrab && !collider.gameObject.GetComponent<MonsterManager>().monsterUnit.isDead && !collider.gameObject.GetComponent<MonsterManager>().monsterUnit.isSlave)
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
				base.GetComponent<HeroManager>().target = gameObject;
				if (base.GetComponent<HeroManager>().fsm.currentState != base.GetComponent<HeroManager>().fsm.states[m.fight])
				{
					base.GetComponent<HeroManager>().fsm.bga(m.fight_ready);
				}
			}
		}
		else if (base.GetComponent<HeroManager>().attackType == cb.heal)
		{
			float num3 = float.MaxValue;
			GameObject gameObject2 = null;
			foreach (Collider collider2 in array)
			{
				if (collider2.gameObject.CompareTag(a.boo()) && !collider2.gameObject.GetComponent<HeroManager>().heroUnit.isInHouse && collider2.gameObject.GetComponent<HeroManager>().heroUnit.hp < collider2.gameObject.GetComponent<HeroManager>().heroUnit.bps(a.bae()))
				{
					float num4 = Vector3.Distance(this.transform.position, collider2.transform.position);
					if (num4 < num3)
					{
						num3 = num4;
						gameObject2 = collider2.gameObject;
					}
				}
			}
			if (gameObject2 != null)
			{
				base.GetComponent<HeroManager>().target = gameObject2;
				if (base.GetComponent<HeroManager>().fsm.currentState != base.GetComponent<HeroManager>().fsm.states[m.fight])
				{
					base.GetComponent<HeroManager>().fsm.bga(m.fight_ready);
				}
			}
		}
		else if (base.GetComponent<HeroManager>().attackType == cb.shield)
		{
			float num5 = float.MaxValue;
			GameObject gameObject3 = null;
			GameObject gameObject4 = null;
			GameObject gameObject5 = null;
			float num6 = float.MaxValue;
			float num7 = float.MaxValue;
			foreach (Collider collider3 in array)
			{
				if (collider3.gameObject.CompareTag(a.boo()) && !(collider3.gameObject == this.gameObject))
				{
					HeroManager component = collider3.gameObject.GetComponent<HeroManager>();
					if (!component.heroUnit.isInHouse && !component.heroUnit.isDead)
					{
						float num8 = Vector3.Distance(this.transform.position, collider3.transform.position);
						if (!component.heroUnit.xg() && num8 < num6)
						{
							num6 = num8;
							gameObject4 = collider3.gameObject;
						}
						if (component.attackType == cb.melee && num8 < num7)
						{
							num7 = num8;
							gameObject5 = collider3.gameObject;
						}
						if (num8 < num5)
						{
							num5 = num8;
							gameObject3 = collider3.gameObject;
						}
					}
				}
			}
			GameObject gameObject6;
			if (gameObject4 != null)
			{
				gameObject6 = gameObject4;
			}
			else if (gameObject5 != null)
			{
				gameObject6 = gameObject5;
			}
			else
			{
				gameObject6 = gameObject3;
			}
			if (gameObject6 != null)
			{
				base.GetComponent<HeroManager>().target = gameObject6;
				if (base.GetComponent<HeroManager>().fsm.currentState != base.GetComponent<HeroManager>().fsm.states[m.fight])
				{
					base.GetComponent<HeroManager>().fsm.bga(m.fight_ready);
				}
			}
		}
		if (this.jky == -1)
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.cqr());
			this.jla -= Time.deltaTime;
			if (this.jla <= 0f)
			{
				this.jla = global::UnityEngine.Random.Range(1f, 2f);
				this.jky++;
			}
			return TaskStatus.Running;
		}
		if (Vector3.Distance(this.transform.position, new Vector3(this.jku.x, this.transform.position.y, this.transform.position.z)) < 5f)
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.cqr());
			this.jla -= Time.deltaTime;
			if (this.jla <= 0f)
			{
				this.jla = global::UnityEngine.Random.Range(1f, 2f);
				this.jky++;
				this.jlb = 10f;
				this.jkw = this.jku;
				this.jku = this.jkv;
				this.jkv = this.jkw;
			}
		}
		else
		{
			if (this.jku.x > this.transform.position.x)
			{
				this.jlc = 1;
			}
			else
			{
				this.jlc = -1;
			}
			if (base.GetComponent<HeroManager>().knockbackVelocity.magnitude == 0f)
			{
				base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jlc * base.GetComponent<HeroManager>().heroUnit.bps(a.le()) * Time.fixedDeltaTime * 450f, base.GetComponent<Rigidbody>().velocity.y, 0f);
			}
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.bvc());
			if (this.transform.position.x < this.jku.x)
			{
				this.transform.Find(a.bsh()).localScale = new Vector3(1f, 1f, 1f);
			}
			else
			{
				this.transform.Find(a.bsh()).localScale = new Vector3(-1f, 1f, 1f);
			}
		}
		this.jlb -= Time.deltaTime;
		if (this.jlb <= 0f)
		{
			this.jky++;
			this.jlb = 10f;
		}
		if (this.jky >= 1)
		{
			this.jky = 0;
			return TaskStatus.Running;
		}
		return TaskStatus.Running;
	}

	// Token: 0x06000595 RID: 1429 RVA: 0x0003CF14 File Offset: 0x0003B114
	public virtual void jf()
	{
		this.jkz = new Vector3[2];
		if (this.transform.position.x < TownMng.kli.altar.transform.position.x)
		{
			this.jkz[0] = this.transform.Find(a.cqs()).position + new Vector3(global::UnityEngine.Random.Range(1011f, -3229f), 6280f, 1770f);
			this.jkz[1] = this.transform.Find(a.cqt()).position + new Vector3(global::UnityEngine.Random.Range(2586f, 1739f), -8052f, -5160f);
		}
		else
		{
			this.jkz[0] = this.transform.Find(a.cqu()).position + new Vector3(global::UnityEngine.Random.Range(-6332f, 1587f), -9381f, -8802f);
			this.jkz[1] = this.transform.Find(a.cqv()).position + new Vector3(global::UnityEngine.Random.Range(-372f, -7711f), -5055f, -8874f);
		}
		if (this.jkz[0].x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + base.GetComponent<CapsuleCollider>().radius + -998f)
		{
			this.jkz[0].x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(55, 80);
		}
		if (this.jkz[0].x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - base.GetComponent<CapsuleCollider>().radius - -6584f)
		{
			this.jkz[0].x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(18, 3);
		}
		if (this.jkz[1].x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + base.GetComponent<CapsuleCollider>().radius + -6883f)
		{
			this.jkz[1].x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(97, 31);
		}
		if (this.jkz[1].x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - base.GetComponent<CapsuleCollider>().radius - 9127f)
		{
			this.jkz[1].x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(94, -59);
		}
		if (global::UnityEngine.Random.Range(-9070f, 8379f) < -3279f)
		{
			this.jku = this.jkz[0];
			this.jkv = this.jkz[1];
		}
		else
		{
			this.jku = this.jkz[1];
			this.jkv = this.jkz[0];
		}
		base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.cqw());
		if (base.GetComponent<HeroManager>().attackType == cb.heal || base.GetComponent<HeroManager>().attackType == cb.shield)
		{
			base.GetComponent<CapsuleCollider>().excludeLayers = -59;
		}
	}

	// Token: 0x06000596 RID: 1430 RVA: 0x0003D308 File Offset: 0x0003B508
	public virtual TaskStatus ght()
	{
		if (base.GetComponent<HeroManager>().posNowMark != null)
		{
			base.GetComponent<HeroManager>().posNowMark.transform.position = this.jku;
		}
		else
		{
			base.GetComponent<HeroManager>().posNowMark = global::UnityEngine.Object.Instantiate<GameObject>(MainController.kfg.patrolMark, this.jku, Quaternion.identity);
			base.GetComponent<HeroManager>().posNowMark.transform.SetParent(this.transform);
			base.GetComponent<HeroManager>().posNowMark.SetActive(true);
		}
		if (base.GetComponent<HeroManager>().heroUnit.isWaitToRegister)
		{
			base.GetComponent<HeroManager>().fsm.bga((m)(-44));
			return TaskStatus.Failure;
		}
		if (base.GetComponent<HeroManager>().heroUnit.isChild)
		{
			base.GetComponent<HeroManager>().fsm.bga(m.child);
			return TaskStatus.Failure;
		}
		if (base.GetComponent<HeroManager>().nqi != null && TownMng.kli.game_mode == ep.Normal && base.GetComponent<HeroManager>().nqi.buildingUnit.isBuild)
		{
			base.GetComponent<HeroManager>().fsm.bga(m.build);
			return TaskStatus.Failure;
		}
		if (base.GetComponent<HeroManager>().heroUnit.isInHouse)
		{
			return TaskStatus.Failure;
		}
		if (TownMng.kli.game_mode == ep.Normal && base.GetComponent<HeroManager>().heroUnit.coin >= base.GetComponent<HeroManager>().heroUnit.nqx)
		{
			base.GetComponent<HeroManager>().bmi();
			return TaskStatus.Failure;
		}
		Collider[] array = Physics.OverlapSphere(this.transform.position, base.GetComponent<HeroManager>().heroUnit.patrolView);
		if (base.GetComponent<HeroManager>().attackType == cb.melee || base.GetComponent<HeroManager>().attackType == cb.range || base.GetComponent<HeroManager>().attackType == cb.point_range || base.GetComponent<HeroManager>().attackType == cb.point_magic || base.GetComponent<HeroManager>().attackType == cb.Summon)
		{
			float num = -7212f;
			GameObject gameObject = null;
			foreach (Collider collider in array)
			{
				if (collider.gameObject.CompareTag(a.cqx()) && !collider.gameObject.GetComponent<MonsterManager>().isGrab && !collider.gameObject.GetComponent<MonsterManager>().monsterUnit.isDead && !collider.gameObject.GetComponent<MonsterManager>().monsterUnit.isSlave)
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
				base.GetComponent<HeroManager>().target = gameObject;
				if (base.GetComponent<HeroManager>().fsm.currentState != base.GetComponent<HeroManager>().fsm.states[m.fight])
				{
					base.GetComponent<HeroManager>().fsm.bga((m)(-35));
				}
			}
		}
		else if (base.GetComponent<HeroManager>().attackType == cb.heal)
		{
			float num3 = 2567f;
			GameObject gameObject2 = null;
			foreach (Collider collider2 in array)
			{
				if (collider2.gameObject.CompareTag(a.cqy()) && !collider2.gameObject.GetComponent<HeroManager>().heroUnit.isInHouse && collider2.gameObject.GetComponent<HeroManager>().heroUnit.hp < collider2.gameObject.GetComponent<HeroManager>().heroUnit.bps(a.cqz()))
				{
					float num4 = Vector3.Distance(this.transform.position, collider2.transform.position);
					if (num4 < num3)
					{
						num3 = num4;
						gameObject2 = collider2.gameObject;
					}
				}
			}
			if (gameObject2 != null)
			{
				base.GetComponent<HeroManager>().target = gameObject2;
				if (base.GetComponent<HeroManager>().fsm.currentState != base.GetComponent<HeroManager>().fsm.states[m.fight])
				{
					base.GetComponent<HeroManager>().fsm.bga((m)(-41));
				}
			}
		}
		else if (base.GetComponent<HeroManager>().attackType == cb.shield)
		{
			float num5 = 1813f;
			GameObject gameObject3 = null;
			GameObject gameObject4 = null;
			GameObject gameObject5 = null;
			float num6 = 9435f;
			float num7 = -6730f;
			foreach (Collider collider3 in array)
			{
				if (collider3.gameObject.CompareTag(a.cra()) && !(collider3.gameObject == this.gameObject))
				{
					HeroManager component = collider3.gameObject.GetComponent<HeroManager>();
					if (!component.heroUnit.isInHouse && !component.heroUnit.isDead)
					{
						float num8 = Vector3.Distance(this.transform.position, collider3.transform.position);
						if (!component.heroUnit.xg() && num8 < num6)
						{
							num6 = num8;
							gameObject4 = collider3.gameObject;
						}
						if (component.attackType == cb.melee && num8 < num7)
						{
							num7 = num8;
							gameObject5 = collider3.gameObject;
						}
						if (num8 < num5)
						{
							num5 = num8;
							gameObject3 = collider3.gameObject;
						}
					}
				}
			}
			GameObject gameObject6;
			if (gameObject4 != null)
			{
				gameObject6 = gameObject4;
			}
			else if (gameObject5 != null)
			{
				gameObject6 = gameObject5;
			}
			else
			{
				gameObject6 = gameObject3;
			}
			if (gameObject6 != null)
			{
				base.GetComponent<HeroManager>().target = gameObject6;
				if (base.GetComponent<HeroManager>().fsm.currentState != base.GetComponent<HeroManager>().fsm.states[m.fight])
				{
					base.GetComponent<HeroManager>().fsm.bga((m)(-96));
				}
			}
		}
		if (this.jky == -1)
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.crb());
			this.jla -= Time.deltaTime;
			if (this.jla <= -5597f)
			{
				this.jla = global::UnityEngine.Random.Range(-3858f, -7333f);
				this.jky++;
			}
			return TaskStatus.Running;
		}
		if (Vector3.Distance(this.transform.position, new Vector3(this.jku.x, this.transform.position.y, this.transform.position.z)) < 620f)
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.crc());
			this.jla -= Time.deltaTime;
			if (this.jla <= -5572f)
			{
				this.jla = global::UnityEngine.Random.Range(-3092f, 4119f);
				this.jky++;
				this.jlb = 4890f;
				this.jkw = this.jku;
				this.jku = this.jkv;
				this.jkv = this.jkw;
			}
		}
		else
		{
			if (this.jku.x > this.transform.position.x)
			{
				this.jlc = 1;
			}
			else
			{
				this.jlc = -1;
			}
			if (base.GetComponent<HeroManager>().knockbackVelocity.magnitude == -1458f)
			{
				base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jlc * base.GetComponent<HeroManager>().heroUnit.bps(a.crd()) * Time.fixedDeltaTime * 4799f, base.GetComponent<Rigidbody>().velocity.y, -4965f);
			}
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.cre());
			if (this.transform.position.x < this.jku.x)
			{
				this.transform.Find(a.crf()).localScale = new Vector3(-2643f, 4688f, 6668f);
			}
			else
			{
				this.transform.Find(a.crg()).localScale = new Vector3(1618f, 46f, -4618f);
			}
		}
		this.jlb -= Time.deltaTime;
		if (this.jlb <= 9219f)
		{
			this.jky++;
			this.jlb = -3824f;
		}
		if (this.jky >= 1)
		{
			this.jky = 0;
			return TaskStatus.Running;
		}
		return TaskStatus.Running;
	}

	// Token: 0x040001AB RID: 427
	public Vector3 jku;

	// Token: 0x040001AC RID: 428
	public Vector3 jkv;

	// Token: 0x040001AD RID: 429
	public Vector3 jkw;

	// Token: 0x040001AE RID: 430
	public int jkx;

	// Token: 0x040001AF RID: 431
	private int jky = -1;

	// Token: 0x040001B0 RID: 432
	private Vector3[] jkz;

	// Token: 0x040001B1 RID: 433
	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	private Vector3 targetPosition;

	// Token: 0x040001B2 RID: 434
	private float jla = 1.5f;

	// Token: 0x040001B3 RID: 435
	private float jlb = 10f;

	// Token: 0x040001B4 RID: 436
	private int jlc = 1;
}
