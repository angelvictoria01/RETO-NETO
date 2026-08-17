import { test, expect } from "@playwright/test";

test.describe("Login y dashboard ejecutivo", () => {
  test("un usuario demo puede iniciar sesion y ver el dashboard con KPIs", async ({ page }) => {
    await page.goto("/login");

    await expect(page.getByRole("heading", { name: "VSAFE Monitor Cloud" })).toBeVisible();

    await page.getByRole("button", { name: "Iniciar sesion" }).click();

    await expect(page.getByRole("heading", { name: "Dashboard ejecutivo" })).toBeVisible({ timeout: 15000 });
    await expect(page.getByText("Equipos totales")).toBeVisible();
  });

  test("credenciales invalidas muestran un mensaje de error claro", async ({ page }) => {
    await page.goto("/login");

    await page.getByLabel("Correo").fill("inexistente@vsafe.demo");
    await page.getByLabel("Contrasena").fill("clave-incorrecta");
    await page.getByRole("button", { name: "Iniciar sesion" }).click();

    await expect(page.getByText("Credenciales invalidas")).toBeVisible({ timeout: 10000 });
  });
});
