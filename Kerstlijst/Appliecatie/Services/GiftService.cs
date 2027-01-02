using Kerstlijst.Appliecatie.DTO_S;
using Kerstlijst.Appliecatie.Interfaces;
using Kerstlijst.Domain.Entities;

namespace Kerstlijst.Appliecatie.Services
{
    public class GiftService : IGiftService
    {
        private readonly IGiftRepository _giftRepository;

        public GiftService(IGiftRepository repository)
        {
            _giftRepository = repository;
        }

        public async Task<GiftDTO> GetGiftByIdAsync(int id)
        {
            Gift gift = await _giftRepository.GetGiftByIdAsync(id);
            GiftDTO giftDTO = new GiftDTO
            {
                Id = gift.Id,
                Title = gift.Title,
                Description = gift.Description,
                Price = gift.Price
            };
            return giftDTO;
        }


        public async Task<List<GiftDTO>> GetAllGiftsAsync()
        {
            IEnumerable<Gift> gifts = await _giftRepository.GetAllGiftsAsync();

            List<GiftDTO> giftDTOs = new List<GiftDTO>();

            foreach (Gift gift in gifts)
            {
                GiftDTO giftDTO = new GiftDTO
                {
                    Id = gift.Id,
                    Title = gift.Title,
                    Description = gift.Description,
                    Price = gift.Price
                };

                giftDTOs.Add(giftDTO);
            }

            return giftDTOs;
        }

        public async Task<GiftDTO> CreateGiftAsync(GiftDTO giftDTO)
        {
            Gift gift = new Gift
            {
                Title = giftDTO.Title,
                Description = giftDTO.Description,
                Price = giftDTO.Price
            };

            Gift createdGift = await _giftRepository.AddGiftAsync(gift);
            GiftDTO createdGiftDTO = new GiftDTO
            {
                Id = createdGift.Id,
                Title = createdGift.Title,
                Description = createdGift.Description,
                Price = createdGift.Price
            };

            return createdGiftDTO;
        }

        public async Task <GiftDTO> UpdateGiftAsync(int id, GiftDTO giftDTO)
        {
            Gift gift = new Gift
            {
                Id = id,
                Title = giftDTO.Title,
                Description = giftDTO.Description,
                Price = giftDTO.Price
            };

            await _giftRepository.UpdateGiftAsync(id, gift);

            return giftDTO;
        }
    }
}