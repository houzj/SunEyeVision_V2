
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8
FUN_1800d60b0(undefined8 param_1,longlong param_2,undefined4 param_3,longlong param_4,int param_5,
             longlong param_6)

{
  int iVar1;
  int *piVar2;
  longlong lVar3;
  char cVar4;
  longlong lVar5;
  undefined8 uVar6;
  longlong lVar7;
  undefined1 auStack_b8 [32];
  longlong local_98;
  undefined8 local_88;
  char local_78 [64];
  ulonglong local_38;
  longlong lVar8;
  
  local_88 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_b8;
  piVar2 = *(int **)(param_2 + 0x28);
  if (piVar2 == (int *)0x0) {
LAB_1800d6121:
    FUN_1801a3ee0(param_2 + 0x18,*(int *)(param_2 + 0x24) + 1);
LAB_1800d612e:
    **(int **)(param_2 + 0x28) = **(int **)(param_2 + 0x28) + 1;
    lVar5 = FUN_18000f640();
    *(longlong *)(*(longlong *)(param_2 + 0x28) + 8 + (longlong)*(int *)(param_2 + 0x20) * 8) =
         lVar5;
    *(int *)(param_2 + 0x20) = *(int *)(param_2 + 0x20) + 1;
  }
  else {
    iVar1 = *(int *)(param_2 + 0x20);
    if (*piVar2 <= iVar1) {
      if ((piVar2 == (int *)0x0) || (*piVar2 == *(int *)(param_2 + 0x24))) goto LAB_1800d6121;
      goto LAB_1800d612e;
    }
    lVar5 = *(longlong *)(piVar2 + (longlong)iVar1 * 2 + 2);
    *(int *)(param_2 + 0x20) = iVar1 + 1;
  }
  if (lVar5 == 0) {
    cVar4 = FUN_18001dbc0(4);
    if (cVar4 != '\0') {
      uVar6 = FUN_18001db50();
      local_98 = CONCAT44(local_98._4_4_,0x238);
      FUN_180015b40(uVar6,4,"[%s@%d] Data error, null pointer",
                    "CModuleRstDispatcher::AddPbData2Pack");
    }
    return 0xe0000003;
  }
  *(uint *)(lVar5 + 0x10) = *(uint *)(lVar5 + 0x10) | 1;
  *(undefined4 *)(lVar5 + 0x30) = param_3;
  if (DAT_1802b22a0 != 0) {
    if (param_6 == 0) {
      cVar4 = FUN_18001dbc0(4);
      if (cVar4 != '\0') {
        uVar6 = FUN_18001db50();
        local_98 = CONCAT44(local_98._4_4_,0x24b);
        FUN_180015b40(uVar6,4,"[%s@%d] The pb pointer is null",
                      "CModuleRstDispatcher::AddPbData2Pack");
      }
      return 0xe0000001;
    }
    local_78[0] = '\0';
    local_78[1] = '\0';
    local_78[2] = '\0';
    local_78[3] = '\0';
    local_78[4] = '\0';
    local_78[5] = '\0';
    local_78[6] = '\0';
    local_78[7] = '\0';
    local_78[8] = '\0';
    local_78[9] = '\0';
    local_78[10] = '\0';
    local_78[0xb] = '\0';
    local_78[0xc] = '\0';
    local_78[0xd] = '\0';
    local_78[0xe] = '\0';
    local_78[0xf] = '\0';
    local_78[0x10] = '\0';
    local_78[0x11] = '\0';
    local_78[0x12] = '\0';
    local_78[0x13] = '\0';
    local_78[0x14] = '\0';
    local_78[0x15] = '\0';
    local_78[0x16] = '\0';
    local_78[0x17] = '\0';
    local_78[0x18] = '\0';
    local_78[0x19] = '\0';
    local_78[0x1a] = '\0';
    local_78[0x1b] = '\0';
    local_78[0x1c] = '\0';
    local_78[0x1d] = '\0';
    local_78[0x1e] = '\0';
    local_78[0x1f] = '\0';
    local_78[0x20] = '\0';
    local_78[0x21] = '\0';
    local_78[0x22] = '\0';
    local_78[0x23] = '\0';
    local_78[0x24] = '\0';
    local_78[0x25] = '\0';
    local_78[0x26] = '\0';
    local_78[0x27] = '\0';
    local_78[0x28] = '\0';
    local_78[0x29] = '\0';
    local_78[0x2a] = '\0';
    local_78[0x2b] = '\0';
    local_78[0x2c] = '\0';
    local_78[0x2d] = '\0';
    local_78[0x2e] = '\0';
    local_78[0x2f] = '\0';
    local_78[0x30] = '\0';
    local_78[0x31] = '\0';
    local_78[0x32] = '\0';
    local_78[0x33] = '\0';
    local_78[0x34] = '\0';
    local_78[0x35] = '\0';
    local_78[0x36] = '\0';
    local_78[0x37] = '\0';
    local_78[0x38] = '\0';
    local_78[0x39] = '\0';
    local_78[0x3a] = '\0';
    local_78[0x3b] = '\0';
    local_78[0x3c] = '\0';
    local_78[0x3d] = '\0';
    local_78[0x3e] = '\0';
    local_78[0x3f] = 0;
    local_98 = param_6;
    _snprintf_s(local_78,0x3f,0xffffffffffffffff,"ModuRstPointer_%p");
    lVar8 = -1;
    do {
      lVar7 = lVar8 + 1;
      lVar3 = lVar8 + 1;
      lVar8 = lVar7;
    } while (local_78[lVar3] != '\0');
    piVar2 = *(int **)(lVar5 + 0x28);
    if (piVar2 == (int *)0x0) {
LAB_1800d632a:
      FUN_1801a3ee0(lVar5 + 0x18,*(int *)(lVar5 + 0x24) + 1);
    }
    else {
      iVar1 = *(int *)(lVar5 + 0x20);
      if (iVar1 < *piVar2) {
        uVar6 = *(undefined8 *)(piVar2 + (longlong)iVar1 * 2 + 2);
        *(int *)(lVar5 + 0x20) = iVar1 + 1;
        goto LAB_1800d635a;
      }
      if ((piVar2 == (int *)0x0) || (*piVar2 == *(int *)(lVar5 + 0x24))) goto LAB_1800d632a;
    }
    **(int **)(lVar5 + 0x28) = **(int **)(lVar5 + 0x28) + 1;
    uVar6 = FUN_18000ddc0(*(undefined8 *)(lVar5 + 0x18));
    *(undefined8 *)(*(longlong *)(lVar5 + 0x28) + 8 + (longlong)*(int *)(lVar5 + 0x20) * 8) = uVar6;
    *(int *)(lVar5 + 0x20) = *(int *)(lVar5 + 0x20) + 1;
LAB_1800d635a:
    FUN_180006300(uVar6,local_78,lVar7);
    return 0;
  }
  if (param_4 == 0) {
    cVar4 = FUN_18001dbc0(4);
    if (cVar4 != '\0') {
      uVar6 = FUN_18001db50();
      local_98 = CONCAT44(local_98._4_4_,0x241);
      FUN_180015b40(uVar6,4,"[%s@%d] The pb buffer is null","CModuleRstDispatcher::AddPbData2Pack");
    }
    return 0xe0000001;
  }
  piVar2 = *(int **)(lVar5 + 0x28);
  if (piVar2 == (int *)0x0) {
LAB_1800d6212:
    FUN_1801a3ee0(lVar5 + 0x18,*(int *)(lVar5 + 0x24) + 1);
  }
  else {
    iVar1 = *(int *)(lVar5 + 0x20);
    if (iVar1 < *piVar2) {
      uVar6 = *(undefined8 *)(piVar2 + (longlong)iVar1 * 2 + 2);
      *(int *)(lVar5 + 0x20) = iVar1 + 1;
      goto LAB_1800d6242;
    }
    if ((piVar2 == (int *)0x0) || (*piVar2 == *(int *)(lVar5 + 0x24))) goto LAB_1800d6212;
  }
  **(int **)(lVar5 + 0x28) = **(int **)(lVar5 + 0x28) + 1;
  uVar6 = FUN_18000ddc0(*(undefined8 *)(lVar5 + 0x18));
  *(undefined8 *)(*(longlong *)(lVar5 + 0x28) + 8 + (longlong)*(int *)(lVar5 + 0x20) * 8) = uVar6;
  *(int *)(lVar5 + 0x20) = *(int *)(lVar5 + 0x20) + 1;
LAB_1800d6242:
  FUN_180006300(uVar6,param_4,(longlong)param_5);
  return 0;
}

