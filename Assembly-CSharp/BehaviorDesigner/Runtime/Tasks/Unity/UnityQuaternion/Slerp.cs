using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityQuaternion
{
	// Token: 0x02000399 RID: 921
	[TaskCategory("Unity/Quaternion")]
	[TaskDescription("Spherically lerp between two quaternions.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Slerp : Action
	{
		// Token: 0x06003F88 RID: 16264 RVA: 0x001AE17F File Offset: 0x001AC37F
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Quaternion.Slerp(this.fromQuaternion.Value, this.toQuaternion.Value, this.amount.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003F89 RID: 16265 RVA: 0x001AE1B4 File Offset: 0x001AC3B4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.fromQuaternion = (this.toQuaternion = (this.storeResult = Quaternion.identity));
			this.amount = 0f;
		}

		// Token: 0x06003F8A RID: 16266 RVA: 0x001AE17F File Offset: 0x001AC37F
		public virtual TaskStatus fjp()
		{
			this.storeResult.Value = Quaternion.Slerp(this.fromQuaternion.Value, this.toQuaternion.Value, this.amount.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003F8B RID: 16267 RVA: 0x001AE1F4 File Offset: 0x001AC3F4
		public virtual void mns()
		{
			this.fromQuaternion = (this.toQuaternion = (this.storeResult = Quaternion.identity));
			this.amount = 5728f;
		}

		// Token: 0x06003F8C RID: 16268 RVA: 0x001AE234 File Offset: 0x001AC434
		public virtual void hlj()
		{
			this.fromQuaternion = (this.toQuaternion = (this.storeResult = Quaternion.identity));
			this.amount = 9343f;
		}

		// Token: 0x06003F8E RID: 16270 RVA: 0x001AE274 File Offset: 0x001AC474
		public virtual void loo()
		{
			this.fromQuaternion = (this.toQuaternion = (this.storeResult = Quaternion.identity));
			this.amount = 8161f;
		}

		// Token: 0x06003F8F RID: 16271 RVA: 0x001AE2B4 File Offset: 0x001AC4B4
		public virtual void bqt()
		{
			this.fromQuaternion = (this.toQuaternion = (this.storeResult = Quaternion.identity));
			this.amount = 9152f;
		}

		// Token: 0x040012E8 RID: 4840
		[Tooltip("The from rotation")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedQuaternion fromQuaternion;

		// Token: 0x040012E9 RID: 4841
		[Tooltip("The to rotation")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedQuaternion toQuaternion;

		// Token: 0x040012EA RID: 4842
		[Tooltip("The amount to lerp")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat amount;

		// Token: 0x040012EB RID: 4843
		[Tooltip("The stored result")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedQuaternion storeResult;
	}
}
