using System;
using System.Linq;
using System.Globalization;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using Xunit;

namespace project3.selenium;

public class AcademicOneE2ETests : IDisposable
{
    private readonly IWebDriver driver;
    private readonly WebDriverWait wait;
    private readonly string url = Environment.GetEnvironmentVariable("ACADEMICONE_URL") ?? "http://localhost:5173";
    private const string Password = "E2eTest@12345";

    public AcademicOneE2ETests()
    {
        var options = new ChromeOptions();
        options.AddArgument("--window-size=1440,1000");
        driver = new ChromeDriver(options);
        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
        wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException), typeof(NoSuchElementException));
    }

    private T Until<T>(string step, Func<IWebDriver,T> condition)
    {
        wait.Message = step;
        return wait.Until(condition);
    }
    private IWebElement Find(By by) => Until("Find " + by,
        d => d.FindElements(by).FirstOrDefault(e => e.Displayed && e.Enabled))!;
    private void Click(By by) => Until("Click " + by, d => {
        var e = d.FindElements(by).FirstOrDefault(x => x.Displayed && x.Enabled);
        if (e == null) return false;
        try { e.Click(); return true; }
        catch (ElementClickInterceptedException) { return false; }
        catch (ElementNotInteractableException) { return false; }
    });
    private static By Button(string text, bool dialog = false) => By.XPath(
        (dialog ? "//*[@role='dialog']" : "") + $"//button[contains(normalize-space(.), '{text}')]");
    private static By Text(string text) => By.XPath($"//*[normalize-space(.)='{text}']");
    private static By Field(string label, bool dialog = false) => By.XPath(
        (dialog ? "//*[@role='dialog']" : "") + $"//input[@id = //label[starts-with(normalize-space(.), '{label}')]/@for]");
    private void Fill(string label, string value, bool dialog = false)
    {
        var input = Find(Field(label, dialog));
        input.Click();
        input.SendKeys(Keys.Control + "a");
        input.SendKeys(Keys.Backspace);
        input.SendKeys(value);
    }
    private void OpenDropdown(string label, bool dialog = false)
    {
        // MUI TextField select: label and combobox share a FormControl.
        string scope = dialog ? "//*[@role='dialog']" : "";
        var by = By.XPath(scope + $"//label[starts-with(normalize-space(.), '{label}')]/ancestor::*[contains(concat(' ',normalize-space(@class),' '),' MuiFormControl-root ')][1]//*[@role='combobox']");
        Click(by);
        Until("Open menu: " + label, d => d.FindElements(By.CssSelector("[role='listbox']")).Any(e => e.Displayed));
    }
    private string ChooseOption(string? option)
    {
        var by = option == null
            ? By.CssSelector("[role='listbox'] [role='option']:not([aria-disabled='true'])")
            : By.XPath($"//*[@role='listbox']//*[@role='option' and normalize-space(.)='{option}']");
        var name = Find(by).Text;
        Click(by);
        Until("Menu closes after selecting " + name, d => !d.FindElements(By.CssSelector("[role='listbox']")).Any(e => e.Displayed));
        return name;
    }
    private void Select(string label, string option, bool dialog = false)
    {
        OpenDropdown(label, dialog);
        ChooseOption(option);
    }
    private void Open() => driver.Navigate().GoToUrl(url);
    private void Login(string email, string password)
    {
        Fill("Email address", email);
        Fill("Password", password);
        Click(By.CssSelector(".auth form button[type='submit']"));
    }
    private void Register(string name, string email, bool teacher, string key)
    {
        Click(Button("Create an account"));
        Fill("Full name", name);
        var dob = Find(Field("Date of birth"));
        ((IJavaScriptExecutor)driver).ExecuteScript(@"const el=arguments[0]; Object.getOwnPropertyDescriptor(HTMLInputElement.prototype,'value').set.call(el,'2000-05-20'); el.dispatchEvent(new Event('input',{bubbles:true})); el.dispatchEvent(new Event('change',{bubbles:true}));", dob);
        Assert.Equal("2000-05-20", dob.GetDomProperty("value"));
        // Student is the default designation in App.jsx.
        if (teacher) Select("Designation", "Teacher");
        Select("Department", "ECE");
        if (teacher) Fill("Teacher registration key", key);
        Fill("Email address", email);
        Fill("Password", Password);
        Click(Button("Create account"));
        Until("Registration result for " + email, d => {
            var error = d.FindElements(By.CssSelector(".MuiAlert-standardError, .MuiAlert-filledError, .MuiAlert-outlinedError")).FirstOrDefault(e => e.Displayed);
            if (error != null) throw new InvalidOperationException("Registration failed: " + error.Text);
            return d.FindElements(Text("Account created. Sign in to continue.")).Any(e => e.Displayed);
        });
        Find(Text("Welcome back."));
    }
    private void Logout()
    {
        Click(Button("Sign out"));
        Find(Text("Welcome back."));
    }
    private static By Row(string name) => By.XPath($"//tbody/tr[td[normalize-space(.)='{name}']]");
    private void RowButton(string name, string button) => Click(By.XPath($"//tbody/tr[td[normalize-space(.)='{name}']]//button[normalize-space(.)='{button}']"));
    private void WaitForMarks(string name, decimal marks) => Until("Marks for " + name + " = " + marks, d => d.FindElements(Row(name)).Any(r => r.FindElements(By.CssSelector(".score")).Any(s => decimal.TryParse(s.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out var n) && n == marks)));
    private void WaitForDialogClosed() => Until("Dialog closes", d => !d.FindElements(By.CssSelector("[role='dialog']")).Any(e => e.Displayed));

    [Fact]
    public void LoginPageDisplaysFields()
    {
        Open();
        Assert.True(Find(Field("Email address")).Displayed);
        Assert.True(Find(Field("Password")).Displayed);
        Assert.True(Find(Button("Sign in")).Displayed);
    }

    [Fact]
    public void InvalidLoginShowsError()
    {
        Open();
        Login($"missing-{Guid.NewGuid():N}@example.com", Password);
        Assert.Contains("Invalid email or password", Find(By.CssSelector("[role='alert']")).Text);
    }

    [Fact]
    public void TeacherAndStudentCompleteAcademicRecordFlow()
    {
        var key = Environment.GetEnvironmentVariable("ACADEMICONE_TEACHER_KEY");
        Assert.False(string.IsNullOrWhiteSpace(key), "Set ACADEMICONE_TEACHER_KEY before running this test.");
        var id = Guid.NewGuid().ToString("N")[..10];
        var teacherEmail = $"teacher-{id}@example.com";
        var studentEmail = $"student-{id}@example.com";
        var studentName = $"E2E Student {id}";
        Open();
        Register($"E2E Teacher {id}", teacherEmail, true, key!);
        Register(studentName, studentEmail, false, key!);
        Login(teacherEmail, Password);
        Find(Text("The marks ledger."));
        Click(Button("Add record"));
        Select("Student", studentName, true);
        OpenDropdown("Subject", true);
        var subjectName = ChooseOption(null);
        Fill("Marks", "85", true);
        Click(Button("Save record", true));
        WaitForDialogClosed();
        WaitForMarks(studentName, 85);
        RowButton(studentName, "Edit");
        Fill("Marks", "95", true);
        Click(Button("Save record", true));
        WaitForDialogClosed();
        WaitForMarks(studentName, 95);
        Logout();
        Login(studentEmail, Password);
        Find(Text("Read-only access"));
        Until("Student sees updated marks for " + subjectName, d => d.FindElements(By.CssSelector(".subject-grid article")).Any(a => a.FindElements(By.TagName("h3")).Any(h => h.Text == subjectName) && a.FindElements(By.TagName("strong")).Any(s => s.Text.Split('/')[0].Trim() == "95")));
        Assert.Empty(driver.FindElements(Button("Add record")));
        Assert.Empty(driver.FindElements(Button("Edit")));
        Assert.Empty(driver.FindElements(Button("Delete")));
        Logout();
        Login(teacherEmail, Password);
        RowButton(studentName, "Delete");
        Click(Button("Delete", true));
        WaitForDialogClosed();
        // The actual React source uses this same success message for deletion.
        Find(Text("Record successfully saved."));
        Until("Deleted row disappears", d => d.FindElements(Row(studentName)).Count == 0);
        Click(Button("Refresh"));
        Until("Refresh completes", d => !d.FindElements(By.CssSelector(".content > [role='progressbar']")).Any(e => e.Displayed) && d.FindElements(Button("Refresh")).Any(e => e.Enabled));
        Assert.Empty(driver.FindElements(Row(studentName)));
        Logout();
    }

    public void Dispose()
    {
        try { driver.Quit(); } finally { driver.Dispose(); }
    }
}
