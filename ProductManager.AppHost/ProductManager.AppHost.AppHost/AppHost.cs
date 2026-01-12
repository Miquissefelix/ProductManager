using Aspire.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("ProdutoDb")
                      .WithImage("postgres:15")
                      .WithVolume("pgdata", "/var/lib/postgresql/data")
                      .WithEnvironment("POSTGRES_DB", "ProdutoDb")
                      .WithEnvironment("POSTGRES_USER", "postgres");
                      //.WithEnvironment("POSTGRES_PASSWORD", "miquisse");


builder.AddProject<Projects.ProductManager_API>("productmanager-api")
    .WithReference(postgres);//vincula ao banco de dados (injeção automática de connection string)

builder.Build().Run();
