using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityQuaternion
{
	// Token: 0x02000396 RID: 918
	[TaskCategory("Unity/Quaternion")]
	[TaskDescription("Lerps between two quaternions.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Lerp : Action
	{
		// Token: 0x06003F71 RID: 16241 RVA: 0x001ADE72 File Offset: 0x001AC072
		public virtual TaskStatus hej()
		{
			this.storeResult.Value = Quaternion.Lerp(this.fromQuaternion.Value, this.toQuaternion.Value, this.amount.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003F72 RID: 16242 RVA: 0x001ADEA8 File Offset: 0x001AC0A8
		public virtual void hcu()
		{
			this.fromQuaternion = (this.toQuaternion = (this.storeResult = Quaternion.identity));
			this.amount = -3972f;
		}

		// Token: 0x06003F73 RID: 16243 RVA: 0x001ADEE8 File Offset: 0x001AC0E8
		public virtual void mqb()
		{
			this.fromQuaternion = (this.toQuaternion = (this.storeResult = Quaternion.identity));
			this.amount = 591f;
		}

		// Token: 0x06003F74 RID: 16244 RVA: 0x001ADE72 File Offset: 0x001AC072
		public virtual TaskStatus jgw()
		{
			this.storeResult.Value = Quaternion.Lerp(this.fromQuaternion.Value, this.toQuaternion.Value, this.amount.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003F75 RID: 16245 RVA: 0x001ADF28 File Offset: 0x001AC128
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.fromQuaternion = (this.toQuaternion = (this.storeResult = Quaternion.identity));
			this.amount = 0f;
		}

		// Token: 0x06003F77 RID: 16247 RVA: 0x001ADF68 File Offset: 0x001AC168
		public virtual void bor()
		{
			this.fromQuaternion = (this.toQuaternion = (this.storeResult = Quaternion.identity));
			this.amount = -7976f;
		}

		// Token: 0x06003F78 RID: 16248 RVA: 0x001ADE72 File Offset: 0x001AC072
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Quaternion.Lerp(this.fromQuaternion.Value, this.toQuaternion.Value, this.amount.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003F79 RID: 16249 RVA: 0x001ADFA8 File Offset: 0x001AC1A8
		public virtual void iin()
		{
			this.fromQuaternion = (this.toQuaternion = (this.storeResult = Quaternion.identity));
			this.amount = -4083f;
		}

		// Token: 0x040012DD RID: 4829
		[Tooltip("The from rotation")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedQuaternion fromQuaternion;

		// Token: 0x040012DE RID: 4830
		[Tooltip("The to rotation")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedQuaternion toQuaternion;

		// Token: 0x040012DF RID: 4831
		[Tooltip("The amount to lerp")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat amount;

		// Token: 0x040012E0 RID: 4832
		[Tooltip("The stored result")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedQuaternion storeResult;
	}
}
