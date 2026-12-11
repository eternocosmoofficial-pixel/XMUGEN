
using System.IO.Compression;

namespace MugenX;

public record GameInfo(
    string Root,
    string Name,
    int Characters,
    int Stages);

public static class Library
{
    public static GameInfo Inspect(string root)
    {
        if (!Directory.Exists(root))
            throw new DirectoryNotFoundException(
                "Pasta do jogo não encontrada.");

        var select = Directory
            .EnumerateFiles(
                root, "*", SearchOption.AllDirectories)
            .FirstOrDefault(p =>
                string.Equals(
                    Path.GetFileName(p),
                    "select.def",
                    StringComparison.OrdinalIgnoreCase)
                &&
                string.Equals(
                    Path.GetFileName(
                        Path.GetDirectoryName(p)),
                    "data",
                    StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidDataException(
                "data/select.def não encontrado.");

        var dataDirectory = Path.GetDirectoryName(select)
            ?? throw new InvalidDataException(
                "Pasta data inválida.");

        var gameRoot = Path.GetDirectoryName(dataDirectory)
            ?? throw new InvalidDataException(
                "Diretório do jogo inválido.");

        var name = Path.GetFileName(gameRoot);

        if (string.IsNullOrWhiteSpace(name))
            name = "Jogo MUGEN";

        var text = File.ReadAllText(select);

        return new GameInfo(
            gameRoot,
            name,
            Mugen.Characters(text).Count,
            Mugen.Stages(text).Count);
    }

    public static GameInfo Import(
        Stream input, string library)
    {
        ArgumentNullException.ThrowIfNull(input);

        library = Path.GetFullPath(library);

        Directory.CreateDirectory(library);

        var dest = Path.Combine(
            library, Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(dest);

        try
        {
            using var zip = new ZipArchive(
                input, ZipArchiveMode.Read, true);

            long total = 0;
            int count = 0;

            var prefix = dest +
                Path.DirectorySeparatorChar;

            foreach (var entry in zip.Entries)
            {
                if (++count > 50000)
                    throw new InvalidDataException(
                        "Muitos arquivos.");

                var name = entry.FullName
                    .Replace('\\', '/');

                if (string.IsNullOrWhiteSpace(name))
                    continue;

                if (name.StartsWith('/') ||
                    name.Contains(':') ||
                    name.Split('/').Contains(".."))
                {
                    throw new InvalidDataException(
                        "Caminho inválido.");
                }

                var target = Path.GetFullPath(
                    Path.Combine(dest, name));

                if (!target.StartsWith(
                    prefix, StringComparison.Ordinal))
                {
                    throw new InvalidDataException(
                        "Caminho inválido.");
                }

                if (name.EndsWith('/'))
                {
                    Directory.CreateDirectory(target);
                    continue;
                }

                var parent = Path.GetDirectoryName(target)
                    ?? throw new InvalidDataException(
                        "Diretório inválido.");

                Directory.CreateDirectory(parent);

                using var src = entry.Open();

                using var dst = new FileStream(
                    target, FileMode.CreateNew);

                var buffer = new byte[65536];

                int n;

                while ((n = src.Read(
                    buffer, 0, buffer.Length)) > 0)
                {
                    total += n;

                    if (total > 8L * 1024 * 1024 * 1024)
                    {
                        throw new InvalidDataException(
                            "Limite de 8 GiB excedido.");
                    }

                    dst.Write(buffer, 0, n);
                }
            }

            return Inspect(dest);
        }
        catch
        {
            try
            {
                if (Directory.Exists(dest))
                    Directory.Delete(dest, true);
            }
            catch
            {
                // Preserva o erro original.
            }

            throw;
        }
    }

    public static IEnumerable<GameInfo> List(
        string library)
    {
        if (!Directory.Exists(library))
            yield break;

        foreach (var dir in
            Directory.EnumerateDirectories(library))
        {
            GameInfo? info = null;

            try
            {
                info = Inspect(dir);
            }
            catch (InvalidDataException) { }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }

            if (info != null)
                yield return info;
        }
    }
}
