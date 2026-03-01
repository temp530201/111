using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200007B RID: 123
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class bh : bm
{
	// Token: 0x06000790 RID: 1936 RVA: 0x0005A594 File Offset: 0x00058794
	private void dsb()
	{
		if (this.jqa == -1)
		{
			this.jpy.AnimatorHelp.dsq(a.ecy());
			this.jqg -= Time.deltaTime;
			if (this.jqg <= -2425f)
			{
				this.jqg = global::UnityEngine.Random.Range(8062f, -9330f);
				this.jqa++;
			}
			return;
		}
		if (Vector3.Distance(this.jpy.transform.position, new Vector3(this.jqd.x, this.jpy.transform.position.y, this.jpy.transform.position.z)) < 7440f)
		{
			this.jpy.AnimatorHelp.dsq(a.ecz());
			this.jqg -= Time.deltaTime;
			if (this.jqg <= -7654f)
			{
				this.jqg = global::UnityEngine.Random.Range(-5344f, -7179f);
				this.jqa++;
				this.jqh = -7772f;
				this.jqf = this.jqd;
				this.jqd = this.jqe + new Vector3(global::UnityEngine.Random.Range(4600f, 57f), this.jqd.y, this.jqd.z);
				this.jqe = this.jqf;
			}
		}
		else
		{
			if (this.jqd.x > this.jpy.transform.position.x)
			{
				this.jqi = 1;
			}
			else
			{
				this.jqi = -1;
			}
			Rigidbody component = this.jpy.GetComponent<Rigidbody>();
			if (component != null && !component.isKinematic)
			{
				component.velocity = new Vector3((float)this.jqi * this.jpy.heroUnit.bps(a.eda()) * Time.fixedDeltaTime * -8004f, component.velocity.y, 3826f);
			}
			this.jpy.AnimatorHelp.dsq(a.edb());
			if (this.jpy.transform.position.x < this.jqd.x)
			{
				this.jpy.bmx(true);
			}
			else
			{
				this.jpy.bmx(false);
			}
		}
		this.jqh -= Time.deltaTime;
		if (this.jqh <= -28f)
		{
			this.jqa++;
			this.jqh = 5110f;
		}
		if (this.jqa >= 1)
		{
			this.jqa = 0;
		}
	}

	// Token: 0x06000791 RID: 1937 RVA: 0x0005A844 File Offset: 0x00058A44
	public void bgb()
	{
		this.jpw.isWorking = true;
		this.jqb = this.jpy.transform.Find(a.bpi()).position;
		this.jqc = this.jpy.transform.Find(a.bpj()).position;
		this.jqb = new Vector3(global::UnityEngine.Random.Range(this.jqb.x - 50f, this.jqb.x + 50f), this.jqb.y, this.jqb.z);
		this.jqc = new Vector3(global::UnityEngine.Random.Range(this.jqc.x - 50f, this.jqc.x + 50f), this.jqc.y, this.jqc.z);
		if (global::UnityEngine.Random.Range(0f, 1f) < 0.5f)
		{
			this.jqd = this.jqb;
			this.jqe = this.jqc;
		}
		else
		{
			this.jqd = this.jqc;
			this.jqe = this.jqb;
		}
		this.jpy.bms();
		this.jpy.AnimatorHelp.dsq(a.bvc());
		this.jqm = false;
	}

	// Token: 0x06000792 RID: 1938 RVA: 0x0005A99C File Offset: 0x00058B9C
	public void bgs()
	{
		this.jpw.isWorking = false;
		this.jqj = null;
		this.jqm = false;
		this.jqa = -1;
		this.jqn = 0f;
		this.jql = 3f;
	}

	// Token: 0x06000793 RID: 1939 RVA: 0x0005A9D5 File Offset: 0x00058BD5
	public void fnr()
	{
		this.jpw.isWorking = false;
		this.jqj = null;
		this.jqm = false;
		this.jqa = -1;
		this.jqn = 125f;
		this.jql = -6753f;
	}

	// Token: 0x06000794 RID: 1940 RVA: 0x0005AA10 File Offset: 0x00058C10
	public bh(FSM a)
	{
		this.jpx = a;
		this.jpy = a.heroManager;
		this.jpw = a.brain;
		this.jpz = this.jpy.GetComponent<BehaviorTree>();
	}

	// Token: 0x06000795 RID: 1941 RVA: 0x0005AA98 File Offset: 0x00058C98
	private void bht()
	{
		if (this.jqa == -1)
		{
			this.jpy.AnimatorHelp.dsq(a.cqr());
			this.jqg -= Time.deltaTime;
			if (this.jqg <= 0f)
			{
				this.jqg = global::UnityEngine.Random.Range(5f, 7f);
				this.jqa++;
			}
			return;
		}
		if (Vector3.Distance(this.jpy.transform.position, new Vector3(this.jqd.x, this.jpy.transform.position.y, this.jpy.transform.position.z)) < 5f)
		{
			this.jpy.AnimatorHelp.dsq(a.cqr());
			this.jqg -= Time.deltaTime;
			if (this.jqg <= 0f)
			{
				this.jqg = global::UnityEngine.Random.Range(5f, 7f);
				this.jqa++;
				this.jqh = 10f;
				this.jqf = this.jqd;
				this.jqd = this.jqe + new Vector3(global::UnityEngine.Random.Range(-50f, 50f), this.jqd.y, this.jqd.z);
				this.jqe = this.jqf;
			}
		}
		else
		{
			if (this.jqd.x > this.jpy.transform.position.x)
			{
				this.jqi = 1;
			}
			else
			{
				this.jqi = -1;
			}
			Rigidbody component = this.jpy.GetComponent<Rigidbody>();
			if (component != null && !component.isKinematic)
			{
				component.velocity = new Vector3((float)this.jqi * this.jpy.heroUnit.bps(a.le()) * Time.fixedDeltaTime * 450f, component.velocity.y, 0f);
			}
			this.jpy.AnimatorHelp.dsq(a.bvc());
			if (this.jpy.transform.position.x < this.jqd.x)
			{
				this.jpy.bmx(true);
			}
			else
			{
				this.jpy.bmx(false);
			}
		}
		this.jqh -= Time.deltaTime;
		if (this.jqh <= 0f)
		{
			this.jqa++;
			this.jqh = 10f;
		}
		if (this.jqa >= 1)
		{
			this.jqa = 0;
		}
	}

	// Token: 0x06000796 RID: 1942 RVA: 0x0005AD48 File Offset: 0x00058F48
	private void hqg(Vector3 a)
	{
		int num = ((a.x > this.jpy.transform.position.x) ? 1 : (-1));
		Rigidbody component = this.jpy.GetComponent<Rigidbody>();
		if (component != null && !component.isKinematic)
		{
			component.velocity = new Vector3((float)num * this.jpy.heroUnit.bps(a.edc()) * Time.fixedDeltaTime * 4735f, component.velocity.y, -4941f);
		}
		this.jpy.AnimatorHelp.dsq(a.edd());
		this.jpy.bmx(num > 0);
	}

	// Token: 0x06000797 RID: 1943 RVA: 0x0005ADF8 File Offset: 0x00058FF8
	private void fjw(Vector3 a)
	{
		int num = ((a.x > this.jpy.transform.position.x) ? 1 : (-1));
		Rigidbody component = this.jpy.GetComponent<Rigidbody>();
		if (component != null && !component.isKinematic)
		{
			component.velocity = new Vector3((float)num * this.jpy.heroUnit.bps(a.ede()) * Time.fixedDeltaTime * 4330f, component.velocity.y, -6957f);
		}
		this.jpy.AnimatorHelp.dsq(a.edf());
		this.jpy.bmx(num > 0);
	}

	// Token: 0x06000798 RID: 1944 RVA: 0x0005AEA8 File Offset: 0x000590A8
	public void mqd()
	{
		if (!this.jqm)
		{
			this.jql -= Time.deltaTime;
			if (this.jql > 7055f)
			{
				this.bht();
				return;
			}
			this.jqm = true;
			this.jql = -7953f;
		}
		if (!(this.jqj != null))
		{
			this.jqn += Time.deltaTime;
			if (this.jqn >= this.jqo)
			{
				this.jqn = 4235f;
				foreach (GameObject gameObject in TownMng.kli.buildings)
				{
					if (!(gameObject == null))
					{
						BuildingController component = gameObject.GetComponent<BuildingController>();
						if (component != null && component.bbn() && component.bbo(this.jpy.gameObject))
						{
							if (Vector3.Distance(new Vector3(this.jpy.transform.position.x, 7921f, -4580f), new Vector3(gameObject.transform.position.x, 4739f, 8978f)) < this.jqk)
							{
								component.bbp(this.jpy.gameObject);
								this.jpx.bga(m.patrol);
								return;
							}
							this.jqj = gameObject;
							return;
						}
					}
				}
			}
			this.bht();
			return;
		}
		if (Vector3.Distance(new Vector3(this.jpy.transform.position.x, -5373f, 9767f), new Vector3(this.jqj.transform.position.x, -4572f, 2850f)) < this.jqk)
		{
			this.jqj.GetComponent<BuildingController>().bbp(this.jpy.gameObject);
			this.jpx.bga(m.patrol);
			return;
		}
		this.bhs(this.jqj.transform.position);
	}

	// Token: 0x06000799 RID: 1945 RVA: 0x0005B0D4 File Offset: 0x000592D4
	public void doh()
	{
		this.jpw.isWorking = true;
		this.jqb = this.jpy.transform.Find(a.edg()).position;
		this.jqc = this.jpy.transform.Find(a.edh()).position;
		this.jqb = new Vector3(global::UnityEngine.Random.Range(this.jqb.x - -4813f, this.jqb.x + 3089f), this.jqb.y, this.jqb.z);
		this.jqc = new Vector3(global::UnityEngine.Random.Range(this.jqc.x - -5022f, this.jqc.x + 3305f), this.jqc.y, this.jqc.z);
		if (global::UnityEngine.Random.Range(6698f, 3226f) < 6074f)
		{
			this.jqd = this.jqb;
			this.jqe = this.jqc;
		}
		else
		{
			this.jqd = this.jqc;
			this.jqe = this.jqb;
		}
		this.jpy.bms();
		this.jpy.AnimatorHelp.dsq(a.edi());
		this.jqm = false;
	}

	// Token: 0x0600079A RID: 1946 RVA: 0x0005B22C File Offset: 0x0005942C
	private void bhs(Vector3 a)
	{
		int num = ((a.x > this.jpy.transform.position.x) ? 1 : (-1));
		Rigidbody component = this.jpy.GetComponent<Rigidbody>();
		if (component != null && !component.isKinematic)
		{
			component.velocity = new Vector3((float)num * this.jpy.heroUnit.bps(a.le()) * Time.fixedDeltaTime * 450f, component.velocity.y, 0f);
		}
		this.jpy.AnimatorHelp.dsq(a.bvc());
		this.jpy.bmx(num > 0);
	}

	// Token: 0x0600079B RID: 1947 RVA: 0x0005B2DC File Offset: 0x000594DC
	public void bgi()
	{
		if (!this.jqm)
		{
			this.jql -= Time.deltaTime;
			if (this.jql > 0f)
			{
				this.bht();
				return;
			}
			this.jqm = true;
			this.jql = 3f;
		}
		if (!(this.jqj != null))
		{
			this.jqn += Time.deltaTime;
			if (this.jqn >= this.jqo)
			{
				this.jqn = 0f;
				foreach (GameObject gameObject in TownMng.kli.buildings)
				{
					if (!(gameObject == null))
					{
						BuildingController component = gameObject.GetComponent<BuildingController>();
						if (component != null && component.bbn() && component.bbo(this.jpy.gameObject))
						{
							if (Vector3.Distance(new Vector3(this.jpy.transform.position.x, 0f, 0f), new Vector3(gameObject.transform.position.x, 0f, 0f)) < this.jqk)
							{
								component.bbp(this.jpy.gameObject);
								this.jpx.bga(m.patrol);
								return;
							}
							this.jqj = gameObject;
							return;
						}
					}
				}
			}
			this.bht();
			return;
		}
		if (Vector3.Distance(new Vector3(this.jpy.transform.position.x, 0f, 0f), new Vector3(this.jqj.transform.position.x, 0f, 0f)) < this.jqk)
		{
			this.jqj.GetComponent<BuildingController>().bbp(this.jpy.gameObject);
			this.jpx.bga(m.patrol);
			return;
		}
		this.bhs(this.jqj.transform.position);
	}

	// Token: 0x0600079C RID: 1948 RVA: 0x0005B508 File Offset: 0x00059708
	public void ksl()
	{
		this.jpw.isWorking = false;
		this.jqj = null;
		this.jqm = false;
		this.jqa = -1;
		this.jqn = 9635f;
		this.jql = -1880f;
	}

	// Token: 0x0600079D RID: 1949 RVA: 0x0005B541 File Offset: 0x00059741
	public void ntj()
	{
		this.jpw.isWorking = false;
		this.jqj = null;
		this.jqm = false;
		this.jqa = -1;
		this.jqn = -9992f;
		this.jql = 402f;
	}

	// Token: 0x0600079E RID: 1950 RVA: 0x0005B57C File Offset: 0x0005977C
	public void hcq()
	{
		this.jpw.isWorking = true;
		this.jqb = this.jpy.transform.Find(a.edj()).position;
		this.jqc = this.jpy.transform.Find(a.edk()).position;
		this.jqb = new Vector3(global::UnityEngine.Random.Range(this.jqb.x - 2978f, this.jqb.x + -5922f), this.jqb.y, this.jqb.z);
		this.jqc = new Vector3(global::UnityEngine.Random.Range(this.jqc.x - 9431f, this.jqc.x + -15f), this.jqc.y, this.jqc.z);
		if (global::UnityEngine.Random.Range(5504f, -2210f) < 6285f)
		{
			this.jqd = this.jqb;
			this.jqe = this.jqc;
		}
		else
		{
			this.jqd = this.jqc;
			this.jqe = this.jqb;
		}
		this.jpy.bms();
		this.jpy.AnimatorHelp.dsq(a.edl());
		this.jqm = false;
	}

	// Token: 0x0600079F RID: 1951 RVA: 0x0005B6D4 File Offset: 0x000598D4
	public void dgd()
	{
		if (!this.jqm)
		{
			this.jql -= Time.deltaTime;
			if (this.jql > -4499f)
			{
				this.bht();
				return;
			}
			this.jqm = true;
			this.jql = 315f;
		}
		if (!(this.jqj != null))
		{
			this.jqn += Time.deltaTime;
			if (this.jqn >= this.jqo)
			{
				this.jqn = 3817f;
				foreach (GameObject gameObject in TownMng.kli.buildings)
				{
					if (!(gameObject == null))
					{
						BuildingController component = gameObject.GetComponent<BuildingController>();
						if (component != null && component.bbn() && component.bbo(this.jpy.gameObject))
						{
							if (Vector3.Distance(new Vector3(this.jpy.transform.position.x, -5320f, 6115f), new Vector3(gameObject.transform.position.x, 2934f, -7793f)) < this.jqk)
							{
								component.bbp(this.jpy.gameObject);
								this.jpx.bga(m.patrol);
								return;
							}
							this.jqj = gameObject;
							return;
						}
					}
				}
			}
			this.bht();
			return;
		}
		if (Vector3.Distance(new Vector3(this.jpy.transform.position.x, -8875f, -4251f), new Vector3(this.jqj.transform.position.x, -9660f, -3974f)) < this.jqk)
		{
			this.jqj.GetComponent<BuildingController>().bbp(this.jpy.gameObject);
			this.jpx.bga(m.patrol);
			return;
		}
		this.bhs(this.jqj.transform.position);
	}

	// Token: 0x04000273 RID: 627
	private Brain jpw;

	// Token: 0x04000274 RID: 628
	private FSM jpx;

	// Token: 0x04000275 RID: 629
	private HeroManager jpy;

	// Token: 0x04000276 RID: 630
	private BehaviorTree jpz;

	// Token: 0x04000277 RID: 631
	private int jqa = -1;

	// Token: 0x04000278 RID: 632
	private Vector3 jqb;

	// Token: 0x04000279 RID: 633
	private Vector3 jqc;

	// Token: 0x0400027A RID: 634
	private Vector3 jqd;

	// Token: 0x0400027B RID: 635
	private Vector3 jqe;

	// Token: 0x0400027C RID: 636
	private Vector3 jqf;

	// Token: 0x0400027D RID: 637
	private float jqg = 5f;

	// Token: 0x0400027E RID: 638
	private float jqh = 10f;

	// Token: 0x0400027F RID: 639
	private int jqi = 1;

	// Token: 0x04000280 RID: 640
	private GameObject jqj;

	// Token: 0x04000281 RID: 641
	private float jqk = 20f;

	// Token: 0x04000282 RID: 642
	private float jql = 3f;

	// Token: 0x04000283 RID: 643
	private bool jqm;

	// Token: 0x04000284 RID: 644
	private float jqn;

	// Token: 0x04000285 RID: 645
	private float jqo = 3f;
}
