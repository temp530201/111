using System;
using System.Runtime.InteropServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020001C0 RID: 448
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class TaskbarHeight : MonoBehaviour
{
	// Token: 0x06002430 RID: 9264
	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
	[DllImport("user32.dll")]
	private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

	// Token: 0x06002431 RID: 9265
	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
	[DllImport("user32.dll")]
	private static extern bool GetWindowRect(IntPtr hWnd, out TaskbarHeight.RECT lpRect);

	// Token: 0x06002432 RID: 9266 RVA: 0x00121994 File Offset: 0x0011FB94
	public int dwu()
	{
		IntPtr intPtr = TaskbarHeight.FindWindow(a.shd(), null);
		if (intPtr == IntPtr.Zero)
		{
			Debug.LogWarning(a.she());
			return 0;
		}
		TaskbarHeight.RECT rect;
		if (TaskbarHeight.GetWindowRect(intPtr, out rect))
		{
			int height = Screen.currentResolution.height;
			int width = Screen.currentResolution.width;
			int num = rect.bottom - rect.top;
			int num2 = rect.right - rect.left;
			if (num2 >= width)
			{
				return num;
			}
			if (num >= height)
			{
				return num2;
			}
		}
		return 0;
	}

	// Token: 0x06002433 RID: 9267 RVA: 0x00121A20 File Offset: 0x0011FC20
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		int num = this.dwu();
		Debug.Log(string.Format(a.shf(), num));
		if (num > 0)
		{
			float num2 = (float)Screen.currentResolution.height;
			float num3 = (float)num / num2 * 100f;
			Debug.Log(string.Format(a.shg(), num3));
		}
	}

	// Token: 0x06002435 RID: 9269 RVA: 0x00121A7C File Offset: 0x0011FC7C
	private void kze()
	{
		int num = this.dwu();
		Debug.Log(string.Format(a.shh(), num));
		if (num > 0)
		{
			float num2 = (float)Screen.currentResolution.height;
			float num3 = (float)num / num2 * -7144f;
			Debug.Log(string.Format(a.shi(), num3));
		}
	}

	// Token: 0x06002436 RID: 9270 RVA: 0x00121AD8 File Offset: 0x0011FCD8
	private void klf()
	{
		int num = this.dwu();
		Debug.Log(string.Format(a.shj(), num));
		if (num > 0)
		{
			float num2 = (float)Screen.currentResolution.height;
			float num3 = (float)num / num2 * -1959f;
			Debug.Log(string.Format(a.shk(), num3));
		}
	}

	// Token: 0x020001C1 RID: 449
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private struct RECT
	{
		// Token: 0x04000A0D RID: 2573
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public int left;

		// Token: 0x04000A0E RID: 2574
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public int top;

		// Token: 0x04000A0F RID: 2575
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public int right;

		// Token: 0x04000A10 RID: 2576
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public int bottom;
	}
}
