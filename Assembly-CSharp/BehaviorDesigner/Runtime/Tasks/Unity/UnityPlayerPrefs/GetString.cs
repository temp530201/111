using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityPlayerPrefs
{
	// Token: 0x0200039E RID: 926
	[TaskCategory("Unity/PlayerPrefs")]
	[TaskDescription("Stores the value with the specified key from the PlayerPrefs.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetString : Action
	{
		// Token: 0x06003FAC RID: 16300 RVA: 0x001AE4D4 File Offset: 0x001AC6D4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = PlayerPrefs.GetString(this.key.Value, this.defaultValue.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003FAD RID: 16301 RVA: 0x001AE4D4 File Offset: 0x001AC6D4
		public virtual TaskStatus ofa()
		{
			this.storeResult.Value = PlayerPrefs.GetString(this.key.Value, this.defaultValue.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003FAE RID: 16302 RVA: 0x001AE4D4 File Offset: 0x001AC6D4
		public virtual TaskStatus cyo()
		{
			this.storeResult.Value = PlayerPrefs.GetString(this.key.Value, this.defaultValue.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003FAF RID: 16303 RVA: 0x001AE4FD File Offset: 0x001AC6FD
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.key = a.s();
			this.defaultValue = a.s();
			this.storeResult = a.s();
		}

		// Token: 0x06003FB0 RID: 16304 RVA: 0x001AE52F File Offset: 0x001AC72F
		public virtual void hid()
		{
			this.key = a.xyj();
			this.defaultValue = a.xyk();
			this.storeResult = a.xyl();
		}

		// Token: 0x06003FB2 RID: 16306 RVA: 0x001AE4D4 File Offset: 0x001AC6D4
		public virtual TaskStatus neb()
		{
			this.storeResult.Value = PlayerPrefs.GetString(this.key.Value, this.defaultValue.Value);
			return TaskStatus.Success;
		}

		// Token: 0x040012F3 RID: 4851
		[Tooltip("The key to store")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString key;

		// Token: 0x040012F4 RID: 4852
		[Tooltip("The default value")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString defaultValue;

		// Token: 0x040012F5 RID: 4853
		[Tooltip("The value retrieved from the PlayerPrefs")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString storeResult;
	}
}
