#!/bin/bash
# Creates the University database and applies the scripts from db/ that it does not have yet.
# What has been applied is kept in extended properties of the database, so the schema gets no extra table.
# The server, user and password come from the SQLCMD* environment variables.
set -euo pipefail

database=University

sql() {
    # -b: stop on an error, -I: quoted identifiers for filtered indexes, 65001: the scripts are in UTF-8.
    /opt/mssql-tools18/bin/sqlcmd -C -b -I -x -f 65001 "$@"
}

# After a restart the server answers before it has opened all of its databases.
wait_for() {
    for _ in {1..60}; do
        if sql -d "$1" -Q "SELECT 1" > /dev/null 2>&1; then
            return
        fi
        sleep 1
    done
    echo "The database $1 does not answer" >&2
    exit 1
}

wait_for master
sql -Q "IF DB_ID(N'$database') IS NULL CREATE DATABASE $database"
wait_for "$database"

for script in /db/*.sql; do
    name=$(basename "$script")
    applied=$(sql -d "$database" -h -1 -W -Q "
        SET NOCOUNT ON;
        SELECT COUNT(*) FROM sys.extended_properties WHERE class = 0 AND name = N'$name'")
    if [[ $applied == 1 ]]; then
        echo "$name: already applied"
        continue
    fi

    echo "$name: applying"
    sql -d "$database" -i "$script"
    sql -d "$database" -Q "EXEC sys.sp_addextendedproperty @name = N'$name', @value = N'applied'"
done

echo "The database is ready"
