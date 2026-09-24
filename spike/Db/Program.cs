using System.Diagnostics;
using System.Globalization;
using System.Security.Cryptography;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using NSec.Cryptography;

var results = new List<(string Name, bool Ok, string Detail)>();
void Check(string name, Func<string> body)
{
    try { var d = body(); results.Add((name, true, d)); }
    catch (Exception e) { results.Add((name, false, e.GetType().Name + ": " + e.Message)); }
}

if (args.Length == 2 && args[0] == "lock") return Lock.TryHold(args[1]) ? 0 : 3;

var dir = Path.Combine(Path.GetTempPath(), "arca-spike-" + Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(dir);
var dbPath = Path.Combine(dir, "arca.db");
var key = RandomNumberGenerator.GetBytes(32);
var hex = Convert.ToHexString(key);

Check("1a EF Core + SQLite3MC (SQLCipher 4) crea, escribe y reabre", () =>
{
    using (var ctx = new Ctx(dbPath, hex)) { ctx.Database.EnsureCreated(); ctx.Lockers.Add(new Locker { Number = 1 }); ctx.SaveChanges(); }
    using var ctx2 = new Ctx(dbPath, hex);
    return $"lockers={ctx2.Lockers.Count()}";
});
Check("1b Fichero cifrado: sin cabecera SQLite en claro", () =>
{
    var head = File.ReadAllBytes(dbPath).AsSpan(0, 16).ToArray();
    var plain = System.Text.Encoding.ASCII.GetString(head).StartsWith("SQLite format 3");
    if (plain) throw new Exception("cabecera en claro");
    return "cabecera aleatoria (salt SQLCipher)";
});
Check("1c Clave incorrecta falla; sin clave falla", () =>
{
    try { using var c = new Ctx(dbPath, Convert.ToHexString(RandomNumberGenerator.GetBytes(32))); c.Lockers.Count(); throw new Exception("abrió con clave errónea"); }
    catch (SqliteException) { }
    try { using var c = new Ctx(dbPath, null); c.Lockers.Count(); throw new Exception("abrió sin clave"); }
    catch (SqliteException) { }
    return "SqliteException en ambos";
});
Check("1d PRAGMA integrity_check y cipher activo", () =>
{
    using var c = Open(dbPath, hex);
    var ic = Scalar(c, "PRAGMA integrity_check");
    var cipher = Scalar(c, "PRAGMA cipher");
    var legacy = Scalar(c, "PRAGMA legacy");
    if (ic != "ok") throw new Exception("integrity_check=" + ic);
    return $"integrity_check={ic}, cipher={cipher}, legacy={legacy}";
});
Check("1e Migración de esquema en base cifrada (ALTER + user_version)", () =>
{
    using var c = Open(dbPath, hex);
    using var tx = c.BeginTransaction();
    Exec(c, "ALTER TABLE Lockers ADD COLUMN Note TEXT NULL");
    Exec(c, "PRAGMA user_version = 2");
    tx.Commit();
    return "user_version=" + Scalar(c, "PRAGMA user_version");
});
Check("2 Copia en línea con escrituras concurrentes", () =>
{
    var backup = Path.Combine(dir, "backup.db");
    var stop = false; var written = 0;
    var writer = Task.Run(() =>
    {
        using var w = Open(dbPath, hex);
        Exec(w, "PRAGMA busy_timeout = 5000");
        var n = 1000;
        while (!stop) { Exec(w, $"INSERT INTO Lockers(Number) VALUES ({n++})"); written++; }
    });
    Thread.Sleep(200);
    using (var src = Open(dbPath, hex)) using (var dst = Open(backup, hex)) src.BackupDatabase(dst);
    stop = true; writer.Wait();
    using var v = Open(backup, hex);
    var ic = Scalar(v, "PRAGMA integrity_check");
    if (ic != "ok") throw new Exception("copia corrupta: " + ic);
    return $"integrity_check=ok, filas en copia={Scalar(v, "SELECT COUNT(*) FROM Lockers")}, escritas={written}";
});
Check("3 Bloqueo de instancia única", () =>
{
    var lockFile = Path.Combine(dir, "arca.lock");
    using var first = new FileStream(lockFile, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
    var psi = new ProcessStartInfo(Environment.ProcessPath!, $"lock {lockFile}") { RedirectStandardOutput = true };
    // Environment.ProcessPath es 'dotnet' con 'dotnet run'; usar el propio dll si hace falta
    if (Path.GetFileNameWithoutExtension(Environment.ProcessPath) == "dotnet")
        psi = new ProcessStartInfo(Environment.ProcessPath!, $"\"{typeof(Lock).Assembly.Location}\" lock \"{lockFile}\"");
    using var p = Process.Start(psi)!; p.WaitForExit();
    if (p.ExitCode != 3) throw new Exception("la segunda instancia obtuvo el bloqueo (exit=" + p.ExitCode + ")");
    first.Dispose();
    using var p2 = Process.Start(psi)!; p2.WaitForExit();
    if (p2.ExitCode != 0) throw new Exception("tras liberar, no se obtuvo (exit=" + p2.ExitCode + ")");
    return "2ª instancia rechazada; tras liberar, permitida";
});
Check("4a NSec Ed25519: vector RFC 8032 (firma generada fuera)", () =>
{
    var pub = Convert.FromHexString("d75a980182b10ab7d54bfed3c964073a0ee172f3daa62325af021a68f707511a");
    var sig = Convert.FromHexString("e5564300c360ac729086e2cc806e828a84877f1eb8e5d974d873e065224901555fb8821590a33bacc61e39701cf9b46bd25bf5f0595bbe24655141438e7a100b");
    var pk = PublicKey.Import(SignatureAlgorithm.Ed25519, pub, KeyBlobFormat.RawPublicKey);
    if (!SignatureAlgorithm.Ed25519.Verify(pk, ReadOnlySpan<byte>.Empty, sig)) throw new Exception("no verifica firma válida");
    sig[0] ^= 1;
    if (SignatureAlgorithm.Ed25519.Verify(pk, ReadOnlySpan<byte>.Empty, sig)) throw new Exception("acepta firma alterada");
    return "válida OK, alterada rechazada";
});
Check("4b NSec: Argon2id y XChaCha20-Poly1305 (envolver llave)", () =>
{
    var sw = Stopwatch.StartNew();
    var kdf = new Argon2id(new Argon2Parameters { DegreeOfParallelism = 1, MemorySize = 64 * 1024, NumberOfPasses = 3 });
    var pwd = System.Text.Encoding.UTF8.GetBytes("contrasenya del centre");
    var salt = RandomNumberGenerator.GetBytes(16);
    using var kek = kdf.DeriveKey(pwd, salt, AeadAlgorithm.XChaCha20Poly1305);
    var t = sw.ElapsedMilliseconds;
    var nonce = RandomNumberGenerator.GetBytes(24);
    var ct = AeadAlgorithm.XChaCha20Poly1305.Encrypt(kek, nonce, ReadOnlySpan<byte>.Empty, key);
    var pt = AeadAlgorithm.XChaCha20Poly1305.Decrypt(kek, nonce, ReadOnlySpan<byte>.Empty, ct);
    if (pt is null || !pt.SequenceEqual(key)) throw new Exception("descifrado no coincide");
    ct[0] ^= 1;
    if (AeadAlgorithm.XChaCha20Poly1305.Decrypt(kek, nonce, ReadOnlySpan<byte>.Empty, ct) is not null) throw new Exception("acepta texto alterado");
    return $"Argon2id 64 MiB x3 = {t} ms; envolver/desenvolver OK; alterado rechazado";
});
Check("8 Texto catalán: orden y búsqueda sin acentos (ICU)", () =>
{
    var ci = new CultureInfo("ca-ES").CompareInfo;
    var opt = CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace;
    var names = new[] { "Zoe", "Çaragol", "Cabanes", "Colomer", "Núria", "Nuria", "Ll", "Llop", "L·l", "Nyerro", "Nadal", "Ordeix" };
    var sorted = names.OrderBy(x => x, StringComparer.Create(new CultureInfo("ca-ES"), false)).ToArray();
    bool eq(string a, string b) => ci.Compare(a, b, opt) == 0;
    if (!eq("García", "garcia")) throw new Exception("García != garcia");
    if (!eq("Núria", "NURIA")) throw new Exception("Núria != NURIA");
    if (ci.IndexOf("Sebastià Garcia", "sebastia", opt) < 0) throw new Exception("IndexOf sin acentos");
    var inv = System.Globalization.CultureInfo.CurrentCulture.Name;
    return "orden ca-ES: " + string.Join(", ", sorted) + $" | ICU={(AppContext.TryGetSwitch("System.Globalization.Invariant", out var i) && i ? "INVARIANTE" : "activo")}";
});

Console.WriteLine($"Plataforma: {System.Runtime.InteropServices.RuntimeInformation.OSDescription} {System.Runtime.InteropServices.RuntimeInformation.OSArchitecture}, .NET {Environment.Version}");
foreach (var r in results) Console.WriteLine($"{(r.Ok ? "OK  " : "FALLA")} {r.Name}\n      {r.Detail}");
try { Directory.Delete(dir, true); } catch { }
return results.All(r => r.Ok) ? 0 : 1;

static SqliteConnection Open(string path, string? hex)
{
    var c = new SqliteConnection($"Data Source={path};Pooling=False");
    c.Open();
    if (hex is not null) { Exec(c, "PRAGMA cipher='sqlcipher'"); Exec(c, "PRAGMA legacy=4"); Exec(c, $"PRAGMA key=\"x'{hex}'\""); }
    return c;
}
static void Exec(SqliteConnection c, string sql) { using var cmd = c.CreateCommand(); cmd.CommandText = sql; cmd.ExecuteNonQuery(); }
static string Scalar(SqliteConnection c, string sql) { using var cmd = c.CreateCommand(); cmd.CommandText = sql; return Convert.ToString(cmd.ExecuteScalar(), CultureInfo.InvariantCulture) ?? ""; }

static class Lock
{
    public static bool TryHold(string f)
    {
        try { using var s = new FileStream(f, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None); return true; }
        catch (IOException) { return false; }
    }
}
class Locker { public int Id { get; set; } public int Number { get; set; } }
class Ctx(string path, string? hex) : DbContext
{
    public DbSet<Locker> Lockers => Set<Locker>();
    protected override void OnConfiguring(DbContextOptionsBuilder b) =>
        b.UseSqlite($"Data Source={path};Pooling=False").AddInterceptors(new KeyInterceptor(hex));
}
class KeyInterceptor(string? hex) : DbConnectionInterceptor
{
    public override void ConnectionOpened(System.Data.Common.DbConnection c, ConnectionEndEventData e)
    {
        if (hex is null) return;
        foreach (var sql in new[] { "PRAGMA cipher='sqlcipher'", "PRAGMA legacy=4", $"PRAGMA key=\"x'{hex}'\"" })
        { using var cmd = c.CreateCommand(); cmd.CommandText = sql; cmd.ExecuteNonQuery(); }
    }
}
