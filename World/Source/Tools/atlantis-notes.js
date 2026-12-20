// Anchors use world coordinates and art IDs so they survive a rebuilt sprite atlas.
const storageKey = 'memento.atlantis.notes.v1';
const notes = [];
const deleted = new Map();
let completed = [];
function inCompleted(x,y) {
  return completed.some(t=>t.x<=x && x<=t.x2 && t.y<=y && y<=t.y2);
}
function applyCompleted() {
  completed = notes.filter(n=>n.complete).map(n=>n.target);
  for (const a of decorations) a.hidden = el('hideComplete').checked && inCompleted(a.tx,a.ty);
  refreshLayers();
}
el('hideComplete').onchange = () => {
  try { localStorage.setItem(storageKey+'.hideComplete',String(el('hideComplete').checked)); } catch {}
  applyCompleted();
};
const targets = new WeakMap();
const highlight = document.createElement('canvas');
let highlighted = null;
let picking = '', draft = null, selection = null, press = null;
let pins = [], alpha, storageError = '';
const layerName = item => item.id & flags.decorations ? 'decorations' : 'original';
const hexArt = id => '0x' + id.toString(16).toUpperCase().padStart(4,'0');

function worldTile(u,v,z=floor) {
  const a = (u+left)/44, b = (v+topEdge-22+4*(z-floor))/44;
  return [Math.round(b+a),Math.round(b-a)];
}
function screenPoint(x,y,z=floor) {
  return [vw/2+((x-y)*22-left-cx)*scale, vh/2+((x+y)*22+22-4*(z-floor)-topEdge-cy)*scale];
}
function validTile(x,y) {
  return Number.isInteger(x) && Number.isInteger(y) &&
         x>=region[0] && x<=region[2] && y>=region[1] && y<=region[3];
}
function itemAt(u,v) {
  if (u<0 || v<0 || u>=width || v>=height) return null;
  if (!alpha) {
    const image = document.createElement('canvas');
    image.width = sheet.naturalWidth;
    image.height = sheet.naturalHeight;
    const c = image.getContext('2d');
    c.drawImage(sheet,0,0);
    const rgba = c.getImageData(0,0,image.width,image.height).data;
    alpha = new Uint8Array(image.width*image.height);
    for (let i=0;i<alpha.length;i++) alpha[i] = rgba[i*4+3];
  }
  const bucket = buckets[Math.floor(v/tile)*cols+Math.floor(u/tile)];
  for (let i=bucket.length-1;i>=0;i--) {
    const a = bucket[i];
    if (a.hidden || !(a.id & (flags.decorations|flags.original)) || (a.id & hiddenLayers) ||
        (cut && (a.id & flags.wall))) continue;
    const dx = Math.floor(u-a.x), dy = Math.floor(v-a.y);
    if (dx<0 || dx>=a.w || dy<0 || dy>=a.h || !alpha[(a.v+dy)*sheet.naturalWidth+a.u+dx]) continue;
    const [x,y] = worldTile(a.x+Math.floor(a.w/2),a.y+a.h-22,a.z);
    const [tileId,hue,name] = art[a.id & spriteMask];
    const target = {kind:'item',layer:layerName(a),x,y,z:a.z,art:tileId,hue,name};
    targets.set(target,a);
    return target;
  }
  return null;
}
function pick(e) {
  const u = cx+(e.clientX-vw/2)/scale, v = cy+(e.clientY-vh/2)/scale;
  if (picking==='item') return itemAt(u,v);
  const [x,y] = worldTile(u,v);
  if (!validTile(x,y)) return null;
  const [sx,sy] = press ? [press.start.x,press.start.y] : [x,y];
  return {kind:'area',x:Math.min(x,sx),y:Math.min(y,sy),x2:Math.max(x,sx),y2:Math.max(y,sy)};
}
function describe(t) {
  if (t.kind==='area') return 'Area · '+t.x+', '+t.y+' to '+t.x2+', '+t.y2;
  return t.name+' '+hexArt(t.art)+' · '+t.x+', '+t.y;
}
function visibleTarget(t) {
  return t.kind==='area' || (el(t.layer).checked &&
    !(t.layer==='decorations' && el('hideComplete').checked && inCompleted(t.x,t.y)));
}
function showNote(n) {
  return n.complete || !n.resolved || el('showResolved').checked;
}
function locate(t) {
  if (!targets.has(t)) {
    // Look up the original sprite by its bottom centre, even if atlas IDs changed.
    const u = (t.x-t.y)*22-left, v = (t.x+t.y)*22+44-4*(t.z-floor)-topEdge;
    const bucket = buckets[Math.floor((v-1)/tile)*cols+Math.floor(u/tile)] || [];
    const match = bucket.find(a=>{
      const [id,hue] = art[a.id & spriteMask];
      return a.x+Math.floor(a.w/2)===u && a.y+a.h===v && a.z===t.z &&
             id===t.art && hue===t.hue && layerName(a)===t.layer;
    });
    targets.set(t,match);
  }
  return targets.get(t);
}
function highlightItem(t) {
  const a = locate(t);
  if (!a) return;
  if (a!==highlighted) {
    highlighted = a;
    highlight.width = a.w;
    highlight.height = a.h;
    const mask = highlight.getContext('2d');
    mask.drawImage(sheet,a.u,a.v,a.w,a.h,0,0,a.w,a.h);
    mask.globalCompositeOperation = 'source-in';
    mask.fillStyle = '#80fff0';
    mask.fillRect(0,0,a.w,a.h);
  }
  ctx.globalAlpha = .42;
  ctx.drawImage(highlight,vw/2+(a.x-cx)*scale,vh/2+(a.y-cy)*scale,a.w*scale,a.h*scale);
  ctx.globalAlpha = 1;
}
function midpoint(t) {
  if (t.kind==='item') return screenPoint(t.x,t.y,t.z);
  return screenPoint((t.x+t.x2)/2,(t.y+t.y2)/2);
}
function outline(t,color,active) {
  const x=t.x-.5, y=t.y-.5, x2=(t.x2??t.x)+.5, y2=(t.y2??t.y)+.5;
  ctx.beginPath();
  ctx.moveTo(...screenPoint(x,y,t.z));
  ctx.lineTo(...screenPoint(x2,y,t.z));
  ctx.lineTo(...screenPoint(x2,y2,t.z));
  ctx.lineTo(...screenPoint(x,y2,t.z));
  ctx.closePath();
  ctx.fillStyle=color+(active?'40':'19');
  ctx.strokeStyle=color;
  ctx.lineWidth=active?2.5:1.5;
  ctx.fill();
  ctx.stroke();
}
function drawNotes() {
  pins = [];
  if (!notes.length && !selection && !draft) return;
  ctx.save();
  ctx.scale(ratio,ratio);
  if (el('showPins').checked && !picking) {
    for (const [index,note] of notes.entries()) {
      const t = note.target;
      if (!showNote(note) || !visibleTarget(t) || (note.complete && el('hideComplete').checked)) continue;
      const color = note.complete ? '#76e2b0' : note.resolved ? '#9cc9bf' : '#ffce82';
      outline(t,color,false);
      const [x,y] = midpoint(t);
      if (x < -20 || y < -20 || x > vw+20 || y > vh+42) continue;
      pins.push({x,y:y-19,note,index,color});
    }
    for (const {x,y,note,index,color} of pins) {
      const label = note.complete || note.resolved ? '✓' : String(index+1);
      ctx.beginPath();
      ctx.arc(x,y,12,0,Math.PI*2);
      ctx.fillStyle = color;
      ctx.strokeStyle='#071a22';
      ctx.lineWidth=2;
      ctx.fill();
      ctx.stroke();
      ctx.font='bold '+(label.length>2?10:12)+'px system-ui';
      ctx.textAlign='center';
      ctx.textBaseline='middle';
      ctx.fillStyle='#071a22';
      ctx.fillText(label,x,y,21);
    }
  }
  const active = selection || draft?.target;
  if (active) {
    if (active.kind==='item') highlightItem(active);
    outline(active,'#80fff0',true);
  }
  ctx.restore();
}
function noteDown(e) {
  if (!ready) return false;
  if (picking) {
    if (press) return true;
    selection = pick(e);
    if (!selection) {
      el('instructions').textContent = 'Choose a visible '+(picking==='item'?'item. Zoom in for detail.':'tile inside Atlantis.');
      return true;
    }
    press = {id:e.pointerId,start:selection};
    map.setPointerCapture(e.pointerId);
    update();
    return true;
  }
  if (!draft && !pointers.size) {
    const pin = pins.slice().reverse().find(p=>Math.hypot(e.clientX-p.x,e.clientY-p.y)<=14);
    if (pin) {
      editNote(pin.note,true);
      return true;
    }
  }
  return false;
}
function noteMove(e) {
  if (!picking || !ready) return false;
  if (press && e.pointerId!==press.id) return true;
  selection = pick(e);
  if (selection) el('instructions').textContent = describe(selection);
  update();
  return true;
}
function noteUp(e) {
  if (!press || press.id!==e.pointerId) return;
  if (e.type==='pointerup') selection = pick(e);
  press = null;
  if (e.type==='pointerup' && selection) {
    editNote({target:selection,text:'',resolved:false,complete:picking==='complete'},false);
  } else {
    selection = null;
    update();
  }
}

// Centre the selection in the unobscured part of the viewport.
function visit(t) {
  if (t.kind==='item' && !visibleTarget(t)) {
    el(t.layer).checked = true;
    if (t.layer==='decorations' && inCompleted(t.x,t.y)) el('hideComplete').checked = false;
    applyCompleted();
  }
  if (t.kind==='item' && (locate(t)?.id & flags.wall) && cut) el('walls').click();
  const narrow = window.matchMedia('(max-width:650px), (max-height:500px)').matches;
  const offsetX = narrow ? 0 : 310, offsetY = narrow ? Math.min(vh*.55,360) : 0;
  const size = t.kind==='area' ? (t.x2-t.x+t.y2-t.y+2)*22 : 0;
  scale = Math.max(minimum,Math.min(1.5,Math.min(vw-offsetX,vh-offsetY)/(size+146)));
  const [x,y] = midpoint(t);
  cx += (x-(vw+offsetX)/2)/scale;
  cy += (y-(vh-offsetY)/2)/scale;
  hover = null;
  update();
}
function panel(page) {
  const open = !!page;
  el('sidebar').classList.toggle('open',open);
  el('toggleNotes').setAttribute('aria-expanded',String(open));
  for (const name of ['library','editor','picking']) el(name).hidden = page!==name;
  map.classList.toggle('selecting',page==='picking');
  el('status').textContent = open ? storageError : '';
  selection = press = draft = null;
  picking = '';
  el('notes').scrollTop = 0;
  update();
}
function closeNotes() {
  if (draft && (draft.text!==el('noteText').value || draft.resolved!==el('resolved').checked ||
      !!draft.complete!==el('complete').checked)
      && !window.confirm('Discard unsaved edits?')) return;
  panel('');
  el('toggleNotes').focus();
}
function choose(kind) {
  panel('picking');
  picking = kind;
  el('instructions').textContent = kind==='item' ? 'Select an item on the map.' : 'Drag across the floor to mark an area.';
}
function editNote(note,jump) {
  panel('editor');
  draft = note;
  const t = note.target;
  const detail = t.kind==='item' ? '\n'+(t.layer==='original'?'Original static':'Our decoration')+
    ' · Z '+t.z+' · Hue '+t.hue : '';
  const missing = t.kind==='item' && !locate(t) ? '\nItem no longer here. Showing its original tile.' : '';
  el('target').textContent = describe(t)+detail+missing;
  el('resolution').hidden = !note.resolution;
  el('resolution').textContent = note.resolution || '';
  el('completeLabel').hidden = t.kind!=='area';
  el('complete').checked = !!note.complete;
  el('noteText').placeholder = note.complete ? 'Optional area name' : 'What needs work here?';
  el('noteText').value = note.text;
  el('resolved').checked = note.resolved;
  el('removeNote').hidden = !note.id;
  if (jump) visit(t);
  el('noteText').focus({preventScroll:true});
}
function listNotes() {
  const active = notes.filter(n=>!n.resolved && !n.complete).length;
  el('noteCount').textContent = active+' open';
  el('noteList').replaceChildren();
  if (!notes.some(showNote)) el('noteList').textContent = notes.length ?
    'All '+notes.length+' notes resolved.' : 'Choose Item or Area to leave your first note.';
  notes.forEach((note,index)=>{
    if (!showNote(note)) return;
    const button = document.createElement('button'), label = document.createElement('span');
    label.textContent = (index+1)+' · '+describe(note.target)+(note.complete?' · Complete':note.resolved?' · Resolved':'');
    button.append(label,note.text.length>90 ? note.text.slice(0,90)+'…' : note.text);
    button.classList.toggle('done',note.resolved);
    button.onclick = () => editNote(note,true);
    el('noteList').append(button);
  });
  el('exportNotes').disabled = !notes.length;
}
function dataJSON() {
  return JSON.stringify({format:storageKey,notes,deleted:Object.fromEntries(deleted)},null,2)+'\n';
}
function cacheNotes() {
  try {
    localStorage.setItem(storageKey,dataJSON());
    storageError = '';
  } catch {
    storageError = 'Browser storage unavailable. Export JSON before closing this page.';
  }
  listNotes();
  applyCompleted();
}
function persist() {
  cacheNotes();
  panel('library');
  if (notesFile) syncFile();
  else if (!storageError) el('status').textContent = 'Saved in this browser only. Link the notes file to sync.';
}
el('editor').onsubmit = e => {
  e.preventDefault();
  const complete = draft.target.kind==='area' && el('complete').checked;
  const text = el('noteText').value.trim() || (complete ? 'Completed area' : '');
  if (!text) {
    el('status').textContent = 'Enter a note before saving.';
    return;
  }
  const note = {...draft,text,complete,resolved:el('resolved').checked,updated:Date.now()};
  if (!note.resolved) delete note.resolution;
  if (draft.id) {
    const index=notes.findIndex(n=>n.id===draft.id);
    if (index<0 || notes[index].updated!==draft.updated) {
      el('status').textContent='This note changed on disk. Reopen it before editing.';
      return;
    }
    notes[index] = note;
  }
  else {
    note.id = Date.now().toString(36)+'-'+Math.random().toString(36).slice(2);
    notes.push(note);
  }
  el('showPins').checked = true;
  persist();
};
el('removeNote').onclick = () => {
  if (!draft?.id || !window.confirm('Delete this note?')) return;
  const index = notes.findIndex(n=>n.id===draft.id && n.updated===draft.updated);
  if (index<0) return;
  deleted.set(draft.id,Date.now());
  notes.splice(index,1);
  persist();
};
el('toggleNotes').onclick = () => {
  if (!ready) return;
  if (el('sidebar').classList.contains('open')) closeNotes();
  else panel('library');
};
el('showPins').onchange = update;
el('showResolved').onchange = () => { listNotes(); update(); };
el('stopPicking').onclick = el('cancelNote').onclick = () => panel('library');
el('addItem').onclick = () => choose('item');
el('addArea').onclick = () => choose('area');
el('addComplete').onclick = () => choose('complete');

function readNotes(raw) {
  const data = JSON.parse(raw);
  if (data?.format!==storageKey || !Array.isArray(data.notes)) throw Error('Invalid file');
  const smallInt = n => Number.isInteger(n) && n>=0 && n<=65535;
  for (const n of data.notes) {
    const t = n?.target;
    if (n?.complete!==undefined && (typeof n.complete!=='boolean' || (n.complete && t?.kind!=='area')))
      throw Error('Invalid completed area');
    if (!t || !validTile(t.x,t.y) || typeof n.text!=='string' || !n.text.trim() || n.text.length>4000 ||
        typeof n.id!=='string' || !n.id || typeof n.resolved!=='boolean' || !Number.isSafeInteger(n.updated))
      throw Error('Invalid note');
    if (t.kind==='area' && validTile(t.x2,t.y2) && t.x<=t.x2 && t.y<=t.y2) continue;
    if (t.kind==='item' && ['decorations','original'].includes(t.layer) && smallInt(t.art) &&
        smallInt(t.hue) && typeof t.name==='string' && Number.isInteger(t.z) && t.z>=-128 && t.z<=127) continue;
    throw Error('Invalid target');
  }
  return data.notes;
}
// The selected file is the shared review. Browser storage is an offline copy.
// Remember only the handle for this one file, never a whole directory.
const fileName = 'Atlantis-notes.json';
const access = {mode:'readwrite'};
let notesFile = null, pending = Promise.resolve(), needsPermission = false;
function fileStatus(message,warning=false) {
  el('storageHint').textContent = message;
  el('storageHint').classList.toggle('warn',warning);
}
function rememberHandle(handle) {
  return new Promise((resolve,reject)=>{
    const request = indexedDB.open('atlantis-review',1);
    request.onupgradeneeded = () => request.result.createObjectStore('files');
    request.onerror = () => reject(request.error);
    request.onsuccess = () => {
      const db = request.result;
      const tx = db.transaction('files',handle?'readwrite':'readonly');
      const files = tx.objectStore('files');
      const action = handle ? files.put(handle,location.pathname) : files.get(location.pathname);
      tx.oncomplete = () => { db.close(); resolve(action.result); };
      tx.onabort = () => { db.close(); reject(tx.error); };
    };
  });
}
function mergeReview(raw) {
  const incoming = readNotes(raw);
  const removals = JSON.parse(raw).deleted || {};
  if (typeof removals!=='object' || Array.isArray(removals) ||
      Object.values(removals).some(t=>!Number.isSafeInteger(t))) throw Error('Invalid deletions');
  const byId = new Map(notes.map(n=>[n.id,n]));
  for (const n of incoming) {
    if (!byId.has(n.id) || byId.get(n.id).updated<n.updated) byId.set(n.id,n);
  }
  for (const [id,time] of Object.entries(removals)) {
    if (!deleted.has(id) || time>deleted.get(id)) deleted.set(id,time);
  }
  for (const [id,time] of deleted) {
    if (!byId.has(id) || byId.get(id).updated<=time) byId.delete(id);
    else deleted.delete(id);
  }
  notes.splice(0,notes.length,...byId.values());
  // Compare versions rather than whitespace, key order or note order.
  return incoming.length!==notes.length || Object.keys(removals).length!==deleted.size ||
    incoming.some(n=>byId.get(n.id)?.updated!==n.updated) ||
    Object.keys(removals).some(id=>removals[id]!==deleted.get(id));
}
function syncFile() {
  const handle = notesFile;
  if (!handle) return;
  fileStatus('Checking '+fileName+'…');
  // Serialize saves so an older write cannot finish after a newer one.
  pending = pending.then(async()=>{
    if (handle!==notesFile) return;
    const permission = await handle.queryPermission(access);
    needsPermission = permission!=='granted';
    if (needsPermission) {
      el('linkFile').textContent = 'Reconnect notes file';
      fileStatus('Browser copy only. Reconnect to save to disk.',true);
      return;
    }
    const before = await handle.getFile();
    const dirty = mergeReview(await before.text());
    cacheNotes();
    if (dirty) {
      const payload = dataJSON();
      const latest = await handle.getFile();
      if (latest.lastModified!==before.lastModified || latest.size!==before.size)
        throw Error('File changed during merge');
      const writer = await handle.createWritable();
      try {
        await writer.write(payload);
        await writer.close();
      } catch (error) {
        await writer.abort().catch(()=>{});
        throw error;
      }
    }
    el('linkFile').textContent = 'Sync now';
    fileStatus('Synced with '+fileName);
  }).catch(()=>{
    el('linkFile').textContent = 'Link notes file';
    notesFile = null;
    needsPermission = false;
    fileStatus('File sync failed. Check the review file and relink it. Export JSON for a backup.',true);
  });
  return pending;
}
el('linkFile').onclick = async () => {
  try {
    if (!notesFile) {
      const [handle] = await window.showOpenFilePicker({
        id:'atlantis-review',multiple:false,types:[{description:'Atlantis notes',accept:{'application/json':['.json']}}]
      });
      if (handle.name!==fileName) {
        fileStatus('Choose '+fileName+' next to Atlantis.html.',true);
        return;
      }
      notesFile = handle;
      needsPermission = true;
    }
    if (needsPermission) {
      await notesFile.requestPermission(access);
      await rememberHandle(notesFile).catch(()=>{});
    }
    await syncFile();
  } catch (error) {
    if (error.name==='AbortError') return;
    fileStatus('Allow access to the notes file to save edits on disk.',true);
    el('linkFile').textContent = 'Reconnect notes file';
  }
};
if (window.showOpenFilePicker) {
  rememberHandle().then(handle=>{
    if (!notesFile && handle?.name===fileName) {
      notesFile = handle;
      syncFile();
    }
  }).catch(()=>{});
  window.addEventListener('focus',()=>{ if (!draft && !picking && !needsPermission) syncFile(); });
} else {
  el('linkFile').hidden = true;
  fileStatus('Browser copy only. Open in Chrome to link the notes file, or export JSON.',true);
}

el('exportNotes').onclick = () => {
  const link = document.createElement('a');
  link.href = URL.createObjectURL(new Blob([dataJSON()],{type:'application/json'}));
  link.download = 'Atlantis-notes.json';
  link.click();
  setTimeout(()=>URL.revokeObjectURL(link.href),30000);
};
el('importNotes').onclick = () => el('noteFile').click();
el('noteFile').onchange = async e => {
  const file = e.target.files[0];
  if (!file) return;
  e.target.value = '';
  try {
    mergeReview(await file.text());
    persist();
  } catch {
    el('status').textContent = 'Could not read that file. Choose an Atlantis notes JSON export.';
  }
};
try {
  const raw = localStorage.getItem(storageKey);
  if (raw) mergeReview(raw);
  el('hideComplete').checked = localStorage.getItem(storageKey+'.hideComplete')==='true';
} catch {
  storageError = 'Could not load local notes. Use JSON export to keep a backup.';
}
listNotes();
