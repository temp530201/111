using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000CB RID: 203
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class DecorateWindmill : DecorateController
{
	// Token: 0x06000F99 RID: 3993 RVA: 0x00095940 File Offset: 0x00093B40
	public override void bve()
	{
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			gameObject.GetComponent<HeroManager>().blz(new SpecialAbility(this.nsz, float.Parse(this.nta), int.Parse(this.data.lv.ToString()), a.s(), a.s()));
		}
		foreach (GameObject gameObject2 in TownMng.kli.heroicSpirits)
		{
			gameObject2.GetComponent<HeroManager>().blz(new SpecialAbility(this.nsz, float.Parse(this.nta), int.Parse(this.data.lv.ToString()), a.s(), a.s()));
		}
	}

	// Token: 0x06000F9A RID: 3994 RVA: 0x0008B74B File Offset: 0x0008994B
	private string nqs()
	{
		return this.data.clw()[2];
	}

	// Token: 0x06000F9B RID: 3995 RVA: 0x00089A48 File Offset: 0x00087C48
	public virtual void blt()
	{
		base.RecycleBuilding();
	}

	// Token: 0x06000F9C RID: 3996 RVA: 0x000898E0 File Offset: 0x00087AE0
	public virtual void cve()
	{
		this.bve();
		this.bvd();
	}

	// Token: 0x06000F9E RID: 3998 RVA: 0x00095A60 File Offset: 0x00093C60
	public virtual void bmx()
	{
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			gameObject.GetComponent<HeroManager>().blz(new SpecialAbility(this.nsz, float.Parse(this.nta), int.Parse(this.data.lv.ToString()), a.grb(), a.grc()));
		}
		foreach (GameObject gameObject2 in TownMng.kli.heroicSpirits)
		{
			gameObject2.GetComponent<HeroManager>().blz(new SpecialAbility(this.nsz, float.Parse(this.nta), int.Parse(this.data.lv.ToString()), a.grd(), a.gre()));
		}
	}

	// Token: 0x06000F9F RID: 3999 RVA: 0x00095B6C File Offset: 0x00093D6C
	private void jvd(bool a)
	{
		if (this.jzf != a)
		{
			this.jzf = a;
			this.byl();
		}
	}

	// Token: 0x06000FA0 RID: 4000 RVA: 0x00095B84 File Offset: 0x00093D84
	private void byi()
	{
		MenuDataManager.kfu.ckf(a.gba(), int.Parse(this.nsy));
	}

	// Token: 0x17000071 RID: 113
	// (get) Token: 0x06000FA1 RID: 4001 RVA: 0x0008B74B File Offset: 0x0008994B
	private string nsz
	{
		get
		{
			return this.data.clw()[2];
		}
	}

	// Token: 0x06000FA2 RID: 4002 RVA: 0x00095BA0 File Offset: 0x00093DA0
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public override void Update()
	{
		base.Update();
		int num = int.Parse(this.nsy);
		if (this.data.cd_current <= 0f && this.byh() >= num)
		{
			if (TownMng.kli.dbr(a.gca()) == 0f)
			{
				this.byi();
			}
			this.data.cd_current = this.consume_time;
		}
		if (this.byh() >= num || this.data.cd_current > 0f)
		{
			this.ntb = true;
			this.wheat_consume.transform.Find(a.gcl()).gameObject.SetActive(true);
			this.wheat_consume.transform.Find(a.gbj()).gameObject.SetActive(true);
			this.wheat_consume.transform.Find(a.gcm()).gameObject.SetActive(false);
			this.data.cd_current -= Time.deltaTime;
			this.byj();
			this.animatorHelp.dsq(a.grf());
		}
		if (this.byh() < num && this.data.cd_current <= 0f)
		{
			this.ntb = false;
			this.wheat_consume.transform.Find(a.gcl()).gameObject.SetActive(false);
			this.wheat_consume.transform.Find(a.gbj()).gameObject.SetActive(false);
			this.wheat_consume.transform.Find(a.gcm()).gameObject.SetActive(true);
			this.animatorHelp.dsq(a.grg());
		}
	}

	// Token: 0x06000FA3 RID: 4003 RVA: 0x00095D4E File Offset: 0x00093F4E
	private void ezy()
	{
		this.wheat_consume.transform.Find(a.grh()).GetComponent<SpriteHeightController>().height = this.data.cd_current / this.consume_time;
	}

	// Token: 0x06000FA4 RID: 4004 RVA: 0x00095D81 File Offset: 0x00093F81
	public bool iap()
	{
		return this.jzf;
	}

	// Token: 0x06000FA5 RID: 4005 RVA: 0x00095D89 File Offset: 0x00093F89
	private void khh()
	{
		this.wheat_consume.transform.Find(a.gri()).GetComponent<SpriteHeightController>().height = this.data.cd_current / this.consume_time;
	}

	// Token: 0x17000070 RID: 112
	// (get) Token: 0x06000FA6 RID: 4006 RVA: 0x0008991A File Offset: 0x00087B1A
	private string nsy
	{
		get
		{
			return this.data.clw()[1];
		}
	}

	// Token: 0x06000FA7 RID: 4007 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void heo()
	{
	}

	// Token: 0x06000FA8 RID: 4008 RVA: 0x00095DBC File Offset: 0x00093FBC
	private void byl()
	{
		if (this.ntb)
		{
			this.bvd();
			Debug.Log(a.grj());
			return;
		}
		this.bve();
		Debug.Log(a.grk());
	}

	// Token: 0x06000FA9 RID: 4009 RVA: 0x00095DE7 File Offset: 0x00093FE7
	private void nav()
	{
		MenuDataManager.kfu.ckf(a.grl(), int.Parse(this.nsy));
	}

	// Token: 0x17000073 RID: 115
	// (get) Token: 0x06000FB4 RID: 4020 RVA: 0x00095D81 File Offset: 0x00093F81
	// (set) Token: 0x06000FAA RID: 4010 RVA: 0x00095B6C File Offset: 0x00093D6C
	public bool ntb
	{
		get
		{
			return this.jzf;
		}
		private set
		{
			if (this.jzf != value)
			{
				this.jzf = value;
				this.byl();
			}
		}
	}

	// Token: 0x06000FAB RID: 4011 RVA: 0x00095E04 File Offset: 0x00094004
	private int kvw()
	{
		int num;
		MenuDataManager.kfu.inventoryDataDict.TryGetValue(a.grm(), out num);
		if (TownMng.kli.dbr(a.grn()) > 8242f)
		{
			num = int.Parse(this.nsy);
		}
		return num;
	}

	// Token: 0x06000FAC RID: 4012 RVA: 0x000898E0 File Offset: 0x00087AE0
	public override void bvf()
	{
		this.bve();
		this.bvd();
	}

	// Token: 0x06000FAD RID: 4013 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void euu()
	{
	}

	// Token: 0x06000FAE RID: 4014 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void byk()
	{
	}

	// Token: 0x06000FAF RID: 4015 RVA: 0x000898E0 File Offset: 0x00087AE0
	public virtual void mxp()
	{
		this.bve();
		this.bvd();
	}

	// Token: 0x06000FB0 RID: 4016 RVA: 0x00095E4C File Offset: 0x0009404C
	public virtual void iur()
	{
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			gameObject.GetComponent<HeroManager>().blz(new SpecialAbility(this.nsz, float.Parse(this.nta), int.Parse(this.data.lv.ToString()), a.gro(), a.grp()));
		}
		foreach (GameObject gameObject2 in TownMng.kli.heroicSpirits)
		{
			gameObject2.GetComponent<HeroManager>().blz(new SpecialAbility(this.nsz, float.Parse(this.nta), int.Parse(this.data.lv.ToString()), a.grq(), a.grr()));
		}
	}

	// Token: 0x06000FB1 RID: 4017 RVA: 0x00095D81 File Offset: 0x00093F81
	public bool omk()
	{
		return this.jzf;
	}

	// Token: 0x06000FB2 RID: 4018 RVA: 0x0008991A File Offset: 0x00087B1A
	private string oqb()
	{
		return this.data.clw()[1];
	}

	// Token: 0x06000FB3 RID: 4019 RVA: 0x00095F58 File Offset: 0x00094158
	public virtual void otk(DecorateData a, bool b = true)
	{
		base.bux(a, b);
		Debug.Log(a.grs());
		if (a.cd_current == -3643f)
		{
			a.cd_current = 8676f;
		}
	}

	// Token: 0x06000FB5 RID: 4021 RVA: 0x00095F84 File Offset: 0x00094184
	public override void bvd()
	{
		this.bve();
		if (this.ntb)
		{
			foreach (GameObject gameObject in TownMng.kli.heros)
			{
				gameObject.GetComponent<HeroManager>().bly(new SpecialAbility(this.nsz, float.Parse(this.nta), int.Parse(this.data.lv.ToString()), a.s(), a.s()));
			}
			foreach (GameObject gameObject2 in TownMng.kli.heroicSpirits)
			{
				gameObject2.GetComponent<HeroManager>().bly(new SpecialAbility(this.nsz, float.Parse(this.nta), int.Parse(this.data.lv.ToString()), a.s(), a.s()));
			}
		}
	}

	// Token: 0x06000FB6 RID: 4022 RVA: 0x000960A0 File Offset: 0x000942A0
	public virtual void oua()
	{
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			gameObject.GetComponent<HeroManager>().blz(new SpecialAbility(this.nsz, float.Parse(this.nta), int.Parse(this.data.lv.ToString()), a.grt(), a.gru()));
		}
		foreach (GameObject gameObject2 in TownMng.kli.heroicSpirits)
		{
			gameObject2.GetComponent<HeroManager>().blz(new SpecialAbility(this.nsz, float.Parse(this.nta), int.Parse(this.data.lv.ToString()), a.grv(), a.grw()));
		}
	}

	// Token: 0x06000FB7 RID: 4023 RVA: 0x000961AC File Offset: 0x000943AC
	public virtual void ihi()
	{
		this.bve();
		if (this.ntb)
		{
			foreach (GameObject gameObject in TownMng.kli.heros)
			{
				gameObject.GetComponent<HeroManager>().bly(new SpecialAbility(this.nsz, float.Parse(this.nta), int.Parse(this.data.lv.ToString()), a.grx(), a.gry()));
			}
			foreach (GameObject gameObject2 in TownMng.kli.heroicSpirits)
			{
				gameObject2.GetComponent<HeroManager>().bly(new SpecialAbility(this.nsz, float.Parse(this.nta), int.Parse(this.data.lv.ToString()), a.grz(), a.gsa()));
			}
		}
	}

	// Token: 0x06000FB8 RID: 4024 RVA: 0x00089A48 File Offset: 0x00087C48
	public virtual void jmj()
	{
		base.RecycleBuilding();
	}

	// Token: 0x06000FB9 RID: 4025 RVA: 0x00095B6C File Offset: 0x00093D6C
	private void hw(bool a)
	{
		if (this.jzf != a)
		{
			this.jzf = a;
			this.byl();
		}
	}

	// Token: 0x06000FBA RID: 4026 RVA: 0x0008991A File Offset: 0x00087B1A
	private string hgn()
	{
		return this.data.clw()[1];
	}

	// Token: 0x06000FBB RID: 4027 RVA: 0x000962C8 File Offset: 0x000944C8
	public virtual void cmy()
	{
		this.bve();
		if (this.ntb)
		{
			foreach (GameObject gameObject in TownMng.kli.heros)
			{
				gameObject.GetComponent<HeroManager>().bly(new SpecialAbility(this.nsz, float.Parse(this.nta), int.Parse(this.data.lv.ToString()), a.gsb(), a.gsc()));
			}
			foreach (GameObject gameObject2 in TownMng.kli.heroicSpirits)
			{
				gameObject2.GetComponent<HeroManager>().bly(new SpecialAbility(this.nsz, float.Parse(this.nta), int.Parse(this.data.lv.ToString()), a.gsd(), a.gse()));
			}
		}
	}

	// Token: 0x06000FBC RID: 4028 RVA: 0x00095B6C File Offset: 0x00093D6C
	private void czc(bool a)
	{
		if (this.jzf != a)
		{
			this.jzf = a;
			this.byl();
		}
	}

	// Token: 0x06000FBD RID: 4029 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void gdr()
	{
	}

	// Token: 0x06000FBE RID: 4030 RVA: 0x000898E0 File Offset: 0x00087AE0
	public virtual void huk()
	{
		this.bve();
		this.bvd();
	}

	// Token: 0x06000FBF RID: 4031 RVA: 0x00089A48 File Offset: 0x00087C48
	public virtual void ocv()
	{
		base.RecycleBuilding();
	}

	// Token: 0x06000FC0 RID: 4032 RVA: 0x000963E4 File Offset: 0x000945E4
	private void byj()
	{
		this.wheat_consume.transform.Find(a.gbj()).GetComponent<SpriteHeightController>().height = this.data.cd_current / this.consume_time;
	}

	// Token: 0x06000FC1 RID: 4033 RVA: 0x00096418 File Offset: 0x00094618
	private int byh()
	{
		int num;
		MenuDataManager.kfu.inventoryDataDict.TryGetValue(a.gba(), out num);
		if (TownMng.kli.dbr(a.gca()) > 0f)
		{
			num = int.Parse(this.nsy);
		}
		return num;
	}

	// Token: 0x06000FC2 RID: 4034 RVA: 0x00096460 File Offset: 0x00094660
	public virtual void gev()
	{
		this.bve();
		if (this.ntb)
		{
			foreach (GameObject gameObject in TownMng.kli.heros)
			{
				gameObject.GetComponent<HeroManager>().bly(new SpecialAbility(this.nsz, float.Parse(this.nta), int.Parse(this.data.lv.ToString()), a.gsf(), a.gsg()));
			}
			foreach (GameObject gameObject2 in TownMng.kli.heroicSpirits)
			{
				gameObject2.GetComponent<HeroManager>().bly(new SpecialAbility(this.nsz, float.Parse(this.nta), int.Parse(this.data.lv.ToString()), a.gsh(), a.gsi()));
			}
		}
	}

	// Token: 0x06000FC3 RID: 4035 RVA: 0x00089A48 File Offset: 0x00087C48
	public virtual void nrf()
	{
		base.RecycleBuilding();
	}

	// Token: 0x06000FC4 RID: 4036 RVA: 0x0009657C File Offset: 0x0009477C
	private void lln()
	{
		MenuDataManager.kfu.ckf(a.gsj(), int.Parse(this.nsy));
	}

	// Token: 0x06000FC5 RID: 4037 RVA: 0x00095D81 File Offset: 0x00093F81
	public bool fgz()
	{
		return this.jzf;
	}

	// Token: 0x06000FC6 RID: 4038 RVA: 0x00096598 File Offset: 0x00094798
	private void fhu()
	{
		this.wheat_consume.transform.Find(a.gsk()).GetComponent<SpriteHeightController>().height = this.data.cd_current / this.consume_time;
	}

	// Token: 0x06000FC7 RID: 4039 RVA: 0x000965CC File Offset: 0x000947CC
	public virtual void byr()
	{
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			gameObject.GetComponent<HeroManager>().blz(new SpecialAbility(this.nsz, float.Parse(this.nta), int.Parse(this.data.lv.ToString()), a.gsl(), a.gsm()));
		}
		foreach (GameObject gameObject2 in TownMng.kli.heroicSpirits)
		{
			gameObject2.GetComponent<HeroManager>().blz(new SpecialAbility(this.nsz, float.Parse(this.nta), int.Parse(this.data.lv.ToString()), a.gsn(), a.gso()));
		}
	}

	// Token: 0x06000FC8 RID: 4040 RVA: 0x00089A48 File Offset: 0x00087C48
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public override void RecycleBuilding()
	{
		base.RecycleBuilding();
	}

	// Token: 0x06000FC9 RID: 4041 RVA: 0x000966D8 File Offset: 0x000948D8
	public override void bux(DecorateData a, bool b = true)
	{
		base.bux(a, b);
		Debug.Log(a.gel());
		if (a.cd_current == -1f)
		{
			a.cd_current = 0f;
		}
	}

	// Token: 0x06000FCA RID: 4042 RVA: 0x000898E0 File Offset: 0x00087AE0
	public virtual void ktv()
	{
		this.bve();
		this.bvd();
	}

	// Token: 0x17000072 RID: 114
	// (get) Token: 0x06000FCB RID: 4043 RVA: 0x0008B98D File Offset: 0x00089B8D
	private string nta
	{
		get
		{
			return this.data.clw()[3];
		}
	}

	// Token: 0x06000FCC RID: 4044 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void nme()
	{
	}

	// Token: 0x04000456 RID: 1110
	private bool jzf;

	// Token: 0x04000457 RID: 1111
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool is_cd;

	// Token: 0x04000458 RID: 1112
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject wheat_consume;

	// Token: 0x04000459 RID: 1113
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite sprite_Windmill;

	// Token: 0x0400045A RID: 1114
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite sprite_Windmill_empty;

	// Token: 0x0400045B RID: 1115
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float consume_time = 1200f;
}
