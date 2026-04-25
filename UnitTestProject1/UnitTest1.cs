using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TimeApp;

namespace TimeAppTests
{
    [TestClass]
    public class UnitTest1
    {
        // ================= 1. Изменение на часы, минуты, секунды =================
        [TestMethod]
        public void AddTime_10hAnd1h30m15s_11h30m15s_returned()
        {
            Time t = new Time(10, 0, 0);

            t.AddTime(1, 30, 15);

            Assert.AreEqual(11, t.Hours);
            Assert.AreEqual(30, t.Minutes);
            Assert.AreEqual(15, t.Seconds);
        }

        [TestMethod]
        public void AddTime_23hAnd2h_01h00m00s_returned()
        {
            Time t = new Time(23, 0, 0);

            t.AddTime(2, 0, 0);

            Assert.AreEqual(1, t.Hours);
            Assert.AreEqual(0, t.Minutes);
            Assert.AreEqual(0, t.Seconds);
        }

        [TestMethod]
        public void AddTime_10hAndMinus1h30m_08h30m00s_returned()
        {
            Time t = new Time(10, 0, 0);

            t.AddTime(-1, -30, 0);

            Assert.AreEqual(8, t.Hours);
            Assert.AreEqual(30, t.Minutes);
            Assert.AreEqual(0, t.Seconds);
        }

        [TestMethod]
        public void AddTime_12h12m12sAnd0_12h12m12s_returned()
        {
            Time t = new Time(12, 12, 12);

            t.AddTime(0, 0, 0);

            Assert.AreEqual(12, t.Hours);
            Assert.AreEqual(12, t.Minutes);
            Assert.AreEqual(12, t.Seconds);
        }

        [TestMethod]
        public void AddTime_0hAnd25h_01h00m00s_returned()
        {
            Time t = new Time(0, 0, 0);

            t.AddTime(25, 0, 0);

            Assert.AreEqual(1, t.Hours);
            Assert.AreEqual(0, t.Minutes);
            Assert.AreEqual(0, t.Seconds);
        }

        // ================= 2. Изменение на минуты =================
        [TestMethod]
        public void AddMinutes_10h10mAnd20m_10h30m00s_returned()
        {
            Time t = new Time(10, 10, 0);

            t.AddMinutes(20);

            Assert.AreEqual(10, t.Hours);
            Assert.AreEqual(30, t.Minutes);
            Assert.AreEqual(0, t.Seconds);
        }

        [TestMethod]
        public void AddMinutes_10h50mAnd20m_11h10m00s_returned()
        {
            Time t = new Time(10, 50, 0);

            t.AddMinutes(20);

            Assert.AreEqual(11, t.Hours);
            Assert.AreEqual(10, t.Minutes);
            Assert.AreEqual(0, t.Seconds);
        }

        [TestMethod]
        public void AddMinutes_23h50mAnd20m_00h10m00s_returned()
        {
            Time t = new Time(23, 50, 0);

            t.AddMinutes(20);

            Assert.AreEqual(0, t.Hours);
            Assert.AreEqual(10, t.Minutes);
            Assert.AreEqual(0, t.Seconds);
        }

        [TestMethod]
        public void AddMinutes_10h10mAndMinus20m_09h50m00s_returned()
        {
            Time t = new Time(10, 10, 0);

            t.AddMinutes(-20);

            Assert.AreEqual(9, t.Hours);
            Assert.AreEqual(50, t.Minutes);
            Assert.AreEqual(0, t.Seconds);
        }

        [TestMethod]
        public void AddMinutes_15hAnd0m_15h00m00s_returned()
        {
            Time t = new Time(15, 0, 0);

            t.AddMinutes(0);

            Assert.AreEqual(15, t.Hours);
            Assert.AreEqual(0, t.Minutes);
            Assert.AreEqual(0, t.Seconds);
        }

        // ================= 3. Изменение на секунды =================
        [TestMethod]
        public void AddSeconds_10h10sAnd20s_10h00m30s_returned()
        {
            Time t = new Time(10, 0, 10);

            t.AddSeconds(20);

            Assert.AreEqual(10, t.Hours);
            Assert.AreEqual(0, t.Minutes);
            Assert.AreEqual(30, t.Seconds);
        }

        [TestMethod]
        public void AddSeconds_10h50sAnd20s_10h01m10s_returned()
        {
            Time t = new Time(10, 0, 50);

            t.AddSeconds(20);

            Assert.AreEqual(10, t.Hours);
            Assert.AreEqual(1, t.Minutes);
            Assert.AreEqual(10, t.Seconds);
        }

        [TestMethod]
        public void AddSeconds_10h10sAndMinus20s_09h59m50s_returned()
        {
            Time t = new Time(10, 0, 10);

            t.AddSeconds(-20);

            Assert.AreEqual(9, t.Hours);
            Assert.AreEqual(59, t.Minutes);
            Assert.AreEqual(50, t.Seconds);
        }

        [TestMethod]
        public void AddSeconds_10hAnd3600s_11h00m00s_returned()
        {
            Time t = new Time(10, 0, 0);

            t.AddSeconds(3600);

            Assert.AreEqual(11, t.Hours);
            Assert.AreEqual(0, t.Minutes);
            Assert.AreEqual(0, t.Seconds);
        }

        [TestMethod]
        public void AddSeconds_12hAnd0s_12h00m00s_returned()
        {
            Time t = new Time(12, 0, 0);

            t.AddSeconds(0);

            Assert.AreEqual(12, t.Hours);
            Assert.AreEqual(0, t.Minutes);
            Assert.AreEqual(0, t.Seconds);
        }

        // ================= 4. Сложение времени (+) =================
        [TestMethod]
        public void OpAdd_10hAnd2h30m_12h30m00s_returned()
        {
            Time t1 = new Time(10, 0, 0);
            Time t2 = new Time(2, 30, 0);

            Time result = t1 + t2;

            Assert.AreEqual(12, result.Hours);
            Assert.AreEqual(30, result.Minutes);
            Assert.AreEqual(0, result.Seconds);
        }

        [TestMethod]
        public void OpAdd_20hAnd5h_01h00m00s_returned()
        {
            Time t1 = new Time(20, 0, 0);
            Time t2 = new Time(5, 0, 0);

            Time result = t1 + t2;

            Assert.AreEqual(1, result.Hours);
            Assert.AreEqual(0, result.Minutes);
            Assert.AreEqual(0, result.Seconds);
        }

        [TestMethod]
        public void OpAdd_40sAnd30s_00h01m10s_returned()
        {
            Time t1 = new Time(0, 0, 40);
            Time t2 = new Time(0, 0, 30);

            Time result = t1 + t2;

            Assert.AreEqual(0, result.Hours);
            Assert.AreEqual(1, result.Minutes);
            Assert.AreEqual(10, result.Seconds);
        }

        [TestMethod]
        public void OpAdd_0hAnd0h_00h00m00s_returned()
        {
            Time t1 = new Time(0, 0, 0);
            Time t2 = new Time(0, 0, 0);

            Time result = t1 + t2;

            Assert.AreEqual(0, result.Hours);
            Assert.AreEqual(0, result.Minutes);
            Assert.AreEqual(0, result.Seconds);
        }

        [TestMethod]
        public void OpAdd_23h59m59sAnd2s_00h00m01s_returned()
        {
            Time t1 = new Time(23, 59, 59);
            Time t2 = new Time(0, 0, 2);

            Time result = t1 + t2;

            Assert.AreEqual(0, result.Hours);
            Assert.AreEqual(0, result.Minutes);
            Assert.AreEqual(1, result.Seconds);
        }

        // ================= 5. Вычитание времени (-) =================
        [TestMethod]
        public void OpSub_10h30mAnd2h10m_08h20m00s_returned()
        {
            Time t1 = new Time(10, 30, 0);
            Time t2 = new Time(2, 10, 0);

            Time result = t1 - t2;

            Assert.AreEqual(8, result.Hours);
            Assert.AreEqual(20, result.Minutes);
            Assert.AreEqual(0, result.Seconds);
        }

        [TestMethod]
        public void OpSub_1hAnd3h_22h00m00s_returned()
        {
            Time t1 = new Time(1, 0, 0);
            Time t2 = new Time(3, 0, 0);

            Time result = t1 - t2;

            Assert.AreEqual(22, result.Hours);
            Assert.AreEqual(0, result.Minutes);
            Assert.AreEqual(0, result.Seconds);
        }

        [TestMethod]
        public void OpSub_10sAnd20s_09m50s_returned()
        {
            Time t1 = new Time(10, 10, 10);
            Time t2 = new Time(0, 0, 20);

            Time result = t1 - t2;

            Assert.AreEqual(10, result.Hours);
            Assert.AreEqual(9, result.Minutes);
            Assert.AreEqual(50, result.Seconds);
        }

        [TestMethod]
        public void OpSub_15hAnd15h_00h00m00s_returned()
        {
            Time t1 = new Time(15, 15, 15);
            Time t2 = new Time(15, 15, 15);

            Time result = t1 - t2;

            Assert.AreEqual(0, result.Hours);
            Assert.AreEqual(0, result.Minutes);
            Assert.AreEqual(0, result.Seconds);
        }

        [TestMethod]
        public void OpSub_12hAnd0h_12h00m00s_returned()
        {
            Time t1 = new Time(12, 0, 0);
            Time t2 = new Time(0, 0, 0);

            Time result = t1 - t2;

            Assert.AreEqual(12, result.Hours);
            Assert.AreEqual(0, result.Minutes);
            Assert.AreEqual(0, result.Seconds);
        }

        // ================= 6. Сравнение равных (==) =================
        [TestMethod]
        public void OpEq_10hAnd10h_True_returned()
        {
            Time t1 = new Time(10, 0, 0);
            Time t2 = new Time(10, 0, 0);

            bool actual = (t1 == t2);

            Assert.AreEqual(true, actual);
        }

        [TestMethod]
        public void OpEq_10hAnd11h_False_returned()
        {
            Time t1 = new Time(10, 0, 0);
            Time t2 = new Time(11, 0, 0);

            bool actual = (t1 == t2);

            Assert.AreEqual(false, actual);
        }

        [TestMethod]
        public void OpEq_10mAnd20m_False_returned()
        {
            Time t1 = new Time(10, 10, 0);
            Time t2 = new Time(10, 20, 0);

            bool actual = (t1 == t2);

            Assert.AreEqual(false, actual);
        }

        [TestMethod]
        public void OpEq_10sAnd20s_False_returned()
        {
            Time t1 = new Time(10, 0, 10);
            Time t2 = new Time(10, 0, 20);

            bool actual = (t1 == t2);

            Assert.AreEqual(false, actual);
        }

        [TestMethod]
        public void OpEq_0hAnd0h_True_returned()
        {
            Time t1 = new Time(0, 0, 0);
            Time t2 = new Time(0, 0, 0);

            bool actual = (t1 == t2);

            Assert.AreEqual(true, actual);
        }

        // ================= 7. Сравнение (>) =================
        [TestMethod]
        public void OpGt_11hAnd10h_True_returned()
        {
            Time t1 = new Time(11, 0, 0);
            Time t2 = new Time(10, 0, 0);

            bool actual = (t1 > t2);

            Assert.AreEqual(true, actual);
        }

        [TestMethod]
        public void OpGt_9hAnd10h_False_returned()
        {
            Time t1 = new Time(9, 0, 0);
            Time t2 = new Time(10, 0, 0);

            bool actual = (t1 > t2);

            Assert.AreEqual(false, actual);
        }

        [TestMethod]
        public void OpGt_30mAnd20m_True_returned()
        {
            Time t1 = new Time(10, 30, 0);
            Time t2 = new Time(10, 20, 0);

            bool actual = (t1 > t2);

            Assert.AreEqual(true, actual);
        }

        [TestMethod]
        public void OpGt_10mAnd20m_False_returned()
        {
            Time t1 = new Time(10, 10, 0);
            Time t2 = new Time(10, 20, 0);

            bool actual = (t1 > t2);

            Assert.AreEqual(false, actual);
        }

        [TestMethod]
        public void OpGt_10hAnd10h_False_returned()
        {
            Time t1 = new Time(10, 0, 0);
            Time t2 = new Time(10, 0, 0);

            bool actual = (t1 > t2);

            Assert.AreEqual(false, actual);
        }

        // ================= 8. Сравнение (<) =================
        [TestMethod]
        public void OpLt_9hAnd10h_True_returned()
        {
            Time t1 = new Time(9, 0, 0);
            Time t2 = new Time(10, 0, 0);

            bool actual = (t1 < t2);

            Assert.AreEqual(true, actual);
        }

        [TestMethod]
        public void OpLt_11hAnd10h_False_returned()
        {
            Time t1 = new Time(11, 0, 0);
            Time t2 = new Time(10, 0, 0);

            bool actual = (t1 < t2);

            Assert.AreEqual(false, actual);
        }

        [TestMethod]
        public void OpLt_10mAnd20m_True_returned()
        {
            Time t1 = new Time(10, 10, 0);
            Time t2 = new Time(10, 20, 0);

            bool actual = (t1 < t2);

            Assert.AreEqual(true, actual);
        }

        [TestMethod]
        public void OpLt_30mAnd20m_False_returned()
        {
            Time t1 = new Time(10, 30, 0);
            Time t2 = new Time(10, 20, 0);

            bool actual = (t1 < t2);

            Assert.AreEqual(false, actual);
        }

        [TestMethod]
        public void OpLt_10hAnd10h_False_returned()
        {
            Time t1 = new Time(10, 0, 0);
            Time t2 = new Time(10, 0, 0);

            bool actual = (t1 < t2);

            Assert.AreEqual(false, actual);
        }
    }
}