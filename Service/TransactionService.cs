// using AutoMapper;
// using Contracts;
// using Entities.DatabaseModels;
// using Entities.DataTransferObjects;
// using Entities.NonDbModels;
// using Service.Contracts;
// using System;
// using System.Collections;
// using System.Collections.Generic;

// namespace Service
// {
//     public class TransactionService : ITransactionService
//     {
//         private readonly IRepositoryManager _repositoryManager;
//         private readonly IMapper mapper;

//         public TransactionService(IRepositoryManager repositoryManager, IMapper mapper)
//         {
//             _repositoryManager = repositoryManager;
//             this.mapper = mapper;
//         }

//        public async Task<ServiceResponseModel<bool>> AddTransaction(AddTransactionDto TransactionDto, bool trackChanges)
//         {
//             var restaurant = await _repositoryManager.Restaurant.GetRestaurant(TransactionDto.RestaurantId, trackChanges);
//             if (restaurant.Status == ResponseStatus.NotFound)
//             {
//                 return new ServiceResponseModel<bool>()
//                 {
//                     Message = "Restaurant Does Not Exist",
//                     Status = ResponseStatus.NotFound
//                 };
//             }
            
//             var TransactionToAdd = new OrderTransaction()
//             {
//                 Amount = TransactionDto.Amount,
//                 Name = TransactionDto.Name,
//                 RestaurantId = TransactionDto.RestaurantId
//             };

//             var createResult = await _repositoryManager.OrderTransaction
//                 .AddOrderTransaction(TransactionToAdd, trackChanges);

//             return new ServiceResponseModel<bool>()
//             {
//                 Data = mapper.Map<bool>(createResult.Data),
//                 Message = createResult.Message,
//                 Status = createResult.Status
//             };
//         }
//     }
// }
