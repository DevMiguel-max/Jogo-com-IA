using UnityEngine;

namespace Oficina
{
    public partial class Game
    {
        GUIStyle hudStyle;
        const string Ink="0D2836EB", Amber="FFBC55", Mint="8DF3CB";
        void Badge(Rect r,string label,string bg=Ink,int size=21){
            FillMenu(r,s.HighContrast&&bg==Ink?"04111B":bg);
            hudStyle.fontSize=size+(s.LargeText?3:0);
            hudStyle.normal.textColor=bg==Amber||bg==Mint?MenuColor("122C36"):Color.white;
            GUI.Label(r,label,hudStyle);
        }
        void Bar(float y,string label,double value,string tint){
            Badge(new Rect(16,y,112,35),label,Ink,17);
            FillMenu(new Rect(128,y,157,35),Ink);
            FillMenu(new Rect(130,y+12,145,11),"304B57");
            FillMenu(new Rect(130,y+12,145*Mathf.Clamp01((float)value/100),11),tint);
        }

        // Touch actions are hit-tested independently of IMGUI's single mouse pointer.
        bool HudAction(Vector2 pos,bool render=false)
        {
            bool Key(float x,float y,float w,float h,string name,string tint=Ink,int size=21){
                var rect=new Rect(x,y,w,h);
                if(render)Badge(rect,name,tint,size);
                return !render&&rect.Contains(pos);
            }
            if(watched!=0&&s.Find(watched) is Part part){
                if(render&&readings.TryGetValue(watched,out var reading))
                    Badge(new Rect(310,110,660,56),$"{part.Item}   {reading.V:0.00} V   {reading.Ma:0.0} mA    {reading.Status}",Ink,18);
                if(Key(310,170,150,57,"Próxima")){
                    scope.RemoveAll(id=>s.Find(id)==null);
                    watched=scope[(scope.IndexOf(watched)+1)%scope.Count];return true;
                }
                if(Key(466,170,160,57,zoom?"Voltar":"Ampliar",Mint)){zoom=!zoom;ResetInput();return true;}
                if(s.Find(actuator) is Part control&&Key(632,170,215,57,control.Item,Amber)){
                    if(control.Item=="LDR"||control.Item=="Reostato")
                        SetLevel(actuator,control.Setting>=1?0:control.Setting+.25);
                    else Toggle(actuator);
                    return true;
                }
                if(Key(853,170,117,57,"Fechar")){watched=0;zoom=false;return true;}
            }
            if(zoom)return false;
            if(Key(800,15,157,72,"Caderno")){Open("story");return true;}
            if(Key(964,15,163,72,"Mochila",Mint)){Open("bag");return true;}
            if(Key(1134,15,129,72,"Menu")){Open("menu");return true;}
            float x=s.LeftHanded?20:975;
            if(Key(x,457,139,69,s.Third?"1ª pessoa":"3ª pessoa")){s.Third=!s.Third;return true;}
            if(Key(x+146,457,139,69,"Pular")){jump=true;return true;}
            if(Key(x,534,285,83,focus>0?"Inspecionar":target.Length>0?"Interagir":"Examinar",Amber)){Act();return true;}
            if(Key(x,625,285,76, string.IsNullOrEmpty(s.Tool)?"Mãos livres":s.Tool,Mint)){
                if(string.IsNullOrEmpty(s.Tool))Open("bag");else UseTool();return true;
            }
            for(int i=0;i<4;i++)
                if(Key(319+162*i,625,156,76,s.Shortcuts[i],s.Shortcuts[i]==s.Tool?Amber:Ink,17)){Equip(s.Shortcuts[i]);return true;}
            return false;
        }

        void DrawHud(){
            Bar(15,"Saúde",s.Hp,"F07951");Bar(51,"Saciedade",s.Food,Mint);
            int m=(int)(s.Clock%1440);
            Badge(new Rect(292,15,180,71),"$ "+s.Cash.ToString("N0"),Ink,24);
            Badge(new Rect(479,15,238,71),$"{m/60:00}h{m%60:00}   {Weather}",Ink,19);
            if(!zoom){
                var c=Pad;float r=s.Stick;
                FillMenu(new Rect(c.x-r,c.y-r,2*r,2*r),"122A3888");
                FillMenu(new Rect(c.x-1,c.y-r,2,2*r),"FFFFFF44");
                FillMenu(new Rect(c.x-r,c.y-1,2*r,2),"FFFFFF44");
                FillMenu(new Rect(c.x+stick.x*r-28,c.y-stick.y*r-28,56,56),"BFFFE7CD");
            }
            if(Placing){DrawPlacement();return;}
            HudAction(default,true);
            if(zoom)return;
            var aim=(Vector2)cam.pixelRect.center;
            float k=Layout(out var origin);
            var cross=(new Vector2(aim.x,Screen.height-aim.y)-origin)/k;
            FillMenu(new Rect(cross.x-5,cross.y-5,10,10),Ink);
            FillMenu(new Rect(cross.x-3,cross.y-3,6,6),"FFFFFF");
            var piece=s.Find(focus);
            string label=piece==null?target:$"{piece.Item}   #{focus}   •   {piece.Kg:0.##} kg";
            if(label.Length!=0)Badge(new Rect(396,405,488,54),label.Replace("Predial/",""),Ink,20);
            string hint=pin!=0?"Borne marcado   #"+pin:mark!=0?"Referência   #"+mark:Story.Get(s.Tracked)?.Name;
            if(!string.IsNullOrEmpty(hint))Badge(new Rect(319,562,642,52),hint);
        }

        void OnGUI(){
            if(!ready)return;
            if(hudStyle==null)hudStyle=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontStyle=FontStyle.Bold,wordWrap=true};
            float k=Layout(out var offset);
            var old=GUI.matrix;
            GUI.matrix=Matrix4x4.TRS(offset,Quaternion.identity,Vector3.one*k);
            if(tour>=0){
                Badge(new Rect(44,48,365,70),ending?"A quinta cadeira":"Oficina 07    /    A chegada",Amber);
                Badge(new Rect(44,566,946,106),ending?Story.Endings[s.Ending-1]:Captions[Shot],Ink,24);
                hudStyle.fontSize=22;hudStyle.normal.textColor=Color.white;
                var skip=new Rect(1004,566,226,106);FillMenu(skip,Ink);
                if(GUI.Button(skip,"Ir à oficina",hudStyle))EndTour();
            }else if(panel!="")DrawMenu();
            else DrawHud();
            if(notice>0&&Event.current.type==EventType.Repaint)
                Badge(new Rect(262,panel==""?474:608,756,76),message,Amber,20);
            GUI.matrix=old;
        }
    }
}
