
using Path = System.IO.Path;
using Android.App;
using Android.OS;
using Android.Content;
using Android.Widget;
using Android.Graphics;
using Android.Util;
using MugenX;

namespace MugenX.AndroidApp;

[Activity(Label = "MUGEN X",
    MainLauncher = true,
    Exported = true)]
public class MainActivity : Activity
{
    private TextView? status;
    private Button? import;

    private string Root
    {
        get
        {
            var directory = FilesDir?.AbsolutePath
                ?? throw new InvalidOperationException(
                    "Armazenamento interno indisponível.");

            var root = Path.Combine(directory, "games");
            Directory.CreateDirectory(root);
            return root;
        }
    }

    protected override void OnCreate(Bundle? state)
    {
        base.OnCreate(state);

        try
        {
            BuildInterface();
            Refresh();
        }
        catch (Exception ex)
        {
            Log.Error("MugenX", ex.ToString());

            var error = new TextView(this)
            {
                Text = "MUGEN X - Erro de inicialização\n\n"
                    + ex.ToString(),
                TextSize = 16
            };

            error.SetTextColor(Color.White);
            error.SetBackgroundColor(Color.Black);
            error.SetPadding(24, 32, 24, 24);

            var scroll = new ScrollView(this);
            scroll.AddView(error);
            SetContentView(scroll);
        }
    }

    private void BuildInterface()
    {
        var panel = new LinearLayout(this)
        {
            Orientation = Orientation.Vertical
        };

        panel.SetPadding(24, 32, 24, 24);
        panel.SetBackgroundColor(Color.Rgb(9, 14, 24));

        var title = new TextView(this)
        {
            Text = "MUGEN X",
            TextSize = 30
        };

        title.SetTextColor(Color.Cyan);
        panel.AddView(title);

        var version = new TextView(this)
        {
            Text = "Versão 1.0.1 Alpha",
            TextSize = 14
        };

        version.SetTextColor(Color.LightGray);
        panel.AddView(version);

        import = new Button(this)
        {
            Text = "+ Importar jogo ZIP"
        };

        import.Click += (s, e) =>
        {
            try
            {
                var intent = new Intent(
                    Intent.ActionOpenDocument);

                intent.SetType("*/*");
                intent.AddCategory(Intent.CategoryOpenable);
                StartActivityForResult(intent, 1);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        };

        panel.AddView(import);

        var preview = new Button(this)
        {
            Text = "Testar gráficos e controles"
        };

        preview.Click += (s, e) =>
        {
            try
            {
                StartActivity(new Intent(
                    this, typeof(PreviewActivity)));
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        };

        panel.AddView(preview);

        var play = new Button(this)
        {
            Text = "Selecionar jogo (teste)"
        };

        play.Click += (s, e) => SelectGame();
        panel.AddView(play);

        status = new TextView(this)
        {
            TextSize = 17
        };

        status.SetTextColor(Color.White);
        panel.AddView(status);

        var scroll = new ScrollView(this);
        scroll.AddView(panel);
        SetContentView(scroll);
    }

    private void SelectGame()
    {
        try
        {
            var games = Library.List(Root).ToArray();

            if (games.Length == 0)
            {
                SetStatus("Importe um jogo primeiro.");
                return;
            }

            var builder = new AlertDialog.Builder(this);

            builder.SetTitle("Selecionar jogo");

            builder.SetItems(
                games.Select(g => g.Name).ToArray(),
                (sender, args) =>
                {
                    try
                    {
                        if (args.Which < 0 ||
                            args.Which >= games.Length)
                            return;

                        var intent = new Intent(
                            this, typeof(SessionActivity));

                        intent.PutExtra(
                            "root", games[args.Which].Root);

                        StartActivity(intent);
                    }
                    catch (Exception ex)
                    {
                        ShowError(ex);
                    }
                });

            builder.Show();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void Refresh()
    {
        var games = Library.List(Root).ToArray();

        SetStatus(
            "Minha biblioteca\n\n" +
            (games.Length == 0
                ? "Nenhum jogo importado"
                : string.Join("\n\n", games.Select(g =>
                    $"{g.Name}\n{g.Characters} entradas de personagens"
                    + $" • {g.Stages} cenários extras")))
            + "\n\nSessão experimental disponível.");
    }

    private void SetStatus(string message)
    {
        if (status != null)
            status.Text = message;
    }

    private void ShowError(Exception ex)
    {
        Log.Error("MugenX", ex.ToString());
        SetStatus("Erro: " + ex.Message);
    }

    protected override async void OnActivityResult(
        int request, Result result, Intent? data)
    {
        base.OnActivityResult(request, result, data);

        var uri = data?.Data;

        if (request != 1 ||
            result != Result.Ok ||
            uri == null)
            return;

        if (import != null)
            import.Enabled = false;

        SetStatus("Importando...");

        try
        {
            var resolver = ContentResolver
                ?? throw new InvalidOperationException(
                    "Seletor de arquivos indisponível.");

            using var stream = resolver.OpenInputStream(uri)
                ?? throw new IOException(
                    "Não foi possível abrir o arquivo.");

            var root = Root;

            await Task.Run(() =>
                Library.Import(stream, root));

            Refresh();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
        finally
        {
            if (import != null)
                import.Enabled = true;
        }
    }
}
