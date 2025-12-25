namespace StudyMaterialsExchange
{
    public class AppDbContext : DbContext
    {
        private DbSet<StudyMaterial> StudyMaterials;

        public void SetstudyMaterials(DbSet<StudyMaterial> value)
        {
            SetstudyMaterials(value);
        }

        public AppDbContext(DbSet<StudyMaterial> studyMaterials)
        {
            StudyMaterials = studyMaterials;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Используем SQL Server LocalDB (изменяйте строку подключения по необходимости)
            string connectionString = "Server=.\\SQLEXPRESS;Database=StudyMaterialsDB;Trusted_Connection=True;";
            optionsBuilder.UseSqlServer(connectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<StudyMaterial>()
                .HasIndex(sm => sm.Subject);

            modelBuilder.Entity<StudyMaterial>()
                .HasIndex(sm => sm.Author);
        }
    }
}