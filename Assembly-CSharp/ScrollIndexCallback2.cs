using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using <PrivateImplementationDetails>{C44006B3-5E18-4FDF-83B7-40FD29B03D55};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200000E RID: 14
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class ScrollIndexCallback2 : MonoBehaviour
{
	// Token: 0x06000055 RID: 85 RVA: 0x000057F0 File Offset: 0x000039F0
	private void gmp(int idx)
	{
		string text = a.fr() + idx.ToString();
		if (this.text != null)
		{
			this.text.text = text;
		}
		this.element.preferredWidth = ScrollIndexCallback2.randomWidths[Mathf.Abs(idx) % 3];
		base.gameObject.name = text;
	}

	// Token: 0x06000056 RID: 86 RVA: 0x00005850 File Offset: 0x00003A50
	private void dvz(int idx)
	{
		string text = a.fs() + idx.ToString();
		if (this.text != null)
		{
			this.text.text = text;
		}
		this.element.preferredWidth = ScrollIndexCallback2.randomWidths[Mathf.Abs(idx) % 3];
		base.gameObject.name = text;
	}

	// Token: 0x06000057 RID: 87 RVA: 0x000058AE File Offset: 0x00003AAE
	// Note: this type is marked as 'beforefieldinit'.
	static ScrollIndexCallback2()
	{
		b.b();
		ScrollIndexCallback2.randomWidths = new float[] { 100f, 150f, 50f };
	}

	// Token: 0x06000058 RID: 88 RVA: 0x000058CC File Offset: 0x00003ACC
	private void jfp(int idx)
	{
		string text = a.ft() + idx.ToString();
		if (this.text != null)
		{
			this.text.text = text;
		}
		this.element.preferredWidth = ScrollIndexCallback2.randomWidths[Mathf.Abs(idx) % 3];
		base.gameObject.name = text;
	}

	// Token: 0x06000059 RID: 89 RVA: 0x0000592C File Offset: 0x00003B2C
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	private void ScrollCellIndex(int idx)
	{
		string text = a.fp() + idx.ToString();
		if (this.text != null)
		{
			this.text.text = text;
		}
		this.element.preferredWidth = ScrollIndexCallback2.randomWidths[Mathf.Abs(idx) % 3];
		base.gameObject.name = text;
	}

	// Token: 0x0600005B RID: 91 RVA: 0x0000598C File Offset: 0x00003B8C
	private void ir(int idx)
	{
		string text = a.fu() + idx.ToString();
		if (this.text != null)
		{
			this.text.text = text;
		}
		this.element.preferredWidth = ScrollIndexCallback2.randomWidths[Mathf.Abs(idx) % 3];
		base.gameObject.name = text;
	}

	// Token: 0x04000032 RID: 50
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Text text;

	// Token: 0x04000033 RID: 51
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public LayoutElement element;

	// Token: 0x04000034 RID: 52
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public static float[] randomWidths;
}
