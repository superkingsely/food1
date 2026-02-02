using AutoMapper;
using Contracts;
using Entities.DatabaseModels;
using Entities.DataTransferObjects;
using Entities.NonDbModels;
using Entities.Utilities;
using Hangfire;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Service.Contracts;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Service
{
    public class ScheduledReportService : IScheduledReportService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IScheduledReportCronManagerService _reportCronManager;
        private readonly IReportService _reportService;
        private readonly ICommsService _commsService;
        private readonly IMapper mapper;

        public ScheduledReportService(IRepositoryManager repositoryManager, IScheduledReportCronManagerService reportCronManager, IReportService reportService, ICommsService commsService ,IMapper mapper )
        {
            _repositoryManager = repositoryManager;
            _reportCronManager = reportCronManager;
            _reportService = reportService;
            _commsService = commsService;
            this.mapper = mapper;
        }

        public async Task<ServiceResponseModel<GetScheduledReportDto>> AddScheduledReport(AddScheduledReportDto scheduledReportDto, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(scheduledReportDto.RestaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetScheduledReportDto>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }

            var rev = await _repositoryManager.RevenueCenter.GetRevenueCenter(scheduledReportDto.RevenueCenterId, trackChanges);
            if (rev.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetScheduledReportDto>()
                {
                    Message = "RevenueCenter Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            
            var scheduledReportToAdd = new ScheduledReport()
            {
                RestaurantId = scheduledReportDto.RestaurantId,
                Name = scheduledReportDto.Name,
                RevenueCenterId = scheduledReportDto.RevenueCenterId,
                Frequency = scheduledReportDto.Frequency,
                SendTime = scheduledReportDto.SendTime,
                SendDay = scheduledReportDto.SendDay,
                SendEmpty = scheduledReportDto.SendEmpty,
                FrequencyType = scheduledReportDto.FrequencyType,
                ReportFileFormat = scheduledReportDto.ReportFileFormat,
                ReportType = scheduledReportDto.ReportType,
                DaysBefore = scheduledReportDto.DaysBefore,
                DaysAfter = scheduledReportDto.DaysAfter,
                CronName = Guid.NewGuid().ToString().Substring(0, 8),
                EmailAddresses = scheduledReportDto.EmailAddresses,
            };

            var createResult = await _repositoryManager.ScheduledReport
                .AddScheduledReport(scheduledReportToAdd, trackChanges);

                if (createResult.Status == ResponseStatus.Success)
                {
                    await ScheduleReportCronManager(scheduledReportToAdd, trackChanges);
                }

            return new ServiceResponseModel<GetScheduledReportDto>()
            {
                Data = mapper.Map<GetScheduledReportDto>(createResult.Data),
                Message = createResult.Message,
                Status = createResult.Status
            };
        }

        public async Task<ServiceResponseModel<List<GetScheduledReportDto>>> GetAllScheduledReports(DateFilter model, string restaurantId, bool trackChanges)
        {
            var restaurant = await _repositoryManager.Restaurant.GetRestaurant(restaurantId, trackChanges);
            if (restaurant.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<List<GetScheduledReportDto>>()
                {
                    Message = "Restaurant Does Not Exist",
                    Status = ResponseStatus.NotFound
                };
            }
            var scheduledReport = await _repositoryManager.ScheduledReport
                .GetAllScheduledReportsByRestaurantId(model, restaurantId, false);

            return new ServiceResponseModel<List<GetScheduledReportDto>>()
            {
                Data = mapper.Map<List<GetScheduledReportDto>>(scheduledReport.Data),
                Message = scheduledReport.Message,
                Status = scheduledReport.Status
            };
        }
        

        public async Task<ServiceResponseModel<GetScheduledReportDto>> GetScheduledReport(string scheduledReportId, bool trackChanges)
        {
            var result = await _repositoryManager.ScheduledReport.GetScheduledReport(scheduledReportId, trackChanges);

            return new ServiceResponseModel<GetScheduledReportDto>()
            {
                Data = mapper.Map<GetScheduledReportDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }

        public async Task<ServiceResponseModel<GetScheduledReportDto>> ToggleScheduledReport(string scheduledReportId)
        {
            var checkForScheduledReport = await _repositoryManager.ScheduledReport.GetScheduledReport(scheduledReportId, true);

            if (checkForScheduledReport.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetScheduledReportDto>()
                {
                    Message = "ScheduledReport not found",
                    Status = ResponseStatus.NotFound
                };
            }

            checkForScheduledReport.Data.IsActive = !checkForScheduledReport.Data.IsActive;
            var updateResult = await _repositoryManager.ScheduledReport.UpdateScheduledReport(checkForScheduledReport.Data, true);

            return new ServiceResponseModel<GetScheduledReportDto>()
            {
                Data = mapper.Map<GetScheduledReportDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        public async Task<ServiceResponseModel<GetScheduledReportDto>> UpdateScheduledReport(string scheduledReportId, UpdateScheduledReportDto model)
        {
            var checkForScheduledReport = await _repositoryManager.ScheduledReport.GetScheduledReport(scheduledReportId, true);

            if (checkForScheduledReport.Status == ResponseStatus.NotFound)
            {
                return new ServiceResponseModel<GetScheduledReportDto>()
                {
                    Message = "ScheduledReport does not exist",
                    Status = ResponseStatus.NotFound
                };
            }
          
            checkForScheduledReport.Data.Name = String.IsNullOrWhiteSpace(model.Name) ? checkForScheduledReport.Data.Name : model.Name;
            checkForScheduledReport.Data.DaysAfter = model.DaysAfter;
            checkForScheduledReport.Data.DaysBefore = model.DaysBefore;
            checkForScheduledReport.Data.Frequency = model.Frequency;
            checkForScheduledReport.Data.EmailAddresses = model.EmailAddresses;
            checkForScheduledReport.Data.FrequencyType = model.FrequencyType;
            checkForScheduledReport.Data.ReportFileFormat = model.ReportFileFormat;
            checkForScheduledReport.Data.ReportType = model.ReportType;
            checkForScheduledReport.Data.RevenueCenterId = String.IsNullOrWhiteSpace(model.RevenueCenterId) ? checkForScheduledReport.Data.RevenueCenterId : model.RevenueCenterId;
            checkForScheduledReport.Data.SendDay = model.SendDay;
            checkForScheduledReport.Data.SendTime = model.SendTime;
            checkForScheduledReport.Data.SendEmpty = model.SendEmpty;

        
            var updateResult = await _repositoryManager.ScheduledReport.UpdateScheduledReport(checkForScheduledReport.Data, true);


            return new ServiceResponseModel<GetScheduledReportDto>()
            {
                Data = mapper.Map<GetScheduledReportDto>(updateResult.Data),
                Message = updateResult.Message,
                Status = updateResult.Status
            };
        }

        private async ValueTask ScheduleReportCronManager(ScheduledReport scheduledReport, bool trackChanges)
        {
            string cronExpression = "";
            switch (scheduledReport.FrequencyType)
            {
                case FrequencyType.Weeks:
                    cronExpression = Cron.Weekly(scheduledReport.SendDay.Value, scheduledReport.SendTime.Value.Hour);
                    break;
                case FrequencyType.Days:
                    cronExpression = Cron.Daily(scheduledReport.SendTime.Value.Hour);
                    break;
                default:
                    cronExpression = Cron.Weekly(scheduledReport.SendDay.Value, scheduledReport.SendTime.Value.Hour);
                    break;
            }

            var existingCronManager = await _repositoryManager.ScheduledReportCronManager.ListAllScheduledReportCronManager(trackChanges)
                .Include(c => c.ScheduledReportCrons)
                .FirstOrDefaultAsync(c => c.ScheduledReportCrons.Count < 10 && c.CronExpression == cronExpression);

            if (existingCronManager is null)
            {
                var cronManager = new ScheduledReportCronManager()
                {
                    CronName = Guid.NewGuid().ToString().Substring(0, 8),
                    CronExpression = cronExpression,
                    ScheduledReportCrons = new List<ScheduledReportCron>()
                    {
                        new ScheduledReportCron() { ScheduledReportId = scheduledReport.Id }
                    }
                };

                await _reportCronManager.Create(cronManager, trackChanges);

                await Task.Run(() => RecurringJob.AddOrUpdate<IScheduledReportService>(cronManager.CronName,
                    c => c.ReportGeneratorByManager(cronManager.Id, trackChanges), cronExpression));
            }
            else
            {
                await _reportCronManager.AddCron(existingCronManager.Id, scheduledReport.Id, trackChanges);
            }
        }

        private async ValueTask DeleteScheduledReportCron(string scheduledReportId, bool trackChanges)
        {
            await _reportCronManager.RemoveCron(scheduledReportId, trackChanges);         
        }

        public async ValueTask ReportGeneratorByManager(string scheduledCronManagerId, bool trackChanges)
        {
            var scheduledReports = await _reportCronManager.GetByManagerId(scheduledCronManagerId, trackChanges);
            if(scheduledReports.Data.Count > 0)
            {
                foreach(var scheduledReport in scheduledReports.Data)
                {
                    if (scheduledReport != null)
                    {
                        var restaurant = await _repositoryManager.Restaurant.GetRestaurant(scheduledReport.RestaurantId, trackChanges);
                        var mainDate = DateTime.UtcNow.Date;
                        var DateFrom = mainDate.AddDays(-scheduledReport.DaysBefore) + new TimeSpan(06, 00, 00);
                        var DateTo = mainDate.AddDays(scheduledReport.DaysAfter) + new TimeSpan(05, 59, 59);

                        var result = await _reportService.GenerateReportView(scheduledReport.ReportType, scheduledReport.SendEmpty, scheduledReport.ReportFileFormat, scheduledReport.RestaurantId, DateFrom, DateTo, trackChanges, scheduledReport.RevenueCenterId);
                        if (result is not null)
                        {
                            var file = await FileUtil.ConvertToIForm(result);

                            foreach (var email in scheduledReport.EmailAddresses)
                            {
                                if (!string.IsNullOrEmpty(email))
                                {
                                    await _commsService.SendEmailWithAttachment(new SendEmailWithAttachmentsDto()
                                    {
                                        ReciepeintAddress = email,
                                        Subject = $"{restaurant.Data?.Name} Automated Report",
                                        Message = "Good day \n" +
                                        $"Kindly find attached the {scheduledReport.Name} for {restaurant.Data?.Name} ranging from {DateFrom} to {DateTo}",
                                        Files = new List<IFormFile>() { file }
                                    });
                                }
                            };
                            File.Delete(result);
                        }
                        await _reportCronManager.UpdateLastExecuted(scheduledReport.Id, trackChanges);
                    }
                }
            }

        }

        public async Task<ServiceResponseModel<GetScheduledReportDto>> Update(string scheduledReportId)
        {
            var scheduledReport = await _repositoryManager.ScheduledReport.GetScheduledReport(scheduledReportId, true);
            if (scheduledReport.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<GetScheduledReportDto>()
                {
                    Message = "Scheduled report cannot be null",
                    Status = ResponseStatus.NotFound,
                };
            }

            scheduledReport.Data.LastModifiedDate = DateTime.UtcNow;
            var updateResult = await _repositoryManager.ScheduledReport.UpdateScheduledReport(scheduledReport.Data, true);
            if (updateResult.Status == ResponseStatus.Success)
            { 
                if (!scheduledReport.Data.IsActive)
                {
                    await DeleteScheduledReportCron(scheduledReport.Data.Id, true);
                }
                else
                {
                    await ScheduleReportCronManager(scheduledReport.Data, true);
                }

                return new ServiceResponseModel<GetScheduledReportDto> ()
                {
                    Data = mapper.Map<GetScheduledReportDto>(updateResult.Data),
                    Message = updateResult.Message,
                    Status = updateResult.Status
                };
            }

            return new ServiceResponseModel<GetScheduledReportDto>()
            {
                Message = "Unable To Update Report",
                Status = ResponseStatus.Failed,
            };
        }

        public async Task<ServiceResponseModel<bool>> Delete(string scheduledReportId)
        {
            var scheduledReport = await _repositoryManager.ScheduledReport.GetScheduledReport(scheduledReportId, true);
            if (scheduledReport.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<bool>()
                {
                    Message = "Scheduled report cannot be null",
                    Status = ResponseStatus.NotFound,
                };
            }

            await DeleteScheduledReportCron(scheduledReport.Data.Id, true);
            var result = await _repositoryManager.ScheduledReport.RemoveScheduledReport(scheduledReport.Data);
            if (result.Status != ResponseStatus.Success)
            {
                return new ServiceResponseModel<bool>()
                {
                    Message = "Failed to Delete Scheduled Report",
                    Status = ResponseStatus.NotFound,
                };
            }

            return new ServiceResponseModel<bool>()
            {
                //Data = mapper.Map<GetScheduledReportDto>(result.Data),
                Message = result.Message,
                Status = result.Status
            };
        }
    }
}
