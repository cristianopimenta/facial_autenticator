using FacialCDP.Application.Interfaces;
using FacialCDP.Domain.Entities;
using FacialCDP.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace FacialCDP.Infrastructure.Repositories
{
    public class TotenRepository : ITotenRepository
    {
        private readonly AppDbContext _context;

        public TotenRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Toten?> GetByIdAsync(int id)
        {
            return await _context.Totens
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == id);
        }
    }
}
