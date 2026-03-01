using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector2
{
	// Token: 0x020002E9 RID: 745
	[TaskCategory("Unity/Vector2")]
	[TaskDescription("Stores the square magnitude of the Vector2.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetSqrMagnitude : Action
	{
		// Token: 0x06003975 RID: 14709 RVA: 0x001A0E17 File Offset: 0x0019F017
		public virtual void gbi()
		{
			this.vector2Variable = Vector2.zero;
			this.storeResult = -4819f;
		}

		// Token: 0x06003976 RID: 14710 RVA: 0x001A0E3C File Offset: 0x0019F03C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = this.vector2Variable.Value.sqrMagnitude;
			return TaskStatus.Success;
		}

		// Token: 0x06003977 RID: 14711 RVA: 0x001A0E68 File Offset: 0x0019F068
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.vector2Variable = Vector2.zero;
			this.storeResult = 0f;
		}

		// Token: 0x06003979 RID: 14713 RVA: 0x001A0E8A File Offset: 0x0019F08A
		public virtual void lrb()
		{
			this.vector2Variable = Vector2.zero;
			this.storeResult = 1387f;
		}

		// Token: 0x04001099 RID: 4249
		[Tooltip("The Vector2 to get the square magnitude of")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 vector2Variable;

		// Token: 0x0400109A RID: 4250
		[Tooltip("The square magnitude of the vector")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeResult;
	}
}
