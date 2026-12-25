"""Run against a running local API: python tests/smoke_test.py."""
import json
import sys
import uuid
from urllib.error import HTTPError
from urllib.request import Request, urlopen

BASE = sys.argv[1].rstrip("/") if len(sys.argv) > 1 else "http://localhost:5160"

def request(method, path, body=None):
    data = json.dumps(body).encode() if body is not None else None
    headers = {"Accept": "application/json, application/problem+json"}
    if data is not None:
        headers["Content-Type"] = "application/json"
    try:
        with urlopen(Request(BASE + path, data=data, headers=headers, method=method), timeout=10) as response:
            raw = response.read()
            return response.status, json.loads(raw) if raw else None, response.headers
    except HTTPError as error:
        raw = error.read()
        try:
            payload = json.loads(raw) if raw else None
        except ValueError:
            payload = raw.decode(errors="replace")
        return error.code, payload, error.headers

def expect(method, path, status, body=None):
    actual, payload, headers = request(method, path, body)
    assert actual == status, f"{method} {path}: expected {status}, got {actual}: {payload}"
    print(f"PASS: {method} {path} -> {actual}")
    return payload, headers

token = uuid.uuid4().hex
email = f"{token}@example.test"
updated = f"updated-{token}@example.test"
other_email = f"other-{token}@example.test"
ids = []

try:
    expect("GET", "/api/users", 200)
    expect("POST", "/api/users", 400, {"name": "", "email": "bad"})
    expect("POST", "/api/users", 400, {"name": " x ", "email": email})

    user, headers = expect("POST", "/api/users", 201,
                           {"name": " Sample User ", "email": email})
    user_id = user["id"]
    ids.append(user_id)
    assert user["name"] == "Sample User"
    assert headers["Location"].endswith(f"/api/users/{user_id}")
    path = f"/api/users/{user_id}"

    found, _ = expect("GET", path, 200)
    assert found == user
    expect("POST", "/api/users", 409, {"name": "Duplicate", "email": email.upper()})
    other, _ = expect("POST", "/api/users", 201, {"name": "Other", "email": other_email})
    ids.append(other["id"])
    expect("PUT", path, 409, {"name": "Conflict", "email": other_email})
    expect("PUT", path, 400, {"name": "", "email": updated})
    changed, _ = expect("PUT", path, 200, {"name": "Updated User", "email": updated})
    assert changed["id"] == user_id and changed["email"] == updated
    expect("DELETE", path, 204)
    ids.remove(user_id)
    expect("GET", path, 404)
    expect("PUT", path, 404, {"name": "Gone User", "email": updated})
    expect("DELETE", path, 404)
    expect("GET", "/api/users/not-a-number", 404)
    expect("GET", "/unknown", 404)
    print("All API checks passed. Review server terminal for request logs.")
finally:
    # Remove only records created by this test run.
    for user_id in ids:
        request("DELETE", f"/api/users/{user_id}")
