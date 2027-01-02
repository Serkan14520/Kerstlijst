using System;
using System.Collections.Generic;
using System.Text;
using Kerstlijst.Appliecatie.DTO_S;
namespace Kerstlijst.Appliecatie.Interfaces
{
    public interface IGiftService
    {

        public GiftDTO GetGiftById(int id);
        public List<GiftDTO> GetAllGifts();

        public GiftDTO CreateGift(GiftDTO giftDTO);

        public GiftDTO UpdateGift(int id, GiftDTO giftDTO);


    }
}
