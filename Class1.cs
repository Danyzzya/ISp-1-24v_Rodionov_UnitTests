namespace Rodionov_Converter
{
    public class Converter
    {
        private List<object> Operation;
        private List<List<object>> Operations;
        public Converter()
        {

            List<object> operation = new List<object>();
            List<List<object>> operations = new List<List<object>>();

            Operation = operation;
            Operations = operations;
        }
        public double CelToFar(double cel)
        {
            Operation.Add(cel);
            Operation.Add("CelToFar");
            cel *= 1.8;
            cel += 32;
            cel = Math.Round(cel, 2);
            Operation.Add(cel);
            Operations.Add(Operation);
            Operation.Clear();
            return cel;
        }

        public double FarToCel(double far)
        {
            Operation.Add(far);
            Operation.Add("FarToCel");
            far -= 32;
            far /= 1.8;
            far = Math.Round(far, 2);
            Operation.Add(far);
            Operations.Add(Operation);
            Operation.Clear();
            return far;
        }

        public double MtrToArs(double mtr)
        {
            Operation.Add(mtr);
            Operation.Add("MtrToArs");
            mtr *= 1.406074;
            mtr = Math.Round(mtr, 2);
            Operation.Add(mtr);
            Operations.Add(Operation);
            Operation.Clear();
            return mtr;
        }

        public double ArsToMtr(double ars)
        {
            Operation.Add(ars);
            Operation.Add("ArsToMtr");
            ars /= 1.406074;
            ars = Math.Round(ars, 2);
            Operation.Add(ars);
            Operations.Add(Operation);
            Operation.Clear();
            return ars;
        }

        public double KilToPnd(double kil)
        {
            Operation.Add(kil);
            Operation.Add("KilToPnd");
            kil *= 2.204623;
            kil = Math.Round(kil, 2);
            Operation.Add(kil);
            Operations.Add(Operation);
            Operation.Clear();
            return kil;
        }

        public double PndToKil(double pnd)
        {
            Operation.Add(pnd);
            Operation.Add("KilToPnd");
            pnd /= 2.204623;
            pnd = Math.Round(pnd, 2);
            Operation.Add(pnd);
            Operations.Add(Operation);
            Operation.Clear();
            return pnd;
        }

        public List<List<object>> GetHistory()
        {
            return Operations;
        }
        public void ClearHistory()
        {
            Operations.Clear();
        }
    }
}
