using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using <PrivateImplementationDetails>{C44006B3-5E18-4FDF-83B7-40FD29B03D55};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200011D RID: 285
[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[Serializable]
public class DecorateData
{
	// Token: 0x0600152B RID: 5419 RVA: 0x000B7B88 File Offset: 0x000B5D88
	private static void cli()
	{
		if (DecorateData.kga)
		{
			return;
		}
		DecorateData.kfy.Clear();
		DecorateData.kfz.Clear();
		foreach (jm jm in jn.fut())
		{
			string text = jm.lse + a.fdk() + jm.lsc;
			DecorateData.kfy[text] = jm;
			int num = int.Parse(jm.lsc);
			if (!DecorateData.kfz.ContainsKey(jm.lse) || DecorateData.kfz[jm.lse] < num)
			{
				DecorateData.kfz[jm.lse] = num;
			}
		}
		DecorateData.kga = true;
	}

	// Token: 0x0600152C RID: 5420 RVA: 0x000B7C5C File Offset: 0x000B5E5C
	private static void fdc()
	{
		if (DecorateData.kga)
		{
			return;
		}
		DecorateData.kfy.Clear();
		DecorateData.kfz.Clear();
		foreach (jm jm in jn.fut())
		{
			string text = jm.lse + a.jji() + jm.lsc;
			DecorateData.kfy[text] = jm;
			int num = int.Parse(jm.lsc);
			if (!DecorateData.kfz.ContainsKey(jm.lse) || DecorateData.kfz[jm.lse] < num)
			{
				DecorateData.kfz[jm.lse] = num;
			}
		}
		DecorateData.kga = true;
	}

	// Token: 0x0600152D RID: 5421 RVA: 0x000B7D30 File Offset: 0x000B5F30
	public string jtz()
	{
		lc lc = ld.gpy().FirstOrDefault(new Func<lc, bool>(this.cmb));
		return ((lc != null) ? lc.mbk : null) ?? a.jjj();
	}

	// Token: 0x0600152E RID: 5422 RVA: 0x000B7D5D File Offset: 0x000B5F5D
	[CompilerGenerated]
	private bool lpj(lc a)
	{
		return a.mcf == this.id.ToString();
	}

	// Token: 0x0600152F RID: 5423 RVA: 0x000B7D75 File Offset: 0x000B5F75
	public string dem()
	{
		return this.clp(this.lv);
	}

	// Token: 0x1700009B RID: 155
	// (get) Token: 0x06001530 RID: 5424 RVA: 0x000B7D84 File Offset: 0x000B5F84
	public int nug
	{
		get
		{
			jm jm = DecorateData.clj(this.id, this.lv);
			if (jm != null && !string.IsNullOrEmpty(jm.lsd))
			{
				return int.Parse(jm.lsd);
			}
			Debug.LogError(string.Format(a.jjk(), this.id, this.lv));
			return 0;
		}
	}

	// Token: 0x06001531 RID: 5425 RVA: 0x000B7DE8 File Offset: 0x000B5FE8
	public int bxr()
	{
		DecorateData.cli();
		string text = this.id.ToString();
		int num;
		if (DecorateData.kfz.TryGetValue(text, out num))
		{
			return num;
		}
		Debug.LogWarning(a.jjl() + text);
		return 0;
	}

	// Token: 0x06001532 RID: 5426 RVA: 0x000B7E28 File Offset: 0x000B6028
	public int jyg()
	{
		DecorateData.cli();
		string text = this.id.ToString();
		int num;
		if (DecorateData.kfz.TryGetValue(text, out num))
		{
			return num;
		}
		Debug.LogWarning(a.jjm() + text);
		return 0;
	}

	// Token: 0x06001533 RID: 5427 RVA: 0x000B7E68 File Offset: 0x000B6068
	public float cdz()
	{
		return float.Parse(lb.gnm(jn.fur(this.clq(this.id, this.lv)).lsk).mbf) * 8426f;
	}

	// Token: 0x06001534 RID: 5428 RVA: 0x000B7E9B File Offset: 0x000B609B
	public jm clr(int a, int b)
	{
		return DecorateData.clj(a, b);
	}

	// Token: 0x06001535 RID: 5429 RVA: 0x000B7EA4 File Offset: 0x000B60A4
	public void mcw(int a)
	{
		this.slime_paotai_data = new DecorateSlimePaotaiData();
		this.big_backpack_data = new DecorateBigBackpackData();
		this.big_backpack_data.isJoinEgg = true;
		this.id = a;
		this.guid = Guid.NewGuid().ToString();
		this.is_unlock = false;
		this.cd_current = 9225f;
		this.lv = 1;
		this.is_build = false;
		this.build_pos = new Vector3(-1742f, 4457f, 8749f);
	}

	// Token: 0x06001536 RID: 5430 RVA: 0x000B7F2D File Offset: 0x000B612D
	public string bcw(int a, int b)
	{
		jm jm = DecorateData.clj(a, b);
		return ((jm != null) ? jm.lsa : null) ?? a.jjn();
	}

	// Token: 0x06001537 RID: 5431 RVA: 0x000B7F4C File Offset: 0x000B614C
	public string kwx()
	{
		DecorateData.cli();
		string text = this.id.ToString();
		int num;
		if (DecorateData.kfz.TryGetValue(text, out num))
		{
			return num.ToString();
		}
		Debug.LogWarning(a.jjo() + text);
		return a.jjp();
	}

	// Token: 0x06001538 RID: 5432 RVA: 0x000B7F96 File Offset: 0x000B6196
	public float efv()
	{
		return float.Parse(jn.fur(this.clq(this.id, this.lv)).lsj);
	}

	// Token: 0x06001539 RID: 5433 RVA: 0x000B7FBC File Offset: 0x000B61BC
	public void clv()
	{
		int num = this.clu();
		if (num > 0 && this.lv > num)
		{
			Debug.LogWarning(string.Format(a.jjq(), this.id, this.lv, num));
			this.lv = num;
		}
	}

	// Token: 0x0600153A RID: 5434 RVA: 0x000B8010 File Offset: 0x000B6210
	public string[] clw()
	{
		string text = a.s();
		string text2 = a.s();
		string text3 = a.s();
		string text4 = a.s();
		string text5 = a.s();
		jm jm = DecorateData.clj(this.id, this.lv);
		if (jm != null)
		{
			text = jm.lsj;
			text2 = jm.lsk;
			text3 = jm.lsl;
			text4 = jm.lsm;
			text5 = jm.lsn;
		}
		if (text3 == a.gz())
		{
			text3 = lb.gnm(text2).maz;
			text4 = lb.gnm(text2).mba;
			text5 = lb.gnm(text2).mbb;
			text2 = lb.gnm(text2).may;
		}
		return new string[] { text, text2, text3, text4, text5 };
	}

	// Token: 0x0600153B RID: 5435 RVA: 0x000B80D5 File Offset: 0x000B62D5
	public string cpm()
	{
		return cs.nrp.bur(this.id.ToString());
	}

	// Token: 0x0600153C RID: 5436 RVA: 0x000B80EC File Offset: 0x000B62EC
	public string fjv(int a, int b)
	{
		jm jm = DecorateData.clj(a, b);
		return ((jm != null) ? jm.lsa : null) ?? a.jjr();
	}

	// Token: 0x0600153D RID: 5437 RVA: 0x000B810C File Offset: 0x000B630C
	private static void fiw()
	{
		if (DecorateData.kga)
		{
			return;
		}
		DecorateData.kfy.Clear();
		DecorateData.kfz.Clear();
		foreach (jm jm in jn.fut())
		{
			string text = jm.lse + a.jjs() + jm.lsc;
			DecorateData.kfy[text] = jm;
			int num = int.Parse(jm.lsc);
			if (!DecorateData.kfz.ContainsKey(jm.lse) || DecorateData.kfz[jm.lse] < num)
			{
				DecorateData.kfz[jm.lse] = num;
			}
		}
		DecorateData.kga = true;
	}

	// Token: 0x0600153E RID: 5438 RVA: 0x000B81E0 File Offset: 0x000B63E0
	public string kuu(int a)
	{
		string text = this.clq(this.id, a);
		if (text == a.jjt())
		{
			Debug.LogError(string.Format(a.jju(), this.id, a));
			return a.jjv();
		}
		jm jm = jn.fur(text);
		if (jm == null)
		{
			Debug.LogError(a.jjw() + text);
			return a.jjx();
		}
		return jm.lsf;
	}

	// Token: 0x0600153F RID: 5439 RVA: 0x000B8254 File Offset: 0x000B6454
	public Dictionary<string, int> cls(int a, int b)
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		jm jm = DecorateData.clj(a, b);
		if (jm != null)
		{
			string[] array = jm.lsg.Split('|', StringSplitOptions.None);
			string[] array2 = jm.lsh.Split('|', StringSplitOptions.None);
			for (int i = 0; i < array.Length; i++)
			{
				if (!string.IsNullOrEmpty(array[i]))
				{
					dictionary.Add(array[i], int.Parse(array2[i]));
				}
			}
		}
		return dictionary;
	}

	// Token: 0x06001540 RID: 5440 RVA: 0x000B82C1 File Offset: 0x000B64C1
	// Note: this type is marked as 'beforefieldinit'.
	static DecorateData()
	{
		b.b();
		DecorateData.kfy = new Dictionary<string, jm>();
		DecorateData.kfz = new Dictionary<string, int>();
		DecorateData.kga = false;
	}

	// Token: 0x06001541 RID: 5441 RVA: 0x000B82E4 File Offset: 0x000B64E4
	public int hem()
	{
		DecorateData.cli();
		string text = this.id.ToString();
		int num;
		if (DecorateData.kfz.TryGetValue(text, out num))
		{
			return num;
		}
		Debug.LogWarning(a.jjy() + text);
		return 0;
	}

	// Token: 0x06001542 RID: 5442 RVA: 0x000B7D5D File Offset: 0x000B5F5D
	[CompilerGenerated]
	private bool jx(lc a)
	{
		return a.mcf == this.id.ToString();
	}

	// Token: 0x06001543 RID: 5443 RVA: 0x000B7F96 File Offset: 0x000B6196
	public float msf()
	{
		return float.Parse(jn.fur(this.clq(this.id, this.lv)).lsj);
	}

	// Token: 0x1700009A RID: 154
	// (get) Token: 0x06001544 RID: 5444 RVA: 0x000B80D5 File Offset: 0x000B62D5
	public string nuf
	{
		get
		{
			return cs.nrp.bur(this.id.ToString());
		}
	}

	// Token: 0x06001545 RID: 5445 RVA: 0x000B8324 File Offset: 0x000B6524
	public string clt()
	{
		DecorateData.cli();
		string text = this.id.ToString();
		int num;
		if (DecorateData.kfz.TryGetValue(text, out num))
		{
			return num.ToString();
		}
		Debug.LogWarning(a.jjz() + text);
		return a.bbz();
	}

	// Token: 0x06001546 RID: 5446 RVA: 0x000B8370 File Offset: 0x000B6570
	public string[] cjb()
	{
		string text = a.jka();
		string text2 = a.jkb();
		string text3 = a.jkc();
		string text4 = a.jkd();
		string text5 = a.jke();
		jm jm = DecorateData.clj(this.id, this.lv);
		if (jm != null)
		{
			text = jm.lsj;
			text2 = jm.lsk;
			text3 = jm.lsl;
			text4 = jm.lsm;
			text5 = jm.lsn;
		}
		if (text3 == a.jkf())
		{
			text3 = lb.gnm(text2).maz;
			text4 = lb.gnm(text2).mba;
			text5 = lb.gnm(text2).mbb;
			text2 = lb.gnm(text2).may;
		}
		return new string[] { text, text2, text3, text4, text5 };
	}

	// Token: 0x17000098 RID: 152
	// (get) Token: 0x06001547 RID: 5447 RVA: 0x000B7F96 File Offset: 0x000B6196
	public float nud
	{
		get
		{
			return float.Parse(jn.fur(this.clq(this.id, this.lv)).lsj);
		}
	}

	// Token: 0x06001549 RID: 5449 RVA: 0x000B846C File Offset: 0x000B666C
	public string clx(int a)
	{
		string text = this.clq(this.id, a);
		if (text == a.gfe())
		{
			Debug.LogError(string.Format(a.jkg(), this.id, a));
			return a.bbz();
		}
		jm jm = jn.fur(text);
		if (jm == null)
		{
			Debug.LogError(a.jkh() + text);
			return a.bbz();
		}
		return jm.lsf;
	}

	// Token: 0x0600154A RID: 5450 RVA: 0x000B84E0 File Offset: 0x000B66E0
	public void cma(int a)
	{
		this.slime_paotai_data = new DecorateSlimePaotaiData();
		this.big_backpack_data = new DecorateBigBackpackData();
		this.big_backpack_data.isJoinEgg = true;
		this.id = a;
		this.guid = Guid.NewGuid().ToString();
		this.is_unlock = false;
		this.cd_current = -1f;
		this.lv = 1;
		this.is_build = false;
		this.build_pos = new Vector3(0f, 0f, 0f);
	}

	// Token: 0x0600154B RID: 5451 RVA: 0x000B8569 File Offset: 0x000B6769
	public string clq(int a, int b)
	{
		jm jm = DecorateData.clj(a, b);
		return ((jm != null) ? jm.lsa : null) ?? a.gfe();
	}

	// Token: 0x0600154C RID: 5452 RVA: 0x000B8588 File Offset: 0x000B6788
	public Dictionary<string, int> cly(int a)
	{
		string[] array = jn.fur(this.clq(this.id, a)).lsg.Split('|', StringSplitOptions.None);
		string[] array2 = jn.fur(this.clq(this.id, a)).lsh.Split('|', StringSplitOptions.None);
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		for (int i = 0; i < array.Length; i++)
		{
			if (!string.IsNullOrEmpty(array[i]))
			{
				dictionary.Add(array[i], int.Parse(array2[i]));
			}
		}
		return dictionary;
	}

	// Token: 0x0600154D RID: 5453 RVA: 0x000B8605 File Offset: 0x000B6805
	public string onm(int a, int b)
	{
		jm jm = DecorateData.clj(a, b);
		return ((jm != null) ? jm.lsa : null) ?? a.jki();
	}

	// Token: 0x0600154E RID: 5454 RVA: 0x000B8624 File Offset: 0x000B6824
	public string jwx()
	{
		DecorateData.cli();
		string text = this.id.ToString();
		int num;
		if (DecorateData.kfz.TryGetValue(text, out num))
		{
			return num.ToString();
		}
		Debug.LogWarning(a.jkj() + text);
		return a.jkk();
	}

	// Token: 0x0600154F RID: 5455 RVA: 0x000B866E File Offset: 0x000B686E
	public string hji()
	{
		lc lc = ld.gpy().FirstOrDefault(new Func<lc, bool>(this.cmb));
		return ((lc != null) ? lc.mbk : null) ?? a.jkl();
	}

	// Token: 0x06001550 RID: 5456 RVA: 0x000B869C File Offset: 0x000B689C
	private static jm clj(int a, int b)
	{
		DecorateData.cli();
		string text = string.Format(a.fsr(), a, b);
		jm jm;
		if (!DecorateData.kfy.TryGetValue(text, out jm))
		{
			return null;
		}
		return jm;
	}

	// Token: 0x06001551 RID: 5457 RVA: 0x000B86D7 File Offset: 0x000B68D7
	public string jpx(int a, int b)
	{
		jm jm = DecorateData.clj(a, b);
		return ((jm != null) ? jm.lsa : null) ?? a.jkm();
	}

	// Token: 0x06001552 RID: 5458 RVA: 0x000B86F8 File Offset: 0x000B68F8
	public string lxu()
	{
		DecorateData.cli();
		string text = this.id.ToString();
		int num;
		if (DecorateData.kfz.TryGetValue(text, out num))
		{
			return num.ToString();
		}
		Debug.LogWarning(a.jkn() + text);
		return a.jko();
	}

	// Token: 0x1700009C RID: 156
	// (get) Token: 0x06001553 RID: 5459 RVA: 0x000B7D75 File Offset: 0x000B5F75
	public string nuh
	{
		get
		{
			return this.clp(this.lv);
		}
	}

	// Token: 0x17000099 RID: 153
	// (get) Token: 0x06001554 RID: 5460 RVA: 0x000B8742 File Offset: 0x000B6942
	public string nue
	{
		get
		{
			lc lc = ld.gpy().FirstOrDefault(new Func<lc, bool>(this.cmb));
			return ((lc != null) ? lc.mbk : null) ?? a.s();
		}
	}

	// Token: 0x06001555 RID: 5461 RVA: 0x000B7D5D File Offset: 0x000B5F5D
	[CompilerGenerated]
	private bool cmb(lc a)
	{
		return a.mcf == this.id.ToString();
	}

	// Token: 0x06001556 RID: 5462 RVA: 0x000B8770 File Offset: 0x000B6970
	public int clu()
	{
		DecorateData.cli();
		string text = this.id.ToString();
		int num;
		if (DecorateData.kfz.TryGetValue(text, out num))
		{
			return num;
		}
		Debug.LogWarning(a.jjz() + text);
		return 0;
	}

	// Token: 0x06001557 RID: 5463 RVA: 0x000B87B0 File Offset: 0x000B69B0
	public Dictionary<string, int> dhv(int a)
	{
		string[] array = jn.fur(this.clq(this.id, a)).lsg.Split('\u0013', StringSplitOptions.None);
		string[] array2 = jn.fur(this.clq(this.id, a)).lsh.Split((char)(-42), StringSplitOptions.None);
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		for (int i = 0; i < array.Length; i++)
		{
			if (!string.IsNullOrEmpty(array[i]))
			{
				dictionary.Add(array[i], int.Parse(array2[i]));
			}
		}
		return dictionary;
	}

	// Token: 0x06001558 RID: 5464 RVA: 0x000B882D File Offset: 0x000B6A2D
	public float clz()
	{
		return float.Parse(lb.gnm(jn.fur(this.clq(this.id, this.lv)).lsk).mbf) * 50f;
	}

	// Token: 0x06001559 RID: 5465 RVA: 0x000B8860 File Offset: 0x000B6A60
	public string[] oet()
	{
		string text = a.jkp();
		string text2 = a.jkq();
		string text3 = a.jkr();
		string text4 = a.jks();
		string text5 = a.jkt();
		jm jm = DecorateData.clj(this.id, this.lv);
		if (jm != null)
		{
			text = jm.lsj;
			text2 = jm.lsk;
			text3 = jm.lsl;
			text4 = jm.lsm;
			text5 = jm.lsn;
		}
		if (text3 == a.jku())
		{
			text3 = lb.gnm(text2).maz;
			text4 = lb.gnm(text2).mba;
			text5 = lb.gnm(text2).mbb;
			text2 = lb.gnm(text2).may;
		}
		return new string[] { text, text2, text3, text4, text5 };
	}

	// Token: 0x0600155A RID: 5466 RVA: 0x000B8925 File Offset: 0x000B6B25
	public string drz(int a)
	{
		jm jm = DecorateData.clj(this.id, a);
		return ((jm != null) ? jm.lsi : null) ?? a.jkv();
	}

	// Token: 0x0600155B RID: 5467 RVA: 0x000B8948 File Offset: 0x000B6B48
	public string clp(int a)
	{
		jm jm = DecorateData.clj(this.id, a);
		return ((jm != null) ? jm.lsi : null) ?? a.gfe();
	}

	// Token: 0x0400068A RID: 1674
	private static Dictionary<string, jm> kfy;

	// Token: 0x0400068B RID: 1675
	private static Dictionary<string, int> kfz;

	// Token: 0x0400068C RID: 1676
	private static bool kga;

	// Token: 0x0400068D RID: 1677
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public DecorateSlimePaotaiData slime_paotai_data;

	// Token: 0x0400068E RID: 1678
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public DecorateBigBackpackData big_backpack_data;

	// Token: 0x0400068F RID: 1679
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string guid;

	// Token: 0x04000690 RID: 1680
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int id;

	// Token: 0x04000691 RID: 1681
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool is_unlock;

	// Token: 0x04000692 RID: 1682
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool is_created;

	// Token: 0x04000693 RID: 1683
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int lv;

	// Token: 0x04000694 RID: 1684
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float cd_current = -1f;

	// Token: 0x04000695 RID: 1685
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool is_build;

	// Token: 0x04000696 RID: 1686
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public Vector3 build_pos;

	// Token: 0x04000697 RID: 1687
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string monster_bind_guid;

	// Token: 0x04000698 RID: 1688
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int stealTotalCoin;

	// Token: 0x04000699 RID: 1689
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public List<TownBuff> card1_townBuffs = new List<TownBuff>();

	// Token: 0x0400069A RID: 1690
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public List<TownBuff> card2_townBuffs = new List<TownBuff>();

	// Token: 0x0400069B RID: 1691
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public List<TownBuff> card3_townBuffs = new List<TownBuff>();
}
