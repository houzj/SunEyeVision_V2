
undefined8 FUN_180661c20(longlong param_1,longlong *param_2)

{
  longlong lVar1;
  
  lVar1 = param_1 + 0x228;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  if (param_2 != (longlong *)(param_1 + 0x218)) {
    FUN_1806601d0(param_2,*(undefined8 *)(*param_2 + 8));
    *(longlong *)(*param_2 + 8) = *param_2;
    *(longlong *)*param_2 = *param_2;
    *(longlong *)(*param_2 + 0x10) = *param_2;
    param_2[1] = 0;
    FUN_1806620f0(param_2,(longlong *)(param_1 + 0x218),0);
  }
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  return 0;
}

