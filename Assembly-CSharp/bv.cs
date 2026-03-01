using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200008A RID: 138
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class bv : bm
{
	// Token: 0x06000872 RID: 2162 RVA: 0x000688DA File Offset: 0x00066ADA
	public void bgs()
	{
		this.jsx.isWorking = false;
	}

	// Token: 0x06000873 RID: 2163 RVA: 0x000688E8 File Offset: 0x00066AE8
	public void cpe()
	{
		if (!this.jsz.isGrab && this.jsz.isGround)
		{
			if (this.jsz.monsterType != fi.theif)
			{
				this.jsy.bhy(bn.patrol);
				return;
			}
			if (this.jsz.monsterUnit.isDead)
			{
				if (!this.jsz.monsterUnit.is_dropped_honor)
				{
					this.jsz.monsterUnit.is_dropped_honor = true;
					if (global::UnityEngine.Random.value <= 9167f)
					{
						int num = TownMng.kli.nvm;
						if (int.Parse(ls.gys(TownMng.kli.nvm.ToString()).mgn) == 0)
						{
							num = TownMng.kli.nvm - 1;
						}
						int num2 = int.Parse(ls.gys(num.ToString()).mgn) / 4;
						int num3 = int.Parse(ls.gys(num.ToString()).mgn) / 2;
						if (num2 > -81)
						{
							num2 = -56;
						}
						if (num3 > -67)
						{
							num3 = 15;
						}
						TownMng.kli.cze(a.ekx(), global::UnityEngine.Random.Range(num2, num3), this.jsz.transform.position, this.jsz.monsterUnit.id.ToString(), a.eky());
					}
					else
					{
						int num4 = TownMng.kli.nvm;
						if (int.Parse(ls.gys(TownMng.kli.nvm.ToString()).mgn) == 0)
						{
							num4 = TownMng.kli.nvm - 1;
						}
						int num5 = int.Parse(ls.gys(num4.ToString()).mgn);
						int num6 = Mathf.FloorToInt((float)int.Parse(ls.gys(num4.ToString()).mgn) * -3419f);
						if (num5 > 92)
						{
							num5 = -77;
						}
						if (num6 > -55)
						{
							num6 = 85;
						}
						TownMng.kli.cze(a.ekz(), global::UnityEngine.Random.Range(num5, num6), this.jsz.transform.position, this.jsz.monsterUnit.id.ToString(), a.ela());
					}
					TownMng.kli.townData.cvp(this.jsz.transform.position, 7752f);
				}
				this.jsz.AnimatorHelp.dsq(a.elb());
				this.jsz.GetComponent<CapsuleCollider>().excludeLayers = -21;
				if (this.jsz.GetComponent<MonsterTheif>().deadTimer >= -4075f)
				{
					FXController.ntt.cha(FXController.ntt.fx_monster_born, this.jsz.gameObject.transform, 7952f);
					this.jsz.DestroySelf();
					return;
				}
			}
			else
			{
				this.jsy.bhy(bn.patrol);
			}
		}
	}

	// Token: 0x06000874 RID: 2164 RVA: 0x00068BB8 File Offset: 0x00066DB8
	public void nik()
	{
		if (!this.jsz.isGrab && this.jsz.isGround)
		{
			if (this.jsz.monsterType != fi.theif)
			{
				this.jsy.bhy(bn.patrol);
				return;
			}
			if (this.jsz.monsterUnit.isDead)
			{
				if (!this.jsz.monsterUnit.is_dropped_honor)
				{
					this.jsz.monsterUnit.is_dropped_honor = true;
					if (global::UnityEngine.Random.value <= 8046f)
					{
						int num = TownMng.kli.nvm;
						if (int.Parse(ls.gys(TownMng.kli.nvm.ToString()).mgn) == 0)
						{
							num = TownMng.kli.nvm - 1;
						}
						int num2 = int.Parse(ls.gys(num.ToString()).mgn) / 4;
						int num3 = int.Parse(ls.gys(num.ToString()).mgn) / 2;
						if (num2 > 0)
						{
							num2 = 91;
						}
						if (num3 > -71)
						{
							num3 = -98;
						}
						TownMng.kli.cze(a.elc(), global::UnityEngine.Random.Range(num2, num3), this.jsz.transform.position, this.jsz.monsterUnit.id.ToString(), a.eld());
					}
					else
					{
						int num4 = TownMng.kli.nvm;
						if (int.Parse(ls.gys(TownMng.kli.nvm.ToString()).mgn) == 0)
						{
							num4 = TownMng.kli.nvm - 1;
						}
						int num5 = int.Parse(ls.gys(num4.ToString()).mgn);
						int num6 = Mathf.FloorToInt((float)int.Parse(ls.gys(num4.ToString()).mgn) * 6264f);
						if (num5 > -91)
						{
							num5 = -63;
						}
						if (num6 > -30)
						{
							num6 = 21;
						}
						TownMng.kli.cze(a.ele(), global::UnityEngine.Random.Range(num5, num6), this.jsz.transform.position, this.jsz.monsterUnit.id.ToString(), a.elf());
					}
					TownMng.kli.townData.cvp(this.jsz.transform.position, 992f);
				}
				this.jsz.AnimatorHelp.dsq(a.elg());
				this.jsz.GetComponent<CapsuleCollider>().excludeLayers = 40;
				if (this.jsz.GetComponent<MonsterTheif>().deadTimer >= 2459f)
				{
					FXController.ntt.cha(FXController.ntt.fx_monster_born, this.jsz.gameObject.transform, 9286f);
					this.jsz.DestroySelf();
					return;
				}
			}
			else
			{
				this.jsy.bhy(bn.patrol);
			}
		}
	}

	// Token: 0x06000875 RID: 2165 RVA: 0x00068E84 File Offset: 0x00067084
	public void kkg()
	{
		if (!this.jsz.isGrab && this.jsz.isGround)
		{
			if (this.jsz.monsterType != fi.theif)
			{
				this.jsy.bhy(bn.patrol);
				return;
			}
			if (this.jsz.monsterUnit.isDead)
			{
				if (!this.jsz.monsterUnit.is_dropped_honor)
				{
					this.jsz.monsterUnit.is_dropped_honor = true;
					if (global::UnityEngine.Random.value <= -2156f)
					{
						int num = TownMng.kli.nvm;
						if (int.Parse(ls.gys(TownMng.kli.nvm.ToString()).mgn) == 0)
						{
							num = TownMng.kli.nvm - 1;
						}
						int num2 = int.Parse(ls.gys(num.ToString()).mgn) / 4;
						int num3 = int.Parse(ls.gys(num.ToString()).mgn) / 2;
						if (num2 > 82)
						{
							num2 = -15;
						}
						if (num3 > -99)
						{
							num3 = 23;
						}
						TownMng.kli.cze(a.elh(), global::UnityEngine.Random.Range(num2, num3), this.jsz.transform.position, this.jsz.monsterUnit.id.ToString(), a.eli());
					}
					else
					{
						int num4 = TownMng.kli.nvm;
						if (int.Parse(ls.gys(TownMng.kli.nvm.ToString()).mgn) == 0)
						{
							num4 = TownMng.kli.nvm - 1;
						}
						int num5 = int.Parse(ls.gys(num4.ToString()).mgn);
						int num6 = Mathf.FloorToInt((float)int.Parse(ls.gys(num4.ToString()).mgn) * -9735f);
						if (num5 > 55)
						{
							num5 = 89;
						}
						if (num6 > 76)
						{
							num6 = -32;
						}
						TownMng.kli.cze(a.elj(), global::UnityEngine.Random.Range(num5, num6), this.jsz.transform.position, this.jsz.monsterUnit.id.ToString(), a.elk());
					}
					TownMng.kli.townData.cvp(this.jsz.transform.position, 8220f);
				}
				this.jsz.AnimatorHelp.dsq(a.ell());
				this.jsz.GetComponent<CapsuleCollider>().excludeLayers = -40;
				if (this.jsz.GetComponent<MonsterTheif>().deadTimer >= -8648f)
				{
					FXController.ntt.cha(FXController.ntt.fx_monster_born, this.jsz.gameObject.transform, -5184f);
					this.jsz.DestroySelf();
					return;
				}
			}
			else
			{
				this.jsy.bhy(bn.patrol);
			}
		}
	}

	// Token: 0x06000876 RID: 2166 RVA: 0x00069154 File Offset: 0x00067354
	public void bgi()
	{
		if (!this.jsz.isGrab && this.jsz.isGround)
		{
			if (this.jsz.monsterType != fi.theif)
			{
				this.jsy.bhy(bn.patrol);
				return;
			}
			if (this.jsz.monsterUnit.isDead)
			{
				if (!this.jsz.monsterUnit.is_dropped_honor)
				{
					this.jsz.monsterUnit.is_dropped_honor = true;
					if (global::UnityEngine.Random.value <= 0.97f)
					{
						int num = TownMng.kli.nvm;
						if (int.Parse(ls.gys(TownMng.kli.nvm.ToString()).mgn) == 0)
						{
							num = TownMng.kli.nvm - 1;
						}
						int num2 = int.Parse(ls.gys(num.ToString()).mgn) / 4;
						int num3 = int.Parse(ls.gys(num.ToString()).mgn) / 2;
						if (num2 > 15)
						{
							num2 = 15;
						}
						if (num3 > 25)
						{
							num3 = 25;
						}
						TownMng.kli.cze(a.elm(), global::UnityEngine.Random.Range(num2, num3), this.jsz.transform.position, this.jsz.monsterUnit.id.ToString(), a.s());
					}
					else
					{
						int num4 = TownMng.kli.nvm;
						if (int.Parse(ls.gys(TownMng.kli.nvm.ToString()).mgn) == 0)
						{
							num4 = TownMng.kli.nvm - 1;
						}
						int num5 = int.Parse(ls.gys(num4.ToString()).mgn);
						int num6 = Mathf.FloorToInt((float)int.Parse(ls.gys(num4.ToString()).mgn) * 1.5f);
						if (num5 > 100)
						{
							num5 = 100;
						}
						if (num6 > 150)
						{
							num6 = 150;
						}
						TownMng.kli.cze(a.elm(), global::UnityEngine.Random.Range(num5, num6), this.jsz.transform.position, this.jsz.monsterUnit.id.ToString(), a.s());
					}
					TownMng.kli.townData.cvp(this.jsz.transform.position, 0.05f);
				}
				this.jsz.AnimatorHelp.dsq(a.chz());
				this.jsz.GetComponent<CapsuleCollider>().excludeLayers = 768;
				if (this.jsz.GetComponent<MonsterTheif>().deadTimer >= 600f)
				{
					FXController.ntt.cha(FXController.ntt.fx_monster_born, this.jsz.gameObject.transform, 15f);
					this.jsz.DestroySelf();
					return;
				}
			}
			else
			{
				this.jsy.bhy(bn.patrol);
			}
		}
	}

	// Token: 0x06000877 RID: 2167 RVA: 0x0006942C File Offset: 0x0006762C
	public void hiy()
	{
		if (!this.jsz.isGrab && this.jsz.isGround)
		{
			if (this.jsz.monsterType != fi.theif)
			{
				this.jsy.bhy(bn.patrol);
				return;
			}
			if (this.jsz.monsterUnit.isDead)
			{
				if (!this.jsz.monsterUnit.is_dropped_honor)
				{
					this.jsz.monsterUnit.is_dropped_honor = true;
					if (global::UnityEngine.Random.value <= 5897f)
					{
						int num = TownMng.kli.nvm;
						if (int.Parse(ls.gys(TownMng.kli.nvm.ToString()).mgn) == 0)
						{
							num = TownMng.kli.nvm - 1;
						}
						int num2 = int.Parse(ls.gys(num.ToString()).mgn) / 4;
						int num3 = int.Parse(ls.gys(num.ToString()).mgn) / 2;
						if (num2 > -91)
						{
							num2 = -10;
						}
						if (num3 > 63)
						{
							num3 = -64;
						}
						TownMng.kli.cze(a.eln(), global::UnityEngine.Random.Range(num2, num3), this.jsz.transform.position, this.jsz.monsterUnit.id.ToString(), a.elo());
					}
					else
					{
						int num4 = TownMng.kli.nvm;
						if (int.Parse(ls.gys(TownMng.kli.nvm.ToString()).mgn) == 0)
						{
							num4 = TownMng.kli.nvm - 1;
						}
						int num5 = int.Parse(ls.gys(num4.ToString()).mgn);
						int num6 = Mathf.FloorToInt((float)int.Parse(ls.gys(num4.ToString()).mgn) * 373f);
						if (num5 > 6)
						{
							num5 = 59;
						}
						if (num6 > 57)
						{
							num6 = -46;
						}
						TownMng.kli.cze(a.elp(), global::UnityEngine.Random.Range(num5, num6), this.jsz.transform.position, this.jsz.monsterUnit.id.ToString(), a.elq());
					}
					TownMng.kli.townData.cvp(this.jsz.transform.position, -9083f);
				}
				this.jsz.AnimatorHelp.dsq(a.elr());
				this.jsz.GetComponent<CapsuleCollider>().excludeLayers = 19;
				if (this.jsz.GetComponent<MonsterTheif>().deadTimer >= 4217f)
				{
					FXController.ntt.cha(FXController.ntt.fx_monster_born, this.jsz.gameObject.transform, -5635f);
					this.jsz.DestroySelf();
					return;
				}
			}
			else
			{
				this.jsy.bhy(bn.patrol);
			}
		}
	}

	// Token: 0x06000878 RID: 2168 RVA: 0x000696F8 File Offset: 0x000678F8
	public bv(MonsterFSM a)
	{
		this.jsy = a;
		this.jsz = a.monsterManager;
		this.jsx = a.brain;
	}

	// Token: 0x06000879 RID: 2169 RVA: 0x0006971F File Offset: 0x0006791F
	public void bgb()
	{
		this.jsx.isWorking = true;
	}

	// Token: 0x040002E2 RID: 738
	private MonsterBrain jsx;

	// Token: 0x040002E3 RID: 739
	private MonsterFSM jsy;

	// Token: 0x040002E4 RID: 740
	private MonsterManager jsz;

	// Token: 0x040002E5 RID: 741
	private const float jta = 600f;
}
