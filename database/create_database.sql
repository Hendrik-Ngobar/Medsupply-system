DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_roles WHERE rolname = 'adm') THEN
        CREATE ROLE adm WITH LOGIN PASSWORD 'medsupply';
    ELSE
        ALTER ROLE adm WITH LOGIN PASSWORD 'medsupply';
    END IF;
END
$$;

SELECT 'CREATE DATABASE medsupply OWNER adm'
WHERE NOT EXISTS (SELECT 1 FROM pg_database WHERE datname = 'medsupply')\gexec

ALTER DATABASE medsupply OWNER TO adm;
GRANT ALL PRIVILEGES ON DATABASE medsupply TO adm;

\connect medsupply

ALTER SCHEMA public OWNER TO adm;
GRANT ALL ON SCHEMA public TO adm;
