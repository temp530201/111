using System;
using System.Collections.Generic;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000AA RID: 170
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class MinionWeaponCol : MonoBehaviour
{
	// Token: 0x06000BE8 RID: 3048 RVA: 0x000820BB File Offset: 0x000802BB
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		this.jxd = base.GetComponent<BoxCollider>().size;
	}

	// Token: 0x06000BE9 RID: 3049 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
	}

	// Token: 0x06000BEA RID: 3050 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void fbh()
	{
	}

	// Token: 0x06000BEB RID: 3051 RVA: 0x000820CE File Offset: 0x000802CE
	private void hyu(Collision collision)
	{
		this.jxb.Remove(collision.gameObject);
	}

	// Token: 0x06000BEC RID: 3052 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
	}

	// Token: 0x06000BED RID: 3053 RVA: 0x000820E4 File Offset: 0x000802E4
	public void lnl(Collider a)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.skillParticle, FXController.ntt.FXTransform.transform);
		Vector3 vector = base.GetComponent<Collider>().ClosestPoint(a.transform.position);
		Vector3 vector2 = a.ClosestPoint(base.transform.position);
		Vector3 vector3 = (vector + vector2) / 3994f;
		gameObject.transform.position = vector3 + new Vector3(5962f, 8453f, 4844f);
	}

	// Token: 0x06000BEE RID: 3054 RVA: 0x00082168 File Offset: 0x00080368
	private void bsd(GameObject a)
	{
		MinionManager component = this.minionObj.GetComponent<MinionManager>();
		if (component == null)
		{
			return;
		}
		float num = component.minionUnit.attack * this.damageFixMul;
		HeroManager hero = this.minionObj.GetComponent<MinionManager>().hero;
		if (hero == null)
		{
			return;
		}
		bool flag = this.bse(hero);
		if (flag)
		{
			num *= 2f;
		}
		MonsterManager monsterManager;
		if (a.TryGetComponent<MonsterManager>(out monsterManager))
		{
			monsterManager.dec(num, this.minionObj, 2f, 0f, base.transform.position, a.fqr(), flag);
			if (HeroDPSTracker.ksl != null && hero.heroUnit != null)
			{
				string text = ((a != null) ? a.name : a.fed());
				HeroDPSTracker.ksl.dus(hero.heroUnit.guid, num, text);
			}
		}
	}

	// Token: 0x06000BEF RID: 3055 RVA: 0x00040352 File Offset: 0x0003E552
	public void bsg()
	{
		base.GetComponent<SpriteRenderer>().enabled = true;
	}

	// Token: 0x06000BF0 RID: 3056 RVA: 0x00082244 File Offset: 0x00080444
	private bool bse(HeroManager a)
	{
		if (a == null || a.heroUnit == null)
		{
			return false;
		}
		float num = a.heroUnit.bps(a.bad());
		return global::UnityEngine.Random.value < num;
	}

	// Token: 0x06000BF1 RID: 3057 RVA: 0x00082280 File Offset: 0x00080480
	public void mry(Vector3 a)
	{
		if (this.skillParticle == null)
		{
			return;
		}
		global::UnityEngine.Object.Instantiate<GameObject>(this.skillParticle, FXController.ntt.FXTransform.transform, true).transform.position = a + new Vector3(-6937f, 8500f, 8668f);
	}

	// Token: 0x06000BF2 RID: 3058 RVA: 0x000822DC File Offset: 0x000804DC
	public void ckt(Vector3 a)
	{
		if (this.skillParticle == null)
		{
			return;
		}
		global::UnityEngine.Object.Instantiate<GameObject>(this.skillParticle, FXController.ntt.FXTransform.transform, true).transform.position = a + new Vector3(4406f, -7055f, -6629f);
	}

	// Token: 0x06000BF3 RID: 3059 RVA: 0x00040352 File Offset: 0x0003E552
	public void mia()
	{
		base.GetComponent<SpriteRenderer>().enabled = true;
	}

	// Token: 0x06000BF4 RID: 3060 RVA: 0x00082338 File Offset: 0x00080538
	public void bsj()
	{
		this.jxc = false;
		base.GetComponent<BoxCollider>().size = this.jxd;
		this.bsi();
		base.GetComponent<Rigidbody>().velocity = new Vector3(0f, 0f, 0f);
		base.transform.localPosition = new Vector3(0f, base.transform.localPosition.y, base.transform.localPosition.z);
	}

	// Token: 0x06000BF5 RID: 3061 RVA: 0x000823B8 File Offset: 0x000805B8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnTriggerEnter(Collider other)
	{
		if (this.jxb.Contains(other.gameObject))
		{
			return;
		}
		if (other.gameObject.GetComponent<MonsterManager>() != null && this.minionObj.GetComponent<MinionManager>() != null)
		{
			this.bsd(other.gameObject);
			this.bsf(other);
		}
		this.jxb.Add(other.gameObject);
	}

	// Token: 0x06000BF6 RID: 3062 RVA: 0x00082424 File Offset: 0x00080624
	public void bsf(Collider a)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.skillParticle, FXController.ntt.FXTransform.transform);
		Vector3 vector = base.GetComponent<Collider>().ClosestPoint(a.transform.position);
		Vector3 vector2 = a.ClosestPoint(base.transform.position);
		Vector3 vector3 = (vector + vector2) / 2f;
		gameObject.transform.position = vector3 + new Vector3(0f, 0f, -1f);
	}

	// Token: 0x06000BF7 RID: 3063 RVA: 0x000824A8 File Offset: 0x000806A8
	public void bsh(Vector3 a)
	{
		if (this.skillParticle == null)
		{
			return;
		}
		global::UnityEngine.Object.Instantiate<GameObject>(this.skillParticle, FXController.ntt.FXTransform.transform, true).transform.position = a + new Vector3(0f, 0f, -3f);
	}

	// Token: 0x06000BF8 RID: 3064 RVA: 0x00082504 File Offset: 0x00080704
	public void dbx()
	{
		this.jxc = false;
		base.GetComponent<BoxCollider>().size = this.jxd;
		this.bsi();
		base.GetComponent<Rigidbody>().velocity = new Vector3(3365f, 1294f, -3271f);
		base.transform.localPosition = new Vector3(3849f, base.transform.localPosition.y, base.transform.localPosition.z);
	}

	// Token: 0x06000BF9 RID: 3065 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void jup()
	{
	}

	// Token: 0x06000BFA RID: 3066 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void flh()
	{
	}

	// Token: 0x06000BFB RID: 3067 RVA: 0x00082584 File Offset: 0x00080784
	public void hnj(Collider a)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.skillParticle, FXController.ntt.FXTransform.transform);
		Vector3 vector = base.GetComponent<Collider>().ClosestPoint(a.transform.position);
		Vector3 vector2 = a.ClosestPoint(base.transform.position);
		Vector3 vector3 = (vector + vector2) / -1904f;
		gameObject.transform.position = vector3 + new Vector3(5022f, -1316f, -5656f);
	}

	// Token: 0x06000BFC RID: 3068 RVA: 0x00082608 File Offset: 0x00080808
	private void dem(Collider other)
	{
		if (this.jxb.Contains(other.gameObject))
		{
			return;
		}
		if (other.gameObject.GetComponent<MonsterManager>() != null && this.minionObj.GetComponent<MinionManager>() != null)
		{
			this.bsd(other.gameObject);
			this.bsf(other);
		}
		this.jxb.Add(other.gameObject);
	}

	// Token: 0x06000BFD RID: 3069 RVA: 0x00082674 File Offset: 0x00080874
	[NotObfuscatedCause("Because the method might be a animation method.")]
	public void ResetTriggers()
	{
		this.jxb.Clear();
	}

	// Token: 0x06000BFE RID: 3070 RVA: 0x00082674 File Offset: 0x00080874
	public void hjj()
	{
		this.jxb.Clear();
	}

	// Token: 0x06000BFF RID: 3071 RVA: 0x0004006F File Offset: 0x0003E26F
	private void bsi()
	{
		if (base.GetComponent<SpriteRenderer>() == null)
		{
			return;
		}
		base.GetComponent<SpriteRenderer>().enabled = false;
	}

	// Token: 0x06000C00 RID: 3072 RVA: 0x00082684 File Offset: 0x00080884
	private bool ljm(HeroManager a)
	{
		if (a == null || a.heroUnit == null)
		{
			return false;
		}
		float num = a.heroUnit.bps(a.fqs());
		return global::UnityEngine.Random.value < num;
	}

	// Token: 0x06000C01 RID: 3073 RVA: 0x000820BB File Offset: 0x000802BB
	private void htv()
	{
		this.jxd = base.GetComponent<BoxCollider>().size;
	}

	// Token: 0x06000C02 RID: 3074 RVA: 0x0004006F File Offset: 0x0003E26F
	private void cqs()
	{
		if (base.GetComponent<SpriteRenderer>() == null)
		{
			return;
		}
		base.GetComponent<SpriteRenderer>().enabled = false;
	}

	// Token: 0x06000C03 RID: 3075 RVA: 0x000826C0 File Offset: 0x000808C0
	private void jzi(Collider other)
	{
		if (this.jxb.Contains(other.gameObject))
		{
			return;
		}
		if (other.gameObject.GetComponent<MonsterManager>() != null && this.minionObj.GetComponent<MinionManager>() != null)
		{
			this.bsd(other.gameObject);
			this.bsf(other);
		}
		this.jxb.Add(other.gameObject);
	}

	// Token: 0x06000C04 RID: 3076 RVA: 0x000820CE File Offset: 0x000802CE
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnCollisionExit(Collision collision)
	{
		this.jxb.Remove(collision.gameObject);
	}

	// Token: 0x06000C05 RID: 3077 RVA: 0x0004006F File Offset: 0x0003E26F
	private void joz()
	{
		if (base.GetComponent<SpriteRenderer>() == null)
		{
			return;
		}
		base.GetComponent<SpriteRenderer>().enabled = false;
	}

	// Token: 0x06000C06 RID: 3078 RVA: 0x0008272C File Offset: 0x0008092C
	public void fou(Vector3 a)
	{
		if (this.skillParticle == null)
		{
			return;
		}
		global::UnityEngine.Object.Instantiate<GameObject>(this.skillParticle, FXController.ntt.FXTransform.transform, true).transform.position = a + new Vector3(782f, 5511f, -8550f);
	}

	// Token: 0x06000C07 RID: 3079 RVA: 0x00082788 File Offset: 0x00080988
	private bool mxy(HeroManager a)
	{
		if (a == null || a.heroUnit == null)
		{
			return false;
		}
		float num = a.heroUnit.bps(a.fqt());
		return global::UnityEngine.Random.value < num;
	}

	// Token: 0x06000C08 RID: 3080 RVA: 0x000827C4 File Offset: 0x000809C4
	private void ele(Collider other)
	{
		if (this.jxb.Contains(other.gameObject))
		{
			return;
		}
		if (other.gameObject.GetComponent<MonsterManager>() != null && this.minionObj.GetComponent<MinionManager>() != null)
		{
			this.bsd(other.gameObject);
			this.bsf(other);
		}
		this.jxb.Add(other.gameObject);
	}

	// Token: 0x06000C09 RID: 3081 RVA: 0x00082674 File Offset: 0x00080874
	public void mcz()
	{
		this.jxb.Clear();
	}

	// Token: 0x06000C0A RID: 3082 RVA: 0x00082674 File Offset: 0x00080874
	public void nti()
	{
		this.jxb.Clear();
	}

	// Token: 0x06000C0B RID: 3083 RVA: 0x00082830 File Offset: 0x00080A30
	private void lmj(GameObject a)
	{
		MinionManager component = this.minionObj.GetComponent<MinionManager>();
		if (component == null)
		{
			return;
		}
		float num = component.minionUnit.attack * this.damageFixMul;
		HeroManager hero = this.minionObj.GetComponent<MinionManager>().hero;
		if (hero == null)
		{
			return;
		}
		bool flag = this.bse(hero);
		if (flag)
		{
			num *= -9198f;
		}
		MonsterManager monsterManager;
		if (a.TryGetComponent<MonsterManager>(out monsterManager))
		{
			monsterManager.dec(num, this.minionObj, -7262f, -2333f, base.transform.position, a.fqu(), flag);
			if (HeroDPSTracker.ksl != null && hero.heroUnit != null)
			{
				string text = ((a != null) ? a.name : a.fqv());
				HeroDPSTracker.ksl.dus(hero.heroUnit.guid, num, text);
			}
		}
	}

	// Token: 0x06000C0C RID: 3084 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void efb()
	{
	}

	// Token: 0x06000C0D RID: 3085 RVA: 0x000820BB File Offset: 0x000802BB
	private void foa()
	{
		this.jxd = base.GetComponent<BoxCollider>().size;
	}

	// Token: 0x06000C0E RID: 3086 RVA: 0x0008290C File Offset: 0x00080B0C
	private bool dxl(HeroManager a)
	{
		if (a == null || a.heroUnit == null)
		{
			return false;
		}
		float num = a.heroUnit.bps(a.fqw());
		return global::UnityEngine.Random.value < num;
	}

	// Token: 0x040003D5 RID: 981
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject minionObj;

	// Token: 0x040003D6 RID: 982
	private HashSet<GameObject> jxb = new HashSet<GameObject>();

	// Token: 0x040003D7 RID: 983
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float damageFixMul = 1f;

	// Token: 0x040003D8 RID: 984
	private bool jxc;

	// Token: 0x040003D9 RID: 985
	private Vector3 jxd;

	// Token: 0x040003DA RID: 986
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject skillParticle;

	// Token: 0x040003DB RID: 987
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float bombRangeMulti = 5f;

	// Token: 0x040003DC RID: 988
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isInstantiate;

	// Token: 0x040003DD RID: 989
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float bulletDisapearTime = 99f;

	// Token: 0x040003DE RID: 990
	private float jxe;

	// Token: 0x040003DF RID: 991
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isBulletStart;

	// Token: 0x040003E0 RID: 992
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector3 bulletEndPos;

	// Token: 0x040003E1 RID: 993
	private Vector3 jxf;
}
