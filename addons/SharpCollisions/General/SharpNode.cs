using Godot;
using FixMath.NET;

namespace SharpCollisions
{
    [Tool] [GlobalClass]
    public partial class SharpNode : Node
    {
        [Export] public bool Active = true;
        [Export] public bool AutoStart = true;
        public override void _Ready()
        {
            if (Engine.IsEditorHint()) return;

            base._Ready();
            if (Active && AutoStart)
                _Instance();
        }

        /// <summary>
        /// Call _Instance manually to initialize your node if Active or AutoStart are deactivated.
        /// </summary>
        /// <param name="delta">Fixed point delta time.</param>
        public virtual void _Instance()
        {
            if (SharpManager.Instance != null)
            {
                ProcessMode = ProcessModeEnum.Disabled;
                SharpManager.Instance.AddNode(this);
            }
            else
                GD.PrintErr("SharpManager not found. Make sure to add a SharpManager to the scene");
        }

        /// <summary>
        /// Use _FixedPreProcess if you want to execute your logic before the physics loop.
        /// </summary>
        /// <param name="delta">Fixed point delta time.</param>
        public virtual void _SharpPreProcess(Fix64 delta) {}

        /// <summary>
        /// Use _FixedProcess if you want to execute your logic inside the physics loop.
        /// </summary>
        /// <param name="delta">Fixed point delta time.</param>
        public virtual void _SharpProcess(Fix64 delta) {}

        /// <summary>
        /// Use _FixedPostProcess if you want to execute your logic after the physics loop.
        /// </summary>
        /// <param name="delta">Fixed point delta time.</param>
        public virtual void _SharpPostProcess(Fix64 delta) {}

        //public virtual void RenderNode(bool debug) {}

        //public virtual void PreviewNode(bool debug) {}

        /// <summary>
        /// Call _Destroy instead of QueueFree to dispose your SharpNode properly
        /// </summary>
        public virtual void _Destroy()
        {
            if (SharpManager.Instance == null)
			{
                QueueFree();
				GD.PrintErr("SharpManager not found. Make sure to add a SharpManager to the scene");
				return;
			}

            if (SharpManager.Instance.RemoveNode(this))
                QueueFree();
        }
    }
}
