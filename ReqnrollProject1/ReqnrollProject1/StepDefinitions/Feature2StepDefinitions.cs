using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using Microsoft.VisualStudio.TestPlatform.ObjectModel;
using Reqnroll;
using System;
using PlaywrightTests;
using static Microsoft.Playwright.Assertions;

namespace ReqnrollProject1.StepDefinitions
{
    
    public class Feature2StepDefinitions :TestBase
    {
        [When("I open the main page")]
        public async Task WhenIOpenTheMainPage()
        {

            await Page.GotoAsync("https://the-internet.herokuapp.com/");

        }

        [Then("Main page is open")]
        public async Task ThenMainPageIsOpen()
        {
            var mainPageHeader = Page.GetByRole(AriaRole.Heading, new() { Name = "Welcome to the-internet" });
            await Expect(mainPageHeader).ToBeVisibleAsync();
        }

        [When("I open the JavaScript Alerts page")]
        public async Task WhenIOpenTheJavaScriptAlertsPage()
        {
            await Page.GetByRole(AriaRole.Link, new() { Name = "JavaScript Alerts" }).ClickAsync();
            //   
        }

        [Then("JavaScript Alerts page is open")]
        public async Task ThenJavaScriptAlertsPageIsOpen()
        {
            var jSAlertPageHeader = Page.GetByRole(AriaRole.Heading, new() { Name = "JavaScript Alerts" });
            await Expect(jSAlertPageHeader).ToBeVisibleAsync();
        }

        [When("I open Dialog and click dismiss button")]
        public async Task WhenIOpenDialogAndClickDismissButton()
        {
            Page.Dialog += async (_, dialog) => await dialog.DismissAsync();
            await Page.GetByRole(AriaRole.Button, new() { Name = "Click for JS Confirm" }).ClickAsync();

        }

        [Then("Message {string} appears")]
        public async Task ThenMessageAppears(string p0)
        {
            var result = Page.GetByText("You clicked: Cancel");
            await Expect(result).ToBeVisibleAsync();
        }

    }
}



