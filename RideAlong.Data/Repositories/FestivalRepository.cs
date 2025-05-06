using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using RideAlong.Logic.IRepositories;
using RideAlong.Logic.Models;

namespace RideAlong.Data.Repositories
{
    public class FestivalRepository : IFestivalRepository
    {
        private readonly string _connectionString;

        public FestivalRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<List<FestivalModel>> GetAllAsync()
        {
            return await GetFestivalsByNameAsync(null);
        }

        public async Task<FestivalModel> GetByIdAsync(int id)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "SELECT id, festival_name, latitude, longitude, address, music_type, description, picture FROM festivals WHERE id = @id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);

                try
                {
                    await con.OpenAsync();
                    SqlDataReader reader = await cmd.ExecuteReaderAsync();
                    if (await reader.ReadAsync())
                    {
                        return new FestivalModel
                        {
                            FestivalId = reader.GetInt32(0),
                            FestivalName = reader.GetString(1),
                            Latitude = reader.GetInt32(2),
                            Longitude = reader.GetInt32(3),
                            Address = reader.GetString(4),
                            MusicType = reader.GetString(5),
                            Description = reader.GetString(6),
                            Picture = reader.GetString(7)
                        };
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in GetByIdAsync: {ex.Message}");
                }
                finally
                {
                    await con.CloseAsync();
                }
            }
            return null;
        }

        public async Task<List<FestivalModel>> GetFestivalsByNameAsync(string name)
        {
            List<FestivalModel> festivals = new List<FestivalModel>();
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "SELECT id, festival_name, latitude, longitude, address, music_type, description, picture FROM festivals";
                if (!string.IsNullOrEmpty(name))
                {
                    query += " WHERE festival_name LIKE @name";
                }
                SqlCommand cmd = new SqlCommand(query, con);
                if (!string.IsNullOrEmpty(name))
                {
                    cmd.Parameters.AddWithValue("@name", "%" + name + "%");
                }
                try
                {
                    await con.OpenAsync();
                    SqlDataReader reader = await cmd.ExecuteReaderAsync();
                    while (await reader.ReadAsync())
                    {
                        festivals.Add(new FestivalModel()
                        {
                            FestivalId = reader.GetInt32(0),
                            FestivalName = reader.GetString(1),
                            Latitude = reader.GetInt32(2),
                            Longitude = reader.GetInt32(3),
                            Address = reader.GetString(4),
                            MusicType = reader.GetString(5),
                            Description = reader.GetString(6),
                            Picture = reader.GetString(7)
                        });
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in GetFestivalsByNameAsync: {ex.Message}");
                }
                finally
                {
                    await con.CloseAsync();
                }
            }
            return festivals;
        }

        public async Task AddAsync(FestivalModel entity)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = @"INSERT INTO festivals (festival_name, latitude, longitude, address, music_type, description, picture) 
                                VALUES (@name, @latitude, @longitude, @address, @musicType, @description, @picture)";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@name", entity.FestivalName);
                cmd.Parameters.AddWithValue("@latitude", entity.Latitude);
                cmd.Parameters.AddWithValue("@longitude", entity.Longitude);
                cmd.Parameters.AddWithValue("@address", entity.Address);
                cmd.Parameters.AddWithValue("@musicType", entity.MusicType);
                cmd.Parameters.AddWithValue("@description", entity.Description);
                cmd.Parameters.AddWithValue("@picture", entity.Picture);

                try
                {
                    await con.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in AddAsync: {ex.Message}");
                }
                finally
                {
                    await con.CloseAsync();
                }
            }
        }

        public async Task UpdateAsync(FestivalModel entity)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = @"UPDATE festivals 
                                SET festival_name = @name, 
                                    latitude = @latitude, 
                                    longitude = @longitude, 
                                    address = @address, 
                                    music_type = @musicType, 
                                    description = @description, 
                                    picture = @picture 
                                WHERE id = @id";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@id", entity.FestivalId);
                cmd.Parameters.AddWithValue("@name", entity.FestivalName);
                cmd.Parameters.AddWithValue("@latitude", entity.Latitude);
                cmd.Parameters.AddWithValue("@longitude", entity.Longitude);
                cmd.Parameters.AddWithValue("@address", entity.Address);
                cmd.Parameters.AddWithValue("@musicType", entity.MusicType);
                cmd.Parameters.AddWithValue("@description", entity.Description);
                cmd.Parameters.AddWithValue("@picture", entity.Picture);

                try
                {
                    await con.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in UpdateAsync: {ex.Message}");
                }
                finally
                {
                    await con.CloseAsync();
                }
            }
        }

        public async Task DeleteAsync(int id)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "DELETE FROM festivals WHERE id = @id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);

                try
                {
                    await con.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in DeleteAsync: {ex.Message}");
                }
                finally
                {
                    await con.CloseAsync();
                }
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "SELECT COUNT(1) FROM festivals WHERE id = @id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);

                try
                {
                    await con.OpenAsync();
                    int count = (int)await cmd.ExecuteScalarAsync();
                    return count > 0;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in ExistsAsync: {ex.Message}");
                    return false;
                }
                finally
                {
                    await con.CloseAsync();
                }
            }
        }
    }
}