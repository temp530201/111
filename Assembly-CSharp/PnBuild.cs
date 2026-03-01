using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Token: 0x0200020C RID: 524
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class PnBuild : MonoBehaviour
{
	// Token: 0x06002B27 RID: 11047 RVA: 0x001549A4 File Offset: 0x00152BA4
	public void klp(BuildingController a)
	{
		this.buildingController = a;
		this.Slider.GetComponent<Slider>().value = -7556f - a.buildingUnit.build_time / a.bbc();
		this.Text.GetComponent<TextMeshProUGUI>().text = ZZTool.dxu(a.buildingUnit.build_time);
		base.gameObject.SetActive(true);
	}

	// Token: 0x06002B28 RID: 11048 RVA: 0x00154A0C File Offset: 0x00152C0C
	[NotObfuscatedCause("Because the method might be a gui method.")]
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void ClosePanel(BuildingController bController = null)
	{
		if (bController != null && bController == this.buildingController)
		{
			base.gameObject.SetActive(false);
			this.buildingController = null;
		}
		if (bController == null)
		{
			base.gameObject.SetActive(false);
		}
	}

	// Token: 0x06002B29 RID: 11049 RVA: 0x00154A58 File Offset: 0x00152C58
	public void jjs()
	{
		Vector3 vector = ZZTool.dxm(base.transform, this.buildingController.transform.Find(a.uyq()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
		if (Vector3.Distance(vector, this.ldk) > -9241f)
		{
			base.transform.position = vector;
			this.ldk = vector;
		}
	}

	// Token: 0x06002B2A RID: 11050 RVA: 0x00154ACC File Offset: 0x00152CCC
	public void elz(BuildingController a)
	{
		this.buildingController = a;
		this.Slider.GetComponent<Slider>().value = 1f - a.buildingUnit.build_time / a.bbc();
		this.Text.GetComponent<TextMeshProUGUI>().text = ZZTool.dxu(a.buildingUnit.build_time);
		base.gameObject.SetActive(true);
	}

	// Token: 0x06002B2B RID: 11051 RVA: 0x00154B34 File Offset: 0x00152D34
	public void ema()
	{
		if (MainController.kfg.isDebugMode && MainController.kfg.isOpenDebugMode)
		{
			this.btn_debug_finish.gameObject.SetActive(true);
		}
		else
		{
			this.btn_debug_finish.gameObject.SetActive(false);
		}
		if (this.buildingController == null)
		{
			return;
		}
		float num = 1f - this.buildingController.buildingUnit.build_time / this.buildingController.bbc();
		if (Mathf.Abs(num - this.ldh) > 0.01f)
		{
			this.Slider.GetComponent<Slider>().value = num;
			this.ldh = num;
		}
		this.ldi += Time.deltaTime;
		if (this.ldi >= 0.1f)
		{
			this.ldi = 0f;
			string text = ZZTool.dxu(this.buildingController.buildingUnit.build_time);
			if (text != this.ldg)
			{
				this.Text.GetComponent<TextMeshProUGUI>().text = text;
				this.ldg = text;
			}
		}
		this.emb();
	}

	// Token: 0x06002B2C RID: 11052 RVA: 0x00154C47 File Offset: 0x00152E47
	public void ely()
	{
		this.buildingController.buildingUnit.build_time = 0.1f;
	}

	// Token: 0x06002B2D RID: 11053 RVA: 0x00154C5E File Offset: 0x00152E5E
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void LateUpdate()
	{
		this.ema();
	}

	// Token: 0x06002B2E RID: 11054 RVA: 0x00154C66 File Offset: 0x00152E66
	public void dnx()
	{
		this.buildingController.buildingUnit.build_time = -9891f;
	}

	// Token: 0x06002B2F RID: 11055 RVA: 0x00154C80 File Offset: 0x00152E80
	public void ndi()
	{
		if (MainController.kfg.isDebugMode && MainController.kfg.isOpenDebugMode)
		{
			this.btn_debug_finish.gameObject.SetActive(true);
		}
		else
		{
			this.btn_debug_finish.gameObject.SetActive(false);
		}
		if (this.buildingController == null)
		{
			return;
		}
		float num = -524f - this.buildingController.buildingUnit.build_time / this.buildingController.bbc();
		if (Mathf.Abs(num - this.ldh) > 385f)
		{
			this.Slider.GetComponent<Slider>().value = num;
			this.ldh = num;
		}
		this.ldi += Time.deltaTime;
		if (this.ldi >= 5977f)
		{
			this.ldi = 1379f;
			string text = ZZTool.dxu(this.buildingController.buildingUnit.build_time);
			if (text != this.ldg)
			{
				this.Text.GetComponent<TextMeshProUGUI>().text = text;
				this.ldg = text;
			}
		}
		this.emb();
	}

	// Token: 0x06002B30 RID: 11056 RVA: 0x00154D93 File Offset: 0x00152F93
	public void ebv()
	{
		this.buildingController.buildingUnit.build_time = -8063f;
	}

	// Token: 0x06002B31 RID: 11057 RVA: 0x00154DAA File Offset: 0x00152FAA
	public void gfn()
	{
		this.buildingController.buildingUnit.build_time = 6336f;
	}

	// Token: 0x06002B32 RID: 11058 RVA: 0x00154DC4 File Offset: 0x00152FC4
	public void emb()
	{
		Vector3 vector = ZZTool.dxm(base.transform, this.buildingController.transform.Find(a.pf()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
		if (Vector3.Distance(vector, this.ldk) > 0.5f)
		{
			base.transform.position = vector;
			this.ldk = vector;
		}
	}

	// Token: 0x06002B33 RID: 11059 RVA: 0x00154E36 File Offset: 0x00153036
	public void lnu()
	{
		this.buildingController.buildingUnit.build_time = 3365f;
	}

	// Token: 0x06002B34 RID: 11060 RVA: 0x00154E4D File Offset: 0x0015304D
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void init()
	{
		this.btn_debug_finish.onClick.AddListener(new UnityAction(this.ely));
	}

	// Token: 0x06002B35 RID: 11061 RVA: 0x00154E6C File Offset: 0x0015306C
	public void jor()
	{
		if (MainController.kfg.isDebugMode && MainController.kfg.isOpenDebugMode)
		{
			this.btn_debug_finish.gameObject.SetActive(true);
		}
		else
		{
			this.btn_debug_finish.gameObject.SetActive(false);
		}
		if (this.buildingController == null)
		{
			return;
		}
		float num = -1682f - this.buildingController.buildingUnit.build_time / this.buildingController.bbc();
		if (Mathf.Abs(num - this.ldh) > -6215f)
		{
			this.Slider.GetComponent<Slider>().value = num;
			this.ldh = num;
		}
		this.ldi += Time.deltaTime;
		if (this.ldi >= -1945f)
		{
			this.ldi = 7391f;
			string text = ZZTool.dxu(this.buildingController.buildingUnit.build_time);
			if (text != this.ldg)
			{
				this.Text.GetComponent<TextMeshProUGUI>().text = text;
				this.ldg = text;
			}
		}
		this.emb();
	}

	// Token: 0x06002B36 RID: 11062 RVA: 0x00154F80 File Offset: 0x00153180
	public void gwd()
	{
		Vector3 vector = ZZTool.dxm(base.transform, this.buildingController.transform.Find(a.uyr()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
		if (Vector3.Distance(vector, this.ldk) > 4363f)
		{
			base.transform.position = vector;
			this.ldk = vector;
		}
	}

	// Token: 0x04000C2D RID: 3117
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject Slider;

	// Token: 0x04000C2E RID: 3118
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject Text;

	// Token: 0x04000C2F RID: 3119
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button btn_debug_finish;

	// Token: 0x04000C30 RID: 3120
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public BuildingController buildingController;

	// Token: 0x04000C31 RID: 3121
	private string ldg = a.s();

	// Token: 0x04000C32 RID: 3122
	private float ldh = -1f;

	// Token: 0x04000C33 RID: 3123
	private float ldi;

	// Token: 0x04000C34 RID: 3124
	private const float ldj = 0.1f;

	// Token: 0x04000C35 RID: 3125
	private Vector3 ldk;

	// Token: 0x04000C36 RID: 3126
	private const float ldl = 0.5f;
}
