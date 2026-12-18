from urllib.request import Request, build_opener, HTTPCookieProcessor
from urllib.error import HTTPError
from urllib.parse import urlencode
from http.cookiejar import CookieJar
from html.parser import HTMLParser

BASE_URL = "http://127.0.0.1:5189"

client = build_opener(HTTPCookieProcessor(CookieJar()))


class TokenParser(HTMLParser):

    def __init__(self):
        super().__init__()
        self.token = None

    def handle_starttag(self, tag, attrs):
        attributes = dict(attrs)

        if tag == "input":
            if attributes.get("name") == "__RequestVerificationToken":
                self.token = attributes.get("value")


def request(path, data=None):
    req = Request(BASE_URL + path, data=data)

    try:
        with client.open(req) as response:
            return response.status, response.read().decode()

    except HTTPError as error:
        return error.code, error.read().decode()


def check(name, actual, expected):
    assert actual == expected, (
        f"{name}: expected {expected}, got {actual}"
    )

    print(f"PASS: {name} ({actual})")


# Page Smoke Tests

for page in ["Devices", "Maintenance", "Reports"]:

    status, html = request("/" + page)

    check(page + " GET", status, 200)


# CSRF and Authentication Tests

for page in ["Devices", "Maintenance"]:

    status, html = request("/" + page)

    parser = TokenParser()
    parser.feed(html)

    assert parser.token, "Anti-forgery token missing"

    # POST without token

    status, _ = request("/" + page + "/Assign", b"")

    check(page + " CSRF protection", status, 400)

    # POST with valid token but without login

    data = urlencode({
        "__RequestVerificationToken": parser.token
    }).encode()

    status, _ = request("/" + page + "/Assign", data)

    check(page + " unauthenticated access", status, 401)


print("\nAll standalone smoke tests passed.")