
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x0001800a6f91) */
/* WARNING: Removing unreachable block (ram,0x0001800a6f96) */
/* WARNING: Removing unreachable block (ram,0x0001800a6f9f) */
/* WARNING: Removing unreachable block (ram,0x0001800a6fce) */
/* WARNING: Removing unreachable block (ram,0x0001800a6fd8) */
/* WARNING: Removing unreachable block (ram,0x0001800a6fde) */
/* WARNING: Removing unreachable block (ram,0x0001800a6feb) */
/* WARNING: Removing unreachable block (ram,0x0001800a6fa9) */
/* WARNING: Removing unreachable block (ram,0x0001800a6fb5) */
/* WARNING: Removing unreachable block (ram,0x0001800a6fc0) */
/* WARNING: Removing unreachable block (ram,0x0001800a6fcc) */
/* WARNING: Removing unreachable block (ram,0x0001800a6fee) */
/* WARNING: Removing unreachable block (ram,0x0001800a6d8b) */
/* WARNING: Removing unreachable block (ram,0x0001800a6d90) */
/* WARNING: Removing unreachable block (ram,0x0001800a6d99) */
/* WARNING: Removing unreachable block (ram,0x0001800a6dbe) */
/* WARNING: Removing unreachable block (ram,0x0001800a6dc8) */
/* WARNING: Removing unreachable block (ram,0x0001800a6dce) */
/* WARNING: Removing unreachable block (ram,0x0001800a6ddb) */
/* WARNING: Removing unreachable block (ram,0x0001800a6da3) */
/* WARNING: Removing unreachable block (ram,0x0001800a6db0) */
/* WARNING: Removing unreachable block (ram,0x0001800a6dbc) */
/* WARNING: Removing unreachable block (ram,0x0001800a6dde) */
/* WARNING: Removing unreachable block (ram,0x0001800a6df1) */
/* WARNING: Removing unreachable block (ram,0x0001800a6df6) */
/* WARNING: Removing unreachable block (ram,0x0001800a6eb5) */
/* WARNING: Removing unreachable block (ram,0x0001800a6eba) */
/* WARNING: Removing unreachable block (ram,0x0001800a6ec0) */
/* WARNING: Removing unreachable block (ram,0x0001800a6ec9) */
/* WARNING: Removing unreachable block (ram,0x0001800a6eee) */
/* WARNING: Removing unreachable block (ram,0x0001800a6ef8) */
/* WARNING: Removing unreachable block (ram,0x0001800a6efe) */
/* WARNING: Removing unreachable block (ram,0x0001800a6f0b) */
/* WARNING: Removing unreachable block (ram,0x0001800a6ed3) */
/* WARNING: Removing unreachable block (ram,0x0001800a6ee0) */
/* WARNING: Removing unreachable block (ram,0x0001800a6eec) */
/* WARNING: Removing unreachable block (ram,0x0001800a6f0e) */
/* WARNING: Removing unreachable block (ram,0x0001800a7076) */
/* WARNING: Removing unreachable block (ram,0x0001800a707b) */
/* WARNING: Removing unreachable block (ram,0x0001800a7080) */
/* WARNING: Removing unreachable block (ram,0x0001800a7089) */
/* WARNING: Removing unreachable block (ram,0x0001800a70ae) */
/* WARNING: Removing unreachable block (ram,0x0001800a70b8) */
/* WARNING: Removing unreachable block (ram,0x0001800a70be) */
/* WARNING: Removing unreachable block (ram,0x0001800a70cb) */
/* WARNING: Removing unreachable block (ram,0x0001800a7093) */
/* WARNING: Removing unreachable block (ram,0x0001800a70a0) */
/* WARNING: Removing unreachable block (ram,0x0001800a70ac) */
/* WARNING: Removing unreachable block (ram,0x0001800a70ce) */

undefined1 FUN_1800a6900(longlong param_1)

{
  int *piVar1;
  undefined8 *puVar2;
  longlong *plVar3;
  undefined8 *puVar4;
  longlong *plVar5;
  char cVar6;
  int iVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  undefined8 uVar10;
  undefined8 *puVar11;
  char *pcVar12;
  undefined8 *puVar13;
  longlong lVar14;
  int iVar15;
  int iVar16;
  int iVar17;
  int iVar18;
  undefined1 auStack_168 [32];
  undefined8 **local_148;
  int local_140;
  int local_138;
  int local_130;
  int local_128;
  undefined1 local_118;
  undefined8 *local_110;
  undefined8 local_108;
  undefined8 *local_100;
  undefined8 local_f8;
  undefined8 *local_f0;
  undefined8 local_e8;
  undefined8 *local_e0;
  undefined8 local_d8;
  int local_d0;
  int local_cc;
  int local_c8;
  undefined4 local_c4;
  int *local_c0;
  longlong *local_b8;
  int *local_b0;
  longlong *local_a8;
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
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_168;
  local_40 = 0xf;
  local_48 = 0;
  local_58 = 0;
  FUN_180006300(&local_58,&DAT_18021cf35,0);
  local_60 = 0xf;
  local_68 = 0;
  local_78 = 0;
  FUN_180006300(&local_78,&DAT_18021cf35,0);
  iVar17 = *(int *)(param_1 + 0x248);
  if (iVar17 == 1) {
    FUN_180006300(&local_58,"CmpSrcInt",9);
    pcVar12 = "CmpDstInt";
LAB_1800a6a23:
    uVar10 = 9;
LAB_1800a6a29:
    FUN_180006300(&local_78,pcVar12,uVar10);
  }
  else {
    if (iVar17 == 2) {
      FUN_180006300(&local_58,"CmpSrcFloat",0xb);
      uVar10 = 0xb;
      pcVar12 = "CmpDstFloat";
      goto LAB_1800a6a29;
    }
    if (iVar17 == 3) {
      FUN_180006300(&local_58,"CmpSrcStr",9);
      pcVar12 = "CmpDstStr";
      goto LAB_1800a6a23;
    }
    if (iVar17 == 7) {
      FUN_180006300(&local_58,"CmpSrcDouble",0xc);
      uVar10 = 0xc;
      pcVar12 = "CmpDstDouble";
      goto LAB_1800a6a29;
    }
  }
  iVar17 = -1;
  local_d0 = -1;
  iVar16 = -1;
  local_cc = -1;
  iVar18 = -1;
  local_c8 = -1;
  if ((DAT_1802b3cd8 & 1) == 0) {
    DAT_1802b3cd8 = DAT_1802b3cd8 | 1;
    FUN_1800fb080();
    atexit(FUN_180202fd0);
  }
  FUN_1800fb3d0(&DAT_1802b3ce0,&local_c0,*(undefined4 *)(param_1 + 0x2c),&local_58);
  if (((local_c0 != (int *)0x0) && (*local_c0 == 3)) && (iVar17 = local_c0[0x23], local_c0[1] == 3))
  {
    iVar16 = local_c0[2];
    local_cc = iVar16;
  }
  if ((DAT_1802b3cd8 & 1) == 0) {
    DAT_1802b3cd8 = DAT_1802b3cd8 | 1;
    FUN_1800fb080();
    atexit(FUN_180202fd0);
  }
  FUN_1800fb3d0(&DAT_1802b3ce0,&local_b0,*(undefined4 *)(param_1 + 0x2c),&local_78);
  iVar15 = -1;
  if (((local_b0 != (int *)0x0) && (iVar15 = -1, *local_b0 == 3)) &&
     (iVar15 = local_b0[0x23], local_d0 = iVar15, local_b0[1] == 3)) {
    iVar18 = local_b0[2];
    local_c8 = iVar18;
  }
  local_118 = 0;
  local_100 = (undefined8 *)0x0;
  local_f8 = 0;
  local_100 = (undefined8 *)FUN_180079120(&local_100);
  local_e0 = (undefined8 *)0x0;
  local_d8 = 0;
  local_e0 = (undefined8 *)FUN_180079120(&local_e0);
  local_f0 = (undefined8 *)0x0;
  local_e8 = 0;
  local_f0 = (undefined8 *)FUN_180079120(&local_f0);
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  local_148 = &local_f0;
  iVar7 = FUN_1801120c0(&DAT_1802b2890,*(undefined4 *)(param_1 + 0x2c),&local_100,&local_e0);
  if (iVar7 != 0) goto LAB_1800a6e01;
  local_110 = (undefined8 *)0x0;
  local_108 = 0;
  local_110 = (undefined8 *)FUN_180079120(&local_110);
  FUN_180071840(&local_110,*local_100,local_100);
  FUN_180071840(&local_110,*local_f0,local_f0);
  FUN_180071840(&local_110,*local_e0);
  local_c4 = 0xffffffff;
  FUN_18006ded0(&local_110,&local_c4);
  puVar4 = local_110;
  puVar2 = (undefined8 *)local_110[1];
  cVar6 = *(char *)((longlong)puVar2 + 0x19);
  puVar11 = puVar2;
  puVar9 = local_110;
  puVar13 = local_110;
  while (puVar8 = puVar11, cVar6 == '\0') {
    if (*(int *)((longlong)puVar8 + 0x1c) < iVar17) {
      puVar11 = (undefined8 *)puVar8[2];
      puVar8 = puVar9;
    }
    else {
      if ((*(char *)((longlong)puVar13 + 0x19) != '\0') &&
         (iVar17 < *(int *)((longlong)puVar8 + 0x1c))) {
        puVar13 = puVar8;
      }
      puVar11 = (undefined8 *)*puVar8;
    }
    cVar6 = *(char *)((longlong)puVar11 + 0x19);
    puVar9 = puVar8;
  }
  puVar11 = puVar2;
  if (*(char *)((longlong)puVar13 + 0x19) == '\0') {
    puVar11 = (undefined8 *)*puVar13;
  }
  cVar6 = *(char *)((longlong)puVar11 + 0x19);
  while (cVar6 == '\0') {
    if (iVar17 < *(int *)((longlong)puVar11 + 0x1c)) {
      puVar8 = (undefined8 *)*puVar11;
      puVar13 = puVar11;
    }
    else {
      puVar8 = (undefined8 *)puVar11[2];
    }
    puVar11 = puVar8;
    cVar6 = *(char *)((longlong)puVar8 + 0x19);
  }
  lVar14 = 0;
  if (puVar9 == puVar13) {
LAB_1800a6ce8:
    lVar14 = FUN_18007ca20(&local_110,&local_d0);
    if (((lVar14 != 0) || (lVar14 = FUN_18007ca20(&local_110,&local_cc), lVar14 != 0)) ||
       (lVar14 = FUN_18007ca20(&local_110,&local_c8), lVar14 != 0)) goto LAB_1800a6d21;
  }
  else {
    do {
      lVar14 = lVar14 + 1;
      if (*(char *)((longlong)puVar9 + 0x19) == '\0') {
        puVar11 = (undefined8 *)puVar9[2];
        if (*(char *)((longlong)puVar11 + 0x19) == '\0') {
          cVar6 = *(char *)((longlong)*puVar11 + 0x19);
          puVar9 = puVar11;
          puVar11 = (undefined8 *)*puVar11;
          while (cVar6 == '\0') {
            cVar6 = *(char *)((longlong)*puVar11 + 0x19);
            puVar9 = puVar11;
            puVar11 = (undefined8 *)*puVar11;
          }
        }
        else {
          cVar6 = *(char *)((longlong)puVar9[1] + 0x19);
          puVar8 = (undefined8 *)puVar9[1];
          puVar11 = puVar9;
          while ((puVar9 = puVar8, cVar6 == '\0' && (puVar11 == (undefined8 *)puVar9[2]))) {
            cVar6 = *(char *)((longlong)puVar9[1] + 0x19);
            puVar8 = (undefined8 *)puVar9[1];
            puVar11 = puVar9;
          }
        }
      }
    } while (puVar9 != puVar13);
    if (lVar14 == 0) goto LAB_1800a6ce8;
LAB_1800a6d21:
    local_118 = 1;
  }
  cVar6 = *(char *)((longlong)puVar2 + 0x19);
  while (cVar6 == '\0') {
    FUN_18003c700(&local_110,puVar2[2]);
    puVar11 = (undefined8 *)*puVar2;
    operator_delete(puVar2);
    puVar2 = puVar11;
    puVar4 = local_110;
    cVar6 = *(char *)((longlong)puVar11 + 0x19);
  }
  puVar4[1] = puVar4;
  *local_110 = local_110;
  local_110[2] = local_110;
  local_108 = 0;
  operator_delete(local_110);
LAB_1800a6e01:
  cVar6 = FUN_18001dbc0(1);
  if (cVar6 != '\0') {
    uVar10 = FUN_18001db50();
    local_148 = (undefined8 **)CONCAT44(local_148._4_4_,0x524);
    local_140 = iVar17;
    local_138 = iVar15;
    local_130 = iVar16;
    local_128 = iVar18;
    FUN_180015b40(uVar10,1,
                  "[%s@%d] CmpSrcMappingModuleId=%d, CmpDstMappingModuleId=%d, CmpSrcMappingIndexId=%d, nCmpDstMappingIndexId=%d"
                  ,"CGroupNode::IsBreakCmpValueInLoop");
  }
  cVar6 = *(char *)((longlong)local_f0[1] + 0x19);
  plVar5 = (longlong *)local_f0[1];
  while (cVar6 == '\0') {
    FUN_18003c700(&local_f0,plVar5[2]);
    plVar3 = (longlong *)*plVar5;
    operator_delete(plVar5);
    plVar5 = plVar3;
    cVar6 = *(char *)((longlong)plVar3 + 0x19);
  }
  local_f0[1] = local_f0;
  *local_f0 = local_f0;
  local_f0[2] = local_f0;
  local_e8 = 0;
  operator_delete(local_f0);
  cVar6 = *(char *)((longlong)local_e0[1] + 0x19);
  plVar5 = (longlong *)local_e0[1];
  while (cVar6 == '\0') {
    FUN_18003c700(&local_e0,plVar5[2]);
    plVar3 = (longlong *)*plVar5;
    operator_delete(plVar5);
    plVar5 = plVar3;
    cVar6 = *(char *)((longlong)plVar3 + 0x19);
  }
  local_e0[1] = local_e0;
  *local_e0 = local_e0;
  local_e0[2] = local_e0;
  local_d8 = 0;
  operator_delete(local_e0);
  cVar6 = *(char *)((longlong)local_100[1] + 0x19);
  plVar5 = (longlong *)local_100[1];
  while (cVar6 == '\0') {
    FUN_18003c700(&local_100,plVar5[2]);
    plVar3 = (longlong *)*plVar5;
    operator_delete(plVar5);
    plVar5 = plVar3;
    cVar6 = *(char *)((longlong)plVar3 + 0x19);
  }
  local_100[1] = local_100;
  *local_100 = local_100;
  local_100[2] = local_100;
  local_f8 = 0;
  operator_delete(local_100);
  plVar5 = local_a8;
  if (local_a8 != (longlong *)0x0) {
    LOCK();
    plVar3 = local_a8 + 1;
    lVar14 = *plVar3;
    *(int *)plVar3 = (int)*plVar3 + -1;
    UNLOCK();
    if ((int)lVar14 == 1) {
      (**(code **)*local_a8)(local_a8);
      LOCK();
      piVar1 = (int *)((longlong)plVar5 + 0xc);
      iVar17 = *piVar1;
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (iVar17 == 1) {
        (**(code **)(*local_a8 + 8))();
      }
    }
  }
  plVar5 = local_b8;
  if (local_b8 != (longlong *)0x0) {
    LOCK();
    plVar3 = local_b8 + 1;
    lVar14 = *plVar3;
    *(int *)plVar3 = (int)*plVar3 + -1;
    UNLOCK();
    if ((int)lVar14 == 1) {
      (**(code **)*local_b8)(local_b8);
      LOCK();
      piVar1 = (int *)((longlong)plVar5 + 0xc);
      iVar17 = *piVar1;
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (iVar17 == 1) {
        (**(code **)(*local_b8 + 8))();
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
  return local_118;
}

