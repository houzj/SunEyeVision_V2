
ulonglong FUN_18000fc14(undefined8 param_1,undefined8 param_2,longlong param_3)

{
  uint uVar1;
  int iVar2;
  ulonglong uVar3;
  undefined1 auStack_38 [24];
  undefined1 auStack_20 [24];
  
  uVar3 = FUN_18000f1e8(auStack_20,auStack_38,0);
  if ((int)uVar3 == 0) {
    uVar1 = FUN_18000ef10(param_1,param_2,auStack_20);
    uVar3 = (ulonglong)uVar1;
    if (uVar1 == 0) {
      iVar2 = func_0x00018000dc30(param_1,param_2);
      if (iVar2 == -1) {
        uVar1 = FUN_18000dd80(param_1,auStack_20,auStack_38,0);
      }
      else {
        uVar1 = FUN_18000dd80(param_2,auStack_20,auStack_38,0);
        param_2 = param_1;
      }
      uVar3 = (ulonglong)uVar1;
      if (uVar1 == 0) {
        uVar1 = FUN_180010134(param_2,auStack_38,param_3);
        *(undefined4 *)(param_3 + 8) = 0;
        uVar3 = (ulonglong)uVar1;
      }
    }
    FUN_18000dba0(auStack_20,auStack_38,0);
  }
  return uVar3;
}

