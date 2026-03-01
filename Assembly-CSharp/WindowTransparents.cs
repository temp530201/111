using System;
using System.Runtime.InteropServices;
using <PrivateImplementationDetails>{C44006B3-5E18-4FDF-83B7-40FD29B03D55};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000265 RID: 613
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class WindowTransparents : MonoBehaviour
{
	// Token: 0x0600337A RID: 13178
	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

	// Token: 0x0600337B RID: 13179
	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
	[DllImport("user32.dll")]
	private static extern IntPtr GetActiveWindow();

	// Token: 0x0600337C RID: 13180 RVA: 0x0018F43C File Offset: 0x0018D63C
	// Note: this type is marked as 'beforefieldinit'.
	static WindowTransparents()
	{
		b.b();
		WindowTransparents.lly = new IntPtr(-1);
	}

	// Token: 0x0600337D RID: 13181
	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
	[DllImport("user32.dll")]
	private static extern int SetWindowLong(IntPtr hWnd, int nIndex, uint dwNewLong);

	// Token: 0x0600337F RID: 13183 RVA: 0x0018F450 File Offset: 0x0018D650
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		this.lma = WindowTransparents.GetActiveWindow();
		WindowTransparents.MARGINS margins = new WindowTransparents.MARGINS
		{
			cxLeftWidth = -1
		};
		WindowTransparents.DwmExtendFrameIntoClientArea(this.lma, ref margins);
		WindowTransparents.SetWindowLong(this.lma, -20, 524288U);
		WindowTransparents.SetLayeredWindowAttributes(this.lma, 0U, 0, 1U);
		WindowTransparents.SetWindowPos(this.lma, WindowTransparents.lly, 0, 0, 0, 0, 0U);
		Application.runInBackground = true;
	}

	// Token: 0x06003380 RID: 13184
	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
	[DllImport("user32.dll")]
	private static extern int SetLayeredWindowAttributes(IntPtr hWnd, uint crKey, byte bAlpha, uint dwFlags);

	// Token: 0x06003381 RID: 13185 RVA: 0x0018F4C8 File Offset: 0x0018D6C8
	private void mgv()
	{
		this.lma = WindowTransparents.GetActiveWindow();
		WindowTransparents.MARGINS margins = new WindowTransparents.MARGINS
		{
			cxLeftWidth = -1
		};
		WindowTransparents.DwmExtendFrameIntoClientArea(this.lma, ref margins);
		WindowTransparents.SetWindowLong(this.lma, 7, 92U);
		WindowTransparents.SetLayeredWindowAttributes(this.lma, 0U, 0, 1U);
		WindowTransparents.SetWindowPos(this.lma, WindowTransparents.lly, 0, 0, 0, 0, 0U);
		Application.runInBackground = true;
	}

	// Token: 0x06003382 RID: 13186
	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
	[DllImport("Dwmapi.dll")]
	private static extern uint DwmExtendFrameIntoClientArea(IntPtr hWnd, ref WindowTransparents.MARGINS margins);

	// Token: 0x04000F0C RID: 3852
	private const int llv = -20;

	// Token: 0x04000F0D RID: 3853
	private const uint llw = 524288U;

	// Token: 0x04000F0E RID: 3854
	private const uint llx = 32U;

	// Token: 0x04000F0F RID: 3855
	private static readonly IntPtr lly;

	// Token: 0x04000F10 RID: 3856
	private const uint llz = 1U;

	// Token: 0x04000F11 RID: 3857
	private IntPtr lma;

	// Token: 0x02000266 RID: 614
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private struct MARGINS
	{
		// Token: 0x04000F12 RID: 3858
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public int cxLeftWidth;

		// Token: 0x04000F13 RID: 3859
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public int cxRightWidth;

		// Token: 0x04000F14 RID: 3860
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public int cyTopHeight;

		// Token: 0x04000F15 RID: 3861
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public int cyBottomHeight;
	}
}
