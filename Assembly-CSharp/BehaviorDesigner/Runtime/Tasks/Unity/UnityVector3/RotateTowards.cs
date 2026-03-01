using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3
{
	// Token: 0x020002E1 RID: 737
	[TaskCategory("Unity/Vector3")]
	[TaskDescription("Rotate the current rotation to the target rotation.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class RotateTowards : Action
	{
		// Token: 0x06003945 RID: 14661 RVA: 0x001A0684 File Offset: 0x0019E884
		public virtual TaskStatus ouo()
		{
			this.storeResult.Value = Vector3.RotateTowards(this.currentRotation.Value, this.targetRotation.Value, this.maxDegreesDelta.Value * -3595f * Time.deltaTime, this.maxMagnitudeDelta.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003946 RID: 14662 RVA: 0x001A06DC File Offset: 0x0019E8DC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.currentRotation = Vector3.zero;
			this.targetRotation = Vector3.zero;
			this.storeResult = Vector3.zero;
			this.maxDegreesDelta = 0f;
			this.maxMagnitudeDelta = 0f;
		}

		// Token: 0x06003947 RID: 14663 RVA: 0x001A073C File Offset: 0x0019E93C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Vector3.RotateTowards(this.currentRotation.Value, this.targetRotation.Value, this.maxDegreesDelta.Value * 0.017453292f * Time.deltaTime, this.maxMagnitudeDelta.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003948 RID: 14664 RVA: 0x001A0794 File Offset: 0x0019E994
		public virtual void nkv()
		{
			this.currentRotation = Vector3.zero;
			this.targetRotation = Vector3.zero;
			this.storeResult = Vector3.zero;
			this.maxDegreesDelta = 1560f;
			this.maxMagnitudeDelta = 9199f;
		}

		// Token: 0x06003949 RID: 14665 RVA: 0x001A07F4 File Offset: 0x0019E9F4
		public virtual void eau()
		{
			this.currentRotation = Vector3.zero;
			this.targetRotation = Vector3.zero;
			this.storeResult = Vector3.zero;
			this.maxDegreesDelta = 1875f;
			this.maxMagnitudeDelta = 8344f;
		}

		// Token: 0x0600394A RID: 14666 RVA: 0x001A0854 File Offset: 0x0019EA54
		public virtual TaskStatus fkf()
		{
			this.storeResult.Value = Vector3.RotateTowards(this.currentRotation.Value, this.targetRotation.Value, this.maxDegreesDelta.Value * -3918f * Time.deltaTime, this.maxMagnitudeDelta.Value);
			return TaskStatus.Success;
		}

		// Token: 0x0600394C RID: 14668 RVA: 0x001A08AC File Offset: 0x0019EAAC
		public virtual void ivi()
		{
			this.currentRotation = Vector3.zero;
			this.targetRotation = Vector3.zero;
			this.storeResult = Vector3.zero;
			this.maxDegreesDelta = -148f;
			this.maxMagnitudeDelta = -4942f;
		}

		// Token: 0x04001082 RID: 4226
		[Tooltip("The current rotation in euler angles")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 currentRotation;

		// Token: 0x04001083 RID: 4227
		[Tooltip("The target rotation in euler angles")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 targetRotation;

		// Token: 0x04001084 RID: 4228
		[Tooltip("The maximum delta of the degrees")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat maxDegreesDelta;

		// Token: 0x04001085 RID: 4229
		[Tooltip("The maximum delta of the magnitude")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat maxMagnitudeDelta;

		// Token: 0x04001086 RID: 4230
		[Tooltip("The rotation resut")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 storeResult;
	}
}
