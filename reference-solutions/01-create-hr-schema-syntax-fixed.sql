/*
    Syntax-corrected reference for the original Day 1 HR table exercise.
    Run in an EMPTY scratch database. This script creates permanent objects
    and is not designed to be executed more than once.

    Selected corrections only:
      - create the hr schema when absent;
      - correct the ADD CONSTRAINT syntax;
      - express the intended country_name uniqueness as a UNIQUE constraint;
      - remove exploratory SELECTs and destructive DELETE / reseed commands.

    Table relationships and cascade behavior otherwise follow the original
    exercise. Review cascade rules before using this design in a real system.
*/

IF SCHEMA_ID(N'hr') IS NULL
    EXEC(N'CREATE SCHEMA hr');
GO

CREATE TABLE hr.regions
(
    region_id INT IDENTITY(1,1) NOT NULL,
    region_name NVARCHAR(25) NULL,
    CONSTRAINT pk_region_id PRIMARY KEY (region_id)
);
GO

CREATE TABLE hr.countries
(
    country_id CHAR(2) NOT NULL,
    country_name NVARCHAR(40) NULL,
    region_id INT NOT NULL,
    CONSTRAINT pk_country_id PRIMARY KEY (country_id),
    CONSTRAINT uq_country_name UNIQUE (country_name),
    CONSTRAINT fk_region_id FOREIGN KEY (region_id)
        REFERENCES hr.regions(region_id)
        ON DELETE CASCADE
        ON UPDATE CASCADE
);
GO

CREATE TABLE hr.locations
(
    location_id INT IDENTITY(1,1) NOT NULL,
    street_address NVARCHAR(40) NULL,
    postal_code NVARCHAR(12) NULL,
    city NVARCHAR(30) NULL,
    country_id CHAR(2) NULL,
    state_province NVARCHAR(25) NULL,
    CONSTRAINT pk_location_id PRIMARY KEY (location_id),
    CONSTRAINT fk_country_id FOREIGN KEY (country_id)
        REFERENCES hr.countries(country_id)
        ON DELETE CASCADE
        ON UPDATE CASCADE
);
GO

CREATE TABLE hr.departments
(
    department_id INT IDENTITY(1,1) NOT NULL,
    department_name NVARCHAR(30) NULL,
    location_id INT NOT NULL,
    CONSTRAINT pk_department_id PRIMARY KEY (department_id),
    CONSTRAINT fk_location_id FOREIGN KEY (location_id)
        REFERENCES hr.locations(location_id)
        ON DELETE CASCADE
        ON UPDATE CASCADE
);
GO

CREATE TABLE hr.jobs
(
    job_id NVARCHAR(10) NOT NULL,
    job_title NVARCHAR(35) NULL,
    min_salary DECIMAL(8,2) NULL,
    max_salary DECIMAL(8,2) NULL,
    CONSTRAINT uq_job_title UNIQUE (job_title),
    CONSTRAINT pk_job_id PRIMARY KEY (job_id)
);
GO

CREATE TABLE hr.employees
(
    employee_id INT IDENTITY(1,1) NOT NULL,
    first_name NVARCHAR(20) NULL,
    last_name NVARCHAR(25) NULL,
    email NVARCHAR(25) NULL,
    phone_number NVARCHAR(20) NULL,
    hire_date DATETIME NULL,
    salary DECIMAL(8,2) NULL,
    commission_pct DECIMAL(2,2) NULL,
    job_id NVARCHAR(10) NOT NULL,
    department_id INT NULL,
    manager_id INT NULL,
    CONSTRAINT pk_employee_id PRIMARY KEY (employee_id),
    CONSTRAINT fk_job_id FOREIGN KEY (job_id)
        REFERENCES hr.jobs(job_id)
        ON DELETE CASCADE
        ON UPDATE CASCADE,
    CONSTRAINT fk_department_id FOREIGN KEY (department_id)
        REFERENCES hr.departments(department_id)
        ON DELETE CASCADE
        ON UPDATE CASCADE,
    CONSTRAINT fk_manager_id FOREIGN KEY (manager_id)
        REFERENCES hr.employees(employee_id)
);
GO

CREATE TABLE hr.job_history
(
    employee_id INT NOT NULL,
    start_date DATETIME NOT NULL,
    end_date DATETIME NULL,
    job_id NVARCHAR(10) NULL,
    department_id INT NULL,
    CONSTRAINT pk_employee_id_start_date PRIMARY KEY (employee_id, start_date)
);
GO
