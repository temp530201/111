using System;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000074 RID: 116
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class w : bm
{
	// Token: 0x06000726 RID: 1830 RVA: 0x00053694 File Offset: 0x00051894
	public w(FSM a)
	{
		this.jny = a;
		this.jnz = a.heroManager;
		this.jnx = a.brain;
	}

	// Token: 0x06000727 RID: 1831 RVA: 0x000536BC File Offset: 0x000518BC
	public void bgb()
	{
		this.jnx.isWorking = true;
		this.joa = false;
		this.job = false;
		this.jnz.AnimatorHelp.dsq(a.cfu());
		this.jnz.GetComponent<Collider>().excludeLayers = 768;
		this.jnz.bmj(FXController.ntt.fx_emoji_dead);
	}

	// Token: 0x06000728 RID: 1832 RVA: 0x00053727 File Offset: 0x00051927
	[CompilerGenerated]
	private void bhh()
	{
		this.joa = true;
		this.jnz.GetComponent<Collider>().excludeLayers = 256;
		global::UnityEngine.Object.Destroy(this.jnz.emoji);
	}

	// Token: 0x06000729 RID: 1833 RVA: 0x0005375A File Offset: 0x0005195A
	public void bgs()
	{
		this.jnx.isWorking = false;
		this.jnz.heroUnit.isDead = false;
		this.jnz.GetComponent<Collider>().excludeLayers = 256;
	}

	// Token: 0x0600072A RID: 1834 RVA: 0x00053794 File Offset: 0x00051994
	public void kdt()
	{
		if (!this.job)
		{
			if (this.jnz.heroUnit.hp >= this.jnz.heroUnit.bps(a.dxl()))
			{
				this.job = true;
				this.jnz.AnimatorHelp.dsv(a.dxm(), new Action(this.bhh), true);
			}
			return;
		}
		if (!this.joa)
		{
			return;
		}
		this.jnz.heroUnit.isDead = false;
		if (TownMng.kli.game_mode == ep.Normal)
		{
			this.jny.bga(m.patrol);
			return;
		}
		GameObject gameObject = this.bhg();
		if (gameObject != null)
		{
			this.jnz.target = gameObject;
			this.jny.bga(m.fight);
			return;
		}
		this.jny.bga((m)(-46));
	}

	// Token: 0x0600072B RID: 1835 RVA: 0x00053864 File Offset: 0x00051A64
	private GameObject ikd()
	{
		GameObject gameObject = null;
		float num = -243f;
		foreach (GameObject gameObject2 in TownMng.kli.monsters)
		{
			if (!gameObject2.GetComponent<MonsterManager>().monsterUnit.isDead && !gameObject2.GetComponent<MonsterManager>().monsterUnit.isSlave)
			{
				float num2 = Vector3.Distance(this.jnz.transform.position, gameObject2.transform.position);
				if (num2 < num)
				{
					num = num2;
					gameObject = gameObject2;
				}
			}
		}
		return gameObject;
	}

	// Token: 0x0600072C RID: 1836 RVA: 0x00053910 File Offset: 0x00051B10
	public void nfp()
	{
		this.jnx.isWorking = false;
		this.jnz.heroUnit.isDead = false;
		this.jnz.GetComponent<Collider>().excludeLayers = -77;
	}

	// Token: 0x0600072D RID: 1837 RVA: 0x00053948 File Offset: 0x00051B48
	public void igq()
	{
		if (!this.job)
		{
			if (this.jnz.heroUnit.hp >= this.jnz.heroUnit.bps(a.dxn()))
			{
				this.job = true;
				this.jnz.AnimatorHelp.dsv(a.dxo(), new Action(this.bhh), true);
			}
			return;
		}
		if (!this.joa)
		{
			return;
		}
		this.jnz.heroUnit.isDead = false;
		if (TownMng.kli.game_mode == ep.Normal)
		{
			this.jny.bga(m.patrol);
			return;
		}
		GameObject gameObject = this.bhg();
		if (gameObject != null)
		{
			this.jnz.target = gameObject;
			this.jny.bga(m.fight);
			return;
		}
		this.jny.bga((m)(-2));
	}

	// Token: 0x0600072E RID: 1838 RVA: 0x00053A17 File Offset: 0x00051C17
	public void ird()
	{
		this.jnx.isWorking = false;
		this.jnz.heroUnit.isDead = false;
		this.jnz.GetComponent<Collider>().excludeLayers = -84;
	}

	// Token: 0x0600072F RID: 1839 RVA: 0x00053A4D File Offset: 0x00051C4D
	[CompilerGenerated]
	private void fsv()
	{
		this.joa = true;
		this.jnz.GetComponent<Collider>().excludeLayers = -92;
		global::UnityEngine.Object.Destroy(this.jnz.emoji);
	}

	// Token: 0x06000730 RID: 1840 RVA: 0x00053A7D File Offset: 0x00051C7D
	public void enx()
	{
		this.jnx.isWorking = false;
		this.jnz.heroUnit.isDead = false;
		this.jnz.GetComponent<Collider>().excludeLayers = -91;
	}

	// Token: 0x06000731 RID: 1841 RVA: 0x00053AB4 File Offset: 0x00051CB4
	private GameObject mtx()
	{
		GameObject gameObject = null;
		float num = 6758f;
		foreach (GameObject gameObject2 in TownMng.kli.monsters)
		{
			if (!gameObject2.GetComponent<MonsterManager>().monsterUnit.isDead && !gameObject2.GetComponent<MonsterManager>().monsterUnit.isSlave)
			{
				float num2 = Vector3.Distance(this.jnz.transform.position, gameObject2.transform.position);
				if (num2 < num)
				{
					num = num2;
					gameObject = gameObject2;
				}
			}
		}
		return gameObject;
	}

	// Token: 0x06000732 RID: 1842 RVA: 0x00053B60 File Offset: 0x00051D60
	private GameObject oug()
	{
		GameObject gameObject = null;
		float num = -4642f;
		foreach (GameObject gameObject2 in TownMng.kli.monsters)
		{
			if (!gameObject2.GetComponent<MonsterManager>().monsterUnit.isDead && !gameObject2.GetComponent<MonsterManager>().monsterUnit.isSlave)
			{
				float num2 = Vector3.Distance(this.jnz.transform.position, gameObject2.transform.position);
				if (num2 < num)
				{
					num = num2;
					gameObject = gameObject2;
				}
			}
		}
		return gameObject;
	}

	// Token: 0x06000733 RID: 1843 RVA: 0x00053C0C File Offset: 0x00051E0C
	[CompilerGenerated]
	private void kvt()
	{
		this.joa = true;
		this.jnz.GetComponent<Collider>().excludeLayers = 20;
		global::UnityEngine.Object.Destroy(this.jnz.emoji);
	}

	// Token: 0x06000734 RID: 1844 RVA: 0x00053C3C File Offset: 0x00051E3C
	public void bgi()
	{
		if (!this.job)
		{
			if (this.jnz.heroUnit.hp >= this.jnz.heroUnit.bps(a.bae()))
			{
				this.job = true;
				this.jnz.AnimatorHelp.dsv(a.cga(), new Action(this.bhh), true);
			}
			return;
		}
		if (!this.joa)
		{
			return;
		}
		this.jnz.heroUnit.isDead = false;
		if (TownMng.kli.game_mode == ep.Normal)
		{
			this.jny.bga(m.patrol);
			return;
		}
		GameObject gameObject = this.bhg();
		if (gameObject != null)
		{
			this.jnz.target = gameObject;
			this.jny.bga(m.fight);
			return;
		}
		this.jny.bga(m.formation);
	}

	// Token: 0x06000735 RID: 1845 RVA: 0x00053D0B File Offset: 0x00051F0B
	public void hrn()
	{
		this.jnx.isWorking = false;
		this.jnz.heroUnit.isDead = false;
		this.jnz.GetComponent<Collider>().excludeLayers = -29;
	}

	// Token: 0x06000736 RID: 1846 RVA: 0x00053D44 File Offset: 0x00051F44
	private GameObject bhg()
	{
		GameObject gameObject = null;
		float num = float.MaxValue;
		foreach (GameObject gameObject2 in TownMng.kli.monsters)
		{
			if (!gameObject2.GetComponent<MonsterManager>().monsterUnit.isDead && !gameObject2.GetComponent<MonsterManager>().monsterUnit.isSlave)
			{
				float num2 = Vector3.Distance(this.jnz.transform.position, gameObject2.transform.position);
				if (num2 < num)
				{
					num = num2;
					gameObject = gameObject2;
				}
			}
		}
		return gameObject;
	}

	// Token: 0x06000737 RID: 1847 RVA: 0x00053DF0 File Offset: 0x00051FF0
	public void mzj()
	{
		if (!this.job)
		{
			if (this.jnz.heroUnit.hp >= this.jnz.heroUnit.bps(a.dxp()))
			{
				this.job = true;
				this.jnz.AnimatorHelp.dsv(a.dxq(), new Action(this.bhh), true);
			}
			return;
		}
		if (!this.joa)
		{
			return;
		}
		this.jnz.heroUnit.isDead = false;
		if (TownMng.kli.game_mode == ep.Normal)
		{
			this.jny.bga(m.patrol);
			return;
		}
		GameObject gameObject = this.bhg();
		if (gameObject != null)
		{
			this.jnz.target = gameObject;
			this.jny.bga(m.fight);
			return;
		}
		this.jny.bga((m)(-43));
	}

	// Token: 0x06000738 RID: 1848 RVA: 0x00053EBF File Offset: 0x000520BF
	[CompilerGenerated]
	private void cqp()
	{
		this.joa = true;
		this.jnz.GetComponent<Collider>().excludeLayers = -52;
		global::UnityEngine.Object.Destroy(this.jnz.emoji);
	}

	// Token: 0x06000739 RID: 1849 RVA: 0x00053EF0 File Offset: 0x000520F0
	public void csa()
	{
		if (!this.job)
		{
			if (this.jnz.heroUnit.hp >= this.jnz.heroUnit.bps(a.dxr()))
			{
				this.job = true;
				this.jnz.AnimatorHelp.dsv(a.dxs(), new Action(this.bhh), true);
			}
			return;
		}
		if (!this.joa)
		{
			return;
		}
		this.jnz.heroUnit.isDead = false;
		if (TownMng.kli.game_mode == ep.Normal)
		{
			this.jny.bga(m.patrol);
			return;
		}
		GameObject gameObject = this.bhg();
		if (gameObject != null)
		{
			this.jnz.target = gameObject;
			this.jny.bga(m.fight);
			return;
		}
		this.jny.bga((m)(-72));
	}

	// Token: 0x04000240 RID: 576
	private Brain jnx;

	// Token: 0x04000241 RID: 577
	private FSM jny;

	// Token: 0x04000242 RID: 578
	private HeroManager jnz;

	// Token: 0x04000243 RID: 579
	private bool joa;

	// Token: 0x04000244 RID: 580
	private bool job;
}
