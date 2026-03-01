using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using Newtonsoft.Json;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200009E RID: 158
[JsonObject(ItemTypeNameHandling = TypeNameHandling.All)]
[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[Serializable]
public class MemberUnit
{
	// Token: 0x06000B1C RID: 2844 RVA: 0x0007E43C File Offset: 0x0007C63C
	public virtual Buff dcj(string a)
	{
		if (!this.activeBuffs.ContainsKey(a))
		{
			return null;
		}
		return this.activeBuffs[a];
	}

	// Token: 0x06000B1D RID: 2845 RVA: 0x0007E45C File Offset: 0x0007C65C
	public virtual void mux(string a, float b, ch c, string d = "")
	{
		MemberUnit.ci ci = new MemberUnit.ci();
		ci.jwg = c;
		ci.jwh = d;
		if (ci.jwg == ch.Blessed && a == a.fnh())
		{
			b = Mathf.Min(b, -1473f);
		}
		if (!this.statModifiersNew.ContainsKey(a))
		{
			this.statModifiersNew[a] = new List<StatModifier>();
		}
		StatModifier statModifier = this.statModifiersNew[a].FirstOrDefault(new Func<StatModifier, bool>(ci.bql));
		if (statModifier != null)
		{
			statModifier.value += b;
			if (ci.jwg == ch.Blessed && a == a.fni())
			{
				statModifier.value = Mathf.Min(statModifier.value, -9436f);
				return;
			}
		}
		else
		{
			this.statModifiersNew[a].Add(new StatModifier(b, ci.jwg, ci.jwh));
		}
	}

	// Token: 0x06000B1E RID: 2846 RVA: 0x0007E43C File Offset: 0x0007C63C
	public virtual Buff bqa(string a)
	{
		if (!this.activeBuffs.ContainsKey(a))
		{
			return null;
		}
		return this.activeBuffs[a];
	}

	// Token: 0x06000B1F RID: 2847 RVA: 0x0007E541 File Offset: 0x0007C741
	public virtual void oig(string a)
	{
		this.activeBuffs.Remove(a);
	}

	// Token: 0x06000B20 RID: 2848 RVA: 0x0007E550 File Offset: 0x0007C750
	public void yy(ch a)
	{
		foreach (string text in this.statModifiersNew.Keys.ToList<string>())
		{
			this.bqq(text, a, a.fnj());
		}
	}

	// Token: 0x06000B21 RID: 2849 RVA: 0x0007E5B4 File Offset: 0x0007C7B4
	public float ouk(string a)
	{
		float num = -1296f;
		if (this.statModifiersNew.ContainsKey(a))
		{
			foreach (StatModifier statModifier in this.statModifiersNew[a])
			{
				num += statModifier.value;
			}
		}
		return num;
	}

	// Token: 0x06000B22 RID: 2850 RVA: 0x0007E624 File Offset: 0x0007C824
	public virtual float wk(string a)
	{
		float num = this.bpr(a);
		float num2 = this.bqp(a);
		return num * (7318f + num2);
	}

	// Token: 0x06000B23 RID: 2851 RVA: 0x0007E648 File Offset: 0x0007C848
	public virtual IEnumerable<Buff> ogt()
	{
		return this.activeBuffs.Values;
	}

	// Token: 0x06000B24 RID: 2852 RVA: 0x0007E655 File Offset: 0x0007C855
	public virtual void kbh(string a, Buff b)
	{
		this.activeBuffs[a] = b;
	}

	// Token: 0x06000B25 RID: 2853 RVA: 0x0007E655 File Offset: 0x0007C855
	public virtual void bqb(string a, Buff b)
	{
		this.activeBuffs[a] = b;
	}

	// Token: 0x06000B26 RID: 2854 RVA: 0x0007E664 File Offset: 0x0007C864
	protected virtual float bpr(string a)
	{
		Debug.LogWarning(a.fnk() + a + a.fnl());
		return 0f;
	}

	// Token: 0x06000B27 RID: 2855 RVA: 0x0007E655 File Offset: 0x0007C855
	public virtual void iif(string a, Buff b)
	{
		this.activeBuffs[a] = b;
	}

	// Token: 0x06000B28 RID: 2856 RVA: 0x0007E541 File Offset: 0x0007C741
	public virtual void lss(string a)
	{
		this.activeBuffs.Remove(a);
	}

	// Token: 0x06000B29 RID: 2857 RVA: 0x0007E680 File Offset: 0x0007C880
	public virtual void bpy(string a, float b, ch c, string d = "")
	{
		MemberUnit.ck ck = new MemberUnit.ck();
		ck.jwk = b;
		ck.jwl = c;
		ck.jwm = d;
		if (!this.statModifiersNew.ContainsKey(a))
		{
			return;
		}
		StatModifier statModifier = this.statModifiersNew[a].FirstOrDefault(new Func<StatModifier, bool>(ck.bqn));
		if (statModifier != null)
		{
			this.statModifiersNew[a].Remove(statModifier);
			if (this.statModifiersNew[a].Count == 0)
			{
				this.statModifiersNew.Remove(a);
			}
		}
	}

	// Token: 0x06000B2A RID: 2858 RVA: 0x0007E70C File Offset: 0x0007C90C
	public virtual bool leb(string a)
	{
		return this.activeBuffs.ContainsKey(a);
	}

	// Token: 0x06000B2B RID: 2859 RVA: 0x0007E71C File Offset: 0x0007C91C
	public virtual float bps(string a)
	{
		float num = this.bpr(a);
		float num2 = this.bqp(a);
		return num * (1f + num2);
	}

	// Token: 0x06000B2C RID: 2860 RVA: 0x0007E740 File Offset: 0x0007C940
	public float idu(string a, ch b)
	{
		MemberUnit.cl cl = new MemberUnit.cl();
		cl.jwn = b;
		if (!this.statModifiersNew.ContainsKey(a))
		{
			return 1737f;
		}
		return this.statModifiersNew[a].Where(new Func<StatModifier, bool>(cl.bqo)).Sum(new Func<StatModifier, float>(MemberUnit.<>c.<>9.bqk));
	}

	// Token: 0x06000B2D RID: 2861 RVA: 0x0007E7B0 File Offset: 0x0007C9B0
	public float gos(string a)
	{
		float num = 586f;
		if (this.statModifiersNew.ContainsKey(a))
		{
			foreach (StatModifier statModifier in this.statModifiersNew[a])
			{
				num += statModifier.value;
			}
		}
		return num;
	}

	// Token: 0x06000B2E RID: 2862 RVA: 0x0007E820 File Offset: 0x0007CA20
	public virtual float mfm(string a)
	{
		float num = this.bpr(a);
		float num2 = this.bqp(a);
		return num * (5623f + num2);
	}

	// Token: 0x06000B2F RID: 2863 RVA: 0x0007E844 File Offset: 0x0007CA44
	public virtual void bkm(string a, ch b, string c = "")
	{
		MemberUnit.cj cj = new MemberUnit.cj();
		cj.jwi = b;
		cj.jwj = c;
		if (!this.statModifiersNew.ContainsKey(a))
		{
			return;
		}
		this.statModifiersNew[a].RemoveAll(new Predicate<StatModifier>(cj.bqm));
		if (this.statModifiersNew[a].Count == 0)
		{
			this.statModifiersNew.Remove(a);
		}
	}

	// Token: 0x06000B30 RID: 2864 RVA: 0x0007E8B2 File Offset: 0x0007CAB2
	protected virtual float nln(string a)
	{
		Debug.LogWarning(a.fnm() + a + a.fnn());
		return 4394f;
	}

	// Token: 0x06000B31 RID: 2865 RVA: 0x0007E8D0 File Offset: 0x0007CAD0
	public void ilw(ch a)
	{
		foreach (string text in this.statModifiersNew.Keys.ToList<string>())
		{
			this.bqq(text, a, a.fno());
		}
	}

	// Token: 0x06000B32 RID: 2866 RVA: 0x0007E541 File Offset: 0x0007C741
	public virtual void bqc(string a)
	{
		this.activeBuffs.Remove(a);
	}

	// Token: 0x06000B33 RID: 2867 RVA: 0x0007E934 File Offset: 0x0007CB34
	public virtual float oro(string a)
	{
		float num = this.bpr(a);
		float num2 = this.bqp(a);
		return num * (-1197f + num2);
	}

	// Token: 0x06000B34 RID: 2868 RVA: 0x0007E541 File Offset: 0x0007C741
	public virtual void nq(string a)
	{
		this.activeBuffs.Remove(a);
	}

	// Token: 0x06000B35 RID: 2869 RVA: 0x0007E541 File Offset: 0x0007C741
	public virtual void ofc(string a)
	{
		this.activeBuffs.Remove(a);
	}

	// Token: 0x06000B36 RID: 2870 RVA: 0x0007E648 File Offset: 0x0007C848
	public virtual IEnumerable<Buff> jrg()
	{
		return this.activeBuffs.Values;
	}

	// Token: 0x06000B37 RID: 2871 RVA: 0x0007E958 File Offset: 0x0007CB58
	public float bqr(string a, ch b)
	{
		MemberUnit.cl cl = new MemberUnit.cl();
		cl.jwn = b;
		if (!this.statModifiersNew.ContainsKey(a))
		{
			return 0f;
		}
		return this.statModifiersNew[a].Where(new Func<StatModifier, bool>(cl.bqo)).Sum(new Func<StatModifier, float>(MemberUnit.<>c.<>9.bqk));
	}

	// Token: 0x06000B38 RID: 2872 RVA: 0x0007E43C File Offset: 0x0007C63C
	public virtual Buff gtc(string a)
	{
		if (!this.activeBuffs.ContainsKey(a))
		{
			return null;
		}
		return this.activeBuffs[a];
	}

	// Token: 0x06000B39 RID: 2873 RVA: 0x0007E9C7 File Offset: 0x0007CBC7
	protected virtual float fir(string a)
	{
		Debug.LogWarning(a.fnp() + a + a.fnq());
		return -745f;
	}

	// Token: 0x06000B3A RID: 2874 RVA: 0x0007E9E4 File Offset: 0x0007CBE4
	public void cgx(ch a)
	{
		foreach (string text in this.statModifiersNew.Keys.ToList<string>())
		{
			this.bqq(text, a, a.fnr());
		}
	}

	// Token: 0x06000B3B RID: 2875 RVA: 0x0007EA48 File Offset: 0x0007CC48
	public virtual void bpt(string a, float b, ch c, string d = "")
	{
		MemberUnit.ci ci = new MemberUnit.ci();
		ci.jwg = c;
		ci.jwh = d;
		if (ci.jwg == ch.Blessed && a == a.lf())
		{
			b = Mathf.Min(b, 6f);
		}
		if (!this.statModifiersNew.ContainsKey(a))
		{
			this.statModifiersNew[a] = new List<StatModifier>();
		}
		StatModifier statModifier = this.statModifiersNew[a].FirstOrDefault(new Func<StatModifier, bool>(ci.bql));
		if (statModifier != null)
		{
			statModifier.value += b;
			if (ci.jwg == ch.Blessed && a == a.lf())
			{
				statModifier.value = Mathf.Min(statModifier.value, 6f);
				return;
			}
		}
		else
		{
			this.statModifiersNew[a].Add(new StatModifier(b, ci.jwg, ci.jwh));
		}
	}

	// Token: 0x06000B3C RID: 2876 RVA: 0x0007EB2D File Offset: 0x0007CD2D
	protected virtual float oqf(string a)
	{
		Debug.LogWarning(a.fns() + a + a.fnt());
		return 1329f;
	}

	// Token: 0x06000B3D RID: 2877 RVA: 0x0007EB49 File Offset: 0x0007CD49
	protected virtual float joa(string a)
	{
		Debug.LogWarning(a.fnu() + a + a.fnv());
		return 3523f;
	}

	// Token: 0x06000B3F RID: 2879 RVA: 0x0007EB84 File Offset: 0x0007CD84
	public float bqp(string a)
	{
		float num = 0f;
		if (this.statModifiersNew.ContainsKey(a))
		{
			foreach (StatModifier statModifier in this.statModifiersNew[a])
			{
				num += statModifier.value;
			}
		}
		return num;
	}

	// Token: 0x06000B40 RID: 2880 RVA: 0x0007E43C File Offset: 0x0007C63C
	public virtual Buff dr(string a)
	{
		if (!this.activeBuffs.ContainsKey(a))
		{
			return null;
		}
		return this.activeBuffs[a];
	}

	// Token: 0x06000B41 RID: 2881 RVA: 0x0007EBF4 File Offset: 0x0007CDF4
	public virtual void ewm(string a, float b, ch c, string d = "")
	{
		MemberUnit.ci ci = new MemberUnit.ci();
		ci.jwg = c;
		ci.jwh = d;
		if (ci.jwg == ch.Blessed && a == a.fnw())
		{
			b = Mathf.Min(b, -3514f);
		}
		if (!this.statModifiersNew.ContainsKey(a))
		{
			this.statModifiersNew[a] = new List<StatModifier>();
		}
		StatModifier statModifier = this.statModifiersNew[a].FirstOrDefault(new Func<StatModifier, bool>(ci.bql));
		if (statModifier != null)
		{
			statModifier.value += b;
			if (ci.jwg == ch.Blessed && a == a.fnx())
			{
				statModifier.value = Mathf.Min(statModifier.value, -5030f);
				return;
			}
		}
		else
		{
			this.statModifiersNew[a].Add(new StatModifier(b, ci.jwg, ci.jwh));
		}
	}

	// Token: 0x06000B42 RID: 2882 RVA: 0x0007ECDC File Offset: 0x0007CEDC
	public void bqs(ch a)
	{
		foreach (string text in this.statModifiersNew.Keys.ToList<string>())
		{
			this.bqq(text, a, a.s());
		}
	}

	// Token: 0x06000B43 RID: 2883 RVA: 0x0007ED40 File Offset: 0x0007CF40
	public virtual void nbb(string a, float b, ch c, string d = "")
	{
		MemberUnit.ci ci = new MemberUnit.ci();
		ci.jwg = c;
		ci.jwh = d;
		if (ci.jwg == ch.Blessed && a == a.fny())
		{
			b = Mathf.Min(b, -5895f);
		}
		if (!this.statModifiersNew.ContainsKey(a))
		{
			this.statModifiersNew[a] = new List<StatModifier>();
		}
		StatModifier statModifier = this.statModifiersNew[a].FirstOrDefault(new Func<StatModifier, bool>(ci.bql));
		if (statModifier != null)
		{
			statModifier.value += b;
			if (ci.jwg == ch.Blessed && a == a.fnz())
			{
				statModifier.value = Mathf.Min(statModifier.value, -3204f);
				return;
			}
		}
		else
		{
			this.statModifiersNew[a].Add(new StatModifier(b, ci.jwg, ci.jwh));
		}
	}

	// Token: 0x06000B44 RID: 2884 RVA: 0x0007EE28 File Offset: 0x0007D028
	public virtual float hvr(string a)
	{
		float num = this.bpr(a);
		float num2 = this.bqp(a);
		return num * (-4834f + num2);
	}

	// Token: 0x06000B45 RID: 2885 RVA: 0x0007EE4C File Offset: 0x0007D04C
	public virtual void gx(string a, ch b, string c = "")
	{
		MemberUnit.cj cj = new MemberUnit.cj();
		cj.jwi = b;
		cj.jwj = c;
		if (!this.statModifiersNew.ContainsKey(a))
		{
			return;
		}
		this.statModifiersNew[a].RemoveAll(new Predicate<StatModifier>(cj.bqm));
		if (this.statModifiersNew[a].Count == 0)
		{
			this.statModifiersNew.Remove(a);
		}
	}

	// Token: 0x06000B46 RID: 2886 RVA: 0x0007EEBC File Offset: 0x0007D0BC
	public virtual void cc(string a, float b, ch c, string d = "")
	{
		MemberUnit.ck ck = new MemberUnit.ck();
		ck.jwk = b;
		ck.jwl = c;
		ck.jwm = d;
		if (!this.statModifiersNew.ContainsKey(a))
		{
			return;
		}
		StatModifier statModifier = this.statModifiersNew[a].FirstOrDefault(new Func<StatModifier, bool>(ck.bqn));
		if (statModifier != null)
		{
			this.statModifiersNew[a].Remove(statModifier);
			if (this.statModifiersNew[a].Count == 0)
			{
				this.statModifiersNew.Remove(a);
			}
		}
	}

	// Token: 0x06000B47 RID: 2887 RVA: 0x0007EF48 File Offset: 0x0007D148
	public virtual void oke(string a, float b, ch c, string d = "")
	{
		MemberUnit.ck ck = new MemberUnit.ck();
		ck.jwk = b;
		ck.jwl = c;
		ck.jwm = d;
		if (!this.statModifiersNew.ContainsKey(a))
		{
			return;
		}
		StatModifier statModifier = this.statModifiersNew[a].FirstOrDefault(new Func<StatModifier, bool>(ck.bqn));
		if (statModifier != null)
		{
			this.statModifiersNew[a].Remove(statModifier);
			if (this.statModifiersNew[a].Count == 0)
			{
				this.statModifiersNew.Remove(a);
			}
		}
	}

	// Token: 0x06000B48 RID: 2888 RVA: 0x0007EFD4 File Offset: 0x0007D1D4
	public virtual void bqq(string a, ch b, string c = "")
	{
		MemberUnit.cj cj = new MemberUnit.cj();
		cj.jwi = b;
		cj.jwj = c;
		if (!this.statModifiersNew.ContainsKey(a))
		{
			return;
		}
		this.statModifiersNew[a].RemoveAll(new Predicate<StatModifier>(cj.bqm));
		if (this.statModifiersNew[a].Count == 0)
		{
			this.statModifiersNew.Remove(a);
		}
	}

	// Token: 0x06000B49 RID: 2889 RVA: 0x0007E648 File Offset: 0x0007C848
	public virtual IEnumerable<Buff> bqd()
	{
		return this.activeBuffs.Values;
	}

	// Token: 0x06000B4A RID: 2890 RVA: 0x0007E655 File Offset: 0x0007C855
	public virtual void oth(string a, Buff b)
	{
		this.activeBuffs[a] = b;
	}

	// Token: 0x06000B4B RID: 2891 RVA: 0x0007E70C File Offset: 0x0007C90C
	public virtual bool bpz(string a)
	{
		return this.activeBuffs.ContainsKey(a);
	}

	// Token: 0x06000B4C RID: 2892 RVA: 0x0007F044 File Offset: 0x0007D244
	public void egi(ch a)
	{
		foreach (string text in this.statModifiersNew.Keys.ToList<string>())
		{
			this.bqq(text, a, a.foa());
		}
	}

	// Token: 0x040003A1 RID: 929
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string id;

	// Token: 0x040003A2 RID: 930
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string guid;

	// Token: 0x040003A3 RID: 931
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public Dictionary<string, Buff> activeBuffs = new Dictionary<string, Buff>();

	// Token: 0x040003A4 RID: 932
	[JsonIgnore]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public Dictionary<string, List<StatModifier>> statModifiersNew = new Dictionary<string, List<StatModifier>>();

	// Token: 0x020000A0 RID: 160
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class ci
	{
		// Token: 0x06000B51 RID: 2897 RVA: 0x0007F0C2 File Offset: 0x0007D2C2
		internal bool bql(StatModifier a)
		{
			return a.source == this.jwg && a.sourceId == this.jwh;
		}

		// Token: 0x06000B52 RID: 2898 RVA: 0x0007F0C2 File Offset: 0x0007D2C2
		internal bool lqr(StatModifier a)
		{
			return a.source == this.jwg && a.sourceId == this.jwh;
		}

		// Token: 0x06000B53 RID: 2899 RVA: 0x0007F0C2 File Offset: 0x0007D2C2
		internal bool hvx(StatModifier a)
		{
			return a.source == this.jwg && a.sourceId == this.jwh;
		}

		// Token: 0x040003A7 RID: 935
		public ch jwg;

		// Token: 0x040003A8 RID: 936
		public string jwh;
	}

	// Token: 0x020000A1 RID: 161
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class cj
	{
		// Token: 0x06000B56 RID: 2902 RVA: 0x0007F0E5 File Offset: 0x0007D2E5
		internal bool cbu(StatModifier a)
		{
			return a.source == this.jwi && (string.IsNullOrEmpty(this.jwj) || a.sourceId == this.jwj);
		}

		// Token: 0x06000B57 RID: 2903 RVA: 0x0007F0E5 File Offset: 0x0007D2E5
		internal bool bqm(StatModifier a)
		{
			return a.source == this.jwi && (string.IsNullOrEmpty(this.jwj) || a.sourceId == this.jwj);
		}

		// Token: 0x040003A9 RID: 937
		public ch jwi;

		// Token: 0x040003AA RID: 938
		public string jwj;
	}

	// Token: 0x020000A2 RID: 162
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class ck
	{
		// Token: 0x06000B58 RID: 2904 RVA: 0x0007F118 File Offset: 0x0007D318
		internal bool oqc(StatModifier a)
		{
			return Mathf.Approximately(a.value, this.jwk) && a.source == this.jwl && (string.IsNullOrEmpty(this.jwm) || a.sourceId == this.jwm);
		}

		// Token: 0x06000B5A RID: 2906 RVA: 0x0007F168 File Offset: 0x0007D368
		internal bool dzy(StatModifier a)
		{
			return Mathf.Approximately(a.value, this.jwk) && a.source == this.jwl && (string.IsNullOrEmpty(this.jwm) || a.sourceId == this.jwm);
		}

		// Token: 0x06000B5B RID: 2907 RVA: 0x0007F1B8 File Offset: 0x0007D3B8
		internal bool bqn(StatModifier a)
		{
			return Mathf.Approximately(a.value, this.jwk) && a.source == this.jwl && (string.IsNullOrEmpty(this.jwm) || a.sourceId == this.jwm);
		}

		// Token: 0x040003AB RID: 939
		public float jwk;

		// Token: 0x040003AC RID: 940
		public ch jwl;

		// Token: 0x040003AD RID: 941
		public string jwm;
	}

	// Token: 0x020000A3 RID: 163
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class cl
	{
		// Token: 0x06000B5C RID: 2908 RVA: 0x0007F208 File Offset: 0x0007D408
		internal bool jzb(StatModifier a)
		{
			return a.source == this.jwn;
		}

		// Token: 0x06000B5E RID: 2910 RVA: 0x0007F208 File Offset: 0x0007D408
		internal bool nao(StatModifier a)
		{
			return a.source == this.jwn;
		}

		// Token: 0x06000B5F RID: 2911 RVA: 0x0007F208 File Offset: 0x0007D408
		internal bool cga(StatModifier a)
		{
			return a.source == this.jwn;
		}

		// Token: 0x06000B60 RID: 2912 RVA: 0x0007F208 File Offset: 0x0007D408
		internal bool bqo(StatModifier a)
		{
			return a.source == this.jwn;
		}

		// Token: 0x040003AE RID: 942
		public ch jwn;
	}
}
