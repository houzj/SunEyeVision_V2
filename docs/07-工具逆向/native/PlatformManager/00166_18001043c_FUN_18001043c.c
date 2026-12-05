
ulonglong FUN_18001043c(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  uint uVar1;
  ulonglong uVar2;
  undefined1 auStack_28 [32];
  
  uVar2 = FUN_18000f16c(auStack_28);
  if ((int)uVar2 == 0) {
    uVar1 = FUN_180010134(param_1,param_2,auStack_28);
    if (uVar1 == 0) {
      uVar1 = FUN_18000fd60(auStack_28,param_3,param_4);
    }
    uVar2 = (ulonglong)uVar1;
    FUN_18000db54(auStack_28);
  }
  return uVar2;
}

