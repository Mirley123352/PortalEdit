Lab ID: 20
CHIP_YEAR: (20 % 4) + 1 = 1
CHIP_LABEL: Year 1 

duplicated URL route structures across action decorators were eliminated by defining centralized route templates and constraints in Program.cs, creating a single source of truth for application routing

the pattern involves inheriting from a framework base class or interface, overriding a single execution method to implement custom logic, declaring a registration step to hook it into the execution pipeline

<gpa-badge> contains a business rule, whereas <year-chip> contains a UI display label, duplicating <gpa-badge> would be more risky across views, as duplicating business logic introduces maintenance bugs when classification thresholds change