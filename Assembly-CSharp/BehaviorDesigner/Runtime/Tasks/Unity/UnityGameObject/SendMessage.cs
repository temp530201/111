using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityGameObject
{
	// Token: 0x0200041D RID: 1053
	[TaskCategory("Unity/GameObject")]
	[TaskDescription("Sends a message to the target GameObject. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SendMessage : Action
	{
		// Token: 0x060043BF RID: 17343 RVA: 0x001B7FC4 File Offset: 0x001B61C4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.value.Value != null)
			{
				base.GetDefaultGameObject(this.targetGameObject.Value).SendMessage(this.message.Value, this.value.Value.value.GetValue());
			}
			else
			{
				base.GetDefaultGameObject(this.targetGameObject.Value).SendMessage(this.message.Value);
			}
			return TaskStatus.Success;
		}

		// Token: 0x060043C0 RID: 17344 RVA: 0x001B8038 File Offset: 0x001B6238
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.message = a.s();
		}

		// Token: 0x060043C2 RID: 17346 RVA: 0x001B8054 File Offset: 0x001B6254
		public virtual TaskStatus bko()
		{
			if (this.value.Value != null)
			{
				base.GetDefaultGameObject(this.targetGameObject.Value).SendMessage(this.message.Value, this.value.Value.value.GetValue());
			}
			else
			{
				base.GetDefaultGameObject(this.targetGameObject.Value).SendMessage(this.message.Value);
			}
			return TaskStatus.Success;
		}

		// Token: 0x060043C3 RID: 17347 RVA: 0x001B80C8 File Offset: 0x001B62C8
		public virtual TaskStatus knn()
		{
			if (this.value.Value != null)
			{
				base.GetDefaultGameObject(this.targetGameObject.Value).SendMessage(this.message.Value, this.value.Value.value.GetValue());
			}
			else
			{
				base.GetDefaultGameObject(this.targetGameObject.Value).SendMessage(this.message.Value);
			}
			return TaskStatus.Success;
		}

		// Token: 0x060043C4 RID: 17348 RVA: 0x001B813C File Offset: 0x001B633C
		public virtual TaskStatus dqf()
		{
			if (this.value.Value != null)
			{
				base.GetDefaultGameObject(this.targetGameObject.Value).SendMessage(this.message.Value, this.value.Value.value.GetValue());
			}
			else
			{
				base.GetDefaultGameObject(this.targetGameObject.Value).SendMessage(this.message.Value);
			}
			return TaskStatus.Success;
		}

		// Token: 0x060043C5 RID: 17349 RVA: 0x001B81B0 File Offset: 0x001B63B0
		public virtual void iea()
		{
			this.targetGameObject = null;
			this.message = a.yei();
		}

		// Token: 0x060043C6 RID: 17350 RVA: 0x001B81C9 File Offset: 0x001B63C9
		public virtual void igb()
		{
			this.targetGameObject = null;
			this.message = a.yej();
		}

		// Token: 0x060043C7 RID: 17351 RVA: 0x001B81E4 File Offset: 0x001B63E4
		public virtual TaskStatus hic()
		{
			if (this.value.Value != null)
			{
				base.GetDefaultGameObject(this.targetGameObject.Value).SendMessage(this.message.Value, this.value.Value.value.GetValue());
			}
			else
			{
				base.GetDefaultGameObject(this.targetGameObject.Value).SendMessage(this.message.Value);
			}
			return TaskStatus.Success;
		}

		// Token: 0x060043C8 RID: 17352 RVA: 0x001B8258 File Offset: 0x001B6458
		public virtual void bdr()
		{
			this.targetGameObject = null;
			this.message = a.yek();
		}

		// Token: 0x040014A3 RID: 5283
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040014A4 RID: 5284
		[Tooltip("The message to send")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString message;

		// Token: 0x040014A5 RID: 5285
		[Tooltip("The value to send")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGenericVariable value;
	}
}
