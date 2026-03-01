using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3
{
	// Token: 0x020002DC RID: 732
	[TaskCategory("Unity/Vector3")]
	[TaskDescription("Move from the current position to the target position.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class MoveTowards : Action
	{
		// Token: 0x06003928 RID: 14632 RVA: 0x001A01A8 File Offset: 0x0019E3A8
		public virtual void fiq()
		{
			this.currentPosition = Vector3.zero;
			this.targetPosition = Vector3.zero;
			this.storeResult = Vector3.zero;
			this.speed = -8093f;
		}

		// Token: 0x06003929 RID: 14633 RVA: 0x001A01F5 File Offset: 0x0019E3F5
		public virtual TaskStatus kya()
		{
			this.storeResult.Value = Vector3.MoveTowards(this.currentPosition.Value, this.targetPosition.Value, this.speed.Value * Time.deltaTime);
			return TaskStatus.Success;
		}

		// Token: 0x0600392A RID: 14634 RVA: 0x001A01F5 File Offset: 0x0019E3F5
		public virtual TaskStatus nhy()
		{
			this.storeResult.Value = Vector3.MoveTowards(this.currentPosition.Value, this.targetPosition.Value, this.speed.Value * Time.deltaTime);
			return TaskStatus.Success;
		}

		// Token: 0x0600392B RID: 14635 RVA: 0x001A0230 File Offset: 0x0019E430
		public virtual void gtp()
		{
			this.currentPosition = Vector3.zero;
			this.targetPosition = Vector3.zero;
			this.storeResult = Vector3.zero;
			this.speed = 8185f;
		}

		// Token: 0x0600392C RID: 14636 RVA: 0x001A0280 File Offset: 0x0019E480
		public virtual void muc()
		{
			this.currentPosition = Vector3.zero;
			this.targetPosition = Vector3.zero;
			this.storeResult = Vector3.zero;
			this.speed = 7354f;
		}

		// Token: 0x0600392D RID: 14637 RVA: 0x001A01F5 File Offset: 0x0019E3F5
		public virtual TaskStatus mlv()
		{
			this.storeResult.Value = Vector3.MoveTowards(this.currentPosition.Value, this.targetPosition.Value, this.speed.Value * Time.deltaTime);
			return TaskStatus.Success;
		}

		// Token: 0x0600392E RID: 14638 RVA: 0x001A02D0 File Offset: 0x0019E4D0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.currentPosition = Vector3.zero;
			this.targetPosition = Vector3.zero;
			this.storeResult = Vector3.zero;
			this.speed = 0f;
		}

		// Token: 0x0600392F RID: 14639 RVA: 0x001A0320 File Offset: 0x0019E520
		public virtual void nnz()
		{
			this.currentPosition = Vector3.zero;
			this.targetPosition = Vector3.zero;
			this.storeResult = Vector3.zero;
			this.speed = -983f;
		}

		// Token: 0x06003930 RID: 14640 RVA: 0x001A01F5 File Offset: 0x0019E3F5
		public virtual TaskStatus eaa()
		{
			this.storeResult.Value = Vector3.MoveTowards(this.currentPosition.Value, this.targetPosition.Value, this.speed.Value * Time.deltaTime);
			return TaskStatus.Success;
		}

		// Token: 0x06003931 RID: 14641 RVA: 0x001A01F5 File Offset: 0x0019E3F5
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Vector3.MoveTowards(this.currentPosition.Value, this.targetPosition.Value, this.speed.Value * Time.deltaTime);
			return TaskStatus.Success;
		}

		// Token: 0x04001071 RID: 4209
		[Tooltip("The current position")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 currentPosition;

		// Token: 0x04001072 RID: 4210
		[Tooltip("The target position")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 targetPosition;

		// Token: 0x04001073 RID: 4211
		[Tooltip("The movement speed")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat speed;

		// Token: 0x04001074 RID: 4212
		[Tooltip("The move resut")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 storeResult;
	}
}
