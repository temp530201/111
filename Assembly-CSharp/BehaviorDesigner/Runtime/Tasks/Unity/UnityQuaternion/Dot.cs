using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityQuaternion
{
	// Token: 0x02000391 RID: 913
	[TaskCategory("Unity/Quaternion")]
	[TaskDescription("Stores the dot product between two rotations.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Dot : Action
	{
		// Token: 0x06003F4F RID: 16207 RVA: 0x001ADB89 File Offset: 0x001ABD89
		public virtual TaskStatus kvj()
		{
			this.storeResult.Value = Quaternion.Dot(this.leftRotation.Value, this.rightRotation.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003F50 RID: 16208 RVA: 0x001ADB89 File Offset: 0x001ABD89
		public virtual TaskStatus lit()
		{
			this.storeResult.Value = Quaternion.Dot(this.leftRotation.Value, this.rightRotation.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003F51 RID: 16209 RVA: 0x001ADBB4 File Offset: 0x001ABDB4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.leftRotation = (this.rightRotation = Quaternion.identity);
			this.storeResult = 0f;
		}

		// Token: 0x06003F52 RID: 16210 RVA: 0x001ADB89 File Offset: 0x001ABD89
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Quaternion.Dot(this.leftRotation.Value, this.rightRotation.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003F53 RID: 16211 RVA: 0x001ADB89 File Offset: 0x001ABD89
		public virtual TaskStatus dyz()
		{
			this.storeResult.Value = Quaternion.Dot(this.leftRotation.Value, this.rightRotation.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003F54 RID: 16212 RVA: 0x001ADBEC File Offset: 0x001ABDEC
		public virtual void bdh()
		{
			this.leftRotation = (this.rightRotation = Quaternion.identity);
			this.storeResult = -927f;
		}

		// Token: 0x040012D2 RID: 4818
		[Tooltip("The first rotation")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedQuaternion leftRotation;

		// Token: 0x040012D3 RID: 4819
		[Tooltip("The second rotation")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedQuaternion rightRotation;

		// Token: 0x040012D4 RID: 4820
		[Tooltip("The stored result")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeResult;
	}
}
