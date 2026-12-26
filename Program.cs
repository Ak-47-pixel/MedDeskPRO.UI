using MedDeskPRO.Services.Applica.AppServices;
using MedDeskPRO.Infrastructure;
using MedDeskPRO.Infrastructure.Adapter;
using MedDeskPRO.Infrastructure.Data;
using MedDeskPRO.Infrastructure.Repositories;
using MedDeskPRO.Infrastructure.Repositories.Stocking;
using MedDeskPRO.Services;
using MedDeskPRO.Services.Applica;
using MedDeskPRO.Services.Applica.Contracts;
using MedDeskPRO.Services.Applica.Facturation;
using MedDeskPRO.Services.Applica.Facturation.Handlers;
using MedDeskPRO.Services.Applica.Facturation.Services;
using MedDeskPRO.Services.Applica.Facturation.Queries;
using MedDeskPRO.Services.Applica.Interfaces;
using MedDeskPRO.Services.Applica.Ordonnances;
using MedDeskPRO.Services.Applica.Ordonnances.Commands;
using MedDeskPRO.Services.Applica.Ordonnances.Handlers;
using MedDeskPRO.Services.Applica.Ordonnances.Services;
using MedDeskPRO.Services.Applica.Patients.Handlers;
using MedDeskPRO.Services.Applica.RdVous.Handlers;
using MedDeskPRO.Services.Applica.RdVous.Services;
using MedDeskPRO.Services.Applica.Repositories;
using MedDeskPRO.Services.Applica.Services;
using MedDeskPRO.Services.Applica.Stocking;
using MedDeskPRO.Services.Applica.Stocking.Contracts;
using MedDeskPRO.Services.Applica.Stocking.Handlers;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows.Forms;

namespace MedDeskPRO.UI
{
    internal static class Program
    {
        public static ServiceProvider ServiceProvider { get; private set; }

        private const string ConnectionString =
            "Host=localhost;Port=5432;Database=meddeskpro;Username=meddeskpro_app;Password=1213;";

        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var services = new ServiceCollection();
            ConfigureServices(services);

            ServiceProvider = services.BuildServiceProvider();

            using (var scope = ServiceProvider.CreateScope())
            {
                var loginForm = scope.ServiceProvider.GetRequiredService<LoginForm>();
                Application.Run(loginForm);
            }
        }

        private static void ConfigureServices(IServiceCollection services)
        {
            if (services == null)
                throw new ArgumentNullException(nameof(services));

            // =========================================================
            // Infrastructure de base
            // =========================================================
            services.AddSingleton(ConnectionString);

            services.AddScoped<NpgsqlUnitOfWork>(provider =>
                new NpgsqlUnitOfWork(ConnectionString));

            services.AddScoped<ITransactionRunner>(provider =>
                new NpgsqlTransactionRunner(provider.GetRequiredService<NpgsqlUnitOfWork>()));

            services.AddScoped<IUnitOfWork>(provider =>
                provider.GetRequiredService<NpgsqlUnitOfWork>());

            services.AddScoped<IStockUnitOfWork>(provider =>
                new StockUnitOfWorkAdapter(provider.GetRequiredService<NpgsqlUnitOfWork>()));

            // =========================================================
            // Contexte applicatif / sécurité
            // =========================================================
            services.AddSingleton<IUserContext, UserContext>();
            services.AddScoped<IAuditContext, AuditContext>();
            services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();

            // =========================================================
            // Logs / audit
            // =========================================================
            services.AddScoped<ILogRepository>(provider =>
                new LogRepository(ConnectionString));
            services.AddScoped<ILogAuditService, LogAuditService>();
            services.AddScoped<ILogQueryAppService, LogQueryAppService>();

            // =========================================================
            // Services métier transverses
            // =========================================================
            services.AddScoped<IUtilisateurService>(provider =>
                new UtilisateurService(ConnectionString)); services.AddScoped<IAuthAppService, AuthAppService>();
            services.AddScoped<IRendezVousPlanningService, RendezVousPlanningService>();
            services.AddScoped<ITemplateService, TemplateService>();
            services.AddScoped<IRendezVousWriteRepository, RendezVousWriteRepositoryAdapter>();

            // =========================================================
            // Repositories métier principaux
            // =========================================================
            services.AddScoped<IPatientRepository, PatientRepository>();
            services.AddScoped<IRendezVousRepository, RendezVousRepository>();

            // =========================================================
            // Module Patient - Handlers
            // =========================================================
            services.AddScoped<ICreerPatientHandler, CreerPatientHandler>();
            services.AddScoped<IMettreAJourPatientHandler, MettreAJourPatientHandler>();
            services.AddScoped<ISupprimerPatientHandler, SupprimerPatientHandler>();

            // =========================================================
            // Module RendezVous - Handlers
            // =========================================================
            services.AddScoped<ICreerRendezVousHandler, CreerRendezVousHandler>();
            services.AddScoped<IMettreAJourRendezVousHandler, MettreAJourRendezVousHandler>();
            services.AddScoped<ISupprimerRendezVousHandler, SupprimerRendezVousHandler>();
            services.AddScoped<IAnnulerRendezVousHandler, AnnulerRendezVousHandler>();
            services.AddScoped<IMarquerRendezVousCommeRealiseHandler, MarquerRendezVousCommeRealiseHandler>();

            // =========================================================
            // Facturation / Paiement - Repositories
            // =========================================================
            services.AddScoped<IPaiementInActeRepository, PaiementInActeRepository>();


            services.AddScoped<FactureActeRepository>();
            services.AddScoped<IFactureActeReadRepository>(provider =>
                provider.GetRequiredService<FactureActeRepository>());
            services.AddScoped<IFactureActeWriteRepository>(provider =>
                provider.GetRequiredService<FactureActeRepository>());

            services.AddScoped<IFactureGlobaleRepository, FactureGlobaleRepository>();
            services.AddScoped<IFactureGlobaleAggregateRepository, FactureGlobaleAggregateRepository>();

            services.AddScoped<IPaiementReadRepository>(provider =>
                (IPaiementReadRepository)provider.GetRequiredService<IPaiementInActeRepository>());
            // IReadPaiementRepository (nouveau repository de lecture dédié)
            services.AddScoped<IReadPaiementRepository, PaiementReadRepository>();

            // =========================================================
            // Facturation / Paiement - Services
            // =========================================================
            services.AddScoped<IFacturationRecalculationService, FacturationRecalculationService>();
            services.AddScoped<IFactureGlobaleUniquenessService, FactureGlobaleUniquenessService>();

            // =========================================================
            // Facturation / Paiement - Query services
            // =========================================================
            services.AddScoped<IFactureActeQueryService, FactureActeQueryService>();
            services.AddScoped<IFactureGlobaleQueryService, FactureGlobaleQueryService>();
            services.AddScoped<IPaiementQueryService, PaiementQueryService>();

            // =========================================================
            // Facturation / Paiement - Validators
            // =========================================================
            services.AddScoped<IFactureActeCommandValidator, FactureActeCommandValidator>();
            services.AddScoped<IPaiementCommandValidator, PaiementCommandValidator>();

            // =========================================================
            // Facturation / Paiement - Handlers Acte
            // =========================================================
            services.AddScoped<ICreerFactureActeHandler, CreerFactureActeHandler>();
            services.AddScoped<IMettreAJourFactureActeHandler, MettreAJourFactureActeHandler>();
            services.AddScoped<ISupprimerFactureActeHandler, SupprimerFactureActeHandler>();

            // =========================================================
            // Facturation / Paiement - Handlers Paiement
            // =========================================================
            services.AddScoped<IEnregistrerPaiementHandler, EnregistrerPaiementHandler>();
            services.AddScoped<ISupprimerPaiementHandler, SupprimerPaiementHandler>();

            // =========================================================
            // Facturation globale - Handlers
            // =========================================================
            services.AddScoped<ICreerFactureGlobaleHandler, CreerFactureGlobaleHandler>();
            services.AddScoped<IRenommerFactureGlobaleHandler, RenommerFactureGlobaleHandler>();
            services.AddScoped<IRecalculerFactureGlobaleHandler, RecalculerFactureGlobaleHandler>();
            services.AddScoped<IChangerStatutFactureGlobaleHandler, ChangerStatutFactureGlobaleHandler>();
            services.AddScoped<ISupprimerFactureGlobaleHandler, SupprimerFactureGlobaleHandler>();
            // Facturation / Paiement - Handler de requete par date
            services.AddScoped<IRechercherPaiementsParDateHandler, RechercherPaiementsParDateHandler>();
            services.AddScoped<IRechercherPaiementsParPeriodeHandler, RechercherPaiementsParPeriodeHandler>();


            // =========================================================
            // Facturation / Paiement - AppServices
            // =========================================================
            services.AddScoped<IFactureActeAppService, FactureActeAppService>();
            services.AddScoped<IFactureGlobaleAppService, FactureGlobaleAppService>();
            services.AddScoped<IPaiementAppService, PaiementAppService>();

            // =========================================================
            // Ordonnance / Modèle ordonnance - Repositories
            // =========================================================
            services.AddScoped<OrdonnanceRepository>();
            services.AddScoped<IOrdonnanceReadRepository>(provider =>
                provider.GetRequiredService<OrdonnanceRepository>());
            services.AddScoped<IOrdonnanceWriteRepository>(provider =>
                provider.GetRequiredService<OrdonnanceRepository>());

            services.AddScoped<IModeleOrdonnanceRepository, ModeleOrdonnanceRepository>();

            // =========================================================
            // Ordonnance / Modèle ordonnance - Validators
            // =========================================================
            services.AddScoped<IOrdonnanceCommandValidator, OrdonnanceCommandValidator>();
            services.AddScoped<IModeleOrdonnanceCommandValidator, ModeleOrdonnanceCommandValidator>();

            // =========================================================
            // Ordonnance / Modèle ordonnance - Query services
            // =========================================================
            services.AddScoped<IOrdonnanceQueryService, OrdonnanceQueryService>();
            services.AddScoped<IModeleOrdonnanceQueryService, ModeleOrdonnanceQueryService>();

            // =========================================================
            // Ordonnance / Modèle ordonnance - Handlers
            // =========================================================
            services.AddScoped<ICreerOrdonnanceHandler, CreerOrdonnanceHandler>();
            services.AddScoped<IMettreAJourOrdonnanceHandler, MettreAJourOrdonnanceHandler>();
            services.AddScoped<IFinaliserOrdonnanceHandler, FinaliserOrdonnanceHandler>();
            services.AddScoped<IRepasserOrdonnanceEnBrouillonHandler, RepasserOrdonnanceEnBrouillonHandler>();
            services.AddScoped<IMarquerOrdonnanceImprimeeHandler, MarquerOrdonnanceImprimeeHandler>();
            services.AddScoped<IAnnulerOrdonnanceHandler, AnnulerOrdonnanceHandler>();
            services.AddScoped<ISupprimerOrdonnanceHandler, SupprimerOrdonnanceHandler>();

            services.AddScoped<ICreerModeleOrdonnanceHandler, CreerModeleOrdonnanceHandler>();
            services.AddScoped<IMettreAJourModeleOrdonnanceHandler, MettreAJourModeleOrdonnanceHandler>();
            services.AddScoped<IActiverModeleOrdonnanceHandler, ActiverModeleOrdonnanceHandler>();
            services.AddScoped<IDesactiverModeleOrdonnanceHandler, DesactiverModeleOrdonnanceHandler>();

            // =========================================================
            // Ordonnance / impression
            // =========================================================
            services.AddScoped<IOrdonnanceDocumentComposer, OrdonnanceDocumentComposer>();
            services.AddScoped<IOrdonnancePrintService, OrdonnancePrintService>();
            services.AddScoped<IOrdonnancePrintModelResolver, OrdonnancePrintModelResolver>();
            services.AddScoped<IOrdonnancePrintPreparationService, OrdonnancePrintPreparationService>();
            services.AddScoped<IOrdonnancePrintWorkflow, OrdonnancePrintWorkflowWinForms>();

            // =========================================================
            // Ordonnance / Modèle ordonnance - AppServices
            // =========================================================
            services.AddScoped<IOrdonnanceAppService, OrdonnanceAppService>();
            services.AddScoped<IModeleOrdonnanceAppService, ModeleOrdonnanceAppService>();

            // =========================================================
            // AppServices principaux
            // =========================================================
            services.AddScoped<IPatientAppService, PatientAppService>();
            services.AddScoped<IRendezVousAppService, RendezVousAppService>();
            services.AddScoped<IUtilisateurAppService, UtilisateurAppService>();

            // =========================================================
            // STOCK - Repositories lecture
            // =========================================================
            services.AddScoped<IStockQueries>(provider =>
            {
                var uow = provider.GetRequiredService<NpgsqlUnitOfWork>();
                return new StockReadRepository(uow.Connection);
            });

            services.AddScoped<IConsommationQueries>(provider =>
            {
                var uow = provider.GetRequiredService<NpgsqlUnitOfWork>();
                return new ConsommationReadRepository(uow.Connection);
            });

            services.AddScoped<IMouvementStockQueries>(provider =>
            {
                var uow = provider.GetRequiredService<NpgsqlUnitOfWork>();
                return new MouvementStockReadRepository(uow.Connection);
            });

            services.AddScoped<IConsommationJournalQueryService>(provider =>
            {
                var uow = provider.GetRequiredService<NpgsqlUnitOfWork>();
                return new ConsommationJournalQueryService(uow.Connection);
            });

            // =========================================================
            // STOCK - Repositories écriture
            // =========================================================
            services.AddScoped<IStockCommandRepository>(provider =>
            {
                var uow = provider.GetRequiredService<NpgsqlUnitOfWork>();
                return new StockWriteRepository(uow.Connection, uow.CurrentTransaction);
            });

            services.AddScoped<IMouvementStockCommandRepository>(provider =>
            {
                var uow = provider.GetRequiredService<NpgsqlUnitOfWork>();
                return new MouvementStockWriteRepository(uow.Connection, uow.CurrentTransaction);
            });

            services.AddScoped<IConsommationWriteRepository>(provider =>
            {
                var uow = provider.GetRequiredService<NpgsqlUnitOfWork>();
                return new ConsommationWriteRepository(uow.Connection, uow.CurrentTransaction);
            });

            services.AddScoped<IConsommationCommandRepository>(provider =>
                new ConsommationCommandRepositoryAdapter(
                    provider.GetRequiredService<IConsommationWriteRepository>()));

            // =========================================================
            // STOCK - Services métier / audit
            // =========================================================
            services.AddScoped<IStockAuditLabelBuilder, StockAuditLabelBuilder>();

            // =========================================================
            // STOCK - Handlers
            // =========================================================
            services.AddScoped<ICreerArticleStockHandler, CreerArticleStockHandler>();
            services.AddScoped<IMettreAJourArticleStockHandler, MettreAJourArticleStockHandler>();
            services.AddScoped<IActiverArticleStockHandler, ActiverArticleStockHandler>();
            services.AddScoped<IDesactiverArticleStockHandler, DesactiverArticleStockHandler>();
            services.AddScoped<IEnregistrerConsommationStockHandler, EnregistrerConsommationStockHandler>();
            services.AddScoped<IEnregistrerEntreeStockHandler, EnregistrerEntreeStockHandler>();
            services.AddScoped<IAjusterStockHandler, AjusterStockHandler>();

            // =========================================================
            // STOCK - AppServices
            // =========================================================
            services.AddScoped<IStockModuleAppService, StockModuleAppService>();
            services.AddScoped<IConsommationQueryAppService, ConsommationQueryAppService>();

            // =========================================================
            // Form factory
            // =========================================================
            services.AddScoped<IFormFactory, FormFactory>();

            // =========================================================
            // Formulaires stock
            // =========================================================
            services.AddTransient<StockListForm>();
            services.AddTransient<StockEditForm>();
            services.AddTransient<StockPickerForm>();
            services.AddTransient<StockConsumptionForm>();
            services.AddTransient<ConsommationListForm>();

            // =========================================================
            // Formulaires sécurité / shell
            // =========================================================
            services.AddTransient<LoginForm>();
            services.AddTransient<MainForm>();
            services.AddTransient<LogsForm>();

            // =========================================================
            // Formulaires patients
            // =========================================================
            services.AddTransient<PatientListForm>();
            services.AddTransient<PatientEditForm>();
            services.AddTransient<PatientPickerForm>();

            // =========================================================
            // Formulaires rendez-vous
            // =========================================================
            services.AddTransient<RendezVousListForm>();
            services.AddTransient<RendezVousEditForm>();

            // =========================================================
            // Formulaires utilisateurs
            // =========================================================
            services.AddTransient<UtilisateurListForm>();
            services.AddTransient<UtilisateurEditForm>();

            // =========================================================
            // Formulaires facturation / paiements
            // =========================================================
            services.AddTransient<ActeFactureEditForm>();
            services.AddTransient<ActesPaiementPatientHistoryForm>();
            services.AddTransient<PaiementEditForm>();
            services.AddTransient<PaiementHistoryForm>();
            services.AddTransient<FactureGlobaleManagementForm>();
            services.AddTransient<PaiementListForm>();
            services.AddTransient<ActeFactureListForm>();

            // =========================================================
            // Formulaires ordonnances
            // =========================================================
            services.AddTransient<OrdonnanceListForm>();
            services.AddTransient<OrdonnanceEditForm>();
            services.AddTransient<ModeleOrdonnanceListForm>();
            services.AddTransient<ModeleOrdonnanceEditForm>();
            services.AddTransient<ModeleOrdonnancePickerForm>();
        }
    }
}