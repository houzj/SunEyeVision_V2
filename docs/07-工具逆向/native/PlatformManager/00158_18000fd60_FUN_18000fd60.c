
ulonglong FUN_18000fd60(undefined8 param_1,longlong param_2,undefined8 param_3)

{
  uint uVar1;
  ulonglong uVar2;
  undefined1 auStack_28 [8];
  int iStack_20;
  
  uVar2 = FUN_18000f16c(auStack_28);
  if ((int)uVar2 == 0) {
    uVar1 = FUN_18000dd80(param_1,param_2,0,auStack_28);
    uVar2 = (ulonglong)uVar1;
    if (uVar1 == 0) {
      if (iStack_20 == *(int *)(param_2 + 8)) {
        func_0x00018000e82c(auStack_28,param_3);
        uVar2 = 0;
      }
      else {
        uVar1 = FUN_18000d988(param_2,auStack_28,param_3);
        uVar2 = (ulonglong)uVar1;
      }
      FUN_18000db54(auStack_28);
    }
    else {
      FUN_18000db54(auStack_28);
    }
  }
  return uVar2;
}

