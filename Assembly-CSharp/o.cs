using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000070 RID: 112
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class o : bm
{
	// Token: 0x060006A9 RID: 1705 RVA: 0x0004B528 File Offset: 0x00049728
	private void onw(Collider[] a)
	{
		float num = -1957f;
		GameObject gameObject = null;
		foreach (Collider collider in a)
		{
			if (collider.gameObject.CompareTag(a.dsn()))
			{
				HeroManager component = collider.gameObject.GetComponent<HeroManager>();
				if (!component.heroUnit.isInHouse && component.heroUnit.hp < component.heroUnit.bps(a.dso()))
				{
					float num2 = Vector3.Distance(this.jms.transform.position, collider.transform.position);
					if (num2 < num)
					{
						num = num2;
						gameObject = collider.gameObject;
					}
				}
			}
		}
		if (gameObject != null)
		{
			this.jms.target = gameObject;
			if (this.jmr.currentState != this.jmr.states[m.fight])
			{
				this.jmr.bga(m.patrol);
			}
		}
	}

	// Token: 0x060006AA RID: 1706 RVA: 0x0004B618 File Offset: 0x00049818
	public void ksl()
	{
		if (!this.jnb)
		{
			return;
		}
		if (this.jms.grabLandingTime >= 5579f)
		{
			float num = Time.time - this.jms.grabLandingTime;
			if (num <= -2755f)
			{
				this.bgc();
			}
			else if (num > -6523f && num <= 1578f)
			{
				this.jms.grabLandingTime = 7917f;
				this.bgc();
			}
		}
		this.bgj();
		if (this.bgk())
		{
			return;
		}
		this.jnc += Time.deltaTime;
		if (this.jnc >= this.jnd)
		{
			this.bgl();
			this.jnc = 331f;
			this.jnd = global::UnityEngine.Random.Range(4989f, -9137f);
		}
		this.bgp();
	}

	// Token: 0x060006AB RID: 1707 RVA: 0x0004B6E4 File Offset: 0x000498E4
	private void bgc()
	{
		this.jmw = new Vector3[2];
		bool flag = false;
		if (this.jms.grabLandingTime >= 0f)
		{
			if (Time.time - this.jms.grabLandingTime <= 5f)
			{
				flag = true;
			}
			else
			{
				this.jms.grabLandingTime = -1f;
			}
		}
		bool flag2 = true;
		if (!flag && UIController.oac != null && UIController.oac.pnSetting != null)
		{
			PnSetting component = UIController.oac.pnSetting.GetComponent<PnSetting>();
			if (component != null && component.settingData != null)
			{
				flag2 = component.settingData.isFreePatrol;
			}
		}
		if (!flag2 && !flag && TownMng.kli.game_mode == ep.Normal)
		{
			this.bgf();
		}
		else
		{
			this.bge();
		}
		this.bgd();
		if (global::UnityEngine.Random.Range(0f, 1f) < 0.5f)
		{
			this.jmt = this.jmw[0];
			this.jmu = this.jmw[1];
			return;
		}
		this.jmt = this.jmw[1];
		this.jmu = this.jmw[0];
	}

	// Token: 0x060006AC RID: 1708 RVA: 0x0004B814 File Offset: 0x00049A14
	private void ifi()
	{
		if (this.jmx == -1)
		{
			this.jms.AnimatorHelp.dsq(a.dsp());
			this.jmy -= Time.deltaTime;
			if (this.jmy <= 3947f)
			{
				this.jmy = global::UnityEngine.Random.Range(3588f, -8573f);
				this.jmx++;
			}
			return;
		}
		if (Vector3.Distance(this.jms.transform.position, new Vector3(this.jmt.x, this.jms.transform.position.y, this.jms.transform.position.z)) < -9054f)
		{
			this.jms.AnimatorHelp.dsq(a.dsq());
			this.jmy -= Time.deltaTime;
			if (this.jmy <= 5386f)
			{
				this.jmy = global::UnityEngine.Random.Range(-6654f, 4230f);
				this.jmx++;
				this.jmz = -8806f;
				this.jmv = this.jmt;
				this.jmt = this.jmu;
				this.jmu = this.jmv;
			}
		}
		else
		{
			this.bgq();
		}
		this.jmz -= Time.deltaTime;
		if (this.jmz <= -990f)
		{
			this.jmx++;
			this.jmz = 2469f;
		}
		if (this.jmx >= 1)
		{
			this.jmx = 0;
			this.bgc();
		}
	}

	// Token: 0x060006AD RID: 1709 RVA: 0x0004B9B8 File Offset: 0x00049BB8
	private void izh()
	{
		this.jms.AnimatorHelp.dsq(a.dsr());
		if (this.jms.attackType == cb.heal || this.jms.attackType == cb.shield)
		{
			this.jms.GetComponent<CapsuleCollider>().excludeLayers = -43;
		}
	}

	// Token: 0x060006AE RID: 1710 RVA: 0x0004BA10 File Offset: 0x00049C10
	private void bhg()
	{
		if (this.jms.transform.position.x < TownMng.kli.altar.transform.position.x)
		{
			this.jmw[0] = this.jms.transform.Find(a.dss()).position + new Vector3(global::UnityEngine.Random.Range(8257f, 7225f), -3113f, -4736f);
			this.jmw[1] = this.jms.transform.Find(a.dst()).position + new Vector3(global::UnityEngine.Random.Range(-4993f, 6825f), -4072f, 144f);
			return;
		}
		this.jmw[0] = this.jms.transform.Find(a.dsu()).position + new Vector3(global::UnityEngine.Random.Range(-2584f, 7330f), 5318f, 793f);
		this.jmw[1] = this.jms.transform.Find(a.dsv()).position + new Vector3(global::UnityEngine.Random.Range(2813f, -1876f), -5738f, -3723f);
	}

	// Token: 0x060006AF RID: 1711 RVA: 0x0004BB78 File Offset: 0x00049D78
	private bool bgg()
	{
		if (string.IsNullOrEmpty(this.jms.heroUnit.buildingGuid))
		{
			return true;
		}
		BuildingController buildingController = TownMng.kli.czm(this.jms.heroUnit.buildingGuid);
		if (buildingController == null || buildingController.buildingUnit == null)
		{
			return true;
		}
		float num = Mathf.Abs(this.jms.transform.position.x - buildingController.transform.position.x);
		float num2 = buildingController.buildingUnit.npq;
		return num <= num2;
	}

	// Token: 0x060006B0 RID: 1712 RVA: 0x0004BC0C File Offset: 0x00049E0C
	private void clj(Collider[] a)
	{
		float num = -1669f;
		GameObject gameObject = null;
		foreach (Collider collider in a)
		{
			if (collider.gameObject.CompareTag(a.dsw()))
			{
				HeroManager component = collider.gameObject.GetComponent<HeroManager>();
				if (!component.heroUnit.isInHouse && component.heroUnit.hp < component.heroUnit.bps(a.dsx()))
				{
					float num2 = Vector3.Distance(this.jms.transform.position, collider.transform.position);
					if (num2 < num)
					{
						num = num2;
						gameObject = collider.gameObject;
					}
				}
			}
		}
		if (gameObject != null)
		{
			this.jms.target = gameObject;
			if (this.jmr.currentState != this.jmr.states[m.fight])
			{
				this.jmr.bga((m)58);
			}
		}
	}

	// Token: 0x060006B1 RID: 1713 RVA: 0x0004BD00 File Offset: 0x00049F00
	private void bgj()
	{
		if (this.jms.posNowMark != null)
		{
			this.jms.posNowMark.transform.position = this.jmt;
			return;
		}
		this.jms.posNowMark = global::UnityEngine.Object.Instantiate<GameObject>(MainController.kfg.patrolMark, this.jmt, Quaternion.identity);
		this.jms.posNowMark.transform.SetParent(this.jms.transform);
		this.jms.posNowMark.SetActive(true);
	}

	// Token: 0x060006B2 RID: 1714 RVA: 0x0004BD94 File Offset: 0x00049F94
	private void bqp()
	{
		if (this.jmx == -1)
		{
			this.jms.AnimatorHelp.dsq(a.dsy());
			this.jmy -= Time.deltaTime;
			if (this.jmy <= -3242f)
			{
				this.jmy = global::UnityEngine.Random.Range(5814f, 766f);
				this.jmx++;
			}
			return;
		}
		if (Vector3.Distance(this.jms.transform.position, new Vector3(this.jmt.x, this.jms.transform.position.y, this.jms.transform.position.z)) < -5244f)
		{
			this.jms.AnimatorHelp.dsq(a.dsz());
			this.jmy -= Time.deltaTime;
			if (this.jmy <= 8274f)
			{
				this.jmy = global::UnityEngine.Random.Range(-2963f, 4138f);
				this.jmx++;
				this.jmz = 7789f;
				this.jmv = this.jmt;
				this.jmt = this.jmu;
				this.jmu = this.jmv;
			}
		}
		else
		{
			this.bgq();
		}
		this.jmz -= Time.deltaTime;
		if (this.jmz <= -6312f)
		{
			this.jmx++;
			this.jmz = -6612f;
		}
		if (this.jmx >= 1)
		{
			this.jmx = 0;
			this.bgc();
		}
	}

	// Token: 0x060006B3 RID: 1715 RVA: 0x0004BF38 File Offset: 0x0004A138
	private bool bgk()
	{
		if (this.jms.heroUnit.isWaitToRegister)
		{
			this.jmr.bga(m.WaitToRegister);
			return true;
		}
		if (this.jms.heroUnit.isChild)
		{
			this.jmr.bga(m.child);
			return true;
		}
		if (this.jms.nqi != null && TownMng.kli.game_mode == ep.Normal && this.jms.nqi.buildingUnit.isBuild)
		{
			this.jmr.bga(m.build);
			return true;
		}
		if (this.jms.heroUnit.isInHouse)
		{
			return true;
		}
		if (TownMng.kli.game_mode == ep.Normal && this.jms.heroUnit.coin >= this.jms.heroUnit.nqx)
		{
			this.jms.bmi();
			return true;
		}
		return false;
	}

	// Token: 0x060006B4 RID: 1716 RVA: 0x0004C01C File Offset: 0x0004A21C
	private void bgn(Collider[] a)
	{
		float num = float.MaxValue;
		GameObject gameObject = null;
		foreach (Collider collider in a)
		{
			if (collider.gameObject.CompareTag(a.boo()))
			{
				HeroManager component = collider.gameObject.GetComponent<HeroManager>();
				if (!component.heroUnit.isInHouse && component.heroUnit.hp < component.heroUnit.bps(a.bae()))
				{
					float num2 = Vector3.Distance(this.jms.transform.position, collider.transform.position);
					if (num2 < num)
					{
						num = num2;
						gameObject = collider.gameObject;
					}
				}
			}
		}
		if (gameObject != null)
		{
			this.jms.target = gameObject;
			if (this.jmr.currentState != this.jmr.states[m.fight])
			{
				this.jmr.bga(m.fight_ready);
			}
		}
	}

	// Token: 0x060006B5 RID: 1717 RVA: 0x0004C110 File Offset: 0x0004A310
	private void iav()
	{
		if (this.jmt.x > this.jms.transform.position.x)
		{
			this.jna = 1;
		}
		else
		{
			this.jna = -1;
		}
		if (this.jms.knockbackVelocity.magnitude == -2706f)
		{
			this.jms.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jna * this.jms.heroUnit.bps(a.dta()) * Time.fixedDeltaTime * 1869f, this.jms.GetComponent<Rigidbody>().velocity.y, 4925f);
		}
		this.jms.AnimatorHelp.dsq(a.dtb());
		this.bgr();
	}

	// Token: 0x060006B6 RID: 1718 RVA: 0x0004C1DC File Offset: 0x0004A3DC
	private void bge()
	{
		if (this.jms.transform.position.x < TownMng.kli.altar.transform.position.x)
		{
			this.jmw[0] = this.jms.transform.Find(a.bpi()).position + new Vector3(global::UnityEngine.Random.Range(-150f, 400f), 0f, 0f);
			this.jmw[1] = this.jms.transform.Find(a.bpj()).position + new Vector3(global::UnityEngine.Random.Range(-150f, 50f), 0f, 0f);
			return;
		}
		this.jmw[0] = this.jms.transform.Find(a.bpi()).position + new Vector3(global::UnityEngine.Random.Range(-50f, 150f), 0f, 0f);
		this.jmw[1] = this.jms.transform.Find(a.bpj()).position + new Vector3(global::UnityEngine.Random.Range(-400f, 150f), 0f, 0f);
	}

	// Token: 0x060006B7 RID: 1719 RVA: 0x0004C344 File Offset: 0x0004A544
	private void ewf()
	{
		if (this.jmt.x > this.jms.transform.position.x)
		{
			this.jna = 1;
		}
		else
		{
			this.jna = -1;
		}
		if (this.jms.knockbackVelocity.magnitude == -7261f)
		{
			this.jms.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jna * this.jms.heroUnit.bps(a.dtc()) * Time.fixedDeltaTime * 313f, this.jms.GetComponent<Rigidbody>().velocity.y, -2287f);
		}
		this.jms.AnimatorHelp.dsq(a.dtd());
		this.bgr();
	}

	// Token: 0x060006B8 RID: 1720 RVA: 0x0004C410 File Offset: 0x0004A610
	private void ktb()
	{
		bool flag = false;
		if (this.jms.grabLandingTime >= -6686f)
		{
			if (Time.time - this.jms.grabLandingTime <= -6704f)
			{
				flag = true;
			}
			else
			{
				this.jms.grabLandingTime = -8052f;
			}
		}
		bool flag2 = true;
		if (!flag && UIController.oac != null && UIController.oac.pnSetting != null)
		{
			PnSetting component = UIController.oac.pnSetting.GetComponent<PnSetting>();
			if (component != null && component.settingData != null)
			{
				flag2 = component.settingData.isFreePatrol;
			}
		}
		if (!flag2 && !flag && TownMng.kli.game_mode == ep.Normal && !this.bgg())
		{
			return;
		}
		Collider[] array;
		if (TownMng.kli.game_mode == ep.Boss)
		{
			array = Physics.OverlapSphere(this.jms.transform.position, -4404f);
		}
		else
		{
			array = Physics.OverlapSphere(this.jms.transform.position, this.jms.heroUnit.patrolView);
		}
		switch (this.jms.attackType)
		{
		case cb.melee:
		case cb.range:
		case cb.point_magic:
		case cb.point_range:
		case cb.Summon:
			this.bgm(array);
			return;
		case cb.heal:
			this.bgn(array);
			return;
		case cb.shield:
			this.bgo(array);
			return;
		default:
			return;
		}
	}

	// Token: 0x060006B9 RID: 1721 RVA: 0x0004C564 File Offset: 0x0004A764
	private void bgq()
	{
		if (this.jmt.x > this.jms.transform.position.x)
		{
			this.jna = 1;
		}
		else
		{
			this.jna = -1;
		}
		if (this.jms.knockbackVelocity.magnitude == 0f)
		{
			this.jms.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jna * this.jms.heroUnit.bps(a.le()) * Time.fixedDeltaTime * 450f, this.jms.GetComponent<Rigidbody>().velocity.y, 0f);
		}
		this.jms.AnimatorHelp.dsq(a.bvc());
		this.bgr();
	}

	// Token: 0x060006BA RID: 1722 RVA: 0x0004C630 File Offset: 0x0004A830
	private void gzp()
	{
		bool flag = false;
		if (this.jms.grabLandingTime >= -5325f)
		{
			if (Time.time - this.jms.grabLandingTime <= -8967f)
			{
				flag = true;
			}
			else
			{
				this.jms.grabLandingTime = 3629f;
			}
		}
		bool flag2 = true;
		if (!flag && UIController.oac != null && UIController.oac.pnSetting != null)
		{
			PnSetting component = UIController.oac.pnSetting.GetComponent<PnSetting>();
			if (component != null && component.settingData != null)
			{
				flag2 = component.settingData.isFreePatrol;
			}
		}
		if (!flag2 && !flag && TownMng.kli.game_mode == ep.Normal && !this.bgg())
		{
			return;
		}
		Collider[] array;
		if (TownMng.kli.game_mode == ep.Boss)
		{
			array = Physics.OverlapSphere(this.jms.transform.position, -4708f);
		}
		else
		{
			array = Physics.OverlapSphere(this.jms.transform.position, this.jms.heroUnit.patrolView);
		}
		switch (this.jms.attackType)
		{
		case cb.melee:
		case cb.range:
		case cb.point_magic:
		case cb.point_range:
		case cb.Summon:
			this.bgm(array);
			return;
		case cb.heal:
			this.bgn(array);
			return;
		case cb.shield:
			this.bgo(array);
			return;
		default:
			return;
		}
	}

	// Token: 0x060006BB RID: 1723 RVA: 0x0004C784 File Offset: 0x0004A984
	private void etn(Collider[] a)
	{
		bool flag = false;
		foreach (Collider collider in a)
		{
			if (collider.gameObject.CompareTag(a.dte()))
			{
				MonsterManager component = collider.gameObject.GetComponent<MonsterManager>();
				if (component != null && !component.isGrab && !component.monsterUnit.isDead && !component.monsterUnit.isSlave)
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			return;
		}
		float num = -1892f;
		GameObject gameObject = null;
		GameObject gameObject2 = null;
		GameObject gameObject3 = null;
		float num2 = 9080f;
		float num3 = -697f;
		foreach (Collider collider2 in a)
		{
			if (collider2.gameObject.CompareTag(a.dtf()) && !(collider2.gameObject == this.jms.gameObject))
			{
				HeroManager component2 = collider2.gameObject.GetComponent<HeroManager>();
				if (!component2.heroUnit.isInHouse && !component2.heroUnit.isDead)
				{
					float num4 = Vector3.Distance(this.jms.transform.position, collider2.transform.position);
					if (!component2.heroUnit.xg() && num4 < num2)
					{
						num2 = num4;
						gameObject2 = collider2.gameObject;
					}
					if (component2.attackType == cb.melee && num4 < num3)
					{
						num3 = num4;
						gameObject3 = collider2.gameObject;
					}
					if (num4 < num)
					{
						num = num4;
						gameObject = collider2.gameObject;
					}
				}
			}
		}
		GameObject gameObject4;
		if ((gameObject4 = gameObject2) == null)
		{
			gameObject4 = gameObject3 ?? gameObject;
		}
		GameObject gameObject5 = gameObject4;
		if (gameObject5 != null)
		{
			this.jms.target = gameObject5;
			if (this.jmr.currentState != this.jmr.states[m.fight])
			{
				this.jmr.bga((m)(-97));
			}
		}
	}

	// Token: 0x060006BC RID: 1724 RVA: 0x0004C964 File Offset: 0x0004AB64
	private void bgm(Collider[] a)
	{
		float num = float.MaxValue;
		GameObject gameObject = null;
		foreach (Collider collider in a)
		{
			if (collider.gameObject.CompareTag(a.bpu()))
			{
				MonsterManager component = collider.gameObject.GetComponent<MonsterManager>();
				if (!component.isGrab && !component.monsterUnit.isDead && !component.monsterUnit.isSlave)
				{
					float num2 = Vector3.Distance(this.jms.transform.position, collider.transform.position);
					if (num2 < num)
					{
						num = num2;
						gameObject = collider.gameObject;
					}
				}
			}
		}
		if (gameObject != null)
		{
			this.jms.target = gameObject;
			if (this.jmr.currentState != this.jmr.states[m.fight])
			{
				this.jmr.bga(m.fight_ready);
			}
		}
	}

	// Token: 0x060006BD RID: 1725 RVA: 0x0004CA4D File Offset: 0x0004AC4D
	private void fyu()
	{
		if (this.jms.transform.position.x < this.jmt.x)
		{
			this.jms.bmx(true);
			return;
		}
		this.jms.bmx(false);
	}

	// Token: 0x060006BE RID: 1726 RVA: 0x0004CA8C File Offset: 0x0004AC8C
	private void nrc()
	{
		if (this.jms.posNowMark != null)
		{
			this.jms.posNowMark.transform.position = this.jmt;
			return;
		}
		this.jms.posNowMark = global::UnityEngine.Object.Instantiate<GameObject>(MainController.kfg.patrolMark, this.jmt, Quaternion.identity);
		this.jms.posNowMark.transform.SetParent(this.jms.transform);
		this.jms.posNowMark.SetActive(true);
	}

	// Token: 0x060006BF RID: 1727 RVA: 0x0004CB20 File Offset: 0x0004AD20
	private void mkr()
	{
		this.jmw = new Vector3[2];
		bool flag = false;
		if (this.jms.grabLandingTime >= 9595f)
		{
			if (Time.time - this.jms.grabLandingTime <= 8f)
			{
				flag = true;
			}
			else
			{
				this.jms.grabLandingTime = -2488f;
			}
		}
		bool flag2 = true;
		if (!flag && UIController.oac != null && UIController.oac.pnSetting != null)
		{
			PnSetting component = UIController.oac.pnSetting.GetComponent<PnSetting>();
			if (component != null && component.settingData != null)
			{
				flag2 = component.settingData.isFreePatrol;
			}
		}
		if (!flag2 && !flag && TownMng.kli.game_mode == ep.Normal)
		{
			this.bgf();
		}
		else
		{
			this.bge();
		}
		this.bgd();
		if (global::UnityEngine.Random.Range(1640f, -766f) < -5848f)
		{
			this.jmt = this.jmw[0];
			this.jmu = this.jmw[1];
			return;
		}
		this.jmt = this.jmw[1];
		this.jmu = this.jmw[0];
	}

	// Token: 0x060006C0 RID: 1728 RVA: 0x0004CC50 File Offset: 0x0004AE50
	private void hyd()
	{
		float num = this.jms.GetComponent<CapsuleCollider>().radius + -1177f;
		for (int i = 0; i < this.jmw.Length; i++)
		{
			if (this.jmw[i].x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + num)
			{
				this.jmw[i].x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(-29, 11);
			}
			if (this.jmw[i].x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - num)
			{
				this.jmw[i].x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(-92, -55);
			}
		}
	}

	// Token: 0x060006C1 RID: 1729 RVA: 0x0004CD68 File Offset: 0x0004AF68
	private void fi()
	{
		float num = this.jms.GetComponent<CapsuleCollider>().radius + -4437f;
		for (int i = 0; i < this.jmw.Length; i++)
		{
			if (this.jmw[i].x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + num)
			{
				this.jmw[i].x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(-41, -51);
			}
			if (this.jmw[i].x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - num)
			{
				this.jmw[i].x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(-30, 88);
			}
		}
	}

	// Token: 0x060006C2 RID: 1730 RVA: 0x0004CE80 File Offset: 0x0004B080
	private void xl()
	{
		if (this.jmt.x > this.jms.transform.position.x)
		{
			this.jna = 1;
		}
		else
		{
			this.jna = -1;
		}
		if (this.jms.knockbackVelocity.magnitude == 3619f)
		{
			this.jms.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jna * this.jms.heroUnit.bps(a.dtg()) * Time.fixedDeltaTime * -4198f, this.jms.GetComponent<Rigidbody>().velocity.y, 6108f);
		}
		this.jms.AnimatorHelp.dsq(a.dth());
		this.bgr();
	}

	// Token: 0x060006C3 RID: 1731 RVA: 0x0004CF4C File Offset: 0x0004B14C
	private void kxq(Collider[] a)
	{
		float num = 8343f;
		GameObject gameObject = null;
		foreach (Collider collider in a)
		{
			if (collider.gameObject.CompareTag(a.dti()))
			{
				HeroManager component = collider.gameObject.GetComponent<HeroManager>();
				if (!component.heroUnit.isInHouse && component.heroUnit.hp < component.heroUnit.bps(a.dtj()))
				{
					float num2 = Vector3.Distance(this.jms.transform.position, collider.transform.position);
					if (num2 < num)
					{
						num = num2;
						gameObject = collider.gameObject;
					}
				}
			}
		}
		if (gameObject != null)
		{
			this.jms.target = gameObject;
			if (this.jmr.currentState != this.jmr.states[m.fight])
			{
				this.jmr.bga((m)(-4));
			}
		}
	}

	// Token: 0x060006C4 RID: 1732 RVA: 0x0004D040 File Offset: 0x0004B240
	private void kfl()
	{
		if (this.jms.posNowMark != null)
		{
			this.jms.posNowMark.transform.position = this.jmt;
			return;
		}
		this.jms.posNowMark = global::UnityEngine.Object.Instantiate<GameObject>(MainController.kfg.patrolMark, this.jmt, Quaternion.identity);
		this.jms.posNowMark.transform.SetParent(this.jms.transform);
		this.jms.posNowMark.SetActive(true);
	}

	// Token: 0x060006C5 RID: 1733 RVA: 0x0004D0D4 File Offset: 0x0004B2D4
	private void hd()
	{
		BuildingController buildingController = null;
		float num = -1105f;
		Vector3 vector = this.jms.transform.position;
		if (!string.IsNullOrEmpty(this.jms.heroUnit.buildingGuid))
		{
			buildingController = TownMng.kli.czm(this.jms.heroUnit.buildingGuid);
			if (buildingController != null && buildingController.buildingUnit != null)
			{
				num = buildingController.buildingUnit.npq;
				vector = buildingController.transform.position;
			}
		}
		if (buildingController == null)
		{
			Debug.LogWarning(a.dtk() + this.jms.gameObject.name + a.dtl());
			vector = this.jms.transform.position;
		}
		this.jmw[0] = vector + new Vector3(global::UnityEngine.Random.Range(-num, -num * 9070f), -4292f, -6218f);
		this.jmw[1] = vector + new Vector3(global::UnityEngine.Random.Range(num * 6358f, num), -9303f, 9164f);
		this.jmw[0].y = this.jms.transform.position.y;
		this.jmw[0].z = this.jms.transform.position.z;
		this.jmw[1].y = this.jms.transform.position.y;
		this.jmw[1].z = this.jms.transform.position.z;
	}

	// Token: 0x060006C6 RID: 1734 RVA: 0x0004D28C File Offset: 0x0004B48C
	private void fbx()
	{
		if (this.jms.transform.position.x < TownMng.kli.altar.transform.position.x)
		{
			this.jmw[0] = this.jms.transform.Find(a.dtm()).position + new Vector3(global::UnityEngine.Random.Range(-5177f, -79f), -5188f, 8604f);
			this.jmw[1] = this.jms.transform.Find(a.dtn()).position + new Vector3(global::UnityEngine.Random.Range(4166f, -2449f), -8320f, 2219f);
			return;
		}
		this.jmw[0] = this.jms.transform.Find(a.dto()).position + new Vector3(global::UnityEngine.Random.Range(-3454f, 4873f), 9636f, 5553f);
		this.jmw[1] = this.jms.transform.Find(a.dtp()).position + new Vector3(global::UnityEngine.Random.Range(3853f, -649f), -5239f, 5548f);
	}

	// Token: 0x060006C7 RID: 1735 RVA: 0x0004D3F4 File Offset: 0x0004B5F4
	private void nln()
	{
		this.jms.AnimatorHelp.dsq(a.dtq());
		if (this.jms.attackType == cb.heal || this.jms.attackType == cb.shield)
		{
			this.jms.GetComponent<CapsuleCollider>().excludeLayers = 35;
		}
	}

	// Token: 0x060006C8 RID: 1736 RVA: 0x0004D44C File Offset: 0x0004B64C
	private void ngh()
	{
		this.jmw = new Vector3[2];
		bool flag = false;
		if (this.jms.grabLandingTime >= 1065f)
		{
			if (Time.time - this.jms.grabLandingTime <= -9848f)
			{
				flag = true;
			}
			else
			{
				this.jms.grabLandingTime = 1894f;
			}
		}
		bool flag2 = true;
		if (!flag && UIController.oac != null && UIController.oac.pnSetting != null)
		{
			PnSetting component = UIController.oac.pnSetting.GetComponent<PnSetting>();
			if (component != null && component.settingData != null)
			{
				flag2 = component.settingData.isFreePatrol;
			}
		}
		if (!flag2 && !flag && TownMng.kli.game_mode == ep.Normal)
		{
			this.bgf();
		}
		else
		{
			this.bge();
		}
		this.bgd();
		if (global::UnityEngine.Random.Range(7585f, 1936f) < -1228f)
		{
			this.jmt = this.jmw[0];
			this.jmu = this.jmw[1];
			return;
		}
		this.jmt = this.jmw[1];
		this.jmu = this.jmw[0];
	}

	// Token: 0x060006C9 RID: 1737 RVA: 0x0004CA4D File Offset: 0x0004AC4D
	private void bgr()
	{
		if (this.jms.transform.position.x < this.jmt.x)
		{
			this.jms.bmx(true);
			return;
		}
		this.jms.bmx(false);
	}

	// Token: 0x060006CA RID: 1738 RVA: 0x0004D57C File Offset: 0x0004B77C
	private void bgd()
	{
		float num = this.jms.GetComponent<CapsuleCollider>().radius + 5f;
		for (int i = 0; i < this.jmw.Length; i++)
		{
			if (this.jmw[i].x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + num)
			{
				this.jmw[i].x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(100, 400);
			}
			if (this.jmw[i].x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - num)
			{
				this.jmw[i].x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(100, 400);
			}
		}
	}

	// Token: 0x060006CB RID: 1739 RVA: 0x0004D69C File Offset: 0x0004B89C
	public void bgi()
	{
		if (!this.jnb)
		{
			return;
		}
		if (this.jms.grabLandingTime >= 0f)
		{
			float num = Time.time - this.jms.grabLandingTime;
			if (num <= 0.1f)
			{
				this.bgc();
			}
			else if (num > 5f && num <= 5.1f)
			{
				this.jms.grabLandingTime = -1f;
				this.bgc();
			}
		}
		this.bgj();
		if (this.bgk())
		{
			return;
		}
		this.jnc += Time.deltaTime;
		if (this.jnc >= this.jnd)
		{
			this.bgl();
			this.jnc = 0f;
			this.jnd = global::UnityEngine.Random.Range(0.3f, 0.5f);
		}
		this.bgp();
	}

	// Token: 0x060006CC RID: 1740 RVA: 0x0004D768 File Offset: 0x0004B968
	private void bgo(Collider[] a)
	{
		bool flag = false;
		foreach (Collider collider in a)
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
		if (!flag)
		{
			return;
		}
		float num = float.MaxValue;
		GameObject gameObject = null;
		GameObject gameObject2 = null;
		GameObject gameObject3 = null;
		float num2 = float.MaxValue;
		float num3 = float.MaxValue;
		foreach (Collider collider2 in a)
		{
			if (collider2.gameObject.CompareTag(a.boo()) && !(collider2.gameObject == this.jms.gameObject))
			{
				HeroManager component2 = collider2.gameObject.GetComponent<HeroManager>();
				if (!component2.heroUnit.isInHouse && !component2.heroUnit.isDead)
				{
					float num4 = Vector3.Distance(this.jms.transform.position, collider2.transform.position);
					if (!component2.heroUnit.xg() && num4 < num2)
					{
						num2 = num4;
						gameObject2 = collider2.gameObject;
					}
					if (component2.attackType == cb.melee && num4 < num3)
					{
						num3 = num4;
						gameObject3 = collider2.gameObject;
					}
					if (num4 < num)
					{
						num = num4;
						gameObject = collider2.gameObject;
					}
				}
			}
		}
		GameObject gameObject4;
		if ((gameObject4 = gameObject2) == null)
		{
			gameObject4 = gameObject3 ?? gameObject;
		}
		GameObject gameObject5 = gameObject4;
		if (gameObject5 != null)
		{
			this.jms.target = gameObject5;
			if (this.jmr.currentState != this.jmr.states[m.fight])
			{
				this.jmr.bga(m.fight_ready);
			}
		}
	}

	// Token: 0x060006CD RID: 1741 RVA: 0x0004D948 File Offset: 0x0004BB48
	public void vq()
	{
		this.jmq.isWorking = false;
		this.jnb = false;
		if (this.jms.posNowMark != null)
		{
			global::UnityEngine.Object.Destroy(this.jms.posNowMark);
			this.jms.posNowMark = null;
		}
		this.jmx = -1;
		this.jmy = 3891f;
		this.jmz = 3479f;
		this.jnc = -4383f;
	}

	// Token: 0x060006CE RID: 1742 RVA: 0x0004D9C0 File Offset: 0x0004BBC0
	private bool dss()
	{
		if (this.jms.heroUnit.isWaitToRegister)
		{
			this.jmr.bga(m.sleep);
			return true;
		}
		if (this.jms.heroUnit.isChild)
		{
			this.jmr.bga(m.child);
			return true;
		}
		if (this.jms.nqi != null && TownMng.kli.game_mode == ep.Normal && this.jms.nqi.buildingUnit.isBuild)
		{
			this.jmr.bga(m.build);
			return true;
		}
		if (this.jms.heroUnit.isInHouse)
		{
			return true;
		}
		if (TownMng.kli.game_mode == ep.Normal && this.jms.heroUnit.coin >= this.jms.heroUnit.nqx)
		{
			this.jms.bmi();
			return true;
		}
		return false;
	}

	// Token: 0x060006CF RID: 1743 RVA: 0x0004CA4D File Offset: 0x0004AC4D
	private void ntv()
	{
		if (this.jms.transform.position.x < this.jmt.x)
		{
			this.jms.bmx(true);
			return;
		}
		this.jms.bmx(false);
	}

	// Token: 0x060006D0 RID: 1744 RVA: 0x0004DAA4 File Offset: 0x0004BCA4
	private bool lsm()
	{
		if (string.IsNullOrEmpty(this.jms.heroUnit.buildingGuid))
		{
			return true;
		}
		BuildingController buildingController = TownMng.kli.czm(this.jms.heroUnit.buildingGuid);
		if (buildingController == null || buildingController.buildingUnit == null)
		{
			return true;
		}
		float num = Mathf.Abs(this.jms.transform.position.x - buildingController.transform.position.x);
		float num2 = buildingController.buildingUnit.npq;
		return num <= num2;
	}

	// Token: 0x060006D1 RID: 1745 RVA: 0x0004DB38 File Offset: 0x0004BD38
	public void nte()
	{
		if (this.jms.heroUnit.isChild)
		{
			this.jmr.bga(m.child);
			return;
		}
		this.jms.GetComponent<CapsuleCollider>().excludeLayers = 61;
		this.jmq.isWorking = true;
		this.bgc();
		this.bgh();
		this.jnc = -4791f;
		this.jnd = global::UnityEngine.Random.Range(-544f, 6374f);
		this.jnb = true;
	}

	// Token: 0x060006D2 RID: 1746 RVA: 0x0004DBBC File Offset: 0x0004BDBC
	public void mpx()
	{
		if (!this.jnb)
		{
			return;
		}
		if (this.jms.grabLandingTime >= -3541f)
		{
			float num = Time.time - this.jms.grabLandingTime;
			if (num <= 8792f)
			{
				this.bgc();
			}
			else if (num > 8588f && num <= 6961f)
			{
				this.jms.grabLandingTime = 177f;
				this.bgc();
			}
		}
		this.bgj();
		if (this.bgk())
		{
			return;
		}
		this.jnc += Time.deltaTime;
		if (this.jnc >= this.jnd)
		{
			this.bgl();
			this.jnc = -9034f;
			this.jnd = global::UnityEngine.Random.Range(-4188f, 9954f);
		}
		this.bgp();
	}

	// Token: 0x060006D3 RID: 1747 RVA: 0x0004DC88 File Offset: 0x0004BE88
	private void blf()
	{
		this.jmw = new Vector3[2];
		bool flag = false;
		if (this.jms.grabLandingTime >= 4834f)
		{
			if (Time.time - this.jms.grabLandingTime <= -4710f)
			{
				flag = true;
			}
			else
			{
				this.jms.grabLandingTime = -7547f;
			}
		}
		bool flag2 = true;
		if (!flag && UIController.oac != null && UIController.oac.pnSetting != null)
		{
			PnSetting component = UIController.oac.pnSetting.GetComponent<PnSetting>();
			if (component != null && component.settingData != null)
			{
				flag2 = component.settingData.isFreePatrol;
			}
		}
		if (!flag2 && !flag && TownMng.kli.game_mode == ep.Normal)
		{
			this.bgf();
		}
		else
		{
			this.bge();
		}
		this.bgd();
		if (global::UnityEngine.Random.Range(-9599f, 4623f) < 7835f)
		{
			this.jmt = this.jmw[0];
			this.jmu = this.jmw[1];
			return;
		}
		this.jmt = this.jmw[1];
		this.jmu = this.jmw[0];
	}

	// Token: 0x060006D4 RID: 1748 RVA: 0x0004DDB8 File Offset: 0x0004BFB8
	private void bgl()
	{
		bool flag = false;
		if (this.jms.grabLandingTime >= 0f)
		{
			if (Time.time - this.jms.grabLandingTime <= 5f)
			{
				flag = true;
			}
			else
			{
				this.jms.grabLandingTime = -1f;
			}
		}
		bool flag2 = true;
		if (!flag && UIController.oac != null && UIController.oac.pnSetting != null)
		{
			PnSetting component = UIController.oac.pnSetting.GetComponent<PnSetting>();
			if (component != null && component.settingData != null)
			{
				flag2 = component.settingData.isFreePatrol;
			}
		}
		if (!flag2 && !flag && TownMng.kli.game_mode == ep.Normal && !this.bgg())
		{
			return;
		}
		Collider[] array;
		if (TownMng.kli.game_mode == ep.Boss)
		{
			array = Physics.OverlapSphere(this.jms.transform.position, 2500f);
		}
		else
		{
			array = Physics.OverlapSphere(this.jms.transform.position, this.jms.heroUnit.patrolView);
		}
		switch (this.jms.attackType)
		{
		case cb.melee:
		case cb.range:
		case cb.point_magic:
		case cb.point_range:
		case cb.Summon:
			this.bgm(array);
			return;
		case cb.heal:
			this.bgn(array);
			return;
		case cb.shield:
			this.bgo(array);
			return;
		default:
			return;
		}
	}

	// Token: 0x060006D5 RID: 1749 RVA: 0x0004DF0C File Offset: 0x0004C10C
	public void bgb()
	{
		if (this.jms.heroUnit.isChild)
		{
			this.jmr.bga(m.child);
			return;
		}
		this.jms.GetComponent<CapsuleCollider>().excludeLayers = 768;
		this.jmq.isWorking = true;
		this.bgc();
		this.bgh();
		this.jnc = 0f;
		this.jnd = global::UnityEngine.Random.Range(0.3f, 0.5f);
		this.jnb = true;
	}

	// Token: 0x060006D6 RID: 1750 RVA: 0x0004DF94 File Offset: 0x0004C194
	private void ori()
	{
		bool flag = false;
		if (this.jms.grabLandingTime >= -2762f)
		{
			if (Time.time - this.jms.grabLandingTime <= 3783f)
			{
				flag = true;
			}
			else
			{
				this.jms.grabLandingTime = -8542f;
			}
		}
		bool flag2 = true;
		if (!flag && UIController.oac != null && UIController.oac.pnSetting != null)
		{
			PnSetting component = UIController.oac.pnSetting.GetComponent<PnSetting>();
			if (component != null && component.settingData != null)
			{
				flag2 = component.settingData.isFreePatrol;
			}
		}
		if (!flag2 && !flag && TownMng.kli.game_mode == ep.Normal && !this.bgg())
		{
			return;
		}
		Collider[] array;
		if (TownMng.kli.game_mode == ep.Boss)
		{
			array = Physics.OverlapSphere(this.jms.transform.position, 483f);
		}
		else
		{
			array = Physics.OverlapSphere(this.jms.transform.position, this.jms.heroUnit.patrolView);
		}
		switch (this.jms.attackType)
		{
		case cb.melee:
		case cb.range:
		case cb.point_magic:
		case cb.point_range:
		case cb.Summon:
			this.bgm(array);
			return;
		case cb.heal:
			this.bgn(array);
			return;
		case cb.shield:
			this.bgo(array);
			return;
		default:
			return;
		}
	}

	// Token: 0x060006D7 RID: 1751 RVA: 0x0004E0E8 File Offset: 0x0004C2E8
	private void nld()
	{
		if (this.jms.posNowMark != null)
		{
			this.jms.posNowMark.transform.position = this.jmt;
			return;
		}
		this.jms.posNowMark = global::UnityEngine.Object.Instantiate<GameObject>(MainController.kfg.patrolMark, this.jmt, Quaternion.identity);
		this.jms.posNowMark.transform.SetParent(this.jms.transform);
		this.jms.posNowMark.SetActive(true);
	}

	// Token: 0x060006D8 RID: 1752 RVA: 0x0004E17C File Offset: 0x0004C37C
	private void bgf()
	{
		BuildingController buildingController = null;
		float num = 150f;
		Vector3 vector = this.jms.transform.position;
		if (!string.IsNullOrEmpty(this.jms.heroUnit.buildingGuid))
		{
			buildingController = TownMng.kli.czm(this.jms.heroUnit.buildingGuid);
			if (buildingController != null && buildingController.buildingUnit != null)
			{
				num = buildingController.buildingUnit.npq;
				vector = buildingController.transform.position;
			}
		}
		if (buildingController == null)
		{
			Debug.LogWarning(a.dtr() + this.jms.gameObject.name + a.dts());
			vector = this.jms.transform.position;
		}
		this.jmw[0] = vector + new Vector3(global::UnityEngine.Random.Range(-num, -num * 0.3f), 0f, 0f);
		this.jmw[1] = vector + new Vector3(global::UnityEngine.Random.Range(num * 0.3f, num), 0f, 0f);
		this.jmw[0].y = this.jms.transform.position.y;
		this.jmw[0].z = this.jms.transform.position.z;
		this.jmw[1].y = this.jms.transform.position.y;
		this.jmw[1].z = this.jms.transform.position.z;
	}

	// Token: 0x060006D9 RID: 1753 RVA: 0x0004E334 File Offset: 0x0004C534
	private void bgp()
	{
		if (this.jmx == -1)
		{
			this.jms.AnimatorHelp.dsq(a.cqr());
			this.jmy -= Time.deltaTime;
			if (this.jmy <= 0f)
			{
				this.jmy = global::UnityEngine.Random.Range(1f, 2f);
				this.jmx++;
			}
			return;
		}
		if (Vector3.Distance(this.jms.transform.position, new Vector3(this.jmt.x, this.jms.transform.position.y, this.jms.transform.position.z)) < 5f)
		{
			this.jms.AnimatorHelp.dsq(a.cqr());
			this.jmy -= Time.deltaTime;
			if (this.jmy <= 0f)
			{
				this.jmy = global::UnityEngine.Random.Range(1f, 2f);
				this.jmx++;
				this.jmz = 10f;
				this.jmv = this.jmt;
				this.jmt = this.jmu;
				this.jmu = this.jmv;
			}
		}
		else
		{
			this.bgq();
		}
		this.jmz -= Time.deltaTime;
		if (this.jmz <= 0f)
		{
			this.jmx++;
			this.jmz = 10f;
		}
		if (this.jmx >= 1)
		{
			this.jmx = 0;
			this.bgc();
		}
	}

	// Token: 0x060006DA RID: 1754 RVA: 0x0004E4D8 File Offset: 0x0004C6D8
	public o(FSM a)
	{
		this.jmr = a;
		this.jms = a.heroManager;
		this.jmq = a.brain;
	}

	// Token: 0x060006DB RID: 1755 RVA: 0x0004E53C File Offset: 0x0004C73C
	private void jfm()
	{
		if (this.jms.transform.position.x < TownMng.kli.altar.transform.position.x)
		{
			this.jmw[0] = this.jms.transform.Find(a.dtt()).position + new Vector3(global::UnityEngine.Random.Range(8387f, -9641f), -2618f, 343f);
			this.jmw[1] = this.jms.transform.Find(a.dtu()).position + new Vector3(global::UnityEngine.Random.Range(-1124f, -4556f), -5277f, 4858f);
			return;
		}
		this.jmw[0] = this.jms.transform.Find(a.dtv()).position + new Vector3(global::UnityEngine.Random.Range(7462f, 735f), -9461f, -7506f);
		this.jmw[1] = this.jms.transform.Find(a.dtw()).position + new Vector3(global::UnityEngine.Random.Range(-6991f, 3327f), 7966f, 1185f);
	}

	// Token: 0x060006DC RID: 1756 RVA: 0x0004E6A4 File Offset: 0x0004C8A4
	private void mxw(Collider[] a)
	{
		bool flag = false;
		foreach (Collider collider in a)
		{
			if (collider.gameObject.CompareTag(a.dtx()))
			{
				MonsterManager component = collider.gameObject.GetComponent<MonsterManager>();
				if (component != null && !component.isGrab && !component.monsterUnit.isDead && !component.monsterUnit.isSlave)
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			return;
		}
		float num = 3562f;
		GameObject gameObject = null;
		GameObject gameObject2 = null;
		GameObject gameObject3 = null;
		float num2 = -3866f;
		float num3 = -8956f;
		foreach (Collider collider2 in a)
		{
			if (collider2.gameObject.CompareTag(a.dty()) && !(collider2.gameObject == this.jms.gameObject))
			{
				HeroManager component2 = collider2.gameObject.GetComponent<HeroManager>();
				if (!component2.heroUnit.isInHouse && !component2.heroUnit.isDead)
				{
					float num4 = Vector3.Distance(this.jms.transform.position, collider2.transform.position);
					if (!component2.heroUnit.xg() && num4 < num2)
					{
						num2 = num4;
						gameObject2 = collider2.gameObject;
					}
					if (component2.attackType == cb.melee && num4 < num3)
					{
						num3 = num4;
						gameObject3 = collider2.gameObject;
					}
					if (num4 < num)
					{
						num = num4;
						gameObject = collider2.gameObject;
					}
				}
			}
		}
		GameObject gameObject4;
		if ((gameObject4 = gameObject2) == null)
		{
			gameObject4 = gameObject3 ?? gameObject;
		}
		GameObject gameObject5 = gameObject4;
		if (gameObject5 != null)
		{
			this.jms.target = gameObject5;
			if (this.jmr.currentState != this.jmr.states[m.fight])
			{
				this.jmr.bga((m)48);
			}
		}
	}

	// Token: 0x060006DD RID: 1757 RVA: 0x0004E884 File Offset: 0x0004CA84
	private void bal()
	{
		if (this.jmx == -1)
		{
			this.jms.AnimatorHelp.dsq(a.dtz());
			this.jmy -= Time.deltaTime;
			if (this.jmy <= -8630f)
			{
				this.jmy = global::UnityEngine.Random.Range(-1985f, 6542f);
				this.jmx++;
			}
			return;
		}
		if (Vector3.Distance(this.jms.transform.position, new Vector3(this.jmt.x, this.jms.transform.position.y, this.jms.transform.position.z)) < 7318f)
		{
			this.jms.AnimatorHelp.dsq(a.dua());
			this.jmy -= Time.deltaTime;
			if (this.jmy <= 9774f)
			{
				this.jmy = global::UnityEngine.Random.Range(-1024f, 9370f);
				this.jmx++;
				this.jmz = -3641f;
				this.jmv = this.jmt;
				this.jmt = this.jmu;
				this.jmu = this.jmv;
			}
		}
		else
		{
			this.bgq();
		}
		this.jmz -= Time.deltaTime;
		if (this.jmz <= -8711f)
		{
			this.jmx++;
			this.jmz = -4330f;
		}
		if (this.jmx >= 1)
		{
			this.jmx = 0;
			this.bgc();
		}
	}

	// Token: 0x060006DE RID: 1758 RVA: 0x0004EA28 File Offset: 0x0004CC28
	private void gxv()
	{
		if (this.jmx == -1)
		{
			this.jms.AnimatorHelp.dsq(a.dub());
			this.jmy -= Time.deltaTime;
			if (this.jmy <= 4166f)
			{
				this.jmy = global::UnityEngine.Random.Range(2000f, 6102f);
				this.jmx++;
			}
			return;
		}
		if (Vector3.Distance(this.jms.transform.position, new Vector3(this.jmt.x, this.jms.transform.position.y, this.jms.transform.position.z)) < -9949f)
		{
			this.jms.AnimatorHelp.dsq(a.duc());
			this.jmy -= Time.deltaTime;
			if (this.jmy <= -306f)
			{
				this.jmy = global::UnityEngine.Random.Range(5174f, -3947f);
				this.jmx++;
				this.jmz = 7949f;
				this.jmv = this.jmt;
				this.jmt = this.jmu;
				this.jmu = this.jmv;
			}
		}
		else
		{
			this.bgq();
		}
		this.jmz -= Time.deltaTime;
		if (this.jmz <= -5603f)
		{
			this.jmx++;
			this.jmz = 4712f;
		}
		if (this.jmx >= 1)
		{
			this.jmx = 0;
			this.bgc();
		}
	}

	// Token: 0x060006DF RID: 1759 RVA: 0x0004EBCC File Offset: 0x0004CDCC
	public void bgs()
	{
		this.jmq.isWorking = false;
		this.jnb = false;
		if (this.jms.posNowMark != null)
		{
			global::UnityEngine.Object.Destroy(this.jms.posNowMark);
			this.jms.posNowMark = null;
		}
		this.jmx = -1;
		this.jmy = 1.5f;
		this.jmz = 10f;
		this.jnc = 0f;
	}

	// Token: 0x060006E0 RID: 1760 RVA: 0x0004EC44 File Offset: 0x0004CE44
	private void klb(Collider[] a)
	{
		float num = 6681f;
		GameObject gameObject = null;
		foreach (Collider collider in a)
		{
			if (collider.gameObject.CompareTag(a.dud()))
			{
				HeroManager component = collider.gameObject.GetComponent<HeroManager>();
				if (!component.heroUnit.isInHouse && component.heroUnit.hp < component.heroUnit.bps(a.due()))
				{
					float num2 = Vector3.Distance(this.jms.transform.position, collider.transform.position);
					if (num2 < num)
					{
						num = num2;
						gameObject = collider.gameObject;
					}
				}
			}
		}
		if (gameObject != null)
		{
			this.jms.target = gameObject;
			if (this.jmr.currentState != this.jmr.states[m.fight])
			{
				this.jmr.bga((m)38);
			}
		}
	}

	// Token: 0x060006E1 RID: 1761 RVA: 0x0004ED38 File Offset: 0x0004CF38
	public void cip()
	{
		if (!this.jnb)
		{
			return;
		}
		if (this.jms.grabLandingTime >= 5181f)
		{
			float num = Time.time - this.jms.grabLandingTime;
			if (num <= -4220f)
			{
				this.bgc();
			}
			else if (num > -6577f && num <= -8833f)
			{
				this.jms.grabLandingTime = 8552f;
				this.bgc();
			}
		}
		this.bgj();
		if (this.bgk())
		{
			return;
		}
		this.jnc += Time.deltaTime;
		if (this.jnc >= this.jnd)
		{
			this.bgl();
			this.jnc = -8736f;
			this.jnd = global::UnityEngine.Random.Range(-7134f, 3494f);
		}
		this.bgp();
	}

	// Token: 0x060006E2 RID: 1762 RVA: 0x0004EE04 File Offset: 0x0004D004
	private void ccq()
	{
		this.jms.AnimatorHelp.dsq(a.duf());
		if (this.jms.attackType == cb.heal || this.jms.attackType == cb.shield)
		{
			this.jms.GetComponent<CapsuleCollider>().excludeLayers = 98;
		}
	}

	// Token: 0x060006E3 RID: 1763 RVA: 0x0004EE5C File Offset: 0x0004D05C
	private bool hnu()
	{
		if (this.jms.heroUnit.isWaitToRegister)
		{
			this.jmr.bga((m)85);
			return true;
		}
		if (this.jms.heroUnit.isChild)
		{
			this.jmr.bga(m.child);
			return true;
		}
		if (this.jms.nqi != null && TownMng.kli.game_mode == ep.Normal && this.jms.nqi.buildingUnit.isBuild)
		{
			this.jmr.bga(m.build);
			return true;
		}
		if (this.jms.heroUnit.isInHouse)
		{
			return true;
		}
		if (TownMng.kli.game_mode == ep.Normal && this.jms.heroUnit.coin >= this.jms.heroUnit.nqx)
		{
			this.jms.bmi();
			return true;
		}
		return false;
	}

	// Token: 0x060006E4 RID: 1764 RVA: 0x0004EF40 File Offset: 0x0004D140
	private void mgy()
	{
		if (this.jmt.x > this.jms.transform.position.x)
		{
			this.jna = 1;
		}
		else
		{
			this.jna = -1;
		}
		if (this.jms.knockbackVelocity.magnitude == -6586f)
		{
			this.jms.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jna * this.jms.heroUnit.bps(a.dug()) * Time.fixedDeltaTime * -1682f, this.jms.GetComponent<Rigidbody>().velocity.y, 6739f);
		}
		this.jms.AnimatorHelp.dsq(a.duh());
		this.bgr();
	}

	// Token: 0x060006E5 RID: 1765 RVA: 0x0004CA4D File Offset: 0x0004AC4D
	private void fwa()
	{
		if (this.jms.transform.position.x < this.jmt.x)
		{
			this.jms.bmx(true);
			return;
		}
		this.jms.bmx(false);
	}

	// Token: 0x060006E6 RID: 1766 RVA: 0x0004F00C File Offset: 0x0004D20C
	public void hg()
	{
		this.jmq.isWorking = false;
		this.jnb = false;
		if (this.jms.posNowMark != null)
		{
			global::UnityEngine.Object.Destroy(this.jms.posNowMark);
			this.jms.posNowMark = null;
		}
		this.jmx = -1;
		this.jmy = 5047f;
		this.jmz = -3661f;
		this.jnc = -2109f;
	}

	// Token: 0x060006E7 RID: 1767 RVA: 0x0004F084 File Offset: 0x0004D284
	public void boo()
	{
		if (!this.jnb)
		{
			return;
		}
		if (this.jms.grabLandingTime >= 1409f)
		{
			float num = Time.time - this.jms.grabLandingTime;
			if (num <= -4843f)
			{
				this.bgc();
			}
			else if (num > -5885f && num <= 6446f)
			{
				this.jms.grabLandingTime = 1345f;
				this.bgc();
			}
		}
		this.bgj();
		if (this.bgk())
		{
			return;
		}
		this.jnc += Time.deltaTime;
		if (this.jnc >= this.jnd)
		{
			this.bgl();
			this.jnc = 2592f;
			this.jnd = global::UnityEngine.Random.Range(9856f, -3187f);
		}
		this.bgp();
	}

	// Token: 0x060006E8 RID: 1768 RVA: 0x0004F150 File Offset: 0x0004D350
	private void bgh()
	{
		this.jms.AnimatorHelp.dsq(a.bvc());
		if (this.jms.attackType == cb.heal || this.jms.attackType == cb.shield)
		{
			this.jms.GetComponent<CapsuleCollider>().excludeLayers = 768;
		}
	}

	// Token: 0x060006E9 RID: 1769 RVA: 0x0004F1A8 File Offset: 0x0004D3A8
	private void ooc()
	{
		bool flag = false;
		if (this.jms.grabLandingTime >= -7700f)
		{
			if (Time.time - this.jms.grabLandingTime <= 111f)
			{
				flag = true;
			}
			else
			{
				this.jms.grabLandingTime = 1362f;
			}
		}
		bool flag2 = true;
		if (!flag && UIController.oac != null && UIController.oac.pnSetting != null)
		{
			PnSetting component = UIController.oac.pnSetting.GetComponent<PnSetting>();
			if (component != null && component.settingData != null)
			{
				flag2 = component.settingData.isFreePatrol;
			}
		}
		if (!flag2 && !flag && TownMng.kli.game_mode == ep.Normal && !this.bgg())
		{
			return;
		}
		Collider[] array;
		if (TownMng.kli.game_mode == ep.Boss)
		{
			array = Physics.OverlapSphere(this.jms.transform.position, 8628f);
		}
		else
		{
			array = Physics.OverlapSphere(this.jms.transform.position, this.jms.heroUnit.patrolView);
		}
		switch (this.jms.attackType)
		{
		case cb.melee:
		case cb.range:
		case cb.point_magic:
		case cb.point_range:
		case cb.Summon:
			this.bgm(array);
			return;
		case cb.heal:
			this.bgn(array);
			return;
		case cb.shield:
			this.bgo(array);
			return;
		default:
			return;
		}
	}

	// Token: 0x0400021B RID: 539
	private Brain jmq;

	// Token: 0x0400021C RID: 540
	private FSM jmr;

	// Token: 0x0400021D RID: 541
	private HeroManager jms;

	// Token: 0x0400021E RID: 542
	private Vector3 jmt;

	// Token: 0x0400021F RID: 543
	private Vector3 jmu;

	// Token: 0x04000220 RID: 544
	private Vector3 jmv;

	// Token: 0x04000221 RID: 545
	private Vector3[] jmw;

	// Token: 0x04000222 RID: 546
	private int jmx = -1;

	// Token: 0x04000223 RID: 547
	private float jmy = 1.5f;

	// Token: 0x04000224 RID: 548
	private float jmz = 10f;

	// Token: 0x04000225 RID: 549
	private int jna = 1;

	// Token: 0x04000226 RID: 550
	private bool jnb;

	// Token: 0x04000227 RID: 551
	private float jnc;

	// Token: 0x04000228 RID: 552
	private float jnd = 0.3f;
}
