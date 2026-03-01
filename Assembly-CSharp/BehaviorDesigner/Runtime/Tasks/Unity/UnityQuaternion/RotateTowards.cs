using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityQuaternion
{
	// Token: 0x02000398 RID: 920
	[TaskCategory("Unity/Quaternion")]
	[TaskDescription("Stores the quaternion after a rotation.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class RotateTowards : Action
	{
		// Token: 0x06003F83 RID: 16259 RVA: 0x001AE04C File Offset: 0x001AC24C
		public virtual void jhg()
		{
			this.fromQuaternion = (this.toQuaternion = (this.storeResult = Quaternion.identity));
			this.maxDeltaDegrees = -1643f;
		}

		// Token: 0x06003F84 RID: 16260 RVA: 0x001AE08B File Offset: 0x001AC28B
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Quaternion.RotateTowards(this.fromQuaternion.Value, this.toQuaternion.Value, this.maxDeltaDegrees.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003F85 RID: 16261 RVA: 0x001AE0C0 File Offset: 0x001AC2C0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.fromQuaternion = (this.toQuaternion = (this.storeResult = Quaternion.identity));
			this.maxDeltaDegrees = 0f;
		}

		// Token: 0x06003F86 RID: 16262 RVA: 0x001AE100 File Offset: 0x001AC300
		public virtual void iuq()
		{
			this.fromQuaternion = (this.toQuaternion = (this.storeResult = Quaternion.identity));
			this.maxDeltaDegrees = -5711f;
		}

		// Token: 0x06003F87 RID: 16263 RVA: 0x001AE140 File Offset: 0x001AC340
		public virtual void bnf()
		{
			this.fromQuaternion = (this.toQuaternion = (this.storeResult = Quaternion.identity));
			this.maxDeltaDegrees = -548f;
		}

		// Token: 0x040012E4 RID: 4836
		[Tooltip("The from rotation")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedQuaternion fromQuaternion;

		// Token: 0x040012E5 RID: 4837
		[Tooltip("The to rotation")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedQuaternion toQuaternion;

		// Token: 0x040012E6 RID: 4838
		[Tooltip("The maximum degrees delta")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat maxDeltaDegrees;

		// Token: 0x040012E7 RID: 4839
		[Tooltip("The stored result")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedQuaternion storeResult;
	}
}
