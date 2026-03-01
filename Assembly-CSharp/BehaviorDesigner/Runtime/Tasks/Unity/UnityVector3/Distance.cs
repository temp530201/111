using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3
{
	// Token: 0x020002D2 RID: 722
	[TaskCategory("Unity/Vector3")]
	[TaskDescription("Returns the distance between two Vector3s.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Distance : Action
	{
		// Token: 0x060038E9 RID: 14569 RVA: 0x0019FA5F File Offset: 0x0019DC5F
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Vector3.Distance(this.firstVector3.Value, this.secondVector3.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060038EB RID: 14571 RVA: 0x0019FA88 File Offset: 0x0019DC88
		public virtual void lic()
		{
			this.firstVector3 = Vector3.zero;
			this.secondVector3 = Vector3.zero;
			this.storeResult = 6093f;
		}

		// Token: 0x060038EC RID: 14572 RVA: 0x0019FABA File Offset: 0x0019DCBA
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.firstVector3 = Vector3.zero;
			this.secondVector3 = Vector3.zero;
			this.storeResult = 0f;
		}

		// Token: 0x060038ED RID: 14573 RVA: 0x0019FAEC File Offset: 0x0019DCEC
		public virtual void dsi()
		{
			this.firstVector3 = Vector3.zero;
			this.secondVector3 = Vector3.zero;
			this.storeResult = -3079f;
		}

		// Token: 0x0400105A RID: 4186
		[Tooltip("The first Vector3")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 firstVector3;

		// Token: 0x0400105B RID: 4187
		[Tooltip("The second Vector3")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 secondVector3;

		// Token: 0x0400105C RID: 4188
		[Tooltip("The distance")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeResult;
	}
}
