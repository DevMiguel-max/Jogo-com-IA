"""Conversor offline para o subconjunto estático de glTF usado na oficina."""
import json, math, struct
from pathlib import Path

base = Path(__file__).resolve().parents[1]
dest = base/'UnityOficina/Assets/Resources'
def convert(path):
    data = path.read_bytes()
    assert data[:4]==b'glTF'
    end = 20+struct.unpack_from('<I',data,12)[0]
    g = json.loads(data[20:end])
    binary = data[end+8:]
    def view(index):
        spec = g['bufferViews'][index]
        start = spec.get('byteOffset',0)
        return binary[start:start+spec['byteLength']]
    def values(index):
        a=g['accessors'][index]
        i=a['bufferView']
        fmt='<'+{5126:'f',5125:'I',5123:'H',5121:'B'}[a['componentType']]*{'VEC2':2,'VEC3':3,'VEC4':4,'SCALAR':1}[a['type']]
        stride=g['bufferViews'][i].get('byteStride',struct.calcsize(fmt))
        buffer=view(i)
        for k in range(a['count']):
            row=struct.unpack_from(fmt,buffer,a.get('byteOffset',0)+stride*k)
            if a.get('normalized'): row=[v/(255 if a['componentType']==5121 else 65535) for v in row]
            yield row
    target=dest/path.relative_to(base/'Modelos').with_suffix('.bytes')
    target.parent.mkdir(parents=True,exist_ok=True)
    assert len(g['meshes'])==1
    for node in g['nodes']:
        assert node.get('translation',[0]*3)==[0]*3 and node.get('rotation',[0,0,0,1])==[0,0,0,1] and node.get('scale',[1]*3)==[1]*3 and 'matrix' not in node
    assert len(g.get('images',[]))<=1
    for img in g.get('images',[]):
        ext='jpg' if img['mimeType']=='image/jpeg' else 'png'
        target.with_name(target.stem+'_map.'+ext).write_bytes(view(img['bufferView']))
    coords=[]
    faces=[]
    for prim in g['meshes'][0]['primitives']:
        attrs={k:list(values(i)) for k,i in prim['attributes'].items()}
        mat=g['materials'][prim.get('material',0)]['pbrMetallicRoughness']
        color=mat.get('baseColorFactor',[1]*4)
        count=len(attrs['POSITION'])
        first=len(coords)
        for k,(x,y,z) in enumerate(attrs['POSITION']):
            nx,ny,nz=attrs['NORMAL'][k]
            u,v=attrs['TEXCOORD_0'][k] if 'TEXCOORD_0' in attrs else (0,0)
            rgb=attrs['COLOR_0'][k] if 'COLOR_0' in attrs else [1]*4
            col=[int(255*max(0,min(1,(rgb[i]*color[i])**(1/2.2)))+.5) for i in range(3)]
            coords.append(struct.pack('<8f4B',x,y,-z,nx,ny,-nz,u,1-v,*col,255))
        idx=[x[0] for x in values(prim['indices'])] if 'indices' in prim else list(range(count))
        assert min(idx)>=0 and max(idx)<count and len(idx)%3==0
        for i in range(0,len(idx),3): faces.extend([first+idx[i],first+idx[i+2],first+idx[i+1]])
    assert 3<=len(coords)<65535 and faces
    target.write_bytes(struct.pack('<ii',len(coords),len(faces))+b''.join(coords)+struct.pack('<%dH'%len(faces),*faces))
paths=sorted((base/'Modelos').glob('*/*.glb'))
for path in paths: convert(path)
assert len(paths)==68
print('PASS 68 modelos, índices, coordenadas e texturas')
