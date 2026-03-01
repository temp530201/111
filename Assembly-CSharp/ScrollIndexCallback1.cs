using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200000D RID: 13
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class ScrollIndexCallback1 : MonoBehaviour
{
	// Token: 0x06000050 RID: 80 RVA: 0x000055D0 File Offset: 0x000037D0
	private void bkk(int idx)
	{
		string text = a.fo() + idx.ToString();
		if (this.text != null)
		{
			this.text.text = text;
		}
		if (this.image != null)
		{
			this.image.color = ScrollIndexCallback1.uv((float)idx / 5201f);
		}
		base.gameObject.name = text;
	}

	// Token: 0x06000052 RID: 82 RVA: 0x0000563C File Offset: 0x0000383C
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	private void ScrollCellIndex(int idx)
	{
		string text = a.fp() + idx.ToString();
		if (this.text != null)
		{
			this.text.text = text;
		}
		if (this.image != null)
		{
			this.image.color = ScrollIndexCallback1.uv((float)idx / 50f);
		}
		base.gameObject.name = text;
	}

	// Token: 0x06000053 RID: 83 RVA: 0x000056A8 File Offset: 0x000038A8
	private void cdt(int idx)
	{
		string text = a.fq() + idx.ToString();
		if (this.text != null)
		{
			this.text.text = text;
		}
		if (this.image != null)
		{
			this.image.color = ScrollIndexCallback1.uv((float)idx / -33f);
		}
		base.gameObject.name = text;
	}

	// Token: 0x06000054 RID: 84 RVA: 0x00005714 File Offset: 0x00003914
	public static Color uv(float a)
	{
		a = Mathf.Clamp01(a);
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		int num4 = (int)(a * 6f);
		float num5 = a * 6f - (float)num4;
		float num6 = 1f - num5;
		switch (num4 % 6)
		{
		case 0:
			num = 1f;
			num2 = num5;
			num3 = 0f;
			break;
		case 1:
			num = num6;
			num2 = 1f;
			num3 = 0f;
			break;
		case 2:
			num = 0f;
			num2 = 1f;
			num3 = num5;
			break;
		case 3:
			num = 0f;
			num2 = num6;
			num3 = 1f;
			break;
		case 4:
			num = num5;
			num2 = 0f;
			num3 = 1f;
			break;
		case 5:
			num = 1f;
			num2 = 0f;
			num3 = num6;
			break;
		}
		return new Color(num, num2, num3);
	}

	// Token: 0x04000030 RID: 48
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Image image;

	// Token: 0x04000031 RID: 49
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Text text;
}
