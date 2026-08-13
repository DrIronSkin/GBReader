using System.Data.Common;
using System.Data;
using MySql.Data.MySqlClient;

namespace GBReaderTrolioA.Infrastructure.ado.net
{
    public class SqlProjectStorageFactory  {

        private DbProviderFactory _factory;

        private string _connectionString;

        public SqlProjectStorageFactory(string connectionString)
        {
            
                DbProviderFactories.RegisterFactory("MySql", MySqlClientFactory.Instance);
                _factory = DbProviderFactories.GetFactory("MySql");
                _connectionString = connectionString;
           
        }

        public SqlProjectStorage newStorage()
        {
            try
            {
                IDbConnection con = _factory.CreateConnection();
                con.ConnectionString = _connectionString;
                con.Open();
                return new SqlProjectStorage(con);
            }catch(ArgumentException ex)
            {
                throw new InvalidConnectionStringException(ex);
            }
            catch (Exception ex)
            {
                throw new UnableToConnectException(ex);
            }
        }

        public SqlPagesStorage newPages()
        {
            try
            {
                IDbConnection con = _factory.CreateConnection();
                con.ConnectionString = _connectionString;
                con.Open();
                return new SqlPagesStorage(con);
            }
            catch (ArgumentException ex)
            {
                throw new InvalidConnectionStringException(ex);
            }
            catch (Exception ex)
            {
                throw new UnableToConnectException(ex);
            }
        }


    }


    public class UnableToConnectException : Exception
    {
        public UnableToConnectException(Exception sqlException)
            : base("Unable to establish connection to db", sqlException)
        { }
    }

    public class ProviderNotFoundException : Exception
    {
        public ProviderNotFoundException(string s, Exception argumentException)
            : base(s, argumentException)
        {
        }
    }

    public class InvalidConnectionStringException : Exception
    {
        public InvalidConnectionStringException(Exception argumentException)
            : base("Unable to use this connection string", argumentException)
        {
        }
    }

}
