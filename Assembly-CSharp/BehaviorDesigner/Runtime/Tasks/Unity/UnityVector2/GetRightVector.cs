using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector2
{
	// Token: 0x020002E8 RID: 744
	[TaskCategory("Unity/Vector2")]
	[TaskDescription("Stores the right vector value.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetRightVector : Action
	{
		// Token: 0x0600396D RID: 14701 RVA: 0x001A0DF2 File Offset: 0x0019EFF2
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Vector2.right;
			return TaskStatus.Success;
		}

		// Token: 0x0600396E RID: 14702 RVA: 0x001A0E05 File Offset: 0x0019F005
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.storeResult = Vector2.zero;
		}

		// Token: 0x0600396F RID: 14703 RVA: 0x001A0DF2 File Offset: 0x0019EFF2
		public virtual TaskStatus cmr()
		{
			this.storeResult.Value = Vector2.right;
			return TaskStatus.Success;
		}

		// Token: 0x06003970 RID: 14704 RVA: 0x001A0E05 File Offset: 0x0019F005
		public virtual void mtg()
		{
			this.storeResult = Vector2.zero;
		}

		// Token: 0x06003971 RID: 14705 RVA: 0x001A0E05 File Offset: 0x0019F005
		public virtual void fae()
		{
			this.storeResult = Vector2.zero;
		}

		// Token: 0x06003972 RID: 14706 RVA: 0x001A0E05 File Offset: 0x0019F005
		public virtual void gxh()
		{
			this.storeResult = Vector2.zero;
		}

		// Token: 0x06003973 RID: 14707 RVA: 0x001A0DF2 File Offset: 0x0019EFF2
		public virtual TaskStatus fuu()
		{
			this.storeResult.Value = Vector2.right;
			return TaskStatus.Success;
		}

		// Token: 0x04001098 RID: 4248
		[Tooltip("The stored result")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 storeResult;
	}
}
