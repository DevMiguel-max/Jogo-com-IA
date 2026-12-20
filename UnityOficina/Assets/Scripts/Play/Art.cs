using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
namespace Oficina
{
    public static class Art
    {
        public static Vector3 U(this V v)=>new Vector3(v.X,v.Y,v.Z);
        public static V D(this Vector3 v)=>new V(v.x,v.y,v.z);
        static readonly Dictionary<string,Material> mats=new Dictionary<string,Material>();
        static readonly Dictionary<string,Mesh> models=new Dictionary<string,Mesh>();
        static readonly Dictionary<string,string> textures=new Dictionary<string,string>{
            {"cf8953","wood"},{"8b5132","wood"},{"a09f94","concrete_floor_02"},{"515d64","asphalt_02"},
            {"72975c","aerial_grass_rock"},{"aa8762","laminate_floor_02"},{"e6dfc9","plastered_wall_02"},
            {"da9450","plywood"},{"dbad75","plywood"},{"b58759","plywood"},{"edb974","plywood"},
            {"af6338","plywood"},{"f0c18b","plywood"},{"c5864b","plywood"}
        };
        public static GameObject Node(Transform parent,string name,Vector3 pos){
            var o=new GameObject(name);o.transform.SetParent(parent,false);o.transform.localPosition=pos;return o;
        }
        public static Material Paint(string hex){
            if(mats.TryGetValue(hex,out var mat))return mat;
            if(!ColorUtility.TryParseHtmlString("#"+hex.TrimStart('#'),out var c)) c=Color.white;
            if(hex=="94d9e0") c.a=.21f;
            mat=new Material(Resources.Load<Material>("Standard")){color=c};
            mat.SetFloat("_Glossiness",.14f);
            if(textures.TryGetValue(hex,out string map)){
                mat.mainTexture=Resources.Load<Texture2D>("Surface/"+map);
                mat.color=Color.Lerp(c,Color.white,.69f);
            }
            if(hex=="a6bbc0"||hex=="65767b"||hex=="43525a"||hex=="b3c5cf") {
                mat.SetFloat("_Metallic",.36f);mat.SetFloat("_Glossiness",.48f);
            }
            if(c.a<1){
                mat.SetOverrideTag("RenderType","Transparent");mat.SetFloat("_Mode",2);
                mat.SetInt("_SrcBlend",(int)BlendMode.SrcAlpha);mat.SetInt("_DstBlend",(int)BlendMode.OneMinusSrcAlpha);
                mat.SetInt("_ZWrite",0);mat.EnableKeyword("_ALPHABLEND_ON");mat.renderQueue=3000;
            }
            return mats[hex]=mat;
        }
        static Mesh cube,cylinder,sphere;
        static Mesh Primitive(PrimitiveType kind, ref Mesh cache){
            if(cache)return cache;
            var temp=GameObject.CreatePrimitive(kind);temp.SetActive(false);
            cache=temp.GetComponent<MeshFilter>().sharedMesh;UnityEngine.Object.Destroy(temp);
            return cache;
        }
        public static GameObject Visual(Transform parent,string name,Vector3 pos,Vector3 scale,Mesh mesh,Material mat){
            var obj=Node(parent,name,pos);obj.transform.localScale=scale;
            obj.AddComponent<MeshFilter>().sharedMesh=mesh;obj.AddComponent<MeshRenderer>().sharedMaterial=mat;return obj;
        }
        public static GameObject Body(Transform parent,Vector3 pos,Vector3 size,string action=""){
            var o=Node(parent,string.IsNullOrEmpty(action)?"Volume":action,pos);
            o.AddComponent<BoxCollider>().size=size;
            o.AddComponent<Interact>().Action=action??"";return o;
        }
        public static GameObject Box(Transform parent,Vector3 pos,Vector3 size,string hex,string action=null){
            var mat=Paint(hex);
            if(mat.mainTexture&&size.sqrMagnitude>18){
                var uv=new Vector2(size.x,size.y>size.z?size.y:size.z)/(size.x>70?8:3);
                string key=hex+uv;
                if(!mats.TryGetValue(key,out var tiled))mats[key]=tiled=new Material(mat){mainTextureScale=uv};
                mat=tiled;
            }
            if(action!=null){
                var body=Body(parent,pos,size,action);
                Visual(body.transform,"Painel",Vector3.zero,size,Primitive(PrimitiveType.Cube,ref cube),mat);
                return body;
            }
            return Visual(parent,"Painel",pos,size,Primitive(PrimitiveType.Cube,ref cube),mat);
        }
        public static GameObject Cylinder(Transform parent,Vector3 pos,Vector3 size,string hex){
            size.y*=.5f;return Visual(parent,"Perfil",pos,size,Primitive(PrimitiveType.Cylinder,ref cylinder),Paint(hex));
        }
        public static GameObject Ball(Transform parent,Vector3 pos,Vector3 size,string hex)=>
            Visual(parent,"Esfera",pos,size,Primitive(PrimitiveType.Sphere,ref sphere),Paint(hex));
        public static GameObject Sign(Transform parent,string text,Vector3 pos,float yaw=0,float height=.15f){
            var o=Node(parent,text,pos);o.transform.localRotation=Quaternion.Euler(0,yaw,0);
            var label=o.AddComponent<TextMesh>();label.fontSize=64;label.characterSize=height*.155f;
            label.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            o.GetComponent<Renderer>().sharedMaterial=label.font.material;
            label.anchor=TextAnchor.MiddleCenter;label.alignment=TextAlignment.Center;
            label.color=new Color(1,.95f,.79f);label.text=text;
            o.GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off;return o;
        }
        public static GameObject Model(Transform parent,string path,Vector3 pos,float yaw=0,float scale=1){
            if(!models.TryGetValue(path,out Mesh mesh)){
                var asset=Resources.Load<TextAsset>(path);
                if(!asset)throw new InvalidDataException("Modelo ausente: "+path);
                using(var r=new BinaryReader(new MemoryStream(asset.bytes))){
                    int n=r.ReadInt32(),k=r.ReadInt32();
                    var points=new Vector3[n];var normals=new Vector3[n];var uv=new Vector2[n];var colors=new Color32[n];var tri=new int[k];
                    for(int i=0;i<n;i++){
                        points[i]=new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
                        normals[i]=new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
                        uv[i]=new Vector2(r.ReadSingle(),r.ReadSingle());
                        colors[i]=new Color32(r.ReadByte(),r.ReadByte(),r.ReadByte(),r.ReadByte());
                    }
                    for(int i=0;i<k;i++)tri[i]=r.ReadUInt16();
                    models[path]=mesh=new Mesh{name=path,vertices=points,normals=normals,uv=uv,colors32=colors,triangles=tri};
                }
                var mat=new Material(Resources.Load<Shader>("Workshop")){enableInstancing=true};
                var tex=Resources.Load<Texture2D>(path+"_map"); if(tex)mat.mainTexture=tex;
                mats[path]=mat;
            }
            var o=Visual(parent,path,pos,Vector3.one*scale,mesh,mats[path]);
            o.transform.localRotation=Quaternion.Euler(0,yaw,0);return o;
        }
    }
}
