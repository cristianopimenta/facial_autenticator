using FacialCDP.Application.Interfaces;
using FacialCDP.Domain.Entities;
using FacialCDP.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace FacialCDP.Infrastructure.Repositories
{
    public class PessoaRepository : IPessoaRepository
    {
        private readonly AppDbContext _context;

        public PessoaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<Pessoa>> GetPessoasComFaceAsync()
        {
            return await _context.Pessoas
                .Include(p => p.Faces)
                .Where(p => p.Faces.Any(f => !f.SyncError))
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Pessoa?> GetByIdAsync(int id)
        {
            return await _context.Pessoas
                .Include(p => p.Faces)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task AtualizarAsync(Pessoa pessoa)
        {
            _context.Pessoas.Update(pessoa);
            await Task.CompletedTask;
        }
    }
}
