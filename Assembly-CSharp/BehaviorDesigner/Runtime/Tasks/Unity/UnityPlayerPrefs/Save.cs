using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityPlayerPrefs
{
	// Token: 0x020003A0 RID: 928
	[TaskCategory("Unity/PlayerPrefs")]
	[TaskDescription("Saves the PlayerPrefs.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Save : Action
	{
		// Token: 0x06003FBB RID: 16315 RVA: 0x001AE5C0 File Offset: 0x001AC7C0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			PlayerPrefs.Save();
			return TaskStatus.Success;
		}

		// Token: 0x06003FBD RID: 16317 RVA: 0x001AE5C0 File Offset: 0x001AC7C0
		public virtual TaskStatus evh()
		{
			PlayerPrefs.Save();
			return TaskStatus.Success;
		}
	}
}
