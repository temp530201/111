using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000209 RID: 521
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public static class hj
{
	// Token: 0x06002AFC RID: 11004 RVA: 0x00154181 File Offset: 0x00152381
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public static void ClosePanel(this PnAltarTalk panel)
	{
		if (panel != null)
		{
			panel.elk();
		}
	}

	// Token: 0x06002AFD RID: 11005 RVA: 0x00154192 File Offset: 0x00152392
	public static void elq(this PnAltarTalk a, Action b)
	{
		if (a != null)
		{
			a.onDialogueEnd = b;
		}
	}

	// Token: 0x06002AFE RID: 11006 RVA: 0x001541A4 File Offset: 0x001523A4
	public static void elo(this PnAltarTalk a, string b)
	{
		if (a != null)
		{
			a.ell(b);
		}
	}

	// Token: 0x06002AFF RID: 11007 RVA: 0x00154192 File Offset: 0x00152392
	public static void gfo(this PnAltarTalk a, Action b)
	{
		if (a != null)
		{
			a.onDialogueEnd = b;
		}
	}

	// Token: 0x06002B00 RID: 11008 RVA: 0x001541B8 File Offset: 0x001523B8
	public static void edv(this PnAltarTalk a, string b, float c)
	{
		if (a != null)
		{
			a.elb(c, b, default(Color), false, false);
		}
	}

	// Token: 0x06002B01 RID: 11009 RVA: 0x001541A4 File Offset: 0x001523A4
	public static void cha(this PnAltarTalk a, string b)
	{
		if (a != null)
		{
			a.ell(b);
		}
	}

	// Token: 0x06002B02 RID: 11010 RVA: 0x00154192 File Offset: 0x00152392
	public static void bqx(this PnAltarTalk a, Action b)
	{
		if (a != null)
		{
			a.onDialogueEnd = b;
		}
	}

	// Token: 0x06002B03 RID: 11011 RVA: 0x001541E4 File Offset: 0x001523E4
	public static void nrb(this PnAltarTalk a, string b, float c)
	{
		if (a != null)
		{
			a.elb(c, b, default(Color), false, false);
		}
	}

	// Token: 0x06002B04 RID: 11012 RVA: 0x00154210 File Offset: 0x00152410
	public static void elr(this PnAltarTalk a, string b, string c, float d = 5f)
	{
		if (a != null && TownMng.kli != null && TownMng.kli.altar != null)
		{
			if (!string.IsNullOrEmpty(c))
			{
				AltarController component = TownMng.kli.altar.GetComponent<AltarController>();
				if (component != null)
				{
					component.xt(c);
				}
			}
			a.elb(d, b, default(Color), false, false);
		}
	}

	// Token: 0x06002B05 RID: 11013 RVA: 0x00154181 File Offset: 0x00152381
	public static void jrx(this PnAltarTalk panel)
	{
		if (panel != null)
		{
			panel.elk();
		}
	}

	// Token: 0x06002B06 RID: 11014 RVA: 0x00154280 File Offset: 0x00152480
	public static void osf(this PnAltarTalk a)
	{
		if (a != null)
		{
			a.gameObject.SetActive(true);
			a.elj();
		}
	}

	// Token: 0x06002B07 RID: 11015 RVA: 0x00154192 File Offset: 0x00152392
	public static void mbz(this PnAltarTalk a, Action b)
	{
		if (a != null)
		{
			a.onDialogueEnd = b;
		}
	}

	// Token: 0x06002B08 RID: 11016 RVA: 0x001541A4 File Offset: 0x001523A4
	public static void lig(this PnAltarTalk a, string b)
	{
		if (a != null)
		{
			a.ell(b);
		}
	}

	// Token: 0x06002B09 RID: 11017 RVA: 0x001542A0 File Offset: 0x001524A0
	public static void elp(this PnAltarTalk a, string b, float c)
	{
		if (a != null)
		{
			a.elb(c, b, default(Color), false, false);
		}
	}

	// Token: 0x06002B0A RID: 11018 RVA: 0x00154280 File Offset: 0x00152480
	public static void eln(this PnAltarTalk a)
	{
		if (a != null)
		{
			a.gameObject.SetActive(true);
			a.elj();
		}
	}

	// Token: 0x06002B0B RID: 11019 RVA: 0x00154192 File Offset: 0x00152392
	public static void nrp(this PnAltarTalk a, Action b)
	{
		if (a != null)
		{
			a.onDialogueEnd = b;
		}
	}
}
