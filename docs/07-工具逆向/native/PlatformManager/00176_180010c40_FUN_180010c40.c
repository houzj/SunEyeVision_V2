
ulonglong FUN_180010c40(undefined8 param_1,undefined4 *param_2)

{
  undefined4 uVar1;
  uint uVar2;
  ulonglong uVar3;
  undefined1 auStack_28 [16];
  undefined4 *puStack_18;
  
  uVar3 = FUN_18000f16c(auStack_28);
  if ((int)uVar3 == 0) {
    uVar1 = func_0x00018000dd54(param_1);
    uVar2 = FUN_18000d8ec(auStack_28,uVar1);
    if ((uVar2 == 0) && (uVar2 = FUN_180012a44(auStack_28,param_1,auStack_28), uVar2 == 0)) {
      *param_2 = *puStack_18;
    }
    uVar3 = (ulonglong)uVar2;
    FUN_18000db54(auStack_28);
  }
  return uVar3;
}

