
from playwright.sync_api import Page, expect

from pages.Register_page import RegisterPage



def test_register_page(page: Page, base_url):

    register = RegisterPage(page)
    register.open(base_url)

    expect(register.heading).to_be_visible()


def test_empty_registration(page: Page, base_url):

    register = RegisterPage(page)
    register.open(base_url)

    register.register_button.click()

    is_valid = page.locator("form").evaluate(
        "(form) => form.checkValidity()"
    )

    assert is_valid is False


def test_empty_username(page: Page, base_url):

    register = RegisterPage(page)
    register.open(base_url)

    register.email.fill("test@example.com")
    register.password.fill("Test@123")
    register.confirm_password.fill("Test@123")

    register.register_button.click()

    assert register.username.evaluate("(element) => element.validity.valid") is False



def test_empty_email(page: Page, base_url):

    register = RegisterPage(page)
    register.open(base_url)

    register.username.fill("testuser")
    register.password.fill("Test@123")
    register.confirm_password.fill("Test@123")

    register.register_button.click()

    assert register.email.evaluate("(element) => element.validity.valid") is False

def test_invalid_email(page: Page, base_url):

    register = RegisterPage(page)
    register.open(base_url)

    register.username.fill("testuser")
    register.email.fill("invalid-email")
    register.password.fill("Test@123")
    register.confirm_password.fill("Test@123")

    register.register_button.click()

    assert register.email.evaluate("(element) => element.validity.valid") is False


def test_login_link(page: Page, base_url):

    register = RegisterPage(page)
    register.open(base_url)

    register.click_login()

    expect(page).to_have_url(f"{base_url}/auth")
