SELECT 'CREATE DATABASE bleya_users'
    WHERE NOT EXISTS (
    SELECT 1 FROM pg_database
    WHERE datname = 'bleya_users'
)
\gexec