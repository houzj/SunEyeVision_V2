
int VM_M_SetNextModuleList(longlong param_1,int *param_2)

{
  int iVar1;
  int iVar2;
  char cVar3;
  int iVar4;
  undefined8 uVar5;
  int *piVar6;
  uint uVar7;
  ulonglong uVar8;
  ulonglong uVar9;
  int *local_res8;
  
                    /* 0x132660  219  VM_M_SetNextModuleList */
  cVar3 = FUN_18001dbc0(0);
  if (cVar3 != '\0') {
    uVar5 = FUN_18001db50();
    FUN_180015b40(uVar5,0,"[%s@%d] VM_M_SetNextModuleList(...)","VM_M_SetNextModuleList",0x256);
  }
  if ((param_1 != 0) && (param_2 != (int *)0x0)) {
    uVar8 = 0;
    local_res8 = (int *)0x0;
    if ((DAT_1802b3f20 & 1) == 0) {
      DAT_1802b3f20 = DAT_1802b3f20 | 1;
      FUN_1800af7e0();
      atexit(FUN_180203200);
    }
    iVar4 = FUN_1800afa80(&DAT_1802b3f30,0x24484,8,&local_res8);
    if (iVar4 == 0) {
      *local_res8 = *param_2;
      if (0 < *param_2) {
        piVar6 = param_2 + 0x12;
        uVar9 = uVar8;
        do {
          uVar7 = (int)uVar8 + 1;
          uVar8 = (ulonglong)uVar7;
          *(int *)((longlong)local_res8 + uVar9 + 4) = piVar6[-0x11];
          uVar5 = *(undefined8 *)(piVar6 + -0xe);
          *(undefined8 *)((longlong)local_res8 + uVar9 + 8) = *(undefined8 *)(piVar6 + -0x10);
          *(undefined8 *)((longlong)local_res8 + uVar9 + 0x10) = uVar5;
          uVar5 = *(undefined8 *)(piVar6 + -10);
          *(undefined8 *)((longlong)local_res8 + uVar9 + 0x18) = *(undefined8 *)(piVar6 + -0xc);
          *(undefined8 *)((longlong)local_res8 + uVar9 + 0x20) = uVar5;
          uVar5 = *(undefined8 *)(piVar6 + -6);
          *(undefined8 *)((longlong)local_res8 + uVar9 + 0x28) = *(undefined8 *)(piVar6 + -8);
          *(undefined8 *)((longlong)local_res8 + uVar9 + 0x30) = uVar5;
          uVar5 = *(undefined8 *)(piVar6 + -2);
          *(undefined8 *)((longlong)local_res8 + uVar9 + 0x38) = *(undefined8 *)(piVar6 + -4);
          *(undefined8 *)((longlong)local_res8 + uVar9 + 0x40) = uVar5;
          uVar5 = *(undefined8 *)(piVar6 + 2);
          *(undefined8 *)((longlong)local_res8 + uVar9 + 0x48) = *(undefined8 *)piVar6;
          *(undefined8 *)((longlong)local_res8 + uVar9 + 0x50) = uVar5;
          uVar5 = *(undefined8 *)(piVar6 + 6);
          *(undefined8 *)((longlong)local_res8 + uVar9 + 0x58) = *(undefined8 *)(piVar6 + 4);
          *(undefined8 *)((longlong)local_res8 + uVar9 + 0x60) = uVar5;
          iVar4 = piVar6[9];
          iVar1 = piVar6[10];
          iVar2 = piVar6[0xb];
          *(int *)((longlong)local_res8 + uVar9 + 0x68) = piVar6[8];
          *(int *)((longlong)local_res8 + uVar9 + 0x6c) = iVar4;
          *(int *)((longlong)local_res8 + uVar9 + 0x70) = iVar1;
          *(int *)((longlong)local_res8 + uVar9 + 0x74) = iVar2;
          uVar5 = *(undefined8 *)(piVar6 + 0xe);
          *(undefined8 *)((longlong)local_res8 + uVar9 + 0x78) = *(undefined8 *)(piVar6 + 0xc);
          *(undefined8 *)((longlong)local_res8 + uVar9 + 0x80) = uVar5;
          piVar6 = piVar6 + 0x21;
          uVar9 = uVar9 + 0x244;
        } while ((int)uVar7 < *param_2);
      }
      iVar4 = VM_M_SetNextModuleListEx(param_1,local_res8);
      if ((DAT_1802b3f20 & 1) == 0) {
        DAT_1802b3f20 = DAT_1802b3f20 | 1;
        FUN_1800af7e0();
        atexit(FUN_180203200);
      }
      FUN_1800b00a0(&DAT_1802b3f30,local_res8);
    }
    else {
      cVar3 = FUN_18001dbc0(4);
      if (cVar3 != '\0') {
        uVar5 = FUN_18001db50();
        FUN_180015b40(uVar5,4,"[%s@%d] Allocate memory failed","VM_M_SetNextModuleList",0x261);
      }
    }
    return iVar4;
  }
  return -0x1fffffff;
}

