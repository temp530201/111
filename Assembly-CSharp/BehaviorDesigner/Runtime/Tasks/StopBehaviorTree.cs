using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x020002AB RID: 683
	[TaskDescription("Pause or disable a behavior tree and return success after it has been stopped.")]
	[TaskIcon("{SkinColor}StopBehaviorTreeIcon.png")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class StopBehaviorTree : Action
	{
		// Token: 0x0600365D RID: 13917 RVA: 0x0019A884 File Offset: 0x00198A84
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			Behavior[] components = base.GetDefaultGameObject(this.behaviorGameObject.Value).GetComponents<Behavior>();
			if (components.Length == 1)
			{
				this.behavior = components[0];
				return;
			}
			if (components.Length > 1)
			{
				for (int i = 0; i < components.Length; i++)
				{
					if (components[i].Group == this.group.Value)
					{
						this.behavior = components[i];
						break;
					}
				}
				if (this.behavior == null)
				{
					this.behavior = components[0];
				}
			}
		}

		// Token: 0x0600365E RID: 13918 RVA: 0x0019A903 File Offset: 0x00198B03
		public virtual TaskStatus fwx()
		{
			if (this.behavior == null)
			{
				return TaskStatus.Failure;
			}
			this.behavior.DisableBehavior(this.pauseBehavior.Value);
			return TaskStatus.Success;
		}

		// Token: 0x0600365F RID: 13919 RVA: 0x0019A92C File Offset: 0x00198B2C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.behaviorGameObject = null;
			this.group = 0;
			this.pauseBehavior = false;
		}

		// Token: 0x06003660 RID: 13920 RVA: 0x0019A903 File Offset: 0x00198B03
		public virtual TaskStatus kas()
		{
			if (this.behavior == null)
			{
				return TaskStatus.Failure;
			}
			this.behavior.DisableBehavior(this.pauseBehavior.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003661 RID: 13921 RVA: 0x0019A950 File Offset: 0x00198B50
		public virtual void jus()
		{
			Behavior[] components = base.GetDefaultGameObject(this.behaviorGameObject.Value).GetComponents<Behavior>();
			if (components.Length == 1)
			{
				this.behavior = components[0];
				return;
			}
			if (components.Length > 1)
			{
				for (int i = 0; i < components.Length; i++)
				{
					if (components[i].Group == this.group.Value)
					{
						this.behavior = components[i];
						break;
					}
				}
				if (this.behavior == null)
				{
					this.behavior = components[0];
				}
			}
		}

		// Token: 0x06003662 RID: 13922 RVA: 0x0019A903 File Offset: 0x00198B03
		public virtual TaskStatus iag()
		{
			if (this.behavior == null)
			{
				return TaskStatus.Failure;
			}
			this.behavior.DisableBehavior(this.pauseBehavior.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003663 RID: 13923 RVA: 0x0019A903 File Offset: 0x00198B03
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.behavior == null)
			{
				return TaskStatus.Failure;
			}
			this.behavior.DisableBehavior(this.pauseBehavior.Value);
			return TaskStatus.Success;
		}

		// Token: 0x04000FE0 RID: 4064
		[Tooltip("The GameObject of the behavior tree that should be stopped. If null use the current behavior")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject behaviorGameObject;

		// Token: 0x04000FE1 RID: 4065
		[Tooltip("The group of the behavior tree that should be stopped")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt group;

		// Token: 0x04000FE2 RID: 4066
		[Tooltip("Should the behavior be paused or completely disabled")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool pauseBehavior = false;

		// Token: 0x04000FE3 RID: 4067
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Behavior behavior;
	}
}
