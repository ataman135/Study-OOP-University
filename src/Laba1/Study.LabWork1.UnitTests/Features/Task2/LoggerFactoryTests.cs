using System;
using System.Collections.Generic;
using System.Text;
using Study.LabWork1.Features.Task2;

namespace Study.LabWork1.UnitTests.Features.Task2
{
    [TestFixture]
    internal class LoggerFactoryTests
    {
        [Test]
        public void CreateLogger_ConsoleType()
        {
            Logger logger = LoggerFactory.CreateLogger(LogType.Console);

            Assert.That(logger, Is.Not.Null);
            Assert.That(logger, Is.InstanceOf<ConsoleLogger>());
        }

        [Test]
        public void CreateLogger_FileType()
        {
            Logger logger = LoggerFactory.CreateLogger(LogType.File, filePath: "test.log");

            Assert.That(logger, Is.InstanceOf<FileLogger>());
        }

        [Test]
        public void CreateLogger_RemoteType()
        {
            Logger logger = LoggerFactory.CreateLogger(LogType.RemoteServer, serverUrl: "https://test.com/logs");

            Assert.That(logger, Is.InstanceOf<RemoteServerLogger>());
        }

        [Test]
        public void ConsoleLogger_Log()
        {
            var consoleOutput = new StringWriter();
            Console.SetOut(consoleOutput);

            Logger logger = LoggerFactory.CreateLogger(LogType.Console);

            logger.Log("Тестовое сообщение");

            string output = consoleOutput.ToString();
            Assert.That(output, Does.Contain("INFO"));
            Assert.That(output, Does.Contain("Тестовое сообщение"));
        }

        [Test]
        public void FileLogger_Log()
        {
            string testFile = $"test_log.log";

            try
            {
                Logger logger = LoggerFactory.CreateLogger(LogType.File, filePath: testFile);

                logger.Log("Сообщение в файл");

                Assert.That(File.Exists(testFile), Is.True);
                string content = File.ReadAllText(testFile);
                Assert.That(content, Does.Contain("INFO"));
                Assert.That(content, Does.Contain("Сообщение в файл"));
            }
            finally
            {
                if (File.Exists(testFile))
                    File.Delete(testFile);
            }
        }

        [Test]
        public void RemoteServerLogger_Log()
        {
            var consoleOutput = new StringWriter();
            Console.SetOut(consoleOutput);

            Logger logger = LoggerFactory.CreateLogger(LogType.RemoteServer, serverUrl: "https://localhost:8000");

            logger.Log("Тестовое сообщение");

            string output = consoleOutput.ToString();
            Assert.That(output, Does.Contain("[Сервер]"));
            Assert.That(output, Does.Contain("INFO"));
            Assert.That(output, Does.Contain("Тестовое сообщение"));
        }
    }
}
