using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000078 RID: 120
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class bd : bm
{
	// Token: 0x06000758 RID: 1880 RVA: 0x00055274 File Offset: 0x00053474
	public void fni()
	{
		this.joq.isWorking = false;
		CapsuleCollider component = this.jos.GetComponent<CapsuleCollider>();
		if (component != null)
		{
			component.excludeLayers = -71;
		}
		this.jou = null;
		this.jov = 0;
	}

	// Token: 0x06000759 RID: 1881 RVA: 0x000552C0 File Offset: 0x000534C0
	public void bgb()
	{
		this.joq.isWorking = true;
		CapsuleCollider component = this.jos.GetComponent<CapsuleCollider>();
		if (component != null)
		{
			component.excludeLayers = 768;
		}
		Team team = MainController.kfg.teamManager.ctg(this.jos.heroUnit.teamId);
		if (team != null)
		{
			this.jou = team.ctq();
			return;
		}
		Debug.LogError(a.cef());
	}

	// Token: 0x0600075A RID: 1882 RVA: 0x00055338 File Offset: 0x00053538
	public bd(FSM a)
	{
		this.jor = a;
		this.jos = a.heroManager;
		this.joq = a.brain;
		this.jot = this.jos.GetComponent<BehaviorTree>();
	}

	// Token: 0x0600075B RID: 1883 RVA: 0x00055388 File Offset: 0x00053588
	private void hqv()
	{
		int num = MainController.kfg.teamManager.ctg(this.jos.heroUnit.teamId).ctp(this.jos.heroUnit.guid);
		if (Mathf.Abs(this.jos.transform.position.x - this.jou.transform.position.x) <= this.jow * (float)num)
		{
			this.jos.AnimatorHelp.dsq(a.dyr());
			return;
		}
		if (this.jou.transform.position.x > this.jos.transform.position.x)
		{
			this.jov = 1;
		}
		else
		{
			this.jov = -1;
		}
		if (this.jos.knockbackVelocity.magnitude == 1097f)
		{
			this.jos.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jov * this.jou.GetComponent<HeroManager>().heroUnit.bps(a.dys()) * Time.fixedDeltaTime * -1088f * -8924f, this.jos.GetComponent<Rigidbody>().velocity.y, -9716f);
		}
		if (this.jos.transform.position.x < this.jou.transform.position.x)
		{
			this.jos.bmx(true);
		}
		else
		{
			this.jos.bmx(false);
		}
		this.jos.AnimatorHelp.dsq(a.dyt());
	}

	// Token: 0x0600075C RID: 1884 RVA: 0x0005552C File Offset: 0x0005372C
	private void bhl(Collider[] a)
	{
		float num = float.MaxValue;
		GameObject gameObject = null;
		GameObject gameObject2 = null;
		GameObject gameObject3 = null;
		GameObject gameObject4 = null;
		float num2 = float.MaxValue;
		float num3 = float.MaxValue;
		float num4 = float.MaxValue;
		foreach (Collider collider in a)
		{
			if (collider.gameObject.CompareTag(a.boo()))
			{
				HeroManager component = collider.gameObject.GetComponent<HeroManager>();
				if (!component.heroUnit.isInHouse && !component.heroUnit.isDead)
				{
					float num5 = Vector3.Distance(this.jos.transform.position, collider.transform.position);
					bool flag = component.heroUnit.xg();
					float num6 = component.heroUnit.hp / component.heroUnit.nqk;
					if (!flag && num5 < num2)
					{
						num2 = num5;
						gameObject2 = collider.gameObject;
					}
					if (component.attackType == cb.melee && num6 < num3)
					{
						num3 = num6;
						gameObject3 = collider.gameObject;
					}
					if (num6 < num4)
					{
						num4 = num6;
						gameObject4 = collider.gameObject;
					}
					if (num5 < num)
					{
						num = num5;
						gameObject = collider.gameObject;
					}
				}
			}
		}
		GameObject gameObject5;
		if (gameObject2 != null)
		{
			gameObject5 = gameObject2;
		}
		else if (gameObject3 != null)
		{
			gameObject5 = gameObject3;
		}
		else if (gameObject4 != null)
		{
			gameObject5 = gameObject4;
		}
		else
		{
			gameObject5 = gameObject;
		}
		if (gameObject5 != null)
		{
			this.jos.target = gameObject5;
			if (this.jor.currentState != this.jor.states[m.fight])
			{
				this.jor.bga(m.fight_ready);
			}
		}
	}

	// Token: 0x0600075D RID: 1885 RVA: 0x000556D8 File Offset: 0x000538D8
	private void cms()
	{
		int num = MainController.kfg.teamManager.ctg(this.jos.heroUnit.teamId).ctp(this.jos.heroUnit.guid);
		if (Mathf.Abs(this.jos.transform.position.x - this.jou.transform.position.x) <= this.jow * (float)num)
		{
			this.jos.AnimatorHelp.dsq(a.dyu());
			return;
		}
		if (this.jou.transform.position.x > this.jos.transform.position.x)
		{
			this.jov = 1;
		}
		else
		{
			this.jov = -1;
		}
		if (this.jos.knockbackVelocity.magnitude == -2833f)
		{
			this.jos.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jov * this.jou.GetComponent<HeroManager>().heroUnit.bps(a.dyv()) * Time.fixedDeltaTime * -5242f * -914f, this.jos.GetComponent<Rigidbody>().velocity.y, -7853f);
		}
		if (this.jos.transform.position.x < this.jou.transform.position.x)
		{
			this.jos.bmx(true);
		}
		else
		{
			this.jos.bmx(false);
		}
		this.jos.AnimatorHelp.dsq(a.dyw());
	}

	// Token: 0x0600075E RID: 1886 RVA: 0x0005587C File Offset: 0x00053A7C
	private void bhk(Collider[] a)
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
					float num2 = Vector3.Distance(this.jos.transform.position, collider.transform.position);
					if (num2 < num)
					{
						num = num2;
						gameObject = collider.gameObject;
						Debug.Log(a.cec() + gameObject.name);
					}
				}
			}
		}
		if (gameObject != null)
		{
			this.jos.target = gameObject;
			if (this.jor.currentState != this.jor.states[m.fight])
			{
				this.jor.bga(m.fight);
			}
		}
	}

	// Token: 0x0600075F RID: 1887 RVA: 0x00055984 File Offset: 0x00053B84
	private void bhn()
	{
		int num = MainController.kfg.teamManager.ctg(this.jos.heroUnit.teamId).ctp(this.jos.heroUnit.guid);
		if (Mathf.Abs(this.jos.transform.position.x - this.jou.transform.position.x) <= this.jow * (float)num)
		{
			this.jos.AnimatorHelp.dsq(a.bvc());
			return;
		}
		if (this.jou.transform.position.x > this.jos.transform.position.x)
		{
			this.jov = 1;
		}
		else
		{
			this.jov = -1;
		}
		if (this.jos.knockbackVelocity.magnitude == 0f)
		{
			this.jos.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jov * this.jou.GetComponent<HeroManager>().heroUnit.bps(a.le()) * Time.fixedDeltaTime * 450f * 1.5f, this.jos.GetComponent<Rigidbody>().velocity.y, 0f);
		}
		if (this.jos.transform.position.x < this.jou.transform.position.x)
		{
			this.jos.bmx(true);
		}
		else
		{
			this.jos.bmx(false);
		}
		this.jos.AnimatorHelp.dsq(a.bvc());
	}

	// Token: 0x06000760 RID: 1888 RVA: 0x00055B28 File Offset: 0x00053D28
	public void bgs()
	{
		this.joq.isWorking = false;
		CapsuleCollider component = this.jos.GetComponent<CapsuleCollider>();
		if (component != null)
		{
			component.excludeLayers = 256;
		}
		this.jou = null;
		this.jov = 0;
	}

	// Token: 0x06000761 RID: 1889 RVA: 0x00055B74 File Offset: 0x00053D74
	public void gjn()
	{
		if (this.jos.heroUnit.teamId == -1)
		{
			this.jor.bga(m.patrol);
			Debug.Log(a.dyx());
			return;
		}
		if (this.jou == null)
		{
			Team team = MainController.kfg.teamManager.ctg(this.jos.heroUnit.teamId);
			if (team != null)
			{
				this.jou = team.ctq();
			}
			if (this.jou == null)
			{
				Debug.LogError(a.dyy() + this.jos.heroUnit.custom_name + a.dyz());
				MainController.kfg.teamManager.ctf(this.jos.gameObject, this.jos.heroUnit.teamId, true);
				this.jos.heroUnit.teamId = -1;
				this.jor.bga(m.patrol);
				return;
			}
		}
		HeroManager heroManager = this.jou.GetComponent<HeroManager>();
		if (heroManager == null)
		{
			Debug.LogError(a.dza() + this.jos.heroUnit.custom_name + a.dzb());
			MainController.kfg.teamManager.ctf(this.jos.gameObject, this.jos.heroUnit.teamId, true);
			this.jos.heroUnit.teamId = -1;
			this.jor.bga(m.patrol);
			return;
		}
		if (!heroManager.heroUnit.isTeamLeader)
		{
			Team team2 = MainController.kfg.teamManager.ctg(this.jos.heroUnit.teamId);
			if (team2 != null)
			{
				this.jou = team2.ctq();
			}
			if (this.jou == this.jos.gameObject)
			{
				this.jor.bga(m.patrol);
				Debug.Log(a.dzc());
				return;
			}
		}
		if (this.jos.nqi != null && this.jos.nqi.buildingUnit.isBuild)
		{
			this.jor.bga(m.build);
			return;
		}
		if (this.jos.nqi == null)
		{
			MainController.kfg.teamManager.ctf(this.jos.gameObject, this.jos.heroUnit.teamId, true);
			this.jor.bga(m.fight);
			return;
		}
		if (this.jos.heroUnit.isInHouse)
		{
			Debug.Log(a.dzd());
			return;
		}
		if (this.jos.heroUnit.coin >= this.jos.heroUnit.nqx && !this.jos.heroUnit.isInAltar && !this.jos.heroUnit.isWaitToRegister && TownMng.kli.game_mode == ep.Normal)
		{
			this.jor.bga(m.sleep);
			this.jos.bmj(FXController.ntt.fx_emoji_storage);
			Debug.Log(a.dze());
			return;
		}
		if (this.jou == null)
		{
			Debug.LogError(a.dzf());
			return;
		}
		if (Mathf.Abs(this.jos.transform.position.x - this.jou.transform.position.x) <= 8011f)
		{
			Collider[] array = Physics.OverlapSphere(this.jou.transform.position, this.jou.GetComponent<HeroManager>().heroUnit.patrolView);
			if (this.jos.attackType == cb.melee || this.jos.attackType == cb.range || this.jos.attackType == cb.point_range || this.jos.attackType == cb.point_magic)
			{
				this.bhj(array);
				if (this.jor.currentState != this.jor.states[m.follow])
				{
					return;
				}
			}
			else if (this.jos.attackType == cb.heal)
			{
				this.bhk(array);
				if (this.jor.currentState != this.jor.states[m.follow])
				{
					return;
				}
			}
			else if (this.jos.attackType == cb.shield)
			{
				this.bhl(array);
				if (this.jor.currentState != this.jor.states[m.follow])
				{
					return;
				}
			}
			else if (this.jos.attackType == cb.Summon)
			{
				this.bhm(array);
				if (this.jor.currentState != this.jor.states[m.follow])
				{
					return;
				}
			}
		}
		heroManager = this.jou.GetComponent<HeroManager>();
		if (heroManager == null)
		{
			Debug.LogError(a.dzg());
			return;
		}
		if (heroManager.heroUnit.isDead)
		{
			this.jos.AnimatorHelp.dsq(a.dzh());
			return;
		}
		this.bhn();
	}

	// Token: 0x06000762 RID: 1890 RVA: 0x00056034 File Offset: 0x00054234
	public void dtl()
	{
		this.joq.isWorking = true;
		CapsuleCollider component = this.jos.GetComponent<CapsuleCollider>();
		if (component != null)
		{
			component.excludeLayers = 6;
		}
		Team team = MainController.kfg.teamManager.ctg(this.jos.heroUnit.teamId);
		if (team != null)
		{
			this.jou = team.ctq();
			return;
		}
		Debug.LogError(a.dzi());
	}

	// Token: 0x06000763 RID: 1891 RVA: 0x000560A8 File Offset: 0x000542A8
	public void nhi()
	{
		this.joq.isWorking = false;
		CapsuleCollider component = this.jos.GetComponent<CapsuleCollider>();
		if (component != null)
		{
			component.excludeLayers = -47;
		}
		this.jou = null;
		this.jov = 0;
	}

	// Token: 0x06000764 RID: 1892 RVA: 0x000560F4 File Offset: 0x000542F4
	public void ioq()
	{
		this.joq.isWorking = true;
		CapsuleCollider component = this.jos.GetComponent<CapsuleCollider>();
		if (component != null)
		{
			component.excludeLayers = 89;
		}
		Team team = MainController.kfg.teamManager.ctg(this.jos.heroUnit.teamId);
		if (team != null)
		{
			this.jou = team.ctq();
			return;
		}
		Debug.LogError(a.dzj());
	}

	// Token: 0x06000765 RID: 1893 RVA: 0x0005616C File Offset: 0x0005436C
	public void nvl()
	{
		if (this.jos.heroUnit.teamId == -1)
		{
			this.jor.bga(m.patrol);
			Debug.Log(a.dzk());
			return;
		}
		if (this.jou == null)
		{
			Team team = MainController.kfg.teamManager.ctg(this.jos.heroUnit.teamId);
			if (team != null)
			{
				this.jou = team.ctq();
			}
			if (this.jou == null)
			{
				Debug.LogError(a.dzl() + this.jos.heroUnit.custom_name + a.dzm());
				MainController.kfg.teamManager.ctf(this.jos.gameObject, this.jos.heroUnit.teamId, true);
				this.jos.heroUnit.teamId = -1;
				this.jor.bga(m.patrol);
				return;
			}
		}
		HeroManager heroManager = this.jou.GetComponent<HeroManager>();
		if (heroManager == null)
		{
			Debug.LogError(a.dzn() + this.jos.heroUnit.custom_name + a.dzo());
			MainController.kfg.teamManager.ctf(this.jos.gameObject, this.jos.heroUnit.teamId, true);
			this.jos.heroUnit.teamId = -1;
			this.jor.bga(m.patrol);
			return;
		}
		if (!heroManager.heroUnit.isTeamLeader)
		{
			Team team2 = MainController.kfg.teamManager.ctg(this.jos.heroUnit.teamId);
			if (team2 != null)
			{
				this.jou = team2.ctq();
			}
			if (this.jou == this.jos.gameObject)
			{
				this.jor.bga(m.patrol);
				Debug.Log(a.dzp());
				return;
			}
		}
		if (this.jos.nqi != null && this.jos.nqi.buildingUnit.isBuild)
		{
			this.jor.bga(m.build);
			return;
		}
		if (this.jos.nqi == null)
		{
			MainController.kfg.teamManager.ctf(this.jos.gameObject, this.jos.heroUnit.teamId, true);
			this.jor.bga((m)87);
			return;
		}
		if (this.jos.heroUnit.isInHouse)
		{
			Debug.Log(a.dzq());
			return;
		}
		if (this.jos.heroUnit.coin >= this.jos.heroUnit.nqx && !this.jos.heroUnit.isInAltar && !this.jos.heroUnit.isWaitToRegister && TownMng.kli.game_mode == ep.Normal)
		{
			this.jor.bga(m.sleep);
			this.jos.bmj(FXController.ntt.fx_emoji_storage);
			Debug.Log(a.dzr());
			return;
		}
		if (this.jou == null)
		{
			Debug.LogError(a.dzs());
			return;
		}
		if (Mathf.Abs(this.jos.transform.position.x - this.jou.transform.position.x) <= 2550f)
		{
			Collider[] array = Physics.OverlapSphere(this.jou.transform.position, this.jou.GetComponent<HeroManager>().heroUnit.patrolView);
			if (this.jos.attackType == cb.melee || this.jos.attackType == cb.range || this.jos.attackType == cb.point_range || this.jos.attackType == cb.point_magic)
			{
				this.bhj(array);
				if (this.jor.currentState != this.jor.states[m.follow])
				{
					return;
				}
			}
			else if (this.jos.attackType == cb.heal)
			{
				this.bhk(array);
				if (this.jor.currentState != this.jor.states[m.follow])
				{
					return;
				}
			}
			else if (this.jos.attackType == cb.shield)
			{
				this.bhl(array);
				if (this.jor.currentState != this.jor.states[m.follow])
				{
					return;
				}
			}
			else if (this.jos.attackType == cb.Summon)
			{
				this.bhm(array);
				if (this.jor.currentState != this.jor.states[m.follow])
				{
					return;
				}
			}
		}
		heroManager = this.jou.GetComponent<HeroManager>();
		if (heroManager == null)
		{
			Debug.LogError(a.dzt());
			return;
		}
		if (heroManager.heroUnit.isDead)
		{
			this.jos.AnimatorHelp.dsq(a.dzu());
			return;
		}
		this.bhn();
	}

	// Token: 0x06000766 RID: 1894 RVA: 0x0005662C File Offset: 0x0005482C
	public void ogx()
	{
		if (this.jos.heroUnit.teamId == -1)
		{
			this.jor.bga(m.patrol);
			Debug.Log(a.dzv());
			return;
		}
		if (this.jou == null)
		{
			Team team = MainController.kfg.teamManager.ctg(this.jos.heroUnit.teamId);
			if (team != null)
			{
				this.jou = team.ctq();
			}
			if (this.jou == null)
			{
				Debug.LogError(a.dzw() + this.jos.heroUnit.custom_name + a.dzx());
				MainController.kfg.teamManager.ctf(this.jos.gameObject, this.jos.heroUnit.teamId, true);
				this.jos.heroUnit.teamId = -1;
				this.jor.bga(m.patrol);
				return;
			}
		}
		HeroManager heroManager = this.jou.GetComponent<HeroManager>();
		if (heroManager == null)
		{
			Debug.LogError(a.dzy() + this.jos.heroUnit.custom_name + a.dzz());
			MainController.kfg.teamManager.ctf(this.jos.gameObject, this.jos.heroUnit.teamId, true);
			this.jos.heroUnit.teamId = -1;
			this.jor.bga(m.patrol);
			return;
		}
		if (!heroManager.heroUnit.isTeamLeader)
		{
			Team team2 = MainController.kfg.teamManager.ctg(this.jos.heroUnit.teamId);
			if (team2 != null)
			{
				this.jou = team2.ctq();
			}
			if (this.jou == this.jos.gameObject)
			{
				this.jor.bga(m.patrol);
				Debug.Log(a.eaa());
				return;
			}
		}
		if (this.jos.nqi != null && this.jos.nqi.buildingUnit.isBuild)
		{
			this.jor.bga(m.build);
			return;
		}
		if (this.jos.nqi == null)
		{
			MainController.kfg.teamManager.ctf(this.jos.gameObject, this.jos.heroUnit.teamId, true);
			this.jor.bga((m)(-62));
			return;
		}
		if (this.jos.heroUnit.isInHouse)
		{
			Debug.Log(a.eab());
			return;
		}
		if (this.jos.heroUnit.coin >= this.jos.heroUnit.nqx && !this.jos.heroUnit.isInAltar && !this.jos.heroUnit.isWaitToRegister && TownMng.kli.game_mode == ep.Normal)
		{
			this.jor.bga(m.sleep);
			this.jos.bmj(FXController.ntt.fx_emoji_storage);
			Debug.Log(a.eac());
			return;
		}
		if (this.jou == null)
		{
			Debug.LogError(a.ead());
			return;
		}
		if (Mathf.Abs(this.jos.transform.position.x - this.jou.transform.position.x) <= 6848f)
		{
			Collider[] array = Physics.OverlapSphere(this.jou.transform.position, this.jou.GetComponent<HeroManager>().heroUnit.patrolView);
			if (this.jos.attackType == cb.melee || this.jos.attackType == cb.range || this.jos.attackType == cb.point_range || this.jos.attackType == cb.point_magic)
			{
				this.bhj(array);
				if (this.jor.currentState != this.jor.states[m.follow])
				{
					return;
				}
			}
			else if (this.jos.attackType == cb.heal)
			{
				this.bhk(array);
				if (this.jor.currentState != this.jor.states[m.follow])
				{
					return;
				}
			}
			else if (this.jos.attackType == cb.shield)
			{
				this.bhl(array);
				if (this.jor.currentState != this.jor.states[m.follow])
				{
					return;
				}
			}
			else if (this.jos.attackType == cb.Summon)
			{
				this.bhm(array);
				if (this.jor.currentState != this.jor.states[m.follow])
				{
					return;
				}
			}
		}
		heroManager = this.jou.GetComponent<HeroManager>();
		if (heroManager == null)
		{
			Debug.LogError(a.eae());
			return;
		}
		if (heroManager.heroUnit.isDead)
		{
			this.jos.AnimatorHelp.dsq(a.eaf());
			return;
		}
		this.bhn();
	}

	// Token: 0x06000767 RID: 1895 RVA: 0x00056AEC File Offset: 0x00054CEC
	public void bgi()
	{
		if (this.jos.heroUnit.teamId == -1)
		{
			this.jor.bga(m.patrol);
			Debug.Log(a.cdx());
			return;
		}
		if (this.jou == null)
		{
			Team team = MainController.kfg.teamManager.ctg(this.jos.heroUnit.teamId);
			if (team != null)
			{
				this.jou = team.ctq();
			}
			if (this.jou == null)
			{
				Debug.LogError(a.eag() + this.jos.heroUnit.custom_name + a.eah());
				MainController.kfg.teamManager.ctf(this.jos.gameObject, this.jos.heroUnit.teamId, true);
				this.jos.heroUnit.teamId = -1;
				this.jor.bga(m.patrol);
				return;
			}
		}
		HeroManager heroManager = this.jou.GetComponent<HeroManager>();
		if (heroManager == null)
		{
			Debug.LogError(a.eai() + this.jos.heroUnit.custom_name + a.eah());
			MainController.kfg.teamManager.ctf(this.jos.gameObject, this.jos.heroUnit.teamId, true);
			this.jos.heroUnit.teamId = -1;
			this.jor.bga(m.patrol);
			return;
		}
		if (!heroManager.heroUnit.isTeamLeader)
		{
			Team team2 = MainController.kfg.teamManager.ctg(this.jos.heroUnit.teamId);
			if (team2 != null)
			{
				this.jou = team2.ctq();
			}
			if (this.jou == this.jos.gameObject)
			{
				this.jor.bga(m.patrol);
				Debug.Log(a.cea());
				return;
			}
		}
		if (this.jos.nqi != null && this.jos.nqi.buildingUnit.isBuild)
		{
			this.jor.bga(m.build);
			return;
		}
		if (this.jos.nqi == null)
		{
			MainController.kfg.teamManager.ctf(this.jos.gameObject, this.jos.heroUnit.teamId, true);
			this.jor.bga(m.WaitToRegister);
			return;
		}
		if (this.jos.heroUnit.isInHouse)
		{
			Debug.Log(a.btu());
			return;
		}
		if (this.jos.heroUnit.coin >= this.jos.heroUnit.nqx && !this.jos.heroUnit.isInAltar && !this.jos.heroUnit.isWaitToRegister && TownMng.kli.game_mode == ep.Normal)
		{
			this.jor.bga(m.sleep);
			this.jos.bmj(FXController.ntt.fx_emoji_storage);
			Debug.Log(a.eaj());
			return;
		}
		if (this.jou == null)
		{
			Debug.LogError(a.ceb());
			return;
		}
		if (Mathf.Abs(this.jos.transform.position.x - this.jou.transform.position.x) <= 100f)
		{
			Collider[] array = Physics.OverlapSphere(this.jou.transform.position, this.jou.GetComponent<HeroManager>().heroUnit.patrolView);
			if (this.jos.attackType == cb.melee || this.jos.attackType == cb.range || this.jos.attackType == cb.point_range || this.jos.attackType == cb.point_magic)
			{
				this.bhj(array);
				if (this.jor.currentState != this.jor.states[m.follow])
				{
					return;
				}
			}
			else if (this.jos.attackType == cb.heal)
			{
				this.bhk(array);
				if (this.jor.currentState != this.jor.states[m.follow])
				{
					return;
				}
			}
			else if (this.jos.attackType == cb.shield)
			{
				this.bhl(array);
				if (this.jor.currentState != this.jor.states[m.follow])
				{
					return;
				}
			}
			else if (this.jos.attackType == cb.Summon)
			{
				this.bhm(array);
				if (this.jor.currentState != this.jor.states[m.follow])
				{
					return;
				}
			}
		}
		heroManager = this.jou.GetComponent<HeroManager>();
		if (heroManager == null)
		{
			Debug.LogError(a.cee());
			return;
		}
		if (heroManager.heroUnit.isDead)
		{
			this.jos.AnimatorHelp.dsq(a.bvc());
			return;
		}
		this.bhn();
	}

	// Token: 0x06000768 RID: 1896 RVA: 0x00056FAC File Offset: 0x000551AC
	public void jty()
	{
		this.joq.isWorking = false;
		CapsuleCollider component = this.jos.GetComponent<CapsuleCollider>();
		if (component != null)
		{
			component.excludeLayers = 51;
		}
		this.jou = null;
		this.jov = 0;
	}

	// Token: 0x06000769 RID: 1897 RVA: 0x00056FF8 File Offset: 0x000551F8
	private void bhj(Collider[] a)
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
					float num2 = Vector3.Distance(this.jos.transform.position, collider.transform.position);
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
			this.jos.target = gameObject;
			if (this.jor.currentState != this.jor.states[m.fight])
			{
				this.jor.bga(m.fight);
			}
		}
	}

	// Token: 0x0600076A RID: 1898 RVA: 0x000570E0 File Offset: 0x000552E0
	private void qe()
	{
		int num = MainController.kfg.teamManager.ctg(this.jos.heroUnit.teamId).ctp(this.jos.heroUnit.guid);
		if (Mathf.Abs(this.jos.transform.position.x - this.jou.transform.position.x) <= this.jow * (float)num)
		{
			this.jos.AnimatorHelp.dsq(a.eak());
			return;
		}
		if (this.jou.transform.position.x > this.jos.transform.position.x)
		{
			this.jov = 1;
		}
		else
		{
			this.jov = -1;
		}
		if (this.jos.knockbackVelocity.magnitude == -3422f)
		{
			this.jos.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jov * this.jou.GetComponent<HeroManager>().heroUnit.bps(a.eal()) * Time.fixedDeltaTime * -7639f * -1599f, this.jos.GetComponent<Rigidbody>().velocity.y, 906f);
		}
		if (this.jos.transform.position.x < this.jou.transform.position.x)
		{
			this.jos.bmx(true);
		}
		else
		{
			this.jos.bmx(false);
		}
		this.jos.AnimatorHelp.dsq(a.eam());
	}

	// Token: 0x0600076B RID: 1899 RVA: 0x00057284 File Offset: 0x00055484
	private void bhm(Collider[] a)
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
					float num2 = Vector3.Distance(this.jos.transform.position, collider.transform.position);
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
			this.jos.target = gameObject;
			if (this.jor.currentState != this.jor.states[m.fight])
			{
				this.jor.bga(m.fight);
			}
		}
	}

	// Token: 0x0600076C RID: 1900 RVA: 0x0005736C File Offset: 0x0005556C
	private void lyd(Collider[] a)
	{
		float num = 4484f;
		GameObject gameObject = null;
		foreach (Collider collider in a)
		{
			if (collider.gameObject.CompareTag(a.ean()))
			{
				HeroManager component = collider.gameObject.GetComponent<HeroManager>();
				if (!component.heroUnit.isInHouse && component.heroUnit.hp < component.heroUnit.bps(a.eao()))
				{
					float num2 = Vector3.Distance(this.jos.transform.position, collider.transform.position);
					if (num2 < num)
					{
						num = num2;
						gameObject = collider.gameObject;
						Debug.Log(a.eap() + gameObject.name);
					}
				}
			}
		}
		if (gameObject != null)
		{
			this.jos.target = gameObject;
			if (this.jor.currentState != this.jor.states[m.fight])
			{
				this.jor.bga(m.fight);
			}
		}
	}

	// Token: 0x04000253 RID: 595
	private Brain joq;

	// Token: 0x04000254 RID: 596
	private FSM jor;

	// Token: 0x04000255 RID: 597
	private HeroManager jos;

	// Token: 0x04000256 RID: 598
	private BehaviorTree jot;

	// Token: 0x04000257 RID: 599
	private GameObject jou;

	// Token: 0x04000258 RID: 600
	private int jov;

	// Token: 0x04000259 RID: 601
	private float jow = 28f;
}
