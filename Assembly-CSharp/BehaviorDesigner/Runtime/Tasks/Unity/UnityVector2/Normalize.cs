using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector2
{
	// Token: 0x020002F0 RID: 752
	[TaskCategory("Unity/Vector2")]
	[TaskDescription("Normalize the Vector2.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Normalize : Action
	{
		// Token: 0x060039A2 RID: 14754 RVA: 0x001A12F8 File Offset: 0x0019F4F8
		public virtual TaskStatus ium()
		{
			this.storeResult.Value = this.vector2Variable.Value.normalized;
			return TaskStatus.Success;
		}

		// Token: 0x060039A3 RID: 14755 RVA: 0x001A1324 File Offset: 0x0019F524
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = this.vector2Variable.Value.normalized;
			return TaskStatus.Success;
		}

		// Token: 0x060039A5 RID: 14757 RVA: 0x001A1350 File Offset: 0x0019F550
		public virtual TaskStatus fjq()
		{
			this.storeResult.Value = this.vector2Variable.Value.normalized;
			return TaskStatus.Success;
		}

		// Token: 0x060039A6 RID: 14758 RVA: 0x001A137C File Offset: 0x0019F57C
		public virtual TaskStatus gcq()
		{
			this.storeResult.Value = this.vector2Variable.Value.normalized;
			return TaskStatus.Success;
		}

		// Token: 0x060039A7 RID: 14759 RVA: 0x001A13A8 File Offset: 0x0019F5A8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.vector2Variable = Vector2.zero;
			this.storeResult = Vector2.zero;
		}

		// Token: 0x060039A8 RID: 14760 RVA: 0x001A13CC File Offset: 0x0019F5CC
		public virtual TaskStatus ehz()
		{
			this.storeResult.Value = this.vector2Variable.Value.normalized;
			return TaskStatus.Success;
		}

		// Token: 0x060039A9 RID: 14761 RVA: 0x001A13A8 File Offset: 0x0019F5A8
		public virtual void emu()
		{
			this.vector2Variable = Vector2.zero;
			this.storeResult = Vector2.zero;
		}

		// Token: 0x040010AC RID: 4268
		[Tooltip("The Vector2 to normalize")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 vector2Variable;

		// Token: 0x040010AD RID: 4269
		[Tooltip("The normalized resut")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 storeResult;
	}
}
