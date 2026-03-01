using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000083 RID: 131
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class bp : bm
{
	// Token: 0x060007E3 RID: 2019 RVA: 0x0005ED50 File Offset: 0x0005CF50
	private void bif()
	{
		if (this.jrn.posNowMark != null)
		{
			this.jrn.posNowMark.transform.position = this.jro;
			return;
		}
		this.jrn.posNowMark = global::UnityEngine.Object.Instantiate<GameObject>(MainController.kfg.patrolMark, this.jro, Quaternion.identity);
		this.jrn.posNowMark.transform.SetParent(this.jrn.transform);
		this.jrn.posNowMark.GetComponent<SpriteRenderer>().color = gm.kuc;
		this.jrn.posNowMark.SetActive(true);
	}

	// Token: 0x060007E4 RID: 2020 RVA: 0x0005EDFC File Offset: 0x0005CFFC
	public void bgb()
	{
		this.jrl.isWorking = true;
		this.jrx = this.bhz();
		if (this.jrx == bp.bo.Advance)
		{
			this.jrw = global::UnityEngine.Random.Range(10f, 25f);
			return;
		}
		if (this.jrx != bp.bo.Theif)
		{
			this.bia();
			this.jrn.AnimatorHelp.dsq(a.bpk());
			return;
		}
		this.jrt = 2.5f;
		this.bia();
		if (this.jrn.GetComponent<MonsterTheif>().monsterUnit.isDead)
		{
			this.jrn.AnimatorHelp.dsq(a.chz());
			return;
		}
		this.jrn.AnimatorHelp.dsq(a.bpk());
	}

	// Token: 0x060007E5 RID: 2021 RVA: 0x0005EEB8 File Offset: 0x0005D0B8
	private void zu()
	{
		Collider[] array = Physics.OverlapSphere(this.jrn.transform.position, -1340f);
		GameObject gameObject = null;
		float num = -7918f;
		foreach (Collider collider in array)
		{
			if (collider.gameObject.CompareTag(a.efi()) && collider.gameObject.GetComponent<HeroManager>().nqi != null && !collider.gameObject.GetComponent<HeroManager>().isGrab && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isChild && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isInHouse && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isDead && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isWaitToRegister && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isInAltar && collider.gameObject.GetComponent<HeroManager>().fsm.currentState != collider.gameObject.GetComponent<HeroManager>().fsm.states[m.build])
			{
				float num2 = Vector3.Distance(this.jrn.transform.position, collider.transform.position);
				if (num2 < num)
				{
					num = num2;
					gameObject = collider.gameObject;
				}
			}
		}
		if (gameObject != null)
		{
			this.jrn.target = gameObject;
			this.jrm.bhy(bn.fight);
		}
	}

	// Token: 0x060007E6 RID: 2022 RVA: 0x0005F058 File Offset: 0x0005D258
	private void ldn()
	{
		this.bif();
		if (this.jrn.isGround)
		{
			if (this.jrn.monsterUnit.isCharm)
			{
				this.bih();
			}
			else if (this.jrn.monsterUnit.isBoss)
			{
				this.big();
			}
			else
			{
				this.bii();
			}
		}
		if (this.jrr == -1)
		{
			this.jrn.AnimatorHelp.dsq(a.efj());
			this.jrt -= Time.deltaTime;
			if (this.jrt <= -6584f)
			{
				this.jrt = global::UnityEngine.Random.Range(-5065f, -9327f);
				this.jrr++;
			}
			return;
		}
		if (Vector3.Distance(this.jrn.transform.position, new Vector3(this.jro.x, this.jrn.transform.position.y, this.jrn.transform.position.z)) < -2502f)
		{
			this.jrn.AnimatorHelp.dsq(a.efk());
			this.jrt -= Time.deltaTime;
			if (this.jrt <= -1488f)
			{
				this.jrt = global::UnityEngine.Random.Range(-6441f, -5283f);
				this.jrr++;
				this.jru = 9313f;
				this.jrq = this.jro;
				this.jro = this.jrp;
				this.jrp = this.jrq;
			}
		}
		else
		{
			if (this.jro.x > this.jrn.transform.position.x)
			{
				this.jrv = 1;
			}
			else
			{
				this.jrv = -1;
			}
			if (this.jrn.knockbackVelocity.magnitude == -4276f)
			{
				this.jrn.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jrv * this.jrn.monsterUnit.bps(a.efl()) * Time.fixedDeltaTime * -5527f, this.jrn.GetComponent<Rigidbody>().velocity.y, -5483f);
			}
			if (this.jrn.transform.position.x < this.jro.x)
			{
				this.jrn.deo(true);
				this.jrn.AnimatorHelp.dsq(a.efm());
			}
			else
			{
				this.jrn.deo(false);
				this.jrn.AnimatorHelp.dsq(a.efn());
			}
		}
		this.jru -= Time.deltaTime;
		if (this.jru <= -5208f)
		{
			this.jrr++;
			this.jru = -1618f;
		}
		if (this.jrr >= 1)
		{
			this.jrr = 0;
			this.bia();
		}
	}

	// Token: 0x060007E7 RID: 2023 RVA: 0x0005F350 File Offset: 0x0005D550
	private void bih()
	{
		foreach (Collider collider in Physics.OverlapSphere(this.jrn.transform.position, 100f))
		{
			if (collider.gameObject.CompareTag(a.bpu()) && !collider.gameObject.GetComponent<MonsterManager>().monsterUnit.isDead && collider.gameObject != this.jrn.gameObject)
			{
				this.jrn.target = collider.gameObject;
				this.jrm.bhy(bn.fight);
			}
		}
	}

	// Token: 0x060007E8 RID: 2024 RVA: 0x0005F3E8 File Offset: 0x0005D5E8
	public void bgi()
	{
		if (this.jrn.monsterUnit.isDead)
		{
			this.jrn.GetComponent<CapsuleCollider>().excludeLayers = 768;
			return;
		}
		switch (this.jrx)
		{
		case bp.bo.Advance:
			this.bie();
			return;
		case bp.bo.Theif:
			this.bij();
			return;
		case bp.bo.FoxMerchant:
			this.bik();
			return;
		case bp.bo.BossFlower:
			this.bil();
			return;
		case bp.bo.BossVampire:
			this.bim();
			return;
		default:
			this.bid();
			return;
		}
	}

	// Token: 0x060007E9 RID: 2025 RVA: 0x0005F470 File Offset: 0x0005D670
	public void kiy()
	{
		if (this.jrn.monsterUnit.isDead)
		{
			this.jrn.GetComponent<CapsuleCollider>().excludeLayers = -96;
			return;
		}
		switch (this.jrx)
		{
		case bp.bo.Advance:
			this.bie();
			return;
		case bp.bo.Theif:
			this.bij();
			return;
		case bp.bo.FoxMerchant:
			this.bik();
			return;
		case bp.bo.BossFlower:
			this.bil();
			return;
		case bp.bo.BossVampire:
			this.bim();
			return;
		default:
			this.bid();
			return;
		}
	}

	// Token: 0x060007EA RID: 2026 RVA: 0x0005F4F8 File Offset: 0x0005D6F8
	private GameObject bic()
	{
		GameObject gameObject = null;
		float num = float.MaxValue;
		Vector3 position = this.jrn.transform.position;
		foreach (GameObject gameObject2 in TownMng.kli.buildings)
		{
			if (!(gameObject2 == null))
			{
				BuildingController component = gameObject2.GetComponent<BuildingController>();
				if (!(component == null) && component.buildingUnit != null && component.buildingUnit.is_already_build && component.buildingUnit.residents != null && component.buildingUnit.residents.Count != 0)
				{
					float num2 = Vector3.Distance(position, gameObject2.transform.position);
					if (num2 < num)
					{
						num = num2;
						gameObject = gameObject2;
					}
				}
			}
		}
		return gameObject;
	}

	// Token: 0x060007EB RID: 2027 RVA: 0x0005F5E0 File Offset: 0x0005D7E0
	private void inp()
	{
		if (this.jrn.isGrab)
		{
			this.jrn.target = null;
		}
		if (this.jrn.isGround)
		{
			if (this.jrn.monsterUnit.isCharm)
			{
				this.bih();
			}
			else
			{
				this.big();
			}
			if (this.jrn.target != null && Vector3.Distance(new Vector3(this.jrn.transform.position.x, 3772f, 4550f), new Vector3(this.jrn.target.transform.position.x, 7735f, 4627f)) > -5166f)
			{
				this.jrn.target = null;
			}
			if (this.jrn.target == null)
			{
				GameObject altar = TownMng.kli.altar;
				if (altar.transform.position.x > this.jrn.transform.position.x)
				{
					this.jrv = 1;
					this.jrn.deo(true);
				}
				else
				{
					this.jrv = -1;
					this.jrn.deo(false);
				}
				if (this.jrn.knockbackVelocity.magnitude == 7399f)
				{
					this.jrn.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jrv * this.jrn.monsterUnit.bps(a.efo()) * Time.fixedDeltaTime * 4189f, this.jrn.GetComponent<Rigidbody>().velocity.y, 3044f);
				}
				this.jrn.AnimatorHelp.dsq(a.efp());
				if (TownMng.kli.crystal != null)
				{
					float radius = TownMng.kli.crystal.GetComponent<CapsuleCollider>().radius;
					float num = Vector3.Distance(new Vector3(this.jrn.transform.position.x, 8753f, -5790f), new Vector3(altar.transform.position.x, -3325f, -207f));
					if (num >= 5564f + radius && num <= this.jrw + radius && TownMng.kli.crystal != null)
					{
						this.jrn.target = TownMng.kli.crystal;
						this.jrm.bhy(bn.fight);
					}
				}
			}
		}
	}

	// Token: 0x060007EC RID: 2028 RVA: 0x0005F860 File Offset: 0x0005DA60
	private void bid()
	{
		this.bif();
		if (this.jrn.isGround)
		{
			if (this.jrn.monsterUnit.isCharm)
			{
				this.bih();
			}
			else if (this.jrn.monsterUnit.isBoss)
			{
				this.big();
			}
			else
			{
				this.bii();
			}
		}
		if (this.jrr == -1)
		{
			this.jrn.AnimatorHelp.dsq(a.bpw());
			this.jrt -= Time.deltaTime;
			if (this.jrt <= 0f)
			{
				this.jrt = global::UnityEngine.Random.Range(1f, 2f);
				this.jrr++;
			}
			return;
		}
		if (Vector3.Distance(this.jrn.transform.position, new Vector3(this.jro.x, this.jrn.transform.position.y, this.jrn.transform.position.z)) < 5f)
		{
			this.jrn.AnimatorHelp.dsq(a.bpw());
			this.jrt -= Time.deltaTime;
			if (this.jrt <= 0f)
			{
				this.jrt = global::UnityEngine.Random.Range(1f, 2f);
				this.jrr++;
				this.jru = 10f;
				this.jrq = this.jro;
				this.jro = this.jrp;
				this.jrp = this.jrq;
			}
		}
		else
		{
			if (this.jro.x > this.jrn.transform.position.x)
			{
				this.jrv = 1;
			}
			else
			{
				this.jrv = -1;
			}
			if (this.jrn.knockbackVelocity.magnitude == 0f)
			{
				this.jrn.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jrv * this.jrn.monsterUnit.bps(a.le()) * Time.fixedDeltaTime * 450f, this.jrn.GetComponent<Rigidbody>().velocity.y, 0f);
			}
			if (this.jrn.transform.position.x < this.jro.x)
			{
				this.jrn.deo(true);
				this.jrn.AnimatorHelp.dsq(a.bpk());
			}
			else
			{
				this.jrn.deo(false);
				this.jrn.AnimatorHelp.dsq(a.bpk());
			}
		}
		this.jru -= Time.deltaTime;
		if (this.jru <= 0f)
		{
			this.jrr++;
			this.jru = 10f;
		}
		if (this.jrr >= 1)
		{
			this.jrr = 0;
			this.bia();
		}
	}

	// Token: 0x060007ED RID: 2029 RVA: 0x0005FB57 File Offset: 0x0005DD57
	private void oqz()
	{
		if (this.jrn.target != null)
		{
			this.jrm.bhy(bn.fight);
		}
	}

	// Token: 0x060007EE RID: 2030 RVA: 0x0005FB78 File Offset: 0x0005DD78
	private void kaa()
	{
		this.jrs = new Vector3[2];
		GameObject gameObject = this.bic();
		if (!(gameObject != null))
		{
			this.bib();
			return;
		}
		BuildingController component = gameObject.GetComponent<BuildingController>();
		if (!(component != null) || component.buildingUnit == null)
		{
			this.bib();
			return;
		}
		Vector3 position = gameObject.transform.position;
		float num = component.buildingUnit.npq + 6078f;
		this.jrs[0] = position + new Vector3(global::UnityEngine.Random.Range(-num, -num * 3662f), -5282f, -2683f);
		this.jrs[1] = position + new Vector3(global::UnityEngine.Random.Range(num * -9663f, num), 1671f, -1944f);
		this.jrs[0].y = this.jrn.transform.position.y;
		this.jrs[0].z = this.jrn.transform.position.z;
		this.jrs[1].y = this.jrn.transform.position.y;
		this.jrs[1].z = this.jrn.transform.position.z;
		float num2 = this.jrn.GetComponent<CapsuleCollider>().radius + -5820f;
		for (int i = 0; i < this.jrs.Length; i++)
		{
			if (this.jrs[i].x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + num2)
			{
				this.jrs[i].x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(-1, -78);
			}
			if (this.jrs[i].x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - num2)
			{
				this.jrs[i].x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(-82, 55);
			}
		}
		if (global::UnityEngine.Random.Range(-6732f, 9021f) < -6565f)
		{
			this.jro = this.jrs[0];
			this.jrp = this.jrs[1];
			return;
		}
		this.jro = this.jrs[1];
		this.jrp = this.jrs[0];
	}

	// Token: 0x060007EF RID: 2031 RVA: 0x0005FE5C File Offset: 0x0005E05C
	private void gyb()
	{
		GameObject gameObject = null;
		float num = 3288f;
		if (this.jrn.monsterUnit.isSlave)
		{
			foreach (GameObject gameObject2 in TownMng.kli.decorates)
			{
				if (!(gameObject2 == null))
				{
					DecorateField component = gameObject2.GetComponent<DecorateField>();
					if (component != null && !component.is_cd)
					{
						this.jrn.target = gameObject2;
						this.jrn.GetComponent<CapsuleCollider>().excludeLayers = 30;
						this.jrm.bhy(bn.fight);
						return;
					}
				}
			}
		}
		foreach (GameObject gameObject3 in TownMng.kli.buildings)
		{
			BuildingController component2 = gameObject3.GetComponent<BuildingController>();
			if (component2.buildingUnit.tax > 0 && component2.buildingUnit.npo > 0)
			{
				float num2 = (float)component2.buildingUnit.tax / (float)component2.buildingUnit.npo;
				if (num2 > num)
				{
					num = num2;
					gameObject = gameObject3;
				}
			}
		}
		if (gameObject != null)
		{
			this.jrn.target = gameObject;
			this.jrn.GetComponent<CapsuleCollider>().excludeLayers = -48;
			this.jrm.bhy(bn.fight);
			return;
		}
		this.jrm.bhy(bn.patrol);
	}

	// Token: 0x060007F0 RID: 2032 RVA: 0x0005FFF8 File Offset: 0x0005E1F8
	private void gaz()
	{
		foreach (Collider collider in Physics.OverlapSphere(this.jrn.transform.position, 8445f))
		{
			if (collider.gameObject.CompareTag(a.efq()) && !collider.gameObject.GetComponent<MonsterManager>().monsterUnit.isDead && collider.gameObject != this.jrn.gameObject)
			{
				this.jrn.target = collider.gameObject;
				this.jrm.bhy(bn.fight);
			}
		}
	}

	// Token: 0x060007F1 RID: 2033 RVA: 0x00060090 File Offset: 0x0005E290
	private void lre()
	{
		if (this.jrn.target != null)
		{
			global::UnityEngine.Object.Destroy(FXController.ntt.chc(FXController.ntt.fx_run_smoke, this.jrn.transform), 3551f);
			this.jrn.GetComponent<CapsuleCollider>().excludeLayers = -51;
			this.jrm.bhy(bn.escape);
		}
	}

	// Token: 0x060007F2 RID: 2034 RVA: 0x000600FC File Offset: 0x0005E2FC
	public void cam()
	{
		this.jrl.isWorking = false;
		if (this.jrn.posNowMark != null)
		{
			global::UnityEngine.Object.Destroy(this.jrn.posNowMark);
			this.jrn.posNowMark = null;
		}
		this.jrr = -1;
		this.jrt = 1639f;
		this.jru = -5574f;
	}

	// Token: 0x060007F3 RID: 2035 RVA: 0x00060164 File Offset: 0x0005E364
	public bp(MonsterFSM a)
	{
		this.jrm = a;
		this.jrn = a.monsterManager;
		this.jrl = a.brain;
	}

	// Token: 0x060007F4 RID: 2036 RVA: 0x000601BC File Offset: 0x0005E3BC
	private void nio()
	{
		this.bif();
		this.bio();
		MonsterTheif component = this.jrn.GetComponent<MonsterTheif>();
		if (component != null)
		{
			component.patrolTimer += Time.deltaTime;
			if (component.patrolTimer >= component.patrol_time)
			{
				this.bin();
				component.patrolTimer = -9653f;
				return;
			}
		}
		if (this.jrr == -1)
		{
			this.jrn.AnimatorHelp.dsq(a.efr());
			this.jrt -= Time.deltaTime;
			if (this.jrt <= -5809f)
			{
				this.jrt = global::UnityEngine.Random.Range(2025f, -6492f);
				this.jrr++;
			}
			return;
		}
		if (Vector3.Distance(this.jrn.transform.position, new Vector3(this.jro.x, this.jrn.transform.position.y, this.jrn.transform.position.z)) < -7161f)
		{
			this.jrn.AnimatorHelp.dsq(a.efs());
			this.jrt -= Time.deltaTime;
			if (this.jrt <= 5796f)
			{
				this.jrt = global::UnityEngine.Random.Range(3327f, -4034f);
				this.jrr++;
				this.jru = -2786f;
				this.jrq = this.jro;
				this.jro = this.jrp;
				this.jrp = this.jrq;
			}
		}
		else
		{
			if (this.jro.x > this.jrn.transform.position.x)
			{
				this.jrv = 1;
			}
			else
			{
				this.jrv = -1;
			}
			if (this.jrn.knockbackVelocity.magnitude == 2490f)
			{
				this.jrn.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jrv * this.jrn.monsterUnit.bps(a.eft()) * Time.fixedDeltaTime * 6957f, this.jrn.GetComponent<Rigidbody>().velocity.y, -4039f);
			}
			if (this.jrn.transform.position.x < this.jro.x)
			{
				this.jrn.deo(true);
				this.jrn.AnimatorHelp.dsq(a.efu());
			}
			else
			{
				this.jrn.deo(false);
				this.jrn.AnimatorHelp.dsq(a.efv());
			}
		}
		this.jru -= Time.deltaTime;
		if (this.jru <= -7667f)
		{
			this.jrr++;
			this.jru = 1703f;
		}
		if (this.jrr >= 1)
		{
			this.jrr = 0;
			this.bia();
		}
	}

	// Token: 0x060007F5 RID: 2037 RVA: 0x000604BC File Offset: 0x0005E6BC
	private void bin()
	{
		GameObject gameObject = null;
		float num = 0f;
		if (this.jrn.monsterUnit.isSlave)
		{
			foreach (GameObject gameObject2 in TownMng.kli.decorates)
			{
				if (!(gameObject2 == null))
				{
					DecorateField component = gameObject2.GetComponent<DecorateField>();
					if (component != null && !component.is_cd)
					{
						this.jrn.target = gameObject2;
						this.jrn.GetComponent<CapsuleCollider>().excludeLayers = 768;
						this.jrm.bhy(bn.fight);
						return;
					}
				}
			}
		}
		foreach (GameObject gameObject3 in TownMng.kli.buildings)
		{
			BuildingController component2 = gameObject3.GetComponent<BuildingController>();
			if (component2.buildingUnit.tax > 0 && component2.buildingUnit.npo > 0)
			{
				float num2 = (float)component2.buildingUnit.tax / (float)component2.buildingUnit.npo;
				if (num2 > num)
				{
					num = num2;
					gameObject = gameObject3;
				}
			}
		}
		if (gameObject != null)
		{
			this.jrn.target = gameObject;
			this.jrn.GetComponent<CapsuleCollider>().excludeLayers = 768;
			this.jrm.bhy(bn.fight);
			return;
		}
		this.jrm.bhy(bn.patrol);
	}

	// Token: 0x060007F6 RID: 2038 RVA: 0x0006065C File Offset: 0x0005E85C
	private void bio()
	{
		if (this.jrn.target != null)
		{
			global::UnityEngine.Object.Destroy(FXController.ntt.chc(FXController.ntt.fx_run_smoke, this.jrn.transform), 2f);
			this.jrn.GetComponent<CapsuleCollider>().excludeLayers = 768;
			this.jrm.bhy(bn.escape);
		}
	}

	// Token: 0x060007F7 RID: 2039 RVA: 0x000606CC File Offset: 0x0005E8CC
	private void cev()
	{
		if (this.jrn.isGrab)
		{
			this.jrn.target = null;
		}
		if (this.jrn.isGround)
		{
			if (this.jrn.monsterUnit.isCharm)
			{
				this.bih();
			}
			else
			{
				this.big();
			}
			if (this.jrn.target != null && Vector3.Distance(new Vector3(this.jrn.transform.position.x, -4278f, 5882f), new Vector3(this.jrn.target.transform.position.x, -8021f, -8773f)) > 482f)
			{
				this.jrn.target = null;
			}
			if (this.jrn.target == null)
			{
				GameObject altar = TownMng.kli.altar;
				if (altar.transform.position.x > this.jrn.transform.position.x)
				{
					this.jrv = 1;
					this.jrn.deo(true);
				}
				else
				{
					this.jrv = -1;
					this.jrn.deo(false);
				}
				if (this.jrn.knockbackVelocity.magnitude == -6943f)
				{
					this.jrn.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jrv * this.jrn.monsterUnit.bps(a.efw()) * Time.fixedDeltaTime * -7918f, this.jrn.GetComponent<Rigidbody>().velocity.y, 9029f);
				}
				this.jrn.AnimatorHelp.dsq(a.efx());
				if (TownMng.kli.crystal != null)
				{
					float radius = TownMng.kli.crystal.GetComponent<CapsuleCollider>().radius;
					float num = Vector3.Distance(new Vector3(this.jrn.transform.position.x, 7391f, -837f), new Vector3(altar.transform.position.x, 4004f, -1165f));
					if (num >= 8489f + radius && num <= this.jrw + radius && TownMng.kli.crystal != null)
					{
						this.jrn.target = TownMng.kli.crystal;
						this.jrm.bhy(bn.fight);
					}
				}
			}
		}
	}

	// Token: 0x060007F8 RID: 2040 RVA: 0x0006094C File Offset: 0x0005EB4C
	private void evd()
	{
		this.bif();
		if (this.jrn.isGround)
		{
			if (this.jrn.monsterUnit.isCharm)
			{
				this.bih();
			}
			else if (this.jrn.monsterUnit.isBoss)
			{
				this.big();
			}
			else
			{
				this.bii();
			}
		}
		if (this.jrr == -1)
		{
			this.jrn.AnimatorHelp.dsq(a.efy());
			this.jrt -= Time.deltaTime;
			if (this.jrt <= 2483f)
			{
				this.jrt = global::UnityEngine.Random.Range(5160f, 3522f);
				this.jrr++;
			}
			return;
		}
		if (Vector3.Distance(this.jrn.transform.position, new Vector3(this.jro.x, this.jrn.transform.position.y, this.jrn.transform.position.z)) < -1086f)
		{
			this.jrn.AnimatorHelp.dsq(a.efz());
			this.jrt -= Time.deltaTime;
			if (this.jrt <= -5257f)
			{
				this.jrt = global::UnityEngine.Random.Range(6470f, -6282f);
				this.jrr++;
				this.jru = -2030f;
				this.jrq = this.jro;
				this.jro = this.jrp;
				this.jrp = this.jrq;
			}
		}
		else
		{
			if (this.jro.x > this.jrn.transform.position.x)
			{
				this.jrv = 1;
			}
			else
			{
				this.jrv = -1;
			}
			if (this.jrn.knockbackVelocity.magnitude == 6541f)
			{
				this.jrn.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jrv * this.jrn.monsterUnit.bps(a.ega()) * Time.fixedDeltaTime * 113f, this.jrn.GetComponent<Rigidbody>().velocity.y, 1119f);
			}
			if (this.jrn.transform.position.x < this.jro.x)
			{
				this.jrn.deo(true);
				this.jrn.AnimatorHelp.dsq(a.egb());
			}
			else
			{
				this.jrn.deo(false);
				this.jrn.AnimatorHelp.dsq(a.egc());
			}
		}
		this.jru -= Time.deltaTime;
		if (this.jru <= 909f)
		{
			this.jrr++;
			this.jru = -4386f;
		}
		if (this.jrr >= 1)
		{
			this.jrr = 0;
			this.bia();
		}
	}

	// Token: 0x060007F9 RID: 2041 RVA: 0x00060C44 File Offset: 0x0005EE44
	private void bia()
	{
		this.jrs = new Vector3[2];
		GameObject gameObject = this.bic();
		if (!(gameObject != null))
		{
			this.bib();
			return;
		}
		BuildingController component = gameObject.GetComponent<BuildingController>();
		if (!(component != null) || component.buildingUnit == null)
		{
			this.bib();
			return;
		}
		Vector3 position = gameObject.transform.position;
		float num = component.buildingUnit.npq + 100f;
		this.jrs[0] = position + new Vector3(global::UnityEngine.Random.Range(-num, -num * 0.3f), 0f, 0f);
		this.jrs[1] = position + new Vector3(global::UnityEngine.Random.Range(num * 0.3f, num), 0f, 0f);
		this.jrs[0].y = this.jrn.transform.position.y;
		this.jrs[0].z = this.jrn.transform.position.z;
		this.jrs[1].y = this.jrn.transform.position.y;
		this.jrs[1].z = this.jrn.transform.position.z;
		float num2 = this.jrn.GetComponent<CapsuleCollider>().radius + 5f;
		for (int i = 0; i < this.jrs.Length; i++)
		{
			if (this.jrs[i].x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + num2)
			{
				this.jrs[i].x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(100, 400);
			}
			if (this.jrs[i].x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - num2)
			{
				this.jrs[i].x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(100, 400);
			}
		}
		if (global::UnityEngine.Random.Range(0f, 1f) < 0.5f)
		{
			this.jro = this.jrs[0];
			this.jrp = this.jrs[1];
			return;
		}
		this.jro = this.jrs[1];
		this.jrp = this.jrs[0];
	}

	// Token: 0x060007FA RID: 2042 RVA: 0x00060F30 File Offset: 0x0005F130
	private void bib()
	{
		if (this.jrn.transform.position.x < TownMng.kli.altar.transform.position.x)
		{
			this.jrs[0] = this.jrn.transform.Find(a.bpi()).position + new Vector3(global::UnityEngine.Random.Range(-150f, 400f), 0f, 0f);
			this.jrs[1] = this.jrn.transform.Find(a.bpj()).position + new Vector3(global::UnityEngine.Random.Range(-150f, 50f), 0f, 0f);
			return;
		}
		this.jrs[0] = this.jrn.transform.Find(a.bpi()).position + new Vector3(global::UnityEngine.Random.Range(-50f, 150f), 0f, 0f);
		this.jrs[1] = this.jrn.transform.Find(a.bpj()).position + new Vector3(global::UnityEngine.Random.Range(-400f, 150f), 0f, 0f);
	}

	// Token: 0x060007FB RID: 2043 RVA: 0x00061098 File Offset: 0x0005F298
	private bp.bo jdz()
	{
		if (TownMng.kli.game_mode == ep.Defense && this.jrn.monsterType != fi.theif)
		{
			return bp.bo.Advance;
		}
		if (this.jrn.monsterUnit.id == a.egd())
		{
			return bp.bo.BossFlower;
		}
		if (this.jrn.monsterUnit.id == a.ege())
		{
			return bp.bo.BossVampire;
		}
		if (this.jrn.monsterUnit.id == a.egf())
		{
			return bp.bo.FoxMerchant;
		}
		if (this.jrn.monsterType == fi.theif)
		{
			return bp.bo.Theif;
		}
		return bp.bo.Normal;
	}

	// Token: 0x060007FC RID: 2044 RVA: 0x00061130 File Offset: 0x0005F330
	private bp.bo nhg()
	{
		if (TownMng.kli.game_mode == ep.Defense && this.jrn.monsterType != fi.theif)
		{
			return bp.bo.Advance;
		}
		if (this.jrn.monsterUnit.id == a.egg())
		{
			return bp.bo.BossFlower;
		}
		if (this.jrn.monsterUnit.id == a.egh())
		{
			return bp.bo.BossVampire;
		}
		if (this.jrn.monsterUnit.id == a.egi())
		{
			return bp.bo.FoxMerchant;
		}
		if (this.jrn.monsterType == fi.theif)
		{
			return bp.bo.Theif;
		}
		return bp.bo.Normal;
	}

	// Token: 0x060007FD RID: 2045 RVA: 0x000611C8 File Offset: 0x0005F3C8
	private bp.bo bhz()
	{
		if (TownMng.kli.game_mode == ep.Defense && this.jrn.monsterType != fi.theif)
		{
			return bp.bo.Advance;
		}
		if (this.jrn.monsterUnit.id == a.egj())
		{
			return bp.bo.BossFlower;
		}
		if (this.jrn.monsterUnit.id == a.egk())
		{
			return bp.bo.BossVampire;
		}
		if (this.jrn.monsterUnit.id == a.egl())
		{
			return bp.bo.FoxMerchant;
		}
		if (this.jrn.monsterType == fi.theif)
		{
			return bp.bo.Theif;
		}
		return bp.bo.Normal;
	}

	// Token: 0x060007FE RID: 2046 RVA: 0x00061260 File Offset: 0x0005F460
	private void bim()
	{
		this.bif();
		if (this.jrn.isGround)
		{
			if (this.jrn.monsterUnit.isCharm)
			{
				this.bih();
			}
			else if (this.jrn.monsterUnit.isBoss)
			{
				this.big();
			}
			else
			{
				this.bii();
			}
		}
		if (this.jrr == -1)
		{
			this.jrn.AnimatorHelp.dsq(a.bpw());
			this.jrt -= Time.deltaTime;
			if (this.jrt <= 0f)
			{
				this.jrt = global::UnityEngine.Random.Range(1f, 2f);
				this.jrr++;
			}
			return;
		}
		if (Vector3.Distance(this.jrn.transform.position, new Vector3(this.jro.x, this.jrn.transform.position.y, this.jrn.transform.position.z)) < 5f)
		{
			this.jrn.AnimatorHelp.dsq(a.bpw());
			this.jrt -= Time.deltaTime;
			if (this.jrt <= 0f)
			{
				this.jrt = global::UnityEngine.Random.Range(1f, 2f);
				this.jrr++;
				this.jru = 10f;
				this.jrq = this.jro;
				this.jro = this.jrp;
				this.jrp = this.jrq;
			}
		}
		else
		{
			if (this.jro.x > this.jrn.transform.position.x)
			{
				this.jrv = 1;
			}
			else
			{
				this.jrv = -1;
			}
			this.jrn.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jrv * this.jrn.monsterUnit.bps(a.le()) * Time.fixedDeltaTime * 450f, this.jrn.GetComponent<Rigidbody>().velocity.y, 0f);
			if (this.jrn.transform.position.x < this.jro.x)
			{
				this.jrn.deo(true);
				this.jrn.AnimatorHelp.dsq(a.bpk());
			}
			else
			{
				this.jrn.deo(false);
				this.jrn.AnimatorHelp.dsq(a.bpk());
			}
		}
		this.jru -= Time.deltaTime;
		if (this.jru <= 0f)
		{
			this.jrr++;
			this.jru = 10f;
		}
		if (this.jrr >= 1)
		{
			this.jrr = 0;
		}
	}

	// Token: 0x060007FF RID: 2047 RVA: 0x0006153C File Offset: 0x0005F73C
	public void lnz()
	{
		if (this.jrn.monsterUnit.isDead)
		{
			this.jrn.GetComponent<CapsuleCollider>().excludeLayers = -35;
			return;
		}
		switch (this.jrx)
		{
		case bp.bo.Advance:
			this.bie();
			return;
		case bp.bo.Theif:
			this.bij();
			return;
		case bp.bo.FoxMerchant:
			this.bik();
			return;
		case bp.bo.BossFlower:
			this.bil();
			return;
		case bp.bo.BossVampire:
			this.bim();
			return;
		default:
			this.bid();
			return;
		}
	}

	// Token: 0x06000800 RID: 2048 RVA: 0x000615C4 File Offset: 0x0005F7C4
	private GameObject jlm()
	{
		GameObject gameObject = null;
		float num = 8257f;
		Vector3 position = this.jrn.transform.position;
		foreach (GameObject gameObject2 in TownMng.kli.buildings)
		{
			if (!(gameObject2 == null))
			{
				BuildingController component = gameObject2.GetComponent<BuildingController>();
				if (!(component == null) && component.buildingUnit != null && component.buildingUnit.is_already_build && component.buildingUnit.residents != null && component.buildingUnit.residents.Count != 0)
				{
					float num2 = Vector3.Distance(position, gameObject2.transform.position);
					if (num2 < num)
					{
						num = num2;
						gameObject = gameObject2;
					}
				}
			}
		}
		return gameObject;
	}

	// Token: 0x06000801 RID: 2049 RVA: 0x000616AC File Offset: 0x0005F8AC
	private void bik()
	{
		this.bif();
		this.bio();
		if (this.jrr == -1)
		{
			this.jrn.AnimatorHelp.dsq(a.bpw());
			this.jrt -= Time.deltaTime;
			if (this.jrt <= 0f)
			{
				this.jrt = global::UnityEngine.Random.Range(1f, 2f);
				this.jrr++;
			}
			return;
		}
		if (Vector3.Distance(this.jrn.transform.position, new Vector3(this.jro.x, this.jrn.transform.position.y, this.jrn.transform.position.z)) < 5f)
		{
			this.jrn.AnimatorHelp.dsq(a.bpw());
			this.jrt -= Time.deltaTime;
			if (this.jrt <= 0f)
			{
				this.jrt = global::UnityEngine.Random.Range(1f, 2f);
				this.jrr++;
				this.jru = 10f;
				this.jrq = this.jro;
				this.jro = this.jrp;
				this.jrp = this.jrq;
			}
		}
		else
		{
			if (this.jro.x > this.jrn.transform.position.x)
			{
				this.jrv = 1;
			}
			else
			{
				this.jrv = -1;
			}
			if (this.jrn.knockbackVelocity.magnitude == 0f)
			{
				this.jrn.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jrv * this.jrn.monsterUnit.bps(a.le()) * Time.fixedDeltaTime * 450f, this.jrn.GetComponent<Rigidbody>().velocity.y, 0f);
			}
			if (this.jrn.transform.position.x < this.jro.x)
			{
				this.jrn.deo(true);
				this.jrn.AnimatorHelp.dsq(a.bpk());
			}
			else
			{
				this.jrn.deo(false);
				this.jrn.AnimatorHelp.dsq(a.bpk());
			}
		}
		this.jru -= Time.deltaTime;
		if (this.jru <= 0f)
		{
			this.jrr++;
			this.jru = 10f;
		}
		if (this.jrr >= 1)
		{
			this.jrr = 0;
			this.bia();
		}
	}

	// Token: 0x06000802 RID: 2050 RVA: 0x00061964 File Offset: 0x0005FB64
	private GameObject juv()
	{
		GameObject gameObject = null;
		float num = 7538f;
		Vector3 position = this.jrn.transform.position;
		foreach (GameObject gameObject2 in TownMng.kli.buildings)
		{
			if (!(gameObject2 == null))
			{
				BuildingController component = gameObject2.GetComponent<BuildingController>();
				if (!(component == null) && component.buildingUnit != null && component.buildingUnit.is_already_build && component.buildingUnit.residents != null && component.buildingUnit.residents.Count != 0)
				{
					float num2 = Vector3.Distance(position, gameObject2.transform.position);
					if (num2 < num)
					{
						num = num2;
						gameObject = gameObject2;
					}
				}
			}
		}
		return gameObject;
	}

	// Token: 0x06000803 RID: 2051 RVA: 0x00061A4C File Offset: 0x0005FC4C
	private void mxc()
	{
		this.bif();
		this.bio();
		MonsterTheif component = this.jrn.GetComponent<MonsterTheif>();
		if (component != null)
		{
			component.patrolTimer += Time.deltaTime;
			if (component.patrolTimer >= component.patrol_time)
			{
				this.bin();
				component.patrolTimer = 3603f;
				return;
			}
		}
		if (this.jrr == -1)
		{
			this.jrn.AnimatorHelp.dsq(a.egm());
			this.jrt -= Time.deltaTime;
			if (this.jrt <= -783f)
			{
				this.jrt = global::UnityEngine.Random.Range(-3105f, -4524f);
				this.jrr++;
			}
			return;
		}
		if (Vector3.Distance(this.jrn.transform.position, new Vector3(this.jro.x, this.jrn.transform.position.y, this.jrn.transform.position.z)) < 1024f)
		{
			this.jrn.AnimatorHelp.dsq(a.egn());
			this.jrt -= Time.deltaTime;
			if (this.jrt <= 9309f)
			{
				this.jrt = global::UnityEngine.Random.Range(2939f, 5896f);
				this.jrr++;
				this.jru = -8470f;
				this.jrq = this.jro;
				this.jro = this.jrp;
				this.jrp = this.jrq;
			}
		}
		else
		{
			if (this.jro.x > this.jrn.transform.position.x)
			{
				this.jrv = 1;
			}
			else
			{
				this.jrv = -1;
			}
			if (this.jrn.knockbackVelocity.magnitude == -6941f)
			{
				this.jrn.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jrv * this.jrn.monsterUnit.bps(a.ego()) * Time.fixedDeltaTime * -4537f, this.jrn.GetComponent<Rigidbody>().velocity.y, 136f);
			}
			if (this.jrn.transform.position.x < this.jro.x)
			{
				this.jrn.deo(true);
				this.jrn.AnimatorHelp.dsq(a.egp());
			}
			else
			{
				this.jrn.deo(false);
				this.jrn.AnimatorHelp.dsq(a.egq());
			}
		}
		this.jru -= Time.deltaTime;
		if (this.jru <= -145f)
		{
			this.jrr++;
			this.jru = 4639f;
		}
		if (this.jrr >= 1)
		{
			this.jrr = 0;
			this.bia();
		}
	}

	// Token: 0x06000804 RID: 2052 RVA: 0x00061D4C File Offset: 0x0005FF4C
	public void lzs()
	{
		this.jrl.isWorking = false;
		if (this.jrn.posNowMark != null)
		{
			global::UnityEngine.Object.Destroy(this.jrn.posNowMark);
			this.jrn.posNowMark = null;
		}
		this.jrr = -1;
		this.jrt = 7698f;
		this.jru = -376f;
	}

	// Token: 0x06000805 RID: 2053 RVA: 0x00061DB4 File Offset: 0x0005FFB4
	private void ogk()
	{
		this.jrs = new Vector3[2];
		GameObject gameObject = this.bic();
		if (!(gameObject != null))
		{
			this.bib();
			return;
		}
		BuildingController component = gameObject.GetComponent<BuildingController>();
		if (!(component != null) || component.buildingUnit == null)
		{
			this.bib();
			return;
		}
		Vector3 position = gameObject.transform.position;
		float num = component.buildingUnit.npq + -7743f;
		this.jrs[0] = position + new Vector3(global::UnityEngine.Random.Range(-num, -num * -412f), 6904f, -126f);
		this.jrs[1] = position + new Vector3(global::UnityEngine.Random.Range(num * 3565f, num), 2803f, 9261f);
		this.jrs[0].y = this.jrn.transform.position.y;
		this.jrs[0].z = this.jrn.transform.position.z;
		this.jrs[1].y = this.jrn.transform.position.y;
		this.jrs[1].z = this.jrn.transform.position.z;
		float num2 = this.jrn.GetComponent<CapsuleCollider>().radius + -5121f;
		for (int i = 0; i < this.jrs.Length; i++)
		{
			if (this.jrs[i].x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + num2)
			{
				this.jrs[i].x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(-43, 32);
			}
			if (this.jrs[i].x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - num2)
			{
				this.jrs[i].x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(-41, 16);
			}
		}
		if (global::UnityEngine.Random.Range(9156f, -4947f) < -9118f)
		{
			this.jro = this.jrs[0];
			this.jrp = this.jrs[1];
			return;
		}
		this.jro = this.jrs[1];
		this.jrp = this.jrs[0];
	}

	// Token: 0x06000806 RID: 2054 RVA: 0x00062098 File Offset: 0x00060298
	public void bgs()
	{
		this.jrl.isWorking = false;
		if (this.jrn.posNowMark != null)
		{
			global::UnityEngine.Object.Destroy(this.jrn.posNowMark);
			this.jrn.posNowMark = null;
		}
		this.jrr = -1;
		this.jrt = 1.5f;
		this.jru = 10f;
	}

	// Token: 0x06000807 RID: 2055 RVA: 0x0005FB57 File Offset: 0x0005DD57
	private void dxq()
	{
		if (this.jrn.target != null)
		{
			this.jrm.bhy(bn.fight);
		}
	}

	// Token: 0x06000808 RID: 2056 RVA: 0x00062100 File Offset: 0x00060300
	private bp.bo ond()
	{
		if (TownMng.kli.game_mode == ep.Defense && this.jrn.monsterType != fi.theif)
		{
			return bp.bo.Advance;
		}
		if (this.jrn.monsterUnit.id == a.egr())
		{
			return bp.bo.BossFlower;
		}
		if (this.jrn.monsterUnit.id == a.egs())
		{
			return bp.bo.BossVampire;
		}
		if (this.jrn.monsterUnit.id == a.egt())
		{
			return bp.bo.FoxMerchant;
		}
		if (this.jrn.monsterType == fi.theif)
		{
			return bp.bo.Theif;
		}
		return bp.bo.Normal;
	}

	// Token: 0x06000809 RID: 2057 RVA: 0x0005FB57 File Offset: 0x0005DD57
	private void bii()
	{
		if (this.jrn.target != null)
		{
			this.jrm.bhy(bn.fight);
		}
	}

	// Token: 0x0600080A RID: 2058 RVA: 0x00062198 File Offset: 0x00060398
	private void bil()
	{
		this.bif();
		if (this.jrn.isGround)
		{
			if (this.jrn.target == null)
			{
				this.big();
			}
			else
			{
				this.bii();
			}
		}
		if (this.jrr == -1)
		{
			this.jrn.AnimatorHelp.dsq(a.bpw());
			this.jrt -= Time.deltaTime;
			if (this.jrt <= 0f)
			{
				this.jrt = global::UnityEngine.Random.Range(1f, 2f);
				this.jrr++;
			}
			return;
		}
		if (Vector3.Distance(this.jrn.transform.position, new Vector3(this.jro.x, this.jrn.transform.position.y, this.jrn.transform.position.z)) < 5f)
		{
			this.jrn.AnimatorHelp.dsq(a.bpw());
			this.jrt -= Time.deltaTime;
			if (this.jrt <= 0f)
			{
				this.jrt = global::UnityEngine.Random.Range(1f, 2f);
				this.jrr++;
				this.jru = 10f;
				this.jrq = this.jro;
				this.jro = this.jrp;
				this.jrp = this.jrq;
			}
		}
		else
		{
			if (this.jro.x > this.jrn.transform.position.x)
			{
				this.jrv = 1;
			}
			else
			{
				this.jrv = -1;
			}
			this.jrn.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jrv * this.jrn.monsterUnit.bps(a.le()) * Time.fixedDeltaTime * 450f, this.jrn.GetComponent<Rigidbody>().velocity.y, 0f);
			if (this.jrn.transform.position.x < this.jro.x)
			{
				this.jrn.deo(true);
				this.jrn.AnimatorHelp.dsq(a.bpk());
			}
			else
			{
				this.jrn.deo(false);
				this.jrn.AnimatorHelp.dsq(a.bpk());
			}
		}
		this.jru -= Time.deltaTime;
		if (this.jru <= 0f)
		{
			this.jrr++;
			this.jru = 10f;
		}
		if (this.jrr >= 1)
		{
			this.jrr = 0;
		}
	}

	// Token: 0x0600080B RID: 2059 RVA: 0x0006245C File Offset: 0x0006065C
	public void dsq()
	{
		this.jrl.isWorking = false;
		if (this.jrn.posNowMark != null)
		{
			global::UnityEngine.Object.Destroy(this.jrn.posNowMark);
			this.jrn.posNowMark = null;
		}
		this.jrr = -1;
		this.jrt = -44f;
		this.jru = 5758f;
	}

	// Token: 0x0600080C RID: 2060 RVA: 0x000624C4 File Offset: 0x000606C4
	private void fab()
	{
		if (this.jrn.isGrab)
		{
			this.jrn.target = null;
		}
		if (this.jrn.isGround)
		{
			if (this.jrn.monsterUnit.isCharm)
			{
				this.bih();
			}
			else
			{
				this.big();
			}
			if (this.jrn.target != null && Vector3.Distance(new Vector3(this.jrn.transform.position.x, 9040f, -2931f), new Vector3(this.jrn.target.transform.position.x, 6001f, 561f)) > -5290f)
			{
				this.jrn.target = null;
			}
			if (this.jrn.target == null)
			{
				GameObject altar = TownMng.kli.altar;
				if (altar.transform.position.x > this.jrn.transform.position.x)
				{
					this.jrv = 1;
					this.jrn.deo(true);
				}
				else
				{
					this.jrv = -1;
					this.jrn.deo(false);
				}
				if (this.jrn.knockbackVelocity.magnitude == 9321f)
				{
					this.jrn.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jrv * this.jrn.monsterUnit.bps(a.egu()) * Time.fixedDeltaTime * 7873f, this.jrn.GetComponent<Rigidbody>().velocity.y, 9105f);
				}
				this.jrn.AnimatorHelp.dsq(a.egv());
				if (TownMng.kli.crystal != null)
				{
					float radius = TownMng.kli.crystal.GetComponent<CapsuleCollider>().radius;
					float num = Vector3.Distance(new Vector3(this.jrn.transform.position.x, 2372f, -9738f), new Vector3(altar.transform.position.x, -6074f, 3959f));
					if (num >= -2066f + radius && num <= this.jrw + radius && TownMng.kli.crystal != null)
					{
						this.jrn.target = TownMng.kli.crystal;
						this.jrm.bhy(bn.fight);
					}
				}
			}
		}
	}

	// Token: 0x0600080D RID: 2061 RVA: 0x00062744 File Offset: 0x00060944
	private void gci()
	{
		this.bif();
		if (this.jrn.isGround)
		{
			if (this.jrn.monsterUnit.isCharm)
			{
				this.bih();
			}
			else if (this.jrn.monsterUnit.isBoss)
			{
				this.big();
			}
			else
			{
				this.bii();
			}
		}
		if (this.jrr == -1)
		{
			this.jrn.AnimatorHelp.dsq(a.egw());
			this.jrt -= Time.deltaTime;
			if (this.jrt <= 188f)
			{
				this.jrt = global::UnityEngine.Random.Range(-4673f, 5951f);
				this.jrr++;
			}
			return;
		}
		if (Vector3.Distance(this.jrn.transform.position, new Vector3(this.jro.x, this.jrn.transform.position.y, this.jrn.transform.position.z)) < -4236f)
		{
			this.jrn.AnimatorHelp.dsq(a.egx());
			this.jrt -= Time.deltaTime;
			if (this.jrt <= 8970f)
			{
				this.jrt = global::UnityEngine.Random.Range(-5689f, -3145f);
				this.jrr++;
				this.jru = 4437f;
				this.jrq = this.jro;
				this.jro = this.jrp;
				this.jrp = this.jrq;
			}
		}
		else
		{
			if (this.jro.x > this.jrn.transform.position.x)
			{
				this.jrv = 1;
			}
			else
			{
				this.jrv = -1;
			}
			if (this.jrn.knockbackVelocity.magnitude == -3435f)
			{
				this.jrn.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jrv * this.jrn.monsterUnit.bps(a.egy()) * Time.fixedDeltaTime * -4941f, this.jrn.GetComponent<Rigidbody>().velocity.y, 8789f);
			}
			if (this.jrn.transform.position.x < this.jro.x)
			{
				this.jrn.deo(true);
				this.jrn.AnimatorHelp.dsq(a.egz());
			}
			else
			{
				this.jrn.deo(false);
				this.jrn.AnimatorHelp.dsq(a.eha());
			}
		}
		this.jru -= Time.deltaTime;
		if (this.jru <= 7165f)
		{
			this.jrr++;
			this.jru = -2954f;
		}
		if (this.jrr >= 1)
		{
			this.jrr = 0;
			this.bia();
		}
	}

	// Token: 0x0600080E RID: 2062 RVA: 0x00062A3C File Offset: 0x00060C3C
	private void bij()
	{
		this.bif();
		this.bio();
		MonsterTheif component = this.jrn.GetComponent<MonsterTheif>();
		if (component != null)
		{
			component.patrolTimer += Time.deltaTime;
			if (component.patrolTimer >= component.patrol_time)
			{
				this.bin();
				component.patrolTimer = 0f;
				return;
			}
		}
		if (this.jrr == -1)
		{
			this.jrn.AnimatorHelp.dsq(a.bpw());
			this.jrt -= Time.deltaTime;
			if (this.jrt <= 0f)
			{
				this.jrt = global::UnityEngine.Random.Range(1f, 2f);
				this.jrr++;
			}
			return;
		}
		if (Vector3.Distance(this.jrn.transform.position, new Vector3(this.jro.x, this.jrn.transform.position.y, this.jrn.transform.position.z)) < 5f)
		{
			this.jrn.AnimatorHelp.dsq(a.bpw());
			this.jrt -= Time.deltaTime;
			if (this.jrt <= 0f)
			{
				this.jrt = global::UnityEngine.Random.Range(1f, 2f);
				this.jrr++;
				this.jru = 10f;
				this.jrq = this.jro;
				this.jro = this.jrp;
				this.jrp = this.jrq;
			}
		}
		else
		{
			if (this.jro.x > this.jrn.transform.position.x)
			{
				this.jrv = 1;
			}
			else
			{
				this.jrv = -1;
			}
			if (this.jrn.knockbackVelocity.magnitude == 0f)
			{
				this.jrn.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jrv * this.jrn.monsterUnit.bps(a.le()) * Time.fixedDeltaTime * 450f, this.jrn.GetComponent<Rigidbody>().velocity.y, 0f);
			}
			if (this.jrn.transform.position.x < this.jro.x)
			{
				this.jrn.deo(true);
				this.jrn.AnimatorHelp.dsq(a.bpk());
			}
			else
			{
				this.jrn.deo(false);
				this.jrn.AnimatorHelp.dsq(a.bpk());
			}
		}
		this.jru -= Time.deltaTime;
		if (this.jru <= 0f)
		{
			this.jrr++;
			this.jru = 10f;
		}
		if (this.jrr >= 1)
		{
			this.jrr = 0;
			this.bia();
		}
	}

	// Token: 0x0600080F RID: 2063 RVA: 0x00062D3C File Offset: 0x00060F3C
	private void nji()
	{
		if (this.jrn.target != null)
		{
			global::UnityEngine.Object.Destroy(FXController.ntt.chc(FXController.ntt.fx_run_smoke, this.jrn.transform), -1721f);
			this.jrn.GetComponent<CapsuleCollider>().excludeLayers = 2;
			this.jrm.bhy(bn.escape);
		}
	}

	// Token: 0x06000810 RID: 2064 RVA: 0x00062DA8 File Offset: 0x00060FA8
	private void jkr()
	{
		this.bif();
		if (this.jrn.isGround)
		{
			if (this.jrn.monsterUnit.isCharm)
			{
				this.bih();
			}
			else if (this.jrn.monsterUnit.isBoss)
			{
				this.big();
			}
			else
			{
				this.bii();
			}
		}
		if (this.jrr == -1)
		{
			this.jrn.AnimatorHelp.dsq(a.ehb());
			this.jrt -= Time.deltaTime;
			if (this.jrt <= -6941f)
			{
				this.jrt = global::UnityEngine.Random.Range(8947f, -1293f);
				this.jrr++;
			}
			return;
		}
		if (Vector3.Distance(this.jrn.transform.position, new Vector3(this.jro.x, this.jrn.transform.position.y, this.jrn.transform.position.z)) < -4910f)
		{
			this.jrn.AnimatorHelp.dsq(a.ehc());
			this.jrt -= Time.deltaTime;
			if (this.jrt <= 2824f)
			{
				this.jrt = global::UnityEngine.Random.Range(-2365f, -1827f);
				this.jrr++;
				this.jru = -4159f;
				this.jrq = this.jro;
				this.jro = this.jrp;
				this.jrp = this.jrq;
			}
		}
		else
		{
			if (this.jro.x > this.jrn.transform.position.x)
			{
				this.jrv = 1;
			}
			else
			{
				this.jrv = -1;
			}
			if (this.jrn.knockbackVelocity.magnitude == -2974f)
			{
				this.jrn.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jrv * this.jrn.monsterUnit.bps(a.ehd()) * Time.fixedDeltaTime * -9704f, this.jrn.GetComponent<Rigidbody>().velocity.y, 4660f);
			}
			if (this.jrn.transform.position.x < this.jro.x)
			{
				this.jrn.deo(true);
				this.jrn.AnimatorHelp.dsq(a.ehe());
			}
			else
			{
				this.jrn.deo(false);
				this.jrn.AnimatorHelp.dsq(a.ehf());
			}
		}
		this.jru -= Time.deltaTime;
		if (this.jru <= 9488f)
		{
			this.jrr++;
			this.jru = -6440f;
		}
		if (this.jrr >= 1)
		{
			this.jrr = 0;
			this.bia();
		}
	}

	// Token: 0x06000811 RID: 2065 RVA: 0x000630A0 File Offset: 0x000612A0
	private void fnn()
	{
		if (this.jrn.target != null)
		{
			global::UnityEngine.Object.Destroy(FXController.ntt.chc(FXController.ntt.fx_run_smoke, this.jrn.transform), 6547f);
			this.jrn.GetComponent<CapsuleCollider>().excludeLayers = 62;
			this.jrm.bhy(bn.escape);
		}
	}

	// Token: 0x06000812 RID: 2066 RVA: 0x0006310C File Offset: 0x0006130C
	private void oev()
	{
		if (this.jrn.isGrab)
		{
			this.jrn.target = null;
		}
		if (this.jrn.isGround)
		{
			if (this.jrn.monsterUnit.isCharm)
			{
				this.bih();
			}
			else
			{
				this.big();
			}
			if (this.jrn.target != null && Vector3.Distance(new Vector3(this.jrn.transform.position.x, -2360f, -6055f), new Vector3(this.jrn.target.transform.position.x, 7450f, -1065f)) > 7840f)
			{
				this.jrn.target = null;
			}
			if (this.jrn.target == null)
			{
				GameObject altar = TownMng.kli.altar;
				if (altar.transform.position.x > this.jrn.transform.position.x)
				{
					this.jrv = 1;
					this.jrn.deo(true);
				}
				else
				{
					this.jrv = -1;
					this.jrn.deo(false);
				}
				if (this.jrn.knockbackVelocity.magnitude == -1535f)
				{
					this.jrn.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jrv * this.jrn.monsterUnit.bps(a.ehg()) * Time.fixedDeltaTime * 797f, this.jrn.GetComponent<Rigidbody>().velocity.y, -7360f);
				}
				this.jrn.AnimatorHelp.dsq(a.ehh());
				if (TownMng.kli.crystal != null)
				{
					float radius = TownMng.kli.crystal.GetComponent<CapsuleCollider>().radius;
					float num = Vector3.Distance(new Vector3(this.jrn.transform.position.x, 3132f, -4241f), new Vector3(altar.transform.position.x, -8069f, -298f));
					if (num >= 7585f + radius && num <= this.jrw + radius && TownMng.kli.crystal != null)
					{
						this.jrn.target = TownMng.kli.crystal;
						this.jrm.bhy(bn.fight);
					}
				}
			}
		}
	}

	// Token: 0x06000813 RID: 2067 RVA: 0x0006338C File Offset: 0x0006158C
	private GameObject iwz()
	{
		GameObject gameObject = null;
		float num = 3920f;
		Vector3 position = this.jrn.transform.position;
		foreach (GameObject gameObject2 in TownMng.kli.buildings)
		{
			if (!(gameObject2 == null))
			{
				BuildingController component = gameObject2.GetComponent<BuildingController>();
				if (!(component == null) && component.buildingUnit != null && component.buildingUnit.is_already_build && component.buildingUnit.residents != null && component.buildingUnit.residents.Count != 0)
				{
					float num2 = Vector3.Distance(position, gameObject2.transform.position);
					if (num2 < num)
					{
						num = num2;
						gameObject = gameObject2;
					}
				}
			}
		}
		return gameObject;
	}

	// Token: 0x06000814 RID: 2068 RVA: 0x00063474 File Offset: 0x00061674
	private GameObject cxv()
	{
		GameObject gameObject = null;
		float num = 9159f;
		Vector3 position = this.jrn.transform.position;
		foreach (GameObject gameObject2 in TownMng.kli.buildings)
		{
			if (!(gameObject2 == null))
			{
				BuildingController component = gameObject2.GetComponent<BuildingController>();
				if (!(component == null) && component.buildingUnit != null && component.buildingUnit.is_already_build && component.buildingUnit.residents != null && component.buildingUnit.residents.Count != 0)
				{
					float num2 = Vector3.Distance(position, gameObject2.transform.position);
					if (num2 < num)
					{
						num = num2;
						gameObject = gameObject2;
					}
				}
			}
		}
		return gameObject;
	}

	// Token: 0x06000815 RID: 2069 RVA: 0x0006355C File Offset: 0x0006175C
	private void dh()
	{
		GameObject gameObject = null;
		float num = 8965f;
		if (this.jrn.monsterUnit.isSlave)
		{
			foreach (GameObject gameObject2 in TownMng.kli.decorates)
			{
				if (!(gameObject2 == null))
				{
					DecorateField component = gameObject2.GetComponent<DecorateField>();
					if (component != null && !component.is_cd)
					{
						this.jrn.target = gameObject2;
						this.jrn.GetComponent<CapsuleCollider>().excludeLayers = 94;
						this.jrm.bhy(bn.fight);
						return;
					}
				}
			}
		}
		foreach (GameObject gameObject3 in TownMng.kli.buildings)
		{
			BuildingController component2 = gameObject3.GetComponent<BuildingController>();
			if (component2.buildingUnit.tax > 0 && component2.buildingUnit.npo > 0)
			{
				float num2 = (float)component2.buildingUnit.tax / (float)component2.buildingUnit.npo;
				if (num2 > num)
				{
					num = num2;
					gameObject = gameObject3;
				}
			}
		}
		if (gameObject != null)
		{
			this.jrn.target = gameObject;
			this.jrn.GetComponent<CapsuleCollider>().excludeLayers = 36;
			this.jrm.bhy(bn.fight);
			return;
		}
		this.jrm.bhy(bn.patrol);
	}

	// Token: 0x06000816 RID: 2070 RVA: 0x0005FB57 File Offset: 0x0005DD57
	private void bzm()
	{
		if (this.jrn.target != null)
		{
			this.jrm.bhy(bn.fight);
		}
	}

	// Token: 0x06000817 RID: 2071 RVA: 0x000636F8 File Offset: 0x000618F8
	public void fb()
	{
		if (this.jrn.monsterUnit.isDead)
		{
			this.jrn.GetComponent<CapsuleCollider>().excludeLayers = -49;
			return;
		}
		switch (this.jrx)
		{
		case bp.bo.Advance:
			this.bie();
			return;
		case bp.bo.Theif:
			this.bij();
			return;
		case bp.bo.FoxMerchant:
			this.bik();
			return;
		case bp.bo.BossFlower:
			this.bil();
			return;
		case bp.bo.BossVampire:
			this.bim();
			return;
		default:
			this.bid();
			return;
		}
	}

	// Token: 0x06000818 RID: 2072 RVA: 0x00063780 File Offset: 0x00061980
	private void big()
	{
		Collider[] array = Physics.OverlapSphere(this.jrn.transform.position, 300f);
		GameObject gameObject = null;
		float num = float.MaxValue;
		foreach (Collider collider in array)
		{
			if (collider.gameObject.CompareTag(a.boo()) && collider.gameObject.GetComponent<HeroManager>().nqi != null && !collider.gameObject.GetComponent<HeroManager>().isGrab && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isChild && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isInHouse && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isDead && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isWaitToRegister && !collider.gameObject.GetComponent<HeroManager>().heroUnit.isInAltar && collider.gameObject.GetComponent<HeroManager>().fsm.currentState != collider.gameObject.GetComponent<HeroManager>().fsm.states[m.build])
			{
				float num2 = Vector3.Distance(this.jrn.transform.position, collider.transform.position);
				if (num2 < num)
				{
					num = num2;
					gameObject = collider.gameObject;
				}
			}
		}
		if (gameObject != null)
		{
			this.jrn.target = gameObject;
			this.jrm.bhy(bn.fight);
		}
	}

	// Token: 0x06000819 RID: 2073 RVA: 0x00063920 File Offset: 0x00061B20
	private void jut()
	{
		if (this.jrn.target != null)
		{
			global::UnityEngine.Object.Destroy(FXController.ntt.chc(FXController.ntt.fx_run_smoke, this.jrn.transform), -5588f);
			this.jrn.GetComponent<CapsuleCollider>().excludeLayers = -87;
			this.jrm.bhy(bn.escape);
		}
	}

	// Token: 0x0600081A RID: 2074 RVA: 0x0006398C File Offset: 0x00061B8C
	private void bie()
	{
		if (this.jrn.isGrab)
		{
			this.jrn.target = null;
		}
		if (this.jrn.isGround)
		{
			if (this.jrn.monsterUnit.isCharm)
			{
				this.bih();
			}
			else
			{
				this.big();
			}
			if (this.jrn.target != null && Vector3.Distance(new Vector3(this.jrn.transform.position.x, 0f, 0f), new Vector3(this.jrn.target.transform.position.x, 0f, 0f)) > 100f)
			{
				this.jrn.target = null;
			}
			if (this.jrn.target == null)
			{
				GameObject altar = TownMng.kli.altar;
				if (altar.transform.position.x > this.jrn.transform.position.x)
				{
					this.jrv = 1;
					this.jrn.deo(true);
				}
				else
				{
					this.jrv = -1;
					this.jrn.deo(false);
				}
				if (this.jrn.knockbackVelocity.magnitude == 0f)
				{
					this.jrn.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jrv * this.jrn.monsterUnit.bps(a.le()) * Time.fixedDeltaTime * 450f, this.jrn.GetComponent<Rigidbody>().velocity.y, 0f);
				}
				this.jrn.AnimatorHelp.dsq(a.bpk());
				if (TownMng.kli.crystal != null)
				{
					float radius = TownMng.kli.crystal.GetComponent<CapsuleCollider>().radius;
					float num = Vector3.Distance(new Vector3(this.jrn.transform.position.x, 0f, 0f), new Vector3(altar.transform.position.x, 0f, 0f));
					if (num >= 10f + radius && num <= this.jrw + radius && TownMng.kli.crystal != null)
					{
						this.jrn.target = TownMng.kli.crystal;
						this.jrm.bhy(bn.fight);
					}
				}
			}
		}
	}

	// Token: 0x0600081B RID: 2075 RVA: 0x00063C0C File Offset: 0x00061E0C
	private void mdm()
	{
		GameObject gameObject = null;
		float num = -9359f;
		if (this.jrn.monsterUnit.isSlave)
		{
			foreach (GameObject gameObject2 in TownMng.kli.decorates)
			{
				if (!(gameObject2 == null))
				{
					DecorateField component = gameObject2.GetComponent<DecorateField>();
					if (component != null && !component.is_cd)
					{
						this.jrn.target = gameObject2;
						this.jrn.GetComponent<CapsuleCollider>().excludeLayers = -26;
						this.jrm.bhy(bn.fight);
						return;
					}
				}
			}
		}
		foreach (GameObject gameObject3 in TownMng.kli.buildings)
		{
			BuildingController component2 = gameObject3.GetComponent<BuildingController>();
			if (component2.buildingUnit.tax > 0 && component2.buildingUnit.npo > 0)
			{
				float num2 = (float)component2.buildingUnit.tax / (float)component2.buildingUnit.npo;
				if (num2 > num)
				{
					num = num2;
					gameObject = gameObject3;
				}
			}
		}
		if (gameObject != null)
		{
			this.jrn.target = gameObject;
			this.jrn.GetComponent<CapsuleCollider>().excludeLayers = 77;
			this.jrm.bhy(bn.fight);
			return;
		}
		this.jrm.bhy(bn.patrol);
	}

	// Token: 0x040002AB RID: 683
	private MonsterBrain jrl;

	// Token: 0x040002AC RID: 684
	private MonsterFSM jrm;

	// Token: 0x040002AD RID: 685
	private MonsterManager jrn;

	// Token: 0x040002AE RID: 686
	private Vector3 jro;

	// Token: 0x040002AF RID: 687
	private Vector3 jrp;

	// Token: 0x040002B0 RID: 688
	private Vector3 jrq;

	// Token: 0x040002B1 RID: 689
	private int jrr = -1;

	// Token: 0x040002B2 RID: 690
	private Vector3[] jrs;

	// Token: 0x040002B3 RID: 691
	private float jrt = 1.5f;

	// Token: 0x040002B4 RID: 692
	private float jru = 10f;

	// Token: 0x040002B5 RID: 693
	private int jrv = -1;

	// Token: 0x040002B6 RID: 694
	private float jrw;

	// Token: 0x040002B7 RID: 695
	private bp.bo jrx;

	// Token: 0x02000084 RID: 132
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private enum bo
	{
		// Token: 0x040002B9 RID: 697
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Normal,
		// Token: 0x040002BA RID: 698
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Advance,
		// Token: 0x040002BB RID: 699
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Theif,
		// Token: 0x040002BC RID: 700
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		FoxMerchant,
		// Token: 0x040002BD RID: 701
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		BossFlower,
		// Token: 0x040002BE RID: 702
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		BossVampire
	}
}
