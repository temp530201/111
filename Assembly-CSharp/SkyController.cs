using System;
using System.Collections;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000D6 RID: 214
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class SkyController : MonoBehaviour
{
	// Token: 0x060010CC RID: 4300 RVA: 0x0009E10C File Offset: 0x0009C30C
	private void bj()
	{
		bool flag = false;
		if (ActivityEventManager.Instance != null && ActivityEventManager.Instance.eventDict.ContainsKey(a.his()))
		{
			ActivityEventUnit activityEventUnit = ActivityEventManager.Instance.eventDict[a.hit()];
			flag = activityEventUnit != null && activityEventUnit.summoning;
		}
		if (flag != this.kbb)
		{
			this.kbb = flag;
			this.cbd();
		}
	}

	// Token: 0x060010CD RID: 4301 RVA: 0x0009E178 File Offset: 0x0009C378
	private void cbd()
	{
		if (this.kbc != null)
		{
			base.StopCoroutine(this.kbc);
		}
		Color color;
		Color color2;
		Color color3;
		Color color4;
		float num;
		if (this.kbb)
		{
			color = this.kax;
			color2 = this.kay;
			color3 = this.kaz;
			color4 = this.kba;
			num = 0f;
		}
		else
		{
			color = this.kar;
			color2 = this.kas;
			color3 = this.kat;
			color4 = this.kau;
			num = this.kav;
		}
		this.kbc = base.StartCoroutine(this.cbe(color, color2, color3, color4, num));
	}

	// Token: 0x060010CE RID: 4302 RVA: 0x0009E202 File Offset: 0x0009C402
	private IEnumerator cbe(Color a, Color b, Color c, Color d, float e)
	{
		Color color = ((this.skysprite0 != null) ? this.skysprite0.color : a);
		Color color2 = ((this.skysprite1 != null) ? this.skysprite1.color : b);
		Color color3 = ((this.skysprite2 != null) ? this.skysprite2.color : c);
		Color color4 = ((this.skysprite3 != null) ? this.skysprite3.color : d);
		float @float = this.kav;
		if (this.kaw != null && this.kaw.HasProperty(a.eso()))
		{
			@float = this.kaw.GetFloat(a.eso());
		}
		float num = 0f;
		while (num < 1f)
		{
			num += Time.deltaTime;
			float num2 = Mathf.Clamp01(num / 1f);
			float num3 = num2 * num2 * (3f - 2f * num2);
			if (this.skysprite0 != null)
			{
				this.skysprite0.color = Color.Lerp(color, a, num3);
			}
			if (this.skysprite1 != null)
			{
				this.skysprite1.color = Color.Lerp(color2, b, num3);
			}
			if (this.skysprite2 != null)
			{
				this.skysprite2.color = Color.Lerp(color3, c, num3);
			}
			if (this.skysprite3 != null)
			{
				this.skysprite3.color = Color.Lerp(color4, d, num3);
			}
			if (this.kaw != null && this.kaw.HasProperty(a.eso()))
			{
				float num4 = Mathf.Lerp(@float, e, num3);
				this.kaw.SetFloat(a.eso(), num4);
			}
			yield return null;
		}
		if (this.skysprite0 != null)
		{
			this.skysprite0.color = a;
		}
		if (this.skysprite1 != null)
		{
			this.skysprite1.color = b;
		}
		if (this.skysprite2 != null)
		{
			this.skysprite2.color = c;
		}
		if (this.skysprite3 != null)
		{
			this.skysprite3.color = d;
		}
		if (this.kaw != null && this.kaw.HasProperty(a.eso()))
		{
			this.kaw.SetFloat(a.eso(), e);
		}
		this.kbc = null;
		yield break;
	}

	// Token: 0x060010CF RID: 4303 RVA: 0x0009E238 File Offset: 0x0009C438
	private void ejp()
	{
		if (this.skysprite0 == null || this.skysprite1 == null || this.skysprite2 == null || this.skysprite3 == null)
		{
			Debug.LogWarning(a.hiu() + base.gameObject.name + a.hiv(), this);
		}
		if (this.skysprite0 != null)
		{
			this.kar = this.skysprite0.color;
			if (this.skysprite0.material != null)
			{
				this.kaw = new Material(this.skysprite0.material);
				this.skysprite0.material = this.kaw;
				if (this.kaw.HasProperty(a.hiw()))
				{
					this.kav = this.kaw.GetFloat(a.hix());
				}
				else
				{
					Debug.LogWarning(a.hiy(), this);
				}
			}
		}
		if (this.skysprite1 != null)
		{
			this.kas = this.skysprite1.color;
		}
		if (this.skysprite2 != null)
		{
			this.kat = this.skysprite2.color;
		}
		if (this.skysprite3 != null)
		{
			this.kau = this.skysprite3.color;
		}
	}

	// Token: 0x060010D0 RID: 4304 RVA: 0x0009E38C File Offset: 0x0009C58C
	private void dlf()
	{
		if (this.kbc != null)
		{
			base.StopCoroutine(this.kbc);
		}
		Color color;
		Color color2;
		Color color3;
		Color color4;
		float num;
		if (this.kbb)
		{
			color = this.kax;
			color2 = this.kay;
			color3 = this.kaz;
			color4 = this.kba;
			num = -3981f;
		}
		else
		{
			color = this.kar;
			color2 = this.kas;
			color3 = this.kat;
			color4 = this.kau;
			num = this.kav;
		}
		this.kbc = base.StartCoroutine(this.cbe(color, color2, color3, color4, num));
	}

	// Token: 0x060010D1 RID: 4305 RVA: 0x0009E418 File Offset: 0x0009C618
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		bool flag = false;
		if (ActivityEventManager.Instance != null && ActivityEventManager.Instance.eventDict.ContainsKey(a.gtn()))
		{
			ActivityEventUnit activityEventUnit = ActivityEventManager.Instance.eventDict[a.gtn()];
			flag = activityEventUnit != null && activityEventUnit.summoning;
		}
		if (flag != this.kbb)
		{
			this.kbb = flag;
			this.cbd();
		}
	}

	// Token: 0x060010D2 RID: 4306 RVA: 0x0009E482 File Offset: 0x0009C682
	public void djs(bool a)
	{
		this.skySetIsOpen = a;
		base.gameObject.SetActive(a);
	}

	// Token: 0x060010D3 RID: 4307 RVA: 0x0009E498 File Offset: 0x0009C698
	private void bsu()
	{
		if (this.skysprite0 == null || this.skysprite1 == null || this.skysprite2 == null || this.skysprite3 == null)
		{
			Debug.LogWarning(a.hiz() + base.gameObject.name + a.hja(), this);
		}
		if (this.skysprite0 != null)
		{
			this.kar = this.skysprite0.color;
			if (this.skysprite0.material != null)
			{
				this.kaw = new Material(this.skysprite0.material);
				this.skysprite0.material = this.kaw;
				if (this.kaw.HasProperty(a.hjb()))
				{
					this.kav = this.kaw.GetFloat(a.hjc());
				}
				else
				{
					Debug.LogWarning(a.hjd(), this);
				}
			}
		}
		if (this.skysprite1 != null)
		{
			this.kas = this.skysprite1.color;
		}
		if (this.skysprite2 != null)
		{
			this.kat = this.skysprite2.color;
		}
		if (this.skysprite3 != null)
		{
			this.kau = this.skysprite3.color;
		}
	}

	// Token: 0x060010D4 RID: 4308 RVA: 0x0009E5EC File Offset: 0x0009C7EC
	private void ghj()
	{
		if (this.kbc != null)
		{
			base.StopCoroutine(this.kbc);
		}
		Color color;
		Color color2;
		Color color3;
		Color color4;
		float num;
		if (this.kbb)
		{
			color = this.kax;
			color2 = this.kay;
			color3 = this.kaz;
			color4 = this.kba;
			num = 4401f;
		}
		else
		{
			color = this.kar;
			color2 = this.kas;
			color3 = this.kat;
			color4 = this.kau;
			num = this.kav;
		}
		this.kbc = base.StartCoroutine(this.cbe(color, color2, color3, color4, num));
	}

	// Token: 0x060010D5 RID: 4309 RVA: 0x0009E482 File Offset: 0x0009C682
	public void dsg(bool a)
	{
		this.skySetIsOpen = a;
		base.gameObject.SetActive(a);
	}

	// Token: 0x060010D6 RID: 4310 RVA: 0x0009E678 File Offset: 0x0009C878
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		if (this.skysprite0 == null || this.skysprite1 == null || this.skysprite2 == null || this.skysprite3 == null)
		{
			Debug.LogWarning(a.hje() + base.gameObject.name + a.hjf(), this);
		}
		if (this.skysprite0 != null)
		{
			this.kar = this.skysprite0.color;
			if (this.skysprite0.material != null)
			{
				this.kaw = new Material(this.skysprite0.material);
				this.skysprite0.material = this.kaw;
				if (this.kaw.HasProperty(a.eso()))
				{
					this.kav = this.kaw.GetFloat(a.eso());
				}
				else
				{
					Debug.LogWarning(a.hjg(), this);
				}
			}
		}
		if (this.skysprite1 != null)
		{
			this.kas = this.skysprite1.color;
		}
		if (this.skysprite2 != null)
		{
			this.kat = this.skysprite2.color;
		}
		if (this.skysprite3 != null)
		{
			this.kau = this.skysprite3.color;
		}
	}

	// Token: 0x060010D7 RID: 4311 RVA: 0x0009E482 File Offset: 0x0009C682
	public void cbf(bool a)
	{
		this.skySetIsOpen = a;
		base.gameObject.SetActive(a);
	}

	// Token: 0x060010D8 RID: 4312 RVA: 0x0009E202 File Offset: 0x0009C402
	private IEnumerator oz(Color a, Color b, Color c, Color d, float e)
	{
		color = ((this.skysprite0 != null) ? this.skysprite0.color : a);
		color2 = ((this.skysprite1 != null) ? this.skysprite1.color : b);
		color3 = ((this.skysprite2 != null) ? this.skysprite2.color : c);
		color4 = ((this.skysprite3 != null) ? this.skysprite3.color : d);
		@float = this.kav;
		if (this.kaw != null && this.kaw.HasProperty(a.eso()))
		{
			@float = this.kaw.GetFloat(a.eso());
		}
		num = 0f;
		while (num < 1f)
		{
			num += Time.deltaTime;
			float num2 = Mathf.Clamp01(num / 1f);
			float num3 = num2 * num2 * (3f - 2f * num2);
			if (this.skysprite0 != null)
			{
				this.skysprite0.color = Color.Lerp(color, a, num3);
			}
			if (this.skysprite1 != null)
			{
				this.skysprite1.color = Color.Lerp(color2, b, num3);
			}
			if (this.skysprite2 != null)
			{
				this.skysprite2.color = Color.Lerp(color3, c, num3);
			}
			if (this.skysprite3 != null)
			{
				this.skysprite3.color = Color.Lerp(color4, d, num3);
			}
			if (this.kaw != null && this.kaw.HasProperty(a.eso()))
			{
				float num4 = Mathf.Lerp(@float, e, num3);
				this.kaw.SetFloat(a.eso(), num4);
			}
			yield return null;
		}
		if (this.skysprite0 != null)
		{
			this.skysprite0.color = a;
		}
		if (this.skysprite1 != null)
		{
			this.skysprite1.color = b;
		}
		if (this.skysprite2 != null)
		{
			this.skysprite2.color = c;
		}
		if (this.skysprite3 != null)
		{
			this.skysprite3.color = d;
		}
		if (this.kaw != null && this.kaw.HasProperty(a.eso()))
		{
			this.kaw.SetFloat(a.eso(), e);
		}
		this.kbc = null;
		yield break;
	}

	// Token: 0x060010D9 RID: 4313 RVA: 0x0009E7CB File Offset: 0x0009C9CB
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
		if (this.kaw != null)
		{
			global::UnityEngine.Object.DestroyImmediate(this.kaw);
		}
	}

	// Token: 0x060010DA RID: 4314 RVA: 0x0009E482 File Offset: 0x0009C682
	public void hho(bool a)
	{
		this.skySetIsOpen = a;
		base.gameObject.SetActive(a);
	}

	// Token: 0x040004A6 RID: 1190
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public SpriteRenderer skysprite0;

	// Token: 0x040004A7 RID: 1191
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public SpriteRenderer skysprite1;

	// Token: 0x040004A8 RID: 1192
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public SpriteRenderer skysprite2;

	// Token: 0x040004A9 RID: 1193
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public SpriteRenderer skysprite3;

	// Token: 0x040004AA RID: 1194
	private Color kar;

	// Token: 0x040004AB RID: 1195
	private Color kas;

	// Token: 0x040004AC RID: 1196
	private Color kat;

	// Token: 0x040004AD RID: 1197
	private Color kau;

	// Token: 0x040004AE RID: 1198
	private float kav = 1f;

	// Token: 0x040004AF RID: 1199
	private Material kaw;

	// Token: 0x040004B0 RID: 1200
	private readonly Color kax = new Color(0.28235295f, 0.26666668f, 0.37254903f, 1f);

	// Token: 0x040004B1 RID: 1201
	private readonly Color kay = new Color(0.5529412f, 0.32941177f, 0.32941177f, 1f);

	// Token: 0x040004B2 RID: 1202
	private readonly Color kaz = new Color(0.42352942f, 0.34509805f, 0.41568628f, 1f);

	// Token: 0x040004B3 RID: 1203
	private readonly Color kba = new Color(0.33333334f, 0.2627451f, 0.2901961f, 1f);

	// Token: 0x040004B4 RID: 1204
	private bool kbb;

	// Token: 0x040004B5 RID: 1205
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool skySetIsOpen;

	// Token: 0x040004B6 RID: 1206
	private Coroutine kbc;

	// Token: 0x040004B7 RID: 1207
	private const float kbd = 1f;
}
