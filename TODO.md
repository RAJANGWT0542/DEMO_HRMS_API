# TODO - Fix GetAppliedLeaves Endpoint

## Steps
- [x] 1. Inspect database → `SP_GetAppliedLeavesApp` exists with matching params (@EmployeeId, @Status, @FromDate, @ToDate)
- [x] 2. Fix `Interfaces/ IEmployeeRepository.cs` — removed duplicate `GetAppliedLeaves` declaration (CS0111, CS0738)
- [x] 3. Build (0 errors, 0 warnings)
- [x] 4. Run and verify `/api/Employee/GetAppliedLeaves` → returns leave data ✅

