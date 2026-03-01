using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x020002A7 RID: 679
	[TaskDescription("Sends an event to the behavior tree, returns success after sending the event.")]
	[HelpURL("https://www.opsive.com/support/documentation/behavior-designer/events/")]
	[TaskIcon("{SkinColor}SendEventIcon.png")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SendEvent : Action
	{
		// Token: 0x0600360B RID: 13835 RVA: 0x001991FC File Offset: 0x001973FC
		public virtual TaskStatus hbp()
		{
			if (this.behaviorTree == null)
			{
				return TaskStatus.Failure;
			}
			if (this.argument1 == null || this.argument1.IsNone)
			{
				this.behaviorTree.SendEvent(this.eventName.Value);
			}
			else if (this.argument2 == null || this.argument2.IsNone)
			{
				this.behaviorTree.SendEvent<object>(this.eventName.Value, this.argument1.GetValue());
			}
			else if (this.argument3 == null || this.argument3.IsNone)
			{
				this.behaviorTree.SendEvent<object, object>(this.eventName.Value, this.argument1.GetValue(), this.argument2.GetValue());
			}
			else
			{
				this.behaviorTree.SendEvent<object, object, object>(this.eventName.Value, this.argument1.GetValue(), this.argument2.GetValue(), this.argument3.GetValue());
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600360C RID: 13836 RVA: 0x00199300 File Offset: 0x00197500
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.behaviorTree == null)
			{
				return TaskStatus.Failure;
			}
			if (this.argument1 == null || this.argument1.IsNone)
			{
				this.behaviorTree.SendEvent(this.eventName.Value);
			}
			else if (this.argument2 == null || this.argument2.IsNone)
			{
				this.behaviorTree.SendEvent<object>(this.eventName.Value, this.argument1.GetValue());
			}
			else if (this.argument3 == null || this.argument3.IsNone)
			{
				this.behaviorTree.SendEvent<object, object>(this.eventName.Value, this.argument1.GetValue(), this.argument2.GetValue());
			}
			else
			{
				this.behaviorTree.SendEvent<object, object, object>(this.eventName.Value, this.argument1.GetValue(), this.argument2.GetValue(), this.argument3.GetValue());
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600360D RID: 13837 RVA: 0x00199403 File Offset: 0x00197603
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.eventName = a.s();
		}

		// Token: 0x0600360E RID: 13838 RVA: 0x0019941C File Offset: 0x0019761C
		public virtual TaskStatus hst()
		{
			if (this.behaviorTree == null)
			{
				return TaskStatus.Failure;
			}
			if (this.argument1 == null || this.argument1.IsNone)
			{
				this.behaviorTree.SendEvent(this.eventName.Value);
			}
			else if (this.argument2 == null || this.argument2.IsNone)
			{
				this.behaviorTree.SendEvent<object>(this.eventName.Value, this.argument1.GetValue());
			}
			else if (this.argument3 == null || this.argument3.IsNone)
			{
				this.behaviorTree.SendEvent<object, object>(this.eventName.Value, this.argument1.GetValue(), this.argument2.GetValue());
			}
			else
			{
				this.behaviorTree.SendEvent<object, object, object>(this.eventName.Value, this.argument1.GetValue(), this.argument2.GetValue(), this.argument3.GetValue());
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600360F RID: 13839 RVA: 0x00199520 File Offset: 0x00197720
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			BehaviorTree[] components = base.GetDefaultGameObject(this.targetGameObject.Value).GetComponents<BehaviorTree>();
			if (components.Length == 1)
			{
				this.behaviorTree = components[0];
				return;
			}
			if (components.Length > 1)
			{
				for (int i = 0; i < components.Length; i++)
				{
					if (components[i].Group == this.group.Value)
					{
						this.behaviorTree = components[i];
						break;
					}
				}
				if (this.behaviorTree == null)
				{
					this.behaviorTree = components[0];
				}
			}
		}

		// Token: 0x06003610 RID: 13840 RVA: 0x0019959F File Offset: 0x0019779F
		public virtual void ljq()
		{
			this.targetGameObject = null;
			this.eventName = a.xni();
		}

		// Token: 0x06003612 RID: 13842 RVA: 0x001995B8 File Offset: 0x001977B8
		public virtual TaskStatus ddh()
		{
			if (this.behaviorTree == null)
			{
				return TaskStatus.Failure;
			}
			if (this.argument1 == null || this.argument1.IsNone)
			{
				this.behaviorTree.SendEvent(this.eventName.Value);
			}
			else if (this.argument2 == null || this.argument2.IsNone)
			{
				this.behaviorTree.SendEvent<object>(this.eventName.Value, this.argument1.GetValue());
			}
			else if (this.argument3 == null || this.argument3.IsNone)
			{
				this.behaviorTree.SendEvent<object, object>(this.eventName.Value, this.argument1.GetValue(), this.argument2.GetValue());
			}
			else
			{
				this.behaviorTree.SendEvent<object, object, object>(this.eventName.Value, this.argument1.GetValue(), this.argument2.GetValue(), this.argument3.GetValue());
			}
			return TaskStatus.Success;
		}

		// Token: 0x04000FCD RID: 4045
		[Tooltip("The GameObject of the behavior tree that should have the event sent to it. If null use the current behavior")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000FCE RID: 4046
		[Tooltip("The event to send")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString eventName;

		// Token: 0x04000FCF RID: 4047
		[Tooltip("The group of the behavior tree that the event should be sent to")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt group;

		// Token: 0x04000FD0 RID: 4048
		[Tooltip("Optionally specify a first argument to send")]
		[SharedRequired]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVariable argument1;

		// Token: 0x04000FD1 RID: 4049
		[Tooltip("Optionally specify a second argument to send")]
		[SharedRequired]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVariable argument2;

		// Token: 0x04000FD2 RID: 4050
		[Tooltip("Optionally specify a third argument to send")]
		[SharedRequired]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVariable argument3;

		// Token: 0x04000FD3 RID: 4051
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private BehaviorTree behaviorTree;
	}
}
