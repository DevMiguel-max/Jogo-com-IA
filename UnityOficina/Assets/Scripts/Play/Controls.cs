using UnityEngine;

namespace Oficina
{
    public partial class Game
    {
        int stickFinger=-1,lookFinger=-1;
        float magnification=1;
        bool jump;
        Vector2 cursor,stick,move;
        Vector2 Pad => new Vector2(s.LeftHanded&&!Placing?1135:145,558);

        static float Layout(out Vector2 offset)
        {
            var a=Screen.safeArea;
            float k=Mathf.Max(.01f,Mathf.Min(a.width/1280,a.height/720));
            offset=new Vector2(a.center.x-640*k,Screen.height-a.center.y-360*k);
            return k;
        }

        void ResetInput(){
            stickFinger=lookFinger=-1;stick=move=Vector2.zero;jump=false;
            cursor=cam.pixelRect.center;
        }

        void HandleInput(float dt)
        {
            float k=Layout(out var offset);
            Vector2 Logical(Vector2 px)=>(new Vector2(px.x,Screen.height-px.y)-offset)/k;
            Vector2 delta=Vector2.zero;
            int fingers=0;
            Touch first=default;
            for(int i=0;i<Input.touchCount;i++){
                var t=Input.GetTouch(i);
                int id=t.fingerId;
                var pos=Logical(t.position);
                if(t.phase==TouchPhase.Canceled||t.phase==TouchPhase.Ended){
                    if(id==stickFinger){stickFinger=-1;stick=Vector2.zero;}
                    if(id==lookFinger)lookFinger=-1;
                    continue;
                }
                if(t.phase==TouchPhase.Began){
                    if(!Placing&&HudAction(pos)){if(panel!="")return;continue;}
                    if(!zoom&&stickFinger<0&&Vector2.Distance(pos,Pad)<s.Stick+35)stickFinger=id;
                    else if(lookFinger<0&&pos.y>95&&(!Placing||pos.x<945)){
                        lookFinger=id;
                        if(zoom)PickMeter(t.position);
                    }
                }
                if(id==stickFinger){
                    var d=Vector2.ClampMagnitude((pos-Pad)/s.Stick,1);
                    stick=new Vector2(d.x,-d.y);continue;
                }
                if(pos.y<100 || (Placing&&pos.x>=945))continue;
                if(++fingers==1)first=t;
                else if(fingers==2){
                    var dist=first.position-t.position;
                    magnification+= (dist.magnitude-(dist-first.deltaPosition+t.deltaPosition).magnitude)/k*.003f;
                }
                if(id==lookFinger){
                    if(Placing)cursor=t.position;
                    else if(t.phase==TouchPhase.Moved)delta=t.deltaPosition/k;
                }
            }
            var mouse=(Vector2)Input.mousePosition;
            var loc=Logical(mouse);
            if(Input.touchCount==0){
                if(Input.GetMouseButtonDown(0)&&!Placing&&!HudAction(loc)&&zoom)PickMeter(mouse);
                if(panel!="")return;
                if(Placing&&Input.GetMouseButton(0)&&loc.x<945)cursor=mouse;
                if(Input.GetMouseButtonDown(1))previousMouse=mouse;
                if(Input.GetMouseButton(1))delta=(mouse-previousMouse)/k;
                previousMouse=mouse;
                magnification+=Input.mouseScrollDelta.y*.09f;
            }
            magnification=Mathf.Clamp(magnification,.8f,2.6f);
            if(zoom)return;
            if(fingers<2){
                s.Yaw=(s.Yaw+delta.x*.18f*s.Sensitivity)%360;
                s.Pitch=Mathf.Clamp(s.Pitch-delta.y*.18f*s.Sensitivity*(s.Inverted?-1:1),-82,86);
            }
            int K(KeyCode key)=>Input.GetKey(key)?1:0;
            move=Vector2.ClampMagnitude(stick+new Vector2(K(KeyCode.D)-K(KeyCode.A),K(KeyCode.W)-K(KeyCode.S)),1);
            if(Input.GetKeyDown(KeyCode.Space))jump=true;
            if(Input.GetKeyDown(KeyCode.E))Act();
            else if(Placing){if(Input.GetKeyDown(KeyCode.R))RotatePlacement(1);}
            else if(Input.GetKeyDown(KeyCode.F))UseTool();
            else if(Input.GetKeyDown(KeyCode.V))s.Third=!s.Third;
            else if(Input.GetKeyDown(KeyCode.I))Open("bag");
            else for(int i=0;i<4;i++)if(Input.GetKeyDown(KeyCode.Alpha1+i))Equip(s.Shortcuts[i]);
        }
        Vector2 previousMouse;

        void Walk(float dt)
        {
            var t=player.transform;t.rotation=Quaternion.Euler(0,s.Yaw,0);
            if(player.isGrounded)fall=jump?5.2f:-1;
            jump=false;
            fall=Mathf.Max(-32,fall-15*dt);
            var velocity=t.rotation*new Vector3(move.x,0,move.y)*(s.Food<10?2.05f:3.5f);
            var flags=player.Move((velocity+Vector3.up*fall)*dt);
            if((flags&CollisionFlags.Above)!=0)fall=Mathf.Min(0,fall);
            if((flags&CollisionFlags.Below)!=0&&fall< -9)s.Hp-=(-fall-9)*3;
            s.Pos=t.position.D();
        }

        void Look()
        {
            if(s.Find(watched)==null){zoom=false;watched=0;}
            var eye=player.transform.position+Vector3.up*1.59f;
            var rot=Quaternion.Euler(s.Pitch,s.Yaw,0);
            cam.orthographic=zoom;
            cam.fieldOfView=66/magnification;
            if(zoom){
                var area=new Bounds(s.Find(watched).Pos.U(),Vector3.one*.3f);
                foreach(var id in scope){
                    var p=s.Find(id);
                    if(p!=null)area.Encapsulate(new Bounds(p.Pos.U(),p.Size.U()));
                }
                cam.orthographicSize=Mathf.Max(.24f,area.extents.magnitude*1.3f)/magnification;
                rot=Quaternion.Euler(76,0,0);
                eye=area.center-rot*Vector3.forward*Mathf.Min(1.12f,area.extents.y+.52f);
            }else if(s.Third){
                var back=rot*new Vector3(.55f,.36f,-2.3f);
                if(Physics.SphereCast(eye,.13f,back.normalized,out var hit,back.magnitude,Solid))
                    back=back.normalized*Mathf.Max(0,hit.distance-.04f);
                eye+=back;
            }
            cam.transform.SetPositionAndRotation(eye,rot);
            avatar.SetActive(s.Third&&!zoom&&Vector3.Distance(player.transform.position+Vector3.up*1.59f,eye)>.55f);
            if(hand!=s.Tool){
                if(held)Destroy(held);
                hand=s.Tool;held=string.IsNullOrEmpty(hand)?null:Tool(cam.transform,hand);
            }
            swing=Mathf.Max(0,swing-Time.deltaTime);
            if(!held)return;
            held.SetActive(!s.Third&&!zoom&&!Placing);
            float phase=s.ReducedMotion?0:Mathf.Sin(swing*7.85f);
            held.transform.localPosition=new Vector3(.29f-.14f*phase,-.185f,.49f+.18f*phase)*Mathf.Min(1,1/magnification);
            held.transform.localRotation=Quaternion.Euler(5+phase*30,-23,-14);
        }

        void Aim()
        {
            target="";focus=0;
            if(zoom||Placing)return;
            var ray=cam.ViewportPointToRay(new Vector3(.5f,.5f));
            if(!Physics.Raycast(ray,out var hit,6,Solid)||
                Vector3.Distance(hit.point,s.Pos.U()+Vector3.up*1.55f)>3.5f)return;
            var tag=hit.collider.GetComponentInParent<Interact>();
            if(tag){target=tag.Action;focus=tag.Id;}
        }
        void Monitor(int id)
        {
            watched=id;scope.Clear();actuator=0;
            foreach(var p in s.Group(id))if(Circuit.IsModule(p.Item)){
                scope.Add(p.Id);
                if(actuator==0&&(p.Item=="Interruptor"||p.Item=="Botão"||p.Item=="LDR"||p.Item=="Reostato"))actuator=p.Id;
            }
            if(scope.Count==0)watched=0;
        }
        void PickMeter(Vector2 xy)
        {
            if(Physics.Raycast(cam.ScreenPointToRay(xy),out var hit,4,1<<8)){
                int id=PieceId(hit.collider);
                if(scope.Contains(id))Monitor(id);
            }
        }

        static readonly Vector3[] Shots={
            new Vector3(5,2.8f,-14),new Vector3(5.7f,2.4f,-3.3f),new Vector3(-.65f,1.68f,2.48f),
            new Vector3(-5.5f,1.65f,-1.25f),new Vector3(5.4f,2.54f,-9.5f),new Vector3(11.8f,1.84f,-1.65f)};
        static readonly Vector3[] Subjects={
            new Vector3(-1,1.55f,-5),new Vector3(1.25f,1.18f,1.4f),new Vector3(.1f,1.4f,5),
            new Vector3(-8.4f,1,1.4f),new Vector3(10,1.6f,-17),new Vector3(12,1.45f,3.4f)};
        static readonly string[] Captions={
            "A casa da minha tia ficou para mim. E a chave da oficina também.",
            "Ela consertava quase tudo. O que sobrava virava outra coisa.",
            "Na bancada, deixou as ferramentas e um caderno de ideias.",
            "Tem material no depósito para começar hoje.",
            "Os vizinhos têm pedidos. Eu escolho o que fazer primeiro."};
        void RestartTour(){ending=false;tour=0;zoom=false;ResetInput();TourTick(0);}
        void Finale(){RestartTour();ending=true;OnBuildingChanged();TourTick(0);}
        void EndTour(){tour=-1;s.Intro=true;ending=false;ResetInput();Look();}
        int Shot=>ending?5:Mathf.Min(4,(int)(tour/4));
        void TourTick(float dt){
            tour+=dt;if(tour>=(ending?7:20)){EndTour();return;}
            avatar.SetActive(false);if(held)held.SetActive(false);
            cam.orthographic=false;cam.fieldOfView=63;
            cam.transform.position=Shots[Shot]+Vector3.right*(s.ReducedMotion?0:tour%4*.055f);
            cam.transform.LookAt(Subjects[Shot]);TickWorld(dt);
        }
    }
}
