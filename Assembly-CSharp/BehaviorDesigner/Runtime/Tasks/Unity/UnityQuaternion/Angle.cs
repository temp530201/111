using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityQuaternion
{
	// Token: 0x0200038F RID: 911
	[TaskCategory("Unity/Quaternion")]
	[TaskDescription("Stores the angle in degrees between two rotations.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Angle : Action
	{
		// Token: 0x06003F42 RID: 16194 RVA: 0x001AD9F0 File Offset: 0x001ABBF0
		public virtual void gyu()
		{
			this.firstRotation = (this.secondRotation = Quaternion.identity);
			this.storeResult = 4158f;
		}

		// Token: 0x06003F43 RID: 16195 RVA: 0x001ADA28 File Offset: 0x001ABC28
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.firstRotation = (this.secondRotation = Quaternion.identity);
			this.storeResult = 0f;
		}

		// Token: 0x06003F44 RID: 16196 RVA: 0x001ADA60 File Offset: 0x001ABC60
		public virtual void ize()
		{
			this.firstRotation = (this.secondRotation = Quaternion.identity);
			this.storeResult = -5069f;
		}

		// Token: 0x06003F45 RID: 16197 RVA: 0x001ADA96 File Offset: 0x001ABC96
		public virtual TaskStatus dyh()
		{
			this.storeResult.Value = Quaternion.Angle(this.firstRotation.Value, this.secondRotation.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003F46 RID: 16198 RVA: 0x001ADA96 File Offset: 0x001ABC96
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Quaternion.Angle(this.firstRotation.Value, this.secondRotation.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003F47 RID: 16199 RVA: 0x001ADAC0 File Offset: 0x001ABCC0
		public virtual void ect()
		{
			this.firstRotation = (this.secondRotation = Quaternion.identity);
			this.storeResult = 4040f;
		}

		// Token: 0x06003F48 RID: 16200 RVA: 0x001ADAF8 File Offset: 0x001ABCF8
		public virtual void joe()
		{
			this.firstRotation = (this.secondRotation = Quaternion.identity);
			this.storeResult = 2494f;
		}

		// Token: 0x06003F4A RID: 16202 RVA: 0x001ADA96 File Offset: 0x001ABC96
		public virtual TaskStatus otc()
		{
			this.storeResult.Value = Quaternion.Angle(this.firstRotation.Value, this.secondRotation.Value);
			return TaskStatus.Success;
		}

		// Token: 0x040012CC RID: 4812
		[Tooltip("The first rotation")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedQuaternion firstRotation;

		// Token: 0x040012CD RID: 4813
		[Tooltip("The second rotation")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedQuaternion secondRotation;

		// Token: 0x040012CE RID: 4814
		[Tooltip("The stored result")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeResult;
	}
}
