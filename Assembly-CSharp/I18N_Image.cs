using System;
using System.Collections;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000177 RID: 375
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class I18N_Image : MonoBehaviour
{
	// Token: 0x06001E41 RID: 7745 RVA: 0x000F8ED0 File Offset: 0x000F70D0
	public void kyg()
	{
		if (string.IsNullOrEmpty(this.imageId))
		{
			Debug.LogWarning(a.niz() + base.gameObject.name + a.nja());
			return;
		}
		Debug.Log(string.Format(a.njb(), this.imageId, Application.isPlaying));
		if (this.koq == null && this.kor == null && this.kos == null)
		{
			this.dho();
		}
		string text = a.njc();
		if (MainController.kfg != null && MainController.kfg.i18N_Controller != null)
		{
			text = MainController.kfg.i18N_Controller.dhf(this.imageId);
		}
		Debug.Log(a.njd() + text + a.nje());
		if (string.IsNullOrEmpty(text))
		{
			Debug.LogWarning(a.njf() + this.imageId + a.njg());
			return;
		}
		Sprite sprite = Resources.Load<Sprite>(text);
		Texture2D texture2D = Resources.Load<Texture2D>(text);
		if (sprite == null && texture2D == null)
		{
			Debug.LogError(a.njh() + text);
			return;
		}
		if (this.koq != null && sprite != null)
		{
			this.koq.sprite = sprite;
			Debug.Log(a.nji());
			return;
		}
		if (this.kor != null && sprite != null)
		{
			this.kor.sprite = sprite;
			Debug.Log(a.njj());
			return;
		}
		if (this.kos != null && texture2D != null)
		{
			this.kos.texture = texture2D;
			Debug.Log(a.njk());
			return;
		}
		Debug.LogWarning(a.njl() + base.gameObject.name + a.njm());
	}

	// Token: 0x06001E42 RID: 7746 RVA: 0x000F90A8 File Offset: 0x000F72A8
	private void ia()
	{
		Debug.Log(a.njn() + this.imageId + a.njo() + base.gameObject.name);
		this.dho();
		if (!string.IsNullOrEmpty(this.imageId))
		{
			base.StartCoroutine(this.dhn());
		}
	}

	// Token: 0x06001E43 RID: 7747 RVA: 0x000F90FA File Offset: 0x000F72FA
	private IEnumerator dhn()
	{
		Debug.Log(a.niw() + this.imageId + a.nix());
		while (MainController.kfg == null)
		{
			yield return null;
		}
		while (MainController.kfg.i18N_Controller == null)
		{
			yield return null;
		}
		while (kr.giy() == null || kr.giy().Count == 0)
		{
			yield return new WaitForSeconds(0.1f);
		}
		Debug.Log(a.niy() + this.imageId + a.nix());
		MainController.kfg.i18N_Controller.i18n_images.Add(this);
		this.dhq();
		yield break;
	}

	// Token: 0x06001E44 RID: 7748 RVA: 0x000F9109 File Offset: 0x000F7309
	private void dho()
	{
		this.koq = base.GetComponent<Image>();
		this.kor = base.GetComponent<SpriteRenderer>();
		this.kos = base.GetComponent<RawImage>();
	}

	// Token: 0x06001E45 RID: 7749 RVA: 0x000F9130 File Offset: 0x000F7330
	public void bjr()
	{
		if (string.IsNullOrEmpty(this.imageId))
		{
			Debug.LogWarning(a.njp() + base.gameObject.name + a.njq());
			return;
		}
		Debug.Log(string.Format(a.njr(), this.imageId, Application.isPlaying));
		if (this.koq == null && this.kor == null && this.kos == null)
		{
			this.dho();
		}
		string text = a.njs();
		if (MainController.kfg != null && MainController.kfg.i18N_Controller != null)
		{
			text = MainController.kfg.i18N_Controller.dhf(this.imageId);
		}
		Debug.Log(a.njt() + text + a.nju());
		if (string.IsNullOrEmpty(text))
		{
			Debug.LogWarning(a.njv() + this.imageId + a.njw());
			return;
		}
		Sprite sprite = Resources.Load<Sprite>(text);
		Texture2D texture2D = Resources.Load<Texture2D>(text);
		if (sprite == null && texture2D == null)
		{
			Debug.LogError(a.njx() + text);
			return;
		}
		if (this.koq != null && sprite != null)
		{
			this.koq.sprite = sprite;
			Debug.Log(a.njy());
			return;
		}
		if (this.kor != null && sprite != null)
		{
			this.kor.sprite = sprite;
			Debug.Log(a.njz());
			return;
		}
		if (this.kos != null && texture2D != null)
		{
			this.kos.texture = texture2D;
			Debug.Log(a.nka());
			return;
		}
		Debug.LogWarning(a.nkb() + base.gameObject.name + a.nkc());
	}

	// Token: 0x06001E46 RID: 7750 RVA: 0x000F90FA File Offset: 0x000F72FA
	private IEnumerator gvk()
	{
		Debug.Log(a.niw() + this.imageId + a.nix());
		while (MainController.kfg == null)
		{
			yield return null;
		}
		while (MainController.kfg.i18N_Controller == null)
		{
			yield return null;
		}
		while (kr.giy() == null || kr.giy().Count == 0)
		{
			yield return new WaitForSeconds(0.1f);
		}
		Debug.Log(a.niy() + this.imageId + a.nix());
		MainController.kfg.i18N_Controller.i18n_images.Add(this);
		this.dhq();
		yield break;
	}

	// Token: 0x06001E47 RID: 7751 RVA: 0x000F90FA File Offset: 0x000F72FA
	private IEnumerator dxu()
	{
		Debug.Log(a.niw() + this.imageId + a.nix());
		while (MainController.kfg == null)
		{
			yield return null;
		}
		while (MainController.kfg.i18N_Controller == null)
		{
			yield return null;
		}
		while (kr.giy() == null || kr.giy().Count == 0)
		{
			yield return new WaitForSeconds(0.1f);
		}
		Debug.Log(a.niy() + this.imageId + a.nix());
		MainController.kfg.i18N_Controller.i18n_images.Add(this);
		this.dhq();
		yield break;
	}

	// Token: 0x06001E48 RID: 7752 RVA: 0x000F9109 File Offset: 0x000F7309
	private void bns()
	{
		this.koq = base.GetComponent<Image>();
		this.kor = base.GetComponent<SpriteRenderer>();
		this.kos = base.GetComponent<RawImage>();
	}

	// Token: 0x06001E49 RID: 7753 RVA: 0x000F9306 File Offset: 0x000F7506
	public void bto()
	{
		this.dhq();
	}

	// Token: 0x06001E4A RID: 7754 RVA: 0x000F9310 File Offset: 0x000F7510
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		Debug.Log(a.nkd() + this.imageId + a.nke() + base.gameObject.name);
		this.dho();
		if (!string.IsNullOrEmpty(this.imageId))
		{
			base.StartCoroutine(this.dhn());
		}
	}

	// Token: 0x06001E4B RID: 7755 RVA: 0x000F9109 File Offset: 0x000F7309
	private void kzx()
	{
		this.koq = base.GetComponent<Image>();
		this.kor = base.GetComponent<SpriteRenderer>();
		this.kos = base.GetComponent<RawImage>();
	}

	// Token: 0x06001E4C RID: 7756 RVA: 0x000F90FA File Offset: 0x000F72FA
	private IEnumerator cgx()
	{
		Debug.Log(a.niw() + this.imageId + a.nix());
		while (MainController.kfg == null)
		{
			yield return null;
		}
		while (MainController.kfg.i18N_Controller == null)
		{
			yield return null;
		}
		while (kr.giy() == null || kr.giy().Count == 0)
		{
			yield return new WaitForSeconds(0.1f);
		}
		Debug.Log(a.niy() + this.imageId + a.nix());
		MainController.kfg.i18N_Controller.i18n_images.Add(this);
		this.dhq();
		yield break;
	}

	// Token: 0x06001E4D RID: 7757 RVA: 0x000F9109 File Offset: 0x000F7309
	private void mzk()
	{
		this.koq = base.GetComponent<Image>();
		this.kor = base.GetComponent<SpriteRenderer>();
		this.kos = base.GetComponent<RawImage>();
	}

	// Token: 0x06001E4F RID: 7759 RVA: 0x000F9364 File Offset: 0x000F7564
	private void jck()
	{
		Debug.Log(a.nkf() + this.imageId + a.nkg() + base.gameObject.name);
		this.dho();
		if (!string.IsNullOrEmpty(this.imageId))
		{
			base.StartCoroutine(this.dhn());
		}
	}

	// Token: 0x06001E50 RID: 7760 RVA: 0x000F9306 File Offset: 0x000F7506
	public void dhp()
	{
		this.dhq();
	}

	// Token: 0x06001E51 RID: 7761 RVA: 0x000F9109 File Offset: 0x000F7309
	private void lxu()
	{
		this.koq = base.GetComponent<Image>();
		this.kor = base.GetComponent<SpriteRenderer>();
		this.kos = base.GetComponent<RawImage>();
	}

	// Token: 0x06001E52 RID: 7762 RVA: 0x000F93B8 File Offset: 0x000F75B8
	private void oev()
	{
		Debug.Log(a.nkh() + this.imageId + a.nki() + base.gameObject.name);
		this.dho();
		if (!string.IsNullOrEmpty(this.imageId))
		{
			base.StartCoroutine(this.dhn());
		}
	}

	// Token: 0x06001E53 RID: 7763 RVA: 0x000F940C File Offset: 0x000F760C
	public void dhq()
	{
		if (string.IsNullOrEmpty(this.imageId))
		{
			Debug.LogWarning(a.nkj() + base.gameObject.name + a.nkk());
			return;
		}
		Debug.Log(string.Format(a.nkl(), this.imageId, Application.isPlaying));
		if (this.koq == null && this.kor == null && this.kos == null)
		{
			this.dho();
		}
		string text = a.s();
		if (MainController.kfg != null && MainController.kfg.i18N_Controller != null)
		{
			text = MainController.kfg.i18N_Controller.dhf(this.imageId);
		}
		Debug.Log(a.nkm() + text + a.nix());
		if (string.IsNullOrEmpty(text))
		{
			Debug.LogWarning(a.nkn() + this.imageId + a.nko());
			return;
		}
		Sprite sprite = Resources.Load<Sprite>(text);
		Texture2D texture2D = Resources.Load<Texture2D>(text);
		if (sprite == null && texture2D == null)
		{
			Debug.LogError(a.nkp() + text);
			return;
		}
		if (this.koq != null && sprite != null)
		{
			this.koq.sprite = sprite;
			Debug.Log(a.nkq());
			return;
		}
		if (this.kor != null && sprite != null)
		{
			this.kor.sprite = sprite;
			Debug.Log(a.nkr());
			return;
		}
		if (this.kos != null && texture2D != null)
		{
			this.kos.texture = texture2D;
			Debug.Log(a.nks());
			return;
		}
		Debug.LogWarning(a.nkj() + base.gameObject.name + a.nkt());
	}

	// Token: 0x040008ED RID: 2285
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string imageId;

	// Token: 0x040008EE RID: 2286
	private Image koq;

	// Token: 0x040008EF RID: 2287
	private SpriteRenderer kor;

	// Token: 0x040008F0 RID: 2288
	private RawImage kos;
}
