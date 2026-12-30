from pathlib import Path


def install(edit):
    token = "    object Read(string field)"
    edit("RecoveryCases", token, '''    bool history=phase?.StartsWith("storage/History/")==true;
        int points004D=0;
    ''' + token)
    token = 'if (indexed && field == EngineerContext.T + "CarIdxOnPitRoad")'
    edit("RecoveryCases", token, '''if(history)
            {
                if(field==EngineerContext.T+"CarIdxLapCompleted") return new[]{(int)distance};
                if(field==EngineerContext.T+"CarIdxLapDistPct") return new[]{distance%1};
                if(field==EngineerContext.T+"CarIdxLastLapTime") return new[]{110d};
                if(field==EngineerContext.T+"CarIdxTrackSurface") return new[]{3};
                if(field==EngineerContext.T+"PlayerCarTeamIncidentCount") return points004D;
            }
            ''' + token)
    edit("RecoveryCases", "EngineerFrame Tick(int time,", "EngineerFrame Tick(double time,")
    token = '    if (operation == "Scale")'
    edit("RecoveryCases", token, Path(__file__).with_name("History.cs.txt").read_text()+"\n"+token)
