using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityInput
{
	// Token: 0x02000407 RID: 1031
	[TaskCategory("Unity/Input")]
	[TaskDescription("Stores the state of the specified button.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetButton : Action
	{
		// Token: 0x06004322 RID: 17186 RVA: 0x001B7900 File Offset: 0x001B5B00
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Input.GetButton(this.buttonName.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06004323 RID: 17187 RVA: 0x001B791E File Offset: 0x001B5B1E
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.buttonName = a.ydy();
			this.storeResult = false;
		}

		// Token: 0x06004324 RID: 17188 RVA: 0x001B7900 File Offset: 0x001B5B00
		public virtual TaskStatus djd()
		{
			this.storeResult.Value = Input.GetButton(this.buttonName.Value);
			return TaskStatus.Success;
		}

		// Token: 0x0400147D RID: 5245
		[Tooltip("The name of the button")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString buttonName;

		// Token: 0x0400147E RID: 5246
		[RequiredField]
		[Tooltip("The stored result")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool storeResult;
	}
}
