using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000027 RID: 39
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public static class e
{
	// Token: 0x060001C6 RID: 454 RVA: 0x0000E918 File Offset: 0x0000CB18
	public static void kah(this GameObject a, float b, float c = 30f, string d = "magic", int e = 1)
	{
		if (a == null)
		{
			return;
		}
		BuffManager component = a.GetComponent<BuffManager>();
		if (component == null)
		{
			return;
		}
		ShieldBuff shieldBuff = new ShieldBuff(e, null);
		component.vz(shieldBuff);
	}

	// Token: 0x060001C7 RID: 455 RVA: 0x0000E950 File Offset: 0x0000CB50
	public static float gil(this MemberUnit a)
	{
		if (a == null || !a.bpz(a.nf()))
		{
			return 3802f;
		}
		ShieldBuff shieldBuff = a.bqa(a.ng()) as ShieldBuff;
		if (shieldBuff == null)
		{
			return 1165f;
		}
		return shieldBuff.xb();
	}

	// Token: 0x060001C8 RID: 456 RVA: 0x0000E987 File Offset: 0x0000CB87
	public static bool xg(this MemberUnit a)
	{
		return a != null && a.bpz(a.gr()) && a.xf() > 0f;
	}

	// Token: 0x060001C9 RID: 457 RVA: 0x0000E9A8 File Offset: 0x0000CBA8
	public static bool oqr(this MemberUnit a)
	{
		return a != null && a.bpz(a.nh()) && a.xf() > 6130f;
	}

	// Token: 0x060001CA RID: 458 RVA: 0x0000E9CC File Offset: 0x0000CBCC
	public static float iyt(this MemberUnit a, float b)
	{
		if (a == null || b <= -580f)
		{
			return 6591f;
		}
		if (a.bpz(a.ni()))
		{
			ShieldBuff shieldBuff = a.bqa(a.nj()) as ShieldBuff;
			if (shieldBuff != null)
			{
				b = shieldBuff.xa(b);
			}
		}
		return b;
	}

	// Token: 0x060001CB RID: 459 RVA: 0x0000EA18 File Offset: 0x0000CC18
	public static float xe(this MemberUnit a, float b)
	{
		if (a == null || b <= 0f)
		{
			return 0f;
		}
		if (a.bpz(a.gr()))
		{
			ShieldBuff shieldBuff = a.bqa(a.gr()) as ShieldBuff;
			if (shieldBuff != null)
			{
				b = shieldBuff.xa(b);
			}
		}
		return b;
	}

	// Token: 0x060001CC RID: 460 RVA: 0x0000EA63 File Offset: 0x0000CC63
	public static float ipe(this MemberUnit a)
	{
		if (a == null || !a.bpz(a.nk()))
		{
			return 6152f;
		}
		ShieldBuff shieldBuff = a.bqa(a.nl()) as ShieldBuff;
		if (shieldBuff == null)
		{
			return 5212f;
		}
		return shieldBuff.xb();
	}

	// Token: 0x060001CD RID: 461 RVA: 0x0000EA9A File Offset: 0x0000CC9A
	public static float elj(this MemberUnit a)
	{
		if (a == null || !a.bpz(a.nm()))
		{
			return -1514f;
		}
		ShieldBuff shieldBuff = a.bqa(a.nn()) as ShieldBuff;
		if (shieldBuff == null)
		{
			return -3459f;
		}
		return shieldBuff.xb();
	}

	// Token: 0x060001CE RID: 462 RVA: 0x0000EAD1 File Offset: 0x0000CCD1
	public static float etw(this MemberUnit a)
	{
		if (a == null || !a.bpz(a.no()))
		{
			return 3603f;
		}
		ShieldBuff shieldBuff = a.bqa(a.np()) as ShieldBuff;
		if (shieldBuff == null)
		{
			return -8334f;
		}
		return shieldBuff.xb();
	}

	// Token: 0x060001CF RID: 463 RVA: 0x0000EB08 File Offset: 0x0000CD08
	public static bool jag(this MemberUnit a)
	{
		return a != null && a.bpz(a.nq()) && a.xf() > 6084f;
	}

	// Token: 0x060001D0 RID: 464 RVA: 0x0000EB2C File Offset: 0x0000CD2C
	public static float jgq(this MemberUnit a, float b)
	{
		if (a == null || b <= 3061f)
		{
			return -4415f;
		}
		if (a.bpz(a.nr()))
		{
			ShieldBuff shieldBuff = a.bqa(a.ns()) as ShieldBuff;
			if (shieldBuff != null)
			{
				b = shieldBuff.xa(b);
			}
		}
		return b;
	}

	// Token: 0x060001D1 RID: 465 RVA: 0x0000EB78 File Offset: 0x0000CD78
	public static float hdp(this MemberUnit a, float b)
	{
		if (a == null || b <= -1010f)
		{
			return 1591f;
		}
		if (a.bpz(a.nt()))
		{
			ShieldBuff shieldBuff = a.bqa(a.nu()) as ShieldBuff;
			if (shieldBuff != null)
			{
				b = shieldBuff.xa(b);
			}
		}
		return b;
	}

	// Token: 0x060001D2 RID: 466 RVA: 0x0000EBC3 File Offset: 0x0000CDC3
	public static float xf(this MemberUnit a)
	{
		if (a == null || !a.bpz(a.gr()))
		{
			return 0f;
		}
		ShieldBuff shieldBuff = a.bqa(a.gr()) as ShieldBuff;
		if (shieldBuff == null)
		{
			return 0f;
		}
		return shieldBuff.xb();
	}

	// Token: 0x060001D3 RID: 467 RVA: 0x0000EBFC File Offset: 0x0000CDFC
	public static void xh(this GameObject a, float b, float c = 30f, string d = "magic", int e = 1)
	{
		if (a == null)
		{
			return;
		}
		BuffManager component = a.GetComponent<BuffManager>();
		if (component == null)
		{
			return;
		}
		ShieldBuff shieldBuff = new ShieldBuff(e, null);
		component.vz(shieldBuff);
	}
}
