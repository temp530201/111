using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using <PrivateImplementationDetails>{C44006B3-5E18-4FDF-83B7-40FD29B03D55};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000171 RID: 369
[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[Serializable]
public class MonsterUnit : MemberUnit
{
	// Token: 0x170000D6 RID: 214
	// (get) Token: 0x06001D8E RID: 7566 RVA: 0x000F3458 File Offset: 0x000F1658
	public string nwe
	{
		get
		{
			return ld.gpx(this.id).mcf;
		}
	}

	// Token: 0x06001D8F RID: 7567 RVA: 0x0007C930 File Offset: 0x0007AB30
	public override Buff bqa(string a)
	{
		return base.bqa(a);
	}

	// Token: 0x06001D90 RID: 7568 RVA: 0x0007AA3D File Offset: 0x00078C3D
	public virtual void dir(string a)
	{
		base.bqc(a);
	}

	// Token: 0x06001D91 RID: 7569 RVA: 0x000F346C File Offset: 0x000F166C
	public int[] khn()
	{
		if (this.nwg == a.myi() || string.IsNullOrEmpty(this.nwg))
		{
			return new int[0];
		}
		string[] array = this.nwg.Split('\u001d', StringSplitOptions.None);
		int[] array2 = new int[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = int.Parse(array[i]);
		}
		return array2;
	}

	// Token: 0x06001D92 RID: 7570 RVA: 0x000F34D4 File Offset: 0x000F16D4
	public int[] jgr()
	{
		if (this.nwg == a.myj() || string.IsNullOrEmpty(this.nwg))
		{
			return new int[0];
		}
		string[] array = this.nwg.Split((char)(-23), StringSplitOptions.None);
		int[] array2 = new int[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = int.Parse(array[i]);
		}
		return array2;
	}

	// Token: 0x06001D93 RID: 7571 RVA: 0x0007C744 File Offset: 0x0007A944
	public virtual IEnumerable<Buff> opc()
	{
		return base.bqd();
	}

	// Token: 0x06001D94 RID: 7572 RVA: 0x000F3539 File Offset: 0x000F1739
	public string[] dft()
	{
		if (this.nwe == a.hlb() || string.IsNullOrEmpty(this.nwe))
		{
			return new string[0];
		}
		return this.nwe.Split('|', StringSplitOptions.None);
	}

	// Token: 0x06001D95 RID: 7573 RVA: 0x000F356F File Offset: 0x000F176F
	// Note: this type is marked as 'beforefieldinit'.
	static MonsterUnit()
	{
		b.b();
		MonsterUnit.knu = new HashSet<string>
		{
			a.gp(),
			a.gu(),
			a.gq()
		};
		MonsterUnit.knv = null;
	}

	// Token: 0x06001D96 RID: 7574 RVA: 0x000F35AC File Offset: 0x000F17AC
	public virtual void dyj(string a, float b, ch c, string d = "")
	{
		base.bpy(a, b, c, d);
		if (a == a.myk() && this.bps(a.myl()) <= -4627f)
		{
			Debug.Log(this.monsterName + a.mym());
		}
	}

	// Token: 0x170000DC RID: 220
	// (get) Token: 0x06001D97 RID: 7575 RVA: 0x000F35F8 File Offset: 0x000F17F8
	public string nwk
	{
		get
		{
			if (string.IsNullOrEmpty(this.extraDropItemRate))
			{
				return this.nwi;
			}
			if (this.nwi == a.hlb() || string.IsNullOrEmpty(this.nwi))
			{
				return this.extraDropItemRate;
			}
			return this.nwi + a.fss() + this.extraDropItemRate;
		}
	}

	// Token: 0x06001D98 RID: 7576 RVA: 0x000F3655 File Offset: 0x000F1855
	private string mgq()
	{
		return ld.gpx(this.id).mci;
	}

	// Token: 0x06001D99 RID: 7577 RVA: 0x000F3668 File Offset: 0x000F1868
	public void dgf(string a, string b)
	{
		lc lc = ld.gpx(a);
		this.id = a;
		this.monsterName = lc.mbl;
		this.guid = Guid.NewGuid().ToString();
		this.price = int.Parse(lc.mcd);
		this.isBoss = bool.Parse(lc.mce);
		this.level = b;
		this.maxHp = float.Parse(this.dgh(a, b).mcr) * (1f + TownMng.kli.dbr(a.myn()));
		this.hp = this.maxHp;
		this.attack = float.Parse(this.dgh(a, b).mcs);
		this.attackRange = float.Parse(this.dgh(a, b).mct);
		this.movespeed = float.Parse(this.dgh(a, b).mcw);
		this.attackSpeed = float.Parse(this.dgh(a, b).mcx);
		this.drop_exp = Mathf.FloorToInt((float)int.Parse(this.dgh(a, b).mcy) * (1f + TownMng.kli.dbr(a.bca())));
		this.drop_coin = int.Parse(this.dgh(a, b).mcz);
		this.drop_honor = int.Parse(this.dgh(a, b).mda);
		this.drop_hot = Mathf.FloorToInt((float)int.Parse(this.dgh(a, b).mdb) * (1f + TownMng.kli.dbr(a.fgv())) * (1f - TownMng.kli.dbr(a.myo())));
		this.hor_force = float.Parse(this.dgh(a, b).mcu);
		this.ver_force = float.Parse(this.dgh(a, b).mcv);
		this.mass = float.Parse(this.dgh(a, b).mdd);
		this.buff_chance = float.Parse(this.dgh(a, b).mdc);
		this.default_buff_id = lc.mca;
		this.is_buff_active = true;
	}

	// Token: 0x06001D9A RID: 7578 RVA: 0x000F3655 File Offset: 0x000F1855
	private string eym()
	{
		return ld.gpx(this.id).mci;
	}

	// Token: 0x170000DD RID: 221
	// (get) Token: 0x06001D9B RID: 7579 RVA: 0x000F388C File Offset: 0x000F1A8C
	public string nwl
	{
		get
		{
			return this.knt.ToString() + a.fss() + this.extraDropItemQuantity.ToString();
		}
	}

	// Token: 0x06001D9C RID: 7580 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void dgi()
	{
	}

	// Token: 0x06001D9D RID: 7581 RVA: 0x000F38B0 File Offset: 0x000F1AB0
	public float[] dfu()
	{
		if (this.nwf == a.hlb() || string.IsNullOrEmpty(this.nwf))
		{
			return new float[0];
		}
		string[] array = this.nwf.Split('|', StringSplitOptions.None);
		float[] array2 = new float[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = float.Parse(array[i]);
		}
		return array2;
	}

	// Token: 0x06001D9E RID: 7582 RVA: 0x0007C930 File Offset: 0x0007AB30
	public virtual Buff bxl(string a)
	{
		return base.bqa(a);
	}

	// Token: 0x06001D9F RID: 7583 RVA: 0x000F3915 File Offset: 0x000F1B15
	public override void bpt(string a, float b, ch c, string d = "")
	{
		if (this.isDead)
		{
			return;
		}
		base.bpt(a, b, c, d);
	}

	// Token: 0x06001DA0 RID: 7584 RVA: 0x000F392C File Offset: 0x000F1B2C
	public void kxv(string a)
	{
		if (!this.dgb(a))
		{
			return;
		}
		if (!this.ccBuffResistanceCount.ContainsKey(a))
		{
			this.ccBuffResistanceCount[a] = 0;
		}
		Dictionary<string, int> dictionary = this.ccBuffResistanceCount;
		int num = dictionary[a];
		dictionary[a] = num + 1;
		int num2 = this.ccBuffResistanceCount[a];
		this.dgd(a);
		if (num2 < 52)
		{
			int num3 = num2 + 1;
			Mathf.Clamp(8534f * (-384f - Mathf.Exp((float)(-(float)num3) / -54f)), 6142f, 5606f);
		}
	}

	// Token: 0x06001DA1 RID: 7585 RVA: 0x000F39BF File Offset: 0x000F1BBF
	public string fh()
	{
		return ld.gpx(this.id).mch;
	}

	// Token: 0x06001DA2 RID: 7586 RVA: 0x000F39D1 File Offset: 0x000F1BD1
	public virtual void dcr(string a, Buff b)
	{
		if (this.isDead)
		{
			return;
		}
		base.bqb(a, b);
	}

	// Token: 0x06001DA3 RID: 7587 RVA: 0x000F39D1 File Offset: 0x000F1BD1
	public override void bqb(string a, Buff b)
	{
		if (this.isDead)
		{
			return;
		}
		base.bqb(a, b);
	}

	// Token: 0x06001DA4 RID: 7588 RVA: 0x000F39E4 File Offset: 0x000F1BE4
	public string nla()
	{
		return this.knt.ToString() + a.myp() + this.extraDropItemQuantity.ToString();
	}

	// Token: 0x06001DA5 RID: 7589 RVA: 0x000F3A08 File Offset: 0x000F1C08
	private static void jdi()
	{
		if (MonsterUnit.knv != null)
		{
			return;
		}
		MonsterUnit.knv = new Dictionary<string, le>();
		foreach (le le in lf.gro())
		{
			int num = 1;
			while (num <= le.mco.Length && num <= 3)
			{
				string text = le.mco.Substring(le.mco.Length - num);
				if (Regex.IsMatch(text, a.myq()))
				{
					string text2 = le.mcp + a.myr() + text;
					if (!MonsterUnit.knv.ContainsKey(text2))
					{
						MonsterUnit.knv[text2] = le;
					}
				}
				num++;
			}
		}
		Debug.Log(string.Format(a.mys(), MonsterUnit.knv.Count));
	}

	// Token: 0x170000D9 RID: 217
	// (get) Token: 0x06001DA6 RID: 7590 RVA: 0x000F3655 File Offset: 0x000F1855
	private string nwh
	{
		get
		{
			return ld.gpx(this.id).mci;
		}
	}

	// Token: 0x06001DA7 RID: 7591 RVA: 0x000F3AF8 File Offset: 0x000F1CF8
	private static void dgg()
	{
		if (MonsterUnit.knv != null)
		{
			return;
		}
		MonsterUnit.knv = new Dictionary<string, le>();
		foreach (le le in lf.gro())
		{
			int num = 1;
			while (num <= le.mco.Length && num <= 3)
			{
				string text = le.mco.Substring(le.mco.Length - num);
				if (Regex.IsMatch(text, a.myt()))
				{
					string text2 = le.mcp + a.fss() + text;
					if (!MonsterUnit.knv.ContainsKey(text2))
					{
						MonsterUnit.knv[text2] = le;
					}
				}
				num++;
			}
		}
		Debug.Log(string.Format(a.myu(), MonsterUnit.knv.Count));
	}

	// Token: 0x06001DA8 RID: 7592 RVA: 0x0007C930 File Offset: 0x0007AB30
	public virtual Buff cxd(string a)
	{
		return base.bqa(a);
	}

	// Token: 0x06001DA9 RID: 7593 RVA: 0x000F3BE8 File Offset: 0x000F1DE8
	public void hrf(string a)
	{
		if (!this.dgb(a))
		{
			return;
		}
		if (!this.ccBuffResistanceCount.ContainsKey(a))
		{
			this.ccBuffResistanceCount[a] = 0;
		}
		Dictionary<string, int> dictionary = this.ccBuffResistanceCount;
		int num = dictionary[a];
		dictionary[a] = num + 1;
		int num2 = this.ccBuffResistanceCount[a];
		this.dgd(a);
		if (num2 < -23)
		{
			int num3 = num2 + 1;
			Mathf.Clamp(5291f * (-7066f - Mathf.Exp((float)(-(float)num3) / 202f)), 4463f, -4647f);
		}
	}

	// Token: 0x06001DAA RID: 7594 RVA: 0x0007C744 File Offset: 0x0007A944
	public override IEnumerable<Buff> bqd()
	{
		return base.bqd();
	}

	// Token: 0x06001DAB RID: 7595 RVA: 0x000F3C7C File Offset: 0x000F1E7C
	public string iii()
	{
		if (string.IsNullOrEmpty(this.extraDropItemRate))
		{
			return this.nwi;
		}
		if (this.nwi == a.myv() || string.IsNullOrEmpty(this.nwi))
		{
			return this.extraDropItemRate;
		}
		return this.nwi + a.myw() + this.extraDropItemRate;
	}

	// Token: 0x06001DAC RID: 7596 RVA: 0x000F3CDC File Offset: 0x000F1EDC
	public float[] kgg()
	{
		if (this.nwf == a.myx() || string.IsNullOrEmpty(this.nwf))
		{
			return new float[0];
		}
		string[] array = this.nwf.Split('0', StringSplitOptions.None);
		float[] array2 = new float[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = float.Parse(array[i]);
		}
		return array2;
	}

	// Token: 0x06001DAD RID: 7597 RVA: 0x000F3458 File Offset: 0x000F1658
	public string ngm()
	{
		return ld.gpx(this.id).mcf;
	}

	// Token: 0x06001DAE RID: 7598 RVA: 0x000F3D44 File Offset: 0x000F1F44
	public virtual void kex(string a, float b, ch c, string d = "")
	{
		base.bpy(a, b, c, d);
		if (a == a.myy() && this.bps(a.myz()) <= -9061f)
		{
			Debug.Log(this.monsterName + a.mza());
		}
	}

	// Token: 0x06001DAF RID: 7599 RVA: 0x000F3D90 File Offset: 0x000F1F90
	public bool dgb(string a)
	{
		return MonsterUnit.knu.Contains(a);
	}

	// Token: 0x06001DB0 RID: 7600 RVA: 0x0007AA3D File Offset: 0x00078C3D
	public override void bqc(string a)
	{
		base.bqc(a);
	}

	// Token: 0x06001DB1 RID: 7601 RVA: 0x000F3D9D File Offset: 0x000F1F9D
	private string eyl()
	{
		return ld.gpx(this.id).mcj;
	}

	// Token: 0x06001DB2 RID: 7602 RVA: 0x000F3DAF File Offset: 0x000F1FAF
	public string due()
	{
		return ld.gpx(this.id).mcg;
	}

	// Token: 0x06001DB3 RID: 7603 RVA: 0x000F3DAF File Offset: 0x000F1FAF
	public string nab()
	{
		return ld.gpx(this.id).mcg;
	}

	// Token: 0x06001DB4 RID: 7604 RVA: 0x000F3DC4 File Offset: 0x000F1FC4
	public string nlj()
	{
		if (string.IsNullOrEmpty(this.extraDropItemRate))
		{
			return this.nwi;
		}
		if (this.nwi == a.mzb() || string.IsNullOrEmpty(this.nwi))
		{
			return this.extraDropItemRate;
		}
		return this.nwi + a.mzc() + this.extraDropItemRate;
	}

	// Token: 0x06001DB5 RID: 7605 RVA: 0x000F39BF File Offset: 0x000F1BBF
	public string nco()
	{
		return ld.gpx(this.id).mch;
	}

	// Token: 0x06001DB6 RID: 7606 RVA: 0x000F3915 File Offset: 0x000F1B15
	public virtual void fzv(string a, float b, ch c, string d = "")
	{
		if (this.isDead)
		{
			return;
		}
		base.bpt(a, b, c, d);
	}

	// Token: 0x06001DB7 RID: 7607 RVA: 0x000F3E24 File Offset: 0x000F2024
	public float bqw(string a, float b)
	{
		if (!this.isBoss)
		{
			return b;
		}
		string text = a.ToLower();
		if (text == a.mzd())
		{
			return 3859f;
		}
		if (text == a.mze())
		{
			return 8958f;
		}
		if (!(text == a.mzf()))
		{
			return b;
		}
		return b * -6501f;
	}

	// Token: 0x06001DB8 RID: 7608 RVA: 0x000F3E80 File Offset: 0x000F2080
	public int[] bh()
	{
		if (this.nwg == a.mzg() || string.IsNullOrEmpty(this.nwg))
		{
			return new int[0];
		}
		string[] array = this.nwg.Split('\u0011', StringSplitOptions.None);
		int[] array2 = new int[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = int.Parse(array[i]);
		}
		return array2;
	}

	// Token: 0x06001DB9 RID: 7609 RVA: 0x000F3EE8 File Offset: 0x000F20E8
	public override float bps(string a)
	{
		float num = this.bpr(a);
		if (a == a.erw())
		{
			num *= (float)(this.is_buff_active ? 1 : 0);
		}
		float num2 = base.bqp(a);
		if (num2 != 0f)
		{
			return num * (1f + num2);
		}
		return num;
	}

	// Token: 0x06001DBB RID: 7611 RVA: 0x0007C930 File Offset: 0x0007AB30
	public virtual Buff erm(string a)
	{
		return base.bqa(a);
	}

	// Token: 0x06001DBC RID: 7612 RVA: 0x000F3F9C File Offset: 0x000F219C
	public int[] dfv()
	{
		if (this.nwg == a.hlb() || string.IsNullOrEmpty(this.nwg))
		{
			return new int[0];
		}
		string[] array = this.nwg.Split('|', StringSplitOptions.None);
		int[] array2 = new int[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = int.Parse(array[i]);
		}
		return array2;
	}

	// Token: 0x06001DBD RID: 7613 RVA: 0x000F4004 File Offset: 0x000F2204
	protected virtual float kud(string a)
	{
		uint num = <PrivateImplementationDetails>.ComputeStringHash(a);
		if (num <= 46U)
		{
			if (num <= 68U)
			{
				if (num != 92U)
				{
					if (num == 4294967208U)
					{
						if (a == a.mzi())
						{
							return this.maxHp;
						}
					}
				}
				else if (a == a.mzj())
				{
					return this.attack;
				}
			}
			else if (num != 4294967261U)
			{
				if (num == 4294967245U)
				{
					if (a == a.mzh())
					{
						return this.hp;
					}
				}
			}
			else if (a == a.mzm())
			{
				return this.hor_force;
			}
		}
		else if (num <= 95U)
		{
			if (num != 4294967279U)
			{
				if (num == 4294967271U)
				{
					if (a == a.mzl())
					{
						return this.attackSpeed;
					}
				}
			}
			else if (a == a.mzk())
			{
				return this.movespeed;
			}
		}
		else if (num != 4294967292U)
		{
			if (num == 4294967251U)
			{
				if (a == a.mzo())
				{
					return this.buff_chance;
				}
			}
		}
		else if (a == a.mzn())
		{
			return this.ver_force;
		}
		return -2305f;
	}

	// Token: 0x06001DBE RID: 7614 RVA: 0x000F4134 File Offset: 0x000F2334
	protected virtual float eee(string a)
	{
		uint num = <PrivateImplementationDetails>.ComputeStringHash(a);
		if (num <= 62U)
		{
			if (num <= 2U)
			{
				if (num != 4294967211U)
				{
					if (num == 4294967228U)
					{
						if (a == a.mzq())
						{
							return this.maxHp;
						}
					}
				}
				else if (a == a.mzr())
				{
					return this.attack;
				}
			}
			else if (num != 4294967243U)
			{
				if (num == 87U)
				{
					if (a == a.mzp())
					{
						return this.hp;
					}
				}
			}
			else if (a == a.mzu())
			{
				return this.hor_force;
			}
		}
		else if (num <= 30U)
		{
			if (num != 97U)
			{
				if (num == 4294967294U)
				{
					if (a == a.mzt())
					{
						return this.attackSpeed;
					}
				}
			}
			else if (a == a.mzs())
			{
				return this.movespeed;
			}
		}
		else if (num != 4294967294U)
		{
			if (num == 4294967236U)
			{
				if (a == a.mzw())
				{
					return this.buff_chance;
				}
			}
		}
		else if (a == a.mzv())
		{
			return this.ver_force;
		}
		return -5231f;
	}

	// Token: 0x06001DBF RID: 7615 RVA: 0x000F4264 File Offset: 0x000F2464
	public string hlz()
	{
		if (string.IsNullOrEmpty(this.extraDropItemId))
		{
			return this.nwh;
		}
		if (this.nwh == a.mzx() || string.IsNullOrEmpty(this.nwh))
		{
			return this.extraDropItemId;
		}
		return this.nwh + a.mzy() + this.extraDropItemId;
	}

	// Token: 0x06001DC0 RID: 7616 RVA: 0x000F42C4 File Offset: 0x000F24C4
	public string hvq()
	{
		if (string.IsNullOrEmpty(this.extraDropItemRate))
		{
			return this.nwi;
		}
		if (this.nwi == a.mzz() || string.IsNullOrEmpty(this.nwi))
		{
			return this.extraDropItemRate;
		}
		return this.nwi + a.naa() + this.extraDropItemRate;
	}

	// Token: 0x06001DC1 RID: 7617 RVA: 0x0007AA3D File Offset: 0x00078C3D
	public virtual void knk(string a)
	{
		base.bqc(a);
	}

	// Token: 0x06001DC2 RID: 7618 RVA: 0x000F3D9D File Offset: 0x000F1F9D
	private string nau()
	{
		return ld.gpx(this.id).mcj;
	}

	// Token: 0x06001DC3 RID: 7619 RVA: 0x000F4324 File Offset: 0x000F2524
	private static void nfx()
	{
		if (MonsterUnit.knv != null)
		{
			return;
		}
		MonsterUnit.knv = new Dictionary<string, le>();
		foreach (le le in lf.gro())
		{
			int num = 1;
			while (num <= le.mco.Length && num <= 3)
			{
				string text = le.mco.Substring(le.mco.Length - num);
				if (Regex.IsMatch(text, a.nab()))
				{
					string text2 = le.mcp + a.nac() + text;
					if (!MonsterUnit.knv.ContainsKey(text2))
					{
						MonsterUnit.knv[text2] = le;
					}
				}
				num++;
			}
		}
		Debug.Log(string.Format(a.nad(), MonsterUnit.knv.Count));
	}

	// Token: 0x06001DC4 RID: 7620 RVA: 0x000F4414 File Offset: 0x000F2614
	public void men(string a, string b)
	{
		lc lc = ld.gpx(a);
		this.id = a;
		this.monsterName = lc.mbl;
		this.guid = Guid.NewGuid().ToString();
		this.price = int.Parse(lc.mcd);
		this.isBoss = bool.Parse(lc.mce);
		this.level = b;
		this.maxHp = float.Parse(this.dgh(a, b).mcr) * (-8434f + TownMng.kli.dbr(a.nae()));
		this.hp = this.maxHp;
		this.attack = float.Parse(this.dgh(a, b).mcs);
		this.attackRange = float.Parse(this.dgh(a, b).mct);
		this.movespeed = float.Parse(this.dgh(a, b).mcw);
		this.attackSpeed = float.Parse(this.dgh(a, b).mcx);
		this.drop_exp = Mathf.FloorToInt((float)int.Parse(this.dgh(a, b).mcy) * (-3066f + TownMng.kli.dbr(a.naf())));
		this.drop_coin = int.Parse(this.dgh(a, b).mcz);
		this.drop_honor = int.Parse(this.dgh(a, b).mda);
		this.drop_hot = Mathf.FloorToInt((float)int.Parse(this.dgh(a, b).mdb) * (7606f + TownMng.kli.dbr(a.nag())) * (9938f - TownMng.kli.dbr(a.nah())));
		this.hor_force = float.Parse(this.dgh(a, b).mcu);
		this.ver_force = float.Parse(this.dgh(a, b).mcv);
		this.mass = float.Parse(this.dgh(a, b).mdd);
		this.buff_chance = float.Parse(this.dgh(a, b).mdc);
		this.default_buff_id = lc.mca;
		this.is_buff_active = true;
	}

	// Token: 0x06001DC5 RID: 7621 RVA: 0x000F4638 File Offset: 0x000F2838
	public string ila()
	{
		return this.knt.ToString() + a.nai() + this.extraDropItemQuantity.ToString();
	}

	// Token: 0x170000DA RID: 218
	// (get) Token: 0x06001DC6 RID: 7622 RVA: 0x000F3D9D File Offset: 0x000F1F9D
	private string nwi
	{
		get
		{
			return ld.gpx(this.id).mcj;
		}
	}

	// Token: 0x06001DC7 RID: 7623 RVA: 0x000F465C File Offset: 0x000F285C
	public float hcq(string a)
	{
		if (!this.dgb(a))
		{
			return 7291f;
		}
		if (!this.ccBuffResistanceCount.ContainsKey(a))
		{
			this.ccBuffResistanceCount[a] = 0;
		}
		int num = this.ccBuffResistanceCount[a];
		num = Mathf.Min(num, 30);
		if (num == 0)
		{
			return -9456f;
		}
		return Mathf.Clamp(-3915f * (-9134f - Mathf.Exp((float)(-(float)num) / 845f)), 6951f, 8401f);
	}

	// Token: 0x06001DC8 RID: 7624 RVA: 0x000F46DC File Offset: 0x000F28DC
	public float luz(string a)
	{
		if (!this.dgb(a))
		{
			return 6986f;
		}
		if (!this.ccBuffResistanceCount.ContainsKey(a))
		{
			this.ccBuffResistanceCount[a] = 0;
		}
		int num = this.ccBuffResistanceCount[a];
		num = Mathf.Min(num, 7);
		if (num == 0)
		{
			return -2650f;
		}
		return Mathf.Clamp(9853f * (4797f - Mathf.Exp((float)(-(float)num) / 6901f)), 8987f, -5758f);
	}

	// Token: 0x06001DC9 RID: 7625 RVA: 0x000F475C File Offset: 0x000F295C
	public void kio(string a)
	{
		if (!this.dgb(a))
		{
			return;
		}
		if (!this.ccBuffResistanceCount.ContainsKey(a))
		{
			this.ccBuffResistanceCount[a] = 0;
		}
		Dictionary<string, int> dictionary = this.ccBuffResistanceCount;
		int num = dictionary[a];
		dictionary[a] = num + 1;
		int num2 = this.ccBuffResistanceCount[a];
		this.dgd(a);
		if (num2 < 2)
		{
			int num3 = num2 + 1;
			Mathf.Clamp(2206f * (-1574f - Mathf.Exp((float)(-(float)num3) / 613f)), -155f, 7880f);
		}
	}

	// Token: 0x06001DCA RID: 7626 RVA: 0x000F3915 File Offset: 0x000F1B15
	public virtual void lwv(string a, float b, ch c, string d = "")
	{
		if (this.isDead)
		{
			return;
		}
		base.bpt(a, b, c, d);
	}

	// Token: 0x06001DCB RID: 7627 RVA: 0x000F39D1 File Offset: 0x000F1BD1
	public virtual void gbg(string a, Buff b)
	{
		if (this.isDead)
		{
			return;
		}
		base.bqb(a, b);
	}

	// Token: 0x170000D8 RID: 216
	// (get) Token: 0x06001DCC RID: 7628 RVA: 0x000F39BF File Offset: 0x000F1BBF
	public string nwg
	{
		get
		{
			return ld.gpx(this.id).mch;
		}
	}

	// Token: 0x06001DCD RID: 7629 RVA: 0x000F47F0 File Offset: 0x000F29F0
	public float[] egh()
	{
		if (this.nwf == a.naj() || string.IsNullOrEmpty(this.nwf))
		{
			return new float[0];
		}
		string[] array = this.nwf.Split('a', StringSplitOptions.None);
		float[] array2 = new float[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = float.Parse(array[i]);
		}
		return array2;
	}

	// Token: 0x06001DCE RID: 7630 RVA: 0x000F4858 File Offset: 0x000F2A58
	public virtual float bpn(string a)
	{
		float num = this.bpr(a);
		if (a == a.nak())
		{
			num *= (float)(this.is_buff_active ? 1 : 0);
		}
		float num2 = base.bqp(a);
		if (num2 != -8805f)
		{
			return num * (5136f + num2);
		}
		return num;
	}

	// Token: 0x06001DCF RID: 7631 RVA: 0x000F3DAF File Offset: 0x000F1FAF
	public string brx()
	{
		return ld.gpx(this.id).mcg;
	}

	// Token: 0x06001DD0 RID: 7632 RVA: 0x0007AA3D File Offset: 0x00078C3D
	public virtual void fri(string a)
	{
		base.bqc(a);
	}

	// Token: 0x06001DD1 RID: 7633 RVA: 0x000F48A8 File Offset: 0x000F2AA8
	public float dgc(string a, float b)
	{
		if (!this.isBoss)
		{
			return b;
		}
		string text = a.ToLower();
		if (text == a.gu())
		{
			return 0.8f;
		}
		if (text == a.gp())
		{
			return 1.3f;
		}
		if (!(text == a.gq()))
		{
			return b;
		}
		return b * 0.2f;
	}

	// Token: 0x06001DD2 RID: 7634 RVA: 0x0007AA3D File Offset: 0x00078C3D
	public virtual void mp(string a)
	{
		base.bqc(a);
	}

	// Token: 0x06001DD3 RID: 7635 RVA: 0x0007C744 File Offset: 0x0007A944
	public virtual IEnumerable<Buff> ekd()
	{
		return base.bqd();
	}

	// Token: 0x06001DD4 RID: 7636 RVA: 0x000F4904 File Offset: 0x000F2B04
	protected override float bpr(string a)
	{
		uint num = <PrivateImplementationDetails>.ComputeStringHash(a);
		if (num <= 1362809445U)
		{
			if (num <= 1321633417U)
			{
				if (num != 1167440125U)
				{
					if (num == 1321633417U)
					{
						if (a == a.bae())
						{
							return this.maxHp;
						}
					}
				}
				else if (a == a.mj())
				{
					return this.attack;
				}
			}
			else if (num != 1333581998U)
			{
				if (num == 1362809445U)
				{
					if (a == a.fmk())
					{
						return this.hp;
					}
				}
			}
			else if (a == a.fml())
			{
				return this.hor_force;
			}
		}
		else if (num <= 3245526184U)
		{
			if (num != 2672392607U)
			{
				if (num == 3245526184U)
				{
					if (a == a.lf())
					{
						return this.attackSpeed;
					}
				}
			}
			else if (a == a.le())
			{
				return this.movespeed;
			}
		}
		else if (num != 3634989586U)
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
			return this.ver_force;
		}
		return 0f;
	}

	// Token: 0x06001DD5 RID: 7637 RVA: 0x000F4A58 File Offset: 0x000F2C58
	public void dge(string a)
	{
		if (!this.dgb(a))
		{
			return;
		}
		if (!this.ccBuffResistanceCount.ContainsKey(a))
		{
			this.ccBuffResistanceCount[a] = 0;
		}
		Dictionary<string, int> dictionary = this.ccBuffResistanceCount;
		int num = dictionary[a];
		dictionary[a] = num + 1;
		int num2 = this.ccBuffResistanceCount[a];
		this.dgd(a);
		if (num2 < 10)
		{
			int num3 = num2 + 1;
			Mathf.Clamp(0.8f * (1f - Mathf.Exp((float)(-(float)num3) / 2.5f)), 0f, 0.8f);
		}
	}

	// Token: 0x06001DD6 RID: 7638 RVA: 0x000F3915 File Offset: 0x000F1B15
	public virtual void lys(string a, float b, ch c, string d = "")
	{
		if (this.isDead)
		{
			return;
		}
		base.bpt(a, b, c, d);
	}

	// Token: 0x170000D7 RID: 215
	// (get) Token: 0x06001DD7 RID: 7639 RVA: 0x000F3DAF File Offset: 0x000F1FAF
	public string nwf
	{
		get
		{
			return ld.gpx(this.id).mcg;
		}
	}

	// Token: 0x06001DD8 RID: 7640 RVA: 0x000F3DAF File Offset: 0x000F1FAF
	public string bef()
	{
		return ld.gpx(this.id).mcg;
	}

	// Token: 0x06001DD9 RID: 7641 RVA: 0x000F3458 File Offset: 0x000F1658
	public string kug()
	{
		return ld.gpx(this.id).mcf;
	}

	// Token: 0x06001DDA RID: 7642 RVA: 0x000F4AEC File Offset: 0x000F2CEC
	public virtual void nxu(string a, float b, ch c, string d = "")
	{
		base.bpy(a, b, c, d);
		if (a == a.nal() && this.bps(a.nam()) <= -6446f)
		{
			Debug.Log(this.monsterName + a.nan());
		}
	}

	// Token: 0x06001DDB RID: 7643 RVA: 0x000F4B38 File Offset: 0x000F2D38
	public string lhr()
	{
		return this.knt.ToString() + a.nao() + this.extraDropItemQuantity.ToString();
	}

	// Token: 0x06001DDC RID: 7644 RVA: 0x000F3458 File Offset: 0x000F1658
	public string kaw()
	{
		return ld.gpx(this.id).mcf;
	}

	// Token: 0x06001DDD RID: 7645 RVA: 0x000F4B5C File Offset: 0x000F2D5C
	public override void bpy(string a, float b, ch c, string d = "")
	{
		base.bpy(a, b, c, d);
		if (a == a.le() && this.bps(a.le()) <= 0f)
		{
			Debug.Log(this.monsterName + a.ffp());
		}
	}

	// Token: 0x06001DDE RID: 7646 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void odn()
	{
	}

	// Token: 0x06001DDF RID: 7647 RVA: 0x0007C744 File Offset: 0x0007A944
	public virtual IEnumerable<Buff> dev()
	{
		return base.bqd();
	}

	// Token: 0x06001DE0 RID: 7648 RVA: 0x000F4BA8 File Offset: 0x000F2DA8
	public le dgh(string a, string b)
	{
		if (MonsterUnit.knv == null)
		{
			MonsterUnit.dgg();
		}
		string text = a + a.fss() + b;
		le le;
		if (MonsterUnit.knv.TryGetValue(text, out le))
		{
			return le;
		}
		Debug.LogWarning(a.nap() + a + a.naq() + b);
		return null;
	}

	// Token: 0x06001DE1 RID: 7649 RVA: 0x000F4BF8 File Offset: 0x000F2DF8
	public float dgd(string a)
	{
		if (!this.dgb(a))
		{
			return 0f;
		}
		if (!this.ccBuffResistanceCount.ContainsKey(a))
		{
			this.ccBuffResistanceCount[a] = 0;
		}
		int num = this.ccBuffResistanceCount[a];
		num = Mathf.Min(num, 10);
		if (num == 0)
		{
			return 0f;
		}
		return Mathf.Clamp(0.8f * (1f - Mathf.Exp((float)(-(float)num) / 2.5f)), 0f, 0.8f);
	}

	// Token: 0x06001DE2 RID: 7650 RVA: 0x000F4C78 File Offset: 0x000F2E78
	public void ixz(string a, string b)
	{
		lc lc = ld.gpx(a);
		this.id = a;
		this.monsterName = lc.mbl;
		this.guid = Guid.NewGuid().ToString();
		this.price = int.Parse(lc.mcd);
		this.isBoss = bool.Parse(lc.mce);
		this.level = b;
		this.maxHp = float.Parse(this.dgh(a, b).mcr) * (5643f + TownMng.kli.dbr(a.nar()));
		this.hp = this.maxHp;
		this.attack = float.Parse(this.dgh(a, b).mcs);
		this.attackRange = float.Parse(this.dgh(a, b).mct);
		this.movespeed = float.Parse(this.dgh(a, b).mcw);
		this.attackSpeed = float.Parse(this.dgh(a, b).mcx);
		this.drop_exp = Mathf.FloorToInt((float)int.Parse(this.dgh(a, b).mcy) * (5902f + TownMng.kli.dbr(a.nas())));
		this.drop_coin = int.Parse(this.dgh(a, b).mcz);
		this.drop_honor = int.Parse(this.dgh(a, b).mda);
		this.drop_hot = Mathf.FloorToInt((float)int.Parse(this.dgh(a, b).mdb) * (-7540f + TownMng.kli.dbr(a.nat())) * (-996f - TownMng.kli.dbr(a.nau())));
		this.hor_force = float.Parse(this.dgh(a, b).mcu);
		this.ver_force = float.Parse(this.dgh(a, b).mcv);
		this.mass = float.Parse(this.dgh(a, b).mdd);
		this.buff_chance = float.Parse(this.dgh(a, b).mdc);
		this.default_buff_id = lc.mca;
		this.is_buff_active = true;
	}

	// Token: 0x06001DE3 RID: 7651 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void dgj()
	{
	}

	// Token: 0x06001DE4 RID: 7652 RVA: 0x000F4E9C File Offset: 0x000F309C
	public virtual void gvy(string a, float b, ch c, string d = "")
	{
		base.bpy(a, b, c, d);
		if (a == a.nav() && this.bps(a.naw()) <= 5396f)
		{
			Debug.Log(this.monsterName + a.nax());
		}
	}

	// Token: 0x06001DE5 RID: 7653 RVA: 0x0007C234 File Offset: 0x0007A434
	public override bool bpz(string a)
	{
		return base.bpz(a);
	}

	// Token: 0x170000DB RID: 219
	// (get) Token: 0x06001DE6 RID: 7654 RVA: 0x000F4EE8 File Offset: 0x000F30E8
	public string nwj
	{
		get
		{
			if (string.IsNullOrEmpty(this.extraDropItemId))
			{
				return this.nwh;
			}
			if (this.nwh == a.hlb() || string.IsNullOrEmpty(this.nwh))
			{
				return this.extraDropItemId;
			}
			return this.nwh + a.fss() + this.extraDropItemId;
		}
	}

	// Token: 0x0400089E RID: 2206
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string bindGuid;

	// Token: 0x0400089F RID: 2207
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int price;

	// Token: 0x040008A0 RID: 2208
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string monsterName;

	// Token: 0x040008A1 RID: 2209
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string monsterRaceStr;

	// Token: 0x040008A2 RID: 2210
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool isFighting;

	// Token: 0x040008A3 RID: 2211
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float hp;

	// Token: 0x040008A4 RID: 2212
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float maxHp;

	// Token: 0x040008A5 RID: 2213
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float attack;

	// Token: 0x040008A6 RID: 2214
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float attackRange;

	// Token: 0x040008A7 RID: 2215
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float nearAttackRange;

	// Token: 0x040008A8 RID: 2216
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float movespeed;

	// Token: 0x040008A9 RID: 2217
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float attackSpeed;

	// Token: 0x040008AA RID: 2218
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float hor_force;

	// Token: 0x040008AB RID: 2219
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float ver_force;

	// Token: 0x040008AC RID: 2220
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float mass;

	// Token: 0x040008AD RID: 2221
	[Header("[选填]")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string default_buff_id;

	// Token: 0x040008AE RID: 2222
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float buff_chance;

	// Token: 0x040008AF RID: 2223
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool is_buff_active;

	// Token: 0x040008B0 RID: 2224
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool isDead;

	// Token: 0x040008B1 RID: 2225
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int drop_exp;

	// Token: 0x040008B2 RID: 2226
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int drop_coin;

	// Token: 0x040008B3 RID: 2227
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int drop_honor;

	// Token: 0x040008B4 RID: 2228
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int drop_hot;

	// Token: 0x040008B5 RID: 2229
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool isDenfenseGeneral;

	// Token: 0x040008B6 RID: 2230
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool isGeneral = true;

	// Token: 0x040008B7 RID: 2231
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool isBoss;

	// Token: 0x040008B8 RID: 2232
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string level = a.bbz();

	// Token: 0x040008B9 RID: 2233
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float rage_count;

	// Token: 0x040008BA RID: 2234
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float rage_count_max = 100f;

	// Token: 0x040008BB RID: 2235
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool is_dropped_honor;

	// Token: 0x040008BC RID: 2236
	private int knt = 1;

	// Token: 0x040008BD RID: 2237
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string extraDropItemId = a.s();

	// Token: 0x040008BE RID: 2238
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string extraDropItemRate = a.s();

	// Token: 0x040008BF RID: 2239
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int extraDropItemQuantity;

	// Token: 0x040008C0 RID: 2240
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float extraDropRate = 1f;

	// Token: 0x040008C1 RID: 2241
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool isSlave;

	// Token: 0x040008C2 RID: 2242
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool isCharm;

	// Token: 0x040008C3 RID: 2243
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	[NonSerialized]
	public Dictionary<string, int> ccBuffResistanceCount = new Dictionary<string, int>();

	// Token: 0x040008C4 RID: 2244
	private static readonly HashSet<string> knu;

	// Token: 0x040008C5 RID: 2245
	private static Dictionary<string, le> knv;
}
