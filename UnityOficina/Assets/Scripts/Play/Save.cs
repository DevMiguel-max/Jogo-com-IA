using System;
using System.IO;
using System.Text;
using System.Security.Cryptography;
using UnityEngine;

namespace Oficina
{
    public partial class Game
    {
        const int CodeLimit=16000000;
        string SavePath=>Path.Combine(Application.persistentDataPath,"oficina.v1");

        static string Encode(State value)
        {
            if(!Validation.Valid(value)) return "";
            var json=Encoding.UTF8.GetBytes(JsonUtility.ToJson(value));
            using(var sha=SHA256.Create())
                return "OW1."+Convert.ToBase64String(sha.ComputeHash(json))+"."+Convert.ToBase64String(json);
        }

        static State Decode(string code,bool legacy=false)
        {
            try
            {
                if(string.IsNullOrEmpty(code) || code.Length>CodeLimit) return null;
                code=code.Trim();
                State value;
                if(code.StartsWith("OW1.",StringComparison.Ordinal))
                {
                    if(code.Length<50 || code[48]!='.') return null;
                    var bytes=Convert.FromBase64String(code.Substring(49));
                    using(var sha=SHA256.Create())
                        if(Convert.ToBase64String(sha.ComputeHash(bytes))!=code.Substring(4,44)) return null;
                    value=JsonUtility.FromJson<State>(Encoding.UTF8.GetString(bytes));
                }
                else value=legacy ? Legacy.Decode(code) : null;
                return Validation.Valid(value) ? value : null;
            }
            catch(Exception) { return null; }
        }

        static State ReadOne(string path)
        {
            try
            {
                return File.Exists(path) && new FileInfo(path).Length<=CodeLimit ? Decode(File.ReadAllText(path)) : null;
            }
            catch(Exception) { return null; }
        }

        State ReadSave()=>ReadOne(SavePath) ?? ReadOne(SavePath+".bak") ?? ReadOne(SavePath+".tmp");

        bool Persist(State state)
        {
            try
            {
                var code=Encode(state);
                if(code.Length==0 || code.Length>CodeLimit) return false;
                string path=SavePath,tmp=path+".tmp",backup=path+".bak";
                Directory.CreateDirectory(Application.persistentDataPath);
                if(ReadOne(path)==null && ReadOne(backup)==null && ReadOne(tmp)!=null)
                {
                    File.Delete(backup);
                    File.Move(tmp,backup);
                }
                using(var stream=new FileStream(tmp,FileMode.Create,FileAccess.Write))
                {
                    var data=Encoding.UTF8.GetBytes(code);
                    stream.Write(data,0,data.Length);
                    stream.Flush(true);
                }
                if(ReadOne(tmp)==null) return false;
                if(File.Exists(path))
                {
                    bool valid=ReadOne(path)!=null;
                    try { File.Replace(tmp,path,valid?backup:null); }
                    catch(NotSupportedException)
                    {
                        // Se o sistema só permite renomear, preserve uma cópia recuperável.
                        if(valid) { File.Delete(backup); File.Move(path,backup); }
                        else File.Delete(path);
                        File.Move(tmp,path);
                    }
                }
                else File.Move(tmp,path);
                return true;
            }
            catch(Exception e) { Debug.LogWarning(e.Message); return false; }
        }

        void Save()=>Msg(Persist(s)?"Partida salva":"Falha ao salvar a partida");
        void Load()
        {
            var value=ReadSave();
            if(value==null) { Msg("Nenhuma partida válida"); return; }
            ApplyState(value);
            Msg("Partida carregada");
        }

        string ExportCode()
        {
            try
            {
                var code=Encode(s);
                return Decode(code)==null?"":code;
            }
            catch(Exception) { return ""; }
        }

        bool ImportCode(string code)
        {
            var value=Decode(code,true);
            if(value==null || !Persist(value)) return false;
            ApplyState(value);
            return true;
        }

        string TransferSummary(string code)
        {
            var value=Decode(code,true);
            return value==null?"":$"${value.Cash} • {value.Parts.Count} peças • {value.Plans.Count} modelos";
        }
    }
}
