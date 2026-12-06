
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

longlong FUN_1800c0730(longlong param_1,undefined4 param_2,longlong param_3,int *param_4)

{
  longlong lVar1;
  undefined8 *puVar2;
  ulonglong uVar3;
  undefined1 auVar4 [16];
  undefined4 uVar5;
  undefined4 uVar6;
  undefined4 uVar7;
  longlong lVar8;
  char cVar9;
  int iVar10;
  uint uVar11;
  undefined1 *puVar12;
  undefined8 uVar13;
  longlong lVar14;
  longlong *plVar15;
  undefined8 *puVar16;
  ulonglong uVar17;
  ulonglong uVar18;
  undefined8 *puVar19;
  undefined8 *puVar20;
  undefined1 *puVar21;
  ulonglong uVar22;
  longlong lVar23;
  longlong lVar24;
  bool bVar25;
  undefined1 auStack_4d8 [32];
  undefined4 local_4b8;
  char *local_4b0;
  int *local_4a8;
  undefined8 *local_4a0;
  longlong *local_498;
  undefined8 local_490;
  longlong local_488;
  undefined1 local_480;
  undefined7 uStack_47f;
  ulonglong local_470;
  ulonglong local_468;
  char local_458 [1024];
  ulonglong local_58;
  
  local_490 = 0xfffffffffffffffe;
  local_58 = DAT_1802a6230 ^ (ulonglong)auStack_4d8;
  local_4a8 = param_4;
  if ((param_3 == 0) || (param_4 == (int *)0x0)) {
    cVar9 = FUN_18001dbc0(4);
    if (cVar9 != '\0') {
      uVar13 = FUN_18001db50();
      local_4b8 = 0x26b;
      FUN_180015b40(uVar13,4,"[%s@%d] pszVarParamNamem or pRunParamModulesList is null",
                    "CModuleParamBindingMgr::GetModuleIOBeSubjectByModulesRunParamList");
    }
    return 0xe0000001;
  }
  local_458[0] = '\0';
  memset(local_458 + 1,0,0x3ff);
  FUN_1800c2460(local_458,"%d_%s",param_2,param_3);
  lVar24 = 0;
  *param_4 = 0;
  lVar1 = param_1 + 0x38;
  local_488 = lVar1;
  iVar10 = _Mtx_lock(lVar1);
  if (iVar10 != 0) {
    std::_Throw_C_error(iVar10);
  }
  local_468 = 0xf;
  local_470 = 0;
  local_480 = 0;
  lVar14 = lVar24;
  if (local_458[0] != '\0') {
    lVar23 = -1;
    do {
      lVar8 = lVar23 + 1;
      lVar14 = lVar23 + 1;
      lVar23 = lVar23 + 1;
    } while (local_458[lVar8] != '\0');
  }
  FUN_180006300(&local_480,local_458,lVar14);
  local_498 = (longlong *)(param_1 + 0x40);
  puVar2 = (undefined8 *)*local_498;
  puVar21 = (undefined1 *)CONCAT71(uStack_47f,local_480);
  cVar9 = *(char *)((longlong)puVar2[1] + 0x19);
  puVar20 = puVar2;
  local_4a0 = puVar2;
  puVar19 = (undefined8 *)puVar2[1];
  uVar17 = local_470;
  uVar22 = local_468;
  while (cVar9 == '\0') {
    puVar16 = puVar19 + 4;
    puVar12 = &local_480;
    if (0xf < uVar22) {
      puVar12 = puVar21;
    }
    uVar3 = puVar19[6];
    if (0xf < (ulonglong)puVar19[7]) {
      puVar16 = (undefined8 *)*puVar16;
    }
    uVar18 = uVar17;
    if (uVar3 < uVar17) {
      uVar18 = uVar3;
    }
    uVar11 = 0;
    if (uVar18 != 0) {
      uVar11 = memcmp(puVar16,puVar12,uVar18);
      puVar21 = (undefined1 *)CONCAT71(uStack_47f,local_480);
      uVar17 = local_470;
      puVar20 = local_4a0;
      uVar22 = local_468;
    }
    if (uVar11 == 0) {
      if (uVar3 < uVar17) {
        uVar11 = 0xffffffff;
      }
      else {
        uVar11 = (uint)(uVar3 != uVar17);
      }
    }
    if ((int)uVar11 < 0) {
      puVar16 = (undefined8 *)puVar19[2];
      puVar19 = puVar20;
    }
    else {
      puVar16 = (undefined8 *)*puVar19;
      local_4a0 = puVar19;
    }
    puVar20 = puVar19;
    puVar19 = puVar16;
    param_4 = local_4a8;
    cVar9 = *(char *)((longlong)puVar16 + 0x19);
  }
  if (puVar20 != puVar2) {
    puVar19 = puVar20 + 4;
    uVar3 = puVar20[6];
    if (0xf < (ulonglong)puVar20[7]) {
      puVar19 = (undefined8 *)*puVar19;
    }
    puVar12 = &local_480;
    if (0xf < uVar22) {
      puVar12 = puVar21;
    }
    uVar18 = uVar3;
    if (uVar17 < uVar3) {
      uVar18 = uVar17;
    }
    if (uVar18 == 0) {
      uVar11 = 0;
    }
    else {
      uVar11 = memcmp(puVar12,puVar19,uVar18);
      puVar21 = (undefined1 *)CONCAT71(uStack_47f,local_480);
      uVar17 = local_470;
      puVar20 = local_4a0;
      uVar22 = local_468;
    }
    if (uVar11 == 0) {
      if (uVar17 < uVar3) {
        uVar11 = 0xffffffff;
      }
      else {
        uVar11 = (uint)(uVar17 != uVar3);
      }
    }
    local_4a8 = (int *)puVar20;
    if (-1 < (int)uVar11) goto LAB_1800c095a;
  }
  local_4a8 = (int *)puVar2;
LAB_1800c095a:
  bVar25 = local_4a8 == (int *)puVar2;
  if (0xf < uVar22) {
    operator_delete(puVar21);
  }
  if (bVar25) {
    cVar9 = FUN_18001dbc0(4);
    if (cVar9 != '\0') {
      uVar13 = FUN_18001db50();
      local_4b0 = local_458;
      local_4b8 = 0x276;
      FUN_180015b40(uVar13,4,"[%s@%d] find key %s failed",
                    "CModuleParamBindingMgr::GetModuleIOBeSubjectByModulesRunParamList");
    }
  }
  else {
    local_468 = 0xf;
    local_470 = 0;
    local_480 = 0;
    lVar14 = lVar24;
    if (local_458[0] != '\0') {
      lVar23 = -1;
      do {
        lVar8 = lVar23 + 1;
        lVar14 = lVar23 + 1;
        lVar23 = lVar23 + 1;
      } while (local_458[lVar8] != '\0');
    }
    FUN_180006300(&local_480,local_458,lVar14);
    plVar15 = local_498;
    lVar14 = FUN_1800c1da0(local_498,&local_480);
    *param_4 = (int)*(undefined8 *)(lVar14 + 8);
    if (0xf < local_468) {
      operator_delete((void *)CONCAT71(uStack_47f,local_480));
    }
    auVar4._8_8_ = 0;
    auVar4._0_8_ = (longlong)*param_4;
    uVar13 = SUB168(ZEXT816(0xc4) * auVar4,0);
    if (SUB168(ZEXT816(0xc4) * auVar4,8) != 0) {
      uVar13 = 0xffffffffffffffff;
    }
    lVar14 = thunk_FUN_1801e90b0(uVar13,&DAT_1802b1a11);
    *(longlong *)(param_4 + 2) = lVar14;
    if (lVar14 == 0) {
      cVar9 = FUN_18001dbc0(4);
      if (cVar9 != '\0') {
        uVar13 = FUN_18001db50();
        local_4b0 = (char *)CONCAT44(local_4b0._4_4_,*param_4);
        local_4b8 = 0x27e;
        FUN_180015b40(uVar13,4,"[%s@%d] new MODULE_PARAM object failed, num[%d]",
                      "CModuleParamBindingMgr::GetModuleIOBeSubjectByModulesRunParamList");
      }
      lVar24 = 0xe0000002;
    }
    else {
      local_468 = 0xf;
      local_470 = 0;
      local_480 = 0;
      lVar14 = -1;
      lVar23 = lVar24;
      cVar9 = local_458[0];
      while (cVar9 != '\0') {
        lVar23 = lVar14 + 1;
        cVar9 = local_458[lVar14 + 1];
        lVar14 = lVar23;
      }
      FUN_180006300(&local_480,local_458,lVar23);
      plVar15 = (longlong *)FUN_1800c1da0(plVar15,&local_480);
      if (0xf < local_468) {
        operator_delete((void *)CONCAT71(uStack_47f,local_480));
      }
      local_468 = 0xf;
      local_470 = 0;
      local_480 = 0;
      puVar2 = (undefined8 *)*plVar15;
      lVar14 = lVar24;
      for (puVar20 = (undefined8 *)*puVar2; lVar24 = 0, puVar20 != puVar2;
          puVar20 = (undefined8 *)*puVar20) {
        puVar19 = (undefined8 *)(*(longlong *)(param_4 + 2) + lVar14);
        lVar14 = lVar14 + 0xc4;
        uVar13 = puVar20[3];
        *puVar19 = puVar20[2];
        puVar19[1] = uVar13;
        uVar13 = puVar20[5];
        puVar19[2] = puVar20[4];
        puVar19[3] = uVar13;
        uVar13 = puVar20[7];
        puVar19[4] = puVar20[6];
        puVar19[5] = uVar13;
        uVar13 = puVar20[9];
        puVar19[6] = puVar20[8];
        puVar19[7] = uVar13;
        uVar13 = puVar20[0xb];
        puVar19[8] = puVar20[10];
        puVar19[9] = uVar13;
        uVar13 = puVar20[0xd];
        puVar19[10] = puVar20[0xc];
        puVar19[0xb] = uVar13;
        uVar13 = puVar20[0xf];
        puVar19[0xc] = puVar20[0xe];
        puVar19[0xd] = uVar13;
        uVar13 = puVar20[0x11];
        puVar19[0xe] = puVar20[0x10];
        puVar19[0xf] = uVar13;
        uVar13 = puVar20[0x13];
        puVar19[0x10] = puVar20[0x12];
        puVar19[0x11] = uVar13;
        uVar13 = puVar20[0x15];
        puVar19[0x12] = puVar20[0x14];
        puVar19[0x13] = uVar13;
        uVar5 = *(undefined4 *)((longlong)puVar20 + 0xb4);
        uVar6 = *(undefined4 *)(puVar20 + 0x17);
        uVar7 = *(undefined4 *)((longlong)puVar20 + 0xbc);
        *(undefined4 *)(puVar19 + 0x14) = *(undefined4 *)(puVar20 + 0x16);
        *(undefined4 *)((longlong)puVar19 + 0xa4) = uVar5;
        *(undefined4 *)(puVar19 + 0x15) = uVar6;
        *(undefined4 *)((longlong)puVar19 + 0xac) = uVar7;
        uVar13 = puVar20[0x19];
        puVar19[0x16] = puVar20[0x18];
        puVar19[0x17] = uVar13;
        *(undefined4 *)(puVar19 + 0x18) = *(undefined4 *)(puVar20 + 0x1a);
      }
    }
  }
  iVar10 = _Mtx_unlock(lVar1);
  if (iVar10 != 0) {
    std::_Throw_C_error(iVar10);
  }
  return lVar24;
}

