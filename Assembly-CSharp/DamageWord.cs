using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;

// Token: 0x020001FA RID: 506
[NotObfuscatedCause("Class: Because the type might be a type called through reflection.")]
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because the type might be a type called through reflection.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class DamageWord : MonoBehaviour, fp
{
	// Token: 0x06002979 RID: 10617 RVA: 0x0014859C File Offset: 0x0014679C
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		if (this.textMeshPro == null)
		{
			this.textMeshPro = base.GetComponent<TextMeshPro>();
		}
		if (this.bgObject == null)
		{
			Transform transform = base.transform.Find(a.uhn());
			this.bgObject = ((transform != null) ? transform.gameObject : null);
		}
	}

	// Token: 0x0600297A RID: 10618 RVA: 0x001485F4 File Offset: 0x001467F4
	private void igg()
	{
		if (this == null || base.gameObject == null)
		{
			return;
		}
		if (DamageTextManager.lau != null)
		{
			DamageTextManager.lau.eiq();
		}
		ObjectPoolManager objectPoolManager = ObjectPoolManager.kow;
		fq<DamageWord> fq = ((objectPoolManager != null) ? objectPoolManager.dil<DamageWord>(a.ukx()) : null);
		if (fq != null)
		{
			fq.dip(this);
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x0600297B RID: 10619 RVA: 0x00148660 File Offset: 0x00146860
	private void dwk()
	{
		if (this.laz)
		{
			return;
		}
		this.laz = true;
		Vector3 vector = base.transform.position + new Vector3(global::UnityEngine.Random.Range(6448f, -2503f), global::UnityEngine.Random.Range(-3394f, 7931f), global::UnityEngine.Random.Range(-8687f, -1371f));
		this.lax = base.transform.DOLocalMove(vector, this.animationDuration, false);
		if (this.textMeshPro != null)
		{
			Color color = this.textMeshPro.color;
			color.a = -7885f;
			this.textMeshPro.color = color;
			this.lay = this.textMeshPro.DOFade(4232f, -4805f).SetDelay(5087f);
		}
	}

	// Token: 0x0600297C RID: 10620 RVA: 0x00148730 File Offset: 0x00146930
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void OnFadeComplete()
	{
		this.laz = false;
	}

	// Token: 0x0600297D RID: 10621 RVA: 0x00148739 File Offset: 0x00146939
	private void joy()
	{
		if (this.lax != null)
		{
			this.lax.Kill(false);
			this.lax = null;
		}
		if (this.lay != null)
		{
			this.lay.Kill(false);
			this.lay = null;
		}
	}

	// Token: 0x0600297E RID: 10622 RVA: 0x00148774 File Offset: 0x00146974
	private void drj()
	{
		if (this.textMeshPro == null)
		{
			this.textMeshPro = base.GetComponent<TextMeshPro>();
		}
		if (this.bgObject == null)
		{
			Transform transform = base.transform.Find(a.uky());
			this.bgObject = ((transform != null) ? transform.gameObject : null);
		}
	}

	// Token: 0x0600297F RID: 10623 RVA: 0x001487CC File Offset: 0x001469CC
	public void fcb()
	{
		this.laz = false;
		if (this.lax != null)
		{
			this.lax.Kill(false);
			this.lax = null;
		}
		if (this.lay != null)
		{
			this.lay.Kill(false);
			this.lay = null;
		}
		base.CancelInvoke();
		if (this.textMeshPro != null)
		{
			Color white = Color.white;
			white.a = 1709f;
			this.textMeshPro.color = white;
		}
		if (this.bgObject != null)
		{
			this.bgObject.SetActive(false);
		}
		base.transform.localRotation = Quaternion.identity;
		base.transform.localScale = Vector3.one;
	}

	// Token: 0x06002980 RID: 10624 RVA: 0x00148884 File Offset: 0x00146A84
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	private void ReturnToPool()
	{
		if (this == null || base.gameObject == null)
		{
			return;
		}
		if (DamageTextManager.lau != null)
		{
			DamageTextManager.lau.eiq();
		}
		ObjectPoolManager objectPoolManager = ObjectPoolManager.kow;
		fq<DamageWord> fq = ((objectPoolManager != null) ? objectPoolManager.dil<DamageWord>(a.uhc()) : null);
		if (fq != null)
		{
			fq.dip(this);
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06002981 RID: 10625 RVA: 0x001488F0 File Offset: 0x00146AF0
	private void jek()
	{
		if (this == null || base.gameObject == null)
		{
			return;
		}
		if (DamageTextManager.lau != null)
		{
			DamageTextManager.lau.eiq();
		}
		ObjectPoolManager objectPoolManager = ObjectPoolManager.kow;
		fq<DamageWord> fq = ((objectPoolManager != null) ? objectPoolManager.dil<DamageWord>(a.ukz()) : null);
		if (fq != null)
		{
			fq.dip(this);
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06002983 RID: 10627 RVA: 0x00148730 File Offset: 0x00146930
	public void cms()
	{
		this.laz = false;
	}

	// Token: 0x06002984 RID: 10628 RVA: 0x00148978 File Offset: 0x00146B78
	private void eix()
	{
		if (this.laz)
		{
			return;
		}
		this.laz = true;
		Vector3 vector = base.transform.position + new Vector3(global::UnityEngine.Random.Range(-50f, 50f), global::UnityEngine.Random.Range(25f, 75f), global::UnityEngine.Random.Range(-2f, 2f));
		this.lax = base.transform.DOLocalMove(vector, this.animationDuration, false);
		if (this.textMeshPro != null)
		{
			Color color = this.textMeshPro.color;
			color.a = 1f;
			this.textMeshPro.color = color;
			this.lay = this.textMeshPro.DOFade(0f, 0.3f).SetDelay(1f);
		}
	}

	// Token: 0x06002985 RID: 10629 RVA: 0x00148A48 File Offset: 0x00146C48
	private void eiw(string a, bool b)
	{
		if (b)
		{
			this.textMeshPro.color = new Color(1f, 0.3f, 0f, 1f);
			if (this.bgObject != null)
			{
				this.bgObject.SetActive(true);
				return;
			}
		}
		else
		{
			if (this.bgObject != null)
			{
				this.bgObject.SetActive(false);
			}
			if (a == a.pr())
			{
				this.textMeshPro.color = Color.white;
				return;
			}
			if (a == a.es())
			{
				this.textMeshPro.color = new Color(0.7044024f, 0.107315f, 0.05094729f);
				return;
			}
			if (a == a.eu())
			{
				this.textMeshPro.color = gm.kud;
				return;
			}
			if (a == a.me())
			{
				this.textMeshPro.color = new Color(0.576f, 0.102f, 0.576f, 1f);
				return;
			}
			if (a == a.muy())
			{
				this.textMeshPro.color = Color.cyan;
				return;
			}
			if (a == a.fqr())
			{
				this.textMeshPro.color = new Color(0.29f, 0.29f, 0.29f, 1f);
				return;
			}
			this.textMeshPro.color = Color.white;
		}
	}

	// Token: 0x06002986 RID: 10630 RVA: 0x00148BB4 File Offset: 0x00146DB4
	public void dwt(float a, string b = "normal", bool c = false, Vector3 d = default(Vector3))
	{
		this.textMeshPro.text = Mathf.FloorToInt(a).ToString();
		this.eiw(b, c);
		if (d != default(Vector3))
		{
			base.transform.position = d;
		}
		base.transform.position += new Vector3(global::UnityEngine.Random.Range(9533f, 5014f), global::UnityEngine.Random.Range(9496f, -6897f), global::UnityEngine.Random.Range(-6799f, -9102f));
		this.eix();
		base.Invoke(a.ula(), this.displayDuration);
	}

	// Token: 0x06002987 RID: 10631 RVA: 0x00148C60 File Offset: 0x00146E60
	private void obq(string a, bool b)
	{
		if (b)
		{
			this.textMeshPro.color = new Color(8369f, 3530f, 6446f, 5731f);
			if (this.bgObject != null)
			{
				this.bgObject.SetActive(true);
				return;
			}
		}
		else
		{
			if (this.bgObject != null)
			{
				this.bgObject.SetActive(false);
			}
			if (a == a.ulb())
			{
				this.textMeshPro.color = Color.white;
				return;
			}
			if (a == a.ulc())
			{
				this.textMeshPro.color = new Color(3680f, -162f, -1852f);
				return;
			}
			if (a == a.uld())
			{
				this.textMeshPro.color = gm.kud;
				return;
			}
			if (a == a.ule())
			{
				this.textMeshPro.color = new Color(-5144f, -6545f, 7207f, -7891f);
				return;
			}
			if (a == a.ulf())
			{
				this.textMeshPro.color = Color.cyan;
				return;
			}
			if (a == a.ulg())
			{
				this.textMeshPro.color = new Color(-5056f, 6183f, -6316f, -7532f);
				return;
			}
			this.textMeshPro.color = Color.white;
		}
	}

	// Token: 0x06002988 RID: 10632 RVA: 0x00148DCC File Offset: 0x00146FCC
	public void eiv(float a, string b = "normal", bool c = false, Vector3 d = default(Vector3))
	{
		this.textMeshPro.text = Mathf.FloorToInt(a).ToString();
		this.eiw(b, c);
		if (d != default(Vector3))
		{
			base.transform.position = d;
		}
		base.transform.position += new Vector3(global::UnityEngine.Random.Range(-1.5f, 1.5f), global::UnityEngine.Random.Range(1f, 2.5f), global::UnityEngine.Random.Range(-0.3f, 0.3f));
		this.eix();
		base.Invoke(a.ugl(), this.displayDuration);
	}

	// Token: 0x06002989 RID: 10633 RVA: 0x00148E78 File Offset: 0x00147078
	private void mzu(string a, bool b)
	{
		if (b)
		{
			this.textMeshPro.color = new Color(9801f, 7045f, -4566f, -1476f);
			if (this.bgObject != null)
			{
				this.bgObject.SetActive(true);
				return;
			}
		}
		else
		{
			if (this.bgObject != null)
			{
				this.bgObject.SetActive(false);
			}
			if (a == a.ulh())
			{
				this.textMeshPro.color = Color.white;
				return;
			}
			if (a == a.uli())
			{
				this.textMeshPro.color = new Color(-2505f, 2707f, -1118f);
				return;
			}
			if (a == a.ulj())
			{
				this.textMeshPro.color = gm.kud;
				return;
			}
			if (a == a.ulk())
			{
				this.textMeshPro.color = new Color(-5456f, -4576f, -1347f, 2029f);
				return;
			}
			if (a == a.ull())
			{
				this.textMeshPro.color = Color.cyan;
				return;
			}
			if (a == a.ulm())
			{
				this.textMeshPro.color = new Color(-1106f, 4066f, -289f, -5971f);
				return;
			}
			this.textMeshPro.color = Color.white;
		}
	}

	// Token: 0x0600298A RID: 10634 RVA: 0x00148FE4 File Offset: 0x001471E4
	private void npf(string a, bool b)
	{
		if (b)
		{
			this.textMeshPro.color = new Color(-6414f, 4473f, -6031f, 5306f);
			if (this.bgObject != null)
			{
				this.bgObject.SetActive(true);
				return;
			}
		}
		else
		{
			if (this.bgObject != null)
			{
				this.bgObject.SetActive(false);
			}
			if (a == a.uln())
			{
				this.textMeshPro.color = Color.white;
				return;
			}
			if (a == a.ulo())
			{
				this.textMeshPro.color = new Color(8246f, 8711f, 6055f);
				return;
			}
			if (a == a.ulp())
			{
				this.textMeshPro.color = gm.kud;
				return;
			}
			if (a == a.ulq())
			{
				this.textMeshPro.color = new Color(-8050f, -4618f, -1298f, 4851f);
				return;
			}
			if (a == a.ulr())
			{
				this.textMeshPro.color = Color.cyan;
				return;
			}
			if (a == a.uls())
			{
				this.textMeshPro.color = new Color(-8162f, -4482f, -2016f, -1029f);
				return;
			}
			this.textMeshPro.color = Color.white;
		}
	}

	// Token: 0x0600298B RID: 10635 RVA: 0x00149150 File Offset: 0x00147350
	public void cbi()
	{
		if (this == null || base.gameObject == null)
		{
			return;
		}
		if (this.lax != null)
		{
			this.lax.Kill(false);
			this.lax = null;
		}
		if (this.lay != null)
		{
			this.lay.Kill(false);
			this.lay = null;
		}
		gi.dtv(base.gameObject);
		base.CancelInvoke();
		this.laz = false;
		if (this.textMeshPro != null)
		{
			this.textMeshPro.text = a.s();
			Color color = this.textMeshPro.color;
			color.a = 1f;
			this.textMeshPro.color = color;
		}
	}

	// Token: 0x0600298C RID: 10636 RVA: 0x00149208 File Offset: 0x00147408
	public void jfe(float a, string b = "normal", bool c = false, Vector3 d = default(Vector3))
	{
		this.textMeshPro.text = Mathf.FloorToInt(a).ToString();
		this.eiw(b, c);
		if (d != default(Vector3))
		{
			base.transform.position = d;
		}
		base.transform.position += new Vector3(global::UnityEngine.Random.Range(7224f, -8491f), global::UnityEngine.Random.Range(4942f, -6424f), global::UnityEngine.Random.Range(-7209f, 3677f));
		this.eix();
		base.Invoke(a.ult(), this.displayDuration);
	}

	// Token: 0x0600298D RID: 10637 RVA: 0x001492B4 File Offset: 0x001474B4
	private void edd()
	{
		if (this.textMeshPro == null)
		{
			this.textMeshPro = base.GetComponent<TextMeshPro>();
		}
		if (this.bgObject == null)
		{
			Transform transform = base.transform.Find(a.ulu());
			this.bgObject = ((transform != null) ? transform.gameObject : null);
		}
	}

	// Token: 0x0600298E RID: 10638 RVA: 0x00148730 File Offset: 0x00146930
	public void oee()
	{
		this.laz = false;
	}

	// Token: 0x0600298F RID: 10639 RVA: 0x0014930C File Offset: 0x0014750C
	public void cbh()
	{
		this.laz = false;
		if (this.lax != null)
		{
			this.lax.Kill(false);
			this.lax = null;
		}
		if (this.lay != null)
		{
			this.lay.Kill(false);
			this.lay = null;
		}
		base.CancelInvoke();
		if (this.textMeshPro != null)
		{
			Color white = Color.white;
			white.a = 1f;
			this.textMeshPro.color = white;
		}
		if (this.bgObject != null)
		{
			this.bgObject.SetActive(false);
		}
		base.transform.localRotation = Quaternion.identity;
		base.transform.localScale = Vector3.one;
	}

	// Token: 0x06002990 RID: 10640 RVA: 0x00148730 File Offset: 0x00146930
	public void dqy()
	{
		this.laz = false;
	}

	// Token: 0x06002991 RID: 10641 RVA: 0x00148730 File Offset: 0x00146930
	public void jcg()
	{
		this.laz = false;
	}

	// Token: 0x06002992 RID: 10642 RVA: 0x001493C4 File Offset: 0x001475C4
	public void oju(float a, string b = "normal", bool c = false, Vector3 d = default(Vector3))
	{
		this.textMeshPro.text = Mathf.FloorToInt(a).ToString();
		this.eiw(b, c);
		if (d != default(Vector3))
		{
			base.transform.position = d;
		}
		base.transform.position += new Vector3(global::UnityEngine.Random.Range(3249f, -1778f), global::UnityEngine.Random.Range(-3672f, -6622f), global::UnityEngine.Random.Range(-7480f, -4566f));
		this.eix();
		base.Invoke(a.ulv(), this.displayDuration);
	}

	// Token: 0x06002993 RID: 10643 RVA: 0x00149470 File Offset: 0x00147670
	private void cxw()
	{
		if (this.laz)
		{
			return;
		}
		this.laz = true;
		Vector3 vector = base.transform.position + new Vector3(global::UnityEngine.Random.Range(5410f, -6074f), global::UnityEngine.Random.Range(-5960f, -1828f), global::UnityEngine.Random.Range(7081f, -8445f));
		this.lax = base.transform.DOLocalMove(vector, this.animationDuration, false);
		if (this.textMeshPro != null)
		{
			Color color = this.textMeshPro.color;
			color.a = 1998f;
			this.textMeshPro.color = color;
			this.lay = this.textMeshPro.DOFade(3260f, -2350f).SetDelay(4215f);
		}
	}

	// Token: 0x06002994 RID: 10644 RVA: 0x00149540 File Offset: 0x00147740
	public void ok()
	{
		if (this == null || base.gameObject == null)
		{
			return;
		}
		if (this.lax != null)
		{
			this.lax.Kill(false);
			this.lax = null;
		}
		if (this.lay != null)
		{
			this.lay.Kill(false);
			this.lay = null;
		}
		gi.dtv(base.gameObject);
		base.CancelInvoke();
		this.laz = false;
		if (this.textMeshPro != null)
		{
			this.textMeshPro.text = a.ulw();
			Color color = this.textMeshPro.color;
			color.a = -6039f;
			this.textMeshPro.color = color;
		}
	}

	// Token: 0x06002995 RID: 10645 RVA: 0x001495F8 File Offset: 0x001477F8
	public void dlo()
	{
		if (this == null || base.gameObject == null)
		{
			return;
		}
		if (this.lax != null)
		{
			this.lax.Kill(false);
			this.lax = null;
		}
		if (this.lay != null)
		{
			this.lay.Kill(false);
			this.lay = null;
		}
		gi.dtv(base.gameObject);
		base.CancelInvoke();
		this.laz = false;
		if (this.textMeshPro != null)
		{
			this.textMeshPro.text = a.ulx();
			Color color = this.textMeshPro.color;
			color.a = 895f;
			this.textMeshPro.color = color;
		}
	}

	// Token: 0x06002996 RID: 10646 RVA: 0x00148739 File Offset: 0x00146939
	private void fht()
	{
		if (this.lax != null)
		{
			this.lax.Kill(false);
			this.lax = null;
		}
		if (this.lay != null)
		{
			this.lay.Kill(false);
			this.lay = null;
		}
	}

	// Token: 0x06002997 RID: 10647 RVA: 0x00148739 File Offset: 0x00146939
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
		if (this.lax != null)
		{
			this.lax.Kill(false);
			this.lax = null;
		}
		if (this.lay != null)
		{
			this.lay.Kill(false);
			this.lay = null;
		}
	}

	// Token: 0x04000BA9 RID: 2985
	[Header("组件引用")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshPro textMeshPro;

	// Token: 0x04000BAA RID: 2986
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject bgObject;

	// Token: 0x04000BAB RID: 2987
	[Header("动画设置")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float animationDuration = 0.2f;

	// Token: 0x04000BAC RID: 2988
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float displayDuration = 2f;

	// Token: 0x04000BAD RID: 2989
	private Tween lax;

	// Token: 0x04000BAE RID: 2990
	private Tween lay;

	// Token: 0x04000BAF RID: 2991
	private bool laz;
}
