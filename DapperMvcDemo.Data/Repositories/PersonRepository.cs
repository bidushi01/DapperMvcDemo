using Dapper;
using DapperMvcDemo.Data.Models;
using System.Data;
using Microsoft.Data.SqlClient;

namespace DapperMvcDemo.Data.Repositories
{
    public class PersonRepository : IPersonRepository
    {
        private readonly string _connectionString;

        public PersonRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<IEnumerable<Person>> GetAllAsync()
        {
            using IDbConnection connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<Person>("sp_get_people", commandType: CommandType.StoredProcedure);
        }

        public async Task<Person?> GetByIdAsync(int id)
        {
            using IDbConnection connection = new SqlConnection(_connectionString);
            var parameters = new DynamicParameters();
            parameters.Add("@id", id);
            var result = await connection.QueryFirstOrDefaultAsync<Person>("sp_get_person", parameters, commandType: CommandType.StoredProcedure);
            return result;
        }

        public async Task<int> CreateAsync(Person person)
        {
            using IDbConnection connection = new SqlConnection(_connectionString);
            var parameters = new DynamicParameters();
            parameters.Add("@name", person.Name);
            parameters.Add("@email", person.Email);
            parameters.Add("@address", person.Address);
            return await connection.ExecuteAsync("sp_create_person", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<int> UpdateAsync(Person person)
        {
            using IDbConnection connection = new SqlConnection(_connectionString);
            var parameters = new DynamicParameters();
            parameters.Add("@id", person.ID);
            parameters.Add("@name", person.Name);
            parameters.Add("@email", person.Email);
            parameters.Add("@address", person.Address);
            return await connection.ExecuteAsync("sp_update_person", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<int> DeleteAsync(int id)
        {
            using IDbConnection connection = new SqlConnection(_connectionString);
            var parameters = new DynamicParameters();
            parameters.Add("@id", id);
            return await connection.ExecuteAsync("sp_delete_person", parameters, commandType: CommandType.StoredProcedure);
        }
    }
}

