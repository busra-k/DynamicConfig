CREATE TABLE IF NOT EXISTS configuration_items
(
    id SERIAL PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    type VARCHAR(50) NOT NULL,
    value TEXT NOT NULL,
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    application_name VARCHAR(100) NOT NULL,
    updated_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    CONSTRAINT uq_configuration_items_application_name_name UNIQUE (application_name, name)
);

CREATE INDEX IF NOT EXISTS ix_configuration_items_application_name_is_active
    ON configuration_items (application_name, is_active);

INSERT INTO configuration_items (name, type, value, is_active, application_name, updated_at)
VALUES
    ('SiteName', 'string', 'soty.io', TRUE, 'SERVICE-A', NOW()),
    ('SupportEmail', 'string', 'destek@soty.io', TRUE, 'SERVICE-A', NOW()),
    ('MaxItemCount', 'int', '50', TRUE, 'SERVICE-A', NOW()),
    ('MinOrderAmount', 'double', '149.90', TRUE, 'SERVICE-A', NOW()),
    ('MaintenanceMode', 'bool', '0', TRUE, 'SERVICE-A', NOW()),
    ('CacheDurationSeconds', 'int', '300', TRUE, 'SERVICE-A', NOW()),
    ('FreeShippingThreshold', 'double', '500.00', TRUE, 'SERVICE-A', NOW()),
    ('DefaultCurrency', 'string', 'TRY', TRUE, 'SERVICE-A', NOW()),
    ('LegacyApiUrl', 'string', 'https://old-api.soty.io', FALSE, 'SERVICE-A', NOW()),
    ('IsBasketEnabled', 'bool', '1', TRUE, 'SERVICE-B', NOW()),
    ('BasketTimeoutMinutes', 'int', '30', TRUE, 'SERVICE-B', NOW()),
    ('MaxBasketItems', 'int', '100', TRUE, 'SERVICE-B', NOW()),
    ('AllowGuestCheckout', 'bool', '1', TRUE, 'SERVICE-B', NOW()),
    ('TaxRate', 'double', '20.0', TRUE, 'SERVICE-B', NOW()),
    ('PaymentProvider', 'string', 'iyzico', TRUE, 'SERVICE-B', NOW()),
    ('EnableCoupons', 'bool', '0', FALSE, 'SERVICE-B', NOW())
ON CONFLICT (application_name, name) DO NOTHING;
