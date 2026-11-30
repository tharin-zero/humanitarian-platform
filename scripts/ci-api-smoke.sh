#!/usr/bin/env bash
set -euo pipefail

BASE_URL="http://127.0.0.1:5080"
curl() { command curl --connect-timeout 3 --max-time 15 "$@"; }

for attempt in $(seq 1 30); do
  STATUS=$(curl --connect-timeout 2 --max-time 3 --silent --output /tmp/readiness.json --write-out '%{http_code}' "$BASE_URL/api/requests/mine" || true)
  if [ "$STATUS" = "401" ]; then
    break
  fi
  sleep 2
done
if [ "$STATUS" != "401" ]; then
  echo "API did not become ready. Last HTTP status: $STATUS"
  cat /tmp/humanitarian-api.log
  exit 1
fi

echo "Checking frontend CORS preflight"
CORS_STATUS=$(curl --connect-timeout 3 --max-time 15 --silent --output /dev/null --write-out '%{http_code}' --request OPTIONS "$BASE_URL/api/crisisevents" --header 'Origin: http://localhost:5173' --header 'Access-Control-Request-Method: GET' --header 'Access-Control-Request-Headers: authorization,content-type')
test "$CORS_STATUS" = "204"

echo "Registering integration-test citizen"
EMAIL="ci-${GITHUB_RUN_ID}-${GITHUB_RUN_ATTEMPT}@example.test"
REGISTER_STATUS=$(curl --connect-timeout 3 --max-time 15 --silent --output /tmp/register.json --write-out '%{http_code}' --request POST "$BASE_URL/api/auth/register" --header 'Content-Type: application/json' --data "$(jq -n --arg email "$EMAIL" '{fullName:"CI Integration Citizen",email:$email,password:"TestPassword123!"}')")
test "$REGISTER_STATUS" = "201"
jq -e '.token != null and .role == "Citizen" and .userId != null' /tmp/register.json

echo "Logging in integration-test citizen"
LOGIN_STATUS=$(curl --silent --output /tmp/login.json --write-out '%{http_code}' --request POST "$BASE_URL/api/auth/login" --header 'Content-Type: application/json' --data "$(jq -n --arg email "$EMAIL" '{email:$email,password:"TestPassword123!"}')")
test "$LOGIN_STATUS" = "200"
TOKEN=$(jq -r '.token' /tmp/login.json)
AUTH_HEADER="Authorization: Bearer $TOKEN"

echo "Checking authenticated crisis listing"
curl --silent --show-error --fail "$BASE_URL/api/crisisevents" --header "$AUTH_HEADER" -o /tmp/crises.json
jq -e 'type == "array" and any(.[]; .id == "22222222-2222-2222-2222-222222222222")' /tmp/crises.json

curl --silent --show-error --fail "$BASE_URL/api/requests/mine" --header "$AUTH_HEADER" -o /tmp/my-requests-before.json
jq -e 'type == "array" and length == 0' /tmp/my-requests-before.json

echo "Creating an assistance request"
curl --silent --show-error --fail --request POST "$BASE_URL/api/requests" --header "$AUTH_HEADER" --header 'Content-Type: application/json' --data '{"title":"CI integration request","description":"Request created by the automated live API smoke test.","aidNeeded":"Food","peopleAffected":2,"latitude":6.9271,"longitude":79.8612,"crisisEventID":"22222222-2222-2222-2222-222222222222"}' -o /tmp/created-request.json
jq -e '.id != null and .status == "Submitted" and .aidNeeded == "Food"' /tmp/created-request.json
REQUEST_ID=$(jq -r '.id' /tmp/created-request.json)

curl --silent --show-error --fail "$BASE_URL/api/requests/$REQUEST_ID" --header "$AUTH_HEADER" -o /tmp/request-details.json
jq -e --arg id "$REQUEST_ID" '.id == $id' /tmp/request-details.json

curl --silent --show-error --fail "$BASE_URL/api/requests/mine" --header "$AUTH_HEADER" -o /tmp/my-requests-after.json
jq -e --arg id "$REQUEST_ID" 'length == 1 and .[0].id == $id' /tmp/my-requests-after.json

echo "Checking request-status notification preference"
curl --silent --show-error --fail "$BASE_URL/api/notifications/preferences" --header "$AUTH_HEADER" -o /tmp/preferences-before.json
jq -e '.requestStatusEnabled == true' /tmp/preferences-before.json
curl --silent --show-error --fail --request PUT "$BASE_URL/api/notifications/preferences" --header "$AUTH_HEADER" --header 'Content-Type: application/json' --data '{"emailEnabled":true,"smsEnabled":false,"requestStatusEnabled":false}' -o /tmp/preferences-off.json
jq -e '.requestStatusEnabled == false' /tmp/preferences-off.json
curl --silent --show-error --fail --request PUT "$BASE_URL/api/notifications/preferences" --header "$AUTH_HEADER" --header 'Content-Type: application/json' --data '{"emailEnabled":true,"smsEnabled":false,"requestStatusEnabled":true}' -o /tmp/preferences-on.json
jq -e '.requestStatusEnabled == true' /tmp/preferences-on.json

echo "Uploading and downloading request evidence"
printf 'iVBORw0KGgo=' | base64 -d > /tmp/evidence.png
UPLOAD_STATUS=$(curl --silent --output /tmp/evidence.json --write-out '%{http_code}' --request POST "$BASE_URL/api/requests/$REQUEST_ID/evidence" --header "$AUTH_HEADER" --form 'file=@/tmp/evidence.png;type=image/png')
test "$UPLOAD_STATUS" = "201"
jq -e '.id != null and .originalFileName == "evidence.png" and .contentType == "image/png"' /tmp/evidence.json
FILE_ID=$(jq -r '.id' /tmp/evidence.json)
curl --silent --show-error --fail "$BASE_URL/api/requests/$REQUEST_ID/evidence" --header "$AUTH_HEADER" -o /tmp/evidence-list.json
jq -e --arg id "$FILE_ID" 'any(.[]; .id == $id)' /tmp/evidence-list.json
curl --silent --show-error --fail "$BASE_URL/api/requests/$REQUEST_ID/evidence/$FILE_ID/download" --header "$AUTH_HEADER" -o /tmp/evidence-download.png
cmp /tmp/evidence.png /tmp/evidence-download.png

echo "Checking citizen evidence ownership rules"
COOKIE_STATUS=$(curl --silent --output /dev/null --write-out '%{http_code}' "$BASE_URL/api/requests/22222222-2222-2222-2222-222222222222/evidence" --header "$AUTH_HEADER")
test "$COOKIE_STATUS" = "403" -o "$COOKIE_STATUS" = "404"

if [ -n "${CI_STAFF_EMAIL:-}" ] && [ -n "${CI_STAFF_PASSWORD:-}" ]; then
  echo "Checking coordinator endpoints"
  STAFF_LOGIN_STATUS=$(curl --silent --output /tmp/staff-login.json --write-out '%{http_code}' --request POST "$BASE_URL/api/auth/login" --header 'Content-Type: application/json' --data "$(jq -n --arg email "$CI_STAFF_EMAIL" --arg password "$CI_STAFF_PASSWORD" '{email:$email,password:$password}')")
  test "$STAFF_LOGIN_STATUS" = "200"
  jq -e '.role == "Coordinator" or .role == "Admin"' /tmp/staff-login.json
  STAFF_HEADER="Authorization: Bearer $(jq -r '.token' /tmp/staff-login.json)"

  curl --silent --show-error --fail "$BASE_URL/api/requests?page=1&pageSize=5&status=Submitted" --header "$STAFF_HEADER" -o /tmp/staff-requests.json
  jq -e '.page == 1 and (.items | type == "array")' /tmp/staff-requests.json

  curl --silent --show-error --fail "$BASE_URL/api/reports/requests?status=Submitted&urgency=High" --header "$STAFF_HEADER" -o /tmp/report-requests.json
  jq -e 'type == "array"' /tmp/report-requests.json

  curl --silent --show-error --fail "$BASE_URL/api/audit?entityType=AssistanceRequest&page=1&pageSize=5" --header "$STAFF_HEADER" -o /tmp/audit.json
  jq -e '.page == 1 and (.items | type == "array")' /tmp/audit.json

  curl --silent --show-error --fail "$BASE_URL/api/donation-campaigns" --header "$STAFF_HEADER" -o /tmp/campaigns.json
  jq -e 'type == "array" and all(.[]; has("receivedMonetaryTotal") and has("pledgedMonetaryTotal") and has("allocatedMonetaryTotal"))' /tmp/campaigns.json
fi

echo "Live API smoke tests passed."
