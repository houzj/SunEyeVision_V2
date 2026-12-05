
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1800c0fe0(longlong param_1,undefined4 *param_2,int *param_3)

{
  char cVar1;
  char cVar2;
  ulonglong uVar3;
  longlong *plVar4;
  code *pcVar5;
  longlong lVar6;
  int iVar7;
  uint uVar8;
  uint uVar9;
  longlong *plVar10;
  longlong lVar11;
  undefined8 uVar12;
  undefined8 *puVar13;
  undefined8 *puVar14;
  undefined8 *puVar15;
  undefined8 *puVar16;
  char *pcVar17;
  undefined8 *puVar18;
  undefined8 *puVar19;
  longlong lVar20;
  longlong lVar21;
  longlong lVar22;
  ulonglong uVar23;
  ulonglong uVar24;
  ulonglong uVar25;
  undefined1 auStack_4c8 [32];
  longlong local_4a8;
  undefined8 *local_498;
  int *local_490;
  undefined8 *local_488;
  longlong local_480;
  undefined8 local_478;
  undefined8 local_470 [2];
  ulonglong local_460;
  ulonglong local_458;
  char local_448 [1024];
  ulonglong local_48;
  
  local_478 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_4c8;
  local_448[0] = '\0';
  local_490 = param_3;
  memset(local_448 + 1,0,0x3ff);
  FUN_1800c2460(local_448,"%d_%s",*param_2,param_2 + 1);
  lVar20 = param_1 + 0x38;
  local_480 = lVar20;
  iVar7 = _Mtx_lock(lVar20);
  if (iVar7 != 0) {
    std::_Throw_C_error(iVar7);
  }
  local_458 = 0xf;
  lVar21 = 0;
  local_460 = 0;
  local_470[0]._0_1_ = 0;
  uVar9 = 0;
  if (local_448[0] != '\0') {
    lVar11 = -1;
    do {
      lVar22 = lVar11 + 1;
      lVar11 = lVar11 + 1;
    } while (local_448[lVar22] != '\0');
  }
  FUN_180006300(local_470,local_448);
  uVar3 = local_460;
  local_488 = (undefined8 *)(param_1 + 0x40);
  puVar19 = *(undefined8 **)(param_1 + 0x40);
  puVar13 = (undefined8 *)CONCAT71(local_470[0]._1_7_,(undefined1)local_470[0]);
  cVar1 = *(char *)((longlong)puVar19[1] + 0x19);
  puVar16 = puVar19;
  puVar15 = (undefined8 *)puVar19[1];
  uVar25 = local_458;
  while (cVar1 == '\0') {
    puVar14 = puVar15 + 4;
    puVar18 = local_470;
    if (0xf < uVar25) {
      puVar18 = puVar13;
    }
    uVar24 = puVar15[6];
    if (0xf < (ulonglong)puVar15[7]) {
      puVar14 = (undefined8 *)*puVar14;
    }
    uVar23 = uVar3;
    if (uVar24 < uVar3) {
      uVar23 = uVar24;
    }
    uVar8 = uVar9;
    if (uVar23 != 0) {
      uVar8 = memcmp(puVar14,puVar18,uVar23);
      puVar13 = (undefined8 *)CONCAT71(local_470[0]._1_7_,(undefined1)local_470[0]);
      uVar25 = local_458;
    }
    if (uVar8 == 0) {
      if (uVar24 < uVar3) {
        uVar8 = 0xffffffff;
      }
      else {
        uVar8 = (uint)(uVar24 != uVar3);
      }
    }
    if ((int)uVar8 < 0) {
      puVar14 = (undefined8 *)puVar15[2];
      puVar15 = puVar16;
    }
    else {
      puVar14 = (undefined8 *)*puVar15;
    }
    puVar16 = puVar15;
    puVar15 = puVar14;
    cVar1 = *(char *)((longlong)puVar14 + 0x19);
  }
  if (puVar16 == puVar19) {
LAB_1800c11bd:
    local_498 = puVar19;
  }
  else {
    puVar15 = puVar16 + 4;
    uVar24 = puVar16[6];
    if (0xf < (ulonglong)puVar16[7]) {
      puVar15 = (undefined8 *)*puVar15;
    }
    puVar14 = local_470;
    if (0xf < uVar25) {
      puVar14 = puVar13;
    }
    uVar23 = uVar24;
    if (uVar3 < uVar24) {
      uVar23 = uVar3;
    }
    uVar8 = uVar9;
    if (uVar23 != 0) {
      uVar8 = memcmp(puVar14,puVar15,uVar23);
      puVar13 = (undefined8 *)CONCAT71(local_470[0]._1_7_,(undefined1)local_470[0]);
      uVar25 = local_458;
    }
    if (uVar8 == 0) {
      if (uVar3 < uVar24) {
        uVar8 = 0xffffffff;
      }
      else {
        uVar8 = (uint)(uVar3 != uVar24);
      }
    }
    local_498 = puVar16;
    if ((int)uVar8 < 0) goto LAB_1800c11bd;
  }
  puVar19 = local_498;
  if (0xf < uVar25) {
    operator_delete(puVar13);
  }
  puVar13 = local_488;
  local_458 = 0xf;
  local_460 = 0;
  local_470[0]._0_1_ = 0;
  if (puVar19 != (undefined8 *)*local_488) {
    lVar11 = lVar21;
    if (local_448[0] != '\0') {
      lVar22 = -1;
      do {
        lVar6 = lVar22 + 1;
        lVar11 = lVar22 + 1;
        lVar22 = lVar22 + 1;
      } while (local_448[lVar6] != '\0');
    }
    FUN_180006300(local_470,local_448,lVar11);
    uVar3 = local_458;
    uVar25 = local_460;
    puVar19 = (undefined8 *)*puVar13;
    uVar9 = 0;
    local_498 = puVar19;
    if (*(char *)((longlong)puVar19[1] + 0x19) == '\0') {
      puVar15 = (undefined8 *)CONCAT71(local_470[0]._1_7_,(undefined1)local_470[0]);
      puVar14 = puVar19;
      puVar16 = (undefined8 *)puVar19[1];
      do {
        puVar19 = puVar16;
        puVar13 = puVar19 + 4;
        puVar16 = local_470;
        if (0xf < uVar3) {
          puVar16 = puVar15;
        }
        uVar24 = puVar19[6];
        if (0xf < (ulonglong)puVar19[7]) {
          puVar13 = (undefined8 *)*puVar13;
        }
        uVar23 = uVar25;
        if (uVar24 < uVar25) {
          uVar23 = uVar24;
        }
        uVar8 = uVar9;
        if (uVar23 != 0) {
          uVar8 = memcmp(puVar13,puVar16,uVar23);
        }
        if (uVar8 == 0) {
          if (uVar24 < uVar25) {
            uVar8 = 0xffffffff;
          }
          else {
            uVar8 = (uint)(uVar24 != uVar25);
          }
        }
        if ((int)uVar8 < 0) {
          puVar16 = (undefined8 *)puVar19[2];
          puVar19 = puVar14;
        }
        else {
          puVar16 = (undefined8 *)*puVar19;
        }
        puVar14 = puVar19;
        lVar20 = local_480;
        puVar13 = local_488;
      } while (*(char *)((longlong)puVar16 + 0x19) == '\0');
    }
    if (puVar19 == local_498) {
LAB_1800c149b:
      local_498 = local_470;
      local_4a8 = FUN_1800c2490(puVar13);
      FUN_1800c2530(puVar13,&local_498,puVar19,local_4a8 + 0x20);
      puVar15 = (undefined8 *)CONCAT71(local_470[0]._1_7_,(undefined1)local_470[0]);
      puVar19 = local_498;
    }
    else {
      puVar16 = puVar19 + 4;
      uVar3 = puVar19[6];
      if (0xf < (ulonglong)puVar19[7]) {
        puVar16 = (undefined8 *)*puVar16;
      }
      puVar15 = (undefined8 *)CONCAT71(local_470[0]._1_7_,(undefined1)local_470[0]);
      puVar14 = local_470;
      if (0xf < local_458) {
        puVar14 = puVar15;
      }
      uVar24 = uVar3;
      if (uVar25 < uVar3) {
        uVar24 = uVar25;
      }
      uVar8 = uVar9;
      if (uVar24 != 0) {
        uVar8 = memcmp(puVar14,puVar16,uVar24);
      }
      if (uVar8 == 0) {
        if (uVar25 < uVar3) {
          uVar8 = 0xffffffff;
        }
        else {
          uVar8 = (uint)(uVar25 != uVar3);
        }
      }
      if ((int)uVar8 < 0) goto LAB_1800c149b;
    }
    if (0xf < local_458) {
      operator_delete(puVar15);
    }
    local_458 = 0xf;
    local_460 = 0;
    local_470[0]._0_1_ = 0;
    plVar4 = (longlong *)puVar19[8];
    plVar10 = (longlong *)*plVar4;
    if (plVar10 != plVar4) {
      do {
        if ((int)plVar10[2] == *local_490) {
          pcVar17 = (char *)((longlong)plVar10 + 0x14);
          lVar11 = 4 - (longlong)pcVar17;
          do {
            cVar1 = *pcVar17;
            cVar2 = pcVar17[(longlong)local_490 + lVar11];
            if (cVar1 != cVar2) break;
            pcVar17 = pcVar17 + 1;
          } while (cVar2 != '\0');
          if (cVar1 == cVar2) goto LAB_1800c1719;
        }
        plVar10 = (longlong *)*plVar10;
      } while (plVar10 != plVar4);
    }
    local_458 = 0xf;
    local_460 = 0;
    local_470[0]._0_1_ = 0;
    if (local_448[0] != '\0') {
      lVar11 = -1;
      do {
        lVar21 = lVar11 + 1;
        lVar22 = lVar11 + 1;
        lVar11 = lVar21;
      } while (local_448[lVar22] != '\0');
    }
    FUN_180006300(local_470,local_448,lVar21);
    uVar25 = local_460;
    puVar19 = (undefined8 *)*puVar13;
    puVar16 = (undefined8 *)CONCAT71(local_470[0]._1_7_,(undefined1)local_470[0]);
    cVar1 = *(char *)((longlong)puVar19[1] + 0x19);
    puVar15 = puVar19;
    puVar14 = (undefined8 *)puVar19[1];
    while (cVar1 == '\0') {
      puVar13 = puVar14 + 4;
      puVar18 = local_470;
      if (0xf < local_458) {
        puVar18 = puVar16;
      }
      uVar3 = puVar14[6];
      if (0xf < (ulonglong)puVar14[7]) {
        puVar13 = (undefined8 *)*puVar13;
      }
      uVar24 = uVar25;
      if (uVar3 < uVar25) {
        uVar24 = uVar3;
      }
      uVar8 = uVar9;
      if (uVar24 != 0) {
        uVar8 = memcmp(puVar13,puVar18,uVar24);
      }
      if (uVar8 == 0) {
        if (uVar3 < uVar25) {
          uVar8 = 0xffffffff;
        }
        else {
          uVar8 = (uint)(uVar3 != uVar25);
        }
      }
      if ((int)uVar8 < 0) {
        puVar13 = (undefined8 *)puVar14[2];
        puVar14 = puVar15;
      }
      else {
        puVar13 = (undefined8 *)*puVar14;
      }
      puVar16 = (undefined8 *)CONCAT71(local_470[0]._1_7_,(undefined1)local_470[0]);
      cVar1 = *(char *)((longlong)puVar13 + 0x19);
      puVar15 = puVar14;
      puVar14 = puVar13;
      puVar13 = local_488;
    }
    if (puVar15 == puVar19) {
LAB_1800c1681:
      local_498 = local_470;
      local_4a8 = FUN_1800c2490(puVar13);
      FUN_1800c2530(puVar13,&local_498,puVar15,local_4a8 + 0x20);
      puVar15 = local_498;
    }
    else {
      puVar19 = puVar15 + 4;
      uVar3 = puVar15[6];
      if (0xf < (ulonglong)puVar15[7]) {
        puVar19 = (undefined8 *)*puVar19;
      }
      puVar14 = local_470;
      if (0xf < local_458) {
        puVar14 = puVar16;
      }
      uVar24 = uVar3;
      if (uVar25 < uVar3) {
        uVar24 = uVar25;
      }
      if (uVar24 != 0) {
        uVar9 = memcmp(puVar14,puVar19,uVar24);
      }
      if (uVar9 == 0) {
        if (uVar25 < uVar3) {
          uVar9 = 0xffffffff;
        }
        else {
          uVar9 = (uint)(uVar25 != uVar3);
        }
      }
      if ((int)uVar9 < 0) goto LAB_1800c1681;
    }
    lVar21 = puVar15[8];
    lVar11 = FUN_1800c27e0();
    if (puVar15[9] == 0x12f684bda12f683) {
      std::_Xlength_error("list<T> too long");
      pcVar5 = (code *)swi(3);
      uVar12 = (*pcVar5)();
      return uVar12;
    }
    puVar15[9] = puVar15[9] + 1;
    *(longlong *)(lVar21 + 8) = lVar11;
    **(longlong **)(lVar11 + 8) = lVar11;
    goto LAB_1800c1705;
  }
  if (local_448[0] != '\0') {
    lVar11 = -1;
    do {
      lVar21 = lVar11 + 1;
      lVar22 = lVar11 + 1;
      lVar11 = lVar21;
    } while (local_448[lVar22] != '\0');
  }
  FUN_180006300(local_470,local_448,lVar21);
  uVar25 = local_460;
  puVar19 = (undefined8 *)*puVar13;
  puVar16 = (undefined8 *)CONCAT71(local_470[0]._1_7_,(undefined1)local_470[0]);
  cVar1 = *(char *)((longlong)puVar19[1] + 0x19);
  puVar15 = puVar19;
  puVar14 = (undefined8 *)puVar19[1];
  while (cVar1 == '\0') {
    puVar13 = puVar14 + 4;
    puVar18 = local_470;
    if (0xf < local_458) {
      puVar18 = puVar16;
    }
    uVar3 = puVar14[6];
    if (0xf < (ulonglong)puVar14[7]) {
      puVar13 = (undefined8 *)*puVar13;
    }
    uVar24 = uVar25;
    if (uVar3 < uVar25) {
      uVar24 = uVar3;
    }
    uVar8 = uVar9;
    if (uVar24 != 0) {
      uVar8 = memcmp(puVar13,puVar18,uVar24);
    }
    if (uVar8 == 0) {
      if (uVar3 < uVar25) {
        uVar8 = 0xffffffff;
      }
      else {
        uVar8 = (uint)(uVar3 != uVar25);
      }
    }
    if ((int)uVar8 < 0) {
      puVar13 = (undefined8 *)puVar14[2];
      puVar14 = puVar15;
    }
    else {
      puVar13 = (undefined8 *)*puVar14;
    }
    puVar16 = (undefined8 *)CONCAT71(local_470[0]._1_7_,(undefined1)local_470[0]);
    cVar1 = *(char *)((longlong)puVar13 + 0x19);
    puVar15 = puVar14;
    puVar14 = puVar13;
    puVar13 = local_488;
  }
  if (puVar15 == puVar19) {
LAB_1800c1321:
    local_498 = local_470;
    local_4a8 = FUN_1800c2490(puVar13);
    FUN_1800c2530(puVar13,&local_498,puVar15,local_4a8 + 0x20);
    puVar15 = local_498;
  }
  else {
    puVar19 = puVar15 + 4;
    uVar3 = puVar15[6];
    if (0xf < (ulonglong)puVar15[7]) {
      puVar19 = (undefined8 *)*puVar19;
    }
    puVar14 = local_470;
    if (0xf < local_458) {
      puVar14 = puVar16;
    }
    uVar24 = uVar3;
    if (uVar25 < uVar3) {
      uVar24 = uVar25;
    }
    if (uVar24 != 0) {
      uVar9 = memcmp(puVar14,puVar19,uVar24);
    }
    if (uVar9 == 0) {
      if (uVar25 < uVar3) {
        uVar9 = 0xffffffff;
      }
      else {
        uVar9 = (uint)(uVar25 != uVar3);
      }
    }
    if ((int)uVar9 < 0) goto LAB_1800c1321;
  }
  FUN_1800c1e30(puVar15 + 8,local_490);
LAB_1800c1705:
  if (0xf < local_458) {
    operator_delete((void *)CONCAT71(local_470[0]._1_7_,(undefined1)local_470[0]));
  }
LAB_1800c1719:
  iVar7 = _Mtx_unlock(lVar20);
  if (iVar7 != 0) {
    std::_Throw_C_error(iVar7);
  }
  return 0;
}

