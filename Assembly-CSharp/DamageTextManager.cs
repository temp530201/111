using System;
using System.Collections;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using DG.Tweening;
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;

// Token: 0x020001F8 RID: 504
[NotObfuscatedCause("Class: Because the type might be a type called through reflection.")]
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because the type might be a type called through reflection.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class DamageTextManager : MonoBehaviour
{
	// Token: 0x0600293F RID: 10559 RVA: 0x001470C0 File Offset: 0x001452C0
	private void kiu(float a, Transform b, string c, bool d)
	{
		if (b == null)
		{
			Debug.LogError(a.ugs());
			return;
		}
		if (this.law >= this.maxActiveDamageWords)
		{
			return;
		}
		DamageWord damageWord = this.eis();
		if (damageWord != null)
		{
			Vector3 position = b.position;
			damageWord.transform.position = position;
			damageWord.eiv(a, c, d, default(Vector3));
			this.law++;
			return;
		}
		this.eit(a, b, c, d);
	}

	// Token: 0x06002940 RID: 10560 RVA: 0x00147140 File Offset: 0x00145340
	public void ndr()
	{
		if (this.law > 0)
		{
			this.law--;
		}
	}

	// Token: 0x06002941 RID: 10561 RVA: 0x00147140 File Offset: 0x00145340
	public void gyc()
	{
		if (this.law > 0)
		{
			this.law--;
		}
	}

	// Token: 0x06002942 RID: 10562 RVA: 0x00147159 File Offset: 0x00145359
	private IEnumerator bip()
	{
		yield return null;
		int num;
		for (int i = 1; i <= 5; i = num + 1)
		{
			Debug.Log(string.Format(a.ugm(), i));
			if (ObjectPoolManager.kow != null && FXController.ntt != null && FXController.ntt.fx_damage_word != null)
			{
				this.eio();
				if (this.lav != null)
				{
					Debug.Log(a.ugn());
					yield break;
				}
			}
			Debug.LogWarning(string.Format(a.ugo(), i, (i < 5) ? a.ugq() : a.ugp()));
			if (i < 5)
			{
				yield return new WaitForSeconds(0.5f);
			}
			num = i;
		}
		Debug.LogError(a.ugr());
		yield break;
	}

	// Token: 0x17000117 RID: 279
	// (get) Token: 0x06002943 RID: 10563 RVA: 0x00147168 File Offset: 0x00145368
	// (set) Token: 0x0600294E RID: 10574 RVA: 0x0014765F File Offset: 0x0014585F
	public static DamageTextManager lau { get; private set; }

	// Token: 0x06002944 RID: 10564 RVA: 0x00147170 File Offset: 0x00145370
	private void eio()
	{
		bool flag = ObjectPoolManager.kow != null;
		bool flag2 = FXController.ntt != null;
		bool flag3 = flag2 && FXController.ntt.fx_damage_word != null;
		Debug.Log(a.ugt());
		Debug.Log(string.Format(a.ugu(), flag));
		Debug.Log(string.Format(a.ugv(), flag2));
		Debug.Log(string.Format(a.ugw(), flag3));
		if (!flag)
		{
			Debug.LogError(a.ugx());
			return;
		}
		if (!flag2)
		{
			Debug.LogError(a.ugy());
			return;
		}
		if (!flag3)
		{
			Debug.LogError(a.ugz());
			return;
		}
		if (FXController.ntt.fx_damage_word.GetComponent<DamageWord>() == null)
		{
			Debug.LogError(a.nol() + FXController.ntt.fx_damage_word.name + a.rti());
			Debug.LogError(a.uha());
			return;
		}
		Debug.Log(a.nol() + FXController.ntt.fx_damage_word.name + a.uhb());
		this.lav = ObjectPoolManager.kow.dik<DamageWord>(a.uhc(), FXController.ntt.fx_damage_word, this.initialPoolSize, this.maxPoolSize);
		if (this.lav != null)
		{
			Debug.Log(string.Format(a.uhd(), this.initialPoolSize, this.maxPoolSize, this.lav.nwq));
			return;
		}
		Debug.LogError(a.uhe());
	}

	// Token: 0x06002945 RID: 10565 RVA: 0x00147168 File Offset: 0x00145368
	[CompilerGenerated]
	public static DamageTextManager egc()
	{
		return DamageTextManager.<lau>k__BackingField;
	}

	// Token: 0x06002946 RID: 10566 RVA: 0x00147168 File Offset: 0x00145368
	[CompilerGenerated]
	public static DamageTextManager jvg()
	{
		return DamageTextManager.<lau>k__BackingField;
	}

	// Token: 0x06002947 RID: 10567 RVA: 0x001472FA File Offset: 0x001454FA
	public string kuu()
	{
		if (this.lav != null)
		{
			return string.Format(a.uhf(), this.lav.nwq);
		}
		return a.uhg();
	}

	// Token: 0x06002948 RID: 10568 RVA: 0x00147324 File Offset: 0x00145524
	private DamageWord eis()
	{
		if (this.lav != null)
		{
			return this.lav.dio(default(Vector3), default(Quaternion));
		}
		Debug.LogWarning(a.uhh());
		if (ObjectPoolManager.kow != null)
		{
			FXController fxcontroller = FXController.ntt;
			if (((fxcontroller != null) ? fxcontroller.fx_damage_word : null) != null)
			{
				this.eio();
				if (this.lav != null)
				{
					Debug.Log(a.uhi());
					return this.lav.dio(default(Vector3), default(Quaternion));
				}
				Debug.LogError(a.uhj());
				goto IL_00A2;
			}
		}
		Debug.LogError(a.uhk());
		IL_00A2:
		return null;
	}

	// Token: 0x06002949 RID: 10569 RVA: 0x001473D4 File Offset: 0x001455D4
	private void eit(float a, Transform b, string c, bool d)
	{
		Debug.LogWarning(a.uhl());
		FXController fxcontroller = FXController.ntt;
		if (((fxcontroller != null) ? fxcontroller.fx_damage_word : null) == null)
		{
			Debug.LogError(a.uhm());
			return;
		}
		GameObject gameObject = FXController.ntt.chf(FXController.ntt.fx_damage_word, b);
		gameObject.transform.localPosition += new Vector3(global::UnityEngine.Random.Range(-15f, 15f), 10f + global::UnityEngine.Random.Range(0f, 15f), -3f);
		Vector3 vector = gameObject.transform.localPosition + new Vector3(global::UnityEngine.Random.Range(-50f, 50f), global::UnityEngine.Random.Range(0f, 35f), global::UnityEngine.Random.Range(-2f, 2f));
		gameObject.transform.DOLocalMove(vector, 0.3f, false);
		TextMeshPro component = gameObject.GetComponent<TextMeshPro>();
		if (component != null)
		{
			component.text = Mathf.FloorToInt(a).ToString();
			if (d)
			{
				component.color = new Color(1f, 0.3f, 0f, 1f);
				Transform transform = gameObject.transform.Find(a.uhn());
				if (transform != null)
				{
					transform.gameObject.SetActive(true);
					return;
				}
			}
			else
			{
				if (c == a.pr())
				{
					component.color = Color.white;
					return;
				}
				if (c == a.es())
				{
					component.color = new Color(0.7044024f, 0.107315f, 0.05094729f);
					return;
				}
				if (c == a.eu())
				{
					component.color = Color.green;
					return;
				}
				if (c == a.me())
				{
					component.color = new Color(0.576f, 0.102f, 0.576f, 1f);
					return;
				}
				if (c == a.muy())
				{
					component.color = Color.cyan;
					return;
				}
				component.color = Color.white;
			}
		}
	}

	// Token: 0x0600294A RID: 10570 RVA: 0x00147159 File Offset: 0x00145359
	private IEnumerator htj()
	{
		yield return null;
		int num;
		for (i = 1; i <= 5; i = num + 1)
		{
			Debug.Log(string.Format(a.ugm(), i));
			if (ObjectPoolManager.kow != null && FXController.ntt != null && FXController.ntt.fx_damage_word != null)
			{
				this.eio();
				if (this.lav != null)
				{
					Debug.Log(a.ugn());
					yield break;
				}
			}
			Debug.LogWarning(string.Format(a.ugo(), i, (i < 5) ? a.ugq() : a.ugp()));
			if (i < 5)
			{
				yield return new WaitForSeconds(0.5f);
			}
			num = i;
		}
		Debug.LogError(a.ugr());
		yield break;
	}

	// Token: 0x0600294B RID: 10571 RVA: 0x00147140 File Offset: 0x00145340
	public void kdk()
	{
		if (this.law > 0)
		{
			this.law--;
		}
	}

	// Token: 0x0600294C RID: 10572 RVA: 0x001475E3 File Offset: 0x001457E3
	public string eiu()
	{
		if (this.lav != null)
		{
			return string.Format(a.uho(), this.lav.nwq);
		}
		return a.uhp();
	}

	// Token: 0x0600294D RID: 10573 RVA: 0x00147610 File Offset: 0x00145810
	public static void eip(float a, Transform b, string c = "normal", bool d = false)
	{
		if (!UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.damageWords)
		{
			return;
		}
		if (DamageTextManager.lau != null)
		{
			DamageTextManager.lau.eir(a, b, c, d);
			return;
		}
		Debug.LogError(a.uhq());
	}

	// Token: 0x0600294F RID: 10575 RVA: 0x00147168 File Offset: 0x00145368
	[CompilerGenerated]
	public static DamageTextManager ds()
	{
		return DamageTextManager.<lau>k__BackingField;
	}

	// Token: 0x06002950 RID: 10576 RVA: 0x00147168 File Offset: 0x00145368
	[CompilerGenerated]
	public static DamageTextManager muj()
	{
		return DamageTextManager.<lau>k__BackingField;
	}

	// Token: 0x06002951 RID: 10577 RVA: 0x00147668 File Offset: 0x00145868
	private void jsd(float a, Transform b, string c, bool d)
	{
		if (b == null)
		{
			Debug.LogError(a.uhr());
			return;
		}
		if (this.law >= this.maxActiveDamageWords)
		{
			return;
		}
		DamageWord damageWord = this.eis();
		if (damageWord != null)
		{
			Vector3 position = b.position;
			damageWord.transform.position = position;
			damageWord.eiv(a, c, d, default(Vector3));
			this.law++;
			return;
		}
		this.eit(a, b, c, d);
	}

	// Token: 0x06002952 RID: 10578 RVA: 0x00147140 File Offset: 0x00145340
	public void eiq()
	{
		if (this.law > 0)
		{
			this.law--;
		}
	}

	// Token: 0x06002953 RID: 10579 RVA: 0x001476E8 File Offset: 0x001458E8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		base.StartCoroutine(this.ein());
	}

	// Token: 0x06002954 RID: 10580 RVA: 0x001476F8 File Offset: 0x001458F8
	private DamageWord ljs()
	{
		if (this.lav != null)
		{
			return this.lav.dio(default(Vector3), default(Quaternion));
		}
		Debug.LogWarning(a.uhs());
		if (ObjectPoolManager.kow != null)
		{
			FXController fxcontroller = FXController.ntt;
			if (((fxcontroller != null) ? fxcontroller.fx_damage_word : null) != null)
			{
				this.eio();
				if (this.lav != null)
				{
					Debug.Log(a.uht());
					return this.lav.dio(default(Vector3), default(Quaternion));
				}
				Debug.LogError(a.uhu());
				goto IL_00A2;
			}
		}
		Debug.LogError(a.uhv());
		IL_00A2:
		return null;
	}

	// Token: 0x06002955 RID: 10581 RVA: 0x001477A8 File Offset: 0x001459A8
	private void dla()
	{
		bool flag = ObjectPoolManager.kow != null;
		bool flag2 = FXController.ntt != null;
		bool flag3 = flag2 && FXController.ntt.fx_damage_word != null;
		Debug.Log(a.uhw());
		Debug.Log(string.Format(a.uhx(), flag));
		Debug.Log(string.Format(a.uhy(), flag2));
		Debug.Log(string.Format(a.uhz(), flag3));
		if (!flag)
		{
			Debug.LogError(a.uia());
			return;
		}
		if (!flag2)
		{
			Debug.LogError(a.uib());
			return;
		}
		if (!flag3)
		{
			Debug.LogError(a.uic());
			return;
		}
		if (FXController.ntt.fx_damage_word.GetComponent<DamageWord>() == null)
		{
			Debug.LogError(a.uid() + FXController.ntt.fx_damage_word.name + a.uie());
			Debug.LogError(a.uif());
			return;
		}
		Debug.Log(a.uig() + FXController.ntt.fx_damage_word.name + a.uih());
		this.lav = ObjectPoolManager.kow.dik<DamageWord>(a.uii(), FXController.ntt.fx_damage_word, this.initialPoolSize, this.maxPoolSize);
		if (this.lav != null)
		{
			Debug.Log(string.Format(a.uij(), this.initialPoolSize, this.maxPoolSize, this.lav.nwq));
			return;
		}
		Debug.LogError(a.uik());
	}

	// Token: 0x06002956 RID: 10582 RVA: 0x00147159 File Offset: 0x00145359
	private IEnumerator ein()
	{
		yield return null;
		int num;
		for (i = 1; i <= 5; i = num + 1)
		{
			Debug.Log(string.Format(a.ugm(), i));
			if (ObjectPoolManager.kow != null && FXController.ntt != null && FXController.ntt.fx_damage_word != null)
			{
				this.eio();
				if (this.lav != null)
				{
					Debug.Log(a.ugn());
					yield break;
				}
			}
			Debug.LogWarning(string.Format(a.ugo(), i, (i < 5) ? a.ugq() : a.ugp()));
			if (i < 5)
			{
				yield return new WaitForSeconds(0.5f);
			}
			num = i;
		}
		Debug.LogError(a.ugr());
		yield break;
	}

	// Token: 0x06002957 RID: 10583 RVA: 0x00147932 File Offset: 0x00145B32
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		if (DamageTextManager.lau == null)
		{
			DamageTextManager.lau = this;
		}
	}

	// Token: 0x06002958 RID: 10584 RVA: 0x00147948 File Offset: 0x00145B48
	public static void bm(float a, Transform b, string c = "normal", bool d = false)
	{
		if (!UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.damageWords)
		{
			return;
		}
		if (DamageTextManager.lau != null)
		{
			DamageTextManager.lau.eir(a, b, c, d);
			return;
		}
		Debug.LogError(a.uil());
	}

	// Token: 0x06002959 RID: 10585 RVA: 0x00147932 File Offset: 0x00145B32
	private void hww()
	{
		if (DamageTextManager.lau == null)
		{
			DamageTextManager.lau = this;
		}
	}

	// Token: 0x0600295A RID: 10586 RVA: 0x00147997 File Offset: 0x00145B97
	public string ngz()
	{
		if (this.lav != null)
		{
			return string.Format(a.uim(), this.lav.nwq);
		}
		return a.uin();
	}

	// Token: 0x0600295B RID: 10587 RVA: 0x001479C4 File Offset: 0x00145BC4
	private void foi()
	{
		bool flag = ObjectPoolManager.kow != null;
		bool flag2 = FXController.ntt != null;
		bool flag3 = flag2 && FXController.ntt.fx_damage_word != null;
		Debug.Log(a.uio());
		Debug.Log(string.Format(a.uip(), flag));
		Debug.Log(string.Format(a.uiq(), flag2));
		Debug.Log(string.Format(a.uir(), flag3));
		if (!flag)
		{
			Debug.LogError(a.uis());
			return;
		}
		if (!flag2)
		{
			Debug.LogError(a.uit());
			return;
		}
		if (!flag3)
		{
			Debug.LogError(a.uiu());
			return;
		}
		if (FXController.ntt.fx_damage_word.GetComponent<DamageWord>() == null)
		{
			Debug.LogError(a.uiv() + FXController.ntt.fx_damage_word.name + a.uiw());
			Debug.LogError(a.uix());
			return;
		}
		Debug.Log(a.uiy() + FXController.ntt.fx_damage_word.name + a.uiz());
		this.lav = ObjectPoolManager.kow.dik<DamageWord>(a.uja(), FXController.ntt.fx_damage_word, this.initialPoolSize, this.maxPoolSize);
		if (this.lav != null)
		{
			Debug.Log(string.Format(a.ujb(), this.initialPoolSize, this.maxPoolSize, this.lav.nwq));
			return;
		}
		Debug.LogError(a.ujc());
	}

	// Token: 0x0600295C RID: 10588 RVA: 0x001476E8 File Offset: 0x001458E8
	private void hpw()
	{
		base.StartCoroutine(this.ein());
	}

	// Token: 0x0600295E RID: 10590 RVA: 0x00147B70 File Offset: 0x00145D70
	private DamageWord mwi()
	{
		if (this.lav != null)
		{
			return this.lav.dio(default(Vector3), default(Quaternion));
		}
		Debug.LogWarning(a.ujd());
		if (ObjectPoolManager.kow != null)
		{
			FXController fxcontroller = FXController.ntt;
			if (((fxcontroller != null) ? fxcontroller.fx_damage_word : null) != null)
			{
				this.eio();
				if (this.lav != null)
				{
					Debug.Log(a.uje());
					return this.lav.dio(default(Vector3), default(Quaternion));
				}
				Debug.LogError(a.ujf());
				goto IL_00A2;
			}
		}
		Debug.LogError(a.ujg());
		IL_00A2:
		return null;
	}

	// Token: 0x0600295F RID: 10591 RVA: 0x00147C20 File Offset: 0x00145E20
	public static void kes(float a, Transform b, string c = "normal", bool d = false)
	{
		if (!UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.damageWords)
		{
			return;
		}
		if (DamageTextManager.lau != null)
		{
			DamageTextManager.lau.eir(a, b, c, d);
			return;
		}
		Debug.LogError(a.ujh());
	}

	// Token: 0x06002960 RID: 10592 RVA: 0x00147C70 File Offset: 0x00145E70
	private void eir(float a, Transform b, string c, bool d)
	{
		if (b == null)
		{
			Debug.LogError(a.uji());
			return;
		}
		if (this.law >= this.maxActiveDamageWords)
		{
			return;
		}
		DamageWord damageWord = this.eis();
		if (damageWord != null)
		{
			Vector3 position = b.position;
			damageWord.transform.position = position;
			damageWord.eiv(a, c, d, default(Vector3));
			this.law++;
			return;
		}
		this.eit(a, b, c, d);
	}

	// Token: 0x06002961 RID: 10593 RVA: 0x00147CF0 File Offset: 0x00145EF0
	private DamageWord kcu()
	{
		if (this.lav != null)
		{
			return this.lav.dio(default(Vector3), default(Quaternion));
		}
		Debug.LogWarning(a.ujj());
		if (ObjectPoolManager.kow != null)
		{
			FXController fxcontroller = FXController.ntt;
			if (((fxcontroller != null) ? fxcontroller.fx_damage_word : null) != null)
			{
				this.eio();
				if (this.lav != null)
				{
					Debug.Log(a.ujk());
					return this.lav.dio(default(Vector3), default(Quaternion));
				}
				Debug.LogError(a.ujl());
				goto IL_00A2;
			}
		}
		Debug.LogError(a.ujm());
		IL_00A2:
		return null;
	}

	// Token: 0x06002962 RID: 10594 RVA: 0x00147DA0 File Offset: 0x00145FA0
	private DamageWord blk()
	{
		if (this.lav != null)
		{
			return this.lav.dio(default(Vector3), default(Quaternion));
		}
		Debug.LogWarning(a.ujn());
		if (ObjectPoolManager.kow != null)
		{
			FXController fxcontroller = FXController.ntt;
			if (((fxcontroller != null) ? fxcontroller.fx_damage_word : null) != null)
			{
				this.eio();
				if (this.lav != null)
				{
					Debug.Log(a.ujo());
					return this.lav.dio(default(Vector3), default(Quaternion));
				}
				Debug.LogError(a.ujp());
				goto IL_00A2;
			}
		}
		Debug.LogError(a.ujq());
		IL_00A2:
		return null;
	}

	// Token: 0x06002963 RID: 10595 RVA: 0x00147E50 File Offset: 0x00146050
	private void kat(float a, Transform b, string c, bool d)
	{
		Debug.LogWarning(a.ujr());
		FXController fxcontroller = FXController.ntt;
		if (((fxcontroller != null) ? fxcontroller.fx_damage_word : null) == null)
		{
			Debug.LogError(a.ujs());
			return;
		}
		GameObject gameObject = FXController.ntt.chf(FXController.ntt.fx_damage_word, b);
		gameObject.transform.localPosition += new Vector3(global::UnityEngine.Random.Range(9871f, 5398f), -7770f + global::UnityEngine.Random.Range(4903f, -4264f), 5330f);
		Vector3 vector = gameObject.transform.localPosition + new Vector3(global::UnityEngine.Random.Range(-1710f, -2133f), global::UnityEngine.Random.Range(-491f, -3297f), global::UnityEngine.Random.Range(3703f, -4503f));
		gameObject.transform.DOLocalMove(vector, -3170f, false);
		TextMeshPro component = gameObject.GetComponent<TextMeshPro>();
		if (component != null)
		{
			component.text = Mathf.FloorToInt(a).ToString();
			if (d)
			{
				component.color = new Color(-3895f, 5855f, 1768f, -185f);
				Transform transform = gameObject.transform.Find(a.ujt());
				if (transform != null)
				{
					transform.gameObject.SetActive(true);
					return;
				}
			}
			else
			{
				if (c == a.uju())
				{
					component.color = Color.white;
					return;
				}
				if (c == a.ujv())
				{
					component.color = new Color(6899f, -2148f, 7874f);
					return;
				}
				if (c == a.ujw())
				{
					component.color = Color.green;
					return;
				}
				if (c == a.ujx())
				{
					component.color = new Color(4492f, 1994f, 5474f, 466f);
					return;
				}
				if (c == a.ujy())
				{
					component.color = Color.cyan;
					return;
				}
				component.color = Color.white;
			}
		}
	}

	// Token: 0x06002964 RID: 10596 RVA: 0x00148060 File Offset: 0x00146260
	private void iiq()
	{
		bool flag = ObjectPoolManager.kow != null;
		bool flag2 = FXController.ntt != null;
		bool flag3 = flag2 && FXController.ntt.fx_damage_word != null;
		Debug.Log(a.ujz());
		Debug.Log(string.Format(a.uka(), flag));
		Debug.Log(string.Format(a.ukb(), flag2));
		Debug.Log(string.Format(a.ukc(), flag3));
		if (!flag)
		{
			Debug.LogError(a.ukd());
			return;
		}
		if (!flag2)
		{
			Debug.LogError(a.uke());
			return;
		}
		if (!flag3)
		{
			Debug.LogError(a.ukf());
			return;
		}
		if (FXController.ntt.fx_damage_word.GetComponent<DamageWord>() == null)
		{
			Debug.LogError(a.ukg() + FXController.ntt.fx_damage_word.name + a.ukh());
			Debug.LogError(a.uki());
			return;
		}
		Debug.Log(a.ukj() + FXController.ntt.fx_damage_word.name + a.ukk());
		this.lav = ObjectPoolManager.kow.dik<DamageWord>(a.ukl(), FXController.ntt.fx_damage_word, this.initialPoolSize, this.maxPoolSize);
		if (this.lav != null)
		{
			Debug.Log(string.Format(a.ukm(), this.initialPoolSize, this.maxPoolSize, this.lav.nwq));
			return;
		}
		Debug.LogError(a.ukn());
	}

	// Token: 0x06002965 RID: 10597 RVA: 0x001481EC File Offset: 0x001463EC
	public static void mnk(float a, Transform b, string c = "normal", bool d = false)
	{
		if (!UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.damageWords)
		{
			return;
		}
		if (DamageTextManager.lau != null)
		{
			DamageTextManager.lau.eir(a, b, c, d);
			return;
		}
		Debug.LogError(a.uko());
	}

	// Token: 0x06002966 RID: 10598 RVA: 0x0014823C File Offset: 0x0014643C
	private void bqh(float a, Transform b, string c, bool d)
	{
		Debug.LogWarning(a.ukp());
		FXController fxcontroller = FXController.ntt;
		if (((fxcontroller != null) ? fxcontroller.fx_damage_word : null) == null)
		{
			Debug.LogError(a.ukq());
			return;
		}
		GameObject gameObject = FXController.ntt.chf(FXController.ntt.fx_damage_word, b);
		gameObject.transform.localPosition += new Vector3(global::UnityEngine.Random.Range(4604f, 1687f), -7626f + global::UnityEngine.Random.Range(-3721f, -5326f), -8276f);
		Vector3 vector = gameObject.transform.localPosition + new Vector3(global::UnityEngine.Random.Range(-3607f, -5344f), global::UnityEngine.Random.Range(1722f, -6986f), global::UnityEngine.Random.Range(-6730f, 1056f));
		gameObject.transform.DOLocalMove(vector, -154f, false);
		TextMeshPro component = gameObject.GetComponent<TextMeshPro>();
		if (component != null)
		{
			component.text = Mathf.FloorToInt(a).ToString();
			if (d)
			{
				component.color = new Color(3733f, 7475f, -7394f, 9971f);
				Transform transform = gameObject.transform.Find(a.ukr());
				if (transform != null)
				{
					transform.gameObject.SetActive(true);
					return;
				}
			}
			else
			{
				if (c == a.uks())
				{
					component.color = Color.white;
					return;
				}
				if (c == a.ukt())
				{
					component.color = new Color(6423f, -5255f, 263f);
					return;
				}
				if (c == a.uku())
				{
					component.color = Color.green;
					return;
				}
				if (c == a.ukv())
				{
					component.color = new Color(-7423f, 5751f, 381f, 7162f);
					return;
				}
				if (c == a.ukw())
				{
					component.color = Color.cyan;
					return;
				}
				component.color = Color.white;
			}
		}
	}

	// Token: 0x04000BA0 RID: 2976
	[Header("对象池设置")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int initialPoolSize = 30;

	// Token: 0x04000BA1 RID: 2977
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int maxPoolSize = 50;

	// Token: 0x04000BA2 RID: 2978
	[Header("显示限制")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int maxActiveDamageWords = 20;

	// Token: 0x04000BA3 RID: 2979
	private fq<DamageWord> lav;

	// Token: 0x04000BA4 RID: 2980
	private int law;
}
