using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimation
{
	// Token: 0x02000497 RID: 1175
	[TaskCategory("Unity/Animation")]
	[TaskDescription("Samples animations at the current state. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Sample : Action
	{
		// Token: 0x0600486A RID: 18538 RVA: 0x001C3DC4 File Offset: 0x001C1FC4
		public virtual TaskStatus htn()
		{
			if (this.animation == null)
			{
				Debug.LogWarning(a.ypa());
				return TaskStatus.Failure;
			}
			this.animation.Sample();
			return TaskStatus.Success;
		}

		// Token: 0x0600486B RID: 18539 RVA: 0x001C3DEC File Offset: 0x001C1FEC
		public virtual void nuo()
		{
			this.targetGameObject = null;
		}

		// Token: 0x0600486C RID: 18540 RVA: 0x001C3DEC File Offset: 0x001C1FEC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x0600486D RID: 18541 RVA: 0x001C3DF8 File Offset: 0x001C1FF8
		public virtual void gav()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animation = defaultGameObject.GetComponent<Animation>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600486E RID: 18542 RVA: 0x001C3E38 File Offset: 0x001C2038
		public virtual void fmt()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animation = defaultGameObject.GetComponent<Animation>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004870 RID: 18544 RVA: 0x001C3E78 File Offset: 0x001C2078
		public virtual void fsw()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animation = defaultGameObject.GetComponent<Animation>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004871 RID: 18545 RVA: 0x001C3EB8 File Offset: 0x001C20B8
		public virtual void iks()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animation = defaultGameObject.GetComponent<Animation>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004872 RID: 18546 RVA: 0x001C3EF8 File Offset: 0x001C20F8
		public virtual TaskStatus boo()
		{
			if (this.animation == null)
			{
				Debug.LogWarning(a.ypb());
				return TaskStatus.Failure;
			}
			this.animation.Sample();
			return TaskStatus.Success;
		}

		// Token: 0x06004873 RID: 18547 RVA: 0x001C3F20 File Offset: 0x001C2120
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animation = defaultGameObject.GetComponent<Animation>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004874 RID: 18548 RVA: 0x001C3F60 File Offset: 0x001C2160
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.animation == null)
			{
				Debug.LogWarning(a.yod());
				return TaskStatus.Failure;
			}
			this.animation.Sample();
			return TaskStatus.Success;
		}

		// Token: 0x0400169A RID: 5786
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400169B RID: 5787
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Animation animation;

		// Token: 0x0400169C RID: 5788
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
