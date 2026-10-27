namespace NeonQuarter
{
    public sealed class RacePerformance
    {
        public int Upshifts { get; private set; }
        public int PerfectUpshifts { get; private set; }
        public int RejectedShifts { get; private set; }
        public void Reset() { Upshifts=PerfectUpshifts=RejectedShifts=0; }
        public void RecordShift(int direction, bool accepted, bool perfect)
        {
            if(direction!=1 && direction!=-1)return;
            if(!accepted) { RejectedShifts++;return; }
            if(direction==1) { Upshifts++;if(perfect)PerfectUpshifts++; }
        }
        public string Tip(bool falseStart, bool finished, bool perfectLaunch, double reaction)
        {
            if(falseStart)return "WAIT FOR GREEN BEFORE RELEASING THE CLUTCH";
            if(!finished)return "FINISH THE RUN: RELEASE CLUTCH, APPLY GAS, SHIFT UP";
            if(RejectedShifts>0)return "CHECK CLUTCH, SHIFT COOLDOWN AND GEAR LIMITS";
            if(!perfectLaunch)return "LAUNCH AT 3600-4600 RPM";
            if(reaction>=.4)return "RELEASE CLUTCH SOONER AFTER GREEN";
            if(Upshifts>PerfectUpshifts)return "UPSHIFT AT 84-96% OF REDLINE";
            return "TRY YOUR NEXT TUNE AND COMPARE YOUR TIME";
        }
    }
}
