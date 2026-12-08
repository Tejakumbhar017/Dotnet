
from playwright.sync_api import Page, TimeoutError

class LoginPage:

    def __init__(self, page: Page):
        self.page = page
        self.username = page.get_by_label("Username")
        self.password = page.get_by_label("Password")
        self.sign_in_button = page.get_by_role("button", name="Login")

    def open(self, base_url):
        self.page.goto(f"{base_url}/Auth/Login")

    def submit(self, username, password):
        self.username.fill(username)
        self.password.fill(password)
        self.sign_in_button.click()

    def is_login_successful(self):
        try:
            self.page.wait_for_url("**/DashBoard**", timeout=3000)
            return True
        except TimeoutError:
            return False
