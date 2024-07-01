namespace Mortise.ChromiumAccessibility.Puppeteer.Exceptions;

public class PuppeteerPoolException(string message, Exception ex = null) : InvalidOperationException(message, ex);