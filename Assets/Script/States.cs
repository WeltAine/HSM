using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Scripting.APIUpdating;


//我得承认状态之间地关系是复杂的
//我们采取树结构，也只是为了状态的合理分类
//它们之间的转换确实不见得仅限于同层，那样的情况太理想了，实际上很难那么理想
//叶子状态之间构成了一种图，整个结构就像非平衡B+树一样
//当然你也可以非叶子节点就切节点，也不必必须切入叶子节点
//图结构也因此变得立体和复杂

//但是目前有一个问题，因为我们目前只有树结构被表达出来了，并没有真正的图出现，所以，如果你不想过度耦合的话，我们的切换目前也被限制于同层上

namespace HSM
{

    public class PlayerRoot : State
    {

        readonly PlayerContext ctx;//共享信息指针

        //新的树结构，子节点概念诞生了，现在是一种双向链接结构了
        public readonly Grounded groundedState;//地面状态
        public readonly Airborne airborneState;//空中状态


        public PlayerRoot(StateMachine machine, PlayerContext ctx) : base(machine, null)//我们的构建函数，会帮我们处理好子向父的链接的
            //话说回来构建类里头不是注入状态机器了么
        {
            this.ctx = ctx;

            this.groundedState = new Grounded(machine, this, ctx);
            this.airborneState = new Airborne(machine, this, ctx);
        }

        //注意不要用成new了，那是隐藏的意思，和C++中的含义一致（触发不一致），不会导致多态行为
        protected override State GetInitialState() => groundedState;
        //protected override State GetTransition() => this.ctx.grounded ? null : airborneState;//接地则不变，非接地则滞空//就不该重写
    }


    public class Airborne : State
    {
        readonly PlayerContext ctx;
        //此状态暂时不需要子状态


        public Airborne(StateMachine machine, State parent, PlayerContext ctx) : base(machine, parent)
        {
            this.ctx = ctx;
        }

        protected override State GetTransition() => ctx.grounded ? ((PlayerRoot)parent).groundedState : null;//???这样是不是耦合了，而且“透明度”大大降低了


        protected override void OnEnter()
        {
            //TODO::在进入时要做的事情（比如动画切换）
        }
    }

    public class Grounded : State
    {
        readonly PlayerContext ctx;

        public readonly Idle idleState;
        public readonly Move moveState;

        public Grounded(StateMachine machine, State parent, PlayerContext ctx) : base(machine, parent)
        {
            this.ctx= ctx;

            this.idleState = new Idle(machine, this, ctx);
            this.moveState = new Move(machine, this, ctx);
        }


        protected override State GetInitialState() => this.idleState;

        //这个就复杂一些
        protected override State GetTransition() {
            if (ctx.jumpPressed)//切空情况
            {
                var rb = ctx.rb;

                ctx.jumpPressed = false;
                if (rb != null)
                {
                    {
                        //速度调整
                        var v = rb.linearVelocity;
                        v.y = ctx.jumpSpeed;
                        //速度传回
                        rb.linearVelocity = v;
                    }

                }

                return ((PlayerRoot)parent).airborneState;
            }

            return ctx.grounded ? null : ((PlayerRoot)parent).airborneState;
        }
    }


    public class Idle : State
    {
        readonly PlayerContext ctx;

        public Idle(StateMachine machine, State parent, PlayerContext ctx) : base(machine, parent)
        {
            this.ctx= ctx;
        }

        protected override State GetTransition()
        {
            return (Mathf.Abs(ctx.move.x) > 0.01f) ? ((Grounded)parent).moveState : null;
        }

        protected override void OnEnter()
        {
            ctx.velocity.x = 0;
            //为什么有时候直操组件，有时候又像只是给建议一样
        }
    }


    public class Move : State
    {
        readonly PlayerContext ctx;

        public Move(StateMachine machine, State parent, PlayerContext ctx) : base(machine, parent)
        {
            this.ctx = ctx;
        }

        protected override State GetTransition()
        {
            return (Mathf.Abs(ctx.move.x) <= 0.01f) ? ((Grounded)parent).idleState : null;
        }

        protected override void OnUpdate(float deltaTime)
        {
            var targetSpeed = ctx.move.x * ctx.moveSpeed;
            ctx.velocity.x = Mathf.MoveTowards(ctx.velocity.x, targetSpeed, ctx.accel * deltaTime);
        }
    }

}

