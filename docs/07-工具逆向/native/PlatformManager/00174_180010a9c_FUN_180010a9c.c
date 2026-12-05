
ulonglong FUN_180010a9c(undefined8 param_1,undefined8 param_2,int param_3)

{
  undefined4 uVar1;
  int iVar2;
  uint uVar3;
  ulonglong uVar4;
  undefined1 auStack_28 [32];
  
  uVar4 = FUN_18000f16c(auStack_28);
  if ((int)uVar4 == 0) {
    uVar1 = func_0x00018000dd54(param_2);
    while( true ) {
      uVar3 = FUN_18000e308(param_1,uVar1,auStack_28,param_1);
      uVar4 = (ulonglong)uVar3;
      if (uVar3 != 0) break;
      if (param_3 != 1) {
        uVar3 = FUN_180010380(auStack_28,param_3,auStack_28);
        uVar4 = (ulonglong)uVar3;
        if (uVar3 != 0) break;
      }
      uVar3 = FUN_180012064(param_1,auStack_28,param_1);
      uVar4 = (ulonglong)uVar3;
      if (uVar3 != 0) break;
      iVar2 = func_0x00018000dc30(param_1,param_2);
      if (iVar2 == -1) break;
      FUN_180012a44(param_1,param_2,param_1);
    }
    FUN_18000db54(auStack_28);
  }
  return uVar4;
}

