using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityPlayerPrefs
{
	// Token: 0x020003A1 RID: 929
	[TaskCategory("Unity/PlayerPrefs")]
	[TaskDescription("Sets the value with the specified key from the PlayerPrefs.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetFloat : Action
	{
		// Token: 0x06003FBE RID: 16318 RVA: 0x001AE5C8 File Offset: 0x001AC7C8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.key = a.s();
			this.value = 0f;
		}

		// Token: 0x06003FBF RID: 16319 RVA: 0x001AE5EA File Offset: 0x001AC7EA
		public virtual void dbp()
		{
			this.key = a.xyp();
			this.value = 9632f;
		}

		// Token: 0x06003FC0 RID: 16320 RVA: 0x001AE60C File Offset: 0x001AC80C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			PlayerPrefs.SetFloat(this.key.Value, this.value.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003FC1 RID: 16321 RVA: 0x001AE62A File Offset: 0x001AC82A
		public virtual void cur()
		{
			this.key = a.xyq();
			this.value = -5435f;
		}

		// Token: 0x040012F7 RID: 4855
		[Tooltip("The key to store")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString key;

		// Token: 0x040012F8 RID: 4856
		[Tooltip("The value to set")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat value;
	}
}
