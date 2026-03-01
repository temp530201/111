using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityInput
{
	// Token: 0x02000409 RID: 1033
	[TaskCategory("Unity/Input")]
	[TaskDescription("Stores the state of the specified mouse button.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetMouseButton : Action
	{
		// Token: 0x06004331 RID: 17201 RVA: 0x001B796A File Offset: 0x001B5B6A
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.buttonIndex = 0;
			this.storeResult = false;
		}

		// Token: 0x06004332 RID: 17202 RVA: 0x001B7984 File Offset: 0x001B5B84
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Input.GetMouseButton(this.buttonIndex.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06004333 RID: 17203 RVA: 0x001B7984 File Offset: 0x001B5B84
		public virtual TaskStatus caw()
		{
			this.storeResult.Value = Input.GetMouseButton(this.buttonIndex.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06004334 RID: 17204 RVA: 0x001B7984 File Offset: 0x001B5B84
		public virtual TaskStatus kdr()
		{
			this.storeResult.Value = Input.GetMouseButton(this.buttonIndex.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06004335 RID: 17205 RVA: 0x001B7984 File Offset: 0x001B5B84
		public virtual TaskStatus jsc()
		{
			this.storeResult.Value = Input.GetMouseButton(this.buttonIndex.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06004336 RID: 17206 RVA: 0x001B7984 File Offset: 0x001B5B84
		public virtual TaskStatus egb()
		{
			this.storeResult.Value = Input.GetMouseButton(this.buttonIndex.Value);
			return TaskStatus.Success;
		}

		// Token: 0x04001481 RID: 5249
		[Tooltip("The index of the button")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt buttonIndex;

		// Token: 0x04001482 RID: 5250
		[RequiredField]
		[Tooltip("The stored result")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool storeResult;
	}
}
