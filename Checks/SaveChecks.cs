using System;
using System.Text.Json;

namespace Oficina
{
    public static class SaveChecks
    {
        static void Check(bool ok,string label)
        {
            if (!ok) throw new Exception("Persistência • "+label);
        }

        // Confere os campos reproduzíveis no .NET. Não exercita o JsonUtility da Unity.
        static State RoundTrip(State state,string label)
        {
            Check(Validation.Valid(state),label);
            var fields=new JsonSerializerOptions { IncludeFields=true, IgnoreReadOnlyProperties=true };
            var copy=JsonSerializer.Deserialize<State>(JsonSerializer.Serialize(state,fields),fields);
            Check(Validation.Valid(copy),"recarga de "+label);
            return copy;
        }

        public static void Run()
        {
            var old=RoundTrip(Legacy.Decode(LegacyChecks.Sample),"importação 0.5.0");
            Check(old.Group(old.Parts[0].Id).Count==4 && old.Jobs.Contains("N1"),"circuito e missão importados");
            var s=new State();
            Catalog.Fill(s);
            Workshop.Transfer(s,"Tábua",1,false);
            var piece=Catalog.Make("Tábua");
            piece.Id=s.Next++;
            Check(s.Take(piece.Item),"retirada");
            s.Parts.Add(piece);
            Workshop.Use(s,piece.Id,0,"Serrote");
            Check(s.Parts.Count==2,"corte");
            Workshop.Use(s,2,1,"Chave");
            Check(s.Links.Count==1,"união");
            s.Plans.Add(Workshop.MakePlan(s,1,"Par cortado"));
            s=RoundTrip(s,"tábua cortada e unida");
            Check(s.Group(1).Count==2 && State.Amount(s.Storage,"Tábua")==7 &&
                s.Find(1).Cost+s.Find(2).Cost==Catalog.Items["Tábua"].Price,"custo, estoque e grupo");
            Workshop.Reclaim(s,1,true);
            s=RoundTrip(s,"desmonte");
            Check(s.Offcuts.Count==2 && s.Parts.Count==0 && s.Links.Count==0,"sobras");
            Check(Workshop.Place(s,s.Plans[0],new V(1,1,2),new V(0,90,0)),"construir a partir da planta");
            s.Plans.AddRange(Patterns.All());
            s.Plans.AddRange(Story.Examples());
            s=RoundTrip(s,"plantas e projeto reconstruído");

            Check(!Validation.Valid(null),"estado ausente");
            old.Links[0].Pa=2;
            Check(!Validation.Valid(old),"terminal inválido");
            void Reject(Action<State> damage,string label)
            {
                var broken=RoundTrip(s,label);
                damage(broken);
                Check(!Validation.Valid(broken),"aceitou "+label);
            }
            Reject(x=>x.Next=x.Parts[0].Id,"próximo identificador em uso");
            Reject(x=>x.Links[0].A=x.Next,"ligação órfã");
            Reject(x=>x.Offcuts[0].Size.X=float.NaN,"dimensão inválida");
            Reject(x=>x.Plans[0].Needs[0].Count++,"orçamento divergente");
            Reject(x=>x.Bag.Add(x.Bag[0]),"estoque duplicado");
            Reject(x=>x.Parts[0].Cost=double.PositiveInfinity,"custo infinito");
            Reject(x=>x.Parts[0].Item="Serrote","ferramenta tratada como peça");
            Reject(x=>x.Links[0].Used.Clear(),"união sem insumos");
            Reject(x=>x.Parts[0].Holes=6,"furação além do limite");
            Reject(x=>x.Parts[0].Voltage=9,"tensão acima da fonte");
            Reject(x=>x.Grid.Lines.Clear(),"quadro incompleto");
        }
    }
}
