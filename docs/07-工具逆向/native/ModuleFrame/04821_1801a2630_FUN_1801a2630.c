
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801a2630(undefined8 *param_1,longlong param_2)

{
  byte *pbVar1;
  byte *pbVar2;
  int iVar3;
  byte bVar4;
  uint uVar5;
  ulonglong uVar6;
  int iVar7;
  uint *puVar8;
  longlong lVar9;
  undefined1 auStack_48 [32];
  undefined4 local_28;
  ulonglong local_20;
  
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_48;
  iVar7 = 0;
  local_28 = 0;
  iVar3 = FUN_180191bd0();
  if (0 < iVar3) {
    lVar9 = 0;
    do {
      puVar8 = (uint *)(*(longlong *)*param_1 + lVar9);
      if (puVar8[1] == 3) {
        if (*(int *)(param_2 + 0x10) < 5) {
          FUN_1801a72e0(param_2,0xb);
        }
        else {
          **(undefined1 **)(param_2 + 8) = 0xb;
          *(longlong *)(param_2 + 8) = *(longlong *)(param_2 + 8) + 1;
          *(int *)(param_2 + 0x10) = *(int *)(param_2 + 0x10) + -1;
        }
        if (*(int *)(param_2 + 0x10) < 5) {
          FUN_1801a72e0(param_2,0x10);
        }
        else {
          **(undefined1 **)(param_2 + 8) = 0x10;
          *(longlong *)(param_2 + 8) = *(longlong *)(param_2 + 8) + 1;
          *(int *)(param_2 + 0x10) = *(int *)(param_2 + 0x10) + -1;
        }
        uVar5 = *puVar8;
        uVar6 = (ulonglong)uVar5;
        if (*(int *)(param_2 + 0x10) < 5) {
          FUN_1801a72e0(param_2);
        }
        else {
          pbVar1 = *(byte **)(param_2 + 8);
          pbVar2 = pbVar1;
          while (bVar4 = (byte)uVar6, 0x7f < uVar5) {
            uVar6 = uVar6 >> 7;
            *pbVar2 = bVar4 | 0x80;
            pbVar2 = pbVar2 + 1;
            uVar5 = (uint)uVar6;
          }
          *pbVar2 = bVar4;
          iVar3 = ((int)pbVar2 - (int)pbVar1) + 1;
          *(longlong *)(param_2 + 8) = *(longlong *)(param_2 + 8) + (longlong)iVar3;
          *(int *)(param_2 + 0x10) = *(int *)(param_2 + 0x10) - iVar3;
        }
        if (*(int *)(param_2 + 0x10) < 5) {
          FUN_1801a72e0(param_2,0x1a);
        }
        else {
          **(undefined1 **)(param_2 + 8) = 0x1a;
          *(longlong *)(param_2 + 8) = *(longlong *)(param_2 + 8) + 1;
          *(int *)(param_2 + 0x10) = *(int *)(param_2 + 0x10) + -1;
        }
        FUN_1801a5840(puVar8,param_2);
        if (*(int *)(param_2 + 0x10) < 5) {
          FUN_1801a72e0(param_2,0xc);
        }
        else {
          **(undefined1 **)(param_2 + 8) = 0xc;
          *(longlong *)(param_2 + 8) = *(longlong *)(param_2 + 8) + 1;
          *(int *)(param_2 + 0x10) = *(int *)(param_2 + 0x10) + -1;
        }
      }
      iVar7 = iVar7 + 1;
      lVar9 = lVar9 + 0x10;
      iVar3 = FUN_180191bd0(param_1);
    } while (iVar7 < iVar3);
  }
  return;
}

