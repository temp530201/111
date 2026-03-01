using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector2
{
	// Token: 0x020002E5 RID: 741
	[TaskCategory("Unity/Vector2")]
	[TaskDescription("Returns the distance between two Vector2s.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Distance : Action
	{
		// Token: 0x0600395A RID: 14682 RVA: 0x001A0B9C File Offset: 0x0019ED9C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.firstVector2 = Vector2.zero;
			this.secondVector2 = Vector2.zero;
			this.storeResult = 0f;
		}

		// Token: 0x0600395B RID: 14683 RVA: 0x001A0BCE File Offset: 0x0019EDCE
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Vector2.Distance(this.firstVector2.Value, this.secondVector2.Value);
			return TaskStatus.Success;
		}

		// Token: 0x04001090 RID: 4240
		[Tooltip("The first Vector2")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 firstVector2;

		// Token: 0x04001091 RID: 4241
		[Tooltip("The second Vector2")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 secondVector2;

		// Token: 0x04001092 RID: 4242
		[Tooltip("The distance")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeResult;
	}
}
