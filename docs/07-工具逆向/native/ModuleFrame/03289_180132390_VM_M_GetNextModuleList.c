
int VM_M_GetNextModuleList(undefined8 param_1,int *param_2)

{
  undefined8 *puVar1;
  int *piVar2;
  int iVar3;
  int iVar4;
  int iVar5;
  char cVar6;
  int iVar7;
  undefined8 uVar8;
  ulonglong uVar9;
  uint uVar10;
  int *local_res18 [2];
  undefined8 in_stack_ffffffffffffffd8;
  undefined4 uVar13;
  undefined8 uVar12;
  ulonglong uVar11;
  
                    /* 0x132390  121  VM_M_GetNextModuleList */
  uVar13 = (undefined4)((ulonglong)in_stack_ffffffffffffffd8 >> 0x20);
  cVar6 = FUN_18001dbc0(0);
  if (cVar6 != '\0') {
    uVar8 = FUN_18001db50();
    uVar12 = CONCAT44(uVar13,0x227);
    FUN_180015b40(uVar8,0,"[%s@%d] VM_M_GetNextModuleList(...)","VM_M_GetNextModuleList",uVar12);
    uVar13 = (undefined4)((ulonglong)uVar12 >> 0x20);
  }
  uVar9 = 0;
  local_res18[0] = (int *)0x0;
  if ((DAT_1802b3f20 & 1) == 0) {
    DAT_1802b3f20 = DAT_1802b3f20 | 1;
    FUN_1800af7e0();
    atexit(FUN_180203200);
  }
  iVar7 = FUN_1800afa80(&DAT_1802b3f30,0x24484,8,local_res18);
  if (iVar7 != 0) {
    cVar6 = FUN_18001dbc0(4);
    if (cVar6 != '\0') {
      uVar8 = FUN_18001db50();
      FUN_180015b40(uVar8,4,"[%s@%d] Allocate memory failed","VM_M_GetNextModuleList",
                    CONCAT44(uVar13,0x22e));
    }
    return iVar7;
  }
  iVar7 = VM_M_GetNextModuleListEx(param_1,local_res18[0]);
  if ((iVar7 == 0) && (*param_2 = *local_res18[0], 0 < *local_res18[0])) {
    param_2 = param_2 + 0x12;
    uVar11 = uVar9;
    do {
      param_2[-0x11] = *(int *)(uVar9 + 4 + (longlong)local_res18[0]);
      puVar1 = (undefined8 *)(uVar9 + 8 + (longlong)local_res18[0]);
      uVar8 = puVar1[1];
      *(undefined8 *)(param_2 + -0x10) = *puVar1;
      *(undefined8 *)(param_2 + -0xe) = uVar8;
      puVar1 = (undefined8 *)(uVar9 + 0x18 + (longlong)local_res18[0]);
      uVar8 = puVar1[1];
      *(undefined8 *)(param_2 + -0xc) = *puVar1;
      *(undefined8 *)(param_2 + -10) = uVar8;
      piVar2 = (int *)(uVar9 + 0x28 + (longlong)local_res18[0]);
      iVar3 = piVar2[1];
      iVar4 = piVar2[2];
      iVar5 = piVar2[3];
      param_2[-8] = *piVar2;
      param_2[-7] = iVar3;
      param_2[-6] = iVar4;
      param_2[-5] = iVar5;
      piVar2 = (int *)(uVar9 + 0x38 + (longlong)local_res18[0]);
      iVar3 = piVar2[1];
      iVar4 = piVar2[2];
      iVar5 = piVar2[3];
      param_2[-4] = *piVar2;
      param_2[-3] = iVar3;
      param_2[-2] = iVar4;
      param_2[-1] = iVar5;
      _snprintf_s((char *)param_2,0x40,0xffffffffffffffff,"%s",
                  (longlong)local_res18[0] + uVar9 + 0x48);
      uVar10 = (int)uVar11 + 1;
      uVar11 = (ulonglong)uVar10;
      param_2 = param_2 + 0x21;
      uVar9 = uVar9 + 0x244;
    } while ((int)uVar10 < *local_res18[0]);
  }
  if ((DAT_1802b3f20 & 1) == 0) {
    DAT_1802b3f20 = DAT_1802b3f20 | 1;
    FUN_1800af7e0();
    atexit(FUN_180203200);
  }
  FUN_1800b00a0(&DAT_1802b3f30,local_res18[0]);
  return iVar7;
}

