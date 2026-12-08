
from playwright.sync_api import Page, expect
from pages.home_page import HomePage


def test_home_page_is_available(page: Page, base_url):
    home = HomePage(page)

    home.open(base_url)

    expect(home.welcome_heading).to_be_visible()
