using System.Collections.Generic;
using UnityEngine;

namespace Oficina
{
    public partial class Game
    {
        readonly Dictionary<string,AudioClip> samples = new Dictionary<string,AudioClip>();
        AudioSource effects, ambience, score, piezo, fan;

        void SetupSound()
        {
            if(!cam.GetComponent<AudioListener>()) cam.gameObject.AddComponent<AudioListener>();
            effects = gameObject.AddComponent<AudioSource>();
            ambience = gameObject.AddComponent<AudioSource>();
            score = gameObject.AddComponent<AudioSource>();
            piezo = gameObject.AddComponent<AudioSource>();
            fan = gameObject.AddComponent<AudioSource>();
            samples["ui"]=Resources.Load<AudioClip>("Sound/click_001");
            samples["colocar"]=Resources.Load<AudioClip>("Sound/bong_001");
            foreach(var k in new[]{"casa","rua","chuva","oficina","som","alarme","rotor","cozinha","giro",
                "Serrote","Soldador","Ferro de solda","Martelo","Chave","Furadeira","Cortadora","Esmeril","Multímetro"})
                samples[k]=Wave(k);
        }

        static AudioClip Wave(string key)
        {
            const int hz=12000;
            int n=key=="som"?96000:key=="rua"||key=="chuva"?24000:6000;
            var data=new float[n];
            var rng=new System.Random(7);
            float[] notes={220,330,440,523,196,294,392,494,175,262,349,440,196,294,392,330};
            float slow=0;
            for(int i=0;i<n;i++)
            {
                float t=(float)i/hz, a=t*Mathf.PI*2;
                float noise=(float)rng.NextDouble()*2-1;
                slow=.92f*slow+.08f*noise;
                float Tone(float f)=>Mathf.Sin(a*f);
                float x;
                switch(key)
                {
                    case "som": x=Tone(notes[i/6000])*Mathf.Exp(-8*(t%.5f));break;
                    case "oficina": x=.12f*Tone(60)+slow;break;
                    case "casa": x=.06f*Tone(120)+slow*.5f;break;
                    case "chuva": x=slow+.22f*noise;break;
                    case "rua": x=slow+.19f*Mathf.Pow(Mathf.Max(0,Tone(3)),12)*Tone(1420);break;
                    case "alarme": x=Tone(1850);break;
                    case "rotor": x=.5f*Tone(110)+slow;break;
                    case "cozinha": x=slow+noise*.36f;break;
                    case "giro": x=slow+.24f*Tone(240);break;
                    case "Serrote": x=(noise+.3f*Tone(135))*Mathf.Abs(Tone(3));break;
                    case "Soldador": x=noise*(noise>.78f?.9f:.21f);break;
                    case "Ferro de solda": x=noise*.31f+.15f*Tone(820);break;
                    case "Multímetro": x=Tone(720)*Mathf.Exp(-10*t);break;
                    case "Chave": x=(Tone(940)+noise)*Mathf.Exp(-42*(t%.14f));break;
                    case "Cortadora": x=noise*.45f+.25f*Tone(1180);break;
                    case "Esmeril": x=noise*.31f+.33f*Tone(1600);break;
                    case "Furadeira": x=slow+.55f*Tone(200+t*440);break;
                    default:x=(Tone(124)+noise)*Mathf.Exp(-23*t);break;
                }
                data[i]=x*.5f*Mathf.Clamp01(Mathf.Min(i,n-i)/90f);
            }
            var clip=AudioClip.Create(key,n,1,hz,false);
            clip.SetData(data,0);
            return clip;
        }

        void Sound(string name)
        {
            if(!effects||!s.Sound||name==null)return;
            switch(name){
                case "Politriz":case "Lixadeira":name="Esmeril";break;
                case "Serra elétrica":name="Furadeira";break;
                case "Arco de serra":name="Serrote";break;
                case "Trena":case "Chave de boca":name="Chave";break;
            }
            if(!samples.TryGetValue(name,out var clip))clip=samples["Martelo"];
            if(clip)effects.PlayOneShot(clip,name=="ui"?.22f:.5f);
        }

        void TickSound()
        {
            void Loop(AudioSource src,string id,float volume){
                if(volume<=0){if(src.isPlaying)src.Stop();return;}
                src.volume=volume;
                if(src.clip!=samples[id])src.clip=samples[id];
                src.loop=true;
                if(!src.isPlaying)src.Play();
            }
            Vector3 pos=cam.transform.position;
            float buzz=0,motor=0;
            if(s.Sound&&panel==""&&readings!=null)
                foreach(var p in s.Parts)
                    if((p.Item=="Buzzer"||p.Item=="Motor")&&readings.TryGetValue(p.Id,out var r)&&r.Active){
                        float v=Mathf.Clamp01(1-Vector3.Distance(pos,p.Pos.U())/8);
                        if(p.Item=="Buzzer")buzz=Mathf.Max(buzz,v);
                        else motor=Mathf.Max(motor,v);
                    }
            bool inside=Mathf.Abs(pos.z)<6&&pos.x>-13&&pos.x<7;
            Loop(ambience,inside?(pos.x< -3?"casa":"oficina"):Weather=="Chuva"?"chuva":"rua",s.Sound?.21f:0);
            Loop(score,"som",s.Music?.09f:0);
            Loop(piezo,"alarme",buzz*.2f);
            Loop(fan,"rotor",motor*.21f);
        }
    }
}
