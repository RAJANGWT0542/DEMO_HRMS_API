
using System.ComponentModel.DataAnnotations;

namespace HRManagement.API.Models.Training
{
    public class SaveUpdateTrainingPlanRequest
    {
        public int PlanId { get; set; } = 0;

        [Required]
        [StringLength(200)]
        public string TrainingTitle { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int DepartmentId { get; set; }

        [Range(1, int.MaxValue)]
        public int TrainerEmployeeId { get; set; }

        public int? TrainedToEmployeeId { get; set; }
        public string? TrainingDescription { get; set; }

        [Required]
        public string TrainingType { get; set; } = string.Empty;

        public int? CategoryId { get; set; }

        [Required]
        public string CategoryName { get; set; } = string.Empty;

        [Required]
        public string TrainingPriority { get; set; } = string.Empty;

        [Required]
        public string TrainingMode { get; set; } = string.Empty;

        public string? TrainingProvider { get; set; }
        public string TrainingStatus { get; set; } = "Planned";

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Range(typeof(decimal), "0.01", "9999999999")]
        public decimal TrainingDuration { get; set; }

        public string DurationUnit { get; set; } = "Days";
        public string? LocationVenue { get; set; }
        public decimal? EstimatedCost { get; set; }

        [Range(2000, 9999)]
        public int PlanYear { get; set; }

        public bool AssessmentRequired { get; set; }
        public bool CertificationRequired { get; set; }
        public string? TrainingObjectives { get; set; }
        public string? TargetAudience { get; set; }

        public string? Prerequisite { get; set; }
        public string? Remarks { get; set; }
        public string? PostTrainingEvaluation { get; set; }

        [Required]
        public string EmployeeSelectionType { get; set; } = string.Empty;

        public int? SelectionDepartmentId { get; set; }
        public int? SelectionDesignationId { get; set; }
        public string? NewTraineeName { get; set; }
        public string? MobileNumber { get; set; }
        public DateTime? DOB { get; set; }
        public bool IsExistingEmployee { get; set; } = true;

        public List<TrainingPlanModuleRequest> Modules { get; set; } = new();

        [Range(1, int.MaxValue)]
        public int CompanyId { get; set; }

        [Range(1, int.MaxValue)]
        public int BranchId { get; set; }

        public int? CreatedBy { get; set; }
    }



    public class TrainingPlanModuleRequest
    {
        public int? TrainingModuleId { get; set; }

        [Required]
        [StringLength(200)]
        public string ModuleTopic { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        // Employee conducting the training
        public int? TrainerEmployeeId { get; set; }
        public string? TrainerName { get; set; }

        // Employee receiving the training
        public int? TraineeEmployeeId { get; set; }
        public string? EmployeeName { get; set; }

        [Range(typeof(decimal), "0.01", "99999999")]
        public decimal DurationHours { get; set; }

        public bool IsExisting { get; set; } = true;

        public int? DisplayOrder { get; set; }
    }

}
