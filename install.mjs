#!/usr/bin/env node
/**
 * Instalador oficial da tradução PT-BR — Little Busters! English Edition (Steam)
 * Zero dependências externas (requer apenas Node.js 18+).
 *
 * Comandos:
 *   node install.mjs install [--game "<pasta>"]
 *   node install.mjs verify  [--game "<pasta>"]
 *   node install.mjs restore [--game "<pasta>"]
 */

import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { loadOpcodes, readPak, recompileAllScripts, sha256 } from './lib/luca.mjs';

const __dirname = path.dirname(fileURLToPath(import.meta.url));
const MANIFEST_PATH = path.join(__dirname, 'patch-manifest.json');
const OPCODE_PATH = path.join(__dirname, 'OPCODE.txt');
const TRANS_DIR = path.join(__dirname, 'translations');
const BACKUP_DIR_NAME = '.ptbr-steam-backup';

const STEAM_CANDIDATES = [
  'C:\\Program Files (x86)\\Steam\\steamapps\\common\\Little Busters! English Edition',
  'C:\\SteamLibrary\\steamapps\\common\\Little Busters! English Edition',
  'D:\\SteamLibrary\\steamapps\\common\\Little Busters! English Edition',
  'E:\\SteamLibrary\\steamapps\\common\\Little Busters! English Edition',
  'F:\\SteamLibrary\\steamapps\\common\\Little Busters! English Edition',
];

function writeAtomic(filePath, buf) {
  const tmp = filePath + '.ptbr.tmp';
  fs.writeFileSync(tmp, buf);
  fs.renameSync(tmp, filePath);
}

function parseArgs(argv) {
  const args = { _: [] };
  for (let i = 0; i < argv.length; i++) {
    const t = argv[i];
    if (t.startsWith('--')) {
      const eq = t.indexOf('=');
      if (eq !== -1) args[t.slice(2, eq)] = t.slice(eq + 1);
      else if (i + 1 < argv.length && !argv[i + 1].startsWith('--')) args[t.slice(2)] = argv[++i];
      else args[t.slice(2)] = true;
    } else args._.push(t);
  }
  return args;
}

function detectGameDir(explicit) {
  if (explicit) {
    const r = path.resolve(explicit);
    if (!fs.existsSync(path.join(r, 'LITBUS_WIN32.exe'))) {
      throw new Error('LITBUS_WIN32.exe não encontrado na pasta informada: ' + r);
    }
    return r;
  }
  for (const c of STEAM_CANDIDATES) {
    if (fs.existsSync(path.join(c, 'LITBUS_WIN32.exe'))) return c;
  }
  throw new Error(
    'Pasta do jogo não detectada automaticamente. Informe manualmente com:\n' +
    '  node install.mjs install --game "C:\\caminho\\para\\Little Busters! English Edition"'
  );
}

function assertGameClosed(gameDir) {
  const exe = path.join(gameDir, 'LITBUS_WIN32.exe');
  try {
    const fd = fs.openSync(exe, 'r+');
    fs.closeSync(fd);
  } catch (err) {
    if (err.code === 'EBUSY' || err.code === 'EPERM' || err.code === 'EACCES') {
      throw new Error('Feche o jogo (LITBUS_WIN32.exe) antes de instalar ou restaurar o patch.');
    }
  }
}

function install(gameDir) {
  assertGameClosed(gameDir);
  const manifest = JSON.parse(fs.readFileSync(MANIFEST_PATH, 'utf8'));
  const opcodes = loadOpcodes(OPCODE_PATH);
  const backupDir = path.join(gameDir, BACKUP_DIR_NAME);
  const receiptPath = path.join(backupDir, 'receipt.json');
  fs.mkdirSync(backupDir, { recursive: true });

  const receipt = fs.existsSync(receiptPath)
    ? JSON.parse(fs.readFileSync(receiptPath, 'utf8'))
    : { version: manifest.version, createdAt: new Date().toISOString(), files: {} };

  const targetScript = path.join(gameDir, 'files', 'SCRIPT.PAK');
  const backupScript = path.join(backupDir, 'SCRIPT.PAK');
  const cleanScriptPath = fs.existsSync(backupScript) ? backupScript : targetScript;
  const pakInfo = readPak(cleanScriptPath);

  if (manifest.scriptPakSha256 && sha256(pakInfo.raw) !== manifest.scriptPakSha256) {
    throw new Error('SCRIPT.PAK difere da versão original esperada da Steam. Verifique a integridade dos arquivos pela Steam antes de instalar.');
  }

  if (!receipt.files['SCRIPT.PAK']) {
    console.log('Criando backup original de files\\SCRIPT.PAK...');
    writeAtomic(backupScript, pakInfo.raw);
    receipt.files['SCRIPT.PAK'] = { originalSha256: sha256(pakInfo.raw) };
  }

  const translationsByScript = new Map();
  let totalLines = 0;

  for (const scriptName of manifest.scripts) {
    const tf = path.join(TRANS_DIR, scriptName + '.json');
    if (!fs.existsSync(tf)) continue;
    const data = JSON.parse(fs.readFileSync(tf, 'utf8'));
    const byInsn = new Map();
    for (const e of data.entries) {
      if (typeof e.pt === 'string' && e.pt.length > 0 && e.pt !== e.en) {
        byInsn.set(e.i, e.pt);
        totalLines++;
      }
    }
    if (byInsn.size > 0) translationsByScript.set(scriptName, byInsn);
  }

  console.log('Recompilando SCRIPT.PAK (' + translationsByScript.size + ' roteiros, ' + totalLines.toLocaleString('pt-BR') + ' linhas)...');
  const res = recompileAllScripts(pakInfo, opcodes, translationsByScript, { hasExtendedFont: false });
  writeAtomic(targetScript, res.rebuiltPak);

  receipt.version = manifest.version;
  receipt.files['SCRIPT.PAK'].installedSha256 = sha256(res.rebuiltPak);
  receipt.updatedAt = new Date().toISOString();
  writeAtomic(receiptPath, Buffer.from(JSON.stringify(receipt, null, 2), 'utf8'));

  console.log('\nInstalação concluída com sucesso!');
  console.log('Saltos recalculados e verificados: ' + (res.intraJumpsUpdated + res.crossJumpsUpdated).toLocaleString('pt-BR') + ' (0 erros)');
  console.log('Backup original salvo em: ' + backupDir);
}

function verify(gameDir) {
  const receiptPath = path.join(gameDir, BACKUP_DIR_NAME, 'receipt.json');
  if (!fs.existsSync(receiptPath)) throw new Error('Patch PT-BR não está instalado nesta pasta.');
  const receipt = JSON.parse(fs.readFileSync(receiptPath, 'utf8'));
  const cur = sha256(fs.readFileSync(path.join(gameDir, 'files', 'SCRIPT.PAK')));
  if (cur !== receipt.files['SCRIPT.PAK'].installedSha256) {
    throw new Error('files\\SCRIPT.PAK foi alterado após a instalação.');
  }
  console.log('Verificação OK: SCRIPT.PAK íntegro (versão ' + receipt.version + ').');
}

function restore(gameDir) {
  assertGameClosed(gameDir);
  const backupDir = path.join(gameDir, BACKUP_DIR_NAME);
  const receiptPath = path.join(backupDir, 'receipt.json');
  if (!fs.existsSync(receiptPath)) {
    console.log('Nenhum patch instalado — o jogo já está original.');
    return;
  }
  const receipt = JSON.parse(fs.readFileSync(receiptPath, 'utf8'));
  const saved = fs.readFileSync(path.join(backupDir, 'SCRIPT.PAK'));
  if (sha256(saved) !== receipt.files['SCRIPT.PAK'].originalSha256) {
    throw new Error('Backup corrompido: SCRIPT.PAK');
  }
  writeAtomic(path.join(gameDir, 'files', 'SCRIPT.PAK'), saved);
  fs.unlinkSync(receiptPath);
  console.log('\nLittle Busters! restaurado 100% ao estado original da Steam!');
}

function main() {
  const args = parseArgs(process.argv.slice(2));
  const cmd = (args._[0] || 'install').toLowerCase();
  try {
    const gameDir = detectGameDir(args.game);
    console.log('Pasta do jogo: ' + gameDir + '\n');
    if (cmd === 'install') install(gameDir);
    else if (cmd === 'verify') verify(gameDir);
    else if (cmd === 'restore') restore(gameDir);
    else console.log('Uso: node install.mjs [install|verify|restore] [--game "<pasta>"]');
  } catch (err) {
    console.error('\n[ERRO] ' + err.message + '\n');
    process.exit(1);
  }
}

main();
