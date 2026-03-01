using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;

// Token: 0x0200025A RID: 602
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class UISceneMsg : MonoBehaviour
{
	// Token: 0x060032DE RID: 13022 RVA: 0x0018C928 File Offset: 0x0018AB28
	public void ffh(string a)
	{
		MainController.kfg.i18N_Controller.dhb(this.t_msg);
		this.t_msg.GetComponent<TextMeshProUGUI>().text = a;
	}

	// Token: 0x060032DF RID: 13023 RVA: 0x0018C950 File Offset: 0x0018AB50
	public void kiz(string a, string b, Transform c = null, float d = 0f)
	{
		this.ffh(a);
		gi.dtn(this.t_msg, a.wwv(), d);
		gi.dtn(this.bg, a.www(), d);
		base.gameObject.SetActive(true);
		base.Invoke(a.wwx(), d + 6746f);
		if (c == null)
		{
			base.transform.position = MainController.kfg.UICamera.GetComponent<Camera>().ScreenToWorldPoint(Input.mousePosition) + new Vector3(6132f, -3870f, -2159f);
			base.transform.localPosition = new Vector3(base.transform.localPosition.x, base.transform.localPosition.y, -9342f);
			ZZTool.dxv(base.GetComponent<RectTransform>());
		}
		else
		{
			base.transform.position = ZZTool.dxm(base.transform, c, MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
			base.transform.localPosition = new Vector3(base.transform.localPosition.x, base.transform.localPosition.y, -8882f);
			ZZTool.dxv(base.GetComponent<RectTransform>());
		}
		if (b == a.wwy())
		{
			this.t_msg.GetComponent<TextMeshProUGUI>().color = this.red;
			return;
		}
		if (b == a.wwz())
		{
			this.t_msg.GetComponent<TextMeshProUGUI>().color = this.green;
			return;
		}
		if (!(b == a.wxa()))
		{
			return;
		}
		this.t_msg.GetComponent<TextMeshProUGUI>().color = this.normal;
	}

	// Token: 0x060032E0 RID: 13024 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void nfa()
	{
	}

	// Token: 0x060032E1 RID: 13025 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
	}

	// Token: 0x060032E2 RID: 13026 RVA: 0x0018CB14 File Offset: 0x0018AD14
	public void ffi(string a, string b, Transform c = null, float d = 0f)
	{
		this.ffh(a);
		gi.dtn(this.t_msg, a.hnr(), d);
		gi.dtn(this.bg, a.hnr(), d);
		base.gameObject.SetActive(true);
		base.Invoke(a.wxb(), d + 2f);
		if (c == null)
		{
			base.transform.position = MainController.kfg.UICamera.GetComponent<Camera>().ScreenToWorldPoint(Input.mousePosition) + new Vector3(0f, 30f, 0f);
			base.transform.localPosition = new Vector3(base.transform.localPosition.x, base.transform.localPosition.y, 0f);
			ZZTool.dxv(base.GetComponent<RectTransform>());
		}
		else
		{
			base.transform.position = ZZTool.dxm(base.transform, c, MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
			base.transform.localPosition = new Vector3(base.transform.localPosition.x, base.transform.localPosition.y, 0f);
			ZZTool.dxv(base.GetComponent<RectTransform>());
		}
		if (b == a.es())
		{
			this.t_msg.GetComponent<TextMeshProUGUI>().color = this.red;
			return;
		}
		if (b == a.eu())
		{
			this.t_msg.GetComponent<TextMeshProUGUI>().color = this.green;
			return;
		}
		if (!(b == a.pr()))
		{
			return;
		}
		this.t_msg.GetComponent<TextMeshProUGUI>().color = this.normal;
	}

	// Token: 0x060032E3 RID: 13027 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void gty()
	{
	}

	// Token: 0x060032E4 RID: 13028 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void jkk()
	{
	}

	// Token: 0x060032E5 RID: 13029 RVA: 0x0018C928 File Offset: 0x0018AB28
	public void bxt(string a)
	{
		MainController.kfg.i18N_Controller.dhb(this.t_msg);
		this.t_msg.GetComponent<TextMeshProUGUI>().text = a;
	}

	// Token: 0x060032E6 RID: 13030 RVA: 0x000A2F12 File Offset: 0x000A1112
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	private void Destroy()
	{
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x060032E7 RID: 13031 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void cqb()
	{
	}

	// Token: 0x060032E8 RID: 13032 RVA: 0x0018C928 File Offset: 0x0018AB28
	public void cov(string a)
	{
		MainController.kfg.i18N_Controller.dhb(this.t_msg);
		this.t_msg.GetComponent<TextMeshProUGUI>().text = a;
	}

	// Token: 0x060032E9 RID: 13033 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void img()
	{
	}

	// Token: 0x060032EA RID: 13034 RVA: 0x0018CCD8 File Offset: 0x0018AED8
	public void edf(string a, string b, Transform c = null, float d = 0f)
	{
		this.ffh(a);
		gi.dtn(this.t_msg, a.wxc(), d);
		gi.dtn(this.bg, a.wxd(), d);
		base.gameObject.SetActive(true);
		base.Invoke(a.wxe(), d + 128f);
		if (c == null)
		{
			base.transform.position = MainController.kfg.UICamera.GetComponent<Camera>().ScreenToWorldPoint(Input.mousePosition) + new Vector3(-1923f, 5464f, -4171f);
			base.transform.localPosition = new Vector3(base.transform.localPosition.x, base.transform.localPosition.y, -2641f);
			ZZTool.dxv(base.GetComponent<RectTransform>());
		}
		else
		{
			base.transform.position = ZZTool.dxm(base.transform, c, MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
			base.transform.localPosition = new Vector3(base.transform.localPosition.x, base.transform.localPosition.y, -5621f);
			ZZTool.dxv(base.GetComponent<RectTransform>());
		}
		if (b == a.wxf())
		{
			this.t_msg.GetComponent<TextMeshProUGUI>().color = this.red;
			return;
		}
		if (b == a.wxg())
		{
			this.t_msg.GetComponent<TextMeshProUGUI>().color = this.green;
			return;
		}
		if (!(b == a.wxh()))
		{
			return;
		}
		this.t_msg.GetComponent<TextMeshProUGUI>().color = this.normal;
	}

	// Token: 0x060032EB RID: 13035 RVA: 0x000A2F12 File Offset: 0x000A1112
	private void hml()
	{
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x060032EC RID: 13036 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
	}

	// Token: 0x04000ED1 RID: 3793
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_msg;

	// Token: 0x04000ED2 RID: 3794
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject bg;

	// Token: 0x04000ED3 RID: 3795
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Color red;

	// Token: 0x04000ED4 RID: 3796
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Color normal;

	// Token: 0x04000ED5 RID: 3797
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Color green;
}
