using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000253 RID: 595
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class UIFollow : MonoBehaviour
{
	// Token: 0x06003235 RID: 12853 RVA: 0x0018941C File Offset: 0x0018761C
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		base.transform.position = ZZTool.dxm(base.transform, this.followGObj.transform, MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
	}

	// Token: 0x06003236 RID: 12854 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
	}

	// Token: 0x06003238 RID: 12856 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void bbm()
	{
	}

	// Token: 0x04000E97 RID: 3735
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject followGObj;
}
