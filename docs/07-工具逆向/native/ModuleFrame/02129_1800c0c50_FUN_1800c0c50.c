
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1800c0c50(longlong param_1,undefined4 param_2,longlong param_3)

{
  longlong *plVar1;
  undefined8 *puVar2;
  ulonglong uVar3;
  longlong *plVar4;
  longlong *plVar5;
  longlong lVar6;
  longlong *plVar7;
  ulonglong uVar8;
  longlong *plVar9;
  char cVar10;
  int iVar11;
  uint uVar12;
  uint uVar13;
  undefined8 uVar14;
  undefined8 *puVar15;
  undefined1 *puVar16;
  undefined8 *puVar17;
  longlong lVar18;
  longlong lVar19;
  ulonglong uVar20;
  undefined8 *puVar21;
  undefined1 *puVar22;
  ulonglong uVar23;
  longlong lVar24;
  bool bVar25;
  undefined1 auStack_4c8 [32];
  undefined4 local_4a8;
  longlong *local_498;
  undefined8 *local_490;
  longlong *local_488;
  longlong *local_480;
  undefined8 local_478;
  undefined1 local_470;
  undefined7 uStack_46f;
  ulonglong local_460;
  ulonglong local_458;
  char local_448 [1024];
  ulonglong local_48;
  
  local_478 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_4c8;
  if (param_3 == 0) {
    cVar10 = FUN_18001dbc0(4);
    if (cVar10 != '\0') {
      uVar14 = FUN_18001db50();
      local_4a8 = 0x290;
      FUN_180015b40(uVar14,4,"[%s@%d] pszVarParamNamem is null",
                    "CModuleParamBindingMgr::DelModuleIOBeSubectByRunParamRelation");
    }
    return 0xe0000001;
  }
  local_448[0] = '\0';
  memset(local_448 + 1,0,0x3ff);
  FUN_1800c2460(local_448,"%d_%s",param_2,param_3);
  plVar1 = (longlong *)(param_1 + 0x38);
  local_488 = plVar1;
  iVar11 = _Mtx_lock(plVar1);
  if (iVar11 != 0) {
    std::_Throw_C_error(iVar11);
  }
  local_458 = 0xf;
  lVar24 = 0;
  local_460 = 0;
  local_470 = 0;
  uVar13 = 0;
  lVar19 = lVar24;
  if (local_448[0] != '\0') {
    lVar18 = -1;
    do {
      lVar6 = lVar18 + 1;
      lVar19 = lVar18 + 1;
      lVar18 = lVar18 + 1;
    } while (local_448[lVar6] != '\0');
  }
  FUN_180006300(&local_470,local_448,lVar19);
  uVar8 = local_460;
  puVar2 = *(undefined8 **)(param_1 + 0x40);
  puVar22 = (undefined1 *)CONCAT71(uStack_46f,local_470);
  cVar10 = *(char *)((longlong)puVar2[1] + 0x19);
  plVar7 = (longlong *)(param_1 + 0x40);
  puVar21 = puVar2;
  local_490 = puVar2;
  puVar17 = (undefined8 *)puVar2[1];
  uVar23 = local_458;
  while (local_498 = plVar7, cVar10 == '\0') {
    puVar15 = puVar17 + 4;
    puVar16 = &local_470;
    if (0xf < uVar23) {
      puVar16 = puVar22;
    }
    uVar3 = puVar17[6];
    if (0xf < (ulonglong)puVar17[7]) {
      puVar15 = (undefined8 *)*puVar15;
    }
    uVar20 = uVar8;
    if (uVar3 < uVar8) {
      uVar20 = uVar3;
    }
    uVar12 = uVar13;
    if (uVar20 != 0) {
      uVar12 = memcmp(puVar15,puVar16,uVar20);
      puVar22 = (undefined1 *)CONCAT71(uStack_46f,local_470);
      puVar21 = local_490;
      uVar23 = local_458;
    }
    if (uVar12 == 0) {
      if (uVar3 < uVar8) {
        uVar12 = 0xffffffff;
      }
      else {
        uVar12 = (uint)(uVar3 != uVar8);
      }
    }
    if ((int)uVar12 < 0) {
      puVar15 = (undefined8 *)puVar17[2];
      puVar17 = puVar21;
    }
    else {
      puVar15 = (undefined8 *)*puVar17;
      local_490 = puVar17;
    }
    plVar7 = local_498;
    puVar21 = puVar17;
    puVar17 = puVar15;
    cVar10 = *(char *)((longlong)puVar15 + 0x19);
  }
  if (puVar21 != puVar2) {
    puVar17 = puVar21 + 4;
    uVar3 = puVar21[6];
    if (0xf < (ulonglong)puVar21[7]) {
      puVar17 = (undefined8 *)*puVar17;
    }
    puVar16 = &local_470;
    if (0xf < uVar23) {
      puVar16 = puVar22;
    }
    uVar20 = uVar3;
    if (uVar8 < uVar3) {
      uVar20 = uVar8;
    }
    if (uVar20 != 0) {
      uVar13 = memcmp(puVar16,puVar17,uVar20);
      puVar22 = (undefined1 *)CONCAT71(uStack_46f,local_470);
      puVar21 = local_490;
      uVar23 = local_458;
    }
    if (uVar13 == 0) {
      if (uVar8 < uVar3) {
        uVar13 = 0xffffffff;
      }
      else {
        uVar13 = (uint)(uVar8 != uVar3);
      }
    }
    local_498 = puVar21;
    if (-1 < (int)uVar13) goto LAB_1800c0e95;
  }
  local_498 = puVar2;
LAB_1800c0e95:
  bVar25 = local_498 != puVar2;
  if (0xf < uVar23) {
    operator_delete(puVar22);
  }
  if (bVar25) {
    local_458 = 0xf;
    local_460 = 0;
    local_470 = 0;
    if (local_448[0] != '\0') {
      lVar19 = -1;
      do {
        lVar24 = lVar19 + 1;
        lVar18 = lVar19 + 1;
        lVar19 = lVar24;
      } while (local_448[lVar18] != '\0');
    }
    FUN_180006300(&local_470,local_448,lVar24);
    FUN_18007e780(plVar7,&local_488,&local_470);
    plVar5 = local_488;
    while (plVar5 != local_480) {
      if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
        plVar4 = (longlong *)plVar5[2];
        if (*(char *)((longlong)plVar4 + 0x19) == '\0') {
          cVar10 = *(char *)(*plVar4 + 0x19);
          plVar5 = plVar4;
          plVar4 = (longlong *)*plVar4;
          while (cVar10 == '\0') {
            cVar10 = *(char *)(*plVar4 + 0x19);
            plVar5 = plVar4;
            plVar4 = (longlong *)*plVar4;
          }
        }
        else {
          cVar10 = *(char *)(plVar5[1] + 0x19);
          plVar9 = (longlong *)plVar5[1];
          plVar4 = plVar5;
          while ((plVar5 = plVar9, cVar10 == '\0' && (plVar4 == (longlong *)plVar5[2]))) {
            cVar10 = *(char *)(plVar5[1] + 0x19);
            plVar9 = (longlong *)plVar5[1];
            plVar4 = plVar5;
          }
        }
      }
    }
    FUN_1800c1ea0(plVar7,&local_488);
    if (0xf < local_458) {
      operator_delete((void *)CONCAT71(uStack_46f,local_470));
    }
  }
  iVar11 = _Mtx_unlock(plVar1);
  if (iVar11 != 0) {
    std::_Throw_C_error(iVar11);
  }
  return 0;
}

