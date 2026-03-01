using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200007F RID: 127
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class bl : bm
{
	// Token: 0x060007C5 RID: 1989 RVA: 0x0005DAAD File Offset: 0x0005BCAD
	public bl(FSM a)
	{
		this.jre = a;
		this.jrf = a.heroManager;
		this.jrd = a.brain;
		this.jrg = this.jrf.GetComponent<BehaviorTree>();
	}

	// Token: 0x060007C6 RID: 1990 RVA: 0x0005DAEC File Offset: 0x0005BCEC
	public void bgb()
	{
		this.jrd.isWorking = true;
		Buff buff = this.jrf.heroUnit.bqa(a.go());
		if (buff != null)
		{
			this.jri = buff.duration;
		}
		else
		{
			Debug.LogWarning(a.bva() + this.jrf.heroUnit.heroName + a.bvb());
			this.jri = 3f;
		}
		if (this.jrf.target != null)
		{
			this.jrj = this.jrf.transform.position - this.jrf.target.transform.position;
			this.jrj.y = 0f;
			this.jrj.z = 0f;
			this.jrj.Normalize();
			Vector3 vector = this.jrf.transform.position + this.jrj * 500f;
			if (vector.x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x)
			{
				vector.x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(50, 400);
			}
			if (vector.x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x)
			{
				vector.x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(50, 400);
			}
			this.jrh = vector;
			this.jrf.AnimatorHelp.dsq(a.bvc());
		}
	}

	// Token: 0x060007C7 RID: 1991 RVA: 0x0005DCC0 File Offset: 0x0005BEC0
	public void bgs()
	{
		this.jrd.isWorking = false;
		this.jri = 0f;
		this.jrk = -1;
	}

	// Token: 0x060007C8 RID: 1992 RVA: 0x0005DCE0 File Offset: 0x0005BEE0
	public void eez()
	{
		if (this.jrf.heroUnit.isDead)
		{
			this.jre.bga(m.patrol);
			return;
		}
		this.jri -= Time.deltaTime;
		if (this.jri > 5563f)
		{
			if (this.jrh.x > this.jrf.transform.position.x)
			{
				this.jrk = 1;
				this.jrf.bmx(true);
			}
			else
			{
				this.jrk = -1;
				this.jrf.bmx(false);
			}
			if (this.jrf.knockbackVelocity.magnitude == -5843f)
			{
				this.jrf.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jrk * this.jrf.heroUnit.bps(a.eek()) * Time.fixedDeltaTime * -3937f, this.jrf.GetComponent<Rigidbody>().velocity.y, -2174f);
			}
			this.jrf.AnimatorHelp.dsq(a.eel());
			return;
		}
		if (this.jrf.target != null)
		{
			this.jre.bga(m.fight);
			return;
		}
		this.jre.bga(m.patrol);
	}

	// Token: 0x060007C9 RID: 1993 RVA: 0x0005DE28 File Offset: 0x0005C028
	public void igo()
	{
		this.jrd.isWorking = true;
		Buff buff = this.jrf.heroUnit.bqa(a.eem());
		if (buff != null)
		{
			this.jri = buff.duration;
		}
		else
		{
			Debug.LogWarning(a.een() + this.jrf.heroUnit.heroName + a.eeo());
			this.jri = 4034f;
		}
		if (this.jrf.target != null)
		{
			this.jrj = this.jrf.transform.position - this.jrf.target.transform.position;
			this.jrj.y = -9985f;
			this.jrj.z = -5012f;
			this.jrj.Normalize();
			Vector3 vector = this.jrf.transform.position + this.jrj * 8757f;
			if (vector.x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x)
			{
				vector.x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(-65, -37);
			}
			if (vector.x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x)
			{
				vector.x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(-38, 19);
			}
			this.jrh = vector;
			this.jrf.AnimatorHelp.dsq(a.eep());
		}
	}

	// Token: 0x060007CA RID: 1994 RVA: 0x0005DFF6 File Offset: 0x0005C1F6
	public void ezi()
	{
		this.jrd.isWorking = false;
		this.jri = -9299f;
		this.jrk = -1;
	}

	// Token: 0x060007CB RID: 1995 RVA: 0x0005E018 File Offset: 0x0005C218
	public void jti()
	{
		this.jrd.isWorking = true;
		Buff buff = this.jrf.heroUnit.bqa(a.eeq());
		if (buff != null)
		{
			this.jri = buff.duration;
		}
		else
		{
			Debug.LogWarning(a.eer() + this.jrf.heroUnit.heroName + a.ees());
			this.jri = -9183f;
		}
		if (this.jrf.target != null)
		{
			this.jrj = this.jrf.transform.position - this.jrf.target.transform.position;
			this.jrj.y = 3659f;
			this.jrj.z = -1230f;
			this.jrj.Normalize();
			Vector3 vector = this.jrf.transform.position + this.jrj * -278f;
			if (vector.x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x)
			{
				vector.x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(-64, -84);
			}
			if (vector.x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x)
			{
				vector.x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(-91, 48);
			}
			this.jrh = vector;
			this.jrf.AnimatorHelp.dsq(a.eet());
		}
	}

	// Token: 0x060007CC RID: 1996 RVA: 0x0005E1E8 File Offset: 0x0005C3E8
	public void fyr()
	{
		this.jrd.isWorking = true;
		Buff buff = this.jrf.heroUnit.bqa(a.eeu());
		if (buff != null)
		{
			this.jri = buff.duration;
		}
		else
		{
			Debug.LogWarning(a.eev() + this.jrf.heroUnit.heroName + a.eew());
			this.jri = -7762f;
		}
		if (this.jrf.target != null)
		{
			this.jrj = this.jrf.transform.position - this.jrf.target.transform.position;
			this.jrj.y = 9304f;
			this.jrj.z = -5879f;
			this.jrj.Normalize();
			Vector3 vector = this.jrf.transform.position + this.jrj * -2732f;
			if (vector.x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x)
			{
				vector.x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(41, 37);
			}
			if (vector.x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x)
			{
				vector.x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(70, 56);
			}
			this.jrh = vector;
			this.jrf.AnimatorHelp.dsq(a.eex());
		}
	}

	// Token: 0x060007CD RID: 1997 RVA: 0x0005E3B8 File Offset: 0x0005C5B8
	public void dlu()
	{
		if (this.jrf.heroUnit.isDead)
		{
			this.jre.bga(m.patrol);
			return;
		}
		this.jri -= Time.deltaTime;
		if (this.jri > 8287f)
		{
			if (this.jrh.x > this.jrf.transform.position.x)
			{
				this.jrk = 1;
				this.jrf.bmx(true);
			}
			else
			{
				this.jrk = -1;
				this.jrf.bmx(false);
			}
			if (this.jrf.knockbackVelocity.magnitude == -4795f)
			{
				this.jrf.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jrk * this.jrf.heroUnit.bps(a.eey()) * Time.fixedDeltaTime * 1888f, this.jrf.GetComponent<Rigidbody>().velocity.y, 3555f);
			}
			this.jrf.AnimatorHelp.dsq(a.eez());
			return;
		}
		if (this.jrf.target != null)
		{
			this.jre.bga(m.fight);
			return;
		}
		this.jre.bga(m.patrol);
	}

	// Token: 0x060007CE RID: 1998 RVA: 0x0005E4FE File Offset: 0x0005C6FE
	public void kqm()
	{
		this.jrd.isWorking = false;
		this.jri = 1078f;
		this.jrk = -1;
	}

	// Token: 0x060007CF RID: 1999 RVA: 0x0005E520 File Offset: 0x0005C720
	public void bgi()
	{
		if (this.jrf.heroUnit.isDead)
		{
			this.jre.bga(m.patrol);
			return;
		}
		this.jri -= Time.deltaTime;
		if (this.jri > 0f)
		{
			if (this.jrh.x > this.jrf.transform.position.x)
			{
				this.jrk = 1;
				this.jrf.bmx(true);
			}
			else
			{
				this.jrk = -1;
				this.jrf.bmx(false);
			}
			if (this.jrf.knockbackVelocity.magnitude == 0f)
			{
				this.jrf.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jrk * this.jrf.heroUnit.bps(a.le()) * Time.fixedDeltaTime * 450f, this.jrf.GetComponent<Rigidbody>().velocity.y, 0f);
			}
			this.jrf.AnimatorHelp.dsq(a.bvc());
			return;
		}
		if (this.jrf.target != null)
		{
			this.jre.bga(m.fight);
			return;
		}
		this.jre.bga(m.patrol);
	}

	// Token: 0x060007D0 RID: 2000 RVA: 0x0005E668 File Offset: 0x0005C868
	public void lvk()
	{
		this.jrd.isWorking = true;
		Buff buff = this.jrf.heroUnit.bqa(a.efa());
		if (buff != null)
		{
			this.jri = buff.duration;
		}
		else
		{
			Debug.LogWarning(a.efb() + this.jrf.heroUnit.heroName + a.efc());
			this.jri = -9411f;
		}
		if (this.jrf.target != null)
		{
			this.jrj = this.jrf.transform.position - this.jrf.target.transform.position;
			this.jrj.y = 2654f;
			this.jrj.z = -3916f;
			this.jrj.Normalize();
			Vector3 vector = this.jrf.transform.position + this.jrj * -6280f;
			if (vector.x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x)
			{
				vector.x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x + (float)global::UnityEngine.Random.Range(91, -36);
			}
			if (vector.x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x)
			{
				vector.x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x - (float)global::UnityEngine.Random.Range(-64, -56);
			}
			this.jrh = vector;
			this.jrf.AnimatorHelp.dsq(a.efd());
		}
	}

	// Token: 0x060007D1 RID: 2001 RVA: 0x0005E838 File Offset: 0x0005CA38
	public void rp()
	{
		if (this.jrf.heroUnit.isDead)
		{
			this.jre.bga(m.patrol);
			return;
		}
		this.jri -= Time.deltaTime;
		if (this.jri > -6828f)
		{
			if (this.jrh.x > this.jrf.transform.position.x)
			{
				this.jrk = 1;
				this.jrf.bmx(true);
			}
			else
			{
				this.jrk = -1;
				this.jrf.bmx(false);
			}
			if (this.jrf.knockbackVelocity.magnitude == 2748f)
			{
				this.jrf.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jrk * this.jrf.heroUnit.bps(a.efe()) * Time.fixedDeltaTime * 949f, this.jrf.GetComponent<Rigidbody>().velocity.y, -540f);
			}
			this.jrf.AnimatorHelp.dsq(a.eff());
			return;
		}
		if (this.jrf.target != null)
		{
			this.jre.bga(m.fight);
			return;
		}
		this.jre.bga(m.patrol);
	}

	// Token: 0x060007D2 RID: 2002 RVA: 0x0005E97E File Offset: 0x0005CB7E
	public void crl()
	{
		this.jrd.isWorking = false;
		this.jri = 6236f;
		this.jrk = -1;
	}

	// Token: 0x060007D3 RID: 2003 RVA: 0x0005E99E File Offset: 0x0005CB9E
	public void cvr()
	{
		this.jrd.isWorking = false;
		this.jri = -9997f;
		this.jrk = -1;
	}

	// Token: 0x060007D4 RID: 2004 RVA: 0x0005E9C0 File Offset: 0x0005CBC0
	public void bvf()
	{
		if (this.jrf.heroUnit.isDead)
		{
			this.jre.bga(m.patrol);
			return;
		}
		this.jri -= Time.deltaTime;
		if (this.jri > 8642f)
		{
			if (this.jrh.x > this.jrf.transform.position.x)
			{
				this.jrk = 1;
				this.jrf.bmx(true);
			}
			else
			{
				this.jrk = -1;
				this.jrf.bmx(false);
			}
			if (this.jrf.knockbackVelocity.magnitude == -55f)
			{
				this.jrf.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jrk * this.jrf.heroUnit.bps(a.efg()) * Time.fixedDeltaTime * 516f, this.jrf.GetComponent<Rigidbody>().velocity.y, -232f);
			}
			this.jrf.AnimatorHelp.dsq(a.efh());
			return;
		}
		if (this.jrf.target != null)
		{
			this.jre.bga(m.fight);
			return;
		}
		this.jre.bga(m.patrol);
	}

	// Token: 0x04000297 RID: 663
	private Brain jrd;

	// Token: 0x04000298 RID: 664
	private FSM jre;

	// Token: 0x04000299 RID: 665
	private HeroManager jrf;

	// Token: 0x0400029A RID: 666
	private BehaviorTree jrg;

	// Token: 0x0400029B RID: 667
	private Vector3 jrh;

	// Token: 0x0400029C RID: 668
	private float jri;

	// Token: 0x0400029D RID: 669
	private Vector3 jrj;

	// Token: 0x0400029E RID: 670
	private int jrk = -1;
}
