
undefined8 FUN_1800ed0c0(longlong param_1,int param_2,undefined4 *param_3)

{
  longlong lVar1;
  longlong *plVar2;
  char cVar3;
  int *piVar4;
  int iVar5;
  int iVar6;
  undefined8 *puVar7;
  int iVar8;
  undefined8 uVar9;
  longlong lVar10;
  int *piVar11;
  undefined8 *puVar12;
  int *piVar13;
  int *piVar14;
  int *piVar15;
  int local_res10 [2];
  int *local_res18;
  longlong local_res20;
  
  if (param_3 == (undefined4 *)0x0) {
    uVar9 = 0xe0000001;
  }
  else {
    lVar1 = param_1 + 8;
    local_res10[0] = param_2;
    local_res20 = lVar1;
    iVar8 = _Mtx_lock(lVar1);
    if (iVar8 != 0) {
      std::_Throw_C_error(iVar8);
    }
    *param_3 = *(undefined4 *)(param_1 + 0x10);
    if (*(int *)(param_1 + 0x10) == 2) {
      plVar2 = (longlong *)(param_1 + 0x18);
      piVar4 = (int *)*plVar2;
      cVar3 = *(char *)((longlong)*(int **)(piVar4 + 2) + 0x19);
      local_res18 = piVar4;
      piVar15 = *(int **)(piVar4 + 2);
      while (cVar3 == '\0') {
        if (piVar15[7] < local_res10[0]) {
          piVar13 = *(int **)(piVar15 + 4);
          piVar15 = local_res18;
        }
        else {
          piVar13 = *(int **)piVar15;
        }
        local_res18 = piVar15;
        piVar15 = piVar13;
        cVar3 = *(char *)((longlong)piVar13 + 0x19);
      }
      if ((local_res18 == piVar4) || (local_res10[0] < local_res18[7])) {
        local_res18 = piVar4;
      }
      if (local_res18 != piVar4) {
        cVar3 = *(char *)((longlong)*(int **)(piVar4 + 2) + 0x19);
        piVar13 = piVar4;
        piVar14 = *(int **)(piVar4 + 2);
        while (cVar3 == '\0') {
          if (piVar14[7] < local_res10[0]) {
            piVar11 = *(int **)(piVar14 + 4);
            piVar14 = piVar13;
          }
          else {
            piVar11 = *(int **)piVar14;
          }
          piVar13 = piVar14;
          piVar14 = piVar11;
          cVar3 = *(char *)((longlong)piVar11 + 0x19);
        }
        if ((piVar13 == piVar4) || (local_res10[0] < piVar13[7])) {
          local_res18 = local_res10;
          lVar10 = FUN_1800ee180(plVar2,piVar15,&local_res18);
          FUN_1800ee1d0(plVar2,&local_res18,piVar13,lVar10 + 0x1c,lVar10);
          piVar13 = local_res18;
        }
        lVar10 = 8;
        piVar4 = piVar13 + 8;
        puVar7 = (undefined8 *)(param_3 + 1);
        do {
          puVar12 = puVar7;
          piVar15 = piVar4;
          uVar9 = *(undefined8 *)(piVar15 + 2);
          *puVar12 = *(undefined8 *)piVar15;
          puVar12[1] = uVar9;
          uVar9 = *(undefined8 *)(piVar15 + 6);
          puVar12[2] = *(undefined8 *)(piVar15 + 4);
          puVar12[3] = uVar9;
          uVar9 = *(undefined8 *)(piVar15 + 10);
          puVar12[4] = *(undefined8 *)(piVar15 + 8);
          puVar12[5] = uVar9;
          uVar9 = *(undefined8 *)(piVar15 + 0xe);
          puVar12[6] = *(undefined8 *)(piVar15 + 0xc);
          puVar12[7] = uVar9;
          uVar9 = *(undefined8 *)(piVar15 + 0x12);
          puVar12[8] = *(undefined8 *)(piVar15 + 0x10);
          puVar12[9] = uVar9;
          uVar9 = *(undefined8 *)(piVar15 + 0x16);
          puVar12[10] = *(undefined8 *)(piVar15 + 0x14);
          puVar12[0xb] = uVar9;
          uVar9 = *(undefined8 *)(piVar15 + 0x1a);
          puVar12[0xc] = *(undefined8 *)(piVar15 + 0x18);
          puVar12[0xd] = uVar9;
          uVar9 = *(undefined8 *)(piVar15 + 0x1e);
          puVar12[0xe] = *(undefined8 *)(piVar15 + 0x1c);
          puVar12[0xf] = uVar9;
          lVar10 = lVar10 + -1;
          piVar4 = piVar15 + 0x20;
          puVar7 = puVar12 + 0x10;
        } while (lVar10 != 0);
        uVar9 = *(undefined8 *)(piVar15 + 0x22);
        puVar12[0x10] = *(undefined8 *)(piVar15 + 0x20);
        puVar12[0x11] = uVar9;
        uVar9 = *(undefined8 *)(piVar15 + 0x26);
        puVar12[0x12] = *(undefined8 *)(piVar15 + 0x24);
        puVar12[0x13] = uVar9;
        uVar9 = *(undefined8 *)(piVar15 + 0x2a);
        puVar12[0x14] = *(undefined8 *)(piVar15 + 0x28);
        puVar12[0x15] = uVar9;
        uVar9 = *(undefined8 *)(piVar15 + 0x2e);
        puVar12[0x16] = *(undefined8 *)(piVar15 + 0x2c);
        puVar12[0x17] = uVar9;
        iVar8 = piVar15[0x31];
        iVar5 = piVar15[0x32];
        iVar6 = piVar15[0x33];
        *(int *)(puVar12 + 0x18) = piVar15[0x30];
        *(int *)((longlong)puVar12 + 0xc4) = iVar8;
        *(int *)(puVar12 + 0x19) = iVar5;
        *(int *)((longlong)puVar12 + 0xcc) = iVar6;
        uVar9 = *(undefined8 *)(piVar15 + 0x36);
        puVar12[0x1a] = *(undefined8 *)(piVar15 + 0x34);
        puVar12[0x1b] = uVar9;
        puVar12[0x1c] = *(undefined8 *)(piVar15 + 0x38);
      }
    }
    iVar8 = _Mtx_unlock(lVar1);
    if (iVar8 != 0) {
      std::_Throw_C_error(iVar8);
    }
    uVar9 = 0;
  }
  return uVar9;
}

