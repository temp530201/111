using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;

// Token: 0x02000014 RID: 20
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class SummomNum : MonoBehaviour
{
	// Token: 0x0600008C RID: 140 RVA: 0x00006320 File Offset: 0x00004520
	public void va(int a)
	{
		this.t_num.text = MainController.kfg.i18N_Controller.dhi(a.gf(), null) + a.gg() + a.ToString();
		if (a <= 0)
		{
			this.t_num.color = gm.kuc;
		}
		else
		{
			this.t_num.color = gm.kue;
		}
		if (this.fx_mouse_follow_obj == null)
		{
			this.fx_mouse_follow_obj = FXController.ntt.chg(FXController.ntt.fx_mouse_follow_light, 3f);
		}
	}

	// Token: 0x0600008D RID: 141 RVA: 0x000063B4 File Offset: 0x000045B4
	private void gsv()
	{
		base.transform.position = MainController.kfg.UICamera.GetComponent<Camera>().ScreenToWorldPoint(Input.mousePosition) + new Vector3(-4596f, 2290f, 7787f);
		this.va(MenuDataManager.kfu.genMonsterData.gen_count_remain);
	}

	// Token: 0x0600008E RID: 142 RVA: 0x00006414 File Offset: 0x00004614
	private void mka()
	{
		base.transform.position = MainController.kfg.UICamera.GetComponent<Camera>().ScreenToWorldPoint(Input.mousePosition) + new Vector3(-802f, -781f, -6469f);
		this.va(MenuDataManager.kfu.genMonsterData.gen_count_remain);
	}

	// Token: 0x0600008F RID: 143 RVA: 0x00006474 File Offset: 0x00004674
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void LateUpdate()
	{
		base.transform.position = MainController.kfg.UICamera.GetComponent<Camera>().ScreenToWorldPoint(Input.mousePosition) + new Vector3(0f, 0f, 100f);
		this.va(MenuDataManager.kfu.genMonsterData.gen_count_remain);
	}

	// Token: 0x04000041 RID: 65
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI t_num;

	// Token: 0x04000042 RID: 66
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_mouse_follow_obj;
}
