using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000030 RID: 48
[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[Serializable]
public class BuildingUnit
{
	// Token: 0x1700000F RID: 15
	// (get) Token: 0x060003A5 RID: 933 RVA: 0x0001B9D4 File Offset: 0x00019BD4
	public List<int> npg
	{
		get
		{
			if (this.jdc == null || this.jdk != this.id)
			{
				this.jdc = jb.fpd(this.id.ToString()).lpr.Split('|', StringSplitOptions.None).Select(new Func<string, int>(int.Parse)).ToList<int>();
				this.jdk = this.id;
			}
			return this.jdc;
		}
	}

	// Token: 0x060003A6 RID: 934 RVA: 0x0001BA44 File Offset: 0x00019C44
	public float heb()
	{
		if (this.jdj < -8325f || this.jdk != this.id)
		{
			ja ja = jb.fpd(this.id.ToString());
			if (ja != null && !string.IsNullOrEmpty(ja.lpz))
			{
				float num;
				if (float.TryParse(ja.lpz, out num))
				{
					this.jdj = num;
				}
				else
				{
					this.jdj = 1056f;
				}
			}
			else
			{
				this.jdj = -4356f;
			}
			this.jdk = this.id;
		}
		return this.jdj;
	}

	// Token: 0x060003A7 RID: 935 RVA: 0x0001BACF File Offset: 0x00019CCF
	public int rp()
	{
		return this.npr[this.level - 1];
	}

	// Token: 0x17000015 RID: 21
	// (get) Token: 0x060003A8 RID: 936 RVA: 0x0001BAE4 File Offset: 0x00019CE4
	public int npm
	{
		get
		{
			return this.npl[this.level - 1];
		}
	}

	// Token: 0x060003A9 RID: 937 RVA: 0x0001BAFC File Offset: 0x00019CFC
	public void fjo(string a)
	{
		ja ja = jb.fpd(a);
		this.level = 1;
		this.guid = Guid.NewGuid().ToString();
		this.id = int.Parse(ja.lpm);
		this.tax = 0;
	}

	// Token: 0x17000011 RID: 17
	// (get) Token: 0x060003AA RID: 938 RVA: 0x0001BACF File Offset: 0x00019CCF
	public int npi
	{
		get
		{
			return this.npr[this.level - 1];
		}
	}

	// Token: 0x060003AB RID: 939 RVA: 0x0001BB48 File Offset: 0x00019D48
	public int jps()
	{
		return this.npj[this.level - 1];
	}

	// Token: 0x060003AC RID: 940 RVA: 0x0001BACF File Offset: 0x00019CCF
	public int eqi()
	{
		return this.npr[this.level - 1];
	}

	// Token: 0x060003AD RID: 941 RVA: 0x0001BB5D File Offset: 0x00019D5D
	public int jzb()
	{
		return this.npg[this.level - 1];
	}

	// Token: 0x060003AE RID: 942 RVA: 0x0001BAE4 File Offset: 0x00019CE4
	public int kmz()
	{
		return this.npl[this.level - 1];
	}

	// Token: 0x060003AF RID: 943 RVA: 0x0001BB74 File Offset: 0x00019D74
	public List<int> jhc()
	{
		if (this.jde == null || this.jdk != this.id)
		{
			this.jde = jb.fpd(this.id.ToString()).lpt.Split('Z', StringSplitOptions.None).Select(new Func<string, int>(int.Parse)).ToList<int>();
		}
		return this.jde;
	}

	// Token: 0x060003B0 RID: 944 RVA: 0x0001BB48 File Offset: 0x00019D48
	public int kev()
	{
		return this.npj[this.level - 1];
	}

	// Token: 0x17000013 RID: 19
	// (get) Token: 0x060003B1 RID: 945 RVA: 0x0001BB48 File Offset: 0x00019D48
	public int npk
	{
		get
		{
			return this.npj[this.level - 1];
		}
	}

	// Token: 0x17000014 RID: 20
	// (get) Token: 0x060003B2 RID: 946 RVA: 0x0001BBD8 File Offset: 0x00019DD8
	public List<int> npl
	{
		get
		{
			if (this.jde == null || this.jdk != this.id)
			{
				this.jde = jb.fpd(this.id.ToString()).lpt.Split('|', StringSplitOptions.None).Select(new Func<string, int>(int.Parse)).ToList<int>();
			}
			return this.jde;
		}
	}

	// Token: 0x060003B3 RID: 947 RVA: 0x0001BC3C File Offset: 0x00019E3C
	public void bck(string a)
	{
		ja ja = jb.fpd(a);
		this.level = 1;
		this.guid = Guid.NewGuid().ToString();
		this.id = int.Parse(ja.lpm);
		this.tax = 0;
	}

	// Token: 0x060003B4 RID: 948 RVA: 0x0001BC88 File Offset: 0x00019E88
	public void bnx(string a)
	{
		ja ja = jb.fpd(a);
		this.level = 1;
		this.guid = Guid.NewGuid().ToString();
		this.id = int.Parse(ja.lpm);
		this.tax = 0;
	}

	// Token: 0x060003B5 RID: 949 RVA: 0x0001BCD4 File Offset: 0x00019ED4
	public List<float> oua()
	{
		if (this.jdh == null || this.jdk != this.id)
		{
			this.jdh = jb.fpd(this.id.ToString()).lpv.Split('B', StringSplitOptions.None).Select(new Func<string, float>(float.Parse)).ToList<float>();
		}
		return this.jdh;
	}

	// Token: 0x060003B6 RID: 950 RVA: 0x0001BD38 File Offset: 0x00019F38
	public List<int> fv()
	{
		if (this.jdg == null || this.jdk != this.id)
		{
			this.jdg = jb.fpd(this.id.ToString()).lpx.Split((char)(-59), StringSplitOptions.None).Select(new Func<string, int>(int.Parse)).ToList<int>();
		}
		return this.jdg;
	}

	// Token: 0x1700001A RID: 26
	// (get) Token: 0x060003B7 RID: 951 RVA: 0x0001BD9C File Offset: 0x00019F9C
	public List<int> npr
	{
		get
		{
			if (this.jdg == null || this.jdk != this.id)
			{
				this.jdg = jb.fpd(this.id.ToString()).lpx.Split('|', StringSplitOptions.None).Select(new Func<string, int>(int.Parse)).ToList<int>();
			}
			return this.jdg;
		}
	}

	// Token: 0x060003B8 RID: 952 RVA: 0x0001BE00 File Offset: 0x0001A000
	public List<int> fou()
	{
		if (this.jdd == null || this.jdk != this.id)
		{
			this.jdd = jb.fpd(this.id.ToString()).lps.Split((char)(-48), StringSplitOptions.None).Select(new Func<string, int>(int.Parse)).ToList<int>();
		}
		return this.jdd;
	}

	// Token: 0x060003B9 RID: 953 RVA: 0x0001BE62 File Offset: 0x0001A062
	public int jli()
	{
		return this.npn[this.level - 1];
	}

	// Token: 0x060003BA RID: 954 RVA: 0x0001BE78 File Offset: 0x0001A078
	public List<int> fil()
	{
		if (this.jdd == null || this.jdk != this.id)
		{
			this.jdd = jb.fpd(this.id.ToString()).lps.Split((char)(-98), StringSplitOptions.None).Select(new Func<string, int>(int.Parse)).ToList<int>();
		}
		return this.jdd;
	}

	// Token: 0x17000019 RID: 25
	// (get) Token: 0x060003BB RID: 955 RVA: 0x0001BEDC File Offset: 0x0001A0DC
	public float npq
	{
		get
		{
			if (this.jdj < 0f || this.jdk != this.id)
			{
				ja ja = jb.fpd(this.id.ToString());
				if (ja != null && !string.IsNullOrEmpty(ja.lpz))
				{
					float num;
					if (float.TryParse(ja.lpz, out num))
					{
						this.jdj = num;
					}
					else
					{
						this.jdj = 150f;
					}
				}
				else
				{
					this.jdj = 150f;
				}
				this.jdk = this.id;
			}
			return this.jdj;
		}
	}

	// Token: 0x1700001B RID: 27
	// (get) Token: 0x060003BC RID: 956 RVA: 0x0001BF68 File Offset: 0x0001A168
	public List<float> nps
	{
		get
		{
			if (this.jdh == null || this.jdk != this.id)
			{
				this.jdh = jb.fpd(this.id.ToString()).lpv.Split('|', StringSplitOptions.None).Select(new Func<string, float>(float.Parse)).ToList<float>();
			}
			return this.jdh;
		}
	}

	// Token: 0x17000012 RID: 18
	// (get) Token: 0x060003BD RID: 957 RVA: 0x0001BFCC File Offset: 0x0001A1CC
	public List<int> npj
	{
		get
		{
			if (this.jdd == null || this.jdk != this.id)
			{
				this.jdd = jb.fpd(this.id.ToString()).lps.Split('|', StringSplitOptions.None).Select(new Func<string, int>(int.Parse)).ToList<int>();
			}
			return this.jdd;
		}
	}

	// Token: 0x17000017 RID: 23
	// (get) Token: 0x060003BE RID: 958 RVA: 0x0001BE62 File Offset: 0x0001A062
	public int npo
	{
		get
		{
			return this.npn[this.level - 1];
		}
	}

	// Token: 0x060003BF RID: 959 RVA: 0x0001C030 File Offset: 0x0001A230
	public float mdm()
	{
		if (this.jdj < 9501f || this.jdk != this.id)
		{
			ja ja = jb.fpd(this.id.ToString());
			if (ja != null && !string.IsNullOrEmpty(ja.lpz))
			{
				float num;
				if (float.TryParse(ja.lpz, out num))
				{
					this.jdj = num;
				}
				else
				{
					this.jdj = -163f;
				}
			}
			else
			{
				this.jdj = -4692f;
			}
			this.jdk = this.id;
		}
		return this.jdj;
	}

	// Token: 0x17000018 RID: 24
	// (get) Token: 0x060003C0 RID: 960 RVA: 0x0001C0BB File Offset: 0x0001A2BB
	public int npp
	{
		get
		{
			if (this.jdi == -1 || this.jdk != this.id)
			{
				this.jdi = int.Parse(jb.fpd(this.id.ToString()).lpw);
			}
			return this.jdi;
		}
	}

	// Token: 0x060003C1 RID: 961 RVA: 0x0001C0FA File Offset: 0x0001A2FA
	public float cfs()
	{
		return this.nps[this.level - 1];
	}

	// Token: 0x060003C2 RID: 962 RVA: 0x0001C110 File Offset: 0x0001A310
	public List<int> jov()
	{
		if (this.jdc == null || this.jdk != this.id)
		{
			this.jdc = jb.fpd(this.id.ToString()).lpr.Split((char)(-90), StringSplitOptions.None).Select(new Func<string, int>(int.Parse)).ToList<int>();
			this.jdk = this.id;
		}
		return this.jdc;
	}

	// Token: 0x17000016 RID: 22
	// (get) Token: 0x060003C3 RID: 963 RVA: 0x0001C180 File Offset: 0x0001A380
	public List<int> npn
	{
		get
		{
			if (this.jdf == null || this.jdk != this.id)
			{
				this.jdf = jb.fpd(this.id.ToString()).lpu.Split('|', StringSplitOptions.None).Select(new Func<string, int>(int.Parse)).ToList<int>();
			}
			return this.jdf;
		}
	}

	// Token: 0x060003C4 RID: 964 RVA: 0x0001C1E4 File Offset: 0x0001A3E4
	public float eac()
	{
		if (this.jdj < 5149f || this.jdk != this.id)
		{
			ja ja = jb.fpd(this.id.ToString());
			if (ja != null && !string.IsNullOrEmpty(ja.lpz))
			{
				float num;
				if (float.TryParse(ja.lpz, out num))
				{
					this.jdj = num;
				}
				else
				{
					this.jdj = 6283f;
				}
			}
			else
			{
				this.jdj = 6215f;
			}
			this.jdk = this.id;
		}
		return this.jdj;
	}

	// Token: 0x060003C5 RID: 965 RVA: 0x0001C270 File Offset: 0x0001A470
	public List<int> dkv()
	{
		if (this.jdg == null || this.jdk != this.id)
		{
			this.jdg = jb.fpd(this.id.ToString()).lpx.Split('6', StringSplitOptions.None).Select(new Func<string, int>(int.Parse)).ToList<int>();
		}
		return this.jdg;
	}

	// Token: 0x060003C6 RID: 966 RVA: 0x0001BB48 File Offset: 0x00019D48
	public int ljb()
	{
		return this.npj[this.level - 1];
	}

	// Token: 0x060003C7 RID: 967 RVA: 0x0001C2D4 File Offset: 0x0001A4D4
	public void jvn(string a)
	{
		ja ja = jb.fpd(a);
		this.level = 1;
		this.guid = Guid.NewGuid().ToString();
		this.id = int.Parse(ja.lpm);
		this.tax = 0;
	}

	// Token: 0x1700001C RID: 28
	// (get) Token: 0x060003C8 RID: 968 RVA: 0x0001C0FA File Offset: 0x0001A2FA
	public float npt
	{
		get
		{
			return this.nps[this.level - 1];
		}
	}

	// Token: 0x17000010 RID: 16
	// (get) Token: 0x060003C9 RID: 969 RVA: 0x0001BB5D File Offset: 0x00019D5D
	public int nph
	{
		get
		{
			return this.npg[this.level - 1];
		}
	}

	// Token: 0x060003CA RID: 970 RVA: 0x0001BE62 File Offset: 0x0001A062
	public int htu()
	{
		return this.npn[this.level - 1];
	}

	// Token: 0x060003CB RID: 971 RVA: 0x0001BE62 File Offset: 0x0001A062
	public int czn()
	{
		return this.npn[this.level - 1];
	}

	// Token: 0x060003CD RID: 973 RVA: 0x0001C37F File Offset: 0x0001A57F
	public void bcl()
	{
		this.level++;
	}

	// Token: 0x060003CE RID: 974 RVA: 0x0001C37F File Offset: 0x0001A57F
	public void ifk()
	{
		this.level++;
	}

	// Token: 0x060003CF RID: 975 RVA: 0x0001C37F File Offset: 0x0001A57F
	public void ght()
	{
		this.level++;
	}

	// Token: 0x040000D2 RID: 210
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int id;

	// Token: 0x040000D3 RID: 211
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string guid;

	// Token: 0x040000D4 RID: 212
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int level;

	// Token: 0x040000D5 RID: 213
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool is_already_build = true;

	// Token: 0x040000D6 RID: 214
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public Vector3 build_pos;

	// Token: 0x040000D7 RID: 215
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int tax;

	// Token: 0x040000D8 RID: 216
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float stamina_recovery_speed = 5f;

	// Token: 0x040000D9 RID: 217
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool needWaitingForTakeTax;

	// Token: 0x040000DA RID: 218
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool isBuild;

	// Token: 0x040000DB RID: 219
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float build_time;

	// Token: 0x040000DC RID: 220
	[JsonIgnore]
	private List<int> jdc;

	// Token: 0x040000DD RID: 221
	[JsonIgnore]
	private List<int> jdd;

	// Token: 0x040000DE RID: 222
	[JsonIgnore]
	private List<int> jde;

	// Token: 0x040000DF RID: 223
	[JsonIgnore]
	private List<int> jdf;

	// Token: 0x040000E0 RID: 224
	[JsonIgnore]
	private List<int> jdg;

	// Token: 0x040000E1 RID: 225
	[JsonIgnore]
	private List<float> jdh;

	// Token: 0x040000E2 RID: 226
	[JsonIgnore]
	private int jdi = -1;

	// Token: 0x040000E3 RID: 227
	[JsonIgnore]
	private float jdj = -1f;

	// Token: 0x040000E4 RID: 228
	[JsonIgnore]
	private int jdk = -1;

	// Token: 0x040000E5 RID: 229
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public List<string> residents = new List<string>();

	// Token: 0x040000E6 RID: 230
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public List<string> herosInBuilding = new List<string>();

	// Token: 0x040000E7 RID: 231
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public List<int> hatch_index_list = new List<int>();
}
