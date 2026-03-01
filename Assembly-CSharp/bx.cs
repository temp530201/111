using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200008C RID: 140
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class bx : bm
{
	// Token: 0x0600088C RID: 2188 RVA: 0x0006A397 File Offset: 0x00068597
	public void obc()
	{
		this.jti.isWorking = false;
		this.jtm = -5318f;
	}

	// Token: 0x0600088D RID: 2189 RVA: 0x0006A3B0 File Offset: 0x000685B0
	public void hcl()
	{
		if (this.jtk.monsterUnit.isDead)
		{
			return;
		}
		this.jtm -= Time.deltaTime;
		if (this.jtm <= 8991f)
		{
			if (this.jtk.target != null)
			{
				this.jtk.target = null;
			}
			this.jtj.bhy(bn.patrol);
			return;
		}
		if (this.jtl.x > this.jtk.transform.position.x)
		{
			this.jto = 1;
			this.jtk.deo(true);
		}
		else
		{
			this.jto = -1;
			this.jtk.deo(false);
		}
		this.jtk.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jto * this.jtk.monsterUnit.bps(a.emg()) * Time.fixedDeltaTime * -7976f, this.jtk.GetComponent<Rigidbody>().velocity.y, 1977f);
		this.jtk.AnimatorHelp.dsq(a.emh());
	}

	// Token: 0x0600088E RID: 2190 RVA: 0x0006A4D4 File Offset: 0x000686D4
	public void bgi()
	{
		if (this.jtk.monsterUnit.isDead)
		{
			return;
		}
		this.jtm -= Time.deltaTime;
		if (this.jtm <= 0f)
		{
			if (this.jtk.target != null)
			{
				this.jtk.target = null;
			}
			this.jtj.bhy(bn.patrol);
			return;
		}
		if (this.jtl.x > this.jtk.transform.position.x)
		{
			this.jto = 1;
			this.jtk.deo(true);
		}
		else
		{
			this.jto = -1;
			this.jtk.deo(false);
		}
		this.jtk.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jto * this.jtk.monsterUnit.bps(a.le()) * Time.fixedDeltaTime * 450f, this.jtk.GetComponent<Rigidbody>().velocity.y, 0f);
		this.jtk.AnimatorHelp.dsq(a.bpk());
	}

	// Token: 0x0600088F RID: 2191 RVA: 0x0006A5F6 File Offset: 0x000687F6
	public void bgs()
	{
		this.jti.isWorking = false;
		this.jtm = 0f;
	}

	// Token: 0x06000890 RID: 2192 RVA: 0x0006A60F File Offset: 0x0006880F
	public bx(MonsterFSM a)
	{
		this.jtj = a;
		this.jtk = a.monsterManager;
		this.jti = a.brain;
	}

	// Token: 0x06000891 RID: 2193 RVA: 0x0006A63D File Offset: 0x0006883D
	public void ib()
	{
		this.jti.isWorking = false;
		this.jtm = -8100f;
	}

	// Token: 0x06000892 RID: 2194 RVA: 0x0006A658 File Offset: 0x00068858
	public void isd()
	{
		this.jti.isWorking = true;
		if (this.jtk == null || this.jtk.monsterUnit == null || this.jtk.monsterUnit.isDead)
		{
			return;
		}
		Buff buff = this.jtk.monsterUnit.bqa(a.emi());
		if (buff == null)
		{
			Debug.LogError(a.emj() + this.jtk.monsterUnit.id + a.emk());
			this.jtm = 7506f;
		}
		else
		{
			this.jtm = buff.duration;
		}
		if (this.jtk.target != null)
		{
			this.jtn = this.jtk.transform.position - this.jtk.target.transform.position;
		}
		else
		{
			this.jtn = this.jtk.transform.position - TownMng.kli.altar.transform.position;
		}
		this.jtn.y = -414f;
		this.jtn.z = 1740f;
		this.jtn.Normalize();
		Vector3 vector = this.jtk.transform.position + this.jtn * 6130f;
		if (vector.x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x)
		{
			vector.x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(98, -83);
		}
		if (vector.x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x)
		{
			vector.x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(-41, 72);
		}
		this.jtl = vector;
		this.jtk.AnimatorHelp.dsq(a.eml());
	}

	// Token: 0x06000893 RID: 2195 RVA: 0x0006A882 File Offset: 0x00068A82
	public void hnx()
	{
		this.jti.isWorking = false;
		this.jtm = 6493f;
	}

	// Token: 0x06000894 RID: 2196 RVA: 0x0006A89C File Offset: 0x00068A9C
	public void bgb()
	{
		this.jti.isWorking = true;
		if (this.jtk == null || this.jtk.monsterUnit == null || this.jtk.monsterUnit.isDead)
		{
			return;
		}
		Buff buff = this.jtk.monsterUnit.bqa(a.go());
		if (buff == null)
		{
			Debug.LogError(a.emm() + this.jtk.monsterUnit.id + a.emn());
			this.jtm = 3f;
		}
		else
		{
			this.jtm = buff.duration;
		}
		if (this.jtk.target != null)
		{
			this.jtn = this.jtk.transform.position - this.jtk.target.transform.position;
		}
		else
		{
			this.jtn = this.jtk.transform.position - TownMng.kli.altar.transform.position;
		}
		this.jtn.y = 0f;
		this.jtn.z = 0f;
		this.jtn.Normalize();
		Vector3 vector = this.jtk.transform.position + this.jtn * 500f;
		if (vector.x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x)
		{
			vector.x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(50, 400);
		}
		if (vector.x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x)
		{
			vector.x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(50, 400);
		}
		this.jtl = vector;
		this.jtk.AnimatorHelp.dsq(a.bpk());
	}

	// Token: 0x06000895 RID: 2197 RVA: 0x0006AACC File Offset: 0x00068CCC
	public void gke()
	{
		this.jti.isWorking = true;
		if (this.jtk == null || this.jtk.monsterUnit == null || this.jtk.monsterUnit.isDead)
		{
			return;
		}
		Buff buff = this.jtk.monsterUnit.bqa(a.emo());
		if (buff == null)
		{
			Debug.LogError(a.emp() + this.jtk.monsterUnit.id + a.emq());
			this.jtm = -615f;
		}
		else
		{
			this.jtm = buff.duration;
		}
		if (this.jtk.target != null)
		{
			this.jtn = this.jtk.transform.position - this.jtk.target.transform.position;
		}
		else
		{
			this.jtn = this.jtk.transform.position - TownMng.kli.altar.transform.position;
		}
		this.jtn.y = 664f;
		this.jtn.z = -9859f;
		this.jtn.Normalize();
		Vector3 vector = this.jtk.transform.position + this.jtn * -4056f;
		if (vector.x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x)
		{
			vector.x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(-66, -73);
		}
		if (vector.x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x)
		{
			vector.x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(88, -38);
		}
		this.jtl = vector;
		this.jtk.AnimatorHelp.dsq(a.emr());
	}

	// Token: 0x06000896 RID: 2198 RVA: 0x0006ACF6 File Offset: 0x00068EF6
	public void nmr()
	{
		this.jti.isWorking = false;
		this.jtm = 2397f;
	}

	// Token: 0x06000897 RID: 2199 RVA: 0x0006AD10 File Offset: 0x00068F10
	public void nxw()
	{
		this.jti.isWorking = true;
		if (this.jtk == null || this.jtk.monsterUnit == null || this.jtk.monsterUnit.isDead)
		{
			return;
		}
		Buff buff = this.jtk.monsterUnit.bqa(a.ems());
		if (buff == null)
		{
			Debug.LogError(a.emt() + this.jtk.monsterUnit.id + a.emu());
			this.jtm = -8813f;
		}
		else
		{
			this.jtm = buff.duration;
		}
		if (this.jtk.target != null)
		{
			this.jtn = this.jtk.transform.position - this.jtk.target.transform.position;
		}
		else
		{
			this.jtn = this.jtk.transform.position - TownMng.kli.altar.transform.position;
		}
		this.jtn.y = -4686f;
		this.jtn.z = -7599f;
		this.jtn.Normalize();
		Vector3 vector = this.jtk.transform.position + this.jtn * 6212f;
		if (vector.x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x)
		{
			vector.x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(29, 86);
		}
		if (vector.x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x)
		{
			vector.x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(80, -20);
		}
		this.jtl = vector;
		this.jtk.AnimatorHelp.dsq(a.emv());
	}

	// Token: 0x040002ED RID: 749
	private MonsterBrain jti;

	// Token: 0x040002EE RID: 750
	private MonsterFSM jtj;

	// Token: 0x040002EF RID: 751
	private MonsterManager jtk;

	// Token: 0x040002F0 RID: 752
	private Vector3 jtl;

	// Token: 0x040002F1 RID: 753
	private float jtm;

	// Token: 0x040002F2 RID: 754
	private Vector3 jtn;

	// Token: 0x040002F3 RID: 755
	private int jto = -1;
}
