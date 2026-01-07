/*
<RunNEL>
Copyright (C) <2025>  <RunNEL>

This program is free software: you can redistribute it and/or modify
it under the terms of the GNU General Public License as published by
the Free Software Foundation, either version 3 of the License, or
(at your option) any later version.
*/

using RunNEL.Manager;

namespace RunNEL.Utils;

public class Debug
{
    public static bool Get()
    {
        try
        {
            var s = SettingManager.Instance.Get();
            return s?.Debug ?? false;
        }
        catch{}
        return false;
    }
}
