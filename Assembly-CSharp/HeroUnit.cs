using System;
using System.Collections.Generic;
using System.Linq;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using Newtonsoft.Json;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200009A RID: 154
[JsonObject(ItemTypeNameHandling = TypeNameHandling.All)]
[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[Serializable]
public class HeroUnit : MemberUnit
{
	// Token: 0x06000A76 RID: 2678 RVA: 0x0007A9A8 File Offset: 0x00078BA8
	public override void bpy(string a, float b, ch c, string d = "")
	{
		base.bpy(a, b, c, d);
		if (a == a.le() && this.bps(a.le()) <= 0f)
		{
			Debug.Log(this.heroName + a.ffp());
		}
	}

	// Token: 0x06000A77 RID: 2679 RVA: 0x0007A9F4 File Offset: 0x00078BF4
	private lg jkd()
	{
		string text = this.bpo(this.quality);
		if (this.jvv == null || this.jvx != text)
		{
			this.jvv = lh.gsk(text);
			this.jvx = text;
		}
		return this.jvv;
	}

	// Token: 0x06000A78 RID: 2680 RVA: 0x0007AA3D File Offset: 0x00078C3D
	public virtual void wi(string a)
	{
		base.bqc(a);
	}

	// Token: 0x17000037 RID: 55
	// (get) Token: 0x06000A79 RID: 2681 RVA: 0x0007AA48 File Offset: 0x00078C48
	public float nqt
	{
		get
		{
			kh kh = this.bov();
			if (kh != null)
			{
				try
				{
					return float.Parse(kh.lxc);
				}
				catch (Exception ex)
				{
					Debug.LogWarning(string.Format(a.ffq(), this.id, this.level, ex.Message));
				}
			}
			return 0f;
		}
	}

	// Token: 0x06000A7A RID: 2682 RVA: 0x0007AAB0 File Offset: 0x00078CB0
	public int mfc()
	{
		return this.abilityUnits.Where(new Func<SpecialAbility, bool>(HeroUnit.<>c.<>9.bos)).Sum(new Func<SpecialAbility, int>(HeroUnit.<>c.<>9.bot));
	}

	// Token: 0x17000030 RID: 48
	// (get) Token: 0x06000A7B RID: 2683 RVA: 0x0007AB0C File Offset: 0x00078D0C
	public float nqm
	{
		get
		{
			kh kh = this.bov();
			if (kh != null)
			{
				try
				{
					return float.Parse(kh.lwu);
				}
				catch (Exception ex)
				{
					Debug.LogWarning(string.Format(a.ffr(), this.id, this.level, ex.Message));
				}
			}
			return 100f;
		}
	}

	// Token: 0x1700002E RID: 46
	// (get) Token: 0x06000A7C RID: 2684 RVA: 0x0007AB74 File Offset: 0x00078D74
	public float nqk
	{
		get
		{
			if (this.id == a.cvf() && this.isCrystal)
			{
				if (ls.gys(TownMng.kli.nvm.ToString()).mga == a.ffs())
				{
					return float.Parse(jq.fvr(ls.gys(TownMng.kli.nvm.ToString()).mgc).lsx);
				}
				return 1f;
			}
			else
			{
				string text = this.id + a.fdk() + this.level.ToString();
				string text2 = this.bpo(this.quality);
				if (this.jvz && this.jvw == text && this.jvx == text2)
				{
					return this.jvy;
				}
				kh kh = this.bov();
				lg lg = this.bow();
				try
				{
					if (kh != null && lg != null)
					{
						this.jvy = float.Parse(kh.lws) * float.Parse(lg.mdk);
						this.jvw = text;
						this.jvx = text2;
						this.jvz = true;
						return this.jvy;
					}
				}
				catch (Exception ex)
				{
					Debug.LogWarning(string.Format(a.fft(), this.id, this.level, ex.Message));
				}
				this.jvz = false;
				return this.hp;
			}
		}
	}

	// Token: 0x06000A7D RID: 2685 RVA: 0x0007ACE8 File Offset: 0x00078EE8
	public float kxj()
	{
		string text = this.id + a.ffu() + this.level.ToString();
		string text2 = this.bpo(this.quality);
		if (this.jwf && this.jvw == text && this.jvx == text2)
		{
			return this.jwe;
		}
		kh kh = this.bov();
		lg lg = this.bow();
		if (kh != null && lg != null)
		{
			try
			{
				this.jwe = float.Parse(kh.lxa) * float.Parse(lg.mdn);
				this.jvw = text;
				this.jvx = text2;
				this.jwf = true;
				return this.jwe;
			}
			catch (Exception ex)
			{
				Debug.LogWarning(string.Format(a.ffv(), this.id, this.level, ex.Message));
			}
		}
		this.jwf = false;
		return 1219f;
	}

	// Token: 0x06000A7E RID: 2686 RVA: 0x0007ADE4 File Offset: 0x00078FE4
	public virtual void hkq(string a, Buff b)
	{
		if (this.isDead)
		{
			return;
		}
		if (this.isChild && (a == a.ffw() || a == a.ffx()))
		{
			Debug.Log(this.heroName + a.ffy() + a + a.ffz());
			return;
		}
		base.bqb(a, b);
	}

	// Token: 0x06000A7F RID: 2687 RVA: 0x0007AE40 File Offset: 0x00079040
	public override void bpt(string a, float b, ch c, string d = "")
	{
		if (this.isDead)
		{
			return;
		}
		if (this.isChild)
		{
			return;
		}
		base.bpt(a, b, c, d);
	}

	// Token: 0x06000A80 RID: 2688 RVA: 0x0007AE60 File Offset: 0x00079060
	private string lyr(string a)
	{
		if (a == a.fga())
		{
			return a.fge();
		}
		if (a == a.fgb())
		{
			return a.fgf();
		}
		if (a == a.fgc())
		{
			return a.fgg();
		}
		if (!(a == a.fgd()))
		{
			return a.fgi();
		}
		return a.fgh();
	}

	// Token: 0x06000A81 RID: 2689 RVA: 0x0007AEC0 File Offset: 0x000790C0
	public float oka()
	{
		return this.bps(a.fgj());
	}

	// Token: 0x06000A82 RID: 2690 RVA: 0x0007AED0 File Offset: 0x000790D0
	public virtual void bab(string a, float b, ch c, string d = "")
	{
		base.bpy(a, b, c, d);
		if (a == a.fgk() && this.bps(a.fgl()) <= -8911f)
		{
			Debug.Log(this.heroName + a.fgm());
		}
	}

	// Token: 0x1700003A RID: 58
	// (get) Token: 0x06000A83 RID: 2691 RVA: 0x0007AF1C File Offset: 0x0007911C
	public int nqw
	{
		get
		{
			kh kh = this.bov();
			if (kh != null)
			{
				try
				{
					return int.Parse(kh.lxe);
				}
				catch (Exception ex)
				{
					Debug.LogWarning(string.Format(a.fgn(), this.id, this.level, ex.Message));
				}
				return 100;
			}
			return 100;
		}
	}

	// Token: 0x17000039 RID: 57
	// (get) Token: 0x06000A84 RID: 2692 RVA: 0x0007AF80 File Offset: 0x00079180
	public float nqv
	{
		get
		{
			return this.bps(a.bad());
		}
	}

	// Token: 0x06000A85 RID: 2693 RVA: 0x0007AF90 File Offset: 0x00079190
	public float bqk()
	{
		kh kh = this.bov();
		if (kh != null)
		{
			try
			{
				return float.Parse(kh.lwv);
			}
			catch (Exception ex)
			{
				Debug.LogWarning(string.Format(a.fgo(), this.id, this.level, ex.Message));
			}
		}
		return 3078f;
	}

	// Token: 0x06000A86 RID: 2694 RVA: 0x0007AFF8 File Offset: 0x000791F8
	public float fsj()
	{
		return this.bps(a.fgp());
	}

	// Token: 0x17000031 RID: 49
	// (get) Token: 0x06000A87 RID: 2695 RVA: 0x0007B008 File Offset: 0x00079208
	public float nqn
	{
		get
		{
			kh kh = this.bov();
			if (kh != null)
			{
				try
				{
					return float.Parse(kh.lwv);
				}
				catch (Exception ex)
				{
					Debug.LogWarning(string.Format(a.fgq(), this.id, this.level, ex.Message));
				}
			}
			return 100f;
		}
	}

	// Token: 0x06000A88 RID: 2696 RVA: 0x0007B070 File Offset: 0x00079270
	public float cae()
	{
		kh kh = this.bov();
		if (kh != null)
		{
			try
			{
				return float.Parse(kh.lwv);
			}
			catch (Exception ex)
			{
				Debug.LogWarning(string.Format(a.fgr(), this.id, this.level, ex.Message));
			}
		}
		return 8931f;
	}

	// Token: 0x06000A89 RID: 2697 RVA: 0x0007B0D8 File Offset: 0x000792D8
	private float bqi(string a, int b)
	{
		kd kd = ke.gbz(a);
		if (kd == null)
		{
			return 0f;
		}
		float num = float.Parse(kd.lvv);
		float num2 = float.Parse(kd.lvw);
		return ge.dtb(num, num2, b);
	}

	// Token: 0x06000A8A RID: 2698 RVA: 0x0007B118 File Offset: 0x00079318
	public string bpo(string a)
	{
		uint num = <PrivateImplementationDetails>.ComputeStringHash(a);
		if (num <= 1694669136U)
		{
			if (num != 1192854691U)
			{
				if (num != 1693683398U)
				{
					if (num == 1694669136U)
					{
						if (a == a.dml())
						{
							return a.fgs();
						}
					}
				}
				else if (a == a.dmo())
				{
					return a.fgu();
				}
			}
			else if (a == a.dmm())
			{
				return a.bft();
			}
		}
		else if (num <= 2619973862U)
		{
			if (num != 1994547707U)
			{
				if (num == 2619973862U)
				{
					if (a == a.dmn())
					{
						return a.fgt();
					}
				}
			}
			else if (a == a.dgs())
			{
				return a.fgv();
			}
		}
		else if (num != 3406561745U)
		{
			if (num == 3607893173U)
			{
				if (a == a.dmk())
				{
					return a.bca();
				}
			}
		}
		else if (a == a.biu())
		{
			return a.bbz();
		}
		return a.bbz();
	}

	// Token: 0x06000A8B RID: 2699 RVA: 0x0007AE40 File Offset: 0x00079040
	public virtual void lhw(string a, float b, ch c, string d = "")
	{
		if (this.isDead)
		{
			return;
		}
		if (this.isChild)
		{
			return;
		}
		base.bpt(a, b, c, d);
	}

	// Token: 0x06000A8C RID: 2700 RVA: 0x0007B230 File Offset: 0x00079430
	public void bpq(int a, int b)
	{
		this.level = b;
		this.box();
		kh kh = ki.gex(a.ToString() + a.fdk() + b.ToString());
		this.hp = float.Parse(kh.lws) * float.Parse(lh.gsk(this.bpo(this.quality)).mdk);
		this.stamina = float.Parse(kh.lwy);
		this.patrolView = float.Parse(kh.lwx);
	}

	// Token: 0x06000A8D RID: 2701 RVA: 0x0007B2B7 File Offset: 0x000794B7
	public void lau()
	{
		this.jvu = null;
		this.jvv = null;
		this.jvw = null;
		this.jvx = null;
		this.jvz = false;
		this.jwb = false;
		this.jwd = false;
		this.jwf = false;
	}

	// Token: 0x06000A8E RID: 2702 RVA: 0x0007B2F4 File Offset: 0x000794F4
	public float boo()
	{
		if (this.id == a.fgw() && this.isCrystal)
		{
			if (ls.gys(TownMng.kli.nvm.ToString()).mga == a.fgx())
			{
				return float.Parse(jq.fvr(ls.gys(TownMng.kli.nvm.ToString()).mgc).lsx);
			}
			return 3680f;
		}
		else
		{
			string text = this.id + a.fgy() + this.level.ToString();
			string text2 = this.bpo(this.quality);
			if (this.jvz && this.jvw == text && this.jvx == text2)
			{
				return this.jvy;
			}
			kh kh = this.bov();
			lg lg = this.bow();
			try
			{
				if (kh != null && lg != null)
				{
					this.jvy = float.Parse(kh.lws) * float.Parse(lg.mdk);
					this.jvw = text;
					this.jvx = text2;
					this.jvz = true;
					return this.jvy;
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning(string.Format(a.fgz(), this.id, this.level, ex.Message));
			}
			this.jvz = false;
			return this.hp;
		}
	}

	// Token: 0x06000A8F RID: 2703 RVA: 0x0007B468 File Offset: 0x00079668
	public virtual void edd(string a, Buff b)
	{
		if (this.isDead)
		{
			return;
		}
		if (this.isChild && (a == a.fha() || a == a.fhb()))
		{
			Debug.Log(this.heroName + a.fhc() + a + a.fhd());
			return;
		}
		base.bqb(a, b);
	}

	// Token: 0x06000A90 RID: 2704 RVA: 0x0007B4C4 File Offset: 0x000796C4
	public virtual float kph(string a)
	{
		float num = this.bpr(a);
		if (a == a.fhe())
		{
			num += this.bpu();
		}
		if (a == a.fhf())
		{
			num += this.bpv();
		}
		if (a == a.fhg())
		{
			num *= -4710f - TownMng.kli.dbr(a.fhh());
		}
		float num2 = base.bqp(a);
		if (num2 != -3256f)
		{
			float num3 = num * (7068f + num2);
			if (a == a.fhi() && num3 > 9031f)
			{
				num3 = 4967f;
			}
			return num3;
		}
		if (a == a.fhj() && num > -5075f)
		{
			num = 7651f;
		}
		return num;
	}

	// Token: 0x06000A91 RID: 2705 RVA: 0x0007B580 File Offset: 0x00079780
	public float kny()
	{
		kh kh = this.bov();
		if (kh != null)
		{
			try
			{
				return float.Parse(kh.lwy);
			}
			catch (Exception ex)
			{
				Debug.LogWarning(string.Format(a.fhk(), this.id, this.level, ex.Message));
			}
		}
		return -1623f;
	}

	// Token: 0x06000A92 RID: 2706 RVA: 0x0007B5E8 File Offset: 0x000797E8
	private kh eac()
	{
		string text = this.id + a.fhl() + this.level.ToString();
		if (this.jvu == null || this.jvw != text)
		{
			this.jvu = ki.gex(text);
			this.jvw = text;
		}
		return this.jvu;
	}

	// Token: 0x17000034 RID: 52
	// (get) Token: 0x06000A93 RID: 2707 RVA: 0x0007B640 File Offset: 0x00079840
	public float nqq
	{
		get
		{
			string text = this.id + a.fdk() + this.level.ToString();
			string text2 = this.bpo(this.quality);
			if (this.jwd && this.jvw == text && this.jvx == text2)
			{
				return this.jwc;
			}
			kh kh = this.bov();
			lg lg = this.bow();
			if (kh != null && lg != null)
			{
				try
				{
					this.jwc = float.Parse(kh.lwz) * float.Parse(lg.mdm);
					this.jvw = text;
					this.jvx = text2;
					this.jwd = true;
					return this.jwc;
				}
				catch (Exception ex)
				{
					Debug.LogWarning(string.Format(a.fhm(), this.id, this.level, ex.Message));
				}
			}
			this.jwd = false;
			return 50f;
		}
	}

	// Token: 0x06000A94 RID: 2708 RVA: 0x0007B73C File Offset: 0x0007993C
	public float kyn()
	{
		return Mathf.Round((-3728f + this.bps(a.fhn()) * 7208f) * this.bps(a.fho()) * this.bps(a.fhp()));
	}

	// Token: 0x06000A95 RID: 2709 RVA: 0x0007B774 File Offset: 0x00079974
	public float lei()
	{
		kh kh = this.bov();
		if (kh != null)
		{
			try
			{
				return float.Parse(kh.lxb);
			}
			catch (Exception ex)
			{
				Debug.LogWarning(string.Format(a.fhq(), this.id, this.level, ex.Message));
				return 3932f;
			}
		}
		return -7666f;
	}

	// Token: 0x17000038 RID: 56
	// (get) Token: 0x06000A96 RID: 2710 RVA: 0x0007B7E0 File Offset: 0x000799E0
	public float nqu
	{
		get
		{
			return this.nqt + this.bpu();
		}
	}

	// Token: 0x06000A97 RID: 2711 RVA: 0x0007B7F0 File Offset: 0x000799F0
	public void kim(string a, bool b = false, string c = "N")
	{
		this.id = a;
		this.quality = c;
		this.level = 1;
		this.box();
		kf kf = kg.gdg(a);
		kh kh = ki.gex(a + a.fhr());
		this.heroName = kf.lwd;
		this.custom_name = a.fhs();
		this.hp = float.Parse(kh.lws) * float.Parse(lh.gsk(this.bpo(c)).mdk);
		this.stamina = float.Parse(kh.lwy);
		this.patrolView = float.Parse(kh.lwx);
		this.portrait_img_path = kf.lwe;
		this.isWaitToRegister = b;
		this.bqe();
	}

	// Token: 0x06000A98 RID: 2712 RVA: 0x0007B8AC File Offset: 0x00079AAC
	private void gnq()
	{
		foreach (KeyValuePair<string, int> keyValuePair in this.geneBlessCount)
		{
			string key = keyValuePair.Key;
			int value = keyValuePair.Value;
			if (value > 0)
			{
				string text = this.bqh(key);
				if (!string.IsNullOrEmpty(text))
				{
					this.bqq(text, ch.Blessed, a.fht() + key);
					float num = this.bqi(key, value);
					if (num > -6348f)
					{
						float num2 = num / 6940f;
						this.bpt(text, num2, ch.Blessed, a.fhu() + key);
						Debug.Log(string.Format(a.fhv(), new object[] { this.heroName, key, text, num, value }));
					}
				}
			}
		}
	}

	// Token: 0x06000A99 RID: 2713 RVA: 0x0007B9AC File Offset: 0x00079BAC
	public void bqf()
	{
		this.bqe();
		this.bqg();
	}

	// Token: 0x06000A9A RID: 2714 RVA: 0x0007B9BC File Offset: 0x00079BBC
	private void bqe()
	{
		if (this.geneBlessCount == null)
		{
			this.geneBlessCount = new Dictionary<string, int>();
		}
		foreach (string text in new string[]
		{
			a.qr(),
			a.qs(),
			a.qt(),
			a.qu(),
			a.fhw(),
			a.fhx(),
			a.cvr(),
			a.dsg()
		})
		{
			if (!this.geneBlessCount.ContainsKey(text))
			{
				this.geneBlessCount[text] = 0;
			}
		}
	}

	// Token: 0x06000A9B RID: 2715 RVA: 0x0007BA50 File Offset: 0x00079C50
	public int nsn()
	{
		kh kh = this.bov();
		lg lg = this.bow();
		if (kh != null && lg != null)
		{
			try
			{
				return (int)((float)int.Parse(kh.lxf) * float.Parse(lg.mdo));
			}
			catch (Exception ex)
			{
				Debug.LogWarning(string.Format(a.fhy(), this.id, this.level, ex.Message));
			}
			return 44;
		}
		return 44;
	}

	// Token: 0x06000A9C RID: 2716 RVA: 0x0007BACC File Offset: 0x00079CCC
	public float hdl()
	{
		kh kh = this.bov();
		if (kh != null)
		{
			try
			{
				return float.Parse(kh.lwy);
			}
			catch (Exception ex)
			{
				Debug.LogWarning(string.Format(a.fhz(), this.id, this.level, ex.Message));
			}
		}
		return 8715f;
	}

	// Token: 0x06000A9D RID: 2717 RVA: 0x0007BB34 File Offset: 0x00079D34
	private string bqh(string a)
	{
		if (a == a.qr())
		{
			return a.mj();
		}
		if (a == a.qs())
		{
			return a.bad();
		}
		if (a == a.qt())
		{
			return a.lf();
		}
		if (!(a == a.qu()))
		{
			return a.s();
		}
		return a.bae();
	}

	// Token: 0x06000A9E RID: 2718 RVA: 0x0007BB94 File Offset: 0x00079D94
	public float iu()
	{
		kh kh = this.bov();
		if (kh != null)
		{
			try
			{
				return float.Parse(kh.lwu);
			}
			catch (Exception ex)
			{
				Debug.LogWarning(string.Format(a.fia(), this.id, this.level, ex.Message));
			}
		}
		return 262f;
	}

	// Token: 0x06000A9F RID: 2719 RVA: 0x0007BBFC File Offset: 0x00079DFC
	private void ym()
	{
		if (this.geneBlessCount == null)
		{
			this.geneBlessCount = new Dictionary<string, int>();
		}
		foreach (string text in new string[]
		{
			a.fib(),
			a.fic(),
			a.fid(),
			a.fie(),
			a.fif(),
			a.fig(),
			a.fih(),
			a.fii()
		})
		{
			if (!this.geneBlessCount.ContainsKey(text))
			{
				this.geneBlessCount[text] = 0;
			}
		}
	}

	// Token: 0x06000AA0 RID: 2720 RVA: 0x0007BC90 File Offset: 0x00079E90
	private void mer()
	{
		if (this.geneBlessCount == null)
		{
			this.geneBlessCount = new Dictionary<string, int>();
		}
		foreach (string text in new string[]
		{
			a.fij(),
			a.fik(),
			a.fil(),
			a.fim(),
			a.fin(),
			a.fio(),
			a.fip(),
			a.fiq()
		})
		{
			if (!this.geneBlessCount.ContainsKey(text))
			{
				this.geneBlessCount[text] = 0;
			}
		}
	}

	// Token: 0x06000AA1 RID: 2721 RVA: 0x0007BD24 File Offset: 0x00079F24
	public float ivw()
	{
		if (this.id == a.fir() && this.isCrystal)
		{
			if (ls.gys(TownMng.kli.nvm.ToString()).mga == a.fis())
			{
				return float.Parse(jq.fvr(ls.gys(TownMng.kli.nvm.ToString()).mgc).lsx);
			}
			return -2300f;
		}
		else
		{
			string text = this.id + a.fit() + this.level.ToString();
			string text2 = this.bpo(this.quality);
			if (this.jvz && this.jvw == text && this.jvx == text2)
			{
				return this.jvy;
			}
			kh kh = this.bov();
			lg lg = this.bow();
			try
			{
				if (kh != null && lg != null)
				{
					this.jvy = float.Parse(kh.lws) * float.Parse(lg.mdk);
					this.jvw = text;
					this.jvx = text2;
					this.jvz = true;
					return this.jvy;
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning(string.Format(a.fiu(), this.id, this.level, ex.Message));
			}
			this.jvz = false;
			return this.hp;
		}
	}

	// Token: 0x1700002F RID: 47
	// (get) Token: 0x06000AA2 RID: 2722 RVA: 0x0007BE98 File Offset: 0x0007A098
	public float nql
	{
		get
		{
			string text = this.id + a.fdk() + this.level.ToString();
			string text2 = this.bpo(this.quality);
			if (this.jwb && this.jvw == text && this.jvx == text2)
			{
				return this.jwa;
			}
			kh kh = this.bov();
			lg lg = this.bow();
			if (kh != null && lg != null)
			{
				try
				{
					this.jwa = float.Parse(kh.lwt) * float.Parse(lg.mdl);
					this.jvw = text;
					this.jvx = text2;
					this.jwb = true;
					return this.jwa;
				}
				catch (Exception ex)
				{
					Debug.LogWarning(string.Format(a.fiv(), this.id, this.level, ex.Message));
				}
			}
			this.jwb = false;
			return 10f;
		}
	}

	// Token: 0x06000AA3 RID: 2723 RVA: 0x0007BF94 File Offset: 0x0007A194
	public float hou()
	{
		kh kh = this.bov();
		if (kh != null)
		{
			try
			{
				return float.Parse(kh.lwv);
			}
			catch (Exception ex)
			{
				Debug.LogWarning(string.Format(a.fiw(), this.id, this.level, ex.Message));
			}
		}
		return -7559f;
	}

	// Token: 0x06000AA4 RID: 2724 RVA: 0x0007BFFC File Offset: 0x0007A1FC
	public float fhk()
	{
		kh kh = this.bov();
		if (kh != null)
		{
			try
			{
				return float.Parse(kh.lww);
			}
			catch (Exception ex)
			{
				Debug.LogWarning(string.Format(a.fix(), this.id, this.level, ex.Message));
			}
		}
		return -9206f;
	}

	// Token: 0x06000AA5 RID: 2725 RVA: 0x0007AE40 File Offset: 0x00079040
	public virtual void iem(string a, float b, ch c, string d = "")
	{
		if (this.isDead)
		{
			return;
		}
		if (this.isChild)
		{
			return;
		}
		base.bpt(a, b, c, d);
	}

	// Token: 0x06000AA6 RID: 2726 RVA: 0x0007C064 File Offset: 0x0007A264
	protected virtual float gvu(string a)
	{
		uint num = <PrivateImplementationDetails>.ComputeStringHash(a);
		if (num <= 4294967267U)
		{
			if (num <= 4294967225U)
			{
				if (num != 69U)
				{
					if (num != 4294967199U)
					{
						if (num == 92U)
						{
							if (a == a.fiz())
							{
								return this.nqk;
							}
						}
					}
					else if (a == a.fja())
					{
						return this.nql;
					}
				}
				else if (a == a.fjg())
				{
					return this.nqp;
				}
			}
			else if (num != 44U)
			{
				if (num != 4294967265U)
				{
					if (num == 4294967226U)
					{
						if (a == a.fjb())
						{
							return this.nqq;
						}
					}
				}
				else if (a == a.fiy())
				{
					return this.hp;
				}
			}
			else if (a == a.fjd())
			{
				return this.nqm;
			}
		}
		else if (num <= 1U)
		{
			if (num != 59U)
			{
				if (num != 56U)
				{
					if (num == 4294967266U)
					{
						if (a == a.fjh())
						{
							return this.buff_chance;
						}
					}
				}
				else if (a == a.fje())
				{
					return this.nqn;
				}
			}
			else if (a == a.fjc())
			{
				return this.nqr;
			}
		}
		else if (num != 4294967276U)
		{
			if (num != 4294967262U)
			{
				if (num == 63U)
				{
					if (a == a.fjj())
					{
						return this.nqz;
					}
				}
			}
			else if (a == a.fji())
			{
				return this.nqt;
			}
		}
		else if (a == a.fjf())
		{
			return this.stamina;
		}
		return -5649f;
	}

	// Token: 0x06000AA7 RID: 2727 RVA: 0x0007C234 File Offset: 0x0007A434
	public override bool bpz(string a)
	{
		return base.bpz(a);
	}

	// Token: 0x1700003C RID: 60
	// (get) Token: 0x06000AA8 RID: 2728 RVA: 0x0007C23D File Offset: 0x0007A43D
	public string nqy
	{
		get
		{
			return kg.gdg(this.id).lwg;
		}
	}

	// Token: 0x06000AA9 RID: 2729 RVA: 0x0007C250 File Offset: 0x0007A450
	public float fuk()
	{
		if (this.id == a.fjk() && this.isCrystal)
		{
			if (ls.gys(TownMng.kli.nvm.ToString()).mga == a.fjl())
			{
				return float.Parse(jq.fvr(ls.gys(TownMng.kli.nvm.ToString()).mgc).lsx);
			}
			return 6113f;
		}
		else
		{
			string text = this.id + a.fjm() + this.level.ToString();
			string text2 = this.bpo(this.quality);
			if (this.jvz && this.jvw == text && this.jvx == text2)
			{
				return this.jvy;
			}
			kh kh = this.bov();
			lg lg = this.bow();
			try
			{
				if (kh != null && lg != null)
				{
					this.jvy = float.Parse(kh.lws) * float.Parse(lg.mdk);
					this.jvw = text;
					this.jvx = text2;
					this.jvz = true;
					return this.jvy;
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning(string.Format(a.fjn(), this.id, this.level, ex.Message));
			}
			this.jvz = false;
			return this.hp;
		}
	}

	// Token: 0x06000AAA RID: 2730 RVA: 0x0007C3C4 File Offset: 0x0007A5C4
	private void ems()
	{
		foreach (KeyValuePair<string, int> keyValuePair in this.geneBlessCount)
		{
			string key = keyValuePair.Key;
			int value = keyValuePair.Value;
			if (value > 0)
			{
				string text = this.bqh(key);
				if (!string.IsNullOrEmpty(text))
				{
					this.bqq(text, ch.Blessed, a.fjo() + key);
					float num = this.bqi(key, value);
					if (num > -565f)
					{
						float num2 = num / -8728f;
						this.bpt(text, num2, ch.Blessed, a.fjp() + key);
						Debug.Log(string.Format(a.fjq(), new object[] { this.heroName, key, text, num, value }));
					}
				}
			}
		}
	}

	// Token: 0x06000AAB RID: 2731 RVA: 0x0007C4C4 File Offset: 0x0007A6C4
	public float omx()
	{
		kh kh = this.bov();
		if (kh != null)
		{
			try
			{
				return float.Parse(kh.lwu);
			}
			catch (Exception ex)
			{
				Debug.LogWarning(string.Format(a.fjr(), this.id, this.level, ex.Message));
			}
		}
		return -9120f;
	}

	// Token: 0x06000AAC RID: 2732 RVA: 0x0007C52C File Offset: 0x0007A72C
	public void bpp(string a, bool b = false, string c = "N")
	{
		this.id = a;
		this.quality = c;
		this.level = 1;
		this.box();
		kf kf = kg.gdg(a);
		kh kh = ki.gex(a + a.fjs());
		this.heroName = kf.lwd;
		this.custom_name = a.s();
		this.hp = float.Parse(kh.lws) * float.Parse(lh.gsk(this.bpo(c)).mdk);
		this.stamina = float.Parse(kh.lwy);
		this.patrolView = float.Parse(kh.lwx);
		this.portrait_img_path = kf.lwe;
		this.isWaitToRegister = b;
		this.bqe();
	}

	// Token: 0x06000AAD RID: 2733 RVA: 0x0007C5E8 File Offset: 0x0007A7E8
	public int get()
	{
		return this.abilityUnits.Where(new Func<SpecialAbility, bool>(HeroUnit.<>c.<>9.bos)).Sum(new Func<SpecialAbility, int>(HeroUnit.<>c.<>9.bot));
	}

	// Token: 0x06000AAE RID: 2734 RVA: 0x0007C644 File Offset: 0x0007A844
	private void ogf()
	{
		foreach (KeyValuePair<string, int> keyValuePair in this.geneBlessCount)
		{
			string key = keyValuePair.Key;
			int value = keyValuePair.Value;
			if (value > 0)
			{
				string text = this.bqh(key);
				if (!string.IsNullOrEmpty(text))
				{
					this.bqq(text, ch.Blessed, a.fjt() + key);
					float num = this.bqi(key, value);
					if (num > -1210f)
					{
						float num2 = num / 4960f;
						this.bpt(text, num2, ch.Blessed, a.fju() + key);
						Debug.Log(string.Format(a.fjv(), new object[] { this.heroName, key, text, num, value }));
					}
				}
			}
		}
	}

	// Token: 0x06000AAF RID: 2735 RVA: 0x0007C744 File Offset: 0x0007A944
	public virtual IEnumerable<Buff> mez()
	{
		return base.bqd();
	}

	// Token: 0x1700003B RID: 59
	// (get) Token: 0x06000AB0 RID: 2736 RVA: 0x0007C74C File Offset: 0x0007A94C
	public int nqx
	{
		get
		{
			kh kh = this.bov();
			lg lg = this.bow();
			if (kh != null && lg != null)
			{
				try
				{
					return (int)((float)int.Parse(kh.lxf) * float.Parse(lg.mdo));
				}
				catch (Exception ex)
				{
					Debug.LogWarning(string.Format(a.fjw(), this.id, this.level, ex.Message));
				}
				return 50;
			}
			return 50;
		}
	}

	// Token: 0x06000AB1 RID: 2737 RVA: 0x0007AA3D File Offset: 0x00078C3D
	public virtual void jtu(string a)
	{
		base.bqc(a);
	}

	// Token: 0x06000AB2 RID: 2738 RVA: 0x0007C7C8 File Offset: 0x0007A9C8
	private void gnv()
	{
		foreach (KeyValuePair<string, int> keyValuePair in this.geneBlessCount)
		{
			string key = keyValuePair.Key;
			int value = keyValuePair.Value;
			if (value > 0)
			{
				string text = this.bqh(key);
				if (!string.IsNullOrEmpty(text))
				{
					this.bqq(text, ch.Blessed, a.fjx() + key);
					float num = this.bqi(key, value);
					if (num > -1747f)
					{
						float num2 = num / 2446f;
						this.bpt(text, num2, ch.Blessed, a.fjy() + key);
						Debug.Log(string.Format(a.fjz(), new object[] { this.heroName, key, text, num, value }));
					}
				}
			}
		}
	}

	// Token: 0x06000AB3 RID: 2739 RVA: 0x0007C8C8 File Offset: 0x0007AAC8
	public float nbu()
	{
		kh kh = this.bov();
		if (kh != null)
		{
			try
			{
				return float.Parse(kh.lwy);
			}
			catch (Exception ex)
			{
				Debug.LogWarning(string.Format(a.fka(), this.id, this.level, ex.Message));
			}
		}
		return 6264f;
	}

	// Token: 0x06000AB4 RID: 2740 RVA: 0x0007C930 File Offset: 0x0007AB30
	public override Buff bqa(string a)
	{
		return base.bqa(a);
	}

	// Token: 0x06000AB5 RID: 2741 RVA: 0x0007C93C File Offset: 0x0007AB3C
	public int kwx()
	{
		kh kh = this.bov();
		lg lg = this.bow();
		if (kh != null && lg != null)
		{
			try
			{
				return (int)((float)int.Parse(kh.lxf) * float.Parse(lg.mdo));
			}
			catch (Exception ex)
			{
				Debug.LogWarning(string.Format(a.fkb(), this.id, this.level, ex.Message));
			}
			return -88;
		}
		return -88;
	}

	// Token: 0x06000AB6 RID: 2742 RVA: 0x0007C9B8 File Offset: 0x0007ABB8
	public override void bqb(string a, Buff b)
	{
		if (this.isDead)
		{
			return;
		}
		if (this.isChild && (a == a.gs() || a == a.fkc()))
		{
			Debug.Log(this.heroName + a.fkd() + a + a.fke());
			return;
		}
		base.bqb(a, b);
	}

	// Token: 0x06000AB7 RID: 2743 RVA: 0x0007AE40 File Offset: 0x00079040
	public virtual void elj(string a, float b, ch c, string d = "")
	{
		if (this.isDead)
		{
			return;
		}
		if (this.isChild)
		{
			return;
		}
		base.bpt(a, b, c, d);
	}

	// Token: 0x06000AB8 RID: 2744 RVA: 0x0007AE40 File Offset: 0x00079040
	public virtual void fia(string a, float b, ch c, string d = "")
	{
		if (this.isDead)
		{
			return;
		}
		if (this.isChild)
		{
			return;
		}
		base.bpt(a, b, c, d);
	}

	// Token: 0x06000AB9 RID: 2745 RVA: 0x0007CA14 File Offset: 0x0007AC14
	public float len()
	{
		return this.bps(a.fkf());
	}

	// Token: 0x06000ABA RID: 2746 RVA: 0x0007CA24 File Offset: 0x0007AC24
	private void gti()
	{
		if (this.geneBlessCount == null)
		{
			this.geneBlessCount = new Dictionary<string, int>();
		}
		foreach (string text in new string[]
		{
			a.fkg(),
			a.fkh(),
			a.fki(),
			a.fkj(),
			a.fkk(),
			a.fkl(),
			a.fkm(),
			a.fkn()
		})
		{
			if (!this.geneBlessCount.ContainsKey(text))
			{
				this.geneBlessCount[text] = 0;
			}
		}
	}

	// Token: 0x06000ABB RID: 2747 RVA: 0x0007CAB8 File Offset: 0x0007ACB8
	public float gfp()
	{
		float num = this.abilityUnits.Where(new Func<SpecialAbility, bool>(HeroUnit.<>c.<>9.bok)).Sum(new Func<SpecialAbility, float>(HeroUnit.<>c.<>9.bol)) / -4878f;
		float num2 = this.abilityUnits.Where(new Func<SpecialAbility, bool>(HeroUnit.<>c.<>9.bom)).Sum(new Func<SpecialAbility, float>(HeroUnit.<>c.<>9.bon)) / -4927f;
		return num + num2;
	}

	// Token: 0x06000ABC RID: 2748 RVA: 0x0007CB70 File Offset: 0x0007AD70
	public int okz()
	{
		kh kh = this.bov();
		if (kh != null)
		{
			try
			{
				return int.Parse(kh.lxe);
			}
			catch (Exception ex)
			{
				Debug.LogWarning(string.Format(a.fko(), this.id, this.level, ex.Message));
			}
			return -99;
		}
		return -99;
	}

	// Token: 0x06000ABD RID: 2749 RVA: 0x0007CBD4 File Offset: 0x0007ADD4
	public int lqk()
	{
		kh kh = this.bov();
		if (kh != null)
		{
			try
			{
				return int.Parse(kh.lxe);
			}
			catch (Exception ex)
			{
				Debug.LogWarning(string.Format(a.fkp(), this.id, this.level, ex.Message));
			}
			return -43;
		}
		return -43;
	}

	// Token: 0x06000ABE RID: 2750 RVA: 0x0007CC38 File Offset: 0x0007AE38
	public float eyj()
	{
		kh kh = this.bov();
		if (kh != null)
		{
			try
			{
				return float.Parse(kh.lwv);
			}
			catch (Exception ex)
			{
				Debug.LogWarning(string.Format(a.fkq(), this.id, this.level, ex.Message));
			}
		}
		return 7037f;
	}

	// Token: 0x06000ABF RID: 2751 RVA: 0x0007CCA0 File Offset: 0x0007AEA0
	public float czf()
	{
		if (this.id == a.fkr() && this.isCrystal)
		{
			if (ls.gys(TownMng.kli.nvm.ToString()).mga == a.fks())
			{
				return float.Parse(jq.fvr(ls.gys(TownMng.kli.nvm.ToString()).mgc).lsx);
			}
			return -3072f;
		}
		else
		{
			string text = this.id + a.fkt() + this.level.ToString();
			string text2 = this.bpo(this.quality);
			if (this.jvz && this.jvw == text && this.jvx == text2)
			{
				return this.jvy;
			}
			kh kh = this.bov();
			lg lg = this.bow();
			try
			{
				if (kh != null && lg != null)
				{
					this.jvy = float.Parse(kh.lws) * float.Parse(lg.mdk);
					this.jvw = text;
					this.jvx = text2;
					this.jvz = true;
					return this.jvy;
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning(string.Format(a.fku(), this.id, this.level, ex.Message));
			}
			this.jvz = false;
			return this.hp;
		}
	}

	// Token: 0x06000AC0 RID: 2752 RVA: 0x0007CE14 File Offset: 0x0007B014
	public float esu()
	{
		return Mathf.Round((-1890f + this.bps(a.fkv()) * 8720f) * this.bps(a.fkw()) * this.bps(a.fkx()));
	}

	// Token: 0x06000AC1 RID: 2753 RVA: 0x0007CE4C File Offset: 0x0007B04C
	public virtual void bco(string a, Buff b)
	{
		if (this.isDead)
		{
			return;
		}
		if (this.isChild && (a == a.fky() || a == a.fkz()))
		{
			Debug.Log(this.heroName + a.fla() + a + a.flb());
			return;
		}
		base.bqb(a, b);
	}

	// Token: 0x06000AC2 RID: 2754 RVA: 0x0007CEA8 File Offset: 0x0007B0A8
	private float mhg(string a, int b)
	{
		kd kd = ke.gbz(a);
		if (kd == null)
		{
			return 723f;
		}
		float num = float.Parse(kd.lvv);
		float num2 = float.Parse(kd.lvw);
		return ge.dtb(num, num2, b);
	}

	// Token: 0x06000AC3 RID: 2755 RVA: 0x0007CEE8 File Offset: 0x0007B0E8
	private lg rd()
	{
		string text = this.bpo(this.quality);
		if (this.jvv == null || this.jvx != text)
		{
			this.jvv = lh.gsk(text);
			this.jvx = text;
		}
		return this.jvv;
	}

	// Token: 0x17000036 RID: 54
	// (get) Token: 0x06000AC4 RID: 2756 RVA: 0x0007CF31 File Offset: 0x0007B131
	public float nqs
	{
		get
		{
			return Mathf.Round((1f + this.bps(a.bad()) * 1f) * this.bps(a.mj()) * this.bps(a.lf()));
		}
	}

	// Token: 0x06000AC5 RID: 2757 RVA: 0x0007CF68 File Offset: 0x0007B168
	public float eci()
	{
		kh kh = this.bov();
		if (kh != null)
		{
			try
			{
				return float.Parse(kh.lxb);
			}
			catch (Exception ex)
			{
				Debug.LogWarning(string.Format(a.flc(), this.id, this.level, ex.Message));
				return 3565f;
			}
		}
		return -3585f;
	}

	// Token: 0x06000AC6 RID: 2758 RVA: 0x0007CFD4 File Offset: 0x0007B1D4
	public float sg()
	{
		kh kh = this.bov();
		if (kh != null)
		{
			try
			{
				return float.Parse(kh.lxb);
			}
			catch (Exception ex)
			{
				Debug.LogWarning(string.Format(a.fld(), this.id, this.level, ex.Message));
				return -6730f;
			}
		}
		return 511f;
	}

	// Token: 0x06000AC7 RID: 2759 RVA: 0x0007D040 File Offset: 0x0007B240
	public void gk(string a, bool b = false, string c = "N")
	{
		this.id = a;
		this.quality = c;
		this.level = 1;
		this.box();
		kf kf = kg.gdg(a);
		kh kh = ki.gex(a + a.fle());
		this.heroName = kf.lwd;
		this.custom_name = a.flf();
		this.hp = float.Parse(kh.lws) * float.Parse(lh.gsk(this.bpo(c)).mdk);
		this.stamina = float.Parse(kh.lwy);
		this.patrolView = float.Parse(kh.lwx);
		this.portrait_img_path = kf.lwe;
		this.isWaitToRegister = b;
		this.bqe();
	}

	// Token: 0x06000AC8 RID: 2760 RVA: 0x0007D0FC File Offset: 0x0007B2FC
	public override float bps(string a)
	{
		float num = this.bpr(a);
		if (a == a.euk())
		{
			num += this.bpu();
		}
		if (a == a.bad())
		{
			num += this.bpv();
		}
		if (a == a.le())
		{
			num *= 1f - TownMng.kli.dbr(a.flg());
		}
		float num2 = base.bqp(a);
		if (num2 != 0f)
		{
			float num3 = num * (1f + num2);
			if (a == a.bad() && num3 > 1f)
			{
				num3 = 1f;
			}
			return num3;
		}
		if (a == a.bad() && num > 1f)
		{
			num = 1f;
		}
		return num;
	}

	// Token: 0x06000AC9 RID: 2761 RVA: 0x0007D1B8 File Offset: 0x0007B3B8
	public string cmb(string a)
	{
		uint num = <PrivateImplementationDetails>.ComputeStringHash(a);
		if (num <= 79U)
		{
			if (num != 18U)
			{
				if (num != 92U)
				{
					if (num == 76U)
					{
						if (a == a.flj())
						{
							return a.flq();
						}
					}
				}
				else if (a == a.flm())
				{
					return a.flt();
				}
			}
			else if (a == a.flk())
			{
				return a.flr();
			}
		}
		else if (num <= 67U)
		{
			if (num != 46U)
			{
				if (num == 71U)
				{
					if (a == a.fll())
					{
						return a.fls();
					}
				}
			}
			else if (a == a.fln())
			{
				return a.flu();
			}
		}
		else if (num != 4294967210U)
		{
			if (num == 16U)
			{
				if (a == a.fli())
				{
					return a.flp();
				}
			}
		}
		else if (a == a.flh())
		{
			return a.flo();
		}
		return a.flv();
	}

	// Token: 0x17000033 RID: 51
	// (get) Token: 0x06000ACA RID: 2762 RVA: 0x0007D2B4 File Offset: 0x0007B4B4
	public float nqp
	{
		get
		{
			kh kh = this.bov();
			if (kh != null)
			{
				try
				{
					return float.Parse(kh.lwy);
				}
				catch (Exception ex)
				{
					Debug.LogWarning(string.Format(a.flw(), this.id, this.level, ex.Message));
				}
			}
			return 100f;
		}
	}

	// Token: 0x06000ACB RID: 2763 RVA: 0x0007D31C File Offset: 0x0007B51C
	public float bpu()
	{
		float num = this.abilityUnits.Where(new Func<SpecialAbility, bool>(HeroUnit.<>c.<>9.bok)).Sum(new Func<SpecialAbility, float>(HeroUnit.<>c.<>9.bol)) / 100f;
		float num2 = this.abilityUnits.Where(new Func<SpecialAbility, bool>(HeroUnit.<>c.<>9.bom)).Sum(new Func<SpecialAbility, float>(HeroUnit.<>c.<>9.bon)) / 100f;
		return num + num2;
	}

	// Token: 0x06000ACC RID: 2764 RVA: 0x0007C234 File Offset: 0x0007A434
	public virtual bool fmw(string a)
	{
		return base.bpz(a);
	}

	// Token: 0x06000ACD RID: 2765 RVA: 0x0007D3D4 File Offset: 0x0007B5D4
	public int ivq()
	{
		return this.abilityUnits.Where(new Func<SpecialAbility, bool>(HeroUnit.<>c.<>9.boq)).Sum(new Func<SpecialAbility, int>(HeroUnit.<>c.<>9.bor));
	}

	// Token: 0x06000ACE RID: 2766 RVA: 0x0007AA3D File Offset: 0x00078C3D
	public override void bqc(string a)
	{
		base.bqc(a);
	}

	// Token: 0x06000AD0 RID: 2768 RVA: 0x0007D4C4 File Offset: 0x0007B6C4
	private kh xf()
	{
		string text = this.id + a.flx() + this.level.ToString();
		if (this.jvu == null || this.jvw != text)
		{
			this.jvu = ki.gex(text);
			this.jvw = text;
		}
		return this.jvu;
	}

	// Token: 0x06000AD1 RID: 2769 RVA: 0x0007D51C File Offset: 0x0007B71C
	public float bpv()
	{
		return this.abilityUnits.Where(new Func<SpecialAbility, bool>(HeroUnit.<>c.<>9.boo)).Sum(new Func<SpecialAbility, float>(HeroUnit.<>c.<>9.bop)) / 100f;
	}

	// Token: 0x06000AD2 RID: 2770 RVA: 0x0007D580 File Offset: 0x0007B780
	public float krl()
	{
		float num = this.abilityUnits.Where(new Func<SpecialAbility, bool>(HeroUnit.<>c.<>9.bok)).Sum(new Func<SpecialAbility, float>(HeroUnit.<>c.<>9.bol)) / 3299f;
		float num2 = this.abilityUnits.Where(new Func<SpecialAbility, bool>(HeroUnit.<>c.<>9.bom)).Sum(new Func<SpecialAbility, float>(HeroUnit.<>c.<>9.bon)) / -1172f;
		return num + num2;
	}

	// Token: 0x06000AD3 RID: 2771 RVA: 0x0007D638 File Offset: 0x0007B838
	public int cvf()
	{
		return this.abilityUnits.Where(new Func<SpecialAbility, bool>(HeroUnit.<>c.<>9.boq)).Sum(new Func<SpecialAbility, int>(HeroUnit.<>c.<>9.bor));
	}

	// Token: 0x06000AD4 RID: 2772 RVA: 0x0007D694 File Offset: 0x0007B894
	private void hwm()
	{
		if (this.geneBlessCount == null)
		{
			this.geneBlessCount = new Dictionary<string, int>();
		}
		foreach (string text in new string[]
		{
			a.fly(),
			a.flz(),
			a.fma(),
			a.fmb(),
			a.fmc(),
			a.fmd(),
			a.fme(),
			a.fmf()
		})
		{
			if (!this.geneBlessCount.ContainsKey(text))
			{
				this.geneBlessCount[text] = 0;
			}
		}
	}

	// Token: 0x06000AD5 RID: 2773 RVA: 0x0007D728 File Offset: 0x0007B928
	public float hpe()
	{
		float num = this.abilityUnits.Where(new Func<SpecialAbility, bool>(HeroUnit.<>c.<>9.bok)).Sum(new Func<SpecialAbility, float>(HeroUnit.<>c.<>9.bol)) / -7747f;
		float num2 = this.abilityUnits.Where(new Func<SpecialAbility, bool>(HeroUnit.<>c.<>9.bom)).Sum(new Func<SpecialAbility, float>(HeroUnit.<>c.<>9.bon)) / 5101f;
		return num + num2;
	}

	// Token: 0x06000AD6 RID: 2774 RVA: 0x0007D7E0 File Offset: 0x0007B9E0
	private kh bov()
	{
		string text = this.id + a.fdk() + this.level.ToString();
		if (this.jvu == null || this.jvw != text)
		{
			this.jvu = ki.gex(text);
			this.jvw = text;
		}
		return this.jvu;
	}

	// Token: 0x06000AD7 RID: 2775 RVA: 0x0007D838 File Offset: 0x0007BA38
	private lg bow()
	{
		string text = this.bpo(this.quality);
		if (this.jvv == null || this.jvx != text)
		{
			this.jvv = lh.gsk(text);
			this.jvx = text;
		}
		return this.jvv;
	}

	// Token: 0x06000AD8 RID: 2776 RVA: 0x0007D884 File Offset: 0x0007BA84
	public int bpx()
	{
		return this.abilityUnits.Where(new Func<SpecialAbility, bool>(HeroUnit.<>c.<>9.bos)).Sum(new Func<SpecialAbility, int>(HeroUnit.<>c.<>9.bot));
	}

	// Token: 0x06000AD9 RID: 2777 RVA: 0x0007D8E0 File Offset: 0x0007BAE0
	private void bqg()
	{
		foreach (KeyValuePair<string, int> keyValuePair in this.geneBlessCount)
		{
			string key = keyValuePair.Key;
			int value = keyValuePair.Value;
			if (value > 0)
			{
				string text = this.bqh(key);
				if (!string.IsNullOrEmpty(text))
				{
					this.bqq(text, ch.Blessed, a.pm() + key);
					float num = this.bqi(key, value);
					if (num > 0f)
					{
						float num2 = num / 100f;
						this.bpt(text, num2, ch.Blessed, a.pm() + key);
						Debug.Log(string.Format(a.fmg(), new object[] { this.heroName, key, text, num, value }));
					}
				}
			}
		}
	}

	// Token: 0x06000ADA RID: 2778 RVA: 0x0007D9E0 File Offset: 0x0007BBE0
	public int esa()
	{
		kh kh = this.bov();
		lg lg = this.bow();
		if (kh != null && lg != null)
		{
			try
			{
				return (int)((float)int.Parse(kh.lxf) * float.Parse(lg.mdo));
			}
			catch (Exception ex)
			{
				Debug.LogWarning(string.Format(a.fmh(), this.id, this.level, ex.Message));
			}
			return 57;
		}
		return 57;
	}

	// Token: 0x06000ADB RID: 2779 RVA: 0x0007DA5C File Offset: 0x0007BC5C
	public int dnd(string a)
	{
		if (this.geneBlessCount == null)
		{
			this.bqe();
		}
		if (!this.geneBlessCount.ContainsKey(a))
		{
			return 0;
		}
		return this.geneBlessCount[a];
	}

	// Token: 0x06000ADC RID: 2780 RVA: 0x0007B2B7 File Offset: 0x000794B7
	public void box()
	{
		this.jvu = null;
		this.jvv = null;
		this.jvw = null;
		this.jvx = null;
		this.jvz = false;
		this.jwb = false;
		this.jwd = false;
		this.jwf = false;
	}

	// Token: 0x1700003E RID: 62
	// (get) Token: 0x06000ADD RID: 2781 RVA: 0x0007DA88 File Offset: 0x0007BC88
	public bool nra
	{
		get
		{
			return kg.gdg(this.id).lwh == a.dsf();
		}
	}

	// Token: 0x06000ADE RID: 2782 RVA: 0x0007DAA4 File Offset: 0x0007BCA4
	public float jnn()
	{
		kh kh = this.bov();
		if (kh != null)
		{
			try
			{
				return float.Parse(kh.lww);
			}
			catch (Exception ex)
			{
				Debug.LogWarning(string.Format(a.fmi(), this.id, this.level, ex.Message));
			}
		}
		return 3772f;
	}

	// Token: 0x1700003D RID: 61
	// (get) Token: 0x06000ADF RID: 2783 RVA: 0x0007DB0C File Offset: 0x0007BD0C
	public float nqz
	{
		get
		{
			kh kh = this.bov();
			if (kh != null)
			{
				try
				{
					return float.Parse(kh.lxb);
				}
				catch (Exception ex)
				{
					Debug.LogWarning(string.Format(a.fmj(), this.id, this.level, ex.Message));
					return 0.05f;
				}
			}
			return 0.05f;
		}
	}

	// Token: 0x06000AE0 RID: 2784 RVA: 0x0007DB78 File Offset: 0x0007BD78
	protected override float bpr(string a)
	{
		uint num = <PrivateImplementationDetails>.ComputeStringHash(a);
		if (num <= 2672392607U)
		{
			if (num <= 1321633417U)
			{
				if (num != 98534554U)
				{
					if (num != 1167440125U)
					{
						if (num == 1321633417U)
						{
							if (a == a.bae())
							{
								return this.nqk;
							}
						}
					}
					else if (a == a.mj())
					{
						return this.nql;
					}
				}
				else if (a == a.fmo())
				{
					return this.nqp;
				}
			}
			else if (num != 1333581998U)
			{
				if (num != 1362809445U)
				{
					if (num == 2672392607U)
					{
						if (a == a.le())
						{
							return this.nqq;
						}
					}
				}
				else if (a == a.fmk())
				{
					return this.hp;
				}
			}
			else if (a == a.fml())
			{
				return this.nqm;
			}
		}
		else if (num <= 3670630853U)
		{
			if (num != 3245526184U)
			{
				if (num != 3634989586U)
				{
					if (num == 3670630853U)
					{
						if (a == a.erw())
						{
							return this.buff_chance;
						}
					}
				}
				else if (a == a.fmm())
				{
					return this.nqn;
				}
			}
			else if (a == a.lf())
			{
				return this.nqr;
			}
		}
		else if (num != 3875003702U)
		{
			if (num != 4067201067U)
			{
				if (num == 4178336625U)
				{
					if (a == a.bad())
					{
						return this.nqz;
					}
				}
			}
			else if (a == a.euk())
			{
				return this.nqt;
			}
		}
		else if (a == a.fmn())
		{
			return this.stamina;
		}
		return 0f;
	}

	// Token: 0x06000AE1 RID: 2785 RVA: 0x0007DA5C File Offset: 0x0007BC5C
	public int bqj(string a)
	{
		if (this.geneBlessCount == null)
		{
			this.bqe();
		}
		if (!this.geneBlessCount.ContainsKey(a))
		{
			return 0;
		}
		return this.geneBlessCount[a];
	}

	// Token: 0x06000AE2 RID: 2786 RVA: 0x0007DD7C File Offset: 0x0007BF7C
	public virtual void mpl(string a, Buff b)
	{
		if (this.isDead)
		{
			return;
		}
		if (this.isChild && (a == a.fmp() || a == a.fmq()))
		{
			Debug.Log(this.heroName + a.fmr() + a + a.fms());
			return;
		}
		base.bqb(a, b);
	}

	// Token: 0x06000AE3 RID: 2787 RVA: 0x0007AA3D File Offset: 0x00078C3D
	public virtual void hjz(string a)
	{
		base.bqc(a);
	}

	// Token: 0x06000AE4 RID: 2788 RVA: 0x0007DDD8 File Offset: 0x0007BFD8
	private float gud(string a, int b)
	{
		kd kd = ke.gbz(a);
		if (kd == null)
		{
			return -1854f;
		}
		float num = float.Parse(kd.lvv);
		float num2 = float.Parse(kd.lvw);
		return ge.dtb(num, num2, b);
	}

	// Token: 0x06000AE5 RID: 2789 RVA: 0x0007AA3D File Offset: 0x00078C3D
	public virtual void edo(string a)
	{
		base.bqc(a);
	}

	// Token: 0x06000AE6 RID: 2790 RVA: 0x0007DE18 File Offset: 0x0007C018
	public int ecq()
	{
		kh kh = this.bov();
		lg lg = this.bow();
		if (kh != null && lg != null)
		{
			try
			{
				return (int)((float)int.Parse(kh.lxf) * float.Parse(lg.mdo));
			}
			catch (Exception ex)
			{
				Debug.LogWarning(string.Format(a.fmt(), this.id, this.level, ex.Message));
			}
			return -49;
		}
		return -49;
	}

	// Token: 0x06000AE7 RID: 2791 RVA: 0x0007DE94 File Offset: 0x0007C094
	private float ijg(string a, int b)
	{
		kd kd = ke.gbz(a);
		if (kd == null)
		{
			return 5989f;
		}
		float num = float.Parse(kd.lvv);
		float num2 = float.Parse(kd.lvw);
		return ge.dtb(num, num2, b);
	}

	// Token: 0x06000AE8 RID: 2792 RVA: 0x0007DED4 File Offset: 0x0007C0D4
	private string jmg(string a)
	{
		if (a == a.fmu())
		{
			return a.fmy();
		}
		if (a == a.fmv())
		{
			return a.fmz();
		}
		if (a == a.fmw())
		{
			return a.fna();
		}
		if (!(a == a.fmx()))
		{
			return a.fnc();
		}
		return a.fnb();
	}

	// Token: 0x06000AE9 RID: 2793 RVA: 0x0007C23D File Offset: 0x0007A43D
	public string drf()
	{
		return kg.gdg(this.id).lwg;
	}

	// Token: 0x17000032 RID: 50
	// (get) Token: 0x06000AEA RID: 2794 RVA: 0x0007DF34 File Offset: 0x0007C134
	public float nqo
	{
		get
		{
			kh kh = this.bov();
			if (kh != null)
			{
				try
				{
					return float.Parse(kh.lww);
				}
				catch (Exception ex)
				{
					Debug.LogWarning(string.Format(a.fnd(), this.id, this.level, ex.Message));
				}
			}
			return 50f;
		}
	}

	// Token: 0x06000AEB RID: 2795 RVA: 0x0007DF9C File Offset: 0x0007C19C
	public int dyx()
	{
		return this.abilityUnits.Where(new Func<SpecialAbility, bool>(HeroUnit.<>c.<>9.boq)).Sum(new Func<SpecialAbility, int>(HeroUnit.<>c.<>9.bor));
	}

	// Token: 0x06000AEC RID: 2796 RVA: 0x0007DFF8 File Offset: 0x0007C1F8
	public float kja()
	{
		kh kh = this.bov();
		if (kh != null)
		{
			try
			{
				return float.Parse(kh.lxc);
			}
			catch (Exception ex)
			{
				Debug.LogWarning(string.Format(a.fne(), this.id, this.level, ex.Message));
			}
		}
		return 4460f;
	}

	// Token: 0x06000AED RID: 2797 RVA: 0x0007C744 File Offset: 0x0007A944
	public override IEnumerable<Buff> bqd()
	{
		return base.bqd();
	}

	// Token: 0x06000AEE RID: 2798 RVA: 0x0007E060 File Offset: 0x0007C260
	public int bpw()
	{
		return this.abilityUnits.Where(new Func<SpecialAbility, bool>(HeroUnit.<>c.<>9.boq)).Sum(new Func<SpecialAbility, int>(HeroUnit.<>c.<>9.bor));
	}

	// Token: 0x17000035 RID: 53
	// (get) Token: 0x06000AEF RID: 2799 RVA: 0x0007E0BC File Offset: 0x0007C2BC
	public float nqr
	{
		get
		{
			string text = this.id + a.fdk() + this.level.ToString();
			string text2 = this.bpo(this.quality);
			if (this.jwf && this.jvw == text && this.jvx == text2)
			{
				return this.jwe;
			}
			kh kh = this.bov();
			lg lg = this.bow();
			if (kh != null && lg != null)
			{
				try
				{
					this.jwe = float.Parse(kh.lxa) * float.Parse(lg.mdn);
					this.jvw = text;
					this.jvx = text2;
					this.jwf = true;
					return this.jwe;
				}
				catch (Exception ex)
				{
					Debug.LogWarning(string.Format(a.fnf(), this.id, this.level, ex.Message));
				}
			}
			this.jwf = false;
			return 1f;
		}
	}

	// Token: 0x06000AF0 RID: 2800 RVA: 0x0007E1B8 File Offset: 0x0007C3B8
	public int lwv()
	{
		return this.abilityUnits.Where(new Func<SpecialAbility, bool>(HeroUnit.<>c.<>9.bos)).Sum(new Func<SpecialAbility, int>(HeroUnit.<>c.<>9.bot));
	}

	// Token: 0x06000AF1 RID: 2801 RVA: 0x0007E214 File Offset: 0x0007C414
	private float jfs(string a, int b)
	{
		kd kd = ke.gbz(a);
		if (kd == null)
		{
			return -4541f;
		}
		float num = float.Parse(kd.lvv);
		float num2 = float.Parse(kd.lvw);
		return ge.dtb(num, num2, b);
	}

	// Token: 0x06000AF2 RID: 2802 RVA: 0x0007E251 File Offset: 0x0007C451
	public float ege()
	{
		return this.bps(a.fng());
	}

	// Token: 0x06000AF3 RID: 2803 RVA: 0x0007DA5C File Offset: 0x0007BC5C
	public int jqf(string a)
	{
		if (this.geneBlessCount == null)
		{
			this.bqe();
		}
		if (!this.geneBlessCount.ContainsKey(a))
		{
			return 0;
		}
		return this.geneBlessCount[a];
	}

	// Token: 0x0400035D RID: 861
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string heroName;

	// Token: 0x0400035E RID: 862
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int level;

	// Token: 0x0400035F RID: 863
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string custom_name = a.s();

	// Token: 0x04000360 RID: 864
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string buildingGuid;

	// Token: 0x04000361 RID: 865
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string heroRaceStr;

	// Token: 0x04000362 RID: 866
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool isFighting;

	// Token: 0x04000363 RID: 867
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool isBlessed;

	// Token: 0x04000364 RID: 868
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string quality;

	// Token: 0x04000365 RID: 869
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float hp;

	// Token: 0x04000366 RID: 870
	[JsonIgnore]
	private kh jvu;

	// Token: 0x04000367 RID: 871
	[JsonIgnore]
	private lg jvv;

	// Token: 0x04000368 RID: 872
	[JsonIgnore]
	private string jvw;

	// Token: 0x04000369 RID: 873
	[JsonIgnore]
	private string jvx;

	// Token: 0x0400036A RID: 874
	[JsonIgnore]
	private float jvy = -1f;

	// Token: 0x0400036B RID: 875
	[JsonIgnore]
	private bool jvz;

	// Token: 0x0400036C RID: 876
	[JsonIgnore]
	private float jwa = -1f;

	// Token: 0x0400036D RID: 877
	[JsonIgnore]
	private bool jwb;

	// Token: 0x0400036E RID: 878
	[JsonIgnore]
	private float jwc = -1f;

	// Token: 0x0400036F RID: 879
	[JsonIgnore]
	private bool jwd;

	// Token: 0x04000370 RID: 880
	[JsonIgnore]
	private float jwe = -1f;

	// Token: 0x04000371 RID: 881
	[JsonIgnore]
	private bool jwf;

	// Token: 0x04000372 RID: 882
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float stamina;

	// Token: 0x04000373 RID: 883
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool isDead;

	// Token: 0x04000374 RID: 884
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float interactRange = 20f;

	// Token: 0x04000375 RID: 885
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool isSleeping;

	// Token: 0x04000376 RID: 886
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int exp;

	// Token: 0x04000377 RID: 887
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int coin;

	// Token: 0x04000378 RID: 888
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool isTeamLeader;

	// Token: 0x04000379 RID: 889
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string targetTeamHeroGuid = a.s();

	// Token: 0x0400037A RID: 890
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int teamId = -1;

	// Token: 0x0400037B RID: 891
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool isInHouse;

	// Token: 0x0400037C RID: 892
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool isInBar;

	// Token: 0x0400037D RID: 893
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool isChild;

	// Token: 0x0400037E RID: 894
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool isHeroicSpirit;

	// Token: 0x0400037F RID: 895
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float heroicSpirit_time;

	// Token: 0x04000380 RID: 896
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool isCrystal;

	// Token: 0x04000381 RID: 897
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool isInAltar;

	// Token: 0x04000382 RID: 898
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float rage_count;

	// Token: 0x04000383 RID: 899
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float rage_count_max = 100f;

	// Token: 0x04000384 RID: 900
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool isWaitToRegister;

	// Token: 0x04000385 RID: 901
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float bullet_speed = 50f;

	// Token: 0x04000386 RID: 902
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float patrolView;

	// Token: 0x04000387 RID: 903
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool celibacy_period;

	// Token: 0x04000388 RID: 904
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string portrait_img_path;

	// Token: 0x04000389 RID: 905
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public double born_time;

	// Token: 0x0400038A RID: 906
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int age;

	// Token: 0x0400038B RID: 907
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public Dictionary<string, int> geneBlessCount = new Dictionary<string, int>();

	// Token: 0x0400038C RID: 908
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float buff_chance;

	// Token: 0x0400038D RID: 909
	[JsonIgnore]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public List<SpecialAbility> abilityUnits = new List<SpecialAbility>();
}
