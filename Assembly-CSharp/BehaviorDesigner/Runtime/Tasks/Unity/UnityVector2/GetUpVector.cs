using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector2
{
	// Token: 0x020002EA RID: 746
	[TaskCategory("Unity/Vector2")]
	[TaskDescription("Stores the up vector value.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetUpVector : Action
	{
		// Token: 0x0600397A RID: 14714 RVA: 0x001A0EAC File Offset: 0x0019F0AC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.storeResult = Vector2.zero;
		}

		// Token: 0x0600397B RID: 14715 RVA: 0x001A0EBE File Offset: 0x0019F0BE
		public virtual TaskStatus tn()
		{
			this.storeResult.Value = Vector2.up;
			return TaskStatus.Success;
		}

		// Token: 0x0600397D RID: 14717 RVA: 0x001A0EBE File Offset: 0x0019F0BE
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Vector2.up;
			return TaskStatus.Success;
		}

		// Token: 0x0600397E RID: 14718 RVA: 0x001A0EBE File Offset: 0x0019F0BE
		public virtual TaskStatus jvc()
		{
			this.storeResult.Value = Vector2.up;
			return TaskStatus.Success;
		}

		// Token: 0x0400109B RID: 4251
		[Tooltip("The stored result")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 storeResult;
	}
}
