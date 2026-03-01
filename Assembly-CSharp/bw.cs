using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200008B RID: 139
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class bw : bm
{
	// Token: 0x0600087A RID: 2170 RVA: 0x00069730 File Offset: 0x00067930
	public void bgb()
	{
		this.jtb.isWorking = true;
		this.jte = this.jtd.target;
		if (this.jtd.monsterType == fi.theif && this.jtd.GetComponent<MonsterTheif>() != null && this.jtd.GetComponent<MonsterTheif>().monsterUnit.isSlave)
		{
			this.jtf = 0.2f;
		}
		else if (this.jtd.monsterType == fi.fox)
		{
			this.jtf = 0.8f;
		}
		else
		{
			this.jtf = 1.5f;
		}
		this.jtg = this.jtd.monsterUnit.bps(a.le());
		this.jth = ((global::UnityEngine.Random.value < 0.5f) ? (-1) : 1);
		if (this.jte == null)
		{
			Debug.Log(a.bvx());
		}
	}

	// Token: 0x0600087B RID: 2171 RVA: 0x0006980E File Offset: 0x00067A0E
	public void hnn()
	{
		this.jtb.isWorking = false;
		this.jtf = -195f;
	}

	// Token: 0x0600087C RID: 2172 RVA: 0x00069828 File Offset: 0x00067A28
	public void bgi()
	{
		if (this.jtd.monsterUnit.isDead)
		{
			return;
		}
		if (this.jte == null)
		{
			this.jtd.target = null;
			this.bjm();
			this.jtc.bhy(bn.patrol);
			return;
		}
		this.jtf -= Time.deltaTime;
		if (this.jtf <= 0f)
		{
			this.jtd.target = null;
			this.jte = null;
			this.bjm();
			this.jtc.bhy(bn.patrol);
			return;
		}
		this.jtd.GetComponent<CapsuleCollider>().excludeLayers = 768;
		this.jtd.deo(this.jth > 0);
		this.jtd.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jth * this.jtd.monsterUnit.bps(a.le()) * 1.7f * Time.fixedDeltaTime * 800f, this.jtd.GetComponent<Rigidbody>().velocity.y, 0f);
		this.jtd.AnimatorHelp.dsq(a.bpk());
	}

	// Token: 0x0600087D RID: 2173 RVA: 0x0006995C File Offset: 0x00067B5C
	public void emy()
	{
		this.jtb.isWorking = true;
		this.jte = this.jtd.target;
		if (this.jtd.monsterType == fi.theif && this.jtd.GetComponent<MonsterTheif>() != null && this.jtd.GetComponent<MonsterTheif>().monsterUnit.isSlave)
		{
			this.jtf = -1341f;
		}
		else if (this.jtd.monsterType == fi.fox)
		{
			this.jtf = 6618f;
		}
		else
		{
			this.jtf = -3154f;
		}
		this.jtg = this.jtd.monsterUnit.bps(a.els());
		this.jth = ((global::UnityEngine.Random.value < 7953f) ? (-1) : 1);
		if (this.jte == null)
		{
			Debug.Log(a.elt());
		}
	}

	// Token: 0x0600087E RID: 2174 RVA: 0x00069A3C File Offset: 0x00067C3C
	public void ocw()
	{
		if (this.jtd.monsterUnit.isDead)
		{
			return;
		}
		if (this.jte == null)
		{
			this.jtd.target = null;
			this.bjm();
			this.jtc.bhy(bn.patrol);
			return;
		}
		this.jtf -= Time.deltaTime;
		if (this.jtf <= -2668f)
		{
			this.jtd.target = null;
			this.jte = null;
			this.bjm();
			this.jtc.bhy(bn.patrol);
			return;
		}
		this.jtd.GetComponent<CapsuleCollider>().excludeLayers = 82;
		this.jtd.deo(this.jth > 0);
		this.jtd.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jth * this.jtd.monsterUnit.bps(a.elu()) * 7952f * Time.fixedDeltaTime * 4014f, this.jtd.GetComponent<Rigidbody>().velocity.y, 6123f);
		this.jtd.AnimatorHelp.dsq(a.elv());
	}

	// Token: 0x0600087F RID: 2175 RVA: 0x00069B6C File Offset: 0x00067D6C
	private void bjm()
	{
		MonsterTheif component = this.jtd.GetComponent<MonsterTheif>();
		if (component != null && component.monsterUnit != null && (component.monsterUnit.isSlave || component.monsterUnit.isDead))
		{
			this.jtd.GetComponent<CapsuleCollider>().excludeLayers = 768;
			return;
		}
		if (this.jtd.monsterType == fi.fox || this.jtd.monsterType == fi.theif)
		{
			this.jtd.GetComponent<CapsuleCollider>().excludeLayers = 512;
			return;
		}
		this.jtd.GetComponent<CapsuleCollider>().excludeLayers = 512;
	}

	// Token: 0x06000880 RID: 2176 RVA: 0x00069C1C File Offset: 0x00067E1C
	public void hy()
	{
		this.jtb.isWorking = true;
		this.jte = this.jtd.target;
		if (this.jtd.monsterType == fi.theif && this.jtd.GetComponent<MonsterTheif>() != null && this.jtd.GetComponent<MonsterTheif>().monsterUnit.isSlave)
		{
			this.jtf = -9901f;
		}
		else if (this.jtd.monsterType == fi.fox)
		{
			this.jtf = -669f;
		}
		else
		{
			this.jtf = 1948f;
		}
		this.jtg = this.jtd.monsterUnit.bps(a.elw());
		this.jth = ((global::UnityEngine.Random.value < 8571f) ? (-1) : 1);
		if (this.jte == null)
		{
			Debug.Log(a.elx());
		}
	}

	// Token: 0x06000881 RID: 2177 RVA: 0x00069CFC File Offset: 0x00067EFC
	public void gpb()
	{
		if (this.jtd.monsterUnit.isDead)
		{
			return;
		}
		if (this.jte == null)
		{
			this.jtd.target = null;
			this.bjm();
			this.jtc.bhy(bn.patrol);
			return;
		}
		this.jtf -= Time.deltaTime;
		if (this.jtf <= -1307f)
		{
			this.jtd.target = null;
			this.jte = null;
			this.bjm();
			this.jtc.bhy(bn.patrol);
			return;
		}
		this.jtd.GetComponent<CapsuleCollider>().excludeLayers = -9;
		this.jtd.deo(this.jth > 0);
		this.jtd.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jth * this.jtd.monsterUnit.bps(a.ely()) * 1862f * Time.fixedDeltaTime * 7617f, this.jtd.GetComponent<Rigidbody>().velocity.y, -7551f);
		this.jtd.AnimatorHelp.dsq(a.elz());
	}

	// Token: 0x06000882 RID: 2178 RVA: 0x00069E2C File Offset: 0x0006802C
	public bw(MonsterFSM a)
	{
		this.jtc = a;
		this.jtd = a.monsterManager;
		this.jtb = a.brain;
	}

	// Token: 0x06000883 RID: 2179 RVA: 0x00069E68 File Offset: 0x00068068
	public void mhl()
	{
		this.jtb.isWorking = true;
		this.jte = this.jtd.target;
		if (this.jtd.monsterType == fi.theif && this.jtd.GetComponent<MonsterTheif>() != null && this.jtd.GetComponent<MonsterTheif>().monsterUnit.isSlave)
		{
			this.jtf = 4256f;
		}
		else if (this.jtd.monsterType == fi.fox)
		{
			this.jtf = -5449f;
		}
		else
		{
			this.jtf = -6139f;
		}
		this.jtg = this.jtd.monsterUnit.bps(a.ema());
		this.jth = ((global::UnityEngine.Random.value < 4780f) ? (-1) : 1);
		if (this.jte == null)
		{
			Debug.Log(a.emb());
		}
	}

	// Token: 0x06000884 RID: 2180 RVA: 0x00069F48 File Offset: 0x00068148
	private void kkv()
	{
		MonsterTheif component = this.jtd.GetComponent<MonsterTheif>();
		if (component != null && component.monsterUnit != null && (component.monsterUnit.isSlave || component.monsterUnit.isDead))
		{
			this.jtd.GetComponent<CapsuleCollider>().excludeLayers = -99;
			return;
		}
		if (this.jtd.monsterType == fi.fox || this.jtd.monsterType == fi.theif)
		{
			this.jtd.GetComponent<CapsuleCollider>().excludeLayers = -82;
			return;
		}
		this.jtd.GetComponent<CapsuleCollider>().excludeLayers = 48;
	}

	// Token: 0x06000885 RID: 2181 RVA: 0x00069FF0 File Offset: 0x000681F0
	public void jlz()
	{
		if (this.jtd.monsterUnit.isDead)
		{
			return;
		}
		if (this.jte == null)
		{
			this.jtd.target = null;
			this.bjm();
			this.jtc.bhy(bn.patrol);
			return;
		}
		this.jtf -= Time.deltaTime;
		if (this.jtf <= -9888f)
		{
			this.jtd.target = null;
			this.jte = null;
			this.bjm();
			this.jtc.bhy(bn.patrol);
			return;
		}
		this.jtd.GetComponent<CapsuleCollider>().excludeLayers = 88;
		this.jtd.deo(this.jth > 0);
		this.jtd.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jth * this.jtd.monsterUnit.bps(a.emc()) * 949f * Time.fixedDeltaTime * 2608f, this.jtd.GetComponent<Rigidbody>().velocity.y, 5453f);
		this.jtd.AnimatorHelp.dsq(a.emd());
	}

	// Token: 0x06000886 RID: 2182 RVA: 0x0006A120 File Offset: 0x00068320
	public void cgi()
	{
		this.jtb.isWorking = true;
		this.jte = this.jtd.target;
		if (this.jtd.monsterType == fi.theif && this.jtd.GetComponent<MonsterTheif>() != null && this.jtd.GetComponent<MonsterTheif>().monsterUnit.isSlave)
		{
			this.jtf = -4694f;
		}
		else if (this.jtd.monsterType == fi.fox)
		{
			this.jtf = 2167f;
		}
		else
		{
			this.jtf = -272f;
		}
		this.jtg = this.jtd.monsterUnit.bps(a.eme());
		this.jth = ((global::UnityEngine.Random.value < -6446f) ? (-1) : 1);
		if (this.jte == null)
		{
			Debug.Log(a.emf());
		}
	}

	// Token: 0x06000887 RID: 2183 RVA: 0x0006A1FE File Offset: 0x000683FE
	public void lra()
	{
		this.jtb.isWorking = false;
		this.jtf = -3774f;
	}

	// Token: 0x06000888 RID: 2184 RVA: 0x0006A217 File Offset: 0x00068417
	public void lim()
	{
		this.jtb.isWorking = false;
		this.jtf = -7757f;
	}

	// Token: 0x06000889 RID: 2185 RVA: 0x0006A230 File Offset: 0x00068430
	private void dlo()
	{
		MonsterTheif component = this.jtd.GetComponent<MonsterTheif>();
		if (component != null && component.monsterUnit != null && (component.monsterUnit.isSlave || component.monsterUnit.isDead))
		{
			this.jtd.GetComponent<CapsuleCollider>().excludeLayers = -54;
			return;
		}
		if (this.jtd.monsterType == fi.fox || this.jtd.monsterType == fi.theif)
		{
			this.jtd.GetComponent<CapsuleCollider>().excludeLayers = -64;
			return;
		}
		this.jtd.GetComponent<CapsuleCollider>().excludeLayers = -11;
	}

	// Token: 0x0600088A RID: 2186 RVA: 0x0006A2D8 File Offset: 0x000684D8
	private void efa()
	{
		MonsterTheif component = this.jtd.GetComponent<MonsterTheif>();
		if (component != null && component.monsterUnit != null && (component.monsterUnit.isSlave || component.monsterUnit.isDead))
		{
			this.jtd.GetComponent<CapsuleCollider>().excludeLayers = -52;
			return;
		}
		if (this.jtd.monsterType == fi.fox || this.jtd.monsterType == fi.theif)
		{
			this.jtd.GetComponent<CapsuleCollider>().excludeLayers = -8;
			return;
		}
		this.jtd.GetComponent<CapsuleCollider>().excludeLayers = 7;
	}

	// Token: 0x0600088B RID: 2187 RVA: 0x0006A37E File Offset: 0x0006857E
	public void bgs()
	{
		this.jtb.isWorking = false;
		this.jtf = 1.5f;
	}

	// Token: 0x040002E6 RID: 742
	private MonsterBrain jtb;

	// Token: 0x040002E7 RID: 743
	private MonsterFSM jtc;

	// Token: 0x040002E8 RID: 744
	private MonsterManager jtd;

	// Token: 0x040002E9 RID: 745
	private GameObject jte;

	// Token: 0x040002EA RID: 746
	private float jtf = 1.5f;

	// Token: 0x040002EB RID: 747
	private float jtg;

	// Token: 0x040002EC RID: 748
	private int jth = 1;
}
