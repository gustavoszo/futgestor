using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FutGestorCurso.Models;
using FutGestorCurso.Repositories;

namespace FutGestorCurso.Services
{
    public class ClubService
    {
        public readonly ClubRepository ClubRepository; 
        
        public ClubService(ClubRepository clubRepository)
        {
            ClubRepository = clubRepository;
        }

        public void Create(Club club)
        {
            ClubRepository.Create(club);
        }

        public void Update(Club club)
        {
            ClubRepository.Update(club);
        }

        public List<Club> GetAll()
        {
            return ClubRepository.GetAll();
        }

        public Club GetById(int id)
        {
            return ClubRepository.GetById(id);
        }

        public void DeleteById(int id)
        {
            ClubRepository.DeleteById(id);
        }

    }
}
