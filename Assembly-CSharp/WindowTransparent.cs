using System;
using System.Runtime.InteropServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using <PrivateImplementationDetails>{C44006B3-5E18-4FDF-83B7-40FD29B03D55};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000260 RID: 608
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class WindowTransparent : MonoBehaviour
{
	// Token: 0x06003364 RID: 13156
	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
	[DllImport("user32.dll")]
	private static extern IntPtr GetActiveWindow();

	// Token: 0x06003366 RID: 13158
	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
	[DllImport("user32.dll")]
	public static extern int MessageBox(IntPtr hWnd, string text, string caption, uint type);

	// Token: 0x06003367 RID: 13159 RVA: 0x0018F234 File Offset: 0x0018D434
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		WindowTransparent.MessageBox(new IntPtr(0), a.xcf(), a.xcg(), 0U);
		this.llr = WindowTransparent.GetActiveWindow();
		WindowTransparent.MARGINS margins = new WindowTransparent.MARGINS
		{
			cxLeftWidth = -1
		};
		WindowTransparent.DwmExtendFrameIntoClientArea(this.llr, ref margins);
		WindowTransparent.SetWindowLong(this.llr, -20, 524288U);
		WindowTransparent.SetLayeredWindowAttributes(this.llr, 0U, 0, 1U);
		WindowTransparent.SetWindowPos(this.llr, WindowTransparent.llp, 0, 0, 0, 0, 0U);
		Application.runInBackground = true;
	}

	// Token: 0x06003368 RID: 13160
	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

	// Token: 0x06003369 RID: 13161
	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
	[DllImport("user32.dll")]
	private static extern int SetWindowLong(IntPtr hWnd, int nIndex, uint dwNewLong);

	// Token: 0x0600336A RID: 13162 RVA: 0x0018F2C4 File Offset: 0x0018D4C4
	private void fek()
	{
		WindowTransparent.MessageBox(new IntPtr(0), a.xch(), a.xci(), 0U);
		this.llr = WindowTransparent.GetActiveWindow();
		WindowTransparent.MARGINS margins = new WindowTransparent.MARGINS
		{
			cxLeftWidth = -1
		};
		WindowTransparent.DwmExtendFrameIntoClientArea(this.llr, ref margins);
		WindowTransparent.SetWindowLong(this.llr, 84, 4294967281U);
		WindowTransparent.SetLayeredWindowAttributes(this.llr, 0U, 0, 1U);
		WindowTransparent.SetWindowPos(this.llr, WindowTransparent.llp, 0, 0, 0, 0, 0U);
		Application.runInBackground = true;
	}

	// Token: 0x0600336B RID: 13163
	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
	[DllImport("user32.dll")]
	private static extern int SetLayeredWindowAttributes(IntPtr hWnd, uint crKey, byte bAlpha, uint dwFlags);

	// Token: 0x0600336C RID: 13164 RVA: 0x0018F34E File Offset: 0x0018D54E
	// Note: this type is marked as 'beforefieldinit'.
	static WindowTransparent()
	{
		b.b();
		WindowTransparent.llp = new IntPtr(-1);
	}

	// Token: 0x0600336D RID: 13165
	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
	[DllImport("Dwmapi.dll")]
	private static extern uint DwmExtendFrameIntoClientArea(IntPtr hWnd, ref WindowTransparent.MARGINS margins);

	// Token: 0x0600336E RID: 13166 RVA: 0x0018F364 File Offset: 0x0018D564
	private void but()
	{
		WindowTransparent.MessageBox(new IntPtr(0), a.xcj(), a.xck(), 0U);
		this.llr = WindowTransparent.GetActiveWindow();
		WindowTransparent.MARGINS margins = new WindowTransparent.MARGINS
		{
			cxLeftWidth = -1
		};
		WindowTransparent.DwmExtendFrameIntoClientArea(this.llr, ref margins);
		WindowTransparent.SetWindowLong(this.llr, -42, 78U);
		WindowTransparent.SetLayeredWindowAttributes(this.llr, 0U, 0, 1U);
		WindowTransparent.SetWindowPos(this.llr, WindowTransparent.llp, 0, 0, 0, 0, 0U);
		Application.runInBackground = true;
	}

	// Token: 0x04000EFA RID: 3834
	private const int llm = -20;

	// Token: 0x04000EFB RID: 3835
	private const uint lln = 524288U;

	// Token: 0x04000EFC RID: 3836
	private const uint llo = 32U;

	// Token: 0x04000EFD RID: 3837
	private static readonly IntPtr llp;

	// Token: 0x04000EFE RID: 3838
	private const uint llq = 1U;

	// Token: 0x04000EFF RID: 3839
	private IntPtr llr;

	// Token: 0x02000261 RID: 609
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private struct MARGINS
	{
		// Token: 0x04000F00 RID: 3840
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public int cxLeftWidth;

		// Token: 0x04000F01 RID: 3841
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public int cxRightWidth;

		// Token: 0x04000F02 RID: 3842
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public int cyTopHeight;

		// Token: 0x04000F03 RID: 3843
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public int cyBottomHeight;
	}
}
