using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector2
{
	// Token: 0x020002EE RID: 750
	[TaskCategory("Unity/Vector2")]
	[TaskDescription("Move from the current position to the target position.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class MoveTowards : Action
	{
		// Token: 0x06003993 RID: 14739 RVA: 0x001A10E8 File Offset: 0x0019F2E8
		public virtual void ixa()
		{
			this.currentPosition = Vector2.zero;
			this.targetPosition = Vector2.zero;
			this.storeResult = Vector2.zero;
			this.speed = 4009f;
		}

		// Token: 0x06003995 RID: 14741 RVA: 0x001A1135 File Offset: 0x0019F335
		public virtual TaskStatus kpw()
		{
			this.storeResult.Value = Vector2.MoveTowards(this.currentPosition.Value, this.targetPosition.Value, this.speed.Value * Time.deltaTime);
			return TaskStatus.Success;
		}

		// Token: 0x06003996 RID: 14742 RVA: 0x001A1170 File Offset: 0x0019F370
		public virtual void fdj()
		{
			this.currentPosition = Vector2.zero;
			this.targetPosition = Vector2.zero;
			this.storeResult = Vector2.zero;
			this.speed = -6632f;
		}

		// Token: 0x06003997 RID: 14743 RVA: 0x001A11C0 File Offset: 0x0019F3C0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.currentPosition = Vector2.zero;
			this.targetPosition = Vector2.zero;
			this.storeResult = Vector2.zero;
			this.speed = 0f;
		}

		// Token: 0x06003998 RID: 14744 RVA: 0x001A1135 File Offset: 0x0019F335
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Vector2.MoveTowards(this.currentPosition.Value, this.targetPosition.Value, this.speed.Value * Time.deltaTime);
			return TaskStatus.Success;
		}

		// Token: 0x06003999 RID: 14745 RVA: 0x001A1210 File Offset: 0x0019F410
		public virtual void bo()
		{
			this.currentPosition = Vector2.zero;
			this.targetPosition = Vector2.zero;
			this.storeResult = Vector2.zero;
			this.speed = -8376f;
		}

		// Token: 0x0600399A RID: 14746 RVA: 0x001A1135 File Offset: 0x0019F335
		public virtual TaskStatus sx()
		{
			this.storeResult.Value = Vector2.MoveTowards(this.currentPosition.Value, this.targetPosition.Value, this.speed.Value * Time.deltaTime);
			return TaskStatus.Success;
		}

		// Token: 0x040010A5 RID: 4261
		[Tooltip("The current position")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 currentPosition;

		// Token: 0x040010A6 RID: 4262
		[Tooltip("The target position")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 targetPosition;

		// Token: 0x040010A7 RID: 4263
		[Tooltip("The movement speed")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat speed;

		// Token: 0x040010A8 RID: 4264
		[Tooltip("The move resut")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 storeResult;
	}
}
