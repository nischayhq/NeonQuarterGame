namespace NeonQuarter
{
    /// <summary>Free-entry, session-local three-round knockout. Persistent rewards belong to GarageManager.</summary>
    public sealed class TournamentRun
    {
        public int Round { get; private set; } = 1;
        public bool AwaitingNext { get; private set; }
        public bool Ended { get; private set; }
        public bool Champion { get; private set; }
        private bool settled;
        public int BonusFor(bool won)=>!settled&&!Ended&&Round==3&&won?2000:0;
        public bool Settle(bool won,bool saved)
        {
            if(settled||Ended)return false;settled=true;
            if(!saved||!won){Ended=true;return true;}
            if(Round==3){Ended=true;Champion=true;}else AwaitingNext=true;
            return true;
        }
        public bool Advance()
        {
            if(!AwaitingNext||Ended)return false;
            Round++;AwaitingNext=false;settled=false;return true;
        }
        public VehicleSpec RivalSpec()=>new VehicleSpec
        {
            PeakTorqueNm=Round==1?240:Round==2?285:330,
            MassKg=Round==1?1220:Round==2?1180:1140,
            TireGrip=1.10+Round*.07,
            NosSeconds=4.5+Round*.4
        };
    }
}
