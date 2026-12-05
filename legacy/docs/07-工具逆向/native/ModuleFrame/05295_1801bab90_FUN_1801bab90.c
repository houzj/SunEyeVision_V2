
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

byte * FUN_1801bab90(longlong param_1,undefined8 param_2,byte *param_3)

{
  undefined8 uVar1;
  longlong *plVar2;
  byte bVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  uint uVar6;
  byte *pbVar7;
  uint uVar8;
  ulonglong uVar9;
  longlong lVar10;
  longlong lVar11;
  undefined1 auStack_58 [32];
  undefined4 local_38;
  ulonglong local_30;
  
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_58;
  uVar9 = 0;
  local_38 = 0;
  if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
    uVar1 = *(undefined8 *)(param_1 + 0x18);
    *param_3 = 10;
    param_3 = (byte *)FUN_1801a7270(uVar1,param_3 + 1);
  }
  if ((*(uint *)(param_1 + 0x10) >> 1 & 1) != 0) {
    uVar1 = *(undefined8 *)(param_1 + 0x20);
    *param_3 = 0x12;
    param_3 = (byte *)FUN_1801a7270(uVar1,param_3 + 1);
  }
  uVar5 = uVar9;
  uVar4 = uVar9;
  if (0 < *(int *)(param_1 + 0x30)) {
    do {
      uVar1 = *(undefined8 *)(*(longlong *)(param_1 + 0x38) + 8 + uVar5);
      *param_3 = 0x1a;
      param_3 = (byte *)FUN_1801a7270(uVar1,param_3 + 1);
      uVar8 = (int)uVar4 + 1;
      uVar5 = uVar5 + 8;
      uVar4 = (ulonglong)uVar8;
    } while ((int)uVar8 < *(int *)(param_1 + 0x30));
  }
  uVar8 = *(uint *)(param_1 + 0x68);
  uVar5 = uVar9;
  if (uVar8 != 0) {
    do {
      plVar2 = *(longlong **)(*(longlong *)(param_1 + 0x70) + 8 + (longlong)(int)uVar5 * 8);
      *param_3 = 0x22;
      uVar6 = *(uint *)((longlong)plVar2 + 0x14);
      while( true ) {
        pbVar7 = param_3 + 1;
        bVar3 = (byte)uVar6;
        if (uVar6 < 0x80) break;
        uVar6 = uVar6 >> 7;
        *pbVar7 = bVar3 | 0x80;
        param_3 = pbVar7;
      }
      *pbVar7 = bVar3;
      param_3 = (byte *)(**(code **)(*plVar2 + 0x78))(plVar2,0,param_3 + 2);
      uVar6 = (int)uVar5 + 1;
      uVar5 = (ulonglong)uVar6;
    } while (uVar6 < uVar8);
  }
  uVar8 = *(uint *)(param_1 + 0x80);
  uVar5 = uVar9;
  if (uVar8 != 0) {
    do {
      plVar2 = *(longlong **)(*(longlong *)(param_1 + 0x88) + 8 + (longlong)(int)uVar5 * 8);
      *param_3 = 0x2a;
      uVar6 = *(uint *)((longlong)plVar2 + 0x14);
      while( true ) {
        pbVar7 = param_3 + 1;
        bVar3 = (byte)uVar6;
        if (uVar6 < 0x80) break;
        uVar6 = uVar6 >> 7;
        *pbVar7 = bVar3 | 0x80;
        param_3 = pbVar7;
      }
      *pbVar7 = bVar3;
      param_3 = (byte *)(**(code **)(*plVar2 + 0x78))(plVar2,0,param_3 + 2);
      uVar6 = (int)uVar5 + 1;
      uVar5 = (ulonglong)uVar6;
    } while (uVar6 < uVar8);
  }
  uVar8 = *(uint *)(param_1 + 0x98);
  uVar5 = uVar9;
  if (uVar8 != 0) {
    do {
      plVar2 = *(longlong **)(*(longlong *)(param_1 + 0xa0) + 8 + (longlong)(int)uVar5 * 8);
      *param_3 = 0x32;
      uVar6 = *(uint *)((longlong)plVar2 + 0x14);
      while( true ) {
        pbVar7 = param_3 + 1;
        bVar3 = (byte)uVar6;
        if (uVar6 < 0x80) break;
        uVar6 = uVar6 >> 7;
        *pbVar7 = bVar3 | 0x80;
        param_3 = pbVar7;
      }
      *pbVar7 = bVar3;
      param_3 = (byte *)(**(code **)(*plVar2 + 0x78))(plVar2,0,param_3 + 2);
      uVar6 = (int)uVar5 + 1;
      uVar5 = (ulonglong)uVar6;
    } while (uVar6 < uVar8);
  }
  uVar8 = *(uint *)(param_1 + 0xb0);
  uVar5 = uVar9;
  if (uVar8 != 0) {
    do {
      plVar2 = *(longlong **)(*(longlong *)(param_1 + 0xb8) + 8 + (longlong)(int)uVar5 * 8);
      *param_3 = 0x3a;
      uVar6 = *(uint *)((longlong)plVar2 + 0x14);
      while( true ) {
        pbVar7 = param_3 + 1;
        bVar3 = (byte)uVar6;
        if (uVar6 < 0x80) break;
        uVar6 = uVar6 >> 7;
        *pbVar7 = bVar3 | 0x80;
        param_3 = pbVar7;
      }
      *pbVar7 = bVar3;
      param_3 = (byte *)(**(code **)(*plVar2 + 0x78))(plVar2,0,param_3 + 2);
      uVar6 = (int)uVar5 + 1;
      uVar5 = (ulonglong)uVar6;
    } while (uVar6 < uVar8);
  }
  if ((*(uint *)(param_1 + 0x10) >> 9 & 1) != 0) {
    plVar2 = *(longlong **)(param_1 + 0xc0);
    *param_3 = 0x42;
    uVar8 = *(uint *)((longlong)plVar2 + 0x2c);
    while( true ) {
      param_3 = param_3 + 1;
      bVar3 = (byte)uVar8;
      if (uVar8 < 0x80) break;
      uVar8 = uVar8 >> 7;
      *param_3 = bVar3 | 0x80;
    }
    *param_3 = bVar3;
    param_3 = (byte *)(**(code **)(*plVar2 + 0x78))(plVar2,0,param_3 + 1);
  }
  if ((*(uint *)(param_1 + 0x10) >> 10 & 1) != 0) {
    plVar2 = *(longlong **)(param_1 + 200);
    *param_3 = 0x4a;
    uVar8 = *(uint *)((longlong)plVar2 + 0x14);
    while( true ) {
      param_3 = param_3 + 1;
      bVar3 = (byte)uVar8;
      if (uVar8 < 0x80) break;
      uVar8 = uVar8 >> 7;
      *param_3 = bVar3 | 0x80;
    }
    *param_3 = bVar3;
    param_3 = (byte *)(**(code **)(*plVar2 + 0x78))(plVar2,0,param_3 + 1);
  }
  lVar11 = 8;
  if (0 < *(int *)(param_1 + 0x40)) {
    lVar10 = 8;
    uVar5 = uVar9;
    do {
      pbVar7 = param_3 + 1;
      uVar8 = *(uint *)(lVar10 + *(longlong *)(param_1 + 0x48));
      uVar4 = (ulonglong)(int)uVar8;
      *param_3 = 0x50;
      if ((int)uVar8 < 0) {
        param_3 = (byte *)thunk_FUN_1801a7420(uVar4,pbVar7);
      }
      else {
        while (bVar3 = (byte)uVar4, 0x7f < uVar8) {
          uVar4 = uVar4 >> 7 & 0x1ffffff;
          *pbVar7 = bVar3 | 0x80;
          pbVar7 = pbVar7 + 1;
          uVar8 = (uint)uVar4;
        }
        *pbVar7 = bVar3;
        param_3 = pbVar7 + 1;
      }
      uVar8 = (int)uVar5 + 1;
      uVar5 = (ulonglong)uVar8;
      lVar10 = lVar10 + 4;
    } while ((int)uVar8 < *(int *)(param_1 + 0x40));
  }
  if (0 < *(int *)(param_1 + 0x50)) {
    do {
      pbVar7 = param_3 + 1;
      uVar8 = *(uint *)(lVar11 + *(longlong *)(param_1 + 0x58));
      uVar5 = (ulonglong)(int)uVar8;
      *param_3 = 0x58;
      if ((int)uVar8 < 0) {
        param_3 = (byte *)thunk_FUN_1801a7420(uVar5,pbVar7);
      }
      else {
        while (bVar3 = (byte)uVar5, 0x7f < uVar8) {
          uVar5 = uVar5 >> 7 & 0x1ffffff;
          *pbVar7 = bVar3 | 0x80;
          pbVar7 = pbVar7 + 1;
          uVar8 = (uint)uVar5;
        }
        *pbVar7 = bVar3;
        param_3 = pbVar7 + 1;
      }
      uVar8 = (int)uVar9 + 1;
      uVar9 = (ulonglong)uVar8;
      lVar11 = lVar11 + 4;
    } while ((int)uVar8 < *(int *)(param_1 + 0x50));
  }
  if ((*(uint *)(param_1 + 0x10) >> 0xb & 1) != 0) {
    uVar1 = *(undefined8 *)(param_1 + 0xd0);
    *param_3 = 0x62;
    param_3 = (byte *)FUN_1801a7270(uVar1,param_3 + 1);
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    param_3 = (byte *)FUN_1801a2420(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe,param_3);
  }
  return param_3;
}

