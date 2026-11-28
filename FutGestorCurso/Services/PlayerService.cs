using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FutGestorCurso.Models;
using FutGestorCurso.Repositories;

namespace FutGestorCurso.Services
{
    public class PlayerService
    {
        public readonly PlayerRepository PlayerRepository;
        public readonly ClubService ClubService;

        public PlayerService(PlayerRepository playerRepository, ClubService clubService)
        {
            PlayerRepository = playerRepository;
            ClubService = clubService;
        }

        public void Create(Player player) => PlayerRepository.Create(player);

        public List<Player> GetAll()
        {
            var players = PlayerRepository.GetAll();
            
            foreach (var player in players)
                player.Club = ClubService.GetById(player.Club.Id);

            return players;
        }

        public List<Player> GetAllByClub(Club club) => PlayerRepository.GetAllByClub(club);

        internal void Update(Player player)
        {
            PlayerRepository.Update(player);
        }

        public void Delete(int id)
        {
            PlayerRepository.DeleteById(id);
        }
    }
}
