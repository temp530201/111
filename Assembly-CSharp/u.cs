using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000073 RID: 115
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class u : bm
{
	// Token: 0x06000717 RID: 1815 RVA: 0x000527B9 File Offset: 0x000509B9
	public u(FSM a)
	{
		this.jnt = a;
		this.jnu = a.heroManager;
		this.jns = a.brain;
	}

	// Token: 0x06000718 RID: 1816 RVA: 0x000527E0 File Offset: 0x000509E0
	public void gjt()
	{
		this.jns.isWorking = false;
	}

	// Token: 0x06000719 RID: 1817 RVA: 0x000527F0 File Offset: 0x000509F0
	public void bgi()
	{
		if (this.jnv == null)
		{
			Debug.LogError(a.coq() + this.jnu.gameObject.name + a.cor());
			this.jnt.bga(m.patrol);
			return;
		}
		if (this.jnu.nqi == null)
		{
			Debug.LogWarning(a.coq() + this.jnu.gameObject.name + a.cos());
			this.jnt.bga(m.patrol);
			return;
		}
		if (this.jnu.heroUnit.isInHouse)
		{
			return;
		}
		if (this.jnu.heroUnit.isInBar)
		{
			if (this.jnu.heroUnit.isInHouse)
			{
				this.jnu.bmq(false, false);
			}
			return;
		}
		Vector3 vector = new Vector3(this.jnv.transform.position.x, this.jnv.transform.position.y, this.jnu.transform.position.z);
		if (Vector3.Distance(this.jnu.transform.position, vector) < this.jnu.heroUnit.interactRange)
		{
			this.jnu.bmn();
			return;
		}
		if (this.jnv.transform.position.x > this.jnu.transform.position.x)
		{
			this.jnu.bmx(true);
		}
		else
		{
			this.jnu.bmx(false);
		}
		if (Vector3.Distance(this.jnu.transform.position, vector) >= this.jnu.heroUnit.interactRange)
		{
			this.jnu.transform.position = Vector3.MoveTowards(this.jnu.transform.position, new Vector3(vector.x, this.jnu.transform.position.y, this.jnu.transform.position.z), this.jnw * 5.5f * (1f + TownMng.kli.dbr(a.cot())) * Time.deltaTime);
			this.jnu.AnimatorHelp.dsq(a.bvc());
			if (this.jnu.emoji == null)
			{
				this.jnu.bmj(FXController.ntt.fx_emoji_sleepy);
			}
		}
	}

	// Token: 0x0600071A RID: 1818 RVA: 0x000527E0 File Offset: 0x000509E0
	public void ksv()
	{
		this.jns.isWorking = false;
	}

	// Token: 0x0600071B RID: 1819 RVA: 0x00052A70 File Offset: 0x00050C70
	public void kwj()
	{
		this.jnu.GetComponent<Collider>().excludeLayers = 95;
		this.jns.isWorking = true;
		if (this.jnu.nqi == null)
		{
			this.jnt.bga((m)(-40));
			return;
		}
		this.jnv = this.jnu.nqi.gameObject;
		this.jnw = this.jnu.heroUnit.bps(a.dwk()) * -7609f;
	}

	// Token: 0x0600071C RID: 1820 RVA: 0x00052AF8 File Offset: 0x00050CF8
	public void iiz()
	{
		this.jnu.GetComponent<Collider>().excludeLayers = 16;
		this.jns.isWorking = true;
		if (this.jnu.nqi == null)
		{
			this.jnt.bga((m)(-99));
			return;
		}
		this.jnv = this.jnu.nqi.gameObject;
		this.jnw = this.jnu.heroUnit.bps(a.dwl()) * 3708f;
	}

	// Token: 0x0600071D RID: 1821 RVA: 0x00052B80 File Offset: 0x00050D80
	public void mf()
	{
		this.jnu.GetComponent<Collider>().excludeLayers = -52;
		this.jns.isWorking = true;
		if (this.jnu.nqi == null)
		{
			this.jnt.bga((m)(-98));
			return;
		}
		this.jnv = this.jnu.nqi.gameObject;
		this.jnw = this.jnu.heroUnit.bps(a.dwm()) * 5042f;
	}

	// Token: 0x0600071E RID: 1822 RVA: 0x00052C08 File Offset: 0x00050E08
	public void jzn()
	{
		if (this.jnv == null)
		{
			Debug.LogError(a.dwn() + this.jnu.gameObject.name + a.dwo());
			this.jnt.bga(m.patrol);
			return;
		}
		if (this.jnu.nqi == null)
		{
			Debug.LogWarning(a.dwp() + this.jnu.gameObject.name + a.dwq());
			this.jnt.bga(m.patrol);
			return;
		}
		if (this.jnu.heroUnit.isInHouse)
		{
			return;
		}
		if (this.jnu.heroUnit.isInBar)
		{
			if (this.jnu.heroUnit.isInHouse)
			{
				this.jnu.bmq(false, false);
			}
			return;
		}
		Vector3 vector = new Vector3(this.jnv.transform.position.x, this.jnv.transform.position.y, this.jnu.transform.position.z);
		if (Vector3.Distance(this.jnu.transform.position, vector) < this.jnu.heroUnit.interactRange)
		{
			this.jnu.bmn();
			return;
		}
		if (this.jnv.transform.position.x > this.jnu.transform.position.x)
		{
			this.jnu.bmx(true);
		}
		else
		{
			this.jnu.bmx(false);
		}
		if (Vector3.Distance(this.jnu.transform.position, vector) >= this.jnu.heroUnit.interactRange)
		{
			this.jnu.transform.position = Vector3.MoveTowards(this.jnu.transform.position, new Vector3(vector.x, this.jnu.transform.position.y, this.jnu.transform.position.z), this.jnw * 643f * (4855f + TownMng.kli.dbr(a.dwr())) * Time.deltaTime);
			this.jnu.AnimatorHelp.dsq(a.dws());
			if (this.jnu.emoji == null)
			{
				this.jnu.bmj(FXController.ntt.fx_emoji_sleepy);
			}
		}
	}

	// Token: 0x0600071F RID: 1823 RVA: 0x000527E0 File Offset: 0x000509E0
	public void jyo()
	{
		this.jns.isWorking = false;
	}

	// Token: 0x06000720 RID: 1824 RVA: 0x00052E88 File Offset: 0x00051088
	public void bgb()
	{
		this.jnu.GetComponent<Collider>().excludeLayers = 768;
		this.jns.isWorking = true;
		if (this.jnu.nqi == null)
		{
			this.jnt.bga(m.WaitToRegister);
			return;
		}
		this.jnv = this.jnu.nqi.gameObject;
		this.jnw = this.jnu.heroUnit.bps(a.le()) * 0.8f;
	}

	// Token: 0x06000721 RID: 1825 RVA: 0x00052F14 File Offset: 0x00051114
	public void cnd()
	{
		if (this.jnv == null)
		{
			Debug.LogError(a.dwt() + this.jnu.gameObject.name + a.dwu());
			this.jnt.bga(m.patrol);
			return;
		}
		if (this.jnu.nqi == null)
		{
			Debug.LogWarning(a.dwv() + this.jnu.gameObject.name + a.dww());
			this.jnt.bga(m.patrol);
			return;
		}
		if (this.jnu.heroUnit.isInHouse)
		{
			return;
		}
		if (this.jnu.heroUnit.isInBar)
		{
			if (this.jnu.heroUnit.isInHouse)
			{
				this.jnu.bmq(false, false);
			}
			return;
		}
		Vector3 vector = new Vector3(this.jnv.transform.position.x, this.jnv.transform.position.y, this.jnu.transform.position.z);
		if (Vector3.Distance(this.jnu.transform.position, vector) < this.jnu.heroUnit.interactRange)
		{
			this.jnu.bmn();
			return;
		}
		if (this.jnv.transform.position.x > this.jnu.transform.position.x)
		{
			this.jnu.bmx(true);
		}
		else
		{
			this.jnu.bmx(false);
		}
		if (Vector3.Distance(this.jnu.transform.position, vector) >= this.jnu.heroUnit.interactRange)
		{
			this.jnu.transform.position = Vector3.MoveTowards(this.jnu.transform.position, new Vector3(vector.x, this.jnu.transform.position.y, this.jnu.transform.position.z), this.jnw * 7297f * (-248f + TownMng.kli.dbr(a.dwx())) * Time.deltaTime);
			this.jnu.AnimatorHelp.dsq(a.dwy());
			if (this.jnu.emoji == null)
			{
				this.jnu.bmj(FXController.ntt.fx_emoji_sleepy);
			}
		}
	}

	// Token: 0x06000722 RID: 1826 RVA: 0x000527E0 File Offset: 0x000509E0
	public void bgs()
	{
		this.jns.isWorking = false;
	}

	// Token: 0x06000723 RID: 1827 RVA: 0x00053194 File Offset: 0x00051394
	public void lkt()
	{
		if (this.jnv == null)
		{
			Debug.LogError(a.dwz() + this.jnu.gameObject.name + a.dxa());
			this.jnt.bga(m.patrol);
			return;
		}
		if (this.jnu.nqi == null)
		{
			Debug.LogWarning(a.dxb() + this.jnu.gameObject.name + a.dxc());
			this.jnt.bga(m.patrol);
			return;
		}
		if (this.jnu.heroUnit.isInHouse)
		{
			return;
		}
		if (this.jnu.heroUnit.isInBar)
		{
			if (this.jnu.heroUnit.isInHouse)
			{
				this.jnu.bmq(false, false);
			}
			return;
		}
		Vector3 vector = new Vector3(this.jnv.transform.position.x, this.jnv.transform.position.y, this.jnu.transform.position.z);
		if (Vector3.Distance(this.jnu.transform.position, vector) < this.jnu.heroUnit.interactRange)
		{
			this.jnu.bmn();
			return;
		}
		if (this.jnv.transform.position.x > this.jnu.transform.position.x)
		{
			this.jnu.bmx(true);
		}
		else
		{
			this.jnu.bmx(false);
		}
		if (Vector3.Distance(this.jnu.transform.position, vector) >= this.jnu.heroUnit.interactRange)
		{
			this.jnu.transform.position = Vector3.MoveTowards(this.jnu.transform.position, new Vector3(vector.x, this.jnu.transform.position.y, this.jnu.transform.position.z), this.jnw * 2056f * (6440f + TownMng.kli.dbr(a.dxd())) * Time.deltaTime);
			this.jnu.AnimatorHelp.dsq(a.dxe());
			if (this.jnu.emoji == null)
			{
				this.jnu.bmj(FXController.ntt.fx_emoji_sleepy);
			}
		}
	}

	// Token: 0x06000724 RID: 1828 RVA: 0x000527E0 File Offset: 0x000509E0
	public void kgc()
	{
		this.jns.isWorking = false;
	}

	// Token: 0x06000725 RID: 1829 RVA: 0x00053414 File Offset: 0x00051614
	public void hyh()
	{
		if (this.jnv == null)
		{
			Debug.LogError(a.dxf() + this.jnu.gameObject.name + a.dxg());
			this.jnt.bga(m.patrol);
			return;
		}
		if (this.jnu.nqi == null)
		{
			Debug.LogWarning(a.dxh() + this.jnu.gameObject.name + a.dxi());
			this.jnt.bga(m.patrol);
			return;
		}
		if (this.jnu.heroUnit.isInHouse)
		{
			return;
		}
		if (this.jnu.heroUnit.isInBar)
		{
			if (this.jnu.heroUnit.isInHouse)
			{
				this.jnu.bmq(false, false);
			}
			return;
		}
		Vector3 vector = new Vector3(this.jnv.transform.position.x, this.jnv.transform.position.y, this.jnu.transform.position.z);
		if (Vector3.Distance(this.jnu.transform.position, vector) < this.jnu.heroUnit.interactRange)
		{
			this.jnu.bmn();
			return;
		}
		if (this.jnv.transform.position.x > this.jnu.transform.position.x)
		{
			this.jnu.bmx(true);
		}
		else
		{
			this.jnu.bmx(false);
		}
		if (Vector3.Distance(this.jnu.transform.position, vector) >= this.jnu.heroUnit.interactRange)
		{
			this.jnu.transform.position = Vector3.MoveTowards(this.jnu.transform.position, new Vector3(vector.x, this.jnu.transform.position.y, this.jnu.transform.position.z), this.jnw * 3273f * (-4639f + TownMng.kli.dbr(a.dxj())) * Time.deltaTime);
			this.jnu.AnimatorHelp.dsq(a.dxk());
			if (this.jnu.emoji == null)
			{
				this.jnu.bmj(FXController.ntt.fx_emoji_sleepy);
			}
		}
	}

	// Token: 0x0400023B RID: 571
	private Brain jns;

	// Token: 0x0400023C RID: 572
	private FSM jnt;

	// Token: 0x0400023D RID: 573
	private HeroManager jnu;

	// Token: 0x0400023E RID: 574
	private GameObject jnv;

	// Token: 0x0400023F RID: 575
	private float jnw;
}
