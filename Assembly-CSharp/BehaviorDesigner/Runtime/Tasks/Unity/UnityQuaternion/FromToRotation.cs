using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityQuaternion
{
	// Token: 0x02000393 RID: 915
	[TaskCategory("Unity/Quaternion")]
	[TaskDescription("Stores a rotation which rotates from the first direction to the second.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class FromToRotation : Action
	{
		// Token: 0x06003F5D RID: 16221 RVA: 0x001ADC62 File Offset: 0x001ABE62
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Quaternion.FromToRotation(this.fromDirection.Value, this.toDirection.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003F5E RID: 16222 RVA: 0x001ADC62 File Offset: 0x001ABE62
		public virtual TaskStatus jpm()
		{
			this.storeResult.Value = Quaternion.FromToRotation(this.fromDirection.Value, this.toDirection.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003F60 RID: 16224 RVA: 0x001ADC8C File Offset: 0x001ABE8C
		public virtual void fuv()
		{
			this.fromDirection = (this.toDirection = Vector3.zero);
			this.storeResult = Quaternion.identity;
		}

		// Token: 0x06003F61 RID: 16225 RVA: 0x001ADC62 File Offset: 0x001ABE62
		public virtual TaskStatus ll()
		{
			this.storeResult.Value = Quaternion.FromToRotation(this.fromDirection.Value, this.toDirection.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003F62 RID: 16226 RVA: 0x001ADC62 File Offset: 0x001ABE62
		public virtual TaskStatus cou()
		{
			this.storeResult.Value = Quaternion.FromToRotation(this.fromDirection.Value, this.toDirection.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003F63 RID: 16227 RVA: 0x001ADCC4 File Offset: 0x001ABEC4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.fromDirection = (this.toDirection = Vector3.zero);
			this.storeResult = Quaternion.identity;
		}

		// Token: 0x06003F64 RID: 16228 RVA: 0x001ADCFC File Offset: 0x001ABEFC
		public virtual void huu()
		{
			this.fromDirection = (this.toDirection = Vector3.zero);
			this.storeResult = Quaternion.identity;
		}

		// Token: 0x06003F65 RID: 16229 RVA: 0x001ADD34 File Offset: 0x001ABF34
		public virtual void iis()
		{
			this.fromDirection = (this.toDirection = Vector3.zero);
			this.storeResult = Quaternion.identity;
		}

		// Token: 0x040012D7 RID: 4823
		[Tooltip("The from rotation")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 fromDirection;

		// Token: 0x040012D8 RID: 4824
		[Tooltip("The to rotation")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 toDirection;

		// Token: 0x040012D9 RID: 4825
		[Tooltip("The stored result")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedQuaternion storeResult;
	}
}
