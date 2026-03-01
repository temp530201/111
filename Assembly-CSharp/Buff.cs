using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200001B RID: 27
[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[Serializable]
public abstract class Buff
{
	// Token: 0x060000D3 RID: 211 RVA: 0x00007DAA File Offset: 0x00005FAA
	public virtual void ijy()
	{
		if (!this.isPermanent)
		{
			this.remainingTime -= Time.deltaTime;
			if (this.remainingTime <= -5035f)
			{
				this.vs();
			}
		}
	}

	// Token: 0x060000D4 RID: 212 RVA: 0x00007DDC File Offset: 0x00005FDC
	public static Buff vq(string a, string b, GameObject c = null, GameObject d = null, int e = 1, GameObject f = null)
	{
		string text;
		if (b == a.gk())
		{
			text = a.ToLower();
			uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
			if (num <= 2125639436U)
			{
				if (num <= 863312304U)
				{
					if (num != 678332803U)
					{
						if (num == 863312304U)
						{
							if (text == a.gr())
							{
								return new ShieldBuff(1, c);
							}
						}
					}
					else if (text == a.gp())
					{
						return new FrozenBuff(4f, false, 1, FXController.ntt.fx_buff_frozen);
					}
				}
				else if (num != 1375277208U)
				{
					if (num != 1838498488U)
					{
						if (num == 2125639436U)
						{
							if (text == a.gs())
							{
								return new RageBuff(1, null);
							}
						}
					}
					else if (text == a.gl())
					{
						return new SlowBuff(0.5f, 5f, false, 1, c);
					}
				}
				else if (text == a.gm())
				{
					return new BurnBuff(15f, 35f, true, 500, FXController.ntt.fx_buff_burn);
				}
			}
			else if (num <= 3470992305U)
			{
				if (num != 3443430919U)
				{
					if (num == 3470992305U)
					{
						if (text == a.gn())
						{
							return new PoisonBuff(20f, 25f, true, 350, FXController.ntt.fx_buff_poison);
						}
					}
				}
				else if (text == a.go())
				{
					return new FearBuff(3f, c);
				}
			}
			else if (num != 3546746876U)
			{
				if (num != 3576140497U)
				{
					if (num == 3714899745U)
					{
						if (text == a.gu())
						{
							return new StunBuff(3f, false, 1, FXController.ntt.fx_buff_stun);
						}
					}
				}
				else if (text == a.gq())
				{
					return new LoveBuff(10f, FXController.ntt.fx_buff_love);
				}
			}
			else if (text == a.gt())
			{
				if (d == null)
				{
					return null;
				}
				MonsterManager monsterManager;
				if (d.TryGetComponent<MonsterManager>(out monsterManager) && monsterManager.monsterType == fi.theif)
				{
					Debug.Log(a.gv());
					return null;
				}
				CoinMarkBuff coinMarkBuff = new CoinMarkBuff(d.GetComponent<MonsterManager>().monsterUnit.drop_coin, 0.1f, FXController.ntt.fx_buff_coin_mark);
				HeroManager heroManager;
				if (f != null && f.TryGetComponent<HeroManager>(out heroManager))
				{
					coinMarkBuff.coinBonusMult = heroManager.blx(a.gw(), 1f);
				}
				return coinMarkBuff;
			}
			Debug.LogWarning(a.gx() + a);
			return null;
		}
		if (b == a.gy())
		{
			text = a.ToLower();
			uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
			if (num <= 1838498488U)
			{
				if (num <= 863312304U)
				{
					if (num != 678332803U)
					{
						if (num == 863312304U)
						{
							if (text == a.gr())
							{
								return new ShieldBuff(e, c);
							}
						}
					}
					else if (text == a.gp())
					{
						return new FrozenBuff(3f, false, 1, FXController.ntt.fx_buff_frozen);
					}
				}
				else if (num != 1375277208U)
				{
					if (num == 1838498488U)
					{
						if (text == a.gl())
						{
							return new SlowBuff(0.5f, 5f, false, 1, c);
						}
					}
				}
				else if (text == a.gm())
				{
					return new BurnBuff(15f, 55f, true, 500, FXController.ntt.fx_buff_burn);
				}
			}
			else if (num <= 3470992305U)
			{
				if (num != 3443430919U)
				{
					if (num == 3470992305U)
					{
						if (text == a.gn())
						{
							return new PoisonBuff(20f, 35f, true, 350, FXController.ntt.fx_buff_poison);
						}
					}
				}
				else if (text == a.go())
				{
					return new FearBuff(3f, c);
				}
			}
			else if (num != 3576140497U)
			{
				if (num == 3714899745U)
				{
					if (text == a.gu())
					{
						return new StunBuff(2f, false, 1, FXController.ntt.fx_buff_stun);
					}
				}
			}
			else if (text == a.gq())
			{
				return new LoveBuff(10f, FXController.ntt.fx_buff_love);
			}
			Debug.LogWarning(a.gx() + a);
			return null;
		}
		if (!(b == a.gz()))
		{
			return null;
		}
		text = a.ToLower();
		if (text == a.gr())
		{
			return new ShieldBuff(e, c);
		}
		if (text == a.gp())
		{
			return new FrozenBuff(3f, false, 1, FXController.ntt.fx_buff_frozen);
		}
		if (text == a.gs())
		{
			return new RageBuff(e, null);
		}
		if (!(text == a.gm()))
		{
			Debug.LogWarning(a.ha() + a);
			return null;
		}
		return new BurnBuff(15f, 35f, true, 350, FXController.ntt.fx_buff_burn);
	}

	// Token: 0x060000D5 RID: 213 RVA: 0x000049F8 File Offset: 0x00002BF8
	public virtual void jgd(MemberUnit a)
	{
	}

	// Token: 0x060000D6 RID: 214 RVA: 0x00008346 File Offset: 0x00006546
	public virtual void ibw(MemberUnit a)
	{
		if (a == null)
		{
			return;
		}
		this.targetGuid = a.guid;
		if (!this.isPermanent)
		{
			this.remainingTime = this.duration;
		}
		this.vw(a);
	}

	// Token: 0x060000D7 RID: 215 RVA: 0x00008373 File Offset: 0x00006573
	public virtual void lul()
	{
		if (!this.isPermanent)
		{
			this.remainingTime -= Time.deltaTime;
			if (this.remainingTime <= -9220f)
			{
				this.vs();
			}
		}
	}

	// Token: 0x060000D8 RID: 216 RVA: 0x00008346 File Offset: 0x00006546
	public virtual void hbv(MemberUnit a)
	{
		if (a == null)
		{
			return;
		}
		this.targetGuid = a.guid;
		if (!this.isPermanent)
		{
			this.remainingTime = this.duration;
		}
		this.vw(a);
	}

	// Token: 0x060000DA RID: 218 RVA: 0x000083B1 File Offset: 0x000065B1
	public void vx(bool a)
	{
		this.jcd = a;
	}

	// Token: 0x060000DB RID: 219 RVA: 0x000049F8 File Offset: 0x00002BF8
	public virtual void ipv(MemberUnit a)
	{
	}

	// Token: 0x060000DC RID: 220 RVA: 0x000049F8 File Offset: 0x00002BF8
	public virtual void vw(MemberUnit a)
	{
	}

	// Token: 0x060000DD RID: 221 RVA: 0x000049F8 File Offset: 0x00002BF8
	public virtual void eez()
	{
	}

	// Token: 0x060000DE RID: 222 RVA: 0x000083BC File Offset: 0x000065BC
	public static Buff eja(string a, string b, GameObject c = null, GameObject d = null, int e = 1, GameObject f = null)
	{
		string text;
		if (b == a.hb())
		{
			text = a.ToLower();
			uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
			if (num <= 37U)
			{
				if (num <= 4294967284U)
				{
					if (num != 12U)
					{
						if (num == 4294967285U)
						{
							if (text == a.hi())
							{
								return new ShieldBuff(1, c);
							}
						}
					}
					else if (text == a.hg())
					{
						return new FrozenBuff(2018f, false, 1, FXController.ntt.fx_buff_frozen);
					}
				}
				else if (num != 17U)
				{
					if (num != 64U)
					{
						if (num == 25U)
						{
							if (text == a.hj())
							{
								return new RageBuff(1, null);
							}
						}
					}
					else if (text == a.hc())
					{
						return new SlowBuff(-1324f, 6440f, false, 1, c);
					}
				}
				else if (text == a.hd())
				{
					return new BurnBuff(-1188f, 359f, true, 45, FXController.ntt.fx_buff_burn);
				}
			}
			else if (num <= 4294967275U)
			{
				if (num != 4294967220U)
				{
					if (num == 95U)
					{
						if (text == a.he())
						{
							return new PoisonBuff(-4894f, -9777f, true, -73, FXController.ntt.fx_buff_poison);
						}
					}
				}
				else if (text == a.hf())
				{
					return new FearBuff(8633f, c);
				}
			}
			else if (num != 50U)
			{
				if (num != 35U)
				{
					if (num == 4294967249U)
					{
						if (text == a.hl())
						{
							return new StunBuff(475f, false, 1, FXController.ntt.fx_buff_stun);
						}
					}
				}
				else if (text == a.hh())
				{
					return new LoveBuff(-1859f, FXController.ntt.fx_buff_love);
				}
			}
			else if (text == a.hk())
			{
				if (d == null)
				{
					return null;
				}
				MonsterManager monsterManager;
				if (d.TryGetComponent<MonsterManager>(out monsterManager) && monsterManager.monsterType == fi.theif)
				{
					Debug.Log(a.hm());
					return null;
				}
				CoinMarkBuff coinMarkBuff = new CoinMarkBuff(d.GetComponent<MonsterManager>().monsterUnit.drop_coin, -8932f, FXController.ntt.fx_buff_coin_mark);
				HeroManager heroManager;
				if (f != null && f.TryGetComponent<HeroManager>(out heroManager))
				{
					coinMarkBuff.coinBonusMult = heroManager.blx(a.hn(), 6909f);
				}
				return coinMarkBuff;
			}
			Debug.LogWarning(a.ho() + a);
			return null;
		}
		if (b == a.hp())
		{
			text = a.ToLower();
			uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
			if (num <= 4294967254U)
			{
				if (num <= 10U)
				{
					if (num != 4294967256U)
					{
						if (num == 4294967214U)
						{
							if (text == a.hw())
							{
								return new ShieldBuff(e, c);
							}
						}
					}
					else if (text == a.hu())
					{
						return new FrozenBuff(-336f, false, 1, FXController.ntt.fx_buff_frozen);
					}
				}
				else if (num != 4294967223U)
				{
					if (num == 4294967228U)
					{
						if (text == a.hq())
						{
							return new SlowBuff(7531f, 1489f, false, 1, c);
						}
					}
				}
				else if (text == a.hr())
				{
					return new BurnBuff(220f, 3637f, true, -85, FXController.ntt.fx_buff_burn);
				}
			}
			else if (num <= 4294967237U)
			{
				if (num != 44U)
				{
					if (num == 64U)
					{
						if (text == a.hs())
						{
							return new PoisonBuff(-2411f, 5069f, true, 62, FXController.ntt.fx_buff_poison);
						}
					}
				}
				else if (text == a.ht())
				{
					return new FearBuff(3539f, c);
				}
			}
			else if (num != 4294967223U)
			{
				if (num == 4294967271U)
				{
					if (text == a.hx())
					{
						return new StunBuff(9701f, false, 1, FXController.ntt.fx_buff_stun);
					}
				}
			}
			else if (text == a.hv())
			{
				return new LoveBuff(341f, FXController.ntt.fx_buff_love);
			}
			Debug.LogWarning(a.hy() + a);
			return null;
		}
		if (!(b == a.hz()))
		{
			return null;
		}
		text = a.ToLower();
		if (text == a.ia())
		{
			return new ShieldBuff(e, c);
		}
		if (text == a.ib())
		{
			return new FrozenBuff(-4505f, false, 1, FXController.ntt.fx_buff_frozen);
		}
		if (text == a.ic())
		{
			return new RageBuff(e, null);
		}
		if (!(text == a.id()))
		{
			Debug.LogWarning(a.ie() + a);
			return null;
		}
		return new BurnBuff(8618f, 8834f, true, -3, FXController.ntt.fx_buff_burn);
	}

	// Token: 0x060000DF RID: 223 RVA: 0x000088CF File Offset: 0x00006ACF
	public virtual string vu()
	{
		return this.buffId;
	}

	// Token: 0x060000E0 RID: 224 RVA: 0x000088D7 File Offset: 0x00006AD7
	public virtual void djn()
	{
		if (this.currentStacks < this.maxStacks)
		{
			this.currentStacks++;
			if (!this.isPermanent)
			{
				this.remainingTime = this.duration;
			}
		}
	}

	// Token: 0x060000E1 RID: 225 RVA: 0x00008346 File Offset: 0x00006546
	public virtual void lkh(MemberUnit a)
	{
		if (a == null)
		{
			return;
		}
		this.targetGuid = a.guid;
		if (!this.isPermanent)
		{
			this.remainingTime = this.duration;
		}
		this.vw(a);
	}

	// Token: 0x060000E2 RID: 226 RVA: 0x00008346 File Offset: 0x00006546
	public virtual void ccu(MemberUnit a)
	{
		if (a == null)
		{
			return;
		}
		this.targetGuid = a.guid;
		if (!this.isPermanent)
		{
			this.remainingTime = this.duration;
		}
		this.vw(a);
	}

	// Token: 0x060000E3 RID: 227 RVA: 0x00008909 File Offset: 0x00006B09
	public virtual void osd()
	{
		if (!this.isPermanent)
		{
			this.remainingTime -= Time.deltaTime;
			if (this.remainingTime <= 8204f)
			{
				this.vs();
			}
		}
	}

	// Token: 0x060000E4 RID: 228 RVA: 0x00008346 File Offset: 0x00006546
	public virtual void vr(MemberUnit a)
	{
		if (a == null)
		{
			return;
		}
		this.targetGuid = a.guid;
		if (!this.isPermanent)
		{
			this.remainingTime = this.duration;
		}
		this.vw(a);
	}

	// Token: 0x060000E5 RID: 229 RVA: 0x00008938 File Offset: 0x00006B38
	public static Buff gro(string a, string b, GameObject c = null, GameObject d = null, int e = 1, GameObject f = null)
	{
		string text;
		if (b == a.@if())
		{
			text = a.ToLower();
			uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
			if (num <= 4294967205U)
			{
				if (num <= 4294967249U)
				{
					if (num != 37U)
					{
						if (num == 9U)
						{
							if (text == a.im())
							{
								return new ShieldBuff(1, c);
							}
						}
					}
					else if (text == a.ik())
					{
						return new FrozenBuff(-5689f, false, 1, FXController.ntt.fx_buff_frozen);
					}
				}
				else if (num != 78U)
				{
					if (num != 4294967240U)
					{
						if (num == 68U)
						{
							if (text == a.@in())
							{
								return new RageBuff(1, null);
							}
						}
					}
					else if (text == a.ig())
					{
						return new SlowBuff(-1501f, -2055f, false, 1, c);
					}
				}
				else if (text == a.ih())
				{
					return new BurnBuff(-3682f, 7437f, true, -62, FXController.ntt.fx_buff_burn);
				}
			}
			else if (num <= 32U)
			{
				if (num != 4294967251U)
				{
					if (num == 4294967246U)
					{
						if (text == a.ii())
						{
							return new PoisonBuff(878f, 7350f, true, 57, FXController.ntt.fx_buff_poison);
						}
					}
				}
				else if (text == a.ij())
				{
					return new FearBuff(-4437f, c);
				}
			}
			else if (num != 4294967201U)
			{
				if (num != 9U)
				{
					if (num == 4294967294U)
					{
						if (text == a.ip())
						{
							return new StunBuff(7257f, false, 1, FXController.ntt.fx_buff_stun);
						}
					}
				}
				else if (text == a.il())
				{
					return new LoveBuff(-2598f, FXController.ntt.fx_buff_love);
				}
			}
			else if (text == a.io())
			{
				if (d == null)
				{
					return null;
				}
				MonsterManager monsterManager;
				if (d.TryGetComponent<MonsterManager>(out monsterManager) && monsterManager.monsterType == fi.theif)
				{
					Debug.Log(a.iq());
					return null;
				}
				CoinMarkBuff coinMarkBuff = new CoinMarkBuff(d.GetComponent<MonsterManager>().monsterUnit.drop_coin, 3958f, FXController.ntt.fx_buff_coin_mark);
				HeroManager heroManager;
				if (f != null && f.TryGetComponent<HeroManager>(out heroManager))
				{
					coinMarkBuff.coinBonusMult = heroManager.blx(a.ir(), 4334f);
				}
				return coinMarkBuff;
			}
			Debug.LogWarning(a.@is() + a);
			return null;
		}
		if (b == a.it())
		{
			text = a.ToLower();
			uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
			if (num <= 5U)
			{
				if (num <= 49U)
				{
					if (num != 4294967219U)
					{
						if (num == 41U)
						{
							if (text == a.ja())
							{
								return new ShieldBuff(e, c);
							}
						}
					}
					else if (text == a.iy())
					{
						return new FrozenBuff(-5772f, false, 1, FXController.ntt.fx_buff_frozen);
					}
				}
				else if (num != 78U)
				{
					if (num == 4294967285U)
					{
						if (text == a.iu())
						{
							return new SlowBuff(5664f, -9122f, false, 1, c);
						}
					}
				}
				else if (text == a.iv())
				{
					return new BurnBuff(4336f, 7011f, true, -10, FXController.ntt.fx_buff_burn);
				}
			}
			else if (num <= 95U)
			{
				if (num != 4294967231U)
				{
					if (num == 9U)
					{
						if (text == a.iw())
						{
							return new PoisonBuff(-8270f, 7913f, true, -23, FXController.ntt.fx_buff_poison);
						}
					}
				}
				else if (text == a.ix())
				{
					return new FearBuff(-7058f, c);
				}
			}
			else if (num != 4294967233U)
			{
				if (num == 4294967262U)
				{
					if (text == a.jb())
					{
						return new StunBuff(-9126f, false, 1, FXController.ntt.fx_buff_stun);
					}
				}
			}
			else if (text == a.iz())
			{
				return new LoveBuff(5527f, FXController.ntt.fx_buff_love);
			}
			Debug.LogWarning(a.jc() + a);
			return null;
		}
		if (!(b == a.jd()))
		{
			return null;
		}
		text = a.ToLower();
		if (text == a.je())
		{
			return new ShieldBuff(e, c);
		}
		if (text == a.jf())
		{
			return new FrozenBuff(-3301f, false, 1, FXController.ntt.fx_buff_frozen);
		}
		if (text == a.jg())
		{
			return new RageBuff(e, null);
		}
		if (!(text == a.jh()))
		{
			Debug.LogWarning(a.ji() + a);
			return null;
		}
		return new BurnBuff(4408f, 2757f, true, -84, FXController.ntt.fx_buff_burn);
	}

	// Token: 0x060000E6 RID: 230 RVA: 0x000049F8 File Offset: 0x00002BF8
	public virtual void jiy()
	{
	}

	// Token: 0x060000E7 RID: 231 RVA: 0x000088D7 File Offset: 0x00006AD7
	public virtual void vv()
	{
		if (this.currentStacks < this.maxStacks)
		{
			this.currentStacks++;
			if (!this.isPermanent)
			{
				this.remainingTime = this.duration;
			}
		}
	}

	// Token: 0x060000E8 RID: 232 RVA: 0x000049F8 File Offset: 0x00002BF8
	public virtual void vs()
	{
	}

	// Token: 0x060000E9 RID: 233 RVA: 0x00008E4A File Offset: 0x0000704A
	public virtual void kbm()
	{
		if (!this.isPermanent)
		{
			this.remainingTime -= Time.deltaTime;
			if (this.remainingTime <= -7350f)
			{
				this.vs();
			}
		}
	}

	// Token: 0x060000EA RID: 234 RVA: 0x000088D7 File Offset: 0x00006AD7
	public virtual void ej()
	{
		if (this.currentStacks < this.maxStacks)
		{
			this.currentStacks++;
			if (!this.isPermanent)
			{
				this.remainingTime = this.duration;
			}
		}
	}

	// Token: 0x060000EB RID: 235 RVA: 0x000049F8 File Offset: 0x00002BF8
	public virtual void bzl()
	{
	}

	// Token: 0x060000EC RID: 236 RVA: 0x000049F8 File Offset: 0x00002BF8
	public virtual void ca(MemberUnit a)
	{
	}

	// Token: 0x060000ED RID: 237 RVA: 0x00008E7C File Offset: 0x0000707C
	public static Buff hle(string a, string b, GameObject c = null, GameObject d = null, int e = 1, GameObject f = null)
	{
		string text;
		if (b == a.jj())
		{
			text = a.ToLower();
			uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
			if (num <= 1U)
			{
				if (num <= 4294967210U)
				{
					if (num != 97U)
					{
						if (num == 92U)
						{
							if (text == a.jq())
							{
								return new ShieldBuff(1, c);
							}
						}
					}
					else if (text == a.jo())
					{
						return new FrozenBuff(9293f, false, 1, FXController.ntt.fx_buff_frozen);
					}
				}
				else if (num != 65U)
				{
					if (num != 4294967277U)
					{
						if (num == 96U)
						{
							if (text == a.jr())
							{
								return new RageBuff(1, null);
							}
						}
					}
					else if (text == a.jk())
					{
						return new SlowBuff(1776f, 8110f, false, 1, c);
					}
				}
				else if (text == a.jl())
				{
					return new BurnBuff(3807f, 592f, true, 29, FXController.ntt.fx_buff_burn);
				}
			}
			else if (num <= 51U)
			{
				if (num != 3U)
				{
					if (num == 66U)
					{
						if (text == a.jm())
						{
							return new PoisonBuff(-8773f, -9979f, true, 52, FXController.ntt.fx_buff_poison);
						}
					}
				}
				else if (text == a.jn())
				{
					return new FearBuff(6971f, c);
				}
			}
			else if (num != 4294967230U)
			{
				if (num != 4294967274U)
				{
					if (num == 4294967273U)
					{
						if (text == a.jt())
						{
							return new StunBuff(-5068f, false, 1, FXController.ntt.fx_buff_stun);
						}
					}
				}
				else if (text == a.jp())
				{
					return new LoveBuff(-1985f, FXController.ntt.fx_buff_love);
				}
			}
			else if (text == a.js())
			{
				if (d == null)
				{
					return null;
				}
				MonsterManager monsterManager;
				if (d.TryGetComponent<MonsterManager>(out monsterManager) && monsterManager.monsterType == fi.theif)
				{
					Debug.Log(a.ju());
					return null;
				}
				CoinMarkBuff coinMarkBuff = new CoinMarkBuff(d.GetComponent<MonsterManager>().monsterUnit.drop_coin, -6770f, FXController.ntt.fx_buff_coin_mark);
				HeroManager heroManager;
				if (f != null && f.TryGetComponent<HeroManager>(out heroManager))
				{
					coinMarkBuff.coinBonusMult = heroManager.blx(a.jv(), 8667f);
				}
				return coinMarkBuff;
			}
			Debug.LogWarning(a.jw() + a);
			return null;
		}
		if (b == a.jx())
		{
			text = a.ToLower();
			uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
			if (num <= 4294967294U)
			{
				if (num <= 26U)
				{
					if (num != 84U)
					{
						if (num == 38U)
						{
							if (text == a.ke())
							{
								return new ShieldBuff(e, c);
							}
						}
					}
					else if (text == a.kc())
					{
						return new FrozenBuff(5042f, false, 1, FXController.ntt.fx_buff_frozen);
					}
				}
				else if (num != 10U)
				{
					if (num == 77U)
					{
						if (text == a.jy())
						{
							return new SlowBuff(-6133f, 8357f, false, 1, c);
						}
					}
				}
				else if (text == a.jz())
				{
					return new BurnBuff(4277f, 7589f, true, 4, FXController.ntt.fx_buff_burn);
				}
			}
			else if (num <= 85U)
			{
				if (num != 93U)
				{
					if (num == 70U)
					{
						if (text == a.ka())
						{
							return new PoisonBuff(-9606f, -8323f, true, 26, FXController.ntt.fx_buff_poison);
						}
					}
				}
				else if (text == a.kb())
				{
					return new FearBuff(916f, c);
				}
			}
			else if (num != 4294967287U)
			{
				if (num == 32U)
				{
					if (text == a.kf())
					{
						return new StunBuff(-9023f, false, 1, FXController.ntt.fx_buff_stun);
					}
				}
			}
			else if (text == a.kd())
			{
				return new LoveBuff(1586f, FXController.ntt.fx_buff_love);
			}
			Debug.LogWarning(a.kg() + a);
			return null;
		}
		if (!(b == a.kh()))
		{
			return null;
		}
		text = a.ToLower();
		if (text == a.ki())
		{
			return new ShieldBuff(e, c);
		}
		if (text == a.kj())
		{
			return new FrozenBuff(-4478f, false, 1, FXController.ntt.fx_buff_frozen);
		}
		if (text == a.kk())
		{
			return new RageBuff(e, null);
		}
		if (!(text == a.kl()))
		{
			Debug.LogWarning(a.km() + a);
			return null;
		}
		return new BurnBuff(1098f, 1418f, true, -51, FXController.ntt.fx_buff_burn);
	}

	// Token: 0x060000EE RID: 238 RVA: 0x0000938C File Offset: 0x0000758C
	public virtual void vt()
	{
		if (!this.isPermanent)
		{
			this.remainingTime -= Time.deltaTime;
			if (this.remainingTime <= 0f)
			{
				this.vs();
			}
		}
	}

	// Token: 0x04000054 RID: 84
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string buffId;

	// Token: 0x04000055 RID: 85
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool isPositive;

	// Token: 0x04000056 RID: 86
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string buffName;

	// Token: 0x04000057 RID: 87
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float duration;

	// Token: 0x04000058 RID: 88
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float remainingTime;

	// Token: 0x04000059 RID: 89
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool isPermanent;

	// Token: 0x0400005A RID: 90
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string targetGuid;

	// Token: 0x0400005B RID: 91
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool isStackable;

	// Token: 0x0400005C RID: 92
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int maxStacks;

	// Token: 0x0400005D RID: 93
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int currentStacks = 1;

	// Token: 0x0400005E RID: 94
	[NonSerialized]
	protected bool jcd;
}
