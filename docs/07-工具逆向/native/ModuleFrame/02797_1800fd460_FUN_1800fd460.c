
undefined8 FUN_1800fd460(longlong *param_1,int *param_2)

{
  longlong *plVar1;
  undefined8 *puVar2;
  int iVar3;
  int iVar4;
  undefined4 uVar5;
  undefined4 uVar6;
  undefined4 uVar7;
  int *piVar8;
  char cVar9;
  int iVar10;
  int *piVar11;
  undefined8 *puVar12;
  undefined8 uVar13;
  undefined8 *puVar14;
  undefined8 *puVar15;
  undefined8 **ppuVar16;
  longlong lVar17;
  int iVar18;
  longlong lVar19;
  int *piVar20;
  undefined8 *local_res10;
  undefined8 *local_res18;
  longlong *local_res20;
  undefined8 local_490 [141];
  
  iVar18 = 0;
  if (0 < *param_2) {
    lVar19 = 0;
    piVar20 = param_2 + 1;
    do {
      if (0x1f < lVar19) {
        return 0;
      }
      puVar2 = (undefined8 *)*param_1;
      puVar12 = puVar2;
      if (*(char *)((longlong)puVar2[1] + 0x19) == '\0') {
        puVar14 = (undefined8 *)puVar2[1];
        do {
          if (*(int *)(puVar14 + 4) < *piVar20) {
            puVar15 = (undefined8 *)puVar14[2];
          }
          else {
            puVar15 = (undefined8 *)*puVar14;
            puVar12 = puVar14;
          }
          puVar14 = puVar15;
        } while (*(char *)((longlong)puVar15 + 0x19) == '\0');
      }
      if ((puVar12 == puVar2) || (*piVar20 < *(int *)(puVar12 + 4))) {
        local_res18 = puVar2;
        ppuVar16 = &local_res18;
      }
      else {
        local_res10 = puVar12;
        ppuVar16 = &local_res10;
      }
      if (*ppuVar16 == puVar2) {
        cVar9 = FUN_18001dbc0(4);
        if (cVar9 != '\0') {
          uVar13 = FUN_18001db50();
          FUN_180015b40(uVar13,4,"[%s@%d] Did find any thread binded to procedure, id=%d",
                        "CProcedureThreadPoolImpl::SetRunningPolicy",0x66,*piVar20);
        }
        return 0xe0000316;
      }
      plVar1 = param_1 + 4;
      local_res20 = plVar1;
      iVar10 = _Mtx_lock(plVar1);
      if (iVar10 != 0) {
        std::_Throw_C_error(iVar10);
      }
      lVar17 = 8;
      piVar8 = piVar20;
      puVar2 = local_490;
      do {
        puVar12 = puVar2;
        piVar11 = piVar8;
        uVar13 = *(undefined8 *)(piVar11 + 2);
        *puVar12 = *(undefined8 *)piVar11;
        puVar12[1] = uVar13;
        uVar13 = *(undefined8 *)(piVar11 + 6);
        puVar12[2] = *(undefined8 *)(piVar11 + 4);
        puVar12[3] = uVar13;
        uVar13 = *(undefined8 *)(piVar11 + 10);
        puVar12[4] = *(undefined8 *)(piVar11 + 8);
        puVar12[5] = uVar13;
        uVar13 = *(undefined8 *)(piVar11 + 0xe);
        puVar12[6] = *(undefined8 *)(piVar11 + 0xc);
        puVar12[7] = uVar13;
        uVar13 = *(undefined8 *)(piVar11 + 0x12);
        puVar12[8] = *(undefined8 *)(piVar11 + 0x10);
        puVar12[9] = uVar13;
        uVar13 = *(undefined8 *)(piVar11 + 0x16);
        puVar12[10] = *(undefined8 *)(piVar11 + 0x14);
        puVar12[0xb] = uVar13;
        uVar13 = *(undefined8 *)(piVar11 + 0x1a);
        puVar12[0xc] = *(undefined8 *)(piVar11 + 0x18);
        puVar12[0xd] = uVar13;
        uVar13 = *(undefined8 *)(piVar11 + 0x1e);
        puVar12[0xe] = *(undefined8 *)(piVar11 + 0x1c);
        puVar12[0xf] = uVar13;
        lVar17 = lVar17 + -1;
        piVar8 = piVar11 + 0x20;
        puVar2 = puVar12 + 0x10;
      } while (lVar17 != 0);
      uVar13 = *(undefined8 *)(piVar11 + 0x22);
      puVar12[0x10] = *(undefined8 *)(piVar11 + 0x20);
      puVar12[0x11] = uVar13;
      uVar13 = *(undefined8 *)(piVar11 + 0x26);
      puVar12[0x12] = *(undefined8 *)(piVar11 + 0x24);
      puVar12[0x13] = uVar13;
      uVar13 = *(undefined8 *)(piVar11 + 0x2a);
      puVar12[0x14] = *(undefined8 *)(piVar11 + 0x28);
      puVar12[0x15] = uVar13;
      uVar13 = *(undefined8 *)(piVar11 + 0x2e);
      puVar12[0x16] = *(undefined8 *)(piVar11 + 0x2c);
      puVar12[0x17] = uVar13;
      iVar10 = piVar11[0x31];
      iVar3 = piVar11[0x32];
      iVar4 = piVar11[0x33];
      *(int *)(puVar12 + 0x18) = piVar11[0x30];
      *(int *)((longlong)puVar12 + 0xc4) = iVar10;
      *(int *)(puVar12 + 0x19) = iVar3;
      *(int *)((longlong)puVar12 + 0xcc) = iVar4;
      iVar10 = piVar11[0x35];
      iVar3 = piVar11[0x36];
      iVar4 = piVar11[0x37];
      *(int *)(puVar12 + 0x1a) = piVar11[0x34];
      *(int *)((longlong)puVar12 + 0xd4) = iVar10;
      *(int *)(puVar12 + 0x1b) = iVar3;
      *(int *)((longlong)puVar12 + 0xdc) = iVar4;
      puVar12[0x1c] = *(undefined8 *)(piVar11 + 0x38);
      puVar12 = (undefined8 *)FUN_1800ee0a0(param_1 + 2,piVar20);
      lVar17 = 8;
      puVar2 = local_490;
      do {
        puVar15 = puVar12;
        puVar14 = puVar2;
        uVar13 = puVar14[1];
        *puVar15 = *puVar14;
        puVar15[1] = uVar13;
        uVar13 = puVar14[3];
        puVar15[2] = puVar14[2];
        puVar15[3] = uVar13;
        uVar13 = puVar14[5];
        puVar15[4] = puVar14[4];
        puVar15[5] = uVar13;
        uVar13 = puVar14[7];
        puVar15[6] = puVar14[6];
        puVar15[7] = uVar13;
        uVar13 = puVar14[9];
        puVar15[8] = puVar14[8];
        puVar15[9] = uVar13;
        uVar13 = puVar14[0xb];
        puVar15[10] = puVar14[10];
        puVar15[0xb] = uVar13;
        uVar13 = puVar14[0xd];
        puVar15[0xc] = puVar14[0xc];
        puVar15[0xd] = uVar13;
        uVar13 = puVar14[0xf];
        puVar15[0xe] = puVar14[0xe];
        puVar15[0xf] = uVar13;
        lVar17 = lVar17 + -1;
        puVar2 = puVar14 + 0x10;
        puVar12 = puVar15 + 0x10;
      } while (lVar17 != 0);
      uVar13 = puVar14[0x11];
      puVar15[0x10] = puVar14[0x10];
      puVar15[0x11] = uVar13;
      uVar13 = puVar14[0x13];
      puVar15[0x12] = puVar14[0x12];
      puVar15[0x13] = uVar13;
      uVar13 = puVar14[0x15];
      puVar15[0x14] = puVar14[0x14];
      puVar15[0x15] = uVar13;
      uVar13 = puVar14[0x17];
      puVar15[0x16] = puVar14[0x16];
      puVar15[0x17] = uVar13;
      uVar5 = *(undefined4 *)((longlong)puVar14 + 0xc4);
      uVar6 = *(undefined4 *)(puVar14 + 0x19);
      uVar7 = *(undefined4 *)((longlong)puVar14 + 0xcc);
      *(undefined4 *)(puVar15 + 0x18) = *(undefined4 *)(puVar14 + 0x18);
      *(undefined4 *)((longlong)puVar15 + 0xc4) = uVar5;
      *(undefined4 *)(puVar15 + 0x19) = uVar6;
      *(undefined4 *)((longlong)puVar15 + 0xcc) = uVar7;
      uVar5 = *(undefined4 *)((longlong)puVar14 + 0xd4);
      uVar6 = *(undefined4 *)(puVar14 + 0x1b);
      uVar7 = *(undefined4 *)((longlong)puVar14 + 0xdc);
      *(undefined4 *)(puVar15 + 0x1a) = *(undefined4 *)(puVar14 + 0x1a);
      *(undefined4 *)((longlong)puVar15 + 0xd4) = uVar5;
      *(undefined4 *)(puVar15 + 0x1b) = uVar6;
      *(undefined4 *)((longlong)puVar15 + 0xdc) = uVar7;
      puVar15[0x1c] = puVar14[0x1c];
      iVar10 = _Mtx_unlock(plVar1);
      if (iVar10 != 0) {
        std::_Throw_C_error(iVar10);
      }
      iVar18 = iVar18 + 1;
      lVar19 = lVar19 + 1;
      piVar20 = piVar20 + 0x11a;
    } while (iVar18 < *param_2);
  }
  return 0;
}

