using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000160 RID: 352
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class UpdateManager : MonoBehaviour
{
	// Token: 0x06001BE7 RID: 7143 RVA: 0x000E8BEB File Offset: 0x000E6DEB
	public void dck(fb a)
	{
		if (a != null && !this.klp.Contains(a))
		{
			this.klp.Add(a);
		}
	}

	// Token: 0x06001BE8 RID: 7144 RVA: 0x000E8C0A File Offset: 0x000E6E0A
	public void fhi(fd a)
	{
		if (a != null && this.klr.Contains(a))
		{
			this.klr.Remove(a);
			this.klu = true;
		}
	}

	// Token: 0x06001BE9 RID: 7145 RVA: 0x000E8C34 File Offset: 0x000E6E34
	private void dbk()
	{
		if (this.kls)
		{
			this.klp.RemoveAll(new Predicate<fb>(UpdateManager.<>c.<>9.dcf));
			this.kls = false;
		}
		for (int i = 0; i < this.klp.Count; i++)
		{
			if (this.klp[i] != null)
			{
				this.klp[i].bbs();
			}
		}
	}

	// Token: 0x06001BEA RID: 7146 RVA: 0x000E8CB0 File Offset: 0x000E6EB0
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		if (this.kls)
		{
			this.klp.RemoveAll(new Predicate<fb>(UpdateManager.<>c.<>9.dcf));
			this.kls = false;
		}
		for (int i = 0; i < this.klp.Count; i++)
		{
			if (this.klp[i] != null)
			{
				this.klp[i].bbs();
			}
		}
	}

	// Token: 0x06001BEB RID: 7147 RVA: 0x000E8D2C File Offset: 0x000E6F2C
	[CompilerGenerated]
	public static UpdateManager jiw()
	{
		return UpdateManager.<klo>k__BackingField;
	}

	// Token: 0x06001BEC RID: 7148 RVA: 0x000E8D33 File Offset: 0x000E6F33
	private void ip()
	{
		if (UpdateManager.klo == null)
		{
			UpdateManager.klo = this;
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06001BED RID: 7149 RVA: 0x000E8D33 File Offset: 0x000E6F33
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		if (UpdateManager.klo == null)
		{
			UpdateManager.klo = this;
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x170000CC RID: 204
	// (get) Token: 0x06001BEE RID: 7150 RVA: 0x000E8D2C File Offset: 0x000E6F2C
	// (set) Token: 0x06001C0F RID: 7183 RVA: 0x000E8EB8 File Offset: 0x000E70B8
	public static UpdateManager klo { get; private set; }

	// Token: 0x06001BEF RID: 7151 RVA: 0x000E8D54 File Offset: 0x000E6F54
	public void eqp()
	{
		Debug.Log(string.Format(a.mok(), this.klp.Count, this.klq.Count, this.klr.Count));
	}

	// Token: 0x06001BF0 RID: 7152 RVA: 0x000E8DA0 File Offset: 0x000E6FA0
	public void dcn(fc a)
	{
		if (a != null && this.klq.Contains(a))
		{
			this.klq.Remove(a);
			this.klt = true;
		}
	}

	// Token: 0x06001BF1 RID: 7153 RVA: 0x000E8DC7 File Offset: 0x000E6FC7
	public void dcl(fb a)
	{
		if (a != null && this.klp.Contains(a))
		{
			this.klp.Remove(a);
			this.kls = true;
		}
	}

	// Token: 0x06001BF2 RID: 7154 RVA: 0x000E8DC7 File Offset: 0x000E6FC7
	public void nfa(fb a)
	{
		if (a != null && this.klp.Contains(a))
		{
			this.klp.Remove(a);
			this.kls = true;
		}
	}

	// Token: 0x06001BF3 RID: 7155 RVA: 0x000E8C0A File Offset: 0x000E6E0A
	public void dcp(fd a)
	{
		if (a != null && this.klr.Contains(a))
		{
			this.klr.Remove(a);
			this.klu = true;
		}
	}

	// Token: 0x06001BF4 RID: 7156 RVA: 0x000E8DF0 File Offset: 0x000E6FF0
	public void gtc()
	{
		Debug.Log(string.Format(a.mol(), this.klp.Count, this.klq.Count, this.klr.Count));
	}

	// Token: 0x06001BF5 RID: 7157 RVA: 0x000E8E3C File Offset: 0x000E703C
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void LateUpdate()
	{
		if (this.klu)
		{
			this.klr.RemoveAll(new Predicate<fd>(UpdateManager.<>c.<>9.dch));
			this.klu = false;
		}
		for (int i = 0; i < this.klr.Count; i++)
		{
			if (this.klr[i] != null)
			{
				this.klr[i].dcs();
			}
		}
	}

	// Token: 0x06001BF6 RID: 7158 RVA: 0x000E8C0A File Offset: 0x000E6E0A
	public void kyn(fd a)
	{
		if (a != null && this.klr.Contains(a))
		{
			this.klr.Remove(a);
			this.klu = true;
		}
	}

	// Token: 0x06001BF7 RID: 7159 RVA: 0x000E8EB8 File Offset: 0x000E70B8
	[CompilerGenerated]
	private static void ihc(UpdateManager a)
	{
		UpdateManager.<klo>k__BackingField = a;
	}

	// Token: 0x06001BF8 RID: 7160 RVA: 0x000E8EC0 File Offset: 0x000E70C0
	private void br()
	{
		if (this.klu)
		{
			this.klr.RemoveAll(new Predicate<fd>(UpdateManager.<>c.<>9.dch));
			this.klu = false;
		}
		for (int i = 0; i < this.klr.Count; i++)
		{
			if (this.klr[i] != null)
			{
				this.klr[i].dcs();
			}
		}
	}

	// Token: 0x06001BF9 RID: 7161 RVA: 0x000E8F3C File Offset: 0x000E713C
	private void bef()
	{
		if (this.klu)
		{
			this.klr.RemoveAll(new Predicate<fd>(UpdateManager.<>c.<>9.dch));
			this.klu = false;
		}
		for (int i = 0; i < this.klr.Count; i++)
		{
			if (this.klr[i] != null)
			{
				this.klr[i].dcs();
			}
		}
	}

	// Token: 0x06001BFA RID: 7162 RVA: 0x000E8BEB File Offset: 0x000E6DEB
	public void crr(fb a)
	{
		if (a != null && !this.klp.Contains(a))
		{
			this.klp.Add(a);
		}
	}

	// Token: 0x06001BFB RID: 7163 RVA: 0x000E8FB8 File Offset: 0x000E71B8
	private void ntl()
	{
		if (this.kls)
		{
			this.klp.RemoveAll(new Predicate<fb>(UpdateManager.<>c.<>9.dcf));
			this.kls = false;
		}
		for (int i = 0; i < this.klp.Count; i++)
		{
			if (this.klp[i] != null)
			{
				this.klp[i].bbs();
			}
		}
	}

	// Token: 0x06001BFC RID: 7164 RVA: 0x000E9034 File Offset: 0x000E7234
	public void dcq()
	{
		Debug.Log(string.Format(a.mom(), this.klp.Count, this.klq.Count, this.klr.Count));
	}

	// Token: 0x06001BFD RID: 7165 RVA: 0x000E9080 File Offset: 0x000E7280
	public void dcm(fc a)
	{
		if (a != null && !this.klq.Contains(a))
		{
			this.klq.Add(a);
		}
	}

	// Token: 0x06001BFE RID: 7166 RVA: 0x000E8DC7 File Offset: 0x000E6FC7
	public void hme(fb a)
	{
		if (a != null && this.klp.Contains(a))
		{
			this.klp.Remove(a);
			this.kls = true;
		}
	}

	// Token: 0x06001BFF RID: 7167 RVA: 0x000E8EB8 File Offset: 0x000E70B8
	[CompilerGenerated]
	private static void fsv(UpdateManager a)
	{
		UpdateManager.<klo>k__BackingField = a;
	}

	// Token: 0x06001C00 RID: 7168 RVA: 0x000E90A0 File Offset: 0x000E72A0
	private void ngi()
	{
		if (this.klu)
		{
			this.klr.RemoveAll(new Predicate<fd>(UpdateManager.<>c.<>9.dch));
			this.klu = false;
		}
		for (int i = 0; i < this.klr.Count; i++)
		{
			if (this.klr[i] != null)
			{
				this.klr[i].dcs();
			}
		}
	}

	// Token: 0x06001C01 RID: 7169 RVA: 0x000E911C File Offset: 0x000E731C
	private void cel()
	{
		if (this.klu)
		{
			this.klr.RemoveAll(new Predicate<fd>(UpdateManager.<>c.<>9.dch));
			this.klu = false;
		}
		for (int i = 0; i < this.klr.Count; i++)
		{
			if (this.klr[i] != null)
			{
				this.klr[i].dcs();
			}
		}
	}

	// Token: 0x06001C02 RID: 7170 RVA: 0x000E8BEB File Offset: 0x000E6DEB
	public void bsp(fb a)
	{
		if (a != null && !this.klp.Contains(a))
		{
			this.klp.Add(a);
		}
	}

	// Token: 0x06001C03 RID: 7171 RVA: 0x000E9198 File Offset: 0x000E7398
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void FixedUpdate()
	{
		if (this.klt)
		{
			this.klq.RemoveAll(new Predicate<fc>(UpdateManager.<>c.<>9.dcg));
			this.klt = false;
		}
		for (int i = 0; i < this.klq.Count; i++)
		{
			if (this.klq[i] != null)
			{
				this.klq[i].dcr();
			}
		}
	}

	// Token: 0x06001C04 RID: 7172 RVA: 0x000E9214 File Offset: 0x000E7414
	private void hjd()
	{
		if (this.kls)
		{
			this.klp.RemoveAll(new Predicate<fb>(UpdateManager.<>c.<>9.dcf));
			this.kls = false;
		}
		for (int i = 0; i < this.klp.Count; i++)
		{
			if (this.klp[i] != null)
			{
				this.klp[i].bbs();
			}
		}
	}

	// Token: 0x06001C05 RID: 7173 RVA: 0x000E9290 File Offset: 0x000E7490
	private void jqb()
	{
		if (this.klt)
		{
			this.klq.RemoveAll(new Predicate<fc>(UpdateManager.<>c.<>9.dcg));
			this.klt = false;
		}
		for (int i = 0; i < this.klq.Count; i++)
		{
			if (this.klq[i] != null)
			{
				this.klq[i].dcr();
			}
		}
	}

	// Token: 0x06001C06 RID: 7174 RVA: 0x000E8BEB File Offset: 0x000E6DEB
	public void luy(fb a)
	{
		if (a != null && !this.klp.Contains(a))
		{
			this.klp.Add(a);
		}
	}

	// Token: 0x06001C07 RID: 7175 RVA: 0x000E930C File Offset: 0x000E750C
	private void ntb()
	{
		if (this.kls)
		{
			this.klp.RemoveAll(new Predicate<fb>(UpdateManager.<>c.<>9.dcf));
			this.kls = false;
		}
		for (int i = 0; i < this.klp.Count; i++)
		{
			if (this.klp[i] != null)
			{
				this.klp[i].bbs();
			}
		}
	}

	// Token: 0x06001C08 RID: 7176 RVA: 0x000E9388 File Offset: 0x000E7588
	private void fpz()
	{
		if (this.klt)
		{
			this.klq.RemoveAll(new Predicate<fc>(UpdateManager.<>c.<>9.dcg));
			this.klt = false;
		}
		for (int i = 0; i < this.klq.Count; i++)
		{
			if (this.klq[i] != null)
			{
				this.klq[i].dcr();
			}
		}
	}

	// Token: 0x06001C09 RID: 7177 RVA: 0x000E8DA0 File Offset: 0x000E6FA0
	public void lvs(fc a)
	{
		if (a != null && this.klq.Contains(a))
		{
			this.klq.Remove(a);
			this.klt = true;
		}
	}

	// Token: 0x06001C0A RID: 7178 RVA: 0x000E9080 File Offset: 0x000E7280
	public void edi(fc a)
	{
		if (a != null && !this.klq.Contains(a))
		{
			this.klq.Add(a);
		}
	}

	// Token: 0x06001C0B RID: 7179 RVA: 0x000E9404 File Offset: 0x000E7604
	public void fbg()
	{
		Debug.Log(string.Format(a.mon(), this.klp.Count, this.klq.Count, this.klr.Count));
	}

	// Token: 0x06001C0C RID: 7180 RVA: 0x000E9450 File Offset: 0x000E7650
	public void lhh(fd a)
	{
		if (a != null && !this.klr.Contains(a))
		{
			this.klr.Add(a);
		}
	}

	// Token: 0x06001C0D RID: 7181 RVA: 0x000E8C0A File Offset: 0x000E6E0A
	public void doi(fd a)
	{
		if (a != null && this.klr.Contains(a))
		{
			this.klr.Remove(a);
			this.klu = true;
		}
	}

	// Token: 0x06001C0E RID: 7182 RVA: 0x000E9470 File Offset: 0x000E7670
	private void imb()
	{
		if (this.klt)
		{
			this.klq.RemoveAll(new Predicate<fc>(UpdateManager.<>c.<>9.dcg));
			this.klt = false;
		}
		for (int i = 0; i < this.klq.Count; i++)
		{
			if (this.klq[i] != null)
			{
				this.klq[i].dcr();
			}
		}
	}

	// Token: 0x06001C10 RID: 7184 RVA: 0x000E94EC File Offset: 0x000E76EC
	public void mgu()
	{
		Debug.Log(string.Format(a.moo(), this.klp.Count, this.klq.Count, this.klr.Count));
	}

	// Token: 0x06001C11 RID: 7185 RVA: 0x000E9450 File Offset: 0x000E7650
	public void dco(fd a)
	{
		if (a != null && !this.klr.Contains(a))
		{
			this.klr.Add(a);
		}
	}

	// Token: 0x06001C12 RID: 7186 RVA: 0x000E8DC7 File Offset: 0x000E6FC7
	public void nzk(fb a)
	{
		if (a != null && this.klp.Contains(a))
		{
			this.klp.Remove(a);
			this.kls = true;
		}
	}

	// Token: 0x04000837 RID: 2103
	private List<fb> klp = new List<fb>();

	// Token: 0x04000838 RID: 2104
	private List<fc> klq = new List<fc>();

	// Token: 0x04000839 RID: 2105
	private List<fd> klr = new List<fd>();

	// Token: 0x0400083A RID: 2106
	private bool kls;

	// Token: 0x0400083B RID: 2107
	private bool klt;

	// Token: 0x0400083C RID: 2108
	private bool klu;
}
