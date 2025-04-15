using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAlong.Logic.DTO;
using RideAlong.Logic.IRepositories;
using Microsoft.Data.SqlClient;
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
        public List<FestivalModel> GetFestivalsByName(string name) {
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
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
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
                    Console.WriteLine(ex.Message);
                }
                finally { con.Close();  }
            }
            return festivals;
        }
        public FestivalModel GetFestivalById(int festivalId)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "SELECT id, festival_name, latitude, longitude, address, music_type, description, picture FROM festivals WHERE id = @id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", festivalId);

                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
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
                    Console.WriteLine($"Error in GetFestivalById: {ex.Message}");
                }
                finally
                {
                    con.Close();
                }

            }
            return null; 
        }
    }
}
