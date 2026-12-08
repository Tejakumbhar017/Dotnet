
import pytest

from playwright.sync_api import Page, expect
from pages.login_page import LoginPage


def test_login_page_is_available(page: Page, base_url):

    login = LoginPage(page)
    login.open(base_url)

    expect(login.heading).to_be_visible()


def test_empty_login(page: Page, base_url):

    login = LoginPage(page)
    login.open(base_url)

    login.login_button.click()

    expect(login.heading).to_be_visible()


def test_invalid_username(page: Page, base_url):

    login = LoginPage(page)
    login.open(base_url)

    login.submit("wronguser123", "wrongpassword123")

    expect(login.page).to_have_url(f"{base_url}/auth")


def test_invalid_password(page: Page, base_url):

    login = LoginPage(page)
    login.open(base_url)

    login.submit("YOUR_VALID_USERNAME", "wrongpassword123")

    expect(login.page).to_have_url(f"{base_url}/auth")


def test_register_link(page: Page, base_url):

    login = LoginPage(page)
    login.open(base_url)

    login.click_register()

    expect(login.page).to_have_url(f"{base_url}/auth/Register")
