const fs=require('fs'),z=require('zlib'),b=fs.readFileSync('original.exe')
if(require('crypto').createHash('sha256').update(b).digest('hex')!=='767d933c5fc3fb40f44958b669b4590c21aba238175748b44ee005b836a51362')throw Error('Expected original v0.1.1 x64 app.exe');
const dict=`Xiaomi Earbuds Quick Controls|小米耳机快捷控制
Open Xiaomi Earbuds|打开小米耳机
Xiaomi Earbuds|小米耳机
Manage your earphones|管理耳机
Update available|发现新版本
Install|安装
Connected|已连接
Left|左耳
Right|右耳
Case|充电盒
Noise control|噪声控制
Off|关闭
Noise cancellation|降噪
Transparency|通透
Equalizer|均衡器
Audio effects|音效设置
Gestures|手势设置
Start with Windows|开机自启
Check for updates|检查更新
Disconnect|断开连接
Sound shaping, applied on the buds|直接调节耳机音效
Presets|预设音效
Balanced|均衡
Treble|高音增强
Bass|低音增强
Voice|人声
Volume|响度
Custom|自定义
Custom curve|自定义曲线
About|说明
The equalizer runs on the buds themselves — settings apply to everything you play and sync to both buds instantly.|均衡器设置适用于所有播放内容，实时同步至双耳。
10 bands, 62 Hz – 16 kHz|10 个频段，62 Hz – 16 kHz
Changes apply live|即时生效
Preset: |预设：
What each tap does on each bud|分别设置左右耳的触控操作
Single tap|单击
Double tap|双击
Triple tap|三击
Long press|长按
Changes are sent to the buds immediately — try one out with music playing.|设置即时生效，可播放音乐试用。
Smart features of your buds|耳机智能功能
Dual connection|双设备连接
Stay connected to two devices at once|同时连接两台设备
Adaptive sound|自适应音效
Auto-adjust noise control to your surroundings|根据环境自动调节噪声控制
Auto answer|自动接听
Answer calls when you put a bud in your ear|戴上耳机时自动接听来电
Adaptive ANC|自适应降噪
Noise cancelling that adapts to your ear fit|根据佩戴情况调节降噪
Customized ANC|个性化降噪
Fine-tune noise cancelling to your hearing|根据听感微调降噪
Effect strength|强度调节
Noise cancelling|降噪
No earphones connected|未连接耳机
Open your buds' lid and make sure they're powered on and within range, then add them below.|请打开充电盒，将耳机靠近电脑后添加。
Connect a device|连接设备
Add a device|添加设备
Scanning…|正在搜索…
Supports Redmi / Xiaomi Buds (3 Pro, 4, 5 Pro, 6, 8 …) — one active connection at a time.|支持多款小米和 Redmi 耳机，每次可控制一副耳机。
Dismiss update|忽略更新
Dismiss|忽略
Back|返回
Close|关闭
Not connected|未连接
ANC|降噪
Windows volume|系统音量
Open app|打开应用
Mute|静音
Battery|电量
None|无操作
Play / pause|播放或暂停
Previous track|上一曲
Next track|下一曲
Volume up|增大音量
Volume down|减小音量
Voice assistant|语音助手
Not set|未设置
Unknown (|未知 (
No buds found — wake them up and try again|未找到耳机，请唤醒后重试
Unknown model|未知型号
 · connected| · 已连接
Connecting…|连接中…
Connect|连接
Scan failed: |搜索失败：
Downloading update…|正在下载更新…
Downloading…|下载中…
Installing update…|正在安装更新…
Installing…|安装中…
Launching installer…|正在启动安装程序…
Update failed|更新失败
Checking…|检查中…
 available| 可更新
Up to date|已是最新版
Could not check for updates|无法检查更新
Disconnected: |连接已断开：
code ${'${'}e}|编号 ${'${'}e}`.split('\n').map(s=>s.split('|')).sort((a,b)=>b[0].length-a[0].length)
let ok=true
for(const [i,len] of [[5515067,2929],[5518007,848],[5518879,5798],[9060946,1595]]){
let s=z.brotliDecompressSync(b.subarray(i,i+len)).toString('utf8'),html=i<5518800
if(html)s=s.replace(/<!--[\s\S]*?-->/g,'').replace(/\s+/g,' ').replace(/> </g,'><').replace('lang="en"','lang="zh-CN"').replaceAll('>L<','>左<').replaceAll('>R<','>右<')
for(const [en,cn] of dict) s=s.replaceAll(en,(m,p,t)=> !html && (/[A-Za-z]/.test(t[p-1]) || /[A-Za-z0-9]/.test(t[p+m.length])) ? m : cn)
if(i===5515067)s=s.replace('<div class="header-actions">',`<div class="header-actions" style="display:flex;align-items:center;gap:10px"><button class="icon-btn" style="width:auto;padding:0 14px;background:#165cd9;color:white;font-weight:600" onclick="fetch('http://127.0.0.1:49871/hq',{method:'POST'}).then(r=>{if(!r.ok)throw 0}).catch(()=>alert('请从 HQ 启动器打开，或右键托盘 HQ 图标'))">HQ 高音质</button>`)

fs.writeFileSync(i+(html?'.html':'.mjs'),s)
const out=z.brotliCompressSync(Buffer.from(s));console.log(i,out.length,len)
if(out.length>len){ok=false;continue}
b.fill(0,i,i+len);out.copy(b,i)
if(z.brotliDecompressSync(b.subarray(i,i+len)).toString()!=s)throw Error()
}
if(!ok)throw Error('Compressed resources exceed reserved space');fs.writeFileSync('zh.exe',b)




