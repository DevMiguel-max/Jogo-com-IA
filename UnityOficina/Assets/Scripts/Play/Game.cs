using System;
using System.Collections.Generic;
using UnityEngine;

namespace Oficina
{
    public partial class Game : MonoBehaviour
    {
        State s;
        CharacterController player;
        Camera cam;
        GameObject avatar,held;
        string panel="",page="",target="",message="",hand="";
        int focus,mark,pin,pinSide,watched,actuator;
        float fall,autosave,notice,swing,tour=-1;
        bool ending,zoom,ready;
        readonly List<int> scope=new List<int>();
        const int Solid=1|(1<<8);

        void Start()
        {
            Application.targetFrameRate=60;
            Screen.orientation=ScreenOrientation.LandscapeLeft;
            Input.multiTouchEnabled=true;
            var cameraObject=new GameObject("Olhar",typeof(Camera),typeof(AudioListener));
            cameraObject.tag="MainCamera";
            cam=cameraObject.GetComponent<Camera>();
            cam.clearFlags=CameraClearFlags.SolidColor;cam.nearClipPlane=.025f;cam.farClipPlane=110;
            var obj=new GameObject("Pessoa");obj.layer=2;
            player=obj.AddComponent<CharacterController>();player.radius=.32f;player.height=1.78f;
            player.center=Vector3.up*.89f;player.stepOffset=.23f;player.skinWidth=.025f;
            avatar=Art.Node(obj.transform,"Avental",Vector3.zero);
            var t=avatar.transform;
            Art.Box(t,new Vector3(0,1.07f,0),new Vector3(.5f,.69f,.31f),"ac6432");
            Art.Ball(t,Vector3.up*1.59f,Vector3.one*.38f,"ba7852");
            Art.Cylinder(t,Vector3.up*1.73f,new Vector3(.425f,.15f,.42f),"233846");
            foreach(float x in new[]{-1f,1f}){
                Art.Box(t,new Vector3(x*.135f,.39f,0),new Vector3(.2f,.77f,.24f),"263848");
                Art.Box(t,new Vector3(x*.33f,1.04f,0),new Vector3(.15f,.66f,.19f),"734725");
            }
            SetupSound();
            var data=ReadSave();
            if(data==null){data=new State();Catalog.Fill(data);}
            s=data;BuildWorld();ApplyState(data);ready=true;
            if(!s.Intro)RestartTour();
        }

        void ApplyState(State value)
        {
            Close();CancelPlacement();s=value;mark=pin=focus=watched=0;zoom=false;tour=-1;
            hand=null;Refresh();Physics.SyncTransforms();Teleport(s.Pos);OnBuildingChanged();Look();
        }
        void Teleport(V pos)
        {
            player.enabled=false;
            Vector3 point=pos.U();
            for(int i=0;i<81;i++){
                float a=i*2.4f;
                var candidate=point+new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*(i*.045f);
                if(Math.Abs(candidate.x)>35.2||Math.Abs(candidate.z)>31.2||candidate.y>5||candidate.y<-.05f)continue;
                if(Physics.CheckCapsule(candidate+Vector3.up*.35f,candidate+Vector3.up*1.44f,.305f,Solid))continue;
                point=candidate;break;
            }
            if(Math.Abs(point.x)>35.2||Math.Abs(point.z)>31.2||point.y<-.05f||point.y>5)point=new Vector3(1,.1f,-2.1f);
            player.transform.position=point;s.Pos=point.D();fall=0;player.enabled=true;
        }
        void Open(string name){if(panel=="")ResetMenus();panel=name;page="";ResetInput();}
        void Close(){panel=page="";ResetInput();}
        void Msg(string text){message=text;notice=3.4f;}
        void Equip(string item){Msg(Workshop.Equip(s,item));Close();}
        void Act()
        {
            if(Placing){ConfirmPlacement();return;}
            if(focus>0&&s.Find(focus)!=null){chosen=focus;Open("part");return;}
            if(target.StartsWith("Predial/")){BuildingAct(target);return;}
            switch(target){
                case "Caderno":Open("story");break;
                case "Loja":Open("store");break;
                case "Armário":case "Depósito":Open("storage");break;
                case "Cozinha":Open("kitchen");break;
                case "Modelos":Open("plans");break;
                case "Eletrônica":Open("lab");break;
                case "Lia":case "Caio":case "Nina":case "Rui":npc=target;Open("job");break;
                case "Dormir":s.Clock+=1440-s.Clock%1440+420;s.Hp=100;s.Food=Math.Max(0,s.Food-6);Msg("Bom dia • saúde restaurada");break;
                case "Banho":case "Lavar":s.Hp=Math.Min(100,s.Hp+(target=="Banho"?8:2));s.Clock+=5;Msg("Higiene em dia");break;
                case "":Msg("Aproxime-se de uma peça ou bancada");break;
                default:
                    if(Catalog.Items.TryGetValue(target,out var spec)&&spec.Kind=="Ferramentas")Equip(target);
                    else {inventoryGroup=target=="Ferramentas"?"Ferramentas":target=="Metal"?"Metal":target=="Soldagem"?"Proteção":"Madeira";Open("bag");}
                    break;
            }
        }
        void UseTool()
        {
            var p=s.Find(focus);if(p==null){Msg("Mire na peça");return;}
            if(Circuit.IsModule(p.Item)){
                if(s.Tool=="Alicate"||s.Tool=="Ferro de solda"){chosen=focus;Open("part");return;}
                if(s.Tool=="Multímetro"){Close();Monitor(focus);Sound("teste");return;}
            }
            var old=p.Labor;var wear=State.Amount(s.Wear,s.Tool);
            var result=Workshop.Use(s,focus,mark,s.Tool,c=>!Physics.CheckBox(c.Pos.U(),c.Size.U()*.4925f,Quaternion.Euler(c.Rot.U()),1));
            Msg(result);
            if(old!=p.Labor||wear!=State.Amount(s.Wear,s.Tool)||s.Tool=="Trena"||s.Tool=="Multímetro"){
                swing=.4f;Sound(s.Tool);
                if(p.Heat>35||s.Tool=="Soldador")Sparks(p.Pos.U());
                Refresh();
            }
        }
        void Sparks(Vector3 at)
        {
            var fx=Art.Node(null,"Faíscas",at);
            var ps=fx.AddComponent<ParticleSystem>();ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var main=ps.main;main.loop=false;main.startColor=new Color(1,.55f,.08f);main.startSize=.025f;
            main.startLifetime=.35f;main.startSpeed=2;main.gravityModifier=1;
            var emission=ps.emission;emission.enabled=false;
            ps.GetComponent<Renderer>().sharedMaterial=Art.Paint("ffbe41");
            fx.transform.rotation=Quaternion.Euler(-90,0,0);ps.Emit(18);Destroy(fx,.7f);
        }
        void LinkPin(int id,int side)
        {
            Close();
            if(pin==0||s.Find(pin)==null){pin=id;pinSide=side;Msg("Borne marcado • escolha o destino");return;}
            var count=s.Links.Count;
            Msg(Workshop.Wire(s,pin,pinSide,id,side));pin=0;
            if(count!=s.Links.Count){Sound("estanho");Refresh();Monitor(id);}
        }
        void SetLevel(int id,double level){var p=s.Find(id);if(p==null)return;p.Setting=Math.Max(0,Math.Min(1,level));ReadMeters();Close();Monitor(id);}
        void Toggle(int id){
            var p=s.Find(id);if(p==null)return;
            p.On=p.Item=="Botão"||!p.On;if(p.Item=="Botão")p.Pulse=1;
            Sound("ui");ReadMeters();Close();if(!scope.Contains(id)||watched==0)Monitor(id);
            foreach(int key in scope)
                if(readings.TryGetValue(key,out var m)&&m.Status!=null&&m.Status.StartsWith("Curto")){
                    if(!s.Gear.Contains("Luvas"))s.Hp=Math.Max(1,s.Hp-4);Msg(m.Status);break;
                }
        }
        void Back(){
            if(tour>=0){EndTour();return;}
            if(panel!=""){MenuBack();return;}
            if(Placing){CancelPlacement();return;}
            if(zoom){zoom=false;Look();return;}
            Open("menu");
        }
        void Update()
        {
            if(!ready)return;
            float dt=Mathf.Min(.1f,Time.deltaTime);
            notice-=dt;TickSound();
            if(Input.GetKeyDown(KeyCode.Escape)){Back();return;}
            if(panel!="")return;
            if(tour>=0){TourTick(dt);return;}
            HandleInput(dt);
            if(panel!="")return;
            if(!zoom)Walk(dt);
            Look();Aim();
            if(Placing)UpdatePlacement(cursor);
            TickParts(dt);TickWorld(dt);s.Grid.Tick(s,dt);TickBuildingView();
            s.Clock+=dt*1.65;s.Food=Math.Max(0,s.Food-dt*.055);
            if(!s.Gear.Contains("Avental"))foreach(var p in s.Parts)
                if(p.Heat>70&&(p.Pos-s.Pos).Length<1.25f){s.Hp-=dt*1.35;break;}
            if(s.Hp<=0||s.Pos.Y< -4){s.Hp=60;Teleport(new V(-8,.1f,3.8f));Msg("De volta ao quarto");}
            autosave+=dt;if(autosave>=45){autosave=0;if(!Persist(s))Msg("Não foi possível salvar");}
        }
        void OnApplicationPause(bool pause){if(ready&&pause){ResetInput();Persist(s);}}
        void OnApplicationFocus(bool focusNow){if(ready&&!focusNow){ResetInput();Persist(s);}}
        void OnApplicationQuit(){if(ready)Persist(s);}
        void Quit(){if(Persist(s)){ready=false;Application.Quit();}else Msg("Falha ao salvar");}
    }
}
