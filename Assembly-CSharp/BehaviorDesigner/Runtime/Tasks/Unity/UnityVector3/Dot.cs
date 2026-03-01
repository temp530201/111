using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3
{
	// Token: 0x020002D3 RID: 723
	[TaskCategory("Unity/Vector3")]
	[TaskDescription("Stores the dot product of two Vector3 values.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Dot : Action
	{
		// Token: 0x060038EE RID: 14574 RVA: 0x0019FB1E File Offset: 0x0019DD1E
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.leftHandSide = Vector3.zero;
			this.rightHandSide = Vector3.zero;
			this.storeResult = 0f;
		}

		// Token: 0x060038EF RID: 14575 RVA: 0x0019FB50 File Offset: 0x0019DD50
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Vector3.Dot(this.leftHandSide.Value, this.rightHandSide.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060038F1 RID: 14577 RVA: 0x0019FB79 File Offset: 0x0019DD79
		public virtual void kdx()
		{
			this.leftHandSide = Vector3.zero;
			this.rightHandSide = Vector3.zero;
			this.storeResult = 6512f;
		}

		// Token: 0x060038F2 RID: 14578 RVA: 0x0019FBAB File Offset: 0x0019DDAB
		public virtual void kve()
		{
			this.leftHandSide = Vector3.zero;
			this.rightHandSide = Vector3.zero;
			this.storeResult = 4806f;
		}

		// Token: 0x0400105D RID: 4189
		[Tooltip("The left hand side of the dot product")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 leftHandSide;

		// Token: 0x0400105E RID: 4190
		[Tooltip("The right hand side of the dot product")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 rightHandSide;

		// Token: 0x0400105F RID: 4191
		[Tooltip("The dot product result")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeResult;
	}
}
