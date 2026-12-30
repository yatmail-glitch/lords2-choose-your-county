from pathlib import Path
import struct,sys,hashlib
game=Path(sys.argv[1])
orig=game.read_bytes()
sha=lambda x:hashlib.sha256(x).hexdigest()
steam_build=sha(orig)=='6fec043e59ed3d7ad5de5b313093b8e2ee2d7832ccc224705e010bfe164d004a'
if not steam_build and sha(orig)!='b077d0fb97b34590e031880b311269ed21645c9c479d67caa85d54eceb73ca37':raise SystemExit('Unsupported input')
B=0x5e9000
code=bytearray()
labels={};fix=[]
def va():return B+len(code)
def w(n):return struct.pack('<I',n&0xffffffff)
def emit(*args):
 for x in args:code.extend(bytes.fromhex(x) if isinstance(x,str) else w(x))
def tag(name):labels[name]=va()
def branch(op,t):
 emit(op);fix.append((len(code),t));emit(0)
def base():
 emit('60 e8 00000000');pc=va();emit('5b 81 eb',pc)
def guard(out):
 for addr in [0x553030,0x57a0f0,0x57d320]:
  emit('83 bb',addr,'00');branch('0f85',out)
 for addr,val in [(0x5aeb8c,'00'),(0x4eac50,'1f')]:
  emit('80 bb',addr,val);branch('0f85',out)
 emit('8b83',0x5530f0,'83e807 83f801');branch('0f87',out)
sel=0x5cee60;scene=sel+4
def selected(out):
 emit('8b83',scene,'3b83',0x53f034);branch('0f85',out)
 emit('8b83',sel,'48 83f80f');branch('0f87',out)
 emit('40 3b83',0x56d5dc);branch('0f87',out)
tag('reset');base();emit('c783',sel,0,'61');branch('e9',0x46a037)
tag('input')
branch('0f84',0x43162a)
base();guard('done')
emit('80bb',0x4eafb4,'00');branch('0f84','done')
emit('8b83',0x4e65fc,'2d',494,'83f87f');branch('0f87','done')
emit('8b8b',0x4e65f4,'83e90c 83f97f');branch('0f87','done')
emit('c1e107 01c8 0fb68403',0x52aff0,'48 83f80f');branch('0f87','done')
emit('40 3b83',0x56d5dc);branch('0f87','done')
emit('3b83',sel);branch('0f85','save')
emit('31c0')
tag('save');emit('8983',sel,'8b83',0x53f034,'8983',scene,'c783',0x57c948,1,'c783',0x57d340,2)
tag('done');emit('61');branch('e9',0x431666)
tag('preview')
# preserve the three cdecl arguments while calling the game's preview
emit('ff74240c ff74240c ff74240c');branch('e8',0x410c71);emit('83c40c')
base();guard('drawend');selected('drawend')
emit('89c7 31f6')
tag('pixel');emit('89f8 388433',0x52aff0);branch('0f85','next')
emit('0fb68433',0x569590,'83e80a 83f803');branch('0f87','next')
# use player one's palette and the game's highlighted shade
emit('0fb68b',0x57bf0a+352,'83f905');branch('0f87','next')
emit('8d8ccb',0x4d2904,'0fb60401 50 89f0 c1e807 83c00c 50 89f0 83e07f 05',494,'50')
branch('e8',0x4039c7);emit('83c40c')
tag('next');emit('46 81fe',16384);branch('0f82','pixel')
tag('drawend');emit('61 c3')
tag('assign');branch('e8',0x49bc5f)
base()
emit('8d83',0x432a8d,'394504');branch('0f85','end')
guard('end')
emit('83bb',0x57c8cc,'01');branch('0f85','end')
# Store active seats as a mask. Match the game's human and AI fields.
emit('8bb3',0x56d5dc,'8d46fe 83f80e');branch('0f87','end')
emit('31ff 31c9')
tag('count');emit('41 69c1',352)
emit('80bc03',0x57bf05,'00');branch('0f85','active')
emit('80bc03',0x57bf07,'00');branch('0f84','countnext')
tag('active');emit('0fabcf')
tag('countnext');emit('83f905');branch('0f82','count')
emit('f7c7',2);branch('0f84','end')
emit('89f8 31c9')
tag('bits');emit('d1e8 83d100 85c0');branch('0f85','bits')
emit('39f1');branch('0f87','end')
emit('83ec10 31c0')
tag('fill');emit('40 884404ff 39f0');branch('0f82','fill')
emit('b901000000')
tag('seat');emit('0fa3cf');branch('0f83','advance')
emit('83f901');branch('0f85','draw')
selected('draw')
emit('48 89c2');branch('e9','take')
tag('draw')
# Reject the short tail in the 32768-value sample space.
emit('51')
tag('retry');branch('e8',0x404a46)
emit('8b83',0x5aea5c,'89c1 31d2 f7f6 29d1 01f1 81f9',32768)
branch('0f87','retry')
emit('59')
tag('take');emit('8a0414 88844b',0x568db0,'4e 8a0434 880414')
tag('advance');emit('41 83f906');branch('0f82','seat')
emit('83c410 c783',sel,0)
tag('end');emit('61 c3')
def resolve():
 for pos,t in fix:code[pos:pos+4]=w(labels.get(t,t)-B-pos-4)
resolve()
ncode=len(code);out=bytearray(orig)
def put(o,x):out[o:o+len(x)]=x
def hook(a,t,old):
 o=a-0x400c00
 assert orig[o:o+len(old)]==old
 put(o,(b'\xe9' if len(old)==6 else b'\xe8')+w(labels[t]-a-5)+b'\x90'*(len(old)-5))
for a in [0x433806,0x4338af,0x433942,0x497b0f]:
 hook(a,'reset',b'\xe8'+w(0x46a037-a-5))
hook(0x431624,'input',bytes.fromhex('0f853c000000'))
hook(0x41f9d0,'preview',bytes.fromhex('e89c12ffff'))
hook(0x497e03,'assign',bytes.fromhex('e8573e0000'))
assert not any(orig[0x268:0x290])
size=(len(code)+511)&~511
put(0x86,b'\x07\0');put(0x9c,w(0xcec00+size));put(0xd0,w(0x1ea000))
put(0x178+80+8,w(1035872+8))
put(0x268,struct.pack('<8s8I',b'.county',len(code),B-0x400000,size,len(orig),0,0,0,0x60000020))
out.extend(code.ljust(size,b'\0'))
if sha(out)!=('88641edfee2ff369080fff05f08df4c1d4e2eb068546129e964dd2169d61e229' if steam_build else 'f708dfb62a612cd766b6c97183ca92e04a83fc5cd2e6ab0ff239cf0652e5ec4a'):raise SystemExit('Build mismatch')
with Path('County-test.exe').open('xb') as f:f.write(out)
print(sha(out))
