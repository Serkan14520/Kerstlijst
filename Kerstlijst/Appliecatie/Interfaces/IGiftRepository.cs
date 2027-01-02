using System;
using System.Collections.Generic;
using System.Text;
using Kerstlijst.Domain.Entities;

namespace Kerstlijst.Appliecatie.Interfaces
{
    public interface IGiftRepository
    {

        public Task<IEnumerable<Gift>> GetAllGiftsAsync();
        public Task<Gift> GetGiftByIdAsync(int id);
        public Task<Gift> AddGiftAsync(Gift gift);
        public Task UpdateGiftAsync(int id, Gift gift);
        Task<Gift> CreateGiftAsync(Gift gift);
    }
}
