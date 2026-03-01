using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000254 RID: 596
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class UIGlobalMsg : MonoBehaviour
{
	// Token: 0x06003239 RID: 12857 RVA: 0x00189468 File Offset: 0x00187668
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		this.lkk += Time.deltaTime;
		if (this.lkk > this.limitTime)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x0600323A RID: 12858 RVA: 0x00189498 File Offset: 0x00187698
	public void fdm(string a, string b)
	{
		if (!(a == a.wsq()))
		{
			if (a == a.wsr())
			{
				this.img_type.GetComponent<Image>().sprite = Resources.Load<Sprite>(a.wss());
			}
		}
		else
		{
			this.img_type.GetComponent<Image>().sprite = Resources.Load<Sprite>(a.wss());
		}
		MainController.kfg.i18N_Controller.dhb(this.t_msg);
		this.t_msg.GetComponent<TextMeshProUGUI>().text = b;
	}

	// Token: 0x0600323B RID: 12859 RVA: 0x00189468 File Offset: 0x00187668
	private void mey()
	{
		this.lkk += Time.deltaTime;
		if (this.lkk > this.limitTime)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x04000E98 RID: 3736
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject img_type;

	// Token: 0x04000E99 RID: 3737
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_msg;

	// Token: 0x04000E9A RID: 3738
	private float lkk;

	// Token: 0x04000E9B RID: 3739
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float limitTime = 3f;
}
