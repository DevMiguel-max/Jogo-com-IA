"""Audit the portable Unity project. Use --meta for newly added resources only."""
from pathlib import Path
import hashlib, re, sys, struct, json

repo = Path(__file__).resolve().parents[1]
base = repo / 'UnityOficina'
assets = base / 'Assets'
links = {'Scripts/Play/Game.cs':'ead53d6e49a28a048ebfc7f118249eba',
         'Scenes/Oficina.unity':'865163722322462c82006a0e31543bdb'}
guids = set()
for path in sorted(assets.rglob('*')):
    if path.suffix == '.meta':
        assert path.with_suffix('').exists(), path
        continue
    rel = path.relative_to(assets).as_posix()
    meta = Path(str(path)+'.meta')
    if '--meta' in sys.argv and not meta.exists():
        guid = links.get(rel,hashlib.sha256(('Oficina/'+rel).encode()).hexdigest()[:32])
        text = f'fileFormatVersion: 2\nguid: {guid}\n'
        if path.is_dir():
            text += 'folderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n'
        elif path.suffix == '.cs':
            text += 'MonoImporter:\n  externalObjects: {}\n  serializedVersion: 2\n  defaultReferences: []\n  executionOrder: 0\n  icon: {instanceID: 0}\n'
        elif path.suffix == '.mat':
            text += 'NativeFormatImporter:\n  externalObjects: {}\n  mainObjectFileID: 2100000\n'
        meta.write_text(text)
    actual = re.search(r'(?m)^guid: ([0-9a-f]{32})$',meta.read_text())[1]
    assert actual not in guids and links.get(rel,actual)==actual, rel
    guids.add(actual)
assert links['Scripts/Play/Game.cs'] in (assets/'Scenes/Oficina.unity').read_text()
assert links['Scenes/Oficina.unity'] in (base/'ProjectSettings/EditorBuildSettings.asset').read_text()
for name in ('manifest','packages-lock'):
    assert json.loads((base/'Packages'/f'{name}.json').read_text())['dependencies']
resources = assets/'Resources'
models = list(resources.glob('*/*.bytes'))
assert len(models)==68
for path in models:
    data=path.read_bytes()
    n,t=struct.unpack_from('<ii',data)
    assert len(data)==8+n*36+t*2 and n<=65535 and t%3==0, path
    assert max(struct.unpack_from(f'<{t}H',data,8+n*36))<n, path
    assert (repo/'Modelos'/path.parent.name/(path.stem+'.glb')).is_file()
    source = (repo/'Modelos'/path.parent.name/(path.stem+'.glb')).read_bytes()
    size, = struct.unpack_from('<I',source,12)
    if json.loads(source[20:20+size]).get("images"):
        assert any(p.suffix in ('.jpg','.png') for p in path.parent.glob(path.stem+'_map.*')), path
for name in ('Standard.mat','Workshop.shader','Sound/bong_001.ogg','Sound/click_001.ogg','Creditos.txt'):
    assert (resources/name).stat().st_size>0
print('PASS',len(guids),'GUIDs, cena, pacotes e',len(models),'malhas')
world=(assets/'Scripts/Play/World.cs').read_text()
for file in re.findall(r'(?:Furniture|Decor)\("([^"]+)"',world):
    assert (resources/'moveis'/(file+'.bytes')).exists(),file
for file in re.findall(r'"((?:bairro|moveis|ferramentas)/[^"]+)"',world):
    assert (resources/(file+'.bytes')).exists(),file
for file in re.findall(r'\("([a-z_0-9]+)",\d+\.',world):
    assert (resources/'ferramentas'/(file+'.bytes')).exists(),file
print('PASS caminhos dos modelos de ambiente')
