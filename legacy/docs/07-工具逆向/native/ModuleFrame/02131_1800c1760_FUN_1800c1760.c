
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1800c1760(longlong param_1,undefined4 *param_2,int *param_3)

{
  char cVar1;
  ulonglong uVar2;
  longlong lVar3;
  int *piVar4;
  char cVar5;
  int iVar6;
  uint uVar7;
  undefined8 uVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  char *pcVar12;
  undefined8 *puVar13;
  undefined8 *puVar14;
  longlong *plVar15;
  longlong lVar16;
  undefined8 *puVar17;
  longlong lVar18;
  ulonglong uVar20;
  ulonglong uVar21;
  ulonglong uVar22;
  longlong *plVar23;
  bool bVar24;
  undefined1 auStack_4d8 [32];
  longlong local_4b8;
  char *local_4b0;
  int local_4a8;
  int *local_4a0;
  undefined8 *local_498;
  longlong *local_490;
  int *local_488;
  longlong local_480;
  undefined8 local_478;
  undefined8 local_470 [2];
  ulonglong local_460;
  ulonglong local_458;
  char local_448 [1024];
  ulonglong local_48;
  longlong lVar19;
  
  local_478 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_4d8;
  local_448[0] = '\0';
  local_488 = param_3;
  memset(local_448 + 1,0,0x3ff);
  FUN_1800c2460(local_448,"%d_%s",*param_2,param_2 + 1);
  cVar5 = FUN_18001dbc0(2);
  if (cVar5 != '\0') {
    uVar8 = FUN_18001db50();
    local_4b0 = local_448;
    local_4b8 = CONCAT44(local_4b8._4_4_,0x2c1);
    FUN_180015b40(uVar8,2,"[%s@%d] DelBeSubject Key[%s]","CModuleParamBindingMgr::DelBeSubject");
  }
  lVar16 = param_1 + 0x38;
  local_480 = lVar16;
  iVar6 = _Mtx_lock(lVar16);
  if (iVar6 != 0) {
    std::_Throw_C_error(iVar6);
  }
  local_458 = 0xf;
  local_460 = 0;
  local_470[0]._0_1_ = 0;
  if (local_448[0] != '\0') {
    lVar19 = -1;
    do {
      lVar3 = lVar19 + 1;
      lVar19 = lVar19 + 1;
    } while (local_448[lVar3] != '\0');
  }
  FUN_180006300(local_470,local_448);
  uVar22 = local_460;
  puVar14 = *(undefined8 **)(param_1 + 0x40);
  puVar17 = (undefined8 *)CONCAT71(local_470[0]._1_7_,(undefined1)local_470[0]);
  cVar5 = *(char *)((longlong)puVar14[1] + 0x19);
  plVar23 = (longlong *)(param_1 + 0x40);
  puVar10 = puVar14;
  puVar11 = (undefined8 *)puVar14[1];
  uVar21 = local_458;
  while (local_490 = plVar23, cVar5 == '\0') {
    puVar9 = puVar11 + 4;
    puVar13 = local_470;
    if (0xf < uVar21) {
      puVar13 = puVar17;
    }
    uVar2 = puVar11[6];
    if (0xf < (ulonglong)puVar11[7]) {
      puVar9 = (undefined8 *)*puVar9;
    }
    uVar20 = uVar22;
    if (uVar2 < uVar22) {
      uVar20 = uVar2;
    }
    if (uVar20 == 0) {
      uVar7 = 0;
    }
    else {
      uVar7 = memcmp(puVar9,puVar13,uVar20);
      puVar17 = (undefined8 *)CONCAT71(local_470[0]._1_7_,(undefined1)local_470[0]);
      uVar21 = local_458;
    }
    if (uVar7 == 0) {
      if (uVar2 < uVar22) {
        uVar7 = 0xffffffff;
      }
      else {
        uVar7 = (uint)(uVar2 != uVar22);
      }
    }
    if ((int)uVar7 < 0) {
      puVar9 = (undefined8 *)puVar11[2];
      puVar11 = puVar10;
    }
    else {
      puVar9 = (undefined8 *)*puVar11;
    }
    plVar23 = local_490;
    puVar10 = puVar11;
    puVar11 = puVar9;
    cVar5 = *(char *)((longlong)puVar9 + 0x19);
  }
  if (puVar10 == puVar14) {
LAB_1800c197f:
    local_498 = puVar14;
  }
  else {
    puVar11 = puVar10 + 4;
    uVar2 = puVar10[6];
    if (0xf < (ulonglong)puVar10[7]) {
      puVar11 = (undefined8 *)*puVar11;
    }
    puVar9 = local_470;
    if (0xf < uVar21) {
      puVar9 = puVar17;
    }
    uVar20 = uVar2;
    if (uVar22 < uVar2) {
      uVar20 = uVar22;
    }
    if (uVar20 == 0) {
      uVar7 = 0;
    }
    else {
      uVar7 = memcmp(puVar9,puVar11,uVar20);
      puVar17 = (undefined8 *)CONCAT71(local_470[0]._1_7_,(undefined1)local_470[0]);
      uVar21 = local_458;
    }
    if (uVar7 == 0) {
      if (uVar22 < uVar2) {
        uVar7 = 0xffffffff;
      }
      else {
        uVar7 = (uint)(uVar22 != uVar2);
      }
    }
    local_498 = puVar10;
    if ((int)uVar7 < 0) goto LAB_1800c197f;
  }
  bVar24 = local_498 == puVar14;
  if (0xf < uVar21) {
    operator_delete(puVar17);
  }
  if (bVar24) {
    cVar5 = FUN_18001dbc0(3);
    if (cVar5 != '\0') {
      uVar8 = FUN_18001db50();
      local_4b0 = local_448;
      local_4b8 = CONCAT44(local_4b8._4_4_,0x2c5);
      FUN_180015b40(uVar8,3,"[%s@%d] DelBeSubject unfind Key[%s]",
                    "CModuleParamBindingMgr::DelBeSubject");
    }
    goto LAB_1800c1c47;
  }
  local_458 = 0xf;
  local_460 = 0;
  local_470[0]._0_1_ = 0;
  if (local_448[0] == '\0') {
    lVar18 = 0;
  }
  else {
    lVar19 = -1;
    do {
      lVar18 = lVar19 + 1;
      lVar3 = lVar19 + 1;
      lVar19 = lVar18;
    } while (local_448[lVar3] != '\0');
  }
  FUN_180006300(local_470,local_448,lVar18);
  uVar22 = local_458;
  uVar21 = local_460;
  puVar14 = (undefined8 *)*plVar23;
  puVar17 = puVar14;
  if (*(char *)((longlong)puVar14[1] + 0x19) == '\0') {
    puVar11 = (undefined8 *)CONCAT71(local_470[0]._1_7_,(undefined1)local_470[0]);
    puVar9 = puVar14;
    puVar10 = (undefined8 *)puVar14[1];
    do {
      puVar17 = puVar10;
      puVar10 = puVar17 + 4;
      puVar13 = local_470;
      if (0xf < uVar22) {
        puVar13 = puVar11;
      }
      uVar2 = puVar17[6];
      if (0xf < (ulonglong)puVar17[7]) {
        puVar10 = (undefined8 *)*puVar10;
      }
      uVar20 = uVar21;
      if (uVar2 < uVar21) {
        uVar20 = uVar2;
      }
      if (uVar20 == 0) {
        uVar7 = 0;
      }
      else {
        uVar7 = memcmp(puVar10,puVar13,uVar20);
      }
      if (uVar7 == 0) {
        if (uVar2 < uVar21) {
          uVar7 = 0xffffffff;
        }
        else {
          uVar7 = (uint)(uVar2 != uVar21);
        }
      }
      if ((int)uVar7 < 0) {
        puVar10 = (undefined8 *)puVar17[2];
        puVar17 = puVar9;
      }
      else {
        puVar10 = (undefined8 *)*puVar17;
      }
      lVar16 = local_480;
      puVar9 = puVar17;
      plVar23 = local_490;
    } while (*(char *)((longlong)puVar10 + 0x19) == '\0');
  }
  if (puVar17 == puVar14) {
LAB_1800c1b1f:
    local_498 = local_470;
    local_4b8 = FUN_1800c2490(plVar23);
    FUN_1800c2530(plVar23,&local_498,puVar17,local_4b8 + 0x20);
    puVar10 = (undefined8 *)CONCAT71(local_470[0]._1_7_,(undefined1)local_470[0]);
    puVar17 = local_498;
    uVar22 = local_458;
  }
  else {
    puVar14 = puVar17 + 4;
    uVar2 = puVar17[6];
    if (0xf < (ulonglong)puVar17[7]) {
      puVar14 = (undefined8 *)*puVar14;
    }
    puVar10 = (undefined8 *)CONCAT71(local_470[0]._1_7_,(undefined1)local_470[0]);
    puVar11 = local_470;
    if (0xf < uVar22) {
      puVar11 = puVar10;
    }
    uVar20 = uVar2;
    if (uVar21 < uVar2) {
      uVar20 = uVar21;
    }
    if (uVar20 == 0) {
      uVar7 = 0;
    }
    else {
      uVar7 = memcmp(puVar11,puVar14,uVar20);
    }
    if (uVar7 == 0) {
      if (uVar21 < uVar2) {
        uVar7 = 0xffffffff;
      }
      else {
        uVar7 = (uint)(uVar21 != uVar2);
      }
    }
    if ((int)uVar7 < 0) goto LAB_1800c1b1f;
  }
  if (0xf < uVar22) {
    operator_delete(puVar10);
  }
  piVar4 = local_488;
  local_458 = 0xf;
  local_460 = 0;
  local_470[0]._0_1_ = 0;
  plVar23 = (longlong *)puVar17[8];
  plVar15 = (longlong *)*plVar23;
  if (plVar15 != plVar23) {
    do {
      if ((int)plVar15[2] == *local_488) {
        pcVar12 = (char *)((longlong)plVar15 + 0x14);
        lVar19 = 4 - (longlong)pcVar12;
        do {
          cVar5 = *pcVar12;
          cVar1 = pcVar12[(longlong)local_488 + lVar19];
          if (cVar5 != cVar1) break;
          pcVar12 = pcVar12 + 1;
        } while (cVar1 != '\0');
        if (cVar5 != cVar1) {
          cVar5 = FUN_18001dbc0(2);
          if (cVar5 != '\0') {
            uVar8 = FUN_18001db50();
            local_4a8 = *piVar4;
            local_4b0 = local_448;
            local_4b8 = CONCAT44(local_4b8._4_4_,0x2ce);
            local_4a0 = piVar4 + 1;
            FUN_180015b40(uVar8,2,"[%s@%d] DelBeSubject Key[%s], subject module param info[%d, %s]",
                          "CModuleParamBindingMgr::DelBeSubject");
          }
          *(longlong *)plVar15[1] = *plVar15;
          *(longlong *)(*plVar15 + 8) = plVar15[1];
          puVar17[9] = puVar17[9] + -1;
          operator_delete(plVar15);
          break;
        }
      }
      plVar15 = (longlong *)*plVar15;
    } while (plVar15 != plVar23);
  }
LAB_1800c1c47:
  iVar6 = _Mtx_unlock(lVar16);
  if (iVar6 != 0) {
    std::_Throw_C_error(iVar6);
  }
  return;
}

