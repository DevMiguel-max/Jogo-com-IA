using System.Collections.Generic;
using UnityEngine;

namespace Oficina
{
    public partial class Game
    {
        const int WorkMask = (1<<8) | 1;
        readonly HashSet<int> ignoredIds = new HashSet<int>();
        readonly List<Renderer> previewFaces = new List<Renderer>();
        readonly Collider[] blockers = new Collider[64];
        readonly RaycastHit[] rayHits = new RaycastHit[96];
        Transform preview;
        Plan pending;
        int moveId, stockIndex;
        Quaternion turn;
        Vector3 nudge;
        float grid=.05f, degrees=90;
        bool snapFace=true, clear, surface;
        Vector2 lastPixel;
        bool Placing => pending!=null;

        void StartOffcut(int index)
        {
            if(index>=0 && index<s.Offcuts.Count) StartItem(s.Offcuts[index].Item,0,index);
        }
        void StartItem(string item,int moving=0,int offcut=-1)
        {
            if(moving>0)
            {
                if(s.Find(moving)!=null) BeginPreview(Workshop.MakePlan(s,moving,item),moving,-1);
                return;
            }
            if(offcut>=s.Offcuts.Count || !Catalog.Items.TryGetValue(item,out var spec) || spec.Size.Length<=0) return;
            var p=offcut<0?Catalog.Make(item):s.Offcuts[offcut].Copy();
            p.Pos=default;
            p.Id=1;
            var plan=new Plan{Name=item};
            plan.Parts.Add(p);
            plan.Needs=Workshop.Needs(plan);
            BeginPreview(plan,0,offcut);
        }
        void StartPlan(Plan plan)=>BeginPreview(plan,0,-1);
        void BeginPreview(Plan plan,int moving,int offcut)
        {
            if(plan==null || plan.Parts.Count==0) return;
            if(moving==0 && offcut<0)
                foreach(var need in plan.Needs)
                    if(s.Count(need.Item)<need.Count){Msg($"Falta {need.Item} • precisa de {need.Count}");return;}
            CancelPlacement();
            Close(); zoom=false;
            pending=plan; moveId=moving; stockIndex=offcut;
            turn=Quaternion.identity; nudge=Vector3.zero;
            preview=Art.Node(null,"Posicionamento",Vector3.zero).transform;
            preview.gameObject.layer=2;
            foreach(var part in plan.Parts)
            {
                if(moving>0) ignoredIds.Add(part.Id);
                var piece=Art.Box(preview,part.Pos.U(),part.Size.U(),"53e9c297");
                piece.layer=2;
                piece.transform.localRotation=Quaternion.Euler(part.Rot.U());
                var face=piece.GetComponent<Renderer>();
                face.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                previewFaces.Add(face);
            }
            UpdatePlacement(cam.pixelRect.center);
        }

        void CancelPlacement()
        {
            pending=null; clear=false; surface=false;
            if(preview){preview.gameObject.SetActive(false);Destroy(preview.gameObject);}
            previewFaces.Clear();
            ignoredIds.Clear();
        }
        static int PieceId(Collider c)
        {
            var tag=c.GetComponentInParent<Interact>();
            return tag?tag.Id:0;
        }

        // A consulta não inclui a prévia. Um buffer cheio bloqueia por segurança.
        bool SpaceFor(Vector3 pos,Quaternion rotation,V size)
        {
            var half=size.U()*.4925f;
            int count=Physics.OverlapBoxNonAlloc(pos,half,blockers,rotation,WorkMask,QueryTriggerInteraction.Ignore);
            if(count==blockers.Length) return false;
            for(int i=0;i<count;i++)
                if(!ignoredIds.Contains(PieceId(blockers[i]))) return false;
            // O controlador e a prévia usam camada 2. Testa a cápsula do jogador
            // contra a caixa no referencial da peça sem aceitar colisores decorativos.
            var inv=Quaternion.Inverse(rotation);
            var center=inv*(player.transform.TransformPoint(player.center)-pos);
            var path=inv*Vector3.up*Mathf.Max(0,player.height*.5f-player.radius);
            float lo=-1,hi=1;
            float Gap(float at)
            {
                var p=center+path*at;
                return (p-new Vector3(Mathf.Clamp(p.x,-half.x,half.x),Mathf.Clamp(p.y,-half.y,half.y),
                    Mathf.Clamp(p.z,-half.z,half.z))).sqrMagnitude;
            }
            // Distância convexa entre o eixo da cápsula e o ponto mais próximo da caixa.
            for(int i=0;i<13;i++)
            {
                float k=(hi-lo)/3f;
                if(Gap(lo+k)<Gap(hi-k))hi-=k; else lo+=k;
            }
            return Gap((lo+hi)*.5f)>player.radius*player.radius;
        }

        void UpdatePlacement(Vector2 screenPixel)
        {
            if(!Placing)return;
            lastPixel=screenPixel;
            var ray=cam.ScreenPointToRay(screenPixel);
            int count=Physics.RaycastNonAlloc(ray,rayHits,7,WorkMask,QueryTriggerInteraction.Ignore);
            var hit=new RaycastHit();
            float distance=float.MaxValue;
            surface=false;
            for(int i=0;i<count;i++)
            {
                var candidate=rayHits[i];
                if(candidate.distance>=distance || ignoredIds.Contains(PieceId(candidate.collider)))continue;
                hit=candidate;distance=hit.distance;surface=true;
            }
            var eye=player.transform.position+Vector3.up*1.62f;
            surface=surface && (hit.point-eye).sqrMagnitude<=3.15f*3.15f;
            clear=false;
            preview.gameObject.SetActive(surface);
            if(!surface)return;

            var point=hit.point;
            var anchor=s.Find(PieceId(hit.collider));
            if(snapFace && anchor!=null)
            {
                var q=Quaternion.Euler(anchor.Rot.U());
                var local=Quaternion.Inverse(q)*(point-anchor.Pos.U());
                for(int i=0;i<3;i++)
                    if(Mathf.Abs(local[i])<anchor.Size.U()[i]*.26f)local[i]=0;
                point=anchor.Pos.U()+q*local;
            }
            else if(grid>0)
            {
                for(int i=0;i<3;i++)point[i]=Mathf.Round(point[i]/grid)*grid;
            }
            point=hit.point+Vector3.ProjectOnPlane(point-hit.point,hit.normal);
            // A face de suporte deve sustentar a peça mais baixa de todo o conjunto.
            float lift=float.MinValue;
            foreach(var part in pending.Parts)
            {
                var normal=Quaternion.Inverse(turn*Quaternion.Euler(part.Rot.U()))*hit.normal;
                var d=part.Size;
                float span=(Mathf.Abs(normal.x)*d.X+Mathf.Abs(normal.y)*d.Y+Mathf.Abs(normal.z)*d.Z)*.5f;
                lift=Mathf.Max(lift,span-Vector3.Dot(turn*part.Pos.U(),hit.normal));
            }
            var origin=point+hit.normal*(lift+.002f)+nudge;
            preview.SetPositionAndRotation(origin,turn);
            clear=(origin-eye).sqrMagnitude<16;
            foreach(var part in pending.Parts)
            {
                if(!clear)break;
                clear=SpaceFor(origin+turn*part.Pos.U(),turn*Quaternion.Euler(part.Rot.U()),part.Size);
            }
            var paint=Art.Paint(clear?"53e9c297":"ec5038ad");
            foreach(var face in previewFaces)face.sharedMaterial=paint;
        }

        void ConfirmPlacement()
        {
            if(!Placing)return;
            UpdatePlacement(lastPixel);
            if(!clear){Msg("Escolha uma superfície livre ao alcance");return;}
            int id=moveId>0?moveId:s.Next;
            var origin=preview.position;
            if(moveId>0)
            {
                foreach(var part in pending.Parts)
                    if(s.Find(part.Id)==null){CancelPlacement();return;}
                foreach(var part in pending.Parts)
                {
                    var current=s.Find(part.Id);
                    current.Pos=(origin+turn*part.Pos.U()).D();
                    current.Rot=(turn*Quaternion.Euler(part.Rot.U())).eulerAngles.D();
                }
            }
            else if(stockIndex>=0)
            {
                if(stockIndex>=s.Offcuts.Count){CancelPlacement();return;}
                var p=s.Offcuts[stockIndex];
                s.Offcuts.RemoveAt(stockIndex);
                p.Pos=origin.D();p.Id=s.Next++;
                p.Rot=(turn*Quaternion.Euler(p.Rot.U())).eulerAngles.D();
                s.Parts.Add(p);
            }
            else if(!Workshop.Place(s,pending,origin.D(),turn.eulerAngles.D()))
            {Msg("Confira o estoque do projeto");return;}
            bool watch=pending.Parts.Count>1 && Circuit.IsModule(s.Find(id).Item);
            CancelPlacement();
            Refresh();
            Sound("colocar");
            if(watch)Monitor(id);
        }

        void Settle(int id)
        {
            CancelPlacement();
            var parts=s.Group(id);
            foreach(var p in parts)ignoredIds.Add(p.Id);
            float drop=float.MaxValue;
            foreach(var p in parts)
            {
                var rotation=Quaternion.Euler(p.Rot.U());
                var half=p.Size.U()*.5f;
                var inset=Vector3.Min(half*.05f,Vector3.one*.0005f);
                int n=Physics.BoxCastNonAlloc(p.Pos.U(),half-inset,Vector3.down,rayHits,rotation,30,WorkMask,QueryTriggerInteraction.Ignore);
                if(n==rayHits.Length){drop=0;break;}
                for(int i=0;i<n;i++)
                    if(!ignoredIds.Contains(PieceId(rayHits[i].collider)))drop=Mathf.Min(drop,rayHits[i].distance);
            }
            ignoredIds.Clear();
            if(drop==float.MaxValue || drop<.003f){Msg("Sem deslocamento livre");return;}
            foreach(var p in parts)p.Pos-=new V(0,drop-.003f,0);
            Refresh();Sound("colocar");
        }
        void Joint(int id)
        {
            CancelPlacement();
            var pivot=s.Find(id);
            if(pivot==null)return;
            int moving=0;
            foreach(var l in s.Links)
                if(l.Type!="Fio" && (l.A==id||l.B==id))moving=l.A==id?l.B:l.A;
            if(moving==0){Msg("Una uma peça à articulação");return;}
            var branch=new List<int>{moving};
            ignoredIds.Add(id);ignoredIds.Add(moving);
            for(int i=0;i<branch.Count;i++)
                foreach(var l in s.Links)
                {
                    int j=l.A==branch[i]?l.B:l.B==branch[i]?l.A:0;
                    if(j>0 && ignoredIds.Add(j))branch.Add(j);
                }
            var q=Quaternion.AngleAxis(90,Quaternion.Euler(pivot.Rot.U())*Vector3.up);
            foreach(int key in branch)
            {
                var p=s.Find(key);
                if(!SpaceFor(pivot.Pos.U()+q*(p.Pos-pivot.Pos).U(),q*Quaternion.Euler(p.Rot.U()),p.Size))
                {ignoredIds.Clear();Msg("Giro bloqueado");return;}
            }
            foreach(int key in branch)
            {
                var p=s.Find(key);
                p.Pos=pivot.Pos+(q*(p.Pos-pivot.Pos).U()).D();
                p.Rot=(q*Quaternion.Euler(p.Rot.U())).eulerAngles.D();
            }
            ignoredIds.Clear();Refresh();Sound("giro");
        }

        void RotatePlacement(int axis)
        {
            if(!Placing)return;
            turn=Quaternion.AngleAxis(degrees,axis==0?Vector3.right:axis==1?Vector3.up:Vector3.forward)*turn;
            UpdatePlacement(lastPixel);
        }

        void DrawPlacement()
        {
            if(!Placing)return;
            GUI.Box(new Rect(950,90,321,608),"");
            var style=new GUIStyle(GUI.skin.button){fontSize=s.LargeText?24:20};
            bool Key(int col,int row,string label,int cols=2)
            {
                float w=304f/cols;
                return GUI.Button(new Rect(960+w*col,100+row*65,w-5,60),label,style);
            }
            if(Key(0,0,clear?"Colocar":surface?"Ocupado":"Mire perto"))
            {ConfirmPlacement();return;}
            if(Key(1,0,"Cancelar")){CancelPlacement();return;}
            if(Key(0,1,grid==0?"Livre":$"Grade {grid*100:0} cm"))grid=grid>.02f?.01f:grid>0?0:.05f;
            if(Key(1,1,degrees+"°"))degrees=degrees==90?15:degrees==15?5:90;
            if(Key(0,2,snapFace?"Ímã ligado":"Ímã livre"))snapFace=!snapFace;
            if(Key(1,2,"Alinhar"))
            {
                var reference=s.Find(mark);
                if(reference==null)Msg("Marque uma referência para alinhar");
                else turn=Quaternion.Euler(reference.Rot.U())*Quaternion.Inverse(Quaternion.Euler(pending.Parts[0].Rot.U()));
            }
            for(int i=0;i<3;i++)
            {
                var axis="XYZ"[i];
                if(Key(i,3,"Girar "+axis,3))RotatePlacement(i);
                float step=Mathf.Max(grid,.005f);
                if(Key(0,4+i,axis+" −"))nudge[i]-=step;
                if(Key(1,4+i,axis+" +"))nudge[i]+=step;
            }
            if(Key(0,7,"Apoiar"))nudge.y=0;
            if(Key(1,7,"Zerar")){nudge=Vector3.zero;turn=Quaternion.identity;}
            GUI.Label(new Rect(960,622,302,59),$"{nudge.x*1000:0}   {nudge.y*1000:0}   {nudge.z*1000:0}  mm",
                new GUIStyle(GUI.skin.label){fontSize=21,alignment=TextAnchor.MiddleCenter});
        }
    }
}
