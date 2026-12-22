$stateFile = Join-Path $env:TEMP 'displaytoggle.state'
$t = 'using System;using System.Runtime.InteropServices;public class N{[DllImport("user32.dll",SetLastError=true,CharSet=CharSet.Unicode)]public static extern IntPtr FindWindow(string c,string t);[DllImport("user32.dll",SetLastError=true)]public static extern IntPtr SendMessageTimeout(IntPtr h,uint m,UIntPtr w,IntPtr l,uint f,uint t,out IntPtr r);[DllImport("user32.dll")]public static extern void mouse_event(uint f,uint x,uint y,uint d,UIntPtr e);}'
Add-Type -TypeDefinition $t
$h = [N]::FindWindow('Progman', 'Program Manager')
if ($h -eq 0) { throw 'Progman not found - wrong session/desktop' }

# Read last known display state. Default assumes currently on, so first press turns off.
$currentlyOn = $true
if (Test-Path $stateFile) {
    $currentlyOn = (Get-Content $stateFile -Raw).Trim() -eq 'on'
}

$r = [IntPtr]::Zero
if ($currentlyOn) {
    $ret = [N]::SendMessageTimeout($h, [uint32]0x0112, [UIntPtr]0xF170, [IntPtr]2, [uint32]2, [uint32]2000, [ref]$r)
    if ($ret -eq 0) { throw "Send failed, Win32 $([Runtime.InteropServices.Marshal]::GetLastWin32Error())" }
    Set-Content -Path $stateFile -Value 'off'
} else {
    $ret = [N]::SendMessageTimeout($h, [uint32]0x0112, [UIntPtr]0xF170, [IntPtr](-1), [uint32]2, [uint32]2000, [ref]$r)
    if ($ret -eq 0) { throw "Send failed, Win32 $([Runtime.InteropServices.Marshal]::GetLastWin32Error())" }
    # Real input so the idle timer resets and the display stays on (net-zero 1px move)
    [N]::mouse_event(1, 1, 0, 0, [UIntPtr]::Zero)
    [N]::mouse_event(1, [uint32]::MaxValue, 0, 0, [UIntPtr]::Zero)
    Set-Content -Path $stateFile -Value 'on'
}
