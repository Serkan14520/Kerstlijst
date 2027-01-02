using System;
using System.Collections.Generic;
using System.Text;
using Kerstlijst.Appliecatie.DTO_S;
namespace Kerstlijst.Appliecatie.Interfaces
{
    public interface IGiftService
    {

        public Task<GiftDTO> GetGiftByIdAsync(int id);
        public Task<List<GiftDTO>> GetAllGiftsAsync();

        public Task<GiftDTO> CreateGiftAsync(GiftDTO giftDTO);

        public Task<GiftDTO> UpdateGiftAsync(int id, GiftDTO giftDTO);


    }
}
