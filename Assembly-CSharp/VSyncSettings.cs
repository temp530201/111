using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000138 RID: 312
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class VSyncSettings : MonoBehaviour
{
	// Token: 0x06001828 RID: 6184 RVA: 0x000CC525 File Offset: 0x000CA725
	private void mol()
	{
		QualitySettings.vSyncCount = 0;
		Application.targetFrameRate = 48;
	}

	// Token: 0x06001829 RID: 6185 RVA: 0x000CC534 File Offset: 0x000CA734
	private void cnw()
	{
		QualitySettings.vSyncCount = 0;
		Application.targetFrameRate = -54;
	}

	// Token: 0x0600182A RID: 6186 RVA: 0x000CC543 File Offset: 0x000CA743
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		QualitySettings.vSyncCount = 0;
		Application.targetFrameRate = 60;
	}

	// Token: 0x0600182B RID: 6187 RVA: 0x000CC552 File Offset: 0x000CA752
	private void bns()
	{
		QualitySettings.vSyncCount = 0;
		Application.targetFrameRate = -7;
	}

	// Token: 0x0600182C RID: 6188 RVA: 0x000CC561 File Offset: 0x000CA761
	private void bdf()
	{
		QualitySettings.vSyncCount = 0;
		Application.targetFrameRate = -36;
	}
}
