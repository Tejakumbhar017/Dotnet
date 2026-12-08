
from playwright.sync_api import Page


class RegisterPage:

    def __init__(self, page: Page):

        self.page = page

        self.heading = page.get_by_role("heading", name="Register")

        self.username = page.get_by_label("Username", exact=True)
        self.email = page.get_by_label("Email", exact=True)
        self.password = page.get_by_label("Password", exact=True)
        self.confirm_password = page.get_by_label(
            "Confirm Password", exact=True
        )

        self.register_button = page.get_by_role(
            "button", name="Register"
        )

        self.login_link = page.get_by_role(
            "link", name="Login here"
        )

    def open(self, base_url):
        self.page.goto(f"{base_url}/auth/Register")

    def register(self, username, email, password, confirm_password):

        self.username.fill(username)
        self.email.fill(email)
        self.password.fill(password)
        self.confirm_password.fill(confirm_password)

        self.register_button.click()

    def click_login(self):
        self.login_link.click()
