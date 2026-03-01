using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000EC RID: 236
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class BGMove : MonoBehaviour
{
	// Token: 0x06001256 RID: 4694 RVA: 0x000A7B20 File Offset: 0x000A5D20
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		base.transform.position = new Vector3(this.ObjCamera.transform.position.x / 2f, base.transform.position.y, base.transform.position.z);
	}

	// Token: 0x04000550 RID: 1360
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject ObjCamera;
}
