using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityLight
{
	// Token: 0x020003FC RID: 1020
	[TaskCategory("Unity/Light")]
	[TaskDescription("Sets the range of the light.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetRange : Action
	{
		// Token: 0x060042C0 RID: 17088 RVA: 0x001B6AB8 File Offset: 0x001B4CB8
		public virtual TaskStatus jnn()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.yda());
				return TaskStatus.Failure;
			}
			this.light.range = this.range.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060042C1 RID: 17089 RVA: 0x001B6AEB File Offset: 0x001B4CEB
		public virtual TaskStatus joh()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.ydb());
				return TaskStatus.Failure;
			}
			this.light.range = this.range.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060042C2 RID: 17090 RVA: 0x001B6B1E File Offset: 0x001B4D1E
		public virtual void mik()
		{
			this.targetGameObject = null;
			this.range = 7408f;
		}

		// Token: 0x060042C3 RID: 17091 RVA: 0x001B6B38 File Offset: 0x001B4D38
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060042C4 RID: 17092 RVA: 0x001B6B78 File Offset: 0x001B4D78
		public virtual void mvf()
		{
			this.targetGameObject = null;
			this.range = -1554f;
		}

		// Token: 0x060042C5 RID: 17093 RVA: 0x001B6B91 File Offset: 0x001B4D91
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.ycd());
				return TaskStatus.Failure;
			}
			this.light.range = this.range.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060042C6 RID: 17094 RVA: 0x001B6BC4 File Offset: 0x001B4DC4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.range = 0f;
		}

		// Token: 0x060042C8 RID: 17096 RVA: 0x001B6BDD File Offset: 0x001B4DDD
		public virtual TaskStatus odz()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.ydc());
				return TaskStatus.Failure;
			}
			this.light.range = this.range.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060042C9 RID: 17097 RVA: 0x001B6C10 File Offset: 0x001B4E10
		public virtual void doe()
		{
			this.targetGameObject = null;
			this.range = 65f;
		}

		// Token: 0x060042CA RID: 17098 RVA: 0x001B6C29 File Offset: 0x001B4E29
		public virtual TaskStatus bnu()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.ydd());
				return TaskStatus.Failure;
			}
			this.light.range = this.range.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060042CB RID: 17099 RVA: 0x001B6C5C File Offset: 0x001B4E5C
		public virtual void ewo()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0400145A RID: 5210
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400145B RID: 5211
		[Tooltip("The range to set")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat range;

		// Token: 0x0400145C RID: 5212
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Light light;

		// Token: 0x0400145D RID: 5213
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
