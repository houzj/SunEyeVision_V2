
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x0001800af0c3) */
/* WARNING: Removing unreachable block (ram,0x0001800af0c8) */
/* WARNING: Removing unreachable block (ram,0x0001800af0d0) */
/* WARNING: Removing unreachable block (ram,0x0001800af0d9) */
/* WARNING: Removing unreachable block (ram,0x0001800af0fe) */
/* WARNING: Removing unreachable block (ram,0x0001800af108) */
/* WARNING: Removing unreachable block (ram,0x0001800af10e) */
/* WARNING: Removing unreachable block (ram,0x0001800af11b) */
/* WARNING: Removing unreachable block (ram,0x0001800af0e3) */
/* WARNING: Removing unreachable block (ram,0x0001800af0f0) */
/* WARNING: Removing unreachable block (ram,0x0001800af0fc) */
/* WARNING: Removing unreachable block (ram,0x0001800af11e) */

undefined8 FUN_1800aecd0(longlong param_1)

{
  int *piVar1;
  longlong *plVar2;
  longlong *plVar3;
  char cVar4;
  int iVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  undefined8 uVar8;
  undefined8 *puVar9;
  char *pcVar10;
  undefined8 *puVar11;
  longlong lVar12;
  int iVar13;
  int iVar14;
  undefined8 uVar15;
  undefined8 *puVar16;
  int iVar17;
  int iVar18;
  undefined1 auStack_118 [32];
  undefined4 local_f8;
  int local_f0;
  int local_e8;
  int local_e0;
  int local_d8;
  undefined8 *local_c8;
  undefined8 local_c0;
  int local_b8;
  int local_b4;
  int local_b0;
  undefined4 local_ac;
  int *local_a8;
  longlong *local_a0;
  int *local_98;
  longlong *local_90;
  undefined8 local_80;
  undefined1 local_78;
  undefined7 uStack_77;
  undefined8 local_68;
  ulonglong local_60;
  undefined1 local_58;
  undefined7 uStack_57;
  undefined8 local_48;
  ulonglong local_40;
  ulonglong local_38;
  
  local_80 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_118;
  local_40 = 0xf;
  local_48 = 0;
  local_58 = 0;
  FUN_180006300(&local_58,&DAT_18021cf35,0);
  local_60 = 0xf;
  local_68 = 0;
  local_78 = 0;
  FUN_180006300(&local_78,&DAT_18021cf35,0);
  iVar14 = *(int *)(param_1 + 0x1b0);
  if (iVar14 == 1) {
    FUN_180006300(&local_58,"CmpSrcInt",9);
    pcVar10 = "CmpDstInt";
LAB_1800aedc7:
    uVar15 = 9;
LAB_1800aedcd:
    FUN_180006300(&local_78,pcVar10,uVar15);
  }
  else {
    if (iVar14 == 2) {
      FUN_180006300(&local_58,"CmpSrcFloat",0xb);
      uVar15 = 0xb;
      pcVar10 = "CmpDstFloat";
      goto LAB_1800aedcd;
    }
    if (iVar14 == 3) {
      FUN_180006300(&local_58,"CmpSrcStr",9);
      pcVar10 = "CmpDstStr";
      goto LAB_1800aedc7;
    }
  }
  iVar14 = -1;
  local_b0 = -1;
  iVar18 = -1;
  local_b8 = -1;
  iVar13 = -1;
  local_b4 = -1;
  if ((DAT_1802b3cd8 & 1) == 0) {
    DAT_1802b3cd8 = DAT_1802b3cd8 | 1;
    FUN_1800fb080();
    atexit(FUN_180202fd0);
  }
  FUN_1800fb3d0(&DAT_1802b3ce0,&local_a8,*(undefined4 *)(param_1 + 0x2c),&local_58);
  if (((local_a8 != (int *)0x0) && (*local_a8 == 3)) && (iVar14 = local_a8[0x23], local_a8[1] == 3))
  {
    iVar18 = local_a8[2];
    local_b8 = iVar18;
  }
  if ((DAT_1802b3cd8 & 1) == 0) {
    DAT_1802b3cd8 = DAT_1802b3cd8 | 1;
    FUN_1800fb080();
    atexit(FUN_180202fd0);
  }
  FUN_1800fb3d0(&DAT_1802b3ce0,&local_98,*(undefined4 *)(param_1 + 0x2c),&local_78);
  iVar17 = -1;
  if (((local_98 != (int *)0x0) && (iVar17 = -1, *local_98 == 3)) &&
     (iVar17 = local_98[0x23], local_b0 = iVar17, local_98[1] == 3)) {
    iVar13 = local_98[2];
    local_b4 = iVar13;
  }
  uVar15 = 0;
  local_c8 = (undefined8 *)0x0;
  local_c0 = 0;
  local_c8 = (undefined8 *)FUN_180079120(&local_c8);
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  iVar5 = FUN_180111c80(&DAT_1802b2890,*(undefined4 *)(param_1 + 0x2c),&local_c8);
  if (iVar5 != 0) goto LAB_1800af021;
  local_ac = 0xffffffff;
  FUN_18006ded0(&local_c8,&local_ac);
  puVar11 = (undefined8 *)local_c8[1];
  cVar4 = *(char *)((longlong)puVar11 + 0x19);
  puVar9 = puVar11;
  puVar7 = local_c8;
  puVar16 = local_c8;
  while (puVar6 = puVar9, cVar4 == '\0') {
    if (*(int *)((longlong)puVar6 + 0x1c) < iVar14) {
      puVar9 = (undefined8 *)puVar6[2];
      puVar6 = puVar7;
    }
    else {
      if ((*(char *)((longlong)puVar16 + 0x19) != '\0') &&
         (iVar14 < *(int *)((longlong)puVar6 + 0x1c))) {
        puVar16 = puVar6;
      }
      puVar9 = (undefined8 *)*puVar6;
    }
    cVar4 = *(char *)((longlong)puVar9 + 0x19);
    puVar7 = puVar6;
  }
  if (*(char *)((longlong)puVar16 + 0x19) == '\0') {
    puVar11 = (undefined8 *)*puVar16;
  }
  cVar4 = *(char *)((longlong)puVar11 + 0x19);
  while (cVar4 == '\0') {
    if (iVar14 < *(int *)((longlong)puVar11 + 0x1c)) {
      puVar9 = (undefined8 *)*puVar11;
      puVar16 = puVar11;
    }
    else {
      puVar9 = (undefined8 *)puVar11[2];
    }
    puVar11 = puVar9;
    cVar4 = *(char *)((longlong)puVar9 + 0x19);
  }
  lVar12 = 0;
  if (puVar7 == puVar16) {
LAB_1800aefe8:
    lVar12 = FUN_18007ca20(&local_c8,&local_b0);
    if (((lVar12 == 0) && (lVar12 = FUN_18007ca20(&local_c8,&local_b8), lVar12 == 0)) &&
       (lVar12 = FUN_18007ca20(&local_c8,&local_b4), lVar12 == 0)) goto LAB_1800af021;
  }
  else {
    do {
      lVar12 = lVar12 + 1;
      if (*(char *)((longlong)puVar7 + 0x19) == '\0') {
        puVar11 = (undefined8 *)puVar7[2];
        if (*(char *)((longlong)puVar11 + 0x19) == '\0') {
          cVar4 = *(char *)((longlong)*puVar11 + 0x19);
          puVar7 = puVar11;
          puVar11 = (undefined8 *)*puVar11;
          while (cVar4 == '\0') {
            cVar4 = *(char *)((longlong)*puVar11 + 0x19);
            puVar7 = puVar11;
            puVar11 = (undefined8 *)*puVar11;
          }
        }
        else {
          cVar4 = *(char *)((longlong)puVar7[1] + 0x19);
          puVar9 = (undefined8 *)puVar7[1];
          puVar11 = puVar7;
          while ((puVar7 = puVar9, cVar4 == '\0' && (puVar11 == (undefined8 *)puVar7[2]))) {
            cVar4 = *(char *)((longlong)puVar7[1] + 0x19);
            puVar9 = (undefined8 *)puVar7[1];
            puVar11 = puVar7;
          }
        }
      }
    } while (puVar7 != puVar16);
    if (lVar12 == 0) goto LAB_1800aefe8;
  }
  uVar15 = 1;
LAB_1800af021:
  cVar4 = FUN_18001dbc0(0);
  if (cVar4 != '\0') {
    uVar8 = FUN_18001db50();
    local_f8 = 0x2e2;
    local_f0 = iVar14;
    local_e8 = iVar17;
    local_e0 = iVar18;
    local_d8 = iVar13;
    FUN_180015b40(uVar8,0,
                  "[%s@%d] CmpSrcMappingModuleId=%d, CmpDstMappingModuleId=%d, CmpSrcMappingIndexId=%d, nCmpDstMappingIndexId=%d"
                  ,"CLoopNode::IsBreakCmpValueInLoop");
  }
  cVar4 = *(char *)((longlong)local_c8[1] + 0x19);
  plVar3 = (longlong *)local_c8[1];
  while (cVar4 == '\0') {
    FUN_18003c700(&local_c8,plVar3[2]);
    plVar2 = (longlong *)*plVar3;
    operator_delete(plVar3);
    plVar3 = plVar2;
    cVar4 = *(char *)((longlong)plVar2 + 0x19);
  }
  local_c8[1] = local_c8;
  *local_c8 = local_c8;
  local_c8[2] = local_c8;
  local_c0 = 0;
  operator_delete(local_c8);
  plVar3 = local_90;
  if (local_90 != (longlong *)0x0) {
    LOCK();
    plVar2 = local_90 + 1;
    lVar12 = *plVar2;
    *(int *)plVar2 = (int)*plVar2 + -1;
    UNLOCK();
    if ((int)lVar12 == 1) {
      (**(code **)*local_90)(local_90);
      LOCK();
      piVar1 = (int *)((longlong)plVar3 + 0xc);
      iVar14 = *piVar1;
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (iVar14 == 1) {
        (**(code **)(*local_90 + 8))();
      }
    }
  }
  plVar3 = local_a0;
  if (local_a0 != (longlong *)0x0) {
    LOCK();
    plVar2 = local_a0 + 1;
    lVar12 = *plVar2;
    *(int *)plVar2 = (int)*plVar2 + -1;
    UNLOCK();
    if ((int)lVar12 == 1) {
      (**(code **)*local_a0)(local_a0);
      LOCK();
      piVar1 = (int *)((longlong)plVar3 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*local_a0 + 8))();
      }
    }
  }
  if (0xf < local_60) {
    operator_delete((void *)CONCAT71(uStack_77,local_78));
  }
  local_60 = 0xf;
  local_68 = 0;
  local_78 = 0;
  if (0xf < local_40) {
    operator_delete((void *)CONCAT71(uStack_57,local_58));
  }
  return uVar15;
}

