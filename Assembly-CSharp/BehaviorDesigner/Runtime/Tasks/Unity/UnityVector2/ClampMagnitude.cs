using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector2
{
	// Token: 0x020002E4 RID: 740
	[TaskCategory("Unity/Vector2")]
	[TaskDescription("Clamps the magnitude of the Vector2.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class ClampMagnitude : Action
	{
		// Token: 0x06003956 RID: 14678 RVA: 0x001A0B0F File Offset: 0x0019ED0F
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Vector2.ClampMagnitude(this.vector2Variable.Value, this.maxLength.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003957 RID: 14679 RVA: 0x001A0B38 File Offset: 0x0019ED38
		public virtual void bcn()
		{
			this.vector2Variable = Vector2.zero;
			this.storeResult = Vector2.zero;
			this.maxLength = -8351f;
		}

		// Token: 0x06003959 RID: 14681 RVA: 0x001A0B6A File Offset: 0x0019ED6A
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.vector2Variable = Vector2.zero;
			this.storeResult = Vector2.zero;
			this.maxLength = 0f;
		}

		// Token: 0x0400108D RID: 4237
		[Tooltip("The Vector2 to clamp the magnitude of")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 vector2Variable;

		// Token: 0x0400108E RID: 4238
		[Tooltip("The max length of the magnitude")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat maxLength;

		// Token: 0x0400108F RID: 4239
		[Tooltip("The clamp magnitude resut")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 storeResult;
	}
}
