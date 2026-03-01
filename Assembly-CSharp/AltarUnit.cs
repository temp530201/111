using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using Newtonsoft.Json;
using OPS.Obfuscator.Attribute;

// Token: 0x0200002B RID: 43
[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[Serializable]
public class AltarUnit
{
	// Token: 0x060002B5 RID: 693 RVA: 0x00015D60 File Offset: 0x00013F60
	public float dlu()
	{
		return float.Parse(iz.fnq(this.level.ToString()).lpd);
	}

	// Token: 0x060002B6 RID: 694 RVA: 0x00015D60 File Offset: 0x00013F60
	public float ctb()
	{
		return float.Parse(iz.fnq(this.level.ToString()).lpd);
	}

	// Token: 0x060002B7 RID: 695 RVA: 0x00015D7C File Offset: 0x00013F7C
	public int iap()
	{
		return int.Parse(iz.fnq(this.level.ToString()).lpb);
	}

	// Token: 0x17000009 RID: 9
	// (get) Token: 0x060002B8 RID: 696 RVA: 0x00015D98 File Offset: 0x00013F98
	public float npa
	{
		get
		{
			return float.Parse(iz.fnq(this.level.ToString()).lpa);
		}
	}

	// Token: 0x17000008 RID: 8
	// (get) Token: 0x060002B9 RID: 697 RVA: 0x00015DB4 File Offset: 0x00013FB4
	public bool noz
	{
		get
		{
			return iz.fnq(this.level.ToString()).loz == a.bca();
		}
	}

	// Token: 0x060002BA RID: 698 RVA: 0x00015DD5 File Offset: 0x00013FD5
	public void zt(int a)
	{
		this.level = a;
		this.currentRiteReadyProcess = 0f;
		this.riteReady = false;
		this.CDphase = false;
		this.riteCDremaining = 0f;
		this.current_rite_count = this.npe;
	}

	// Token: 0x1700000C RID: 12
	// (get) Token: 0x060002BB RID: 699 RVA: 0x00015E0E File Offset: 0x0001400E
	public int npd
	{
		get
		{
			return int.Parse(iz.fnq(this.level.ToString()).lpe);
		}
	}

	// Token: 0x060002BC RID: 700 RVA: 0x00015E2A File Offset: 0x0001402A
	public void zx()
	{
		if (this.current_rite_count < this.npe)
		{
			this.current_rite_count++;
		}
	}

	// Token: 0x060002BD RID: 701 RVA: 0x00015E48 File Offset: 0x00014048
	public bool lfx(string a)
	{
		if (string.IsNullOrEmpty(this.npf))
		{
			return false;
		}
		string[] array = this.npf.Split((char)(-14), StringSplitOptions.None);
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].Trim() == a)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x17000006 RID: 6
	// (get) Token: 0x060002BE RID: 702 RVA: 0x00015E94 File Offset: 0x00014094
	public int nox
	{
		get
		{
			return int.Parse(iz.fnq(this.level.ToString()).lou);
		}
	}

	// Token: 0x060002BF RID: 703 RVA: 0x00015EB0 File Offset: 0x000140B0
	public int hqi()
	{
		return int.Parse(iz.fnq(this.level.ToString()).lpc);
	}

	// Token: 0x060002C0 RID: 704 RVA: 0x00015ECC File Offset: 0x000140CC
	public void ncw()
	{
		int num = this.npe;
		this.level++;
		if (this.npe > num)
		{
			this.current_rite_count += this.npe - num;
		}
	}

	// Token: 0x060002C1 RID: 705 RVA: 0x00015F0C File Offset: 0x0001410C
	public bool dbf()
	{
		return this.current_rite_count < this.npe;
	}

	// Token: 0x1700000D RID: 13
	// (get) Token: 0x060002C2 RID: 706 RVA: 0x00015D7C File Offset: 0x00013F7C
	public int npe
	{
		get
		{
			return int.Parse(iz.fnq(this.level.ToString()).lpb);
		}
	}

	// Token: 0x060002C3 RID: 707 RVA: 0x00015F0C File Offset: 0x0001410C
	public bool zy()
	{
		return this.current_rite_count < this.npe;
	}

	// Token: 0x1700000B RID: 11
	// (get) Token: 0x060002C4 RID: 708 RVA: 0x00015D60 File Offset: 0x00013F60
	public float npc
	{
		get
		{
			return float.Parse(iz.fnq(this.level.ToString()).lpd);
		}
	}

	// Token: 0x060002C5 RID: 709 RVA: 0x00015F1C File Offset: 0x0001411C
	public bool ocz(string a)
	{
		if (string.IsNullOrEmpty(this.npf))
		{
			return false;
		}
		string[] array = this.npf.Split((char)(-60), StringSplitOptions.None);
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].Trim() == a)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060002C6 RID: 710 RVA: 0x00015F68 File Offset: 0x00014168
	public void zu()
	{
		int num = this.npe;
		this.level++;
		if (this.npe > num)
		{
			this.current_rite_count += this.npe - num;
		}
	}

	// Token: 0x060002C7 RID: 711 RVA: 0x00015FA8 File Offset: 0x000141A8
	public void lce()
	{
		if (this.current_rite_count > 0)
		{
			this.current_rite_count--;
		}
	}

	// Token: 0x060002C8 RID: 712 RVA: 0x00015FC1 File Offset: 0x000141C1
	public bool zv()
	{
		return this.current_rite_count > 0;
	}

	// Token: 0x060002C9 RID: 713 RVA: 0x00015FCC File Offset: 0x000141CC
	public void mef()
	{
		int num = this.npe;
		this.level++;
		if (this.npe > num)
		{
			this.current_rite_count += this.npe - num;
		}
	}

	// Token: 0x060002CA RID: 714 RVA: 0x00015F0C File Offset: 0x0001410C
	public bool ifi()
	{
		return this.current_rite_count < this.npe;
	}

	// Token: 0x060002CB RID: 715 RVA: 0x0001600C File Offset: 0x0001420C
	public int baa()
	{
		return AltarUnit.bab(this.npf);
	}

	// Token: 0x060002CC RID: 716 RVA: 0x00015FA8 File Offset: 0x000141A8
	public void flp()
	{
		if (this.current_rite_count > 0)
		{
			this.current_rite_count--;
		}
	}

	// Token: 0x17000007 RID: 7
	// (get) Token: 0x060002CD RID: 717 RVA: 0x00016019 File Offset: 0x00014219
	public bool noy
	{
		get
		{
			return iz.fnq(this.level.ToString()).lov == a.bca();
		}
	}

	// Token: 0x060002CE RID: 718 RVA: 0x0001603C File Offset: 0x0001423C
	public bool zz(string a)
	{
		if (string.IsNullOrEmpty(this.npf))
		{
			return false;
		}
		string[] array = this.npf.Split('|', StringSplitOptions.None);
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].Trim() == a)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060002CF RID: 719 RVA: 0x0001600C File Offset: 0x0001420C
	public int nxr()
	{
		return AltarUnit.bab(this.npf);
	}

	// Token: 0x060002D0 RID: 720 RVA: 0x0001600C File Offset: 0x0001420C
	public int cfu()
	{
		return AltarUnit.bab(this.npf);
	}

	// Token: 0x060002D2 RID: 722 RVA: 0x00015FA8 File Offset: 0x000141A8
	public void zw()
	{
		if (this.current_rite_count > 0)
		{
			this.current_rite_count--;
		}
	}

	// Token: 0x060002D3 RID: 723 RVA: 0x00015FC1 File Offset: 0x000141C1
	public bool yv()
	{
		return this.current_rite_count > 0;
	}

	// Token: 0x060002D4 RID: 724 RVA: 0x00016088 File Offset: 0x00014288
	public static int bab(string a)
	{
		if (string.IsNullOrEmpty(a))
		{
			return 0;
		}
		string[] array = a.Split('|', StringSplitOptions.None);
		int num = 0;
		for (int i = 0; i < array.Length; i++)
		{
			if (!string.IsNullOrEmpty(array[i].Trim()))
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x060002D5 RID: 725 RVA: 0x00015D7C File Offset: 0x00013F7C
	public int hpk()
	{
		return int.Parse(iz.fnq(this.level.ToString()).lpb);
	}

	// Token: 0x060002D6 RID: 726 RVA: 0x00015FA8 File Offset: 0x000141A8
	public void lxc()
	{
		if (this.current_rite_count > 0)
		{
			this.current_rite_count--;
		}
	}

	// Token: 0x060002D7 RID: 727 RVA: 0x000160D0 File Offset: 0x000142D0
	public bool mjd(string a)
	{
		if (string.IsNullOrEmpty(this.npf))
		{
			return false;
		}
		string[] array = this.npf.Split((char)(-50), StringSplitOptions.None);
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].Trim() == a)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060002D8 RID: 728 RVA: 0x00015EB0 File Offset: 0x000140B0
	public int ehd()
	{
		return int.Parse(iz.fnq(this.level.ToString()).lpc);
	}

	// Token: 0x1700000A RID: 10
	// (get) Token: 0x060002D9 RID: 729 RVA: 0x00015EB0 File Offset: 0x000140B0
	[JsonIgnore]
	public int npb
	{
		get
		{
			return int.Parse(iz.fnq(this.level.ToString()).lpc);
		}
	}

	// Token: 0x060002DA RID: 730 RVA: 0x0001611C File Offset: 0x0001431C
	public void gxq()
	{
		int num = this.npe;
		this.level++;
		if (this.npe > num)
		{
			this.current_rite_count += this.npe - num;
		}
	}

	// Token: 0x060002DB RID: 731 RVA: 0x00015F0C File Offset: 0x0001410C
	public bool gwy()
	{
		return this.current_rite_count < this.npe;
	}

	// Token: 0x060002DC RID: 732 RVA: 0x0001615C File Offset: 0x0001435C
	public void jqm()
	{
		int num = this.npe;
		this.level++;
		if (this.npe > num)
		{
			this.current_rite_count += this.npe - num;
		}
	}

	// Token: 0x060002DD RID: 733 RVA: 0x0001619C File Offset: 0x0001439C
	public string dxn()
	{
		return iz.fnq(this.level.ToString()).lpg;
	}

	// Token: 0x060002DE RID: 734 RVA: 0x000161B4 File Offset: 0x000143B4
	public bool imy(string a)
	{
		if (string.IsNullOrEmpty(this.npf))
		{
			return false;
		}
		string[] array = this.npf.Split((char)(-98), StringSplitOptions.None);
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].Trim() == a)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x1700000E RID: 14
	// (get) Token: 0x060002DF RID: 735 RVA: 0x0001619C File Offset: 0x0001439C
	public string npf
	{
		get
		{
			return iz.fnq(this.level.ToString()).lpg;
		}
	}

	// Token: 0x060002E0 RID: 736 RVA: 0x00015F0C File Offset: 0x0001410C
	public bool emj()
	{
		return this.current_rite_count < this.npe;
	}

	// Token: 0x060002E1 RID: 737 RVA: 0x00015D60 File Offset: 0x00013F60
	public float jca()
	{
		return float.Parse(iz.fnq(this.level.ToString()).lpd);
	}

	// Token: 0x060002E2 RID: 738 RVA: 0x00016200 File Offset: 0x00014400
	public bool kww()
	{
		return iz.fnq(this.level.ToString()).lov == a.bcp();
	}

	// Token: 0x060002E3 RID: 739 RVA: 0x00015D7C File Offset: 0x00013F7C
	public int oua()
	{
		return int.Parse(iz.fnq(this.level.ToString()).lpb);
	}

	// Token: 0x040000B7 RID: 183
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int level;

	// Token: 0x040000B8 RID: 184
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool CDphase;

	// Token: 0x040000B9 RID: 185
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float riteCDremaining;

	// Token: 0x040000BA RID: 186
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int current_rite_count;

	// Token: 0x040000BB RID: 187
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float currentRiteReadyProcess;

	// Token: 0x040000BC RID: 188
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool riteReady;
}
