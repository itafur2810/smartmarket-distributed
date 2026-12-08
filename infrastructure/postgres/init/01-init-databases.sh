#!/usr/bin/env bash

set -Eeuo pipefail

create_database() {

    local database="$1"
    local username="$2"
    local password="$3"

    echo "Creating database: $database"

    psql \
        --username "$POSTGRES_USER" \
        --dbname postgres \
        --set=ON_ERROR_STOP=1 \
        --set=db_name="$database" \
        --set=db_user="$username" \
        --set=db_password="$password" <<'EOSQL'

CREATE ROLE :"db_user"
    WITH LOGIN
    PASSWORD :'db_password';

CREATE DATABASE :"db_name"
    OWNER :"db_user";

REVOKE ALL
    ON DATABASE :"db_name"
    FROM PUBLIC;

GRANT CONNECT
    ON DATABASE :"db_name"
    TO :"db_user";

EOSQL

    echo "Database $database created successfully"
}

create_database \
    "$CATALOG_DB" \
    "$CATALOG_USER" \
    "$CATALOG_PASSWORD"

create_database \
    "$ORDERS_DB" \
    "$ORDERS_USER" \
    "$ORDERS_PASSWORD"

create_database \
    "$INVENTORY_DB" \
    "$INVENTORY_USER" \
    "$INVENTORY_PASSWORD"

echo "SmartMarket databases initialized successfully"