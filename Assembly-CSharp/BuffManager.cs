using System;
using System.Collections.Generic;
using System.Linq;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200001C RID: 28
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class BuffManager : MonoBehaviour
{
	// Token: 0x060000EF RID: 239 RVA: 0x000093BB File Offset: 0x000075BB
	public void ein(string a)
	{
		if (this.jce == null)
		{
			return;
		}
		if (this.jce.bpz(a))
		{
			this.jce.bqa(a).vs();
			this.jce.bqc(a);
		}
	}

	// Token: 0x060000F0 RID: 240 RVA: 0x000093BB File Offset: 0x000075BB
	public void wa(string a)
	{
		if (this.jce == null)
		{
			return;
		}
		if (this.jce.bpz(a))
		{
			this.jce.bqa(a).vs();
			this.jce.bqc(a);
		}
	}

	// Token: 0x060000F1 RID: 241 RVA: 0x000093F4 File Offset: 0x000075F4
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		if (this.jce == null)
		{
			return;
		}
		this.jcf.Clear();
		foreach (Buff buff in new List<Buff>(this.jce.bqd()))
		{
			if (!buff.isPermanent && buff.remainingTime <= 0f)
			{
				this.jcf.Add(buff.vu());
			}
			buff.vt();
		}
		foreach (string text in this.jcf)
		{
			this.wa(text);
		}
	}

	// Token: 0x060000F2 RID: 242 RVA: 0x000094CC File Offset: 0x000076CC
	public void wb()
	{
		if (this.jce == null)
		{
			return;
		}
		foreach (string text in this.jce.activeBuffs.Keys.ToArray<string>())
		{
			this.wa(text);
		}
	}

	// Token: 0x060000F3 RID: 243 RVA: 0x00009514 File Offset: 0x00007714
	public void bpi(Buff a)
	{
		if (this.jce == null)
		{
			return;
		}
		string text = a.vu();
		if (this.jce.bpz(text))
		{
			Buff buff = this.jce.bqa(text);
			if (a.isStackable)
			{
				buff.vv();
				return;
			}
			if (!buff.isPermanent)
			{
				float num = a.duration;
				MonsterUnit monsterUnit = this.jce as MonsterUnit;
				if (monsterUnit != null && monsterUnit.dgb(text))
				{
					num = monsterUnit.dgc(text, a.duration);
				}
				buff.remainingTime = num;
				return;
			}
		}
		else
		{
			MonsterUnit monsterUnit2 = this.jce as MonsterUnit;
			if (monsterUnit2 != null && monsterUnit2.dgb(text))
			{
				float num2 = monsterUnit2.dgc(text, a.duration);
				a.duration = num2;
				a.remainingTime = num2;
				bool isBoss = monsterUnit2.isBoss;
			}
			this.jce.bqb(text, a);
			a.vr(this.jce);
		}
	}

	// Token: 0x060000F4 RID: 244 RVA: 0x000095F8 File Offset: 0x000077F8
	public void ojl()
	{
		if (this.jce == null)
		{
			return;
		}
		foreach (string text in this.jce.activeBuffs.Keys.ToArray<string>())
		{
			this.wa(text);
		}
	}

	// Token: 0x060000F5 RID: 245 RVA: 0x00009640 File Offset: 0x00007840
	public void fg(Buff a)
	{
		if (this.jce == null)
		{
			return;
		}
		string text = a.vu();
		if (this.jce.bpz(text))
		{
			Buff buff = this.jce.bqa(text);
			if (a.isStackable)
			{
				buff.vv();
				return;
			}
			if (!buff.isPermanent)
			{
				float num = a.duration;
				MonsterUnit monsterUnit = this.jce as MonsterUnit;
				if (monsterUnit != null && monsterUnit.dgb(text))
				{
					num = monsterUnit.dgc(text, a.duration);
				}
				buff.remainingTime = num;
				return;
			}
		}
		else
		{
			MonsterUnit monsterUnit2 = this.jce as MonsterUnit;
			if (monsterUnit2 != null && monsterUnit2.dgb(text))
			{
				float num2 = monsterUnit2.dgc(text, a.duration);
				a.duration = num2;
				a.remainingTime = num2;
				bool isBoss = monsterUnit2.isBoss;
			}
			this.jce.bqb(text, a);
			a.vr(this.jce);
		}
	}

	// Token: 0x060000F6 RID: 246 RVA: 0x00009724 File Offset: 0x00007924
	private void clp()
	{
		if (this.jce == null)
		{
			return;
		}
		this.jcf.Clear();
		foreach (Buff buff in new List<Buff>(this.jce.bqd()))
		{
			if (!buff.isPermanent && buff.remainingTime <= 4079f)
			{
				this.jcf.Add(buff.vu());
			}
			buff.vt();
		}
		foreach (string text in this.jcf)
		{
			this.wa(text);
		}
	}

	// Token: 0x060000F7 RID: 247 RVA: 0x000097FC File Offset: 0x000079FC
	public void iws(MemberUnit a)
	{
		this.jce = a;
	}

	// Token: 0x060000F8 RID: 248 RVA: 0x00009808 File Offset: 0x00007A08
	private void ihj()
	{
		if (this.jce == null)
		{
			return;
		}
		this.jcf.Clear();
		foreach (Buff buff in new List<Buff>(this.jce.bqd()))
		{
			if (!buff.isPermanent && buff.remainingTime <= -1649f)
			{
				this.jcf.Add(buff.vu());
			}
			buff.vt();
		}
		foreach (string text in this.jcf)
		{
			this.wa(text);
		}
	}

	// Token: 0x060000F9 RID: 249 RVA: 0x000098E0 File Offset: 0x00007AE0
	public void kok(Buff a)
	{
		if (this.jce == null)
		{
			return;
		}
		string text = a.vu();
		if (this.jce.bpz(text))
		{
			Buff buff = this.jce.bqa(text);
			if (a.isStackable)
			{
				buff.vv();
				return;
			}
			if (!buff.isPermanent)
			{
				float num = a.duration;
				MonsterUnit monsterUnit = this.jce as MonsterUnit;
				if (monsterUnit != null && monsterUnit.dgb(text))
				{
					num = monsterUnit.dgc(text, a.duration);
				}
				buff.remainingTime = num;
				return;
			}
		}
		else
		{
			MonsterUnit monsterUnit2 = this.jce as MonsterUnit;
			if (monsterUnit2 != null && monsterUnit2.dgb(text))
			{
				float num2 = monsterUnit2.dgc(text, a.duration);
				a.duration = num2;
				a.remainingTime = num2;
				bool isBoss = monsterUnit2.isBoss;
			}
			this.jce.bqb(text, a);
			a.vr(this.jce);
		}
	}

	// Token: 0x060000FA RID: 250 RVA: 0x000099C4 File Offset: 0x00007BC4
	private void oar()
	{
		if (this.jce == null)
		{
			return;
		}
		this.jcf.Clear();
		foreach (Buff buff in new List<Buff>(this.jce.bqd()))
		{
			if (!buff.isPermanent && buff.remainingTime <= 3664f)
			{
				this.jcf.Add(buff.vu());
			}
			buff.vt();
		}
		foreach (string text in this.jcf)
		{
			this.wa(text);
		}
	}

	// Token: 0x060000FB RID: 251 RVA: 0x000097FC File Offset: 0x000079FC
	public void vy(MemberUnit a)
	{
		this.jce = a;
	}

	// Token: 0x060000FC RID: 252 RVA: 0x00009A9C File Offset: 0x00007C9C
	private void cul()
	{
		if (this.jce == null)
		{
			return;
		}
		this.jcf.Clear();
		foreach (Buff buff in new List<Buff>(this.jce.bqd()))
		{
			if (!buff.isPermanent && buff.remainingTime <= 8304f)
			{
				this.jcf.Add(buff.vu());
			}
			buff.vt();
		}
		foreach (string text in this.jcf)
		{
			this.wa(text);
		}
	}

	// Token: 0x060000FD RID: 253 RVA: 0x00009B74 File Offset: 0x00007D74
	public void jmv()
	{
		if (this.jce == null)
		{
			return;
		}
		foreach (string text in this.jce.activeBuffs.Keys.ToArray<string>())
		{
			this.wa(text);
		}
	}

	// Token: 0x060000FE RID: 254 RVA: 0x00009BBC File Offset: 0x00007DBC
	public void vz(Buff a)
	{
		if (this.jce == null)
		{
			return;
		}
		string text = a.vu();
		if (this.jce.bpz(text))
		{
			Buff buff = this.jce.bqa(text);
			if (a.isStackable)
			{
				buff.vv();
				return;
			}
			if (!buff.isPermanent)
			{
				float num = a.duration;
				MonsterUnit monsterUnit = this.jce as MonsterUnit;
				if (monsterUnit != null && monsterUnit.dgb(text))
				{
					num = monsterUnit.dgc(text, a.duration);
				}
				buff.remainingTime = num;
				return;
			}
		}
		else
		{
			MonsterUnit monsterUnit2 = this.jce as MonsterUnit;
			if (monsterUnit2 != null && monsterUnit2.dgb(text))
			{
				float num2 = monsterUnit2.dgc(text, a.duration);
				a.duration = num2;
				a.remainingTime = num2;
				bool isBoss = monsterUnit2.isBoss;
			}
			this.jce.bqb(text, a);
			a.vr(this.jce);
		}
	}

	// Token: 0x060000FF RID: 255 RVA: 0x00009CA0 File Offset: 0x00007EA0
	public void frj(Buff a)
	{
		if (this.jce == null)
		{
			return;
		}
		string text = a.vu();
		if (this.jce.bpz(text))
		{
			Buff buff = this.jce.bqa(text);
			if (a.isStackable)
			{
				buff.vv();
				return;
			}
			if (!buff.isPermanent)
			{
				float num = a.duration;
				MonsterUnit monsterUnit = this.jce as MonsterUnit;
				if (monsterUnit != null && monsterUnit.dgb(text))
				{
					num = monsterUnit.dgc(text, a.duration);
				}
				buff.remainingTime = num;
				return;
			}
		}
		else
		{
			MonsterUnit monsterUnit2 = this.jce as MonsterUnit;
			if (monsterUnit2 != null && monsterUnit2.dgb(text))
			{
				float num2 = monsterUnit2.dgc(text, a.duration);
				a.duration = num2;
				a.remainingTime = num2;
				bool isBoss = monsterUnit2.isBoss;
			}
			this.jce.bqb(text, a);
			a.vr(this.jce);
		}
	}

	// Token: 0x06000101 RID: 257 RVA: 0x000097FC File Offset: 0x000079FC
	public void lef(MemberUnit a)
	{
		this.jce = a;
	}

	// Token: 0x0400005F RID: 95
	private MemberUnit jce;

	// Token: 0x04000060 RID: 96
	private List<string> jcf = new List<string>();
}
