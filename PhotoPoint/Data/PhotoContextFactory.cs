using Microsoft.EntityFrameworkCore;

namespace PhotoPoint.Data
{
    public class PhotoContextFactory
    {
        private const string ConnectionString = "Server=Srv2\\pupils;DataBase=PhotoPoint;Integrated Security=SSPI;Persist Security Info=False;TrustServerCertificate=True;";

        public static PhotoContext CreateContext()
        {
            var optionsBuilder = new DbContextOptionsBuilder<PhotoContext>();
            optionsBuilder.UseSqlServer(ConnectionString);
            return new PhotoContext(optionsBuilder.Options);
        }
    }
}
