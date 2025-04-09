using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAlong.Logic.DTO;
using RideAlong.Logic.IRepositories;
using Microsoft.Data.SqlClient;

namespace RideAlong.Data.Repositories
{
    public class FestivalRepository : IFestivalRepository
    {
        private readonly string _connectionString;
        public FestivalRepository(string connectionString)
        {
            _connectionString = connectionString;
        }
        //public List<FestivalDto> FestivalsList()
        //{
        //    List<FestivalDto> festivals = new List<FestivalDto>();
        //    using (SqlConnection con = new SqlConnection(_connectionString))
        //    {
        //        SqlCommand cmd = new SqlCommand("SELECT id, festival_name, latitude, longitude, address, music_type, description, picture FROM festivals", con);
        //        con.Open();
        //        SqlDataReader reader = cmd.ExecuteReader();
        //        while (reader.Read()) 
        //        {
        //            FestivalDto festival = new FestivalDto
        //            {
        //                FestivalId = reader.GetInt32(0),
        //                FestivalName = reader.GetString(1),
        //                Latitude = reader.GetInt32(2),
        //                Longitude = reader.GetInt32(3),
        //                Address = reader.GetString(4),
        //                MusicType = reader.GetString(5),
        //                Description = reader.GetString(6),
        //                Picture = reader.GetString(7)
        //            };
        //            festivals.Add(festival);
        //        }
        //        con.Close(); 
        //    }
        //    return festivals;

        //}
        public List<FestivalDto> FestivalsList(string searchTerm = null)
        {
            List<FestivalDto> festivals = new List<FestivalDto>();
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "SELECT id, festival_name, latitude, longitude, address, music_type, description, picture FROM festivals";
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    query += " WHERE festival_name LIKE @searchTerm";
                }

                SqlCommand cmd = new SqlCommand(query, con);
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    cmd.Parameters.AddWithValue("@searchTerm", "%" + searchTerm + "%");
                }

                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        FestivalDto festival = new FestivalDto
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
                        festivals.Add(festival);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("An error occurred: " + ex.Message);
                }
                finally
                {
                    con.Close();
                }
            }
            return festivals;
        }
    }
}
