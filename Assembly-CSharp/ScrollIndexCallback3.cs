using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200000F RID: 15
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class ScrollIndexCallback3 : MonoBehaviour
{
	// Token: 0x0600005C RID: 92 RVA: 0x000059EC File Offset: 0x00003BEC
	private void kc(int idx)
	{
		string text = a.fv() + idx.ToString();
		if (this.text != null)
		{
			this.text.text = text;
		}
	}

	// Token: 0x0600005D RID: 93 RVA: 0x00005A28 File Offset: 0x00003C28
	private void iot(int idx)
	{
		string text = a.fw() + idx.ToString();
		if (this.text != null)
		{
			this.text.text = text;
		}
	}

	// Token: 0x0600005E RID: 94 RVA: 0x00005A64 File Offset: 0x00003C64
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	private void ScrollCellIndex(int idx)
	{
		string text = a.fp() + idx.ToString();
		if (this.text != null)
		{
			this.text.text = text;
		}
	}

	// Token: 0x06000060 RID: 96 RVA: 0x00005AA0 File Offset: 0x00003CA0
	private void lqe(int idx)
	{
		string text = a.fx() + idx.ToString();
		if (this.text != null)
		{
			this.text.text = text;
		}
	}

	// Token: 0x04000035 RID: 53
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Text text;
}
