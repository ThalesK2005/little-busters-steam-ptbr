using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using Microsoft.Win32;

namespace LittleBustersPtBrInstaller
{
    static class Program
    {
        [STAThread]
        static int Main(string[] args)
        {
            if (args.Length >= 1 && (args[0] == "--install" || args[0] == "--verify" || args[0] == "--restore"))
            {
                try
                {
                    string dir = args.Length >= 2 ? args[1] : Patcher.DetectGameDir();
                    if (string.IsNullOrEmpty(dir)) throw new Exception("Pasta do jogo nao encontrada.");
                    string msg;
                    if (args[0] == "--install") msg = Patcher.Install(dir, null, null);
                    else if (args[0] == "--verify") msg = Patcher.Verify(dir);
                    else msg = Patcher.Restore(dir, null);
                    Console.WriteLine(msg);
                    return 0;
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine("[ERRO] " + ex.Message);
                    return 1;
                }
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new InstallerForm());
            return 0;
        }
    }

    public class InstallerForm : Form
    {
        private TextBox txtPath;
        private Button btnBrowse;
        private Button btnInstall;
        private Button btnVerify;
        private Button btnRestore;
        private ProgressBar progress;
        private TextBox txtLog;
        private Label lblStatus;

        public InstallerForm()
        {
            Text = "Little Busters! English Edition (Steam) - Traducao PT-BR";
            Size = new Size(590, 410);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9F);

            var header = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Color.FromArgb(27, 40, 56) };
            var lblTitle = new Label
            {
                Text = "Little Busters! English Edition (Steam)",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(16, 10)
            };
            var lblSub = new Label
            {
                Text = "Traducao PT-BR Completa (102.600 linhas - Todas as Rotas + Refrain + EX)",
                ForeColor = Color.FromArgb(199, 213, 224),
                AutoSize = true,
                Location = new Point(18, 36)
            };
            header.Controls.Add(lblTitle);
            header.Controls.Add(lblSub);
            Controls.Add(header);

            var lblFolder = new Label
            {
                Text = "Pasta do jogo na Steam (onde esta o LITBUS_WIN32.exe):",
                AutoSize = true,
                Location = new Point(16, 78)
            };
            Controls.Add(lblFolder);

            txtPath = new TextBox
            {
                Location = new Point(16, 100),
                Width = 455,
                Text = Patcher.DetectGameDir() ?? ""
            };
            Controls.Add(txtPath);

            btnBrowse = new Button
            {
                Text = "Procurar...",
                Location = new Point(478, 98),
                Width = 86,
                Height = 26
            };
            btnBrowse.Click += (s, e) =>
            {
                using (var dlg = new FolderBrowserDialog())
                {
                    dlg.Description = "Selecione a pasta de Little Busters! English Edition (contendo LITBUS_WIN32.exe)";
                    if (Directory.Exists(txtPath.Text)) dlg.SelectedPath = txtPath.Text;
                    if (dlg.ShowDialog() == DialogResult.OK) txtPath.Text = dlg.SelectedPath;
                }
            };
            Controls.Add(btnBrowse);

            btnInstall = new Button
            {
                Text = "Instalar Traducao PT-BR",
                Location = new Point(16, 138),
                Width = 215,
                Height = 36,
                BackColor = Color.FromArgb(0, 122, 204),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };
            btnInstall.FlatAppearance.BorderSize = 0;
            btnInstall.Click += (s, e) => RunAction("install");
            Controls.Add(btnInstall);

            btnVerify = new Button
            {
                Text = "Verificar",
                Location = new Point(241, 138),
                Width = 140,
                Height = 36
            };
            btnVerify.Click += (s, e) => RunAction("verify");
            Controls.Add(btnVerify);

            btnRestore = new Button
            {
                Text = "Restaurar Original",
                Location = new Point(391, 138),
                Width = 173,
                Height = 36
            };
            btnRestore.Click += (s, e) => RunAction("restore");
            Controls.Add(btnRestore);

            progress = new ProgressBar
            {
                Location = new Point(16, 186),
                Width = 548,
                Height = 18,
                Minimum = 0,
                Maximum = 100
            };
            Controls.Add(progress);

            lblStatus = new Label
            {
                Text = string.IsNullOrEmpty(txtPath.Text)
                    ? "Selecione a pasta do jogo e clique em Instalar Traducao PT-BR."
                    : "Jogo detectado automaticamente! Feche o jogo e clique em Instalar Traducao PT-BR.",
                AutoSize = true,
                Location = new Point(16, 210)
            };
            Controls.Add(lblStatus);

            txtLog = new TextBox
            {
                Location = new Point(16, 234),
                Width = 548,
                Height = 122,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = Color.White
            };
            Controls.Add(txtLog);
        }

        private void AppendLog(string line)
        {
            if (InvokeRequired) { Invoke(new Action<string>(AppendLog), line); return; }
            txtLog.AppendText(line + Environment.NewLine);
        }

        private void SetProgress(int pct)
        {
            if (InvokeRequired) { Invoke(new Action<int>(SetProgress), pct); return; }
            progress.Value = Math.Max(0, Math.Min(100, pct));
        }

        private void SetBusy(bool busy, string status)
        {
            btnInstall.Enabled = !busy;
            btnVerify.Enabled = !busy;
            btnRestore.Enabled = !busy;
            btnBrowse.Enabled = !busy;
            txtPath.Enabled = !busy;
            lblStatus.Text = status;
        }

        private async void RunAction(string action)
        {
            string dir = txtPath.Text.Trim();
            if (string.IsNullOrEmpty(dir))
            {
                MessageBox.Show("Selecione a pasta do jogo que contem LITBUS_WIN32.exe.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            txtLog.Clear();
            SetProgress(0);
            SetBusy(true, "Processando, aguarde...");

            try
            {
                string result = await Task.Run(() =>
                {
                    if (action == "install") return Patcher.Install(dir, AppendLog, SetProgress);
                    if (action == "verify") return Patcher.Verify(dir);
                    return Patcher.Restore(dir, AppendLog);
                });
                SetProgress(100);
                AppendLog("");
                AppendLog(result);
                SetBusy(false, "Concluido com sucesso!");
                MessageBox.Show(result, Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                AppendLog("[ERRO] " + ex.Message);
                SetBusy(false, "Ocorreu um erro. Veja o log abaixo.");
                MessageBox.Show(ex.Message, "Erro - " + Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    class PakMember
    {
        public int Index;
        public string Name;
        public byte[] Payload;
    }

    class PakInfo
    {
        public byte[] Raw;
        public int HeaderSize;
        public int FileCount;
        public int BlockSize;
        public List<PakMember> Members;
    }

    class RebuiltInsn
    {
        public string OpName;
        public byte[] Buf;
        public int BodyStart;
        public int RawLen;
    }

    class ScriptState
    {
        public int Index;
        public string Name;
        public List<RebuiltInsn> Insns;
        public Dictionary<int, int> OffsetMap;
    }

    static class Patcher
    {
        const string GameFolderName = "Little Busters! English Edition";
        const string BackupDirName = ".ptbr-steam-backup";
        static readonly HashSet<string> NonBytecode = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "SEEN8500", "SEEN8501" };

        public static string DetectGameDir()
        {
            var candidates = new List<string>();
            try
            {
                string steamPath = null;
                using (var k = Registry.CurrentUser.OpenSubKey(@"Software\Valve\Steam"))
                    if (k != null) steamPath = k.GetValue("SteamPath") as string;
                if (!string.IsNullOrEmpty(steamPath))
                {
                    steamPath = steamPath.Replace('/', '\\');
                    candidates.Add(Path.Combine(steamPath, "steamapps", "common", GameFolderName));
                    string vdf = Path.Combine(steamPath, "steamapps", "libraryfolders.vdf");
                    if (File.Exists(vdf))
                    {
                        string content = File.ReadAllText(vdf);
                        foreach (Match m in Regex.Matches(content, "\"path\"\\s+\"([^\"]+)\""))
                        {
                            string lib = m.Groups[1].Value.Replace(@"\\", @"\");
                            candidates.Add(Path.Combine(lib, "steamapps", "common", GameFolderName));
                        }
                    }
                }
            }
            catch { }

            foreach (string drive in new[] { "C:", "D:", "E:", "F:", "G:" })
            {
                candidates.Add(Path.Combine(drive + "\\", "Program Files (x86)", "Steam", "steamapps", "common", GameFolderName));
                candidates.Add(Path.Combine(drive + "\\", "SteamLibrary", "steamapps", "common", GameFolderName));
            }

            foreach (string c in candidates)
            {
                if (File.Exists(Path.Combine(c, "LITBUS_WIN32.exe"))) return c;
            }
            return null;
        }

        static string Sha256Hex(byte[] data)
        {
            using (var sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(data);
                var sb = new StringBuilder(hash.Length * 2);
                foreach (byte b in hash) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        static void AssertGameClosed(string gameDir)
        {
            string exe = Path.Combine(gameDir, "LITBUS_WIN32.exe");
            if (!File.Exists(exe))
                throw new Exception("LITBUS_WIN32.exe nao encontrado nesta pasta: " + gameDir);
            try
            {
                using (var fs = File.Open(exe, FileMode.Open, FileAccess.ReadWrite, FileShare.None)) { }
            }
            catch (IOException)
            {
                throw new Exception("Feche o jogo (LITBUS_WIN32.exe) antes de instalar ou restaurar a traducao.");
            }
            catch (UnauthorizedAccessException)
            {
                throw new Exception("Sem permissao para acessar LITBUS_WIN32.exe. Feche o jogo ou execute como administrador.");
            }
        }

        static void WriteAtomic(string path, byte[] data)
        {
            string tmp = path + ".ptbr.tmp";
            File.WriteAllBytes(tmp, data);
            if (File.Exists(path)) File.Delete(path);
            File.Move(tmp, path);
        }

        static Dictionary<string, object> LoadJson(string filePath)
        {
            var js = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
            return js.Deserialize<Dictionary<string, object>>(File.ReadAllText(filePath, Encoding.UTF8));
        }

        static PakInfo ReadPak(string path)
        {
            byte[] raw = File.ReadAllBytes(path);
            int hdrSize = BitConverter.ToInt32(raw, 0);
            int fileCount = BitConverter.ToInt32(raw, 4);
            int blockSize = BitConverter.ToInt32(raw, 12);
            int nameTableOff = BitConverter.ToInt32(raw, 0x24);

            string[] names = Encoding.GetEncoding(1252).GetString(raw, nameTableOff, hdrSize - nameTableOff).Split('\0');
            var members = new List<PakMember>(fileCount);
            for (int i = 0; i < fileCount; i++)
            {
                int off = BitConverter.ToInt32(raw, 0x28 + i * 8) * blockSize;
                int sz = BitConverter.ToInt32(raw, 0x2c + i * 8);
                byte[] payload = new byte[sz];
                Buffer.BlockCopy(raw, off, payload, 0, sz);
                string name = i < names.Length && !string.IsNullOrEmpty(names[i]) ? names[i] : ("FILE_" + i);
                members.Add(new PakMember { Index = i, Name = name, Payload = payload });
            }
            return new PakInfo { Raw = raw, HeaderSize = hdrSize, FileCount = fileCount, BlockSize = blockSize, Members = members };
        }

        static byte[] RebuildPak(PakInfo pak, Dictionary<int, byte[]> replacements)
        {
            byte[] newHdr = new byte[pak.HeaderSize];
            Buffer.BlockCopy(pak.Raw, 0, newHdr, 0, pak.HeaderSize);
            int paddedHdr = ((pak.HeaderSize + pak.BlockSize - 1) / pak.BlockSize) * pak.BlockSize;

            using (var ms = new MemoryStream())
            {
                ms.Write(newHdr, 0, newHdr.Length);
                if (paddedHdr > pak.HeaderSize) ms.Write(new byte[paddedHdr - pak.HeaderSize], 0, paddedHdr - pak.HeaderSize);
                int cursor = paddedHdr;

                for (int i = 0; i < pak.FileCount; i++)
                {
                    byte[] payload;
                    if (!replacements.TryGetValue(i, out payload)) payload = pak.Members[i].Payload;

                    int offBlocks = cursor / pak.BlockSize;
                    Buffer.BlockCopy(BitConverter.GetBytes((uint)offBlocks), 0, newHdr, 0x28 + i * 8, 4);
                    Buffer.BlockCopy(BitConverter.GetBytes((uint)payload.Length), 0, newHdr, 0x2c + i * 8, 4);

                    ms.Write(payload, 0, payload.Length);
                    int pad = (pak.BlockSize - (payload.Length % pak.BlockSize)) % pak.BlockSize;
                    if (pad > 0) ms.Write(new byte[pad], 0, pad);
                    cursor += payload.Length + pad;
                }

                byte[] result = ms.ToArray();
                Buffer.BlockCopy(newHdr, 0, result, 0, newHdr.Length);
                return result;
            }
        }

        static bool IsBytecode(string name)
        {
            return !name.StartsWith("_") && !NonBytecode.Contains(name);
        }

        static int FindU16Null(byte[] buf, int start, int end)
        {
            for (int p = start; p + 2 <= end; p += 2)
                if (buf[p] == 0 && buf[p + 1] == 0) return p;
            return -1;
        }

        static string SanitizeForFont(string text)
        {
            return text
                .Replace("\u2014", "\u2015") // em-dash -> native FONT.PAK horizontal bar
                .Replace("\u2013", "-")
                .Replace("\u00AB", "\u201C")
                .Replace("\u00BB", "\u201D")
                .Replace("\u00FA", "u")      // ú -> u (only missing lowercase Portuguese accent in stock FONT.PAK)
                .Replace("\u00FC", "u")      // ü -> u
                .Replace("\u00BA", "o")
                .Replace("\u00AA", "a");
        }

        public static string Install(string gameDir, Action<string> log, Action<int> setProgress)
        {
            AssertGameClosed(gameDir);
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string manifestPath = Path.Combine(baseDir, "patch-manifest.json");
            string opcodePath = Path.Combine(baseDir, "OPCODE.txt");
            string transDir = Path.Combine(baseDir, "translations");

            if (!File.Exists(manifestPath) || !File.Exists(opcodePath) || !Directory.Exists(transDir))
                throw new Exception("Arquivos do patch nao encontrados na pasta do instalador! Extraia TODO o ZIP antes de abrir o .exe.");

            if (log != null) log("Carregando manifesto e opcodes...");
            var manifest = LoadJson(manifestPath);
            string version = (string)manifest["version"];
            string expectedPakSha = (string)manifest["scriptPakSha256"];
            var scriptNames = (IList)manifest["scripts"];

            var opcodes = new List<string>();
            foreach (string line in File.ReadAllLines(opcodePath, Encoding.UTF8))
            {
                string t = line.Trim();
                if (!string.IsNullOrEmpty(t)) opcodes.Add(t);
            }

            string backupDir = Path.Combine(gameDir, BackupDirName);
            string receiptPath = Path.Combine(backupDir, "receipt.json");
            Directory.CreateDirectory(backupDir);

            Dictionary<string, object> receipt;
            if (File.Exists(receiptPath)) receipt = LoadJson(receiptPath);
            else receipt = new Dictionary<string, object>
            {
                { "version", version },
                { "createdAt", DateTime.UtcNow.ToString("o") },
                { "files", new Dictionary<string, object>() }
            };
            var receiptFiles = (Dictionary<string, object>)receipt["files"];

            string targetScript = Path.Combine(gameDir, "files", "SCRIPT.PAK");
            string backupScript = Path.Combine(backupDir, "SCRIPT.PAK");
            string cleanPath = File.Exists(backupScript) ? backupScript : targetScript;
            if (!File.Exists(cleanPath))
                throw new Exception("files\\SCRIPT.PAK nao encontrado nesta pasta do jogo.");

            if (log != null) log("Lendo files\\SCRIPT.PAK original...");
            var pak = ReadPak(cleanPath);
            string actualSha = Sha256Hex(pak.Raw);
            if (!string.IsNullOrEmpty(expectedPakSha) && actualSha != expectedPakSha)
                throw new Exception("files\\SCRIPT.PAK difere da versao original da Steam. Use 'Verificar integridade dos arquivos' na Steam antes de instalar.");

            if (!receiptFiles.ContainsKey("SCRIPT.PAK"))
            {
                if (log != null) log("Criando backup original de files\\SCRIPT.PAK...");
                WriteAtomic(backupScript, pak.Raw);
                receiptFiles["SCRIPT.PAK"] = new Dictionary<string, object> { { "originalSha256", actualSha } };
            }
            if (setProgress != null) setProgress(15);

            // Load translations per script
            if (log != null) log("Carregando " + scriptNames.Count + " roteiros traduzidos (PT-BR)...");
            var transByScript = new Dictionary<string, Dictionary<int, string>>(StringComparer.OrdinalIgnoreCase);
            int totalLines = 0;
            for (int s = 0; s < scriptNames.Count; s++)
            {
                string sName = (string)scriptNames[s];
                string tf = Path.Combine(transDir, sName + ".json");
                if (!File.Exists(tf)) continue;
                var data = LoadJson(tf);
                var entries = (IList)data["entries"];
                var byInsn = new Dictionary<int, string>();
                foreach (Dictionary<string, object> e in entries)
                {
                    string pt = e["pt"] as string;
                    string en = e["en"] as string;
                    if (!string.IsNullOrEmpty(pt) && pt != en)
                    {
                        byInsn[Convert.ToInt32(e["i"])] = pt;
                        totalLines++;
                    }
                }
                if (byInsn.Count > 0) transByScript[sName] = byInsn;
                if (setProgress != null && s % 10 == 0) setProgress(15 + (int)(s * 45.0 / scriptNames.Count));
            }

            // PASS 1: Rebuild all bytecode scripts & record oldOffset -> newOffset maps
            if (log != null) log(string.Format("Recompilando SCRIPT.PAK ({0:N0} linhas traduzidas)...", totalLines));
            var states = new Dictionary<string, ScriptState>(StringComparer.OrdinalIgnoreCase);

            foreach (var member in pak.Members)
            {
                if (!IsBytecode(member.Name)) continue;
                Dictionary<int, string> transMap;
                transByScript.TryGetValue(member.Name, out transMap);

                byte[] sc = member.Payload;
                var offsetMap = new Dictionary<int, int>();
                var rebuiltInsns = new List<RebuiltInsn>();
                int pos = 0, newPos = 0, insnIdx = 0;

                while (pos + 4 <= sc.Length)
                {
                    offsetMap[pos] = newPos;
                    int len = BitConverter.ToUInt16(sc, pos);
                    byte op = sc[pos + 2];
                    byte flg = sc[pos + 3];
                    string opName = op < opcodes.Count ? opcodes[op] : ("OP_" + op);
                    int bodyOff = pos + 4;
                    int bodyLen = len - 4;
                    int lineLen = (flg & 1) != 0 ? 2 : 0;

                    byte[] newBody;
                    string translated;
                    if ((opName == "MESSAGE" || opName == "SELECT") && transMap != null && transMap.TryGetValue(insnIdx, out translated))
                    {
                        int prefixLen = opName == "MESSAGE" ? 4 : 8;
                        int jpStart = bodyOff + lineLen + prefixLen;
                        int jpEnd = FindU16Null(sc, jpStart, pos + len);
                        if (jpEnd < 0) throw new Exception("JP string invalida em " + member.Name);
                        int enStart = jpEnd + 2;
                        int enEnd = FindU16Null(sc, enStart, pos + len);
                        if (enEnd < 0) throw new Exception("EN string invalida em " + member.Name);
                        int tailStart = enEnd + 2;
                        int tailLen = (pos + len) - tailStart;

                        byte[] ptBytes = Encoding.Unicode.GetBytes(SanitizeForFont(translated));
                        int headPartLen = lineLen + prefixLen + (enStart - jpStart);
                        newBody = new byte[headPartLen + ptBytes.Length + 2 + tailLen];
                        Buffer.BlockCopy(sc, bodyOff, newBody, 0, headPartLen);
                        Buffer.BlockCopy(ptBytes, 0, newBody, headPartLen, ptBytes.Length);
                        // 2 null bytes already zeroed
                        if (tailLen > 0) Buffer.BlockCopy(sc, tailStart, newBody, headPartLen + ptBytes.Length + 2, tailLen);
                    }
                    else
                    {
                        newBody = new byte[bodyLen];
                        Buffer.BlockCopy(sc, bodyOff, newBody, 0, bodyLen);
                    }

                    int newLen = 4 + newBody.Length;
                    if (newLen > 0xffff) throw new Exception("Instrucao excedeu 65535 bytes em " + member.Name);
                    int pad = newLen % 2;
                    byte[] insnBuf = new byte[newLen + pad];
                    Buffer.BlockCopy(BitConverter.GetBytes((ushort)newLen), 0, insnBuf, 0, 2);
                    insnBuf[2] = op;
                    insnBuf[3] = flg;
                    Buffer.BlockCopy(newBody, 0, insnBuf, 4, newBody.Length);

                    rebuiltInsns.Add(new RebuiltInsn { OpName = opName, Buf = insnBuf, BodyStart = 4 + lineLen, RawLen = newLen });
                    newPos += insnBuf.Length;
                    pos += len + (len % 2);
                    insnIdx++;
                }
                offsetMap[sc.Length] = newPos;
                states[member.Name] = new ScriptState { Index = member.Index, Name = member.Name, Insns = rebuiltInsns, OffsetMap = offsetMap };
            }
            if (setProgress != null) setProgress(75);

            // PASS 2: Recalculate ALL intra-file & cross-file jump offsets
            int intraJumps = 0, crossJumps = 0;
            var replacements = new Dictionary<int, byte[]>();

            foreach (var st in states.Values)
            {
                var localMap = st.OffsetMap;
                foreach (var ri in st.Insns)
                {
                    byte[] buf = ri.Buf;
                    int bs = ri.BodyStart;
                    int be = ri.RawLen;

                    if (ri.OpName == "GOTO")
                    {
                        int oldT = BitConverter.ToInt32(buf, bs);
                        int newT;
                        if (!localMap.TryGetValue(oldT, out newT)) throw new Exception("GOTO invalido em " + st.Name);
                        Buffer.BlockCopy(BitConverter.GetBytes((uint)newT), 0, buf, bs, 4);
                        intraJumps++;
                    }
                    else if (ri.OpName == "GOSUB")
                    {
                        int oldT = BitConverter.ToInt32(buf, bs + 2);
                        int newT;
                        if (!localMap.TryGetValue(oldT, out newT)) throw new Exception("GOSUB invalido em " + st.Name);
                        Buffer.BlockCopy(BitConverter.GetBytes((uint)newT), 0, buf, bs + 2, 4);
                        intraJumps++;
                    }
                    else if (ri.OpName == "IFN" || ri.OpName == "IFY")
                    {
                        int nul = Array.IndexOf(buf, (byte)0, bs, be - bs);
                        int oldT = BitConverter.ToInt32(buf, nul + 1);
                        int newT;
                        if (!localMap.TryGetValue(oldT, out newT)) throw new Exception(ri.OpName + " invalido em " + st.Name);
                        Buffer.BlockCopy(BitConverter.GetBytes((uint)newT), 0, buf, nul + 1, 4);
                        intraJumps++;
                    }
                    else if (ri.OpName == "ONGOTO")
                    {
                        int nul = Array.IndexOf(buf, (byte)0, bs, be - bs);
                        for (int p = nul + 1; p + 4 <= be; p += 4)
                        {
                            int oldT = BitConverter.ToInt32(buf, p);
                            int newT;
                            if (!localMap.TryGetValue(oldT, out newT)) throw new Exception("ONGOTO invalido em " + st.Name);
                            Buffer.BlockCopy(BitConverter.GetBytes((uint)newT), 0, buf, p, 4);
                            intraJumps++;
                        }
                    }
                    else if (ri.OpName == "FARCALL")
                    {
                        int nul = Array.IndexOf(buf, (byte)0, bs + 2, be - (bs + 2));
                        string targetFile = Encoding.GetEncoding(1252).GetString(buf, bs + 2, nul - (bs + 2));
                        int oldT = BitConverter.ToInt32(buf, nul + 1);
                        ScriptState targetSt;
                        int newT;
                        if (!states.TryGetValue(targetFile, out targetSt) || !targetSt.OffsetMap.TryGetValue(oldT, out newT))
                            throw new Exception("FARCALL invalido em " + st.Name + " -> " + targetFile);
                        Buffer.BlockCopy(BitConverter.GetBytes((uint)newT), 0, buf, nul + 1, 4);
                        crossJumps++;
                    }
                    else if (ri.OpName == "JUMP")
                    {
                        int nul = Array.IndexOf(buf, (byte)0, bs, be - bs);
                        if (nul >= 0 && nul + 5 <= be)
                        {
                            string targetFile = Encoding.GetEncoding(1252).GetString(buf, bs, nul - bs);
                            int oldT = BitConverter.ToInt32(buf, nul + 1);
                            ScriptState targetSt;
                            int newT;
                            if (!states.TryGetValue(targetFile, out targetSt) || !targetSt.OffsetMap.TryGetValue(oldT, out newT))
                                throw new Exception("JUMP invalido em " + st.Name + " -> " + targetFile);
                            Buffer.BlockCopy(BitConverter.GetBytes((uint)newT), 0, buf, nul + 1, 4);
                            crossJumps++;
                        }
                    }
                }

                using (var ms = new MemoryStream())
                {
                    foreach (var ri in st.Insns) ms.Write(ri.Buf, 0, ri.Buf.Length);
                    replacements[st.Index] = ms.ToArray();
                }
            }

            if (setProgress != null) setProgress(90);
            if (log != null) log(string.Format("Gravando files\\SCRIPT.PAK ({0:N0} saltos validados com 0 erros)...", intraJumps + crossJumps));

            byte[] rebuiltPak = RebuildPak(pak, replacements);
            WriteAtomic(targetScript, rebuiltPak);

            receipt["version"] = version;
            receipt["updatedAt"] = DateTime.UtcNow.ToString("o");
            ((Dictionary<string, object>)receiptFiles["SCRIPT.PAK"])["installedSha256"] = Sha256Hex(rebuiltPak);
            var js = new JavaScriptSerializer();
            WriteAtomic(receiptPath, Encoding.UTF8.GetBytes(js.Serialize(receipt)));

            return string.Format("Instalacao concluida!\n\n{0} roteiros ({1:N0} linhas) traduzidos para PT-BR.\n{2:N0} saltos de bytecode recalculados com 0 erros.\nBackup original salvo em:\n{3}\n\nJa pode abrir o jogo pela Steam!", transByScript.Count, totalLines, intraJumps + crossJumps, backupDir);
        }

        public static string Verify(string gameDir)
        {
            string receiptPath = Path.Combine(gameDir, BackupDirName, "receipt.json");
            if (!File.Exists(receiptPath))
                throw new Exception("A traducao PT-BR nao esta instalada nesta pasta.");
            var receipt = LoadJson(receiptPath);
            var files = (Dictionary<string, object>)receipt["files"];
            var info = (Dictionary<string, object>)files["SCRIPT.PAK"];
            string cur = Sha256Hex(File.ReadAllBytes(Path.Combine(gameDir, "files", "SCRIPT.PAK")));
            if (cur != (string)info["installedSha256"])
                throw new Exception("files\\SCRIPT.PAK foi alterado apos a instalacao.");
            return string.Format("Verificacao OK! SCRIPT.PAK integro (versao {0}).", receipt["version"]);
        }

        public static string Restore(string gameDir, Action<string> log)
        {
            AssertGameClosed(gameDir);
            string backupDir = Path.Combine(gameDir, BackupDirName);
            string receiptPath = Path.Combine(backupDir, "receipt.json");
            if (!File.Exists(receiptPath))
                return "Nenhum patch instalado - o jogo ja esta no estado original da Steam.";

            var receipt = LoadJson(receiptPath);
            var files = (Dictionary<string, object>)receipt["files"];
            var info = (Dictionary<string, object>)files["SCRIPT.PAK"];
            byte[] saved = File.ReadAllBytes(Path.Combine(backupDir, "SCRIPT.PAK"));
            if (Sha256Hex(saved) != (string)info["originalSha256"])
                throw new Exception("Backup corrompido: SCRIPT.PAK");
            WriteAtomic(Path.Combine(gameDir, "files", "SCRIPT.PAK"), saved);
            File.Delete(receiptPath);
            if (log != null) log("[RESTAURADO] files\\SCRIPT.PAK");
            return "Little Busters! restaurado 100% ao ingles original da Steam!";
        }
    }
}
