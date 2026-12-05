
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180644980(undefined8 param_1,undefined8 param_2)

{
  undefined4 uVar1;
  undefined8 uVar2;
  undefined8 ***pppuVar3;
  undefined1 auStack_88 [32];
  undefined4 uStack_68;
  undefined8 uStack_60;
  undefined8 **appuStack_58 [3];
  ulonglong uStack_40;
  undefined8 auStack_38 [3];
  ulonglong uStack_20;
  ulonglong uStack_18;
  
  uStack_60 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  uStack_68 = 0;
  FUN_180644780(param_1,appuStack_58);
  FUN_180582390(appuStack_58,&UNK_1807c92bc,1);
  uVar1 = GetCurrentProcessId();
  uVar2 = FUN_18063c490(auStack_38,uVar1);
  FUN_180582ad0(appuStack_58,uVar2,0,0xffffffffffffffff);
  if (7 < uStack_20) {
    __3_YAXPEAX_Z(auStack_38[0]);
  }
  pppuVar3 = appuStack_58;
  if (7 < uStack_40) {
    pppuVar3 = (undefined8 ***)appuStack_58[0];
  }
  FUN_1806ab720(param_2,pppuVar3);
  if (7 < uStack_40) {
    __3_YAXPEAX_Z(appuStack_58[0]);
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_88);
  return;
}

