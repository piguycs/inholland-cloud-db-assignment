create table if not exists mortgage_applications (
    id UUID PRIMARY KEY,
    email TEXT NOT NULL,
    first_name TEXT NOT NULL,
    last_name TEXT NOT NULL,
    monthly_income NUMERIC NOT NULL,
    house_id BIGINT NOT NULL,
    created_at_utc TIMESTAMPTZ NOT NULL
);
