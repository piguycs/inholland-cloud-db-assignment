CREATE TABLE IF NOT EXISTS houses (
    id BIGSERIAL PRIMARY KEY,
    address TEXT NOT NULL,
    price NUMERIC(12, 2) NOT NULL,
    created_at_utc TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE IF NOT EXISTS mortgage_applications (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    email TEXT NOT NULL,
    first_name TEXT NOT NULL,
    last_name TEXT NOT NULL,
    monthly_income NUMERIC(12, 2) NOT NULL,
    house_id BIGINT NOT NULL REFERENCES houses(id),
    is_processed BOOLEAN NOT NULL DEFAULT FALSE,
    created_at_utc TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

-- Seed 5 fictional Dutch houses
INSERT INTO houses (address, price)
VALUES
    ('Tulpengracht 142, 1018 ZZ Amsterdam', 485000.00),
    ('Molenbloemstraat 27, 3012 ZZ Rotterdam', 325000.00),
    ('Zilverberklaan 83, 3584 ZZ Utrecht', 415000.00),
    ('Klaverhof 16, 5613 ZZ Eindhoven', 295000.00),
    ('Wilgenpad 204, 2516 ZZ Den Haag', 375000.00);
