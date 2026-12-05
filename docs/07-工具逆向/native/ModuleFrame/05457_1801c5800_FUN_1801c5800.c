
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801c5800(longlong param_1,longlong param_2)

{
  byte *pbVar1;
  byte *pbVar2;
  int iVar3;
  byte bVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  uint uVar8;
  longlong lVar9;
  longlong lVar10;
  undefined1 auStack_58 [32];
  undefined4 local_38;
  ulonglong local_30;
  
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_58;
  uVar7 = 0;
  local_38 = 0;
  if (0 < *(int *)(param_1 + 0x18)) {
    if (*(int *)(param_2 + 0x10) < 5) {
      FUN_1801a72e0(param_2,10);
    }
    else {
      **(undefined1 **)(param_2 + 8) = 10;
      *(longlong *)(param_2 + 8) = *(longlong *)(param_2 + 8) + 1;
      *(int *)(param_2 + 0x10) = *(int *)(param_2 + 0x10) + -1;
    }
    uVar8 = *(uint *)(param_1 + 0x28);
    uVar5 = (ulonglong)uVar8;
    if (*(int *)(param_2 + 0x10) < 5) {
      FUN_1801a72e0(param_2);
    }
    else {
      pbVar1 = *(byte **)(param_2 + 8);
      pbVar2 = pbVar1;
      while (bVar4 = (byte)uVar5, 0x7f < uVar8) {
        uVar5 = uVar5 >> 7;
        *pbVar2 = bVar4 | 0x80;
        pbVar2 = pbVar2 + 1;
        uVar8 = (uint)uVar5;
      }
      *pbVar2 = bVar4;
      iVar3 = ((int)pbVar2 - (int)pbVar1) + 1;
      *(longlong *)(param_2 + 8) = *(longlong *)(param_2 + 8) + (longlong)iVar3;
      *(int *)(param_2 + 0x10) = *(int *)(param_2 + 0x10) - iVar3;
    }
  }
  lVar10 = 8;
  if (0 < *(int *)(param_1 + 0x18)) {
    lVar9 = 8;
    uVar5 = uVar7;
    do {
      uVar8 = *(uint *)(lVar9 + *(longlong *)(param_1 + 0x20));
      uVar6 = (ulonglong)(int)uVar8;
      if ((int)uVar8 < 0) {
        FUN_1801a7350(param_2);
      }
      else if (*(int *)(param_2 + 0x10) < 5) {
        FUN_1801a72e0(param_2);
      }
      else {
        pbVar1 = *(byte **)(param_2 + 8);
        pbVar2 = pbVar1;
        while (bVar4 = (byte)uVar6, 0x7f < uVar8) {
          uVar6 = uVar6 >> 7 & 0x1ffffff;
          *pbVar2 = bVar4 | 0x80;
          pbVar2 = pbVar2 + 1;
          uVar8 = (uint)uVar6;
        }
        *pbVar2 = bVar4;
        iVar3 = ((int)pbVar2 - (int)pbVar1) + 1;
        *(longlong *)(param_2 + 8) = *(longlong *)(param_2 + 8) + (longlong)iVar3;
        *(int *)(param_2 + 0x10) = *(int *)(param_2 + 0x10) - iVar3;
      }
      uVar8 = (int)uVar5 + 1;
      uVar5 = (ulonglong)uVar8;
      lVar9 = lVar9 + 4;
    } while ((int)uVar8 < *(int *)(param_1 + 0x18));
  }
  if (0 < *(int *)(param_1 + 0x30)) {
    if (*(int *)(param_2 + 0x10) < 5) {
      FUN_1801a72e0(param_2,0x12);
    }
    else {
      **(undefined1 **)(param_2 + 8) = 0x12;
      *(longlong *)(param_2 + 8) = *(longlong *)(param_2 + 8) + 1;
      *(int *)(param_2 + 0x10) = *(int *)(param_2 + 0x10) + -1;
    }
    uVar8 = *(uint *)(param_1 + 0x40);
    uVar5 = (ulonglong)uVar8;
    if (*(int *)(param_2 + 0x10) < 5) {
      FUN_1801a72e0(param_2);
    }
    else {
      pbVar1 = *(byte **)(param_2 + 8);
      pbVar2 = pbVar1;
      while (bVar4 = (byte)uVar5, 0x7f < uVar8) {
        uVar5 = uVar5 >> 7;
        *pbVar2 = bVar4 | 0x80;
        pbVar2 = pbVar2 + 1;
        uVar8 = (uint)uVar5;
      }
      *pbVar2 = bVar4;
      iVar3 = ((int)pbVar2 - (int)pbVar1) + 1;
      *(longlong *)(param_2 + 8) = *(longlong *)(param_2 + 8) + (longlong)iVar3;
      *(int *)(param_2 + 0x10) = *(int *)(param_2 + 0x10) - iVar3;
    }
  }
  uVar5 = uVar7;
  if (0 < *(int *)(param_1 + 0x30)) {
    do {
      uVar8 = *(uint *)(lVar10 + *(longlong *)(param_1 + 0x38));
      uVar6 = (ulonglong)(int)uVar8;
      if ((int)uVar8 < 0) {
        FUN_1801a7350(param_2);
      }
      else if (*(int *)(param_2 + 0x10) < 5) {
        FUN_1801a72e0(param_2);
      }
      else {
        pbVar1 = *(byte **)(param_2 + 8);
        pbVar2 = pbVar1;
        while (bVar4 = (byte)uVar6, 0x7f < uVar8) {
          uVar6 = uVar6 >> 7 & 0x1ffffff;
          *pbVar2 = bVar4 | 0x80;
          pbVar2 = pbVar2 + 1;
          uVar8 = (uint)uVar6;
        }
        *pbVar2 = bVar4;
        iVar3 = ((int)pbVar2 - (int)pbVar1) + 1;
        *(longlong *)(param_2 + 8) = *(longlong *)(param_2 + 8) + (longlong)iVar3;
        *(int *)(param_2 + 0x10) = *(int *)(param_2 + 0x10) - iVar3;
      }
      uVar8 = (int)uVar5 + 1;
      uVar5 = (ulonglong)uVar8;
      lVar10 = lVar10 + 4;
    } while ((int)uVar8 < *(int *)(param_1 + 0x30));
  }
  if ((*(uint *)(param_1 + 0x10) >> 2 & 1) != 0) {
    FUN_18019f200(3,*(undefined8 *)(param_1 + 0x48),param_2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 3 & 1) != 0) {
    FUN_18019f200(4,*(undefined8 *)(param_1 + 0x50),param_2);
  }
  uVar5 = uVar7;
  if (0 < *(int *)(param_1 + 0x60)) {
    do {
      FUN_18019f090(6,*(undefined8 *)(uVar5 + 8 + *(longlong *)(param_1 + 0x68)),param_2);
      uVar8 = (int)uVar7 + 1;
      uVar7 = (ulonglong)uVar8;
      uVar5 = uVar5 + 8;
    } while ((int)uVar8 < *(int *)(param_1 + 0x60));
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    FUN_1801a20a0(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe,param_2);
  }
  return;
}

