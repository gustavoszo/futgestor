using FutGestorCurso.Database;
using FutGestorCurso.Models;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace FutGestorCurso.Repositories
{
    public class ClubRepository
    {

        public readonly MySqlConnection Connection;

        public ClubRepository()
        {
            Connection = Db.GetConnection();
        }

        public void Create(Club club)
        {
            Connection.Open();
            MySqlTransaction transaction = null;

            try
            {
                transaction = Connection.BeginTransaction();

                string query = @"INSERT INTO clubs(name, city, stadium, foundation_year)
                               VALUES (@name, @city, @stadium, @foundation)";
                                
                MySqlCommand command = new MySqlCommand(query, Connection, transaction);
                command.Parameters.AddWithValue("@name", club.Name);
                command.Parameters.AddWithValue("@city", club.City);
                command.Parameters.AddWithValue("@stadium", club.Stadium);
                command.Parameters.AddWithValue("@foundation", club.Foundation);
                
                command.ExecuteNonQuery();
                transaction.Commit();

            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                throw new Exception("Ocorreu um erro ao tentar salvar o clube: " + ex.Message);
            }
            finally
            {
                Connection.Close();
            }
        }

        public List<Club> GetAll()
        {
            List<Club> clubs = new List<Club>();
            Connection.Open();

            try
            {
                string query = "SELECT * FROM clubs";

                MySqlCommand command = new MySqlCommand(query, Connection);

                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        clubs.Add(
                            new Club(
                                reader.GetInt32("id"),
                                reader.GetString("name"),
                                reader.GetString("city"),
                                reader.GetString("stadium"),
                                reader.GetInt32("foundation_year"))
                        );
                    }
                }
                return clubs;
            }
            catch (Exception ex)
            {
                throw new Exception("Ocorreu um erro ao buscar os clubes: " + ex.Message);
            }
            finally
            { Connection.Close(); }
        }

        public void Update(Club club)
        {
            Connection.Open();
            MySqlTransaction transaction = null;

            try
            {
                transaction = Connection.BeginTransaction();

                string query = @"UPDATE clubs
                               SET name = @name, city = @city, stadium = @stadium, foundation_year = @foundation
                               WHERE id = @id";

                MySqlCommand command = new MySqlCommand(query, Connection, transaction);
                command.Parameters.AddWithValue("@name", club.Name);
                command.Parameters.AddWithValue("@city", club.City);
                command.Parameters.AddWithValue("@stadium", club.Stadium);
                command.Parameters.AddWithValue("@foundation", club.Foundation);
                command.Parameters.AddWithValue("@id", club.Id);

                command.ExecuteNonQuery();
                transaction.Commit();

            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                throw new Exception("Ocorreu um erro ao tentar atualizar o clube: " + ex.Message);
            }
            finally
            {
                Connection.Close();
            }
        }

        internal void DeleteById(int id)
        {
            Connection.Open();
            MySqlTransaction transaction = null;

            try
            {
                transaction = Connection.BeginTransaction();

                string query = @"DELETE FROM clubs WHERE id = @id";

                MySqlCommand command = new MySqlCommand(query, Connection, transaction);
                command.Parameters.AddWithValue("@id", id);

                command.ExecuteNonQuery();
                transaction.Commit();
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                throw new Exception("Ocorreu um erro ao tentar remover o clube: " + ex.Message);
            }
            finally
            {
                Connection.Close();
            }
        }

        internal Club GetById(int id)
        {
            Connection.Open();

            try
            {
                string query = @"SELECT * FROM clubs
                               WHERE id = @id";

                MySqlCommand command = new MySqlCommand(query, Connection);
                command.Parameters.AddWithValue("@id", id);

                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Club(
                             reader.GetInt32("id"),
                             reader.GetString("name"),
                             reader.GetString("city"),
                             reader.GetString("stadium"),
                             reader.GetInt32("foundation_year")
                        );
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                throw new Exception("Ocorreu um erro ao buscar o clube por id: " + ex.Message);
            }
            finally
            { Connection.Close(); }
        }
    }
}
