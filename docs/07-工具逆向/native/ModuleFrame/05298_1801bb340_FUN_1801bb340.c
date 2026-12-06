
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

byte * FUN_1801bb340(longlong param_1,undefined8 param_2,byte *param_3)

{
  undefined8 uVar1;
  byte *pbVar2;
  byte bVar3;
  ulonglong uVar4;
  uint uVar5;
  int iVar6;
  longlong lVar7;
  undefined1 auStack_48 [32];
  undefined4 local_28;
  ulonglong local_20;
  
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_48;
  iVar6 = 0;
  local_28 = 0;
  if (0 < *(int *)(param_1 + 0x18)) {
    *param_3 = 10;
    uVar5 = *(uint *)(param_1 + 0x28);
    while( true ) {
      pbVar2 = param_3 + 1;
      bVar3 = (byte)uVar5;
      if (uVar5 < 0x80) break;
      uVar5 = uVar5 >> 7;
      *pbVar2 = bVar3 | 0x80;
      param_3 = pbVar2;
    }
    *pbVar2 = bVar3;
    param_3 = param_3 + 2;
    if (0 < *(int *)(param_1 + 0x18)) {
      lVar7 = 8;
      do {
        uVar5 = *(uint *)(lVar7 + *(longlong *)(param_1 + 0x20));
        uVar4 = (ulonglong)(int)uVar5;
        if ((int)uVar5 < 0) {
          param_3 = (byte *)thunk_FUN_1801a7420(uVar4,param_3);
        }
        else {
          while (bVar3 = (byte)uVar4, 0x7f < uVar5) {
            uVar4 = uVar4 >> 7 & 0x1ffffff;
            *param_3 = bVar3 | 0x80;
            param_3 = param_3 + 1;
            uVar5 = (uint)uVar4;
          }
          *param_3 = bVar3;
          param_3 = param_3 + 1;
        }
        iVar6 = iVar6 + 1;
        lVar7 = lVar7 + 4;
      } while (iVar6 < *(int *)(param_1 + 0x18));
    }
  }
  if ((*(uint *)(param_1 + 0x10) >> 1 & 1) != 0) {
    uVar1 = *(undefined8 *)(param_1 + 0x30);
    *param_3 = 0x12;
    param_3 = (byte *)FUN_1801a7270(uVar1,param_3 + 1);
  }
  if ((*(uint *)(param_1 + 0x10) >> 2 & 1) != 0) {
    uVar5 = *(uint *)(param_1 + 0x38);
    uVar4 = (ulonglong)(int)uVar5;
    *param_3 = 0x18;
    param_3 = param_3 + 1;
    if ((int)uVar5 < 0) {
      param_3 = (byte *)thunk_FUN_1801a7420(uVar4,param_3);
    }
    else {
      while (bVar3 = (byte)uVar4, 0x7f < uVar5) {
        uVar4 = uVar4 >> 7 & 0x1ffffff;
        *param_3 = bVar3 | 0x80;
        param_3 = param_3 + 1;
        uVar5 = (uint)uVar4;
      }
      *param_3 = bVar3;
      param_3 = param_3 + 1;
    }
  }
  if ((*(uint *)(param_1 + 0x10) >> 3 & 1) != 0) {
    uVar5 = *(uint *)(param_1 + 0x3c);
    uVar4 = (ulonglong)(int)uVar5;
    *param_3 = 0x20;
    param_3 = param_3 + 1;
    if ((int)uVar5 < 0) {
      param_3 = (byte *)thunk_FUN_1801a7420(uVar4,param_3);
    }
    else {
      while (bVar3 = (byte)uVar4, 0x7f < uVar5) {
        uVar4 = uVar4 >> 7 & 0x1ffffff;
        *param_3 = bVar3 | 0x80;
        param_3 = param_3 + 1;
        uVar5 = (uint)uVar4;
      }
      *param_3 = bVar3;
      param_3 = param_3 + 1;
    }
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    param_3 = (byte *)FUN_1801a2420(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe,param_3);
  }
  return param_3;
}

