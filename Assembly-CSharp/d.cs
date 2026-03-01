using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;

// Token: 0x02000025 RID: 37
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public static class d
{
	// Token: 0x0600019F RID: 415 RVA: 0x0000DD36 File Offset: 0x0000BF36
	public static bool hcr(this MemberUnit a)
	{
		return a.bpz(a.mv());
	}

	// Token: 0x060001A0 RID: 416 RVA: 0x0000DD43 File Offset: 0x0000BF43
	public static bool xl(this MemberUnit a)
	{
		return a.bpz(a.mw());
	}

	// Token: 0x060001A1 RID: 417 RVA: 0x0000DD50 File Offset: 0x0000BF50
	public static bool ww(this MemberUnit a)
	{
		return a.bpz(a.gs());
	}

	// Token: 0x060001A2 RID: 418 RVA: 0x0000DD5D File Offset: 0x0000BF5D
	public static bool lht(this MemberUnit a)
	{
		return a.bpz(a.mx());
	}

	// Token: 0x060001A3 RID: 419 RVA: 0x0000DD6A File Offset: 0x0000BF6A
	public static bool ghr(this MemberUnit a)
	{
		return a.bpz(a.my());
	}

	// Token: 0x060001A4 RID: 420 RVA: 0x0000DD78 File Offset: 0x0000BF78
	public static float wx(this MemberUnit a)
	{
		RageBuff rageBuff = a.bqa(a.gs()) as RageBuff;
		if (rageBuff != null)
		{
			return rageBuff.wu();
		}
		return 1f;
	}

	// Token: 0x060001A5 RID: 421 RVA: 0x0000DDA8 File Offset: 0x0000BFA8
	public static float wy(this MemberUnit a)
	{
		RageBuff rageBuff = a.bqa(a.gs()) as RageBuff;
		if (rageBuff != null)
		{
			return rageBuff.wv();
		}
		return 1f;
	}
}
