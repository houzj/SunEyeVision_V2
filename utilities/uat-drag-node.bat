@echo off
REM SunEyeVision UAT - drag a tool from toolbox to canvas in ONE agent-desktop batch
REM (popup menu closes on focus loss, so expand+drag must be in same process)
REM Usage: uat-drag-node.bat <groupX> <groupY> <toolX> <toolY> <canvasX> <canvasY>
REM Verified coords 2026-12-12 (1920x1080, main window at 277,136):
REM   Measurement group: 305,359
REM   Tool items: line-circle 210,245 | circle-circle 247,245 | point-point 283,245
REM               point-line 210,285 | line-line 247,285 | point-circle 283,285
REM               angle 210,325 | line-angle 247,325 | reference 283,325
REM   Canvas center: 450,400
"E:\SunEyeVision_V2\.tools\agent-desktop\node_modules\agent-desktop\bin\agent-desktop-win32-x64.exe" batch "[{""command"":""mouse-click"",""args"":{""xy"":""%1,%2""}},{""command"":""wait"",""args"":{""ms"":400}},{""command"":""drag"",""args"":{""from_xy"":""%3,%4"",""to_xy"":""%5,%6"",""duration"":700,""drop_delay"":1000}}]" --headed --timeout-ms 30000
