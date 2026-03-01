using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityQuaternion
{
	// Token: 0x02000390 RID: 912
	[TaskCategory("Unity/Quaternion")]
	[TaskDescription("Stores the rotation which rotates the specified degrees around the specified axis.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class AngleAxis : Action
	{
		// Token: 0x06003F4B RID: 16203 RVA: 0x001ADB2E File Offset: 0x001ABD2E
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.degrees = 0f;
			this.axis = Vector3.zero;
			this.storeResult = Quaternion.identity;
		}

		// Token: 0x06003F4D RID: 16205 RVA: 0x001ADB60 File Offset: 0x001ABD60
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Quaternion.AngleAxis(this.degrees.Value, this.axis.Value);
			return TaskStatus.Success;
		}

		// Token: 0x040012CF RID: 4815
		[Tooltip("The number of degrees")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat degrees;

		// Token: 0x040012D0 RID: 4816
		[Tooltip("The axis direction")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 axis;

		// Token: 0x040012D1 RID: 4817
		[Tooltip("The stored result")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedQuaternion storeResult;
	}
}
