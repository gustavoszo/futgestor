using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FutGestorCurso.Database;
using FutGestorCurso.Models;
using MySqlConnector;
using static FutGestorCurso.Models.Player;

namespace FutGestorCurso.Repositories
{
    public class PlayerRepository
    {
        public readonly MySqlConnection Connection;

        public PlayerRepository()
        {
            Connection = Db.GetConnection();
        }

        public void Create(Player player)
        {
            Connection.Open();
            MySqlTransaction transaction = null;

            try
            {
                transaction = Connection.BeginTransaction();

                string query = @"INSERT INTO players(name, position, shirt_number, birth_date, club_id)
                               VALUES (@name, @position, @shirt_number, @birth_date, @club_id)";

                MySqlCommand command = new MySqlCommand(query, Connection, transaction);
                command.Parameters.AddWithValue("@name", player.Name);
                command.Parameters.AddWithValue("@position", player.Position.ToString());
                command.Parameters.AddWithValue("@shirt_number", player.Number);
                command.Parameters.Add("@birth_date", MySqlDbType.Date).Value = player.Date.Date;
                command.Parameters.AddWithValue("@club_id", player.Club.Id);

                command.ExecuteNonQuery();
                transaction.Commit();

            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                throw new Exception("Ocorreu um erro ao tentar salvar o jogador: " + ex.Message);
            }
            finally 
            { Connection.Close(); }
        }

        public List<Player> GetAll()
        {
            List<Player> players = new List<Player>();
            Connection.Open();

            try
            {
                string query = "SELECT * FROM players";

                MySqlCommand command = new MySqlCommand(query, Connection);

                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        players.Add(
                            new Player(
                                reader.GetInt32("id"),
                                reader.GetString("name"),
                                Enum.Parse<POSITION>(reader.GetString("position")),
                                reader.GetInt32("shirt_number"),
                                reader.GetDateTime("birth_date"),
                                new Club()
                                {
                                    Id = reader.GetInt32("club_id"),
                                }
                            )
                        );
                    }
                }
                return players;
            }
            catch (Exception ex)
            {
                throw new Exception("Ocorreu um erro ao buscar os jogadores: " + ex.Message);
            }
            finally
            { Connection.Close(); }
        }

        public List<Player> GetAllByClub(Club club)
        {
            List<Player> players = new List<Player>();
            Connection.Open();

            try
            {
                string query = "SELECT * FROM players WHERE club_id = @club_id";

                MySqlCommand command = new MySqlCommand(query, Connection);
                command.Parameters.AddWithValue("@club_id", club.Id);

                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        players.Add(
                            new Player(
                                reader.GetInt32("id"),
                                reader.GetString("name"),
                                Enum.Parse<POSITION>(reader.GetString("position")),
                                reader.GetInt32("shirt_number"),
                                reader.GetDateTime("birth_date"),
                                club
                            )
                        );
                    }
                }
                return players;
            }
            catch (Exception ex)
            {
                throw new Exception("Ocorreu um erro ao buscar os jogadores: " + ex.Message);
            }
            finally
            { Connection.Close(); }
        }

        internal void Update(Player player)
        {
            Connection.Open();
            MySqlTransaction transaction = null;

            try
            {
                transaction = Connection.BeginTransaction();

                string query = @"UPDATE players
                               SET name = @name, position = @position, shirt_number = @number, birth_date = @birth, club_id = @club_id
                               WHERE id = @id";

                MySqlCommand command = new MySqlCommand(query, Connection, transaction);
                command.Parameters.AddWithValue("@name", player.Name);
                command.Parameters.AddWithValue("@position", player.Position);
                command.Parameters.AddWithValue("@number", player.Number);
                command.Parameters.AddWithValue("@birth", player.Date);
                command.Parameters.AddWithValue("@club_id", player.Club.Id);
                command.Parameters.AddWithValue("@id", player.Id);

                command.ExecuteNonQuery();
                transaction.Commit();
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                throw new Exception("Ocorreu um erro ao tentar atualizar o jogador" + ex.Message);
            }
            finally 
            { Connection.Close(); }
        }

        public void DeleteById(int id)
        {
            Connection.Open();
            MySqlTransaction transaction = null;

            try
            {
                transaction = Connection.BeginTransaction();

                string query = @"DELETE FROM players WHERE id = @id";

                MySqlCommand command = new MySqlCommand(query, Connection, transaction);
                command.Parameters.AddWithValue("@id", id);

                command.ExecuteNonQuery();
                transaction.Commit();
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                throw new Exception("Ocorreu um erro ao tentar remover o jogador: " + ex.Message);
            }
            finally 
            { Connection.Close(); }
        }

    }
}
