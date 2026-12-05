
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

byte * FUN_1801bbb10(longlong param_1,undefined8 param_2,byte *param_3)

{
  undefined8 uVar1;
  byte *pbVar2;
  byte bVar3;
  uint uVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  longlong lVar7;
  ulonglong uVar8;
  longlong lVar9;
  undefined1 auStack_58 [32];
  undefined4 local_38;
  ulonglong local_30;
  
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_58;
  uVar8 = 0;
  local_38 = 0;
  if (0 < *(int *)(param_1 + 0x18)) {
    *param_3 = 10;
    uVar4 = *(uint *)(param_1 + 0x28);
    while( true ) {
      param_3 = param_3 + 1;
      bVar3 = (byte)uVar4;
      if (uVar4 < 0x80) break;
      uVar4 = uVar4 >> 7;
      *param_3 = bVar3 | 0x80;
    }
    *param_3 = bVar3;
    param_3 = param_3 + 1;
  }
  lVar9 = 8;
  if (0 < *(int *)(param_1 + 0x18)) {
    lVar7 = 8;
    uVar6 = uVar8;
    do {
      uVar4 = *(uint *)(lVar7 + *(longlong *)(param_1 + 0x20));
      uVar5 = (ulonglong)(int)uVar4;
      if ((int)uVar4 < 0) {
        param_3 = (byte *)thunk_FUN_1801a7420(uVar5,param_3);
      }
      else {
        while (bVar3 = (byte)uVar5, 0x7f < uVar4) {
          uVar5 = uVar5 >> 7 & 0x1ffffff;
          *param_3 = bVar3 | 0x80;
          param_3 = param_3 + 1;
          uVar4 = (uint)uVar5;
        }
        *param_3 = bVar3;
        param_3 = param_3 + 1;
      }
      uVar4 = (int)uVar6 + 1;
      uVar6 = (ulonglong)uVar4;
      lVar7 = lVar7 + 4;
    } while ((int)uVar4 < *(int *)(param_1 + 0x18));
  }
  if (0 < *(int *)(param_1 + 0x30)) {
    *param_3 = 0x12;
    uVar4 = *(uint *)(param_1 + 0x40);
    while( true ) {
      pbVar2 = param_3 + 1;
      bVar3 = (byte)uVar4;
      if (uVar4 < 0x80) break;
      uVar4 = uVar4 >> 7;
      *pbVar2 = bVar3 | 0x80;
      param_3 = pbVar2;
    }
    *pbVar2 = bVar3;
    param_3 = param_3 + 2;
  }
  uVar6 = uVar8;
  if (0 < *(int *)(param_1 + 0x30)) {
    do {
      uVar4 = *(uint *)(lVar9 + *(longlong *)(param_1 + 0x38));
      uVar5 = (ulonglong)(int)uVar4;
      if ((int)uVar4 < 0) {
        param_3 = (byte *)thunk_FUN_1801a7420(uVar5,param_3);
      }
      else {
        while (bVar3 = (byte)uVar5, 0x7f < uVar4) {
          uVar5 = uVar5 >> 7 & 0x1ffffff;
          *param_3 = bVar3 | 0x80;
          param_3 = param_3 + 1;
          uVar4 = (uint)uVar5;
        }
        *param_3 = bVar3;
        param_3 = param_3 + 1;
      }
      uVar4 = (int)uVar6 + 1;
      uVar6 = (ulonglong)uVar4;
      lVar9 = lVar9 + 4;
    } while ((int)uVar4 < *(int *)(param_1 + 0x30));
  }
  if ((*(uint *)(param_1 + 0x10) >> 2 & 1) != 0) {
    uVar1 = *(undefined8 *)(param_1 + 0x48);
    *param_3 = 0x1a;
    param_3 = (byte *)FUN_1801a7270(uVar1,param_3 + 1);
  }
  if ((*(uint *)(param_1 + 0x10) >> 3 & 1) != 0) {
    uVar1 = *(undefined8 *)(param_1 + 0x50);
    *param_3 = 0x22;
    param_3 = (byte *)FUN_1801a7270(uVar1,param_3 + 1);
  }
  uVar6 = uVar8;
  if (0 < *(int *)(param_1 + 0x60)) {
    do {
      uVar1 = *(undefined8 *)(uVar8 + 8 + *(longlong *)(param_1 + 0x68));
      *param_3 = 0x32;
      param_3 = (byte *)FUN_1801a7270(uVar1,param_3 + 1);
      uVar4 = (int)uVar6 + 1;
      uVar8 = uVar8 + 8;
      uVar6 = (ulonglong)uVar4;
    } while ((int)uVar4 < *(int *)(param_1 + 0x60));
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    param_3 = (byte *)FUN_1801a2420(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe,param_3);
  }
  return param_3;
}

