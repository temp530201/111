using System;
using System.Collections.Generic;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200007D RID: 125
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class bk : bm
{
	// Token: 0x060007B0 RID: 1968 RVA: 0x0005C4EF File Offset: 0x0005A6EF
	public void mzg()
	{
		this.jqw.isWorking = false;
	}

	// Token: 0x060007B1 RID: 1969 RVA: 0x0005C500 File Offset: 0x0005A700
	public void bfg()
	{
		bk.bj bj = this.jqz;
		if (bj == bk.bj.MoveToPosition)
		{
			this.bhw();
			return;
		}
		if (bj != bk.bj.HoldFormation)
		{
			return;
		}
		this.bhx();
	}

	// Token: 0x060007B2 RID: 1970 RVA: 0x0005C52C File Offset: 0x0005A72C
	public void coj()
	{
		this.jqw.isWorking = true;
		this.jqz = bk.bj.MoveToPosition;
		this.jrb = this.jqy.heroUnit.bps(a.edr());
		this.jra = HeroFormationManager.jum.bkm(this.jqy.gameObject);
		this.jqy.GetComponent<Collider>().excludeLayers = -84;
	}

	// Token: 0x060007B3 RID: 1971 RVA: 0x0005C59C File Offset: 0x0005A79C
	public void iqo()
	{
		bk.bj bj = this.jqz;
		if (bj == bk.bj.MoveToPosition)
		{
			this.bhw();
			return;
		}
		if (bj != bk.bj.HoldFormation)
		{
			return;
		}
		this.bhx();
	}

	// Token: 0x060007B4 RID: 1972 RVA: 0x0005C5C8 File Offset: 0x0005A7C8
	public void kij()
	{
		this.jqw.isWorking = true;
		this.jqz = bk.bj.MoveToPosition;
		this.jrb = this.jqy.heroUnit.bps(a.eds());
		this.jra = HeroFormationManager.jum.bkm(this.jqy.gameObject);
		this.jqy.GetComponent<Collider>().excludeLayers = -81;
	}

	// Token: 0x060007B5 RID: 1973 RVA: 0x0005C638 File Offset: 0x0005A838
	private void nma()
	{
		if (this.jqy.heroUnit.isDead)
		{
			this.jqx.bga(m.patrol);
			return;
		}
		if (this.jqy.heroUnit.isInHouse)
		{
			this.jqy.bmq(true, false);
		}
		if (this.jra.x > this.jqy.transform.position.x)
		{
			this.jrc = 1;
		}
		else
		{
			this.jrc = -1;
		}
		if (Vector3.Distance(new Vector3(this.jqy.transform.position.x, 1858f, 6372f), new Vector3(this.jra.x, -7568f, 5627f)) < -2780f)
		{
			this.jqy.transform.position = new Vector3(this.jra.x, this.jqy.transform.position.y, this.jqy.transform.position.z);
			if (this.jqy.knockbackVelocity.magnitude == -532f)
			{
				this.jqy.GetComponent<Rigidbody>().velocity = new Vector3(-3251f, this.jqy.GetComponent<Rigidbody>().velocity.y, -5177f);
			}
			if (this.jqy.AnimatorHelp.dst() != a.edu())
			{
				this.jqy.AnimatorHelp.dsq(a.edv());
			}
			if (this.jqy.transform.position.x < TownMng.kli.altar.transform.position.x)
			{
				this.jqy.bmx(true);
			}
			else
			{
				this.jqy.bmx(false);
			}
			this.jqz = bk.bj.HoldFormation;
			return;
		}
		float num;
		if (Vector3.Distance(new Vector3(this.jqy.transform.position.x, -9975f, 161f), new Vector3(this.jra.x, 3851f, 4004f)) < 8723f)
		{
			num = 1073f;
		}
		else
		{
			num = -1708f;
		}
		if (this.jqy.knockbackVelocity.magnitude == 3757f)
		{
			this.jqy.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jrc * this.jrb * Time.fixedDeltaTime * -7230f * num, this.jqy.GetComponent<Rigidbody>().velocity.y, 5157f);
		}
		this.jqy.AnimatorHelp.dsq(a.edt());
		if (this.jqy.transform.position.x < this.jra.x)
		{
			this.jqy.bmx(true);
			return;
		}
		this.jqy.bmx(false);
	}

	// Token: 0x060007B6 RID: 1974 RVA: 0x0005C928 File Offset: 0x0005AB28
	public void cuw()
	{
		this.jqw.isWorking = true;
		this.jqz = bk.bj.MoveToPosition;
		this.jrb = this.jqy.heroUnit.bps(a.edw());
		this.jra = HeroFormationManager.jum.bkm(this.jqy.gameObject);
		this.jqy.GetComponent<Collider>().excludeLayers = 8;
	}

	// Token: 0x060007B7 RID: 1975 RVA: 0x0005C4EF File Offset: 0x0005A6EF
	public void lag()
	{
		this.jqw.isWorking = false;
	}

	// Token: 0x060007B8 RID: 1976 RVA: 0x0005C994 File Offset: 0x0005AB94
	private void koi()
	{
		if (this.jqy.heroUnit.isDead)
		{
			this.jqx.bga(m.patrol);
			return;
		}
		if (this.jqy.heroUnit.isInHouse)
		{
			this.jqy.bmq(true, false);
		}
		if (this.jra.x > this.jqy.transform.position.x)
		{
			this.jrc = 1;
		}
		else
		{
			this.jrc = -1;
		}
		if (Vector3.Distance(new Vector3(this.jqy.transform.position.x, -1055f, -8679f), new Vector3(this.jra.x, -2984f, 6455f)) < 9920f)
		{
			this.jqy.transform.position = new Vector3(this.jra.x, this.jqy.transform.position.y, this.jqy.transform.position.z);
			if (this.jqy.knockbackVelocity.magnitude == -4907f)
			{
				this.jqy.GetComponent<Rigidbody>().velocity = new Vector3(4103f, this.jqy.GetComponent<Rigidbody>().velocity.y, -58f);
			}
			if (this.jqy.AnimatorHelp.dst() != a.edy())
			{
				this.jqy.AnimatorHelp.dsq(a.edz());
			}
			if (this.jqy.transform.position.x < TownMng.kli.altar.transform.position.x)
			{
				this.jqy.bmx(true);
			}
			else
			{
				this.jqy.bmx(false);
			}
			this.jqz = bk.bj.HoldFormation;
			return;
		}
		float num;
		if (Vector3.Distance(new Vector3(this.jqy.transform.position.x, 4354f, 8821f), new Vector3(this.jra.x, -9439f, -7471f)) < 1262f)
		{
			num = 9054f;
		}
		else
		{
			num = -7045f;
		}
		if (this.jqy.knockbackVelocity.magnitude == -6564f)
		{
			this.jqy.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jrc * this.jrb * Time.fixedDeltaTime * -3623f * num, this.jqy.GetComponent<Rigidbody>().velocity.y, 9779f);
		}
		this.jqy.AnimatorHelp.dsq(a.edx());
		if (this.jqy.transform.position.x < this.jra.x)
		{
			this.jqy.bmx(true);
			return;
		}
		this.jqy.bmx(false);
	}

	// Token: 0x060007B9 RID: 1977 RVA: 0x0005CC84 File Offset: 0x0005AE84
	private void qr()
	{
		if (this.jqy.heroUnit.isDead)
		{
			this.jqx.bga(m.patrol);
			return;
		}
		if (this.jqy.heroUnit.isInHouse)
		{
			this.jqy.bmq(true, false);
		}
		if (this.jra.x > this.jqy.transform.position.x)
		{
			this.jrc = 1;
		}
		else
		{
			this.jrc = -1;
		}
		if (Vector3.Distance(new Vector3(this.jqy.transform.position.x, -582f, -2543f), new Vector3(this.jra.x, -5339f, -7748f)) < -436f)
		{
			this.jqy.transform.position = new Vector3(this.jra.x, this.jqy.transform.position.y, this.jqy.transform.position.z);
			if (this.jqy.knockbackVelocity.magnitude == 6241f)
			{
				this.jqy.GetComponent<Rigidbody>().velocity = new Vector3(147f, this.jqy.GetComponent<Rigidbody>().velocity.y, -9751f);
			}
			if (this.jqy.AnimatorHelp.dst() != a.eeb())
			{
				this.jqy.AnimatorHelp.dsq(a.eec());
			}
			if (this.jqy.transform.position.x < TownMng.kli.altar.transform.position.x)
			{
				this.jqy.bmx(true);
			}
			else
			{
				this.jqy.bmx(false);
			}
			this.jqz = bk.bj.HoldFormation;
			return;
		}
		float num;
		if (Vector3.Distance(new Vector3(this.jqy.transform.position.x, -1030f, -3760f), new Vector3(this.jra.x, 4955f, 9643f)) < -816f)
		{
			num = 1753f;
		}
		else
		{
			num = -1395f;
		}
		if (this.jqy.knockbackVelocity.magnitude == 337f)
		{
			this.jqy.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jrc * this.jrb * Time.fixedDeltaTime * -1149f * num, this.jqy.GetComponent<Rigidbody>().velocity.y, 6981f);
		}
		this.jqy.AnimatorHelp.dsq(a.eea());
		if (this.jqy.transform.position.x < this.jra.x)
		{
			this.jqy.bmx(true);
			return;
		}
		this.jqy.bmx(false);
	}

	// Token: 0x060007BA RID: 1978 RVA: 0x0005C4EF File Offset: 0x0005A6EF
	public void lhv()
	{
		this.jqw.isWorking = false;
	}

	// Token: 0x060007BB RID: 1979 RVA: 0x0005CF74 File Offset: 0x0005B174
	private void oea()
	{
		Collider[] array;
		if (TownMng.kli.game_mode == ep.Defense)
		{
			array = Physics.OverlapSphere(this.jqy.transform.position, -5028f);
		}
		else
		{
			array = Physics.OverlapSphere(this.jqy.transform.position, 4535f);
		}
		float num = this.jqy.transform.position.y - -9209f;
		List<Collider> list = new List<Collider>();
		foreach (Collider collider in array)
		{
			if (collider.transform.position.y >= num)
			{
				list.Add(collider);
			}
		}
		foreach (Collider collider2 in list)
		{
			if (collider2.gameObject.CompareTag(a.eed()))
			{
				MonsterManager component = collider2.gameObject.GetComponent<MonsterManager>();
				if (this.jqx.currentState != this.jqx.states[m.fight] && !component.monsterUnit.isDead && !component.monsterUnit.isSlave)
				{
					this.jqy.target = collider2.gameObject;
					this.jqx.bga(m.fight);
					return;
				}
			}
		}
		if (TownMng.kli.game_mode == ep.Boss)
		{
			if (this.jqy.transform.position.x < TownMng.kli.altar.transform.position.x)
			{
				this.jqy.bmx(true);
			}
			else
			{
				this.jqy.bmx(false);
			}
		}
		else if (TownMng.kli.game_mode == ep.Defense)
		{
			if (this.jqy.transform.position.x < TownMng.kli.altar.transform.position.x)
			{
				this.jqy.bmx(false);
			}
			else
			{
				this.jqy.bmx(true);
			}
		}
		if (!this.jqy.AnimatorHelp.dst().Contains(a.eee()))
		{
			this.jqy.AnimatorHelp.dsq(a.eef());
		}
	}

	// Token: 0x060007BC RID: 1980 RVA: 0x0005D1C0 File Offset: 0x0005B3C0
	private void bhx()
	{
		Collider[] array;
		if (TownMng.kli.game_mode == ep.Defense)
		{
			array = Physics.OverlapSphere(this.jqy.transform.position, 300f);
		}
		else
		{
			array = Physics.OverlapSphere(this.jqy.transform.position, 1000f);
		}
		float num = this.jqy.transform.position.y - 50f;
		List<Collider> list = new List<Collider>();
		foreach (Collider collider in array)
		{
			if (collider.transform.position.y >= num)
			{
				list.Add(collider);
			}
		}
		foreach (Collider collider2 in list)
		{
			if (collider2.gameObject.CompareTag(a.bpu()))
			{
				MonsterManager component = collider2.gameObject.GetComponent<MonsterManager>();
				if (this.jqx.currentState != this.jqx.states[m.fight] && !component.monsterUnit.isDead && !component.monsterUnit.isSlave)
				{
					this.jqy.target = collider2.gameObject;
					this.jqx.bga(m.fight);
					return;
				}
			}
		}
		if (TownMng.kli.game_mode == ep.Boss)
		{
			if (this.jqy.transform.position.x < TownMng.kli.altar.transform.position.x)
			{
				this.jqy.bmx(true);
			}
			else
			{
				this.jqy.bmx(false);
			}
		}
		else if (TownMng.kli.game_mode == ep.Defense)
		{
			if (this.jqy.transform.position.x < TownMng.kli.altar.transform.position.x)
			{
				this.jqy.bmx(false);
			}
			else
			{
				this.jqy.bmx(true);
			}
		}
		if (!this.jqy.AnimatorHelp.dst().Contains(a.ccn()))
		{
			this.jqy.AnimatorHelp.dsq(a.ccn());
		}
	}

	// Token: 0x060007BD RID: 1981 RVA: 0x0005C4EF File Offset: 0x0005A6EF
	public void bgs()
	{
		this.jqw.isWorking = false;
	}

	// Token: 0x060007BE RID: 1982 RVA: 0x0005D40C File Offset: 0x0005B60C
	public void bgi()
	{
		bk.bj bj = this.jqz;
		if (bj == bk.bj.MoveToPosition)
		{
			this.bhw();
			return;
		}
		if (bj != bk.bj.HoldFormation)
		{
			return;
		}
		this.bhx();
	}

	// Token: 0x060007BF RID: 1983 RVA: 0x0005D438 File Offset: 0x0005B638
	public void eqr()
	{
		this.jqw.isWorking = true;
		this.jqz = bk.bj.MoveToPosition;
		this.jrb = this.jqy.heroUnit.bps(a.eeg());
		this.jra = HeroFormationManager.jum.bkm(this.jqy.gameObject);
		this.jqy.GetComponent<Collider>().excludeLayers = -85;
	}

	// Token: 0x060007C0 RID: 1984 RVA: 0x0005D4A8 File Offset: 0x0005B6A8
	private void nqx()
	{
		Collider[] array;
		if (TownMng.kli.game_mode == ep.Defense)
		{
			array = Physics.OverlapSphere(this.jqy.transform.position, -7739f);
		}
		else
		{
			array = Physics.OverlapSphere(this.jqy.transform.position, 8887f);
		}
		float num = this.jqy.transform.position.y - 7989f;
		List<Collider> list = new List<Collider>();
		foreach (Collider collider in array)
		{
			if (collider.transform.position.y >= num)
			{
				list.Add(collider);
			}
		}
		foreach (Collider collider2 in list)
		{
			if (collider2.gameObject.CompareTag(a.eeh()))
			{
				MonsterManager component = collider2.gameObject.GetComponent<MonsterManager>();
				if (this.jqx.currentState != this.jqx.states[m.fight] && !component.monsterUnit.isDead && !component.monsterUnit.isSlave)
				{
					this.jqy.target = collider2.gameObject;
					this.jqx.bga(m.fight);
					return;
				}
			}
		}
		if (TownMng.kli.game_mode == ep.Boss)
		{
			if (this.jqy.transform.position.x < TownMng.kli.altar.transform.position.x)
			{
				this.jqy.bmx(true);
			}
			else
			{
				this.jqy.bmx(false);
			}
		}
		else if (TownMng.kli.game_mode == ep.Defense)
		{
			if (this.jqy.transform.position.x < TownMng.kli.altar.transform.position.x)
			{
				this.jqy.bmx(false);
			}
			else
			{
				this.jqy.bmx(true);
			}
		}
		if (!this.jqy.AnimatorHelp.dst().Contains(a.eei()))
		{
			this.jqy.AnimatorHelp.dsq(a.eej());
		}
	}

	// Token: 0x060007C1 RID: 1985 RVA: 0x0005D6F4 File Offset: 0x0005B8F4
	public void fus()
	{
		bk.bj bj = this.jqz;
		if (bj == bk.bj.MoveToPosition)
		{
			this.bhw();
			return;
		}
		if (bj != bk.bj.HoldFormation)
		{
			return;
		}
		this.bhx();
	}

	// Token: 0x060007C2 RID: 1986 RVA: 0x0005D720 File Offset: 0x0005B920
	public void bgb()
	{
		this.jqw.isWorking = true;
		this.jqz = bk.bj.MoveToPosition;
		this.jrb = this.jqy.heroUnit.bps(a.le());
		this.jra = HeroFormationManager.jum.bkm(this.jqy.gameObject);
		this.jqy.GetComponent<Collider>().excludeLayers = 256;
	}

	// Token: 0x060007C3 RID: 1987 RVA: 0x0005D790 File Offset: 0x0005B990
	public bk(FSM a)
	{
		this.jqx = a;
		this.jqy = a.heroManager;
		this.jqw = a.brain;
	}

	// Token: 0x060007C4 RID: 1988 RVA: 0x0005D7C0 File Offset: 0x0005B9C0
	private void bhw()
	{
		if (this.jqy.heroUnit.isDead)
		{
			this.jqx.bga(m.patrol);
			return;
		}
		if (this.jqy.heroUnit.isInHouse)
		{
			this.jqy.bmq(true, false);
		}
		if (this.jra.x > this.jqy.transform.position.x)
		{
			this.jrc = 1;
		}
		else
		{
			this.jrc = -1;
		}
		if (Vector3.Distance(new Vector3(this.jqy.transform.position.x, 0f, 0f), new Vector3(this.jra.x, 0f, 0f)) < 3f)
		{
			this.jqy.transform.position = new Vector3(this.jra.x, this.jqy.transform.position.y, this.jqy.transform.position.z);
			if (this.jqy.knockbackVelocity.magnitude == 0f)
			{
				this.jqy.GetComponent<Rigidbody>().velocity = new Vector3(0f, this.jqy.GetComponent<Rigidbody>().velocity.y, 0f);
			}
			if (this.jqy.AnimatorHelp.dst() != a.ccn())
			{
				this.jqy.AnimatorHelp.dsq(a.ccn());
			}
			if (this.jqy.transform.position.x < TownMng.kli.altar.transform.position.x)
			{
				this.jqy.bmx(true);
			}
			else
			{
				this.jqy.bmx(false);
			}
			this.jqz = bk.bj.HoldFormation;
			return;
		}
		float num;
		if (Vector3.Distance(new Vector3(this.jqy.transform.position.x, 0f, 0f), new Vector3(this.jra.x, 0f, 0f)) < 150f)
		{
			num = 1.5f;
		}
		else
		{
			num = 3f;
		}
		if (this.jqy.knockbackVelocity.magnitude == 0f)
		{
			this.jqy.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jrc * this.jrb * Time.fixedDeltaTime * 800f * num, this.jqy.GetComponent<Rigidbody>().velocity.y, 0f);
		}
		this.jqy.AnimatorHelp.dsq(a.cai());
		if (this.jqy.transform.position.x < this.jra.x)
		{
			this.jqy.bmx(true);
			return;
		}
		this.jqy.bmx(false);
	}

	// Token: 0x0400028D RID: 653
	private Brain jqw;

	// Token: 0x0400028E RID: 654
	private FSM jqx;

	// Token: 0x0400028F RID: 655
	private HeroManager jqy;

	// Token: 0x04000290 RID: 656
	private bk.bj jqz;

	// Token: 0x04000291 RID: 657
	private Vector3 jra;

	// Token: 0x04000292 RID: 658
	private float jrb;

	// Token: 0x04000293 RID: 659
	private int jrc = 1;

	// Token: 0x0200007E RID: 126
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private enum bj
	{
		// Token: 0x04000295 RID: 661
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		MoveToPosition,
		// Token: 0x04000296 RID: 662
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		HoldFormation
	}
}
