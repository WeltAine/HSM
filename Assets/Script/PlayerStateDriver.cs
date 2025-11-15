using System;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HSM 
{
    public class PlayerStateDriver : MonoBehaviour
    {
        public PlayerContext ctx = new PlayerContext();
        public Transform groundCheck;
        public float groundRadius = 0.2f;
        public LayerMask groundMask;
        public bool drawGizmos = true;

        string lastPath;

        Rigidbody rb;
        StateMachine machine;
        State root;


        private void Awake()
        {
            rb = gameObject.GetOrAddComponent<Rigidbody>();
            rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            
            ctx.rb = rb;
            ctx.anim = gameObject.GetComponentInChildren<Animator>();//如果有的话


            //TODO::初始化状态机
            Debug.Log("初始化状态机");
            root = new PlayerRoot(null, ctx);//我们在States.cs用构造函数创建了整个结构
            var builder = new StateMachineBuilder(root);
            machine = builder.Build();
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {
            //基于状态机的信息调整
            float x = 0f;

            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) x -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) x += 1f;

            ctx.move.x = Mathf.Clamp(x, -1, 1);

            ctx.jumpPressed = Keyboard.current.spaceKey.isPressed;

            ctx.grounded = Physics.CheckSphere(groundCheck.position, groundRadius, groundMask);


            machine.Tick(Time.deltaTime);


            
            var path = StatePath(machine.root.Leaf());

            if(path != lastPath)
            {
                Debug.Log($"State : {path}");//在地切空时你dagailv会看到多次状态切换，这是因为，整个上升过程有多个帧，其中前几帧，地面检测都为true，同时这几帧里空格也为按下，所以，会在地面与空中来回切换
                
                lastPath = path;
            }
            
        }


        //状态机与实际同步
        private void FixedUpdate()
        {
            //!!!???大部分时候我们都是在状态切换即GetTransition时写入ctx，然后在物理帧写入
            //目前对ctx的写入主要在PlayerStateDriver和GetTransition中
            //但令人疑惑的是为什么这里只写入了x轴向的速度，而y轴向的速度被单独写入了groundedState向airState的GetTransition中
            //???

            //如果情况允许，那就在fixupdate中统一更新rb，但是ctx中的设置目前完全由我们自己控制，其中最好不要涉及物理反馈控制量


            var v = rb.linearVelocity;
            v.x = ctx.velocity.x;
            rb.linearVelocity = v;

            ctx.velocity.x = rb.linearVelocity.x;
        }

        private void OnDrawGizmosSelected()
        {
            if (!drawGizmos || groundCheck == null) return;

            Gizmos.color = Color.white;
            Gizmos.DrawWireSphere(groundCheck.position, groundRadius);
        }


        static string StatePath(State s)
        {
            return string.Join(">", s.PathToRoot().Reverse().Select(n => n.GetType().Name));
        }
    }


    //核心与节点间流转状态
    [Serializable]
    public class PlayerContext
    {
        public Vector3 move;
        public Vector3 velocity;//速度
        public bool grounded;//是否接地
        public float moveSpeed = 6f;
        public float accel = 40f;
        public float jumpSpeed = 7f;
        public bool jumpPressed;
        public Animator anim;
        public Rigidbody rb;
    }

}

