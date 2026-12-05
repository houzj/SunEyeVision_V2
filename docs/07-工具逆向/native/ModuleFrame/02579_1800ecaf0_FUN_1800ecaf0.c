
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_1800ecaf0(longlong param_1,int *param_2)

{
  int iVar1;
  int iVar2;
  undefined4 uVar3;
  undefined4 uVar4;
  undefined8 *puVar5;
  int *piVar6;
  char cVar7;
  int iVar8;
  uint uVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  undefined8 uVar12;
  int *piVar13;
  undefined8 *puVar14;
  longlong lVar15;
  int iVar16;
  longlong lVar17;
  char *pcVar18;
  int *piVar19;
  int local_res10;
  undefined8 in_stack_fffffffffffffb48;
  undefined4 uVar20;
  undefined8 local_4a0 [141];
  
  iVar8 = _Mtx_lock(param_1 + 8);
  if (iVar8 != 0) {
    std::_Throw_C_error(iVar8);
  }
  if ((DAT_1802b3980 & 1) == 0) {
    DAT_1802b3980 = DAT_1802b3980 | 1;
    FUN_18015adb0();
    atexit(FUN_180202e30);
  }
  local_res10 = 0;
  iVar8 = *param_2;
  if (iVar8 != 1) {
    if (iVar8 == 2) {
      local_res10 = FUN_1800fd460(&DAT_1802b3a88,param_2 + 1);
      if (local_res10 != 0) goto LAB_1800ece85;
      _DAT_1802b3ab0 = 2;
      iVar8 = _DAT_1802b3ab0;
    }
    else if (iVar8 != 3) {
      cVar7 = FUN_18001dbc0(4);
      if (cVar7 != '\0') {
        uVar12 = FUN_18001db50();
        FUN_180015b40(uVar12,4,"[%s@%d] Invalid input running policy!",
                      "CVmThreadPool::SetRunningPolicy",0xb4);
      }
      local_res10 = -0x1fffffff;
      goto LAB_1800ece85;
    }
  }
  _DAT_1802b3ab0 = iVar8;
  iVar8 = *param_2;
  *(int *)(param_1 + 0x10) = iVar8;
  if (iVar8 == 2) {
    iVar8 = 0;
    if (0 < param_2[1]) {
      piVar19 = param_2 + 2;
      do {
        lVar15 = 8;
        puVar5 = local_4a0;
        piVar6 = piVar19;
        do {
          piVar13 = piVar6;
          puVar10 = puVar5;
          uVar12 = *(undefined8 *)(piVar13 + 2);
          *puVar10 = *(undefined8 *)piVar13;
          puVar10[1] = uVar12;
          uVar12 = *(undefined8 *)(piVar13 + 6);
          puVar10[2] = *(undefined8 *)(piVar13 + 4);
          puVar10[3] = uVar12;
          uVar12 = *(undefined8 *)(piVar13 + 10);
          puVar10[4] = *(undefined8 *)(piVar13 + 8);
          puVar10[5] = uVar12;
          uVar12 = *(undefined8 *)(piVar13 + 0xe);
          puVar10[6] = *(undefined8 *)(piVar13 + 0xc);
          puVar10[7] = uVar12;
          uVar12 = *(undefined8 *)(piVar13 + 0x12);
          puVar10[8] = *(undefined8 *)(piVar13 + 0x10);
          puVar10[9] = uVar12;
          uVar12 = *(undefined8 *)(piVar13 + 0x16);
          puVar10[10] = *(undefined8 *)(piVar13 + 0x14);
          puVar10[0xb] = uVar12;
          uVar12 = *(undefined8 *)(piVar13 + 0x1a);
          puVar10[0xc] = *(undefined8 *)(piVar13 + 0x18);
          puVar10[0xd] = uVar12;
          uVar12 = *(undefined8 *)(piVar13 + 0x1e);
          puVar10[0xe] = *(undefined8 *)(piVar13 + 0x1c);
          puVar10[0xf] = uVar12;
          lVar15 = lVar15 + -1;
          puVar5 = puVar10 + 0x10;
          piVar6 = piVar13 + 0x20;
        } while (lVar15 != 0);
        uVar12 = *(undefined8 *)(piVar13 + 0x22);
        puVar10[0x10] = *(undefined8 *)(piVar13 + 0x20);
        puVar10[0x11] = uVar12;
        uVar12 = *(undefined8 *)(piVar13 + 0x26);
        puVar10[0x12] = *(undefined8 *)(piVar13 + 0x24);
        puVar10[0x13] = uVar12;
        uVar12 = *(undefined8 *)(piVar13 + 0x2a);
        puVar10[0x14] = *(undefined8 *)(piVar13 + 0x28);
        puVar10[0x15] = uVar12;
        uVar12 = *(undefined8 *)(piVar13 + 0x2e);
        puVar10[0x16] = *(undefined8 *)(piVar13 + 0x2c);
        puVar10[0x17] = uVar12;
        iVar16 = piVar13[0x31];
        iVar1 = piVar13[0x32];
        iVar2 = piVar13[0x33];
        *(int *)(puVar10 + 0x18) = piVar13[0x30];
        *(int *)((longlong)puVar10 + 0xc4) = iVar16;
        *(int *)(puVar10 + 0x19) = iVar1;
        *(int *)((longlong)puVar10 + 0xcc) = iVar2;
        iVar16 = piVar13[0x35];
        iVar1 = piVar13[0x36];
        iVar2 = piVar13[0x37];
        *(int *)(puVar10 + 0x1a) = piVar13[0x34];
        *(int *)((longlong)puVar10 + 0xd4) = iVar16;
        *(int *)(puVar10 + 0x1b) = iVar1;
        *(int *)((longlong)puVar10 + 0xdc) = iVar2;
        puVar10[0x1c] = *(undefined8 *)(piVar13 + 0x38);
        puVar10 = (undefined8 *)FUN_1800ee0a0(param_1 + 0x18,piVar19);
        lVar15 = 8;
        puVar5 = local_4a0;
        do {
          puVar14 = puVar10;
          puVar11 = puVar5;
          uVar12 = puVar11[1];
          *puVar14 = *puVar11;
          puVar14[1] = uVar12;
          uVar12 = puVar11[3];
          puVar14[2] = puVar11[2];
          puVar14[3] = uVar12;
          uVar12 = puVar11[5];
          puVar14[4] = puVar11[4];
          puVar14[5] = uVar12;
          uVar12 = puVar11[7];
          puVar14[6] = puVar11[6];
          puVar14[7] = uVar12;
          uVar12 = puVar11[9];
          puVar14[8] = puVar11[8];
          puVar14[9] = uVar12;
          uVar12 = puVar11[0xb];
          puVar14[10] = puVar11[10];
          puVar14[0xb] = uVar12;
          uVar12 = puVar11[0xd];
          puVar14[0xc] = puVar11[0xc];
          puVar14[0xd] = uVar12;
          uVar12 = puVar11[0xf];
          puVar14[0xe] = puVar11[0xe];
          puVar14[0xf] = uVar12;
          lVar15 = lVar15 + -1;
          puVar5 = puVar11 + 0x10;
          puVar10 = puVar14 + 0x10;
        } while (lVar15 != 0);
        uVar12 = puVar11[0x11];
        puVar14[0x10] = puVar11[0x10];
        puVar14[0x11] = uVar12;
        uVar12 = puVar11[0x13];
        puVar14[0x12] = puVar11[0x12];
        puVar14[0x13] = uVar12;
        uVar12 = puVar11[0x15];
        puVar14[0x14] = puVar11[0x14];
        puVar14[0x15] = uVar12;
        uVar12 = puVar11[0x17];
        puVar14[0x16] = puVar11[0x16];
        puVar14[0x17] = uVar12;
        uVar20 = *(undefined4 *)((longlong)puVar11 + 0xc4);
        uVar3 = *(undefined4 *)(puVar11 + 0x19);
        uVar4 = *(undefined4 *)((longlong)puVar11 + 0xcc);
        *(undefined4 *)(puVar14 + 0x18) = *(undefined4 *)(puVar11 + 0x18);
        *(undefined4 *)((longlong)puVar14 + 0xc4) = uVar20;
        *(undefined4 *)(puVar14 + 0x19) = uVar3;
        *(undefined4 *)((longlong)puVar14 + 0xcc) = uVar4;
        uVar20 = *(undefined4 *)((longlong)puVar11 + 0xd4);
        uVar3 = *(undefined4 *)(puVar11 + 0x1b);
        uVar4 = *(undefined4 *)((longlong)puVar11 + 0xdc);
        *(undefined4 *)(puVar14 + 0x1a) = *(undefined4 *)(puVar11 + 0x1a);
        *(undefined4 *)((longlong)puVar14 + 0xd4) = uVar20;
        *(undefined4 *)(puVar14 + 0x1b) = uVar3;
        *(undefined4 *)((longlong)puVar14 + 0xdc) = uVar4;
        puVar14[0x1c] = puVar11[0x1c];
        lVar15 = FUN_1800ee0a0(param_1 + 0x18,piVar19);
        uVar9 = Concurrency::details::_GetConcurrency();
        lVar17 = 0;
        iVar16 = 1;
        do {
          if (((int)uVar9 < iVar16) && (*(char *)((longlong)piVar19 + lVar17 + 8) == '\x01')) {
            cVar7 = FUN_18001dbc0(2);
            uVar20 = (undefined4)((ulonglong)in_stack_fffffffffffffb48 >> 0x20);
            if (cVar7 != '\0') {
              uVar12 = FUN_18001db50();
              in_stack_fffffffffffffb48 = CONCAT44(uVar20,iVar16);
              FUN_180015b40(uVar12,2,"[%s@%d] Ignore invalid affinity for procedure[%d], cpu id=%d",
                            "CRunningPolicy::SetProcedureRunningPolicy",0x31,*piVar19,
                            in_stack_fffffffffffffb48);
            }
            *(undefined1 *)(lVar17 + 8 + lVar15) = 0;
          }
          iVar16 = iVar16 + 1;
          lVar17 = lVar17 + 1;
        } while (lVar17 < 0x400);
        iVar8 = iVar8 + 1;
        piVar19 = piVar19 + 0x11a;
      } while (iVar8 < param_2[1]);
    }
  }
  else {
    FUN_180070280(param_1 + 0x18);
  }
  DAT_1802b229d = *(int *)(param_1 + 0x10) == 3;
  cVar7 = FUN_18001dbc0(2);
  if (cVar7 != '\0') {
    pcVar18 = "false";
    if (DAT_1802b229d != '\0') {
      pcVar18 = "true";
    }
    uVar12 = FUN_18001db50();
    FUN_180015b40(uVar12,2,"[%s@%d] Running policy mode=%d, ensure time stability is %s",
                  "CRunningPolicy::SetProcedureRunningPolicy",0x3d,*(undefined4 *)(param_1 + 0x10),
                  pcVar18);
  }
LAB_1800ece85:
  iVar8 = _Mtx_unlock(param_1 + 8);
  if (iVar8 != 0) {
    std::_Throw_C_error(iVar8);
  }
  return local_res10;
}

