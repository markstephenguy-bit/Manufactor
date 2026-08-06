var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.ManuFactor_CronEtl>("manufactor-cronetl");

builder.AddProject<Projects.ManuFactor_CronJobs>("manufactor-cronjobs");

builder.Build().Run();
