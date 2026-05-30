using arcana_exchange_cs.Data;
using arcana_exchange_cs.DTOs;
using arcana_exchange_cs.Entities;
using arcana_exchange_cs.Mappers;
using arcana_exchange_cs.Utils.Enums;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.EntityFrameworkCore;
using System.Runtime.InteropServices;

namespace arcana_exchange_cs.Services
{
    public class PlayerCardService(AppDbContext context)
    {
        private readonly AppDbContext _context = context;

        internal async Task ReplacePlayerCardsAsync(long playerId, List<PlayerCard> newCards)
        {
            await _context.PlayerCards
                .Where(pc => pc.PlayerId == playerId)
                .ExecuteDeleteAsync();
            await _context.PlayerCards.AddRangeAsync(newCards);
        }
    }
}
