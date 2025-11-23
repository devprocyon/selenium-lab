using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace SeleniumLab
{
    [TestFixture]
    public class TheInternetTests
    {
        private const int ImplicitWaitSeconds = 5;
        private const int ExplicitWaitSeconds = 10;

        private const string BaseUrl = "https://the-internet.herokuapp.com";
        
        private IWebDriver _driver;
        private WebDriverWait _wait;

        [SetUp]
        public void Setup()
        {
            _driver = new ChromeDriver();
            _driver.Manage().Window.Maximize();
            _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(ImplicitWaitSeconds);
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(ExplicitWaitSeconds));
        } 

        [TearDown]
        public void Teardown()
        {
            _driver.Quit();
            _driver.Dispose();   
        }

        /// <summary>
        /// Test adding and removing multiple elements on the "Add/Remove Elements" page.
        /// Verifies that the correct number of "Delete" buttons appear and disappear sequentially.
        /// </summary>
        [Test]
        public void AddRemoveElements_AddAndDeleteMultiple_ShouldUpdateElementsCount()
        {
            const string AddButtonSelector = "button[onclick='addElement()']";
            const string DeleteButtonClass = "added-manually";
            
            int numberOfElements = 5;

            // Navigate to the "Add/Remove Elements" page
            _driver.Navigate().GoToUrl($"{BaseUrl}/add_remove_elements/");

            // Find the "Add Element" button
            var addButton = _driver.FindElement(By.CssSelector(AddButtonSelector));

            // Add elements in a loop
            for (int i = 0; i < numberOfElements; i++)
            {
                addButton.Click();
            }

            // Retrieve all "Delete" buttons and verify count
            var deleteButtons = _driver.FindElements(By.ClassName(DeleteButtonClass));
            Assert.That(deleteButtons.Count, Is.EqualTo(numberOfElements),
                $"There should be {numberOfElements} 'Delete' buttons after adding.");

            // Delete elements one by one in a loop
            for (int i = 0; i < numberOfElements; i++)
            {
                deleteButtons.First().Click();

                // Update the list of remaining delete buttons
                deleteButtons = _driver.FindElements(By.ClassName(DeleteButtonClass));
                Assert.That(deleteButtons.Count, Is.EqualTo(numberOfElements - i - 1),
                    $"There should be {numberOfElements - i - 1} 'Delete' buttons remaining after deletion.");
            }

            // Final check: no "Delete" buttons should remain
            Assert.That(deleteButtons.Count, Is.EqualTo(0), "All 'Delete' buttons should be removed.");
        }

        /// <summary>
        /// Test toggling checkboxes on the "Checkboxes" page.
        /// Verifies initial states and ensures checkboxes update their selection state after clicking.
        /// </summary>
        [Test]
        public void Checkboxes_ToggleCheckboxes_ShouldUpdateSelectionState()
        {
            const string CheckboxSelector = "#checkboxes input[type='checkbox']";

            // Navigate to the "Checkboxes" page
            _driver.Navigate().GoToUrl($"{BaseUrl}/checkboxes");

            // Get all checkboxes
            var checkboxes = _driver.FindElements(By.CssSelector(CheckboxSelector));
            var firstCheckbox = checkboxes[0];
            var secondCheckbox = checkboxes[1];

            // Verify initial selection state
            Assert.That(!firstCheckbox.Selected, "Checkbox 1 should not be selected initially");
            Assert.That(secondCheckbox.Selected, "Checkbox 2 should be selected initially");

            // Click both checkboxes
            firstCheckbox.Click();
            secondCheckbox.Click();

            // Verify that the selection states are correct after click
            Assert.That(firstCheckbox.Selected, "Checkbox 1 should be selected after click");
            Assert.That(!secondCheckbox.Selected, "Checkbox 2 should not be selected after click");
        }

        /// <summary>
        /// Test selecting options from a dropdown list on the "Dropdown List" page.
        /// Verifies that the default option is selected initially and selection updates correctly.
        /// </summary>
        [Test]
        public void Dropdown_SelectOptions_ShouldDisplaySelectedOption()
        {
            const string DropdownId = "dropdown";
            
            string defaultOption = "Please select an option";
            string firstOption = "Option 1";
            string secondOption = "Option 2";

            // Navigate to the "Dropdown List" page
            _driver.Navigate().GoToUrl($"{BaseUrl}/dropdown");

            // Find the dropdown element and wrap it in SelectElement
            var dropdownElement = _driver.FindElement(By.Id(DropdownId));
            var selectElement = new SelectElement(dropdownElement);

            // Verify initial selection state
            Assert.That(selectElement.SelectedOption.Text, Is.EqualTo(defaultOption),
                $"Initially, '{defaultOption}' should be selected");

            // Select Option 1
            selectElement.SelectByText(firstOption);

            // Verify that Option 1 is selected
            Assert.That(selectElement.SelectedOption.Text, Is.EqualTo(firstOption),
                $"'{firstOption}' should be selected after selection");

            // Select Option 2
            selectElement.SelectByText(secondOption);

            // Verify that Option 2 is selected
            Assert.That(selectElement.SelectedOption.Text, Is.EqualTo(secondOption),
                $"'{secondOption}' should be selected after selection");
        }

        /// <summary>
        /// Test entering numeric values in the "Inputs" page input field.
        /// Verifies that only numeric values are accepted and displayed correctly.
        /// </summary>
        [Test]
        public void Inputs_EnterNumericValue_ShouldDisplayCorrectNumber()
        {
            const string InputTag = "input";
            
            string expectedValue = "1234";
            string testValue = expectedValue + "abc";

            // Navigate to the "Inputs" page
            _driver.Navigate().GoToUrl($"{BaseUrl}/inputs");

            // Find the input field
            var inputField = _driver.FindElement(By.TagName(InputTag));

            // Enter the test value
            inputField.SendKeys(testValue);

            // Retrieve the value attribute and verify
            string? actualValue = inputField.GetAttribute("value");
            Assert.That(actualValue, Is.EqualTo(expectedValue),
                $"Input field should contain '{expectedValue}' after typing");
        }

        /// <summary>
        /// Test clicking status code links on the "Status Codes" page.
        /// Verifies that the page displays the correct message corresponding to each HTTP status code.
        /// </summary>
        [TestCase(200)]
        [TestCase(301)]
        [TestCase(404)]
        [TestCase(500)]
        public void StatusCodes_ClickLink_ShouldShowCorrectMessage(int statusCode)
        {
            // Navigate to the "Status Codes" page
            _driver.Navigate().GoToUrl($"{BaseUrl}/status_codes");
            
            // Click the link corresponding to the given status code
            string linkText = statusCode.ToString();
            _driver.FindElement(By.LinkText(linkText)).Click();
            
            // Retrieve and trim the content text
            var contentText = _driver.FindElement(By.TagName("p")).Text.Trim();

            // Verify that the content starts with the expected status code message
            Assert.That(contentText, Does.StartWith($"This page returned a {statusCode} status code"),
                $"The page should display the correct message for status code {statusCode}");
        }

        /// <summary>
        /// Test enabling a disabled input field on the "Dynamic Controls" page.
        /// Verifies that the input becomes editable and the confirmation message is displayed.
        /// </summary>
        [Test]
        public void DynamicControls_ClickEnableButton_ShouldMakeInputEditable()
        {
            const string ButtonSelector = "#input-example button";
            const string InputSelector = "#input-example input";
            const string MessageId = "message";

            string expectedMessage = "It's enabled!";

            // Navigate to the "Dynamic Controls" page
            _driver.Navigate().GoToUrl($"{BaseUrl}/dynamic_controls");

            // Find and click the "Enable" button
            var enableButton = _driver.FindElement(By.CssSelector(ButtonSelector));
            enableButton.Click();

            // Wait until the confirmation message becomes visible
            _wait.Until(ExpectedConditions.ElementIsVisible(By.Id(MessageId)));

            // Find the input field and verify it is enabled
            var inputField = _driver.FindElement(By.CssSelector(InputSelector));
            Assert.That(inputField.Enabled, "Input should become enabled after clicking 'Enable' button");

            // Verify the confirmation message text
            var message = _driver.FindElement(By.Id(MessageId)).Text;
            Assert.That(message, Is.EqualTo(expectedMessage),
                $"The confirmation message should be '{expectedMessage}'");
        }

        /// <summary>
        /// Test uploading a file on the "File Uploader" page.
        /// Verifies that the uploaded file name is displayed correctly after submission.
        /// </summary>
        [Test]
        public void FileUpload_UploadFile_ShouldShowUploadedFileName()
        {
            const string FileInputId = "file-upload";
            const string SubmitButtonId = "file-submit";
            const string UploadedFilesId = "uploaded-files";
            
            string fileName = "test.txt";
            string fileContent = "test content";
            
            // Navigate to the "File Uploader" page
            _driver.Navigate().GoToUrl($"{BaseUrl}/upload");

            // Get full path of the test file
            string filePath = Path.GetFullPath(fileName);

            // Create the file if it does not exist
            if (!File.Exists(filePath))
            {
                File.WriteAllText(filePath, fileContent);
            }

            // Upload the file
            var fileInput = _driver.FindElement(By.Id(FileInputId));
            fileInput.SendKeys(filePath);

            // Wait until the file input contains the file path
            _wait.Until(driver => fileInput.GetAttribute("value")!.Contains(fileName));

            // Click the "Upload" button
            _driver.FindElement(By.Id(SubmitButtonId)).Click();

            // Wait until the uploaded file element is visible
            _wait.Until(ExpectedConditions.ElementIsVisible(By.Id(UploadedFilesId)));

            // Verify that the uploaded file name is displayed
            var uploadedFiles = _driver.FindElement(By.Id(UploadedFilesId)).Text;
            Assert.That(uploadedFiles, Is.EqualTo(fileName),
                $"Uploaded file name should be '{fileName}'");
        }

        /// <summary>
        /// Test interacting with a JavaScript confirm alert on the "JavaScript Alerts" page.
        /// Verifies that the alert text is correct and that pressing OK updates the result message.
        /// </summary>
        [Test]
        public void JavaScriptAlerts_ClickConfirm_ShouldDisplayOkResult()
        {
            const string ConfirmButtonSelector = "button[onclick='jsConfirm()']";
            const string ResultId = "result";
            
            string expectedAlertText = "I am a JS Confirm";
            string expectedResultText = "You clicked: Ok";
         
            // Navigate to the "JavaScript Alerts" page
            _driver.Navigate().GoToUrl($"{BaseUrl}/javascript_alerts");

            // Click the "JS Confirm" button
            _driver.FindElement(By.CssSelector(ConfirmButtonSelector)).Click();

            // Wait until the alert is present
            _wait.Until(ExpectedConditions.AlertIsPresent());

            // Switch to the alert
            var alert = _driver.SwitchTo().Alert();

            // Verify alert text
            Assert.That(alert.Text, Is.EqualTo(expectedAlertText),
                $"Alert text should be '{expectedAlertText}'");

            // Press OK on the alert
            alert.Accept();

            // Wait until the result message is visible
            _wait.Until(ExpectedConditions.ElementIsVisible(By.Id(ResultId)));

            // Verify the result text
            var resultText = _driver.FindElement(By.Id(ResultId)).Text;
            Assert.That(resultText, Is.EqualTo(expectedResultText),
                $"Result message should be '{expectedResultText}' after confirming alert");
        }

        /// <summary>
        /// Test opening a new window from the "Multiple Windows" page.
        /// Verifies that the new window opens with the correct title.
        /// </summary>
        [Test]
        public void MultipleWindows_ClickLink_ShouldOpenNewTabWithCorrectTitle()
        {
            const string LinkText = "Click Here";
            const string HeaderTag = "h3";
            
            string expectedTitle = "New Window";

            // Navigate to the "Multiple Windows" page
            _driver.Navigate().GoToUrl($"{BaseUrl}/windows");

            // Store the handle of the original window
            string originalWindow = _driver.CurrentWindowHandle;

            // Click the link to open a new window
            _driver.FindElement(By.LinkText(LinkText)).Click();

            // Wait until a second window appears
            _wait.Until(driver => driver.WindowHandles.Count == 2);

            // Switch to the new window
            foreach (var window in _driver.WindowHandles)
            {
                if (window != originalWindow)
                {
                    _driver.SwitchTo().Window(window);
                    break;
                }
            }

            // Verify the title of the new window
            var newWindowTitle = _driver.FindElement(By.TagName(HeaderTag)).Text;
            Assert.That(newWindowTitle, Is.EqualTo(expectedTitle),
                $"The new window should have the title '{expectedTitle}'");

            // Close the new window and switch back to the original
            _driver.Close();
            _driver.SwitchTo().Window(originalWindow);
        }

        /// <summary>
        /// Test triggering a notification message on the "Notification Messages" page.
        /// Verifies that clicking the link displays a message containing the expected text fragment.
        /// </summary>
        [Test]
        public void NotificationMessages_ClickLink_ShouldShowActionMessage()
        {
            const string LinkText = "Click here";
            const string FlashId = "flash";
            
            string expectedTextFragment = "Action";

            // Navigate to the "Notification Messages" page
            _driver.Navigate().GoToUrl($"{BaseUrl}/notification_message_rendered");

            // Click the link to trigger the notification message
            _driver.FindElement(By.LinkText(LinkText)).Click();

            // Wait until the flash message becomes visible
            _wait.Until(ExpectedConditions.ElementIsVisible(By.Id(FlashId)));

            // Retrieve the message text
            var messageText = _driver.FindElement(By.Id(FlashId)).Text;

            // Verify that the message contains the expected text fragment
            Assert.That(messageText, Does.Contain(expectedTextFragment),
                $"The notification message should contain '{expectedTextFragment}'");
        }
    }
}
