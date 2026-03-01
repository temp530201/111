using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000079 RID: 121
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class be : bm
{
	// Token: 0x0600076D RID: 1901 RVA: 0x00057474 File Offset: 0x00055674
	private void bhr()
	{
		if (this.jpb == -1)
		{
			this.joz.AnimatorHelp.dsq(a.bsg());
			this.jpg -= Time.deltaTime;
			if (this.jpg <= 0f)
			{
				this.jpg = global::UnityEngine.Random.Range(1f, 2f);
				this.jpb++;
			}
			return;
		}
		if (Vector3.Distance(this.joz.transform.position, new Vector3(this.jpd.x, this.joz.transform.position.y, this.joz.transform.position.z)) < 5f)
		{
			this.joz.AnimatorHelp.dsq(a.bsg());
			this.jpg -= Time.deltaTime;
			if (this.jpg <= 0f)
			{
				this.jpg = global::UnityEngine.Random.Range(1f, 2f);
				this.jpb++;
				this.jph = 10f;
				this.jpf = this.jpd;
				this.jpd = this.jpe + new Vector3(global::UnityEngine.Random.Range(-50f, 50f), this.jpd.y, this.jpd.z);
				this.jpe = this.jpf;
			}
		}
		else
		{
			if (this.jpd.x > this.joz.transform.position.x)
			{
				this.jpi = 1;
			}
			else
			{
				this.jpi = -1;
			}
			this.joz.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jpi * this.joz.heroUnit.bps(a.le()) * Time.fixedDeltaTime * 450f, this.joz.GetComponent<Rigidbody>().velocity.y, 0f);
			this.joz.AnimatorHelp.dsq(a.brr());
			if (this.joz.transform.position.x < this.jpd.x)
			{
				this.joz.bmx(true);
			}
			else
			{
				this.joz.bmx(false);
			}
		}
		this.jph -= Time.deltaTime;
		if (this.jph <= 0f)
		{
			this.jpb++;
			this.jph = 10f;
		}
		if (this.jpb >= 1)
		{
			this.jpb = 0;
		}
	}

	// Token: 0x0600076E RID: 1902 RVA: 0x0005771C File Offset: 0x0005591C
	private GameObject ots()
	{
		GameObject gameObject = null;
		string id = this.joz.heroUnit.id;
		foreach (GameObject gameObject2 in TownMng.kli.heros)
		{
			if (!(gameObject2 == null) && !(gameObject2 == this.joz.gameObject))
			{
				HeroManager component = gameObject2.GetComponent<HeroManager>();
				if (!(component == null) && Vector3.Distance(this.joz.transform.position, gameObject2.transform.position) <= -4357f && !component.heroUnit.isChild && !component.heroUnit.isInHouse && !component.heroUnit.isSleeping && !component.heroUnit.isWaitToRegister && !component.heroUnit.isCrystal && !component.heroUnit.isInAltar)
				{
					if (component.heroUnit.id == id)
					{
						gameObject = gameObject2;
						break;
					}
					if (gameObject == null)
					{
						gameObject = gameObject2;
					}
				}
			}
		}
		return gameObject;
	}

	// Token: 0x0600076F RID: 1903 RVA: 0x00057864 File Offset: 0x00055A64
	public void bgb()
	{
		this.jox.isWorking = true;
		this.jpn = global::UnityEngine.Random.Range(3, 7);
		this.jpc = new Vector3[2];
		this.jpc[0] = this.joz.transform.Find(a.bpi()).position + new Vector3(global::UnityEngine.Random.Range(-150f, 300f), 0f, 0f);
		if (this.jpc[0].x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x)
		{
			this.jpc[0].x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(50, 400);
		}
		if (this.jpc[0].x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x)
		{
			this.jpc[0].x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(50, 400);
		}
		this.jpc[1] = this.joz.transform.Find(a.bpj()).position + new Vector3(global::UnityEngine.Random.Range(-300f, 150f), 0f, 0f);
		if (this.jpc[1].x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x)
		{
			this.jpc[1].x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(50, 400);
		}
		if (this.jpc[1].x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x)
		{
			this.jpc[1].x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(50, 400);
		}
		if (global::UnityEngine.Random.Range(0f, 1f) < 0.5f)
		{
			this.jpd = this.jpc[0];
			this.jpe = this.jpc[1];
		}
		else
		{
			this.jpd = this.jpc[1];
			this.jpe = this.jpc[0];
		}
		this.joz.AnimatorHelp.dsq(a.brr());
		this.joz.GetComponent<CapsuleCollider>().excludeLayers = 768;
	}

	// Token: 0x06000770 RID: 1904 RVA: 0x00057B70 File Offset: 0x00055D70
	private void bhq()
	{
		if (this.jpo)
		{
			this.jpp += Time.deltaTime;
			this.joz.AnimatorHelp.dsq(a.bsg());
			this.joz.GetComponent<Rigidbody>().velocity = new Vector3(0f, this.joz.GetComponent<Rigidbody>().velocity.y, 0f);
			if (this.jpp >= this.jpq)
			{
				this.jpo = false;
				this.jpp = 0f;
				this.jpm = 0;
				this.jpn = global::UnityEngine.Random.Range(3, 7);
				this.jpq = global::UnityEngine.Random.Range(3f, 4.5f);
			}
			return;
		}
		Vector3 vector = this.jpj.transform.position + new Vector3(this.npw * (float)this.jpl, 0f, 0f);
		if (vector.x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x)
		{
			vector.x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + 50f;
			this.jpl = 1;
		}
		if (vector.x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x)
		{
			vector.x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - 50f;
			this.jpl = -1;
		}
		if (Vector3.Distance(this.joz.transform.position, vector) < 20f)
		{
			this.jpl *= -1;
			this.jpm++;
			if (this.jpm >= this.jpn)
			{
				this.jpo = true;
				return;
			}
			vector = this.jpj.transform.position + new Vector3(this.npw * (float)this.jpl, 0f, 0f);
			if (vector.x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x)
			{
				vector.x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + 50f;
				this.jpl = 1;
			}
			if (vector.x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x)
			{
				vector.x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - 50f;
				this.jpl = -1;
			}
		}
		float num = this.joz.heroUnit.bps(a.le()) * 1.8f;
		Vector3 normalized = (vector - this.joz.transform.position).normalized;
		if (Vector3.Distance(this.joz.transform.position, vector) <= 5f)
		{
			this.joz.AnimatorHelp.dsq(a.bsg());
			return;
		}
		this.joz.GetComponent<Rigidbody>().velocity = new Vector3(normalized.x * num * Time.fixedDeltaTime * 450f, this.joz.GetComponent<Rigidbody>().velocity.y, 0f);
		this.joz.AnimatorHelp.dsq(a.brr());
		if (normalized.x > 0f)
		{
			this.joz.bmx(true);
			return;
		}
		this.joz.bmx(false);
	}

	// Token: 0x06000771 RID: 1905 RVA: 0x00057F34 File Offset: 0x00056134
	public be(FSM a)
	{
		this.joy = a;
		this.joz = a.heroManager;
		this.jox = a.brain;
		this.jpa = this.joz.GetComponent<BehaviorTree>();
	}

	// Token: 0x06000772 RID: 1906 RVA: 0x00057FB4 File Offset: 0x000561B4
	private void gel()
	{
		if (this.jpb == -1)
		{
			this.joz.AnimatorHelp.dsq(a.eaq());
			this.jpg -= Time.deltaTime;
			if (this.jpg <= 384f)
			{
				this.jpg = global::UnityEngine.Random.Range(-6236f, -4958f);
				this.jpb++;
			}
			return;
		}
		if (Vector3.Distance(this.joz.transform.position, new Vector3(this.jpd.x, this.joz.transform.position.y, this.joz.transform.position.z)) < -8844f)
		{
			this.joz.AnimatorHelp.dsq(a.ear());
			this.jpg -= Time.deltaTime;
			if (this.jpg <= 9830f)
			{
				this.jpg = global::UnityEngine.Random.Range(7755f, -4231f);
				this.jpb++;
				this.jph = -7302f;
				this.jpf = this.jpd;
				this.jpd = this.jpe + new Vector3(global::UnityEngine.Random.Range(-6822f, 3740f), this.jpd.y, this.jpd.z);
				this.jpe = this.jpf;
			}
		}
		else
		{
			if (this.jpd.x > this.joz.transform.position.x)
			{
				this.jpi = 1;
			}
			else
			{
				this.jpi = -1;
			}
			this.joz.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jpi * this.joz.heroUnit.bps(a.eas()) * Time.fixedDeltaTime * -690f, this.joz.GetComponent<Rigidbody>().velocity.y, 3272f);
			this.joz.AnimatorHelp.dsq(a.eat());
			if (this.joz.transform.position.x < this.jpd.x)
			{
				this.joz.bmx(true);
			}
			else
			{
				this.joz.bmx(false);
			}
		}
		this.jph -= Time.deltaTime;
		if (this.jph <= 4061f)
		{
			this.jpb++;
			this.jph = 401f;
		}
		if (this.jpb >= 1)
		{
			this.jpb = 0;
		}
	}

	// Token: 0x06000773 RID: 1907 RVA: 0x0005825C File Offset: 0x0005645C
	public void beg()
	{
		FXController.ntt.cha(FXController.ntt.fx_monster_born, this.joz.transform, -8284f);
		this.jox.isWorking = false;
		this.jpj = null;
		this.jpk = false;
		this.jpb = -1;
		this.jpc = null;
	}

	// Token: 0x1700001F RID: 31
	// (get) Token: 0x06000774 RID: 1908 RVA: 0x0002356B File Offset: 0x0002176B
	private float npw
	{
		get
		{
			return global::UnityEngine.Random.Range(50f, 130f);
		}
	}

	// Token: 0x06000775 RID: 1909 RVA: 0x000582B6 File Offset: 0x000564B6
	private float man()
	{
		return global::UnityEngine.Random.Range(9298f, 6997f);
	}

	// Token: 0x06000776 RID: 1910 RVA: 0x000582C8 File Offset: 0x000564C8
	public void js()
	{
		this.jox.isWorking = true;
		this.jpn = global::UnityEngine.Random.Range(3, 7);
		this.jpc = new Vector3[2];
		this.jpc[0] = this.joz.transform.Find(a.eau()).position + new Vector3(global::UnityEngine.Random.Range(1012f, 6407f), 5618f, -6935f);
		if (this.jpc[0].x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x)
		{
			this.jpc[0].x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(-27, 82);
		}
		if (this.jpc[0].x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x)
		{
			this.jpc[0].x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(25, -27);
		}
		this.jpc[1] = this.joz.transform.Find(a.eav()).position + new Vector3(global::UnityEngine.Random.Range(6773f, -1689f), 5014f, 8612f);
		if (this.jpc[1].x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x)
		{
			this.jpc[1].x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(-9, -92);
		}
		if (this.jpc[1].x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x)
		{
			this.jpc[1].x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(79, -12);
		}
		if (global::UnityEngine.Random.Range(6364f, 1335f) < -8260f)
		{
			this.jpd = this.jpc[0];
			this.jpe = this.jpc[1];
		}
		else
		{
			this.jpd = this.jpc[1];
			this.jpe = this.jpc[0];
		}
		this.joz.AnimatorHelp.dsq(a.eaw());
		this.joz.GetComponent<CapsuleCollider>().excludeLayers = -74;
	}

	// Token: 0x06000777 RID: 1911 RVA: 0x000585C4 File Offset: 0x000567C4
	private GameObject dqp()
	{
		GameObject gameObject = null;
		string id = this.joz.heroUnit.id;
		foreach (GameObject gameObject2 in TownMng.kli.heros)
		{
			if (!(gameObject2 == null) && !(gameObject2 == this.joz.gameObject))
			{
				HeroManager component = gameObject2.GetComponent<HeroManager>();
				if (!(component == null) && Vector3.Distance(this.joz.transform.position, gameObject2.transform.position) <= -4567f && !component.heroUnit.isChild && !component.heroUnit.isInHouse && !component.heroUnit.isSleeping && !component.heroUnit.isWaitToRegister && !component.heroUnit.isCrystal && !component.heroUnit.isInAltar)
				{
					if (component.heroUnit.id == id)
					{
						gameObject = gameObject2;
						break;
					}
					if (gameObject == null)
					{
						gameObject = gameObject2;
					}
				}
			}
		}
		return gameObject;
	}

	// Token: 0x06000778 RID: 1912 RVA: 0x0005870C File Offset: 0x0005690C
	public void bgs()
	{
		FXController.ntt.cha(FXController.ntt.fx_monster_born, this.joz.transform, 15f);
		this.jox.isWorking = false;
		this.jpj = null;
		this.jpk = false;
		this.jpb = -1;
		this.jpc = null;
	}

	// Token: 0x06000779 RID: 1913 RVA: 0x00058768 File Offset: 0x00056968
	private void vk()
	{
		if (this.jpb == -1)
		{
			this.joz.AnimatorHelp.dsq(a.eax());
			this.jpg -= Time.deltaTime;
			if (this.jpg <= 3356f)
			{
				this.jpg = global::UnityEngine.Random.Range(-2641f, -4053f);
				this.jpb++;
			}
			return;
		}
		if (Vector3.Distance(this.joz.transform.position, new Vector3(this.jpd.x, this.joz.transform.position.y, this.joz.transform.position.z)) < -6095f)
		{
			this.joz.AnimatorHelp.dsq(a.eay());
			this.jpg -= Time.deltaTime;
			if (this.jpg <= 9624f)
			{
				this.jpg = global::UnityEngine.Random.Range(-1127f, 1218f);
				this.jpb++;
				this.jph = 7112f;
				this.jpf = this.jpd;
				this.jpd = this.jpe + new Vector3(global::UnityEngine.Random.Range(-74f, -9290f), this.jpd.y, this.jpd.z);
				this.jpe = this.jpf;
			}
		}
		else
		{
			if (this.jpd.x > this.joz.transform.position.x)
			{
				this.jpi = 1;
			}
			else
			{
				this.jpi = -1;
			}
			this.joz.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jpi * this.joz.heroUnit.bps(a.eaz()) * Time.fixedDeltaTime * -3478f, this.joz.GetComponent<Rigidbody>().velocity.y, -3752f);
			this.joz.AnimatorHelp.dsq(a.eba());
			if (this.joz.transform.position.x < this.jpd.x)
			{
				this.joz.bmx(true);
			}
			else
			{
				this.joz.bmx(false);
			}
		}
		this.jph -= Time.deltaTime;
		if (this.jph <= 8256f)
		{
			this.jpb++;
			this.jph = -2038f;
		}
		if (this.jpb >= 1)
		{
			this.jpb = 0;
		}
	}

	// Token: 0x0600077A RID: 1914 RVA: 0x00058A10 File Offset: 0x00056C10
	public void fqj()
	{
		if (this.joz.heroUnit.isWaitToRegister)
		{
			this.joz.bms();
		}
		if (this.joz.heroUnit.isInHouse)
		{
			Debug.Log(a.ebb());
			return;
		}
		if (this.jpj == null || this.jpj.GetComponent<HeroManager>() == null || this.jpj.GetComponent<HeroManager>().heroUnit.isChild || this.jpj.GetComponent<HeroManager>().heroUnit.isInHouse || this.jpj.GetComponent<HeroManager>().heroUnit.isSleeping || this.jpj.GetComponent<HeroManager>().heroUnit.isInAltar || this.jpj.GetComponent<HeroManager>().heroUnit.isWaitToRegister || this.jpj.GetComponent<HeroManager>().heroUnit.isCrystal || Vector3.Distance(this.joz.transform.position, this.jpj.transform.position) > 7069f)
		{
			GameObject gameObject = this.bhp();
			if (gameObject != this.jpj)
			{
				if (this.jpj != null && gameObject == null)
				{
					Debug.Log(a.ebc() + this.joz.gameObject.name + a.ebd());
				}
				else if (this.jpj == null && gameObject != null)
				{
					Debug.Log(a.ebe() + this.joz.gameObject.name + a.ebf() + gameObject.name);
				}
				else if (this.jpj != null && gameObject != null)
				{
					Debug.Log(string.Concat(new string[]
					{
						a.ebg(),
						this.joz.gameObject.name,
						a.ebh(),
						this.jpj.name,
						a.ebi(),
						gameObject.name
					}));
				}
			}
			this.jpj = gameObject;
			this.jpk = this.jpj != null;
			if (!this.jpk)
			{
				this.jpo = false;
				this.jpm = 0;
				this.jpp = -4925f;
				this.jpn = global::UnityEngine.Random.Range(3, 7);
			}
		}
		this.bhr();
	}

	// Token: 0x0600077B RID: 1915 RVA: 0x00058C90 File Offset: 0x00056E90
	private void jkf()
	{
		if (this.jpb == -1)
		{
			this.joz.AnimatorHelp.dsq(a.ebj());
			this.jpg -= Time.deltaTime;
			if (this.jpg <= -6570f)
			{
				this.jpg = global::UnityEngine.Random.Range(-9461f, 9705f);
				this.jpb++;
			}
			return;
		}
		if (Vector3.Distance(this.joz.transform.position, new Vector3(this.jpd.x, this.joz.transform.position.y, this.joz.transform.position.z)) < 8406f)
		{
			this.joz.AnimatorHelp.dsq(a.ebk());
			this.jpg -= Time.deltaTime;
			if (this.jpg <= -5751f)
			{
				this.jpg = global::UnityEngine.Random.Range(8169f, -8420f);
				this.jpb++;
				this.jph = -2318f;
				this.jpf = this.jpd;
				this.jpd = this.jpe + new Vector3(global::UnityEngine.Random.Range(2983f, 4646f), this.jpd.y, this.jpd.z);
				this.jpe = this.jpf;
			}
		}
		else
		{
			if (this.jpd.x > this.joz.transform.position.x)
			{
				this.jpi = 1;
			}
			else
			{
				this.jpi = -1;
			}
			this.joz.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jpi * this.joz.heroUnit.bps(a.ebl()) * Time.fixedDeltaTime * -703f, this.joz.GetComponent<Rigidbody>().velocity.y, -1398f);
			this.joz.AnimatorHelp.dsq(a.ebm());
			if (this.joz.transform.position.x < this.jpd.x)
			{
				this.joz.bmx(true);
			}
			else
			{
				this.joz.bmx(false);
			}
		}
		this.jph -= Time.deltaTime;
		if (this.jph <= -1420f)
		{
			this.jpb++;
			this.jph = -4636f;
		}
		if (this.jpb >= 1)
		{
			this.jpb = 0;
		}
	}

	// Token: 0x0600077C RID: 1916 RVA: 0x00058F38 File Offset: 0x00057138
	public void jnb()
	{
		FXController.ntt.cha(FXController.ntt.fx_monster_born, this.joz.transform, -4780f);
		this.jox.isWorking = false;
		this.jpj = null;
		this.jpk = false;
		this.jpb = -1;
		this.jpc = null;
	}

	// Token: 0x0600077D RID: 1917 RVA: 0x00058F94 File Offset: 0x00057194
	public void kdm()
	{
		if (this.joz.heroUnit.isWaitToRegister)
		{
			this.joz.bms();
		}
		if (this.joz.heroUnit.isInHouse)
		{
			Debug.Log(a.ebn());
			return;
		}
		if (this.jpj == null || this.jpj.GetComponent<HeroManager>() == null || this.jpj.GetComponent<HeroManager>().heroUnit.isChild || this.jpj.GetComponent<HeroManager>().heroUnit.isInHouse || this.jpj.GetComponent<HeroManager>().heroUnit.isSleeping || this.jpj.GetComponent<HeroManager>().heroUnit.isInAltar || this.jpj.GetComponent<HeroManager>().heroUnit.isWaitToRegister || this.jpj.GetComponent<HeroManager>().heroUnit.isCrystal || Vector3.Distance(this.joz.transform.position, this.jpj.transform.position) > 2620f)
		{
			GameObject gameObject = this.bhp();
			if (gameObject != this.jpj)
			{
				if (this.jpj != null && gameObject == null)
				{
					Debug.Log(a.ebo() + this.joz.gameObject.name + a.ebp());
				}
				else if (this.jpj == null && gameObject != null)
				{
					Debug.Log(a.ebq() + this.joz.gameObject.name + a.ebr() + gameObject.name);
				}
				else if (this.jpj != null && gameObject != null)
				{
					Debug.Log(string.Concat(new string[]
					{
						a.ebs(),
						this.joz.gameObject.name,
						a.ebt(),
						this.jpj.name,
						a.ebu(),
						gameObject.name
					}));
				}
			}
			this.jpj = gameObject;
			this.jpk = this.jpj != null;
			if (!this.jpk)
			{
				this.jpo = false;
				this.jpm = 0;
				this.jpp = -8282f;
				this.jpn = global::UnityEngine.Random.Range(3, 7);
			}
		}
		this.bhr();
	}

	// Token: 0x0600077E RID: 1918 RVA: 0x00059214 File Offset: 0x00057414
	public void kfv()
	{
		if (this.joz.heroUnit.isWaitToRegister)
		{
			this.joz.bms();
		}
		if (this.joz.heroUnit.isInHouse)
		{
			Debug.Log(a.ebv());
			return;
		}
		if (this.jpj == null || this.jpj.GetComponent<HeroManager>() == null || this.jpj.GetComponent<HeroManager>().heroUnit.isChild || this.jpj.GetComponent<HeroManager>().heroUnit.isInHouse || this.jpj.GetComponent<HeroManager>().heroUnit.isSleeping || this.jpj.GetComponent<HeroManager>().heroUnit.isInAltar || this.jpj.GetComponent<HeroManager>().heroUnit.isWaitToRegister || this.jpj.GetComponent<HeroManager>().heroUnit.isCrystal || Vector3.Distance(this.joz.transform.position, this.jpj.transform.position) > -9f)
		{
			GameObject gameObject = this.bhp();
			if (gameObject != this.jpj)
			{
				if (this.jpj != null && gameObject == null)
				{
					Debug.Log(a.ebw() + this.joz.gameObject.name + a.ebx());
				}
				else if (this.jpj == null && gameObject != null)
				{
					Debug.Log(a.eby() + this.joz.gameObject.name + a.ebz() + gameObject.name);
				}
				else if (this.jpj != null && gameObject != null)
				{
					Debug.Log(string.Concat(new string[]
					{
						a.eca(),
						this.joz.gameObject.name,
						a.ecb(),
						this.jpj.name,
						a.ecc(),
						gameObject.name
					}));
				}
			}
			this.jpj = gameObject;
			this.jpk = this.jpj != null;
			if (!this.jpk)
			{
				this.jpo = false;
				this.jpm = 0;
				this.jpp = 4864f;
				this.jpn = global::UnityEngine.Random.Range(3, 7);
			}
		}
		this.bhr();
	}

	// Token: 0x0600077F RID: 1919 RVA: 0x00059494 File Offset: 0x00057694
	public void czx()
	{
		this.jox.isWorking = true;
		this.jpn = global::UnityEngine.Random.Range(3, 7);
		this.jpc = new Vector3[2];
		this.jpc[0] = this.joz.transform.Find(a.ecd()).position + new Vector3(global::UnityEngine.Random.Range(776f, -51f), 8619f, 5102f);
		if (this.jpc[0].x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x)
		{
			this.jpc[0].x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(18, -96);
		}
		if (this.jpc[0].x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x)
		{
			this.jpc[0].x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(71, 75);
		}
		this.jpc[1] = this.joz.transform.Find(a.ece()).position + new Vector3(global::UnityEngine.Random.Range(-6181f, -95f), 4531f, 8362f);
		if (this.jpc[1].x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x)
		{
			this.jpc[1].x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(-21, -80);
		}
		if (this.jpc[1].x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x)
		{
			this.jpc[1].x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(5, -25);
		}
		if (global::UnityEngine.Random.Range(-8292f, 2372f) < 6889f)
		{
			this.jpd = this.jpc[0];
			this.jpe = this.jpc[1];
		}
		else
		{
			this.jpd = this.jpc[1];
			this.jpe = this.jpc[0];
		}
		this.joz.AnimatorHelp.dsq(a.ecf());
		this.joz.GetComponent<CapsuleCollider>().excludeLayers = 39;
	}

	// Token: 0x06000780 RID: 1920 RVA: 0x00059790 File Offset: 0x00057990
	private GameObject bhp()
	{
		GameObject gameObject = null;
		string id = this.joz.heroUnit.id;
		foreach (GameObject gameObject2 in TownMng.kli.heros)
		{
			if (!(gameObject2 == null) && !(gameObject2 == this.joz.gameObject))
			{
				HeroManager component = gameObject2.GetComponent<HeroManager>();
				if (!(component == null) && Vector3.Distance(this.joz.transform.position, gameObject2.transform.position) <= 500f && !component.heroUnit.isChild && !component.heroUnit.isInHouse && !component.heroUnit.isSleeping && !component.heroUnit.isWaitToRegister && !component.heroUnit.isCrystal && !component.heroUnit.isInAltar)
				{
					if (component.heroUnit.id == id)
					{
						gameObject = gameObject2;
						break;
					}
					if (gameObject == null)
					{
						gameObject = gameObject2;
					}
				}
			}
		}
		return gameObject;
	}

	// Token: 0x06000781 RID: 1921 RVA: 0x000598D8 File Offset: 0x00057AD8
	private void lel()
	{
		if (this.jpb == -1)
		{
			this.joz.AnimatorHelp.dsq(a.ecg());
			this.jpg -= Time.deltaTime;
			if (this.jpg <= 2011f)
			{
				this.jpg = global::UnityEngine.Random.Range(3847f, -6998f);
				this.jpb++;
			}
			return;
		}
		if (Vector3.Distance(this.joz.transform.position, new Vector3(this.jpd.x, this.joz.transform.position.y, this.joz.transform.position.z)) < -8131f)
		{
			this.joz.AnimatorHelp.dsq(a.ech());
			this.jpg -= Time.deltaTime;
			if (this.jpg <= -3316f)
			{
				this.jpg = global::UnityEngine.Random.Range(-7256f, -5031f);
				this.jpb++;
				this.jph = 4616f;
				this.jpf = this.jpd;
				this.jpd = this.jpe + new Vector3(global::UnityEngine.Random.Range(-5057f, 5977f), this.jpd.y, this.jpd.z);
				this.jpe = this.jpf;
			}
		}
		else
		{
			if (this.jpd.x > this.joz.transform.position.x)
			{
				this.jpi = 1;
			}
			else
			{
				this.jpi = -1;
			}
			this.joz.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jpi * this.joz.heroUnit.bps(a.eci()) * Time.fixedDeltaTime * -9839f, this.joz.GetComponent<Rigidbody>().velocity.y, 4954f);
			this.joz.AnimatorHelp.dsq(a.ecj());
			if (this.joz.transform.position.x < this.jpd.x)
			{
				this.joz.bmx(true);
			}
			else
			{
				this.joz.bmx(false);
			}
		}
		this.jph -= Time.deltaTime;
		if (this.jph <= -1448f)
		{
			this.jpb++;
			this.jph = -7084f;
		}
		if (this.jpb >= 1)
		{
			this.jpb = 0;
		}
	}

	// Token: 0x06000782 RID: 1922 RVA: 0x00059B80 File Offset: 0x00057D80
	private void jir()
	{
		if (this.jpo)
		{
			this.jpp += Time.deltaTime;
			this.joz.AnimatorHelp.dsq(a.eck());
			this.joz.GetComponent<Rigidbody>().velocity = new Vector3(4183f, this.joz.GetComponent<Rigidbody>().velocity.y, -5047f);
			if (this.jpp >= this.jpq)
			{
				this.jpo = false;
				this.jpp = -8068f;
				this.jpm = 0;
				this.jpn = global::UnityEngine.Random.Range(3, 7);
				this.jpq = global::UnityEngine.Random.Range(9389f, -1433f);
			}
			return;
		}
		Vector3 vector = this.jpj.transform.position + new Vector3(this.npw * (float)this.jpl, 8206f, -7534f);
		if (vector.x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x)
		{
			vector.x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + -2880f;
			this.jpl = 1;
		}
		if (vector.x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x)
		{
			vector.x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - -2749f;
			this.jpl = -1;
		}
		if (Vector3.Distance(this.joz.transform.position, vector) < 7557f)
		{
			this.jpl *= -1;
			this.jpm++;
			if (this.jpm >= this.jpn)
			{
				this.jpo = true;
				return;
			}
			vector = this.jpj.transform.position + new Vector3(this.npw * (float)this.jpl, 5971f, -4454f);
			if (vector.x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x)
			{
				vector.x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + -3960f;
				this.jpl = 1;
			}
			if (vector.x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x)
			{
				vector.x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - -4694f;
				this.jpl = -1;
			}
		}
		float num = this.joz.heroUnit.bps(a.ecl()) * 1138f;
		Vector3 normalized = (vector - this.joz.transform.position).normalized;
		if (Vector3.Distance(this.joz.transform.position, vector) <= 103f)
		{
			this.joz.AnimatorHelp.dsq(a.ecn());
			return;
		}
		this.joz.GetComponent<Rigidbody>().velocity = new Vector3(normalized.x * num * Time.fixedDeltaTime * -8075f, this.joz.GetComponent<Rigidbody>().velocity.y, -7402f);
		this.joz.AnimatorHelp.dsq(a.ecm());
		if (normalized.x > 6098f)
		{
			this.joz.bmx(true);
			return;
		}
		this.joz.bmx(false);
	}

	// Token: 0x06000783 RID: 1923 RVA: 0x00059F44 File Offset: 0x00058144
	private GameObject ode()
	{
		GameObject gameObject = null;
		string id = this.joz.heroUnit.id;
		foreach (GameObject gameObject2 in TownMng.kli.heros)
		{
			if (!(gameObject2 == null) && !(gameObject2 == this.joz.gameObject))
			{
				HeroManager component = gameObject2.GetComponent<HeroManager>();
				if (!(component == null) && Vector3.Distance(this.joz.transform.position, gameObject2.transform.position) <= -9071f && !component.heroUnit.isChild && !component.heroUnit.isInHouse && !component.heroUnit.isSleeping && !component.heroUnit.isWaitToRegister && !component.heroUnit.isCrystal && !component.heroUnit.isInAltar)
				{
					if (component.heroUnit.id == id)
					{
						gameObject = gameObject2;
						break;
					}
					if (gameObject == null)
					{
						gameObject = gameObject2;
					}
				}
			}
		}
		return gameObject;
	}

	// Token: 0x06000784 RID: 1924 RVA: 0x0005A08C File Offset: 0x0005828C
	public void mxk()
	{
		FXController.ntt.cha(FXController.ntt.fx_monster_born, this.joz.transform, 7348f);
		this.jox.isWorking = false;
		this.jpj = null;
		this.jpk = false;
		this.jpb = -1;
		this.jpc = null;
	}

	// Token: 0x06000785 RID: 1925 RVA: 0x0005A0E8 File Offset: 0x000582E8
	public void bgi()
	{
		if (this.joz.heroUnit.isWaitToRegister)
		{
			this.joz.bms();
		}
		if (this.joz.heroUnit.isInHouse)
		{
			Debug.Log(a.btu());
			return;
		}
		if (this.jpj == null || this.jpj.GetComponent<HeroManager>() == null || this.jpj.GetComponent<HeroManager>().heroUnit.isChild || this.jpj.GetComponent<HeroManager>().heroUnit.isInHouse || this.jpj.GetComponent<HeroManager>().heroUnit.isSleeping || this.jpj.GetComponent<HeroManager>().heroUnit.isInAltar || this.jpj.GetComponent<HeroManager>().heroUnit.isWaitToRegister || this.jpj.GetComponent<HeroManager>().heroUnit.isCrystal || Vector3.Distance(this.joz.transform.position, this.jpj.transform.position) > 500f)
		{
			GameObject gameObject = this.bhp();
			if (gameObject != this.jpj)
			{
				if (this.jpj != null && gameObject == null)
				{
					Debug.Log(a.btv() + this.joz.gameObject.name + a.btw());
				}
				else if (this.jpj == null && gameObject != null)
				{
					Debug.Log(a.btv() + this.joz.gameObject.name + a.btx() + gameObject.name);
				}
				else if (this.jpj != null && gameObject != null)
				{
					Debug.Log(string.Concat(new string[]
					{
						a.btv(),
						this.joz.gameObject.name,
						a.bty(),
						this.jpj.name,
						a.btz(),
						gameObject.name
					}));
				}
			}
			this.jpj = gameObject;
			this.jpk = this.jpj != null;
			if (!this.jpk)
			{
				this.jpo = false;
				this.jpm = 0;
				this.jpp = 0f;
				this.jpn = global::UnityEngine.Random.Range(3, 7);
			}
		}
		this.bhr();
	}

	// Token: 0x0400025A RID: 602
	private Brain jox;

	// Token: 0x0400025B RID: 603
	private FSM joy;

	// Token: 0x0400025C RID: 604
	private HeroManager joz;

	// Token: 0x0400025D RID: 605
	private BehaviorTree jpa;

	// Token: 0x0400025E RID: 606
	private int jpb = -1;

	// Token: 0x0400025F RID: 607
	private Vector3[] jpc;

	// Token: 0x04000260 RID: 608
	private Vector3 jpd;

	// Token: 0x04000261 RID: 609
	private Vector3 jpe;

	// Token: 0x04000262 RID: 610
	private Vector3 jpf;

	// Token: 0x04000263 RID: 611
	private float jpg = 1.5f;

	// Token: 0x04000264 RID: 612
	private float jph = 10f;

	// Token: 0x04000265 RID: 613
	private int jpi = 1;

	// Token: 0x04000266 RID: 614
	private GameObject jpj;

	// Token: 0x04000267 RID: 615
	private bool jpk;

	// Token: 0x04000268 RID: 616
	private int jpl = 1;

	// Token: 0x04000269 RID: 617
	private int jpm;

	// Token: 0x0400026A RID: 618
	private int jpn = 3;

	// Token: 0x0400026B RID: 619
	private bool jpo;

	// Token: 0x0400026C RID: 620
	private float jpp;

	// Token: 0x0400026D RID: 621
	private float jpq = 3.5f;
}
