using System;
using System.Collections.Generic;
using LegacyReportApp.Models;
using LegacyReportApp.ViewModels;

namespace LegacyReportApp.BLL
{
    public interface IEstimateService
    {
        Estimate GetById(int id);
        Estimate GetWithDetails(int id);
        IEnumerable<Estimate> Search(string keyword = null, string status = null,
            DateTime? dateFrom = null, DateTime? dateTo = null, int? customerId = null);
        IEnumerable<Estimate> GetRecentEstimates(int count = 10);
        void Create(EstimateViewModel model);
        void UpdateStatus(int id, string status);
        int CountByStatus(string status);
        string GenerateNumber(DateTime date);
    }
}
