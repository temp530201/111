using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityPlayerPrefs
{
	// Token: 0x020003A3 RID: 931
	[TaskCategory("Unity/PlayerPrefs")]
	[TaskDescription("Sets the value with the specified key from the PlayerPrefs.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetString : Action
	{
		// Token: 0x06003FCC RID: 16332 RVA: 0x001AE700 File Offset: 0x001AC900
		public virtual void ojk()
		{
			this.key = a.xyv();
			this.value = a.xyw();
		}

		// Token: 0x06003FCE RID: 16334 RVA: 0x001AE722 File Offset: 0x001AC922
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.key = a.s();
			this.value = a.s();
		}

		// Token: 0x06003FCF RID: 16335 RVA: 0x001AE744 File Offset: 0x001AC944
		public virtual TaskStatus xx()
		{
			PlayerPrefs.SetString(this.key.Value, this.value.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003FD0 RID: 16336 RVA: 0x001AE744 File Offset: 0x001AC944
		public virtual TaskStatus eeh()
		{
			PlayerPrefs.SetString(this.key.Value, this.value.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003FD1 RID: 16337 RVA: 0x001AE744 File Offset: 0x001AC944
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			PlayerPrefs.SetString(this.key.Value, this.value.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003FD2 RID: 16338 RVA: 0x001AE762 File Offset: 0x001AC962
		public virtual void mcc()
		{
			this.key = a.xyx();
			this.value = a.xyy();
		}

		// Token: 0x040012FB RID: 4859
		[Tooltip("The key to store")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString key;

		// Token: 0x040012FC RID: 4860
		[Tooltip("The value to set")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString value;
	}
}
