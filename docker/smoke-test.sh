#!/bin/bash
# Checks the running Docker Compose stack from the outside: the API answers, the administrator can log in,
# the database has its reference data and PDF files are made. Reads the login and password from .env.
set -euo pipefail
cd "$(dirname "$0")/.."

set -a
source .env
set +a

api="http://localhost:${API_PORT:-5253}"
files=$(mktemp -d)
trap 'rm -rf "$files"' EXIT

get() {
    curl --silent --show-error --fail --header "Authorization: Bearer $token" "$api$1"
}

echo "OpenAPI document"
curl --silent --show-error --fail --retry 30 --retry-delay 2 --retry-all-errors \
    --output "$files/openapi.json" "$api/openapi/v1.json"
grep --quiet '"openapi"' "$files/openapi.json"

echo "Login"
token=$(curl --silent --show-error --fail --header "Content-Type: application/json" \
    --data "{\"login\": \"$ADMIN_LOGIN\", \"password\": \"$ADMIN_PASSWORD\"}" "$api/api/v1/auth/login" |
    sed -n 's/.*"accessToken":"\([^"]*\)".*/\1/p')
[[ -n $token ]]

echo "Reference data"
get /api/v1/lessonTypes > "$files/lesson-types.json"
grep --quiet "Экзамен" "$files/lesson-types.json"

echo "PDF report"
get "/api/v1/reports/contingent/export?format=Pdf" > "$files/report.pdf"
[[ $(head -c 4 "$files/report.pdf") == "%PDF" ]]

echo "Everything works"
