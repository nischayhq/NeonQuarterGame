#!/usr/bin/env python3
"""Offline integrity checks only. Does not compile C# or substitute for Unity tests."""
from pathlib import Path
import json,re,xml.etree.ElementTree as ET,wave,hashlib
ROOT=Path(__file__).resolve().parents[1]
checks=[]
def check(name,value):
 checks.append((name,bool(value)))
 if not value:raise AssertionError(name)
for file in [*ROOT.rglob('*.json'),*ROOT.rglob('*.asmdef'),*ROOT.rglob('*.inputactions')]:
 json.loads(file.read_text());check('JSON '+str(file.relative_to(ROOT)),True)
assets=[p for p in (ROOT/'Assets').rglob('*') if p.suffix!='.meta']
check('All Assets files and folders have metadata',all(Path(str(p)+'.meta').exists() for p in assets))
guids={}
for p in (ROOT/'Assets').rglob('*.meta'):
 match=re.search(r'^guid: ([0-9a-f]{32})$',p.read_text(),re.M);check('Valid GUID '+str(p.relative_to(ROOT)),bool(match))
 check('Unique GUID '+match[1],match[1] not in guids);guids[match[1]]=p
scene=(ROOT/'Assets/NeonQuarter/Scenes/DragStrip.unity').read_text()
for g in re.findall(r'guid: ([0-9a-f]{32})',scene):check('Scene script resolves '+g,g in guids)
scene_guid=re.search(r'^guid: (.+)$',(ROOT/'Assets/NeonQuarter/Scenes/DragStrip.unity.meta').read_text(),re.M)[1]
check('Enabled startup scene GUID',scene_guid in (ROOT/'ProjectSettings/EditorBuildSettings.asset').read_text())
ET.parse(ROOT/'Assets/NeonQuarter/link.xml');check('IL2CPP linker XML parses',True)
controls=json.loads((ROOT/'Assets/NeonQuarter/Resources/DragControls.inputactions').read_text())
names={a['name'] for a in controls['maps'][0]['actions']}
check('All seven Drive actions exist',names=={'Throttle','Brake','Clutch','Nos','ShiftUp','ShiftDown','Pause'})
check('Every binding resolves',all(b['action'] in names for b in controls['maps'][0]['bindings']))
for path in ['coupe','muscle','hatch','wheel','city','road','finish','white']:
 p=ROOT/f'Assets/NeonQuarter/Resources/Art/{path}.png';check('PNG '+path,p.read_bytes()[:8]==b'\x89PNG\r\n\x1a\n')
for p in ROOT.rglob('*.wav'):
 with wave.open(str(p)) as f:check('Audio '+p.name,f.getnchannels()==1 and f.getnframes()>0)
# Pygments performs lexical tokenization; delimiters ignore string/comment contents.
try:
 from pygments import lex
 from pygments.lexers import CSharpLexer
 from pygments.token import String,Comment,Error
 for p in ROOT.rglob('*.cs'):
  text=p.read_text();stack=[]
  for kind,value in lex(text,CSharpLexer()):
   if kind in String or kind in Comment:continue
   if kind in Error:raise AssertionError('C# lexical error in '+p.name)
   for c in value:
    if c in '([{':stack.append(c)
    if c in ')]}':
     if not (bool(stack) and stack.pop()=='({['[')}]'.index(c)]):raise AssertionError('Delimiter mismatch in '+p.name)
  check('Closed delimiters '+p.name,not stack)
except ImportError:
 print('C# lexical check skipped: install Pygments or run /usr/bin/python3 in the generation environment.')
source='\n'.join(p.read_text() for p in (ROOT/'Assets').rglob('*.cs'))
check('No placeholder implementation markers',not re.search(r'TODO|NotImplementedException',source))
check('Required four scripts present',all((ROOT/f'Assets/NeonQuarter/Scripts/{n}.cs').exists() for n in ['CarPhysicsController','GearShiftSystem','GarageManager','SaveSystem']))
check('New Input System enabled','activeInputHandler: 1' in (ROOT/'ProjectSettings/ProjectSettings.asset').read_text())
report={'scope':'Offline structure, metadata, lexical and asset integrity only','passed':sum(x[1] for x in checks),'failed':sum(not x[1] for x in checks),'csharp_files':len(list(ROOT.rglob('*.cs'))),'authored_unity_tests':len(re.findall(r'\[(?:Test|UnityTest)\]',source)),'unity_editor_compilation':'NOT RUN — Editor unavailable','unity_tests':'NOT RUN — Editor unavailable','android_ios_builds':'NOT RUN — SDKs / Editor unavailable'}
(ROOT/'Docs/static-validation.json').write_text(json.dumps(report,indent=2)+'\n')
print(json.dumps(report,indent=2))
