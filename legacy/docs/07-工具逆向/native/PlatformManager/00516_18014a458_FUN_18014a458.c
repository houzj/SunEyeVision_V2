
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18014a458(longlong param_1,undefined8 *param_2)

{
  int *piVar1;
  uint uVar2;
  longlong lVar3;
  int iVar4;
  undefined4 uVar5;
  undefined1 auStack_88 [32];
  undefined4 uStack_68;
  undefined1 auStack_58 [16];
  undefined1 auStack_48 [24];
  int iStack_30;
  int iStack_2c;
  ulonglong uStack_20;
  
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  if ((((*(uint *)(param_2 + 7) & 0x1000) == 0) || (lVar3 = param_2[0x1a], lVar3 == 0)) ||
     (*(int *)(param_2 + 0x19) != 0)) {
    if (((*(byte *)(param_2 + 7) & 1) != 0) && (*(int *)(param_2 + 0xc) == 0)) {
      if ((*(uint *)(param_2 + 7) & 0x1000) != 0) {
        if (param_2[0x34] != 0) {
          func_0x00018074608e();
          param_2[0x34] = 0;
        }
        if ((*(uint *)(param_2 + 7) & 0x100000) != 0) {
          if (param_2[0x18] != -1) {
            UnregisterWait();
            param_2[0x18] = 0xffffffffffffffff;
          }
          if (param_2[0x17] != 0) {
            CloseHandle();
            param_2[0x17] = 0;
          }
        }
      }
      if ((*(uint *)(param_2 + 7) & 0x2000000) != 0) {
        func_0x00018074608e(param_2[0x1f]);
        param_2[0x1f] = 0;
      }
      *(undefined8 *)param_2[5] = param_2[4];
      *(undefined8 *)(param_2[4] + 8) = param_2[5];
      *(int *)(param_2[2] + 0x10) = *(int *)(param_2[2] + 0x10) + -1;
      *(uint *)(param_2 + 7) = *(uint *)(param_2 + 7) | 2;
      if ((code *)*param_2 != (code *)0x0) {
        (*(code *)*param_2)(param_2);
      }
    }
    goto code_r0x00018014a70b;
  }
  param_2[0x1a] = 0;
  if ((*(byte *)(param_2 + 7) & 1) == 0) {
    uStack_68 = 0x18;
    iVar4 = FUN_180152d80(param_2[0x1c],auStack_58,auStack_48,0x28);
    if (iVar4 == 0) {
      if (iStack_30 == iStack_2c) {
        *(undefined8 *)(lVar3 + 0x48) = 0;
        if (*(longlong *)(param_1 + 0x50) == 0) {
          *(longlong *)(lVar3 + 0x48) = lVar3;
        }
        else {
          *(undefined8 *)(lVar3 + 0x48) = *(undefined8 *)(*(longlong *)(param_1 + 0x50) + 0x48);
          *(longlong *)(*(longlong *)(param_1 + 0x50) + 0x48) = lVar3;
        }
        *(longlong *)(param_1 + 0x50) = lVar3;
        goto code_r0x00018014a70b;
      }
      iVar4 = QueueUserWorkItem(FUN_18014a3fc,lVar3,0x10);
      if (iVar4 != 0) goto code_r0x00018014a70b;
      piVar1 = (int *)((longlong)param_2 + 100);
      *piVar1 = *piVar1 + -1;
      if (((*piVar1 == 0) && (uVar2 = *(uint *)(param_2 + 7), (uVar2 & 1) == 0)) &&
         (((uVar2 & 0x40) != 0 && (*(uint *)(param_2 + 7) = uVar2 & 0xffffffbf, (uVar2 & 0x20) != 0)
          ))) {
        *(int *)(param_2[2] + 0x10) = *(int *)(param_2[2] + 0x10) + -1;
      }
      **(undefined8 **)(lVar3 + 0x18) = *(undefined8 *)(lVar3 + 0x10);
      *(undefined8 *)(*(longlong *)(lVar3 + 0x10) + 8) = *(undefined8 *)(lVar3 + 0x18);
      *(uint *)(param_2 + 7) = *(uint *)(param_2 + 7) | 0x10000;
      if (*(longlong *)(lVar3 + 0x58) != 0) {
        uVar5 = GetLastError();
        goto code_r0x00018014a59e;
      }
    }
    else {
      piVar1 = (int *)((longlong)param_2 + 100);
      *piVar1 = *piVar1 + -1;
      if ((((*piVar1 == 0) && (uVar2 = *(uint *)(param_2 + 7), (uVar2 & 1) == 0)) &&
          ((uVar2 & 0x40) != 0)) &&
         (*(uint *)(param_2 + 7) = uVar2 & 0xffffffbf, (uVar2 & 0x20) != 0)) {
        *(int *)(param_2[2] + 0x10) = *(int *)(param_2[2] + 0x10) + -1;
      }
      **(undefined8 **)(lVar3 + 0x18) = *(undefined8 *)(lVar3 + 0x10);
      *(undefined8 *)(*(longlong *)(lVar3 + 0x10) + 8) = *(undefined8 *)(lVar3 + 0x18);
      *(uint *)(param_2 + 7) = *(uint *)(param_2 + 7) | 0x10000;
      if (*(longlong *)(lVar3 + 0x58) != 0) {
        uVar5 = func_0x000180152d20(iVar4);
code_r0x00018014a59e:
        FUN_180148494(param_1,uVar5);
        goto code_r0x00018014a4e1;
      }
    }
  }
  else {
    *(int *)((longlong)param_2 + 100) = *(int *)((longlong)param_2 + 100) + -1;
    **(undefined8 **)(lVar3 + 0x18) = *(undefined8 *)(lVar3 + 0x10);
    *(undefined8 *)(*(longlong *)(lVar3 + 0x10) + 8) = *(undefined8 *)(lVar3 + 0x18);
    if (*(longlong *)(lVar3 + 0x58) != 0) {
      FUN_180148670(param_1,0x3b);
code_r0x00018014a4e1:
      (**(code **)(lVar3 + 0x58))(lVar3,0xffffffff);
    }
  }
  uVar2 = *(uint *)(param_2 + 7);
  *(int *)(param_2 + 0xc) = *(int *)(param_2 + 0xc) + -1;
  if ((((uVar2 & 1) != 0) && (*(int *)(param_2 + 0xc) == 0)) && ((uVar2 & 4) == 0)) {
    *(uint *)(param_2 + 7) = uVar2 | 4;
    param_2[6] = *(undefined8 *)(param_1 + 0x58);
    *(undefined8 **)(param_1 + 0x58) = param_2;
  }
code_r0x00018014a70b:
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_88);
  return;
}

