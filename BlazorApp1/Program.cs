using Microsoft.EntityFrameworkCore;
using BlazorApp1.Data;
using BlazorApp1.Services;
using BlazorApp1.Components;
using BlazorApp1.Hubs;
using Microsoft.FluentUI.AspNetCore.Components;

var builder = WebApplication.CreateBuilder(args);

var dbPath = Path.Combine(AppContext.BaseDirectory, "usuarios.db");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite($"Data Source={dbPath}"));

builder.Services.AddScoped<SessionService>();
builder.Services.AddScoped<SysService>();
builder.Services.AddScoped<ModalService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<PaginaService>();
builder.Services.AddScoped<ConfiguracaoService>();
builder.Services.AddScoped<UsuarioService>();
builder.Services.AddScoped<PerfilService>();
builder.Services.AddScoped<MensagemService>();
builder.Services.AddScoped<NotificacaoService>();
builder.Services.AddScoped<InformacaoSistemaService>();
builder.Services.AddScoped<HistoricoLoginService>();
builder.Services.AddSingleton<ChatStateService>();
builder.Services.AddScoped<ModuloService>();
builder.Services.AddSingleton<ModuloLoader>();

builder.Services.AddSignalR();

builder.Services.AddFluentUIComponents();

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    var schemaOk = db.Database.EnsureCreated();
    if (!schemaOk)
    {
        var conn = db.Database.GetDbConnection();
        conn.Open();

        // Add missing columns/tables for schema evolution
        var checkFavicon = conn.CreateCommand();
        checkFavicon.CommandText = "SELECT COUNT(*) FROM pragma_table_info('InformacoesSistema') WHERE name='FaviconPath'";
        if ((long)(checkFavicon.ExecuteScalar()!) == 0)
        {
            var alter = conn.CreateCommand();
            alter.CommandText = "ALTER TABLE InformacoesSistema ADD COLUMN FaviconPath TEXT NULL";
            alter.ExecuteNonQuery();
        }

        var checkVisualizada = conn.CreateCommand();
        checkVisualizada.CommandText = "SELECT COUNT(*) FROM pragma_table_info('Mensagens') WHERE name='Visualizada'";
        if ((long)(checkVisualizada.ExecuteScalar()!) == 0)
        {
            var alter = conn.CreateCommand();
            alter.CommandText = "ALTER TABLE Mensagens ADD COLUMN Visualizada TEXT NULL";
            alter.ExecuteNonQuery();
        }

        var checkHistorico = conn.CreateCommand();
        checkHistorico.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='HistoricosLogin'";
        if ((long)(checkHistorico.ExecuteScalar()!) == 0)
        {
            var create = conn.CreateCommand();
            create.CommandText = @"
                CREATE TABLE HistoricosLogin (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    IdUsuario INTEGER NOT NULL,
                    DataLogin TEXT NOT NULL,
                    IP TEXT NULL,
                    UserAgent TEXT NULL,
                    Navegador TEXT NULL,
                    Dispositivo TEXT NULL,
                    FOREIGN KEY (IdUsuario) REFERENCES Usuarios(Id) ON DELETE CASCADE
                )";
            create.ExecuteNonQuery();
        }

        var checkModulos = conn.CreateCommand();
        checkModulos.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='Modulos'";
        if ((long)(checkModulos.ExecuteScalar()!) == 0)
        {
            var create = conn.CreateCommand();
            create.CommandText = @"
                CREATE TABLE Modulos (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Nome TEXT NOT NULL,
                    Versao TEXT NOT NULL,
                    AssemblyPath TEXT NOT NULL,
                    JsonConfig TEXT NULL,
                    Ativo INTEGER NOT NULL DEFAULT 1,
                    DataCadastro TEXT NOT NULL
                )";
            create.ExecuteNonQuery();
        }
        else
        {
            var checkJsonConfig = conn.CreateCommand();
            checkJsonConfig.CommandText = "SELECT COUNT(*) FROM pragma_table_info('Modulos') WHERE name='JsonConfig'";
            if ((long)(checkJsonConfig.ExecuteScalar()!) == 0)
            {
                var alter = conn.CreateCommand();
                alter.CommandText = "ALTER TABLE Modulos ADD COLUMN JsonConfig TEXT NULL";
                alter.ExecuteNonQuery();
            }
        }

        var checkPaginaModulos = conn.CreateCommand();
        checkPaginaModulos.CommandText = "SELECT COUNT(*) FROM Paginas WHERE Nome='Modulos'";
        if ((long)(checkPaginaModulos.ExecuteScalar()!) == 0)
        {
            using var insertPagina = conn.CreateCommand();
            insertPagina.CommandText = "INSERT INTO Paginas (Id, Nome, Titulo, IdPaginaPai, Componente, DataCadastro, IdSysStatus) VALUES (21, 'Modulos', 'Módulos', 3, 'BlazorApp1.Components.Pages.Sistema.Modulos', '2025-01-01T00:00:00Z', 1)";
            insertPagina.ExecuteNonQuery();

            using var insertAcao = conn.CreateCommand();
            insertAcao.CommandText = "INSERT INTO AcoesPagina (Id, IdPagina, IdAuxAcao) VALUES (25, 21, 4)";
            insertAcao.ExecuteNonQuery();

            using var insertRel = conn.CreateCommand();
            insertRel.CommandText = "INSERT INTO RelacionamentosAcaoPerfil (Id, IdPerfil, IdAcao) VALUES (25, 1, 25)";
            insertRel.ExecuteNonQuery();
        }

        var checkPaginaDocModulo = conn.CreateCommand();
        checkPaginaDocModulo.CommandText = "SELECT COUNT(*) FROM Paginas WHERE Nome='DocumentacaoModulo'";
        if ((long)(checkPaginaDocModulo.ExecuteScalar()!) == 0)
        {
            using var insertPagina = conn.CreateCommand();
            insertPagina.CommandText = "INSERT INTO Paginas (Id, Nome, Titulo, IdPaginaPai, Componente, DataCadastro, IdSysStatus) VALUES (22, 'DocumentacaoModulo', 'Documentação Módulo', 19, 'BlazorApp1.Components.Pages.Template.DocumentacaoModulo', '2025-01-01T00:00:00Z', 1)";
            insertPagina.ExecuteNonQuery();

            using var insertAcao = conn.CreateCommand();
            insertAcao.CommandText = "INSERT INTO AcoesPagina (Id, IdPagina, IdAuxAcao) VALUES (26, 22, 4)";
            insertAcao.ExecuteNonQuery();

            using var insertRel = conn.CreateCommand();
            insertRel.CommandText = "INSERT INTO RelacionamentosAcaoPerfil (Id, IdPerfil, IdAcao) VALUES (26, 1, 26)";
            insertRel.ExecuteNonQuery();
        }

        conn.Close();
    }
}

var modulosPath = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Modulos");
if (!Directory.Exists(modulosPath))
    modulosPath = Path.Combine(Directory.GetCurrentDirectory(), "Modulos");

var loader = app.Services.GetRequiredService<ModuloLoader>();
loader.CarregarModulos(modulosPath);
await loader.InicializarModulosAsync();

using (var scope = app.Services.CreateScope())
{
    var modulosService = scope.ServiceProvider.GetRequiredService<ModuloService>();
    foreach (var info in loader.LoadedModules.Values)
    {
        await modulosService.RegistrarModuloAsync(info.Nome, info.Versao, info.AssemblyPath, info.JsonConfig);
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseAntiforgery();

app.MapHub<ChatHub>("/chat");
app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();