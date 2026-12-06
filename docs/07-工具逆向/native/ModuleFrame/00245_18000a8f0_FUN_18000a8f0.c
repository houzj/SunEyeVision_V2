
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

byte * FUN_18000a8f0(longlong param_1,undefined8 param_2,byte *param_3)

{
  undefined4 uVar1;
  undefined8 uVar2;
  longlong *plVar3;
  byte bVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  uint uVar8;
  longlong lVar9;
  byte *pbVar10;
  uint uVar11;
  longlong lVar12;
  undefined1 auStack_58 [32];
  undefined4 local_38;
  ulonglong local_30;
  
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_58;
  uVar7 = 0;
  local_38 = 0;
  if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
    uVar2 = *(undefined8 *)(param_1 + 0x18);
    *param_3 = 10;
    param_3 = (byte *)FUN_1801a7270(uVar2,param_3 + 1);
  }
  if ((*(uint *)(param_1 + 0x10) >> 1 & 1) != 0) {
    uVar2 = *(undefined8 *)(param_1 + 0x20);
    *param_3 = 0x12;
    param_3 = (byte *)FUN_1801a7270(uVar2,param_3 + 1);
  }
  uVar5 = uVar7;
  uVar6 = uVar7;
  if (0 < *(int *)(param_1 + 0x30)) {
    do {
      uVar2 = *(undefined8 *)(*(longlong *)(param_1 + 0x38) + 8 + uVar5);
      *param_3 = 0x1a;
      param_3 = (byte *)FUN_1801a7270(uVar2,param_3 + 1);
      uVar11 = (int)uVar6 + 1;
      uVar5 = uVar5 + 8;
      uVar6 = (ulonglong)uVar11;
    } while ((int)uVar11 < *(int *)(param_1 + 0x30));
  }
  lVar12 = 8;
  if (0 < *(int *)(param_1 + 0x40)) {
    uVar5 = uVar7;
    lVar9 = 8;
    pbVar10 = param_3;
    do {
      uVar11 = (int)uVar5 + 1;
      uVar5 = (ulonglong)uVar11;
      param_3 = pbVar10 + 5;
      uVar1 = *(undefined4 *)(lVar9 + *(longlong *)(param_1 + 0x48));
      *pbVar10 = 0x25;
      *(undefined4 *)(pbVar10 + 1) = uVar1;
      lVar9 = lVar9 + 4;
      pbVar10 = param_3;
    } while ((int)uVar11 < *(int *)(param_1 + 0x40));
  }
  uVar11 = *(uint *)(param_1 + 0x58);
  uVar5 = uVar7;
  if (uVar11 != 0) {
    do {
      plVar3 = *(longlong **)(*(longlong *)(param_1 + 0x60) + 8 + (longlong)(int)uVar5 * 8);
      *param_3 = 0x2a;
      uVar8 = *(uint *)((longlong)plVar3 + 0x14);
      while( true ) {
        pbVar10 = param_3 + 1;
        bVar4 = (byte)uVar8;
        if (uVar8 < 0x80) break;
        uVar8 = uVar8 >> 7;
        *pbVar10 = bVar4 | 0x80;
        param_3 = pbVar10;
      }
      *pbVar10 = bVar4;
      param_3 = (byte *)(**(code **)(*plVar3 + 0x78))(plVar3,0,param_3 + 2);
      uVar8 = (int)uVar5 + 1;
      uVar5 = (ulonglong)uVar8;
    } while (uVar8 < uVar11);
  }
  uVar5 = uVar7;
  if (0 < *(int *)(param_1 + 0x68)) {
    do {
      uVar11 = *(uint *)(lVar12 + *(longlong *)(param_1 + 0x70));
      uVar6 = (ulonglong)(int)uVar11;
      *param_3 = 0x30;
      if ((int)uVar11 < 0) {
        param_3 = (byte *)thunk_FUN_1801a7420();
      }
      else {
        while( true ) {
          param_3 = param_3 + 1;
          bVar4 = (byte)uVar6;
          if (uVar11 < 0x80) break;
          uVar6 = uVar6 >> 7 & 0x1ffffff;
          *param_3 = bVar4 | 0x80;
          uVar11 = (uint)uVar6;
        }
        *param_3 = bVar4;
        param_3 = param_3 + 1;
      }
      uVar11 = (int)uVar5 + 1;
      lVar12 = lVar12 + 4;
      uVar5 = (ulonglong)uVar11;
    } while ((int)uVar11 < *(int *)(param_1 + 0x68));
  }
  pbVar10 = param_3;
  uVar5 = uVar7;
  if (0 < *(int *)(param_1 + 0x78)) {
    do {
      uVar11 = (int)uVar5 + 1;
      param_3 = pbVar10 + 9;
      uVar7 = uVar7 + 8;
      uVar2 = *(undefined8 *)(uVar7 + *(longlong *)(param_1 + 0x80));
      *pbVar10 = 0x39;
      *(undefined8 *)(pbVar10 + 1) = uVar2;
      pbVar10 = param_3;
      uVar5 = (ulonglong)uVar11;
    } while ((int)uVar11 < *(int *)(param_1 + 0x78));
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    param_3 = (byte *)FUN_1801a2420(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe,param_3);
  }
  return param_3;
}

