using System;
using System.Runtime.InteropServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000262 RID: 610
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class TransparentWindow : MonoBehaviour
{
	// Token: 0x0600336F RID: 13167
	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
	[DllImport("user32.dll")]
	private static extern int SetWindowLong(IntPtr hWnd, int nIndex, uint dwNewLong);

	// Token: 0x06003370 RID: 13168 RVA: 0x0018F3EE File Offset: 0x0018D5EE
	private void jy(RenderTexture from, RenderTexture to)
	{
		Graphics.Blit(from, to, this.m_Material);
	}

	// Token: 0x06003372 RID: 13170 RVA: 0x0018F400 File Offset: 0x0018D600
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		TransparentWindow.MARGINS margins = new TransparentWindow.MARGINS
		{
			cxLeftWidth = -1
		};
		IntPtr activeWindow = TransparentWindow.GetActiveWindow();
		TransparentWindow.SetWindowLong(activeWindow, -16, 2415919104U);
		TransparentWindow.DwmExtendFrameIntoClientArea(activeWindow, ref margins);
	}

	// Token: 0x06003373 RID: 13171
	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
	[DllImport("user32.dll")]
	private static extern IntPtr GetActiveWindow();

	// Token: 0x06003374 RID: 13172
	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
	[DllImport("Dwmapi.dll")]
	private static extern uint DwmExtendFrameIntoClientArea(IntPtr hWnd, ref TransparentWindow.MARGINS margins);

	// Token: 0x06003375 RID: 13173 RVA: 0x0018F3EE File Offset: 0x0018D5EE
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnRenderImage(RenderTexture from, RenderTexture to)
	{
		Graphics.Blit(from, to, this.m_Material);
	}

	// Token: 0x04000F04 RID: 3844
	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	private Material m_Material;

	// Token: 0x04000F05 RID: 3845
	private const int lls = -16;

	// Token: 0x04000F06 RID: 3846
	private const uint llt = 2147483648U;

	// Token: 0x04000F07 RID: 3847
	private const uint llu = 268435456U;

	// Token: 0x02000263 RID: 611
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private struct MARGINS
	{
		// Token: 0x04000F08 RID: 3848
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public int cxLeftWidth;

		// Token: 0x04000F09 RID: 3849
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public int cxRightWidth;

		// Token: 0x04000F0A RID: 3850
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public int cyTopHeight;

		// Token: 0x04000F0B RID: 3851
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public int cyBottomHeight;
	}
}
