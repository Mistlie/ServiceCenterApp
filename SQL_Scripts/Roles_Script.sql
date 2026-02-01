USE ServiceCenter;
GO


CREATE ROLE SystemAdministrator;
CREATE ROLE ServiceTechnician;
CREATE ROLE Customer;
GO


GRANT SELECT, INSERT, UPDATE, DELETE ON Потребитель TO SystemAdministrator;
GRANT SELECT, INSERT, UPDATE, DELETE ON Устройство TO SystemAdministrator;
GRANT SELECT, INSERT, UPDATE, DELETE ON Заявка TO SystemAdministrator;
GRANT SELECT, INSERT, UPDATE, DELETE ON Сотрудник TO SystemAdministrator;
GRANT SELECT, INSERT, UPDATE, DELETE ON Отчёт TO SystemAdministrator;


GRANT SELECT ON Устройство TO ServiceTechnician;
GRANT SELECT ON Потребитель TO ServiceTechnician;
GRANT SELECT, UPDATE ON Заявка TO ServiceTechnician;
GRANT SELECT ON Сотрудник TO ServiceTechnician;
GRANT SELECT, INSERT ON Отчёт TO ServiceTechnician;

GRANT SELECT ON Потребитель TO Customer;
GRANT SELECT, INSERT ON Устройство TO Customer;
GRANT SELECT, INSERT ON Заявка TO Customer;
GO


CREATE LOGIN Mihaylov WITH PASSWORD = '12345', CHECK_EXPIRATION = OFF
CREATE LOGIN Ivanov WITH PASSWORD = '12345', CHECK_EXPIRATION = OFF
CREATE LOGIN Petrov WITH PASSWORD = '12345', CHECK_EXPIRATION = OFF
CREATE LOGIN Melnik WITH PASSWORD = '12345', CHECK_EXPIRATION = OFF

CREATE LOGIN smirnov_a    WITH PASSWORD = '12345', CHECK_EXPIRATION = OFF;
CREATE LOGIN kuznetsov_d  WITH PASSWORD = '12345', CHECK_EXPIRATION = OFF;
CREATE LOGIN ivanov_r     WITH PASSWORD = '12345', CHECK_EXPIRATION = OFF;
CREATE LOGIN petrov_m     WITH PASSWORD = '12345', CHECK_EXPIRATION = OFF;
CREATE LOGIN sokolov_a    WITH PASSWORD = '12345', CHECK_EXPIRATION = OFF;
CREATE LOGIN morozov_i    WITH PASSWORD = '12345', CHECK_EXPIRATION = OFF;
CREATE LOGIN vasiliev_k   WITH PASSWORD = '12345', CHECK_EXPIRATION = OFF;
CREATE LOGIN novikov_d    WITH PASSWORD = '12345', CHECK_EXPIRATION = OFF;
CREATE LOGIN fedorov_p    WITH PASSWORD = '12345', CHECK_EXPIRATION = OFF;
CREATE LOGIN grigoriev_a  WITH PASSWORD = '12345', CHECK_EXPIRATION = OFF;

CREATE LOGIN ivanov_482      WITH PASSWORD = '12345', CHECK_EXPIRATION = OFF;
CREATE LOGIN anna_iv91       WITH PASSWORD = '12345', CHECK_EXPIRATION = OFF;
CREATE LOGIN petrov77        WITH PASSWORD = '12345', CHECK_EXPIRATION = OFF;
CREATE LOGIN sidorov_a19     WITH PASSWORD = '12345', CHECK_EXPIRATION = OFF;
CREATE LOGIN psmir62         WITH PASSWORD = '12345', CHECK_EXPIRATION = OFF;
CREATE LOGIN kuz_dmit304     WITH PASSWORD = '12345', CHECK_EXPIRATION = OFF;
CREATE LOGIN art_pop38       WITH PASSWORD = '12345', CHECK_EXPIRATION = OFF;
CREATE LOGIN vika_vas12      WITH PASSWORD = '12345', CHECK_EXPIRATION = OFF;
CREATE LOGIN nov_and908      WITH PASSWORD = '12345', CHECK_EXPIRATION = OFF;
CREATE LOGIN ksenia_fd55     WITH PASSWORD = '12345', CHECK_EXPIRATION = OFF;
GO


CREATE USER SystemAdministratorUser FOR LOGIN Mihaylov
CREATE USER ServiceTechnicianUser FOR LOGIN Petrov 
CREATE USER user0 FOR LOGIN Melnik

CREATE USER smirnov_a    FOR LOGIN smirnov_a;
CREATE USER kuznetsov_d  FOR LOGIN kuznetsov_d;
CREATE USER ivanov_r     FOR LOGIN ivanov_r;
CREATE USER petrov_m     FOR LOGIN petrov_m;
CREATE USER sokolov_a    FOR LOGIN sokolov_a;
CREATE USER morozov_i    FOR LOGIN morozov_i;
CREATE USER vasiliev_k   FOR LOGIN vasiliev_k;
CREATE USER novikov_d    FOR LOGIN novikov_d;
CREATE USER fedorov_p    FOR LOGIN fedorov_p;
CREATE USER grigoriev_a  FOR LOGIN grigoriev_a;

CREATE USER ivanov_482   FOR LOGIN ivanov_482;
CREATE USER anna_iv91    FOR LOGIN anna_iv91;
CREATE USER petrov77     FOR LOGIN petrov77;
CREATE USER sidorov_a19  FOR LOGIN sidorov_a19;
CREATE USER psmir62      FOR LOGIN psmir62;
CREATE USER kuz_dmit304  FOR LOGIN kuz_dmit304;
CREATE USER art_pop38    FOR LOGIN art_pop38;
CREATE USER vika_vas12   FOR LOGIN vika_vas12;
CREATE USER nov_and908   FOR LOGIN nov_and908;
CREATE USER ksenia_fd55  FOR LOGIN ksenia_fd55;
GO


ALTER ROLE SystemAdministrator ADD MEMBER SystemAdministratorUser
ALTER ROLE ServiceTechnician ADD MEMBER ServiceTechnicianUser
ALTER ROLE Customer ADD MEMBER user0

ALTER ROLE ServiceTechnician ADD MEMBER smirnov_a;
ALTER ROLE ServiceTechnician ADD MEMBER kuznetsov_d;
ALTER ROLE SystemAdministrator ADD MEMBER ivanov_r;
ALTER ROLE ServiceTechnician ADD MEMBER petrov_m;
ALTER ROLE ServiceTechnician ADD MEMBER sokolov_a;
ALTER ROLE ServiceTechnician ADD MEMBER morozov_i;
ALTER ROLE ServiceTechnician ADD MEMBER vasiliev_k;
ALTER ROLE ServiceTechnician ADD MEMBER novikov_d;
ALTER ROLE ServiceTechnician ADD MEMBER fedorov_p;
ALTER ROLE ServiceTechnician ADD MEMBER grigoriev_a;

ALTER ROLE Customer ADD MEMBER ivanov_482;
ALTER ROLE Customer ADD MEMBER anna_iv91;
ALTER ROLE Customer ADD MEMBER petrov77;
ALTER ROLE Customer ADD MEMBER sidorov_a19;
ALTER ROLE Customer ADD MEMBER psmir62;
ALTER ROLE Customer ADD MEMBER kuz_dmit304;
ALTER ROLE Customer ADD MEMBER art_pop38;
ALTER ROLE Customer ADD MEMBER vika_vas12;
ALTER ROLE Customer ADD MEMBER nov_and908;
ALTER ROLE Customer ADD MEMBER ksenia_fd55;
GO

CREATE VIEW vw_MyDevices
AS
SELECT
    u.ID_Устройства,
    u.Тип_устройства,
    u.Тип_поломки,
    u.Срок_эксплуатации,
    u.Условия_гарантии
FROM Устройство u
JOIN Заявка z ON z.ID_Устройства = u.ID_Устройства
JOIN Потребитель p ON p.ID_Потребителя = z.ID_Потребителя
WHERE p.Логин = SUSER_SNAME();
GO

CREATE VIEW vw_MyRequests
AS
SELECT
    z.ID_Заявки,
    z.ID_Устройства,
    z.Статус
FROM Заявка z
JOIN Потребитель p ON p.ID_Потребителя = z.ID_Потребителя
WHERE p.Логин = SUSER_SNAME();
GO

GRANT SELECT ON dbo.vw_MyRequests TO Customer;
GRANT SELECT ON dbo.vw_MyDevices  TO Customer;
GO
