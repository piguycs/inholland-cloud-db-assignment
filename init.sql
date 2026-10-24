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

-- Keep one eligibility result per application, including declined applications.
-- The original application retains the applicant's income for future reference.
CREATE TABLE IF NOT EXISTS mortgage_application_results (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    mortgage_application_id UUID NOT NULL UNIQUE REFERENCES mortgage_applications(id),
    is_eligible BOOLEAN NOT NULL,
    house_price NUMERIC(12, 2) NOT NULL,
    created_at_utc TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    notification_sent_at_utc TIMESTAMPTZ,

    -- Overnight results emailed at 08:00 expire at the following local midnight.
    -- Convert Amsterdam midnight to an instant, accounting for daylight saving.
    expires_at_utc TIMESTAMPTZ NOT NULL DEFAULT (
        (DATE_TRUNC('day', NOW() AT TIME ZONE 'Europe/Amsterdam') + INTERVAL '1 day')
        AT TIME ZONE 'Europe/Amsterdam'
    ),
    CHECK (expires_at_utc > created_at_utc)
);

-- The morning job selects unsent results whose expires_at_utc is still in the future.
CREATE INDEX IF NOT EXISTS mortgage_application_results_pending_notification_idx
    ON mortgage_application_results (created_at_utc, id)
    WHERE notification_sent_at_utc IS NULL;

-- Seed 5 fictional Dutch houses
INSERT INTO houses (address, price)
VALUES
    ('Tulpengracht 142, 1018 ZZ Amsterdam', 485000.00),
    ('Molenbloemstraat 27, 3012 ZZ Rotterdam', 325000.00),
    ('Zilverberklaan 83, 3584 ZZ Utrecht', 415000.00),
    ('Klaverhof 16, 5613 ZZ Eindhoven', 295000.00),
    ('Wilgenpad 204, 2516 ZZ Den Haag', 375000.00);
