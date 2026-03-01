using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000E4 RID: 228
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class MagicManager : MonoBehaviour
{
	// Token: 0x060011AE RID: 4526 RVA: 0x000A4091 File Offset: 0x000A2291
	private void ghr()
	{
		MagicManager.instance = this;
	}

	// Token: 0x060011B0 RID: 4528 RVA: 0x000A409C File Offset: 0x000A229C
	private GameObject ccy(string a, string b)
	{
		Debug.Log(a.hqn() + a);
		if (a == a.hqo())
		{
			this.magic_unit = this.ccz(a, b);
			this.kcu = global::UnityEngine.Object.Instantiate<GameObject>(this.ice_storm_magic_feild, base.transform);
			this.kcu.GetComponent<IceStormMagicFeild>().ccr(this.magic_unit);
			this.kcu.transform.parent = MainController.kfg.GameScene.transform.Find(a.hqr());
			this.kcu.transform.position = new Vector3(this.kcu.transform.position.x, this.kcu.transform.parent.position.y, 0f);
			return this.kcu;
		}
		if (a == a.hqm())
		{
			this.magic_unit = this.ccz(a, b);
			this.kcu = global::UnityEngine.Object.Instantiate<GameObject>(this.stone_magic, base.transform);
			this.kcu.GetComponent<StoneMagic>().cdu(this.magic_unit);
			this.kcu.transform.parent = MainController.kfg.GameScene.transform.Find(a.hqr());
			this.kcu.transform.position = new Vector3(this.kcu.transform.position.x, this.kcu.transform.parent.position.y + 100f, 0f);
			return this.kcu;
		}
		if (a == a.gr())
		{
			this.magic_unit = this.ccz(a, b);
			this.kcu = global::UnityEngine.Object.Instantiate<GameObject>(this.shield_magic, base.transform);
			this.kcu.GetComponent<ShieldMagic>().cdo(this.magic_unit);
			this.kcu.transform.parent = MainController.kfg.GameScene.transform.Find(a.hqr());
			this.kcu.transform.position = new Vector3(this.kcu.transform.position.x, this.kcu.transform.parent.position.y, 0f);
			string text = a.hqs();
			GameObject gameObject = this.kcu;
			Debug.Log(text + ((gameObject != null) ? gameObject.ToString() : null));
			return this.kcu;
		}
		if (a == a.gs())
		{
			this.magic_unit = this.ccz(a, b);
			this.kcu = global::UnityEngine.Object.Instantiate<GameObject>(this.rage_magic, base.transform);
			this.kcu.GetComponent<RageMagic>().cdf(this.magic_unit);
			this.kcu.transform.parent = MainController.kfg.GameScene.transform.Find(a.hqr());
			this.kcu.transform.position = new Vector3(this.kcu.transform.position.x, this.kcu.transform.parent.position.y, 0f);
			return this.kcu;
		}
		if (a == a.hqp())
		{
			this.magic_unit = this.ccz(a, b);
			this.kcu = global::UnityEngine.Object.Instantiate<GameObject>(this.fire_wall_magic, base.transform);
			this.kcu.GetComponent<FireWallMagic>().ccd(this.magic_unit);
			this.kcu.transform.parent = MainController.kfg.GameScene.transform.Find(a.hqr());
			this.kcu.transform.position = new Vector3(this.kcu.transform.position.x, this.kcu.transform.parent.position.y, 0f);
			return this.kcu;
		}
		if (!(a == a.hqq()))
		{
			return null;
		}
		this.magic_unit = this.ccz(a, b);
		this.kcu = global::UnityEngine.Object.Instantiate<GameObject>(this.wind_magic, base.transform);
		this.kcu.GetComponent<WindMagic>().cec(this.magic_unit);
		this.kcu.transform.parent = MainController.kfg.GameScene.transform.Find(a.hqr());
		this.kcu.transform.position = new Vector3(this.kcu.transform.position.x, this.kcu.transform.parent.position.y, 0f);
		return this.kcu;
	}

	// Token: 0x060011B1 RID: 4529 RVA: 0x000A457C File Offset: 0x000A277C
	private void bjj()
	{
		this.ice_storm_magic_feild = Resources.Load<GameObject>(a.hqt());
		this.stone_magic = Resources.Load<GameObject>(a.hqu());
		this.shield_magic = Resources.Load<GameObject>(a.hqv());
		this.rage_magic = Resources.Load<GameObject>(a.hqw());
		this.fire_wall_magic = Resources.Load<GameObject>(a.hqx());
		this.wind_magic = Resources.Load<GameObject>(a.hqy());
	}

	// Token: 0x060011B2 RID: 4530 RVA: 0x000A45EC File Offset: 0x000A27EC
	private MagicUnit bux(string a, string b)
	{
		MagicUnit magicUnit = new MagicUnit();
		magicUnit.name = a;
		magicUnit.level = b;
		foreach (la la in lb.gno())
		{
			if (la.mav == a && la.maw == b)
			{
				magicUnit.param2 = float.Parse(la.maz);
				magicUnit.cd = float.Parse(la.mbb);
				magicUnit.base_damage = float.Parse(la.mbc);
				magicUnit.base_hor_force = float.Parse(la.mbd);
				magicUnit.base_ver_force = float.Parse(la.mbe);
				magicUnit.cast_radius_mul = float.Parse(la.mbf);
				magicUnit.param1 = float.Parse(la.may);
				magicUnit.param3 = float.Parse(la.mba);
			}
		}
		return magicUnit;
	}

	// Token: 0x060011B3 RID: 4531 RVA: 0x000A46FC File Offset: 0x000A28FC
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		this.ice_storm_magic_feild = Resources.Load<GameObject>(a.hqz());
		this.stone_magic = Resources.Load<GameObject>(a.hra());
		this.shield_magic = Resources.Load<GameObject>(a.hrb());
		this.rage_magic = Resources.Load<GameObject>(a.hrc());
		this.fire_wall_magic = Resources.Load<GameObject>(a.hrd());
		this.wind_magic = Resources.Load<GameObject>(a.hre());
	}

	// Token: 0x060011B4 RID: 4532 RVA: 0x000A476C File Offset: 0x000A296C
	private MagicUnit ccz(string a, string b)
	{
		MagicUnit magicUnit = new MagicUnit();
		magicUnit.name = a;
		magicUnit.level = b;
		foreach (la la in lb.gno())
		{
			if (la.mav == a && la.maw == b)
			{
				magicUnit.param2 = float.Parse(la.maz);
				magicUnit.cd = float.Parse(la.mbb);
				magicUnit.base_damage = float.Parse(la.mbc);
				magicUnit.base_hor_force = float.Parse(la.mbd);
				magicUnit.base_ver_force = float.Parse(la.mbe);
				magicUnit.cast_radius_mul = float.Parse(la.mbf);
				magicUnit.param1 = float.Parse(la.may);
				magicUnit.param3 = float.Parse(la.mba);
			}
		}
		return magicUnit;
	}

	// Token: 0x060011B5 RID: 4533 RVA: 0x000A487C File Offset: 0x000A2A7C
	private void oqf()
	{
		this.ice_storm_magic_feild = Resources.Load<GameObject>(a.hrf());
		this.stone_magic = Resources.Load<GameObject>(a.hrg());
		this.shield_magic = Resources.Load<GameObject>(a.hrh());
		this.rage_magic = Resources.Load<GameObject>(a.hri());
		this.fire_wall_magic = Resources.Load<GameObject>(a.hrj());
		this.wind_magic = Resources.Load<GameObject>(a.hrk());
	}

	// Token: 0x060011B6 RID: 4534 RVA: 0x000A4091 File Offset: 0x000A2291
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		MagicManager.instance = this;
	}

	// Token: 0x060011B7 RID: 4535 RVA: 0x000A48EC File Offset: 0x000A2AEC
	private MagicUnit mda(string a, string b)
	{
		MagicUnit magicUnit = new MagicUnit();
		magicUnit.name = a;
		magicUnit.level = b;
		foreach (la la in lb.gno())
		{
			if (la.mav == a && la.maw == b)
			{
				magicUnit.param2 = float.Parse(la.maz);
				magicUnit.cd = float.Parse(la.mbb);
				magicUnit.base_damage = float.Parse(la.mbc);
				magicUnit.base_hor_force = float.Parse(la.mbd);
				magicUnit.base_ver_force = float.Parse(la.mbe);
				magicUnit.cast_radius_mul = float.Parse(la.mbf);
				magicUnit.param1 = float.Parse(la.may);
				magicUnit.param3 = float.Parse(la.mba);
			}
		}
		return magicUnit;
	}

	// Token: 0x060011B8 RID: 4536 RVA: 0x000A49FC File Offset: 0x000A2BFC
	private MagicUnit cvo(string a, string b)
	{
		MagicUnit magicUnit = new MagicUnit();
		magicUnit.name = a;
		magicUnit.level = b;
		foreach (la la in lb.gno())
		{
			if (la.mav == a && la.maw == b)
			{
				magicUnit.param2 = float.Parse(la.maz);
				magicUnit.cd = float.Parse(la.mbb);
				magicUnit.base_damage = float.Parse(la.mbc);
				magicUnit.base_hor_force = float.Parse(la.mbd);
				magicUnit.base_ver_force = float.Parse(la.mbe);
				magicUnit.cast_radius_mul = float.Parse(la.mbf);
				magicUnit.param1 = float.Parse(la.may);
				magicUnit.param3 = float.Parse(la.mba);
			}
		}
		return magicUnit;
	}

	// Token: 0x060011B9 RID: 4537 RVA: 0x000A4B0C File Offset: 0x000A2D0C
	private MagicUnit oaf(string a, string b)
	{
		MagicUnit magicUnit = new MagicUnit();
		magicUnit.name = a;
		magicUnit.level = b;
		foreach (la la in lb.gno())
		{
			if (la.mav == a && la.maw == b)
			{
				magicUnit.param2 = float.Parse(la.maz);
				magicUnit.cd = float.Parse(la.mbb);
				magicUnit.base_damage = float.Parse(la.mbc);
				magicUnit.base_hor_force = float.Parse(la.mbd);
				magicUnit.base_ver_force = float.Parse(la.mbe);
				magicUnit.cast_radius_mul = float.Parse(la.mbf);
				magicUnit.param1 = float.Parse(la.may);
				magicUnit.param3 = float.Parse(la.mba);
			}
		}
		return magicUnit;
	}

	// Token: 0x060011BA RID: 4538 RVA: 0x000A4C1C File Offset: 0x000A2E1C
	public void cda(string a, string b, Vector3 c)
	{
		GameObject gameObject = this.ccy(a, b);
		string text = a.hrl();
		GameObject gameObject2 = gameObject;
		Debug.Log(text + ((gameObject2 != null) ? gameObject2.ToString() : null));
		gameObject.transform.position = new Vector3(c.x, gameObject.transform.position.y, gameObject.transform.position.z);
	}

	// Token: 0x04000513 RID: 1299
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public static MagicManager instance;

	// Token: 0x04000514 RID: 1300
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public MagicUnit magic_unit;

	// Token: 0x04000515 RID: 1301
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject ice_storm_magic_feild;

	// Token: 0x04000516 RID: 1302
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject stone_magic;

	// Token: 0x04000517 RID: 1303
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject shield_magic;

	// Token: 0x04000518 RID: 1304
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject rage_magic;

	// Token: 0x04000519 RID: 1305
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fire_wall_magic;

	// Token: 0x0400051A RID: 1306
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject wind_magic;

	// Token: 0x0400051B RID: 1307
	private GameObject kcu;
}
