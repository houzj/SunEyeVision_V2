
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180007294(undefined8 param_1,byte *param_2)

{
  byte *pbVar1;
  ulonglong uVar2;
  undefined1 auStack_88 [32];
  byte abStack_68 [80];
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  if (*param_2 != 0) {
    pbVar1 = abStack_68;
    uVar2 = (ulonglong)*param_2;
    do {
      *pbVar1 = pbVar1[(longlong)(param_2 + (1 - (longlong)abStack_68))] ^ 0x53;
      pbVar1 = pbVar1 + 1;
      uVar2 = uVar2 - 1;
    } while (uVar2 != 0);
  }
  (*pcRam0000000180853630)(param_1,abStack_68);
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_88);
  return;
}

