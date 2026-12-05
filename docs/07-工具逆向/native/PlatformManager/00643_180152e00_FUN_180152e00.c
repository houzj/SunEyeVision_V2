
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180152e00(undefined8 param_1,undefined4 *param_2,undefined8 *param_3)

{
  int iVar1;
  undefined1 auStack_78 [32];
  undefined8 *puStack_58;
  undefined4 uStack_50;
  undefined1 *puStack_48;
  undefined8 uStack_40;
  undefined8 uStack_38;
  undefined1 auStack_28 [8];
  undefined4 uStack_20;
  undefined4 uStack_1c;
  undefined4 uStack_18;
  undefined4 uStack_14;
  ulonglong uStack_10;
  
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  uStack_38 = 0;
  uStack_40 = 0;
  uStack_20 = *param_2;
  uStack_1c = param_2[1];
  uStack_18 = param_2[2];
  uStack_14 = param_2[3];
  puStack_48 = auStack_28;
  uStack_50 = 8;
  puStack_58 = param_3;
  iVar1 = WSAIoctl(uStack_20,0xc8000006,&uStack_20,0x10);
  if (iVar1 == -1) {
    *param_3 = 0;
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_78);
  return;
}

