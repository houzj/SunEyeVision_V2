
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_1800ef1c0(longlong param_1,undefined4 param_2,char *param_3,int param_4,
                       longlong param_5,ulonglong param_6,char *param_7,ulonglong *param_8)

{
  ulonglong *puVar1;
  int *piVar2;
  char cVar3;
  ulonglong uVar4;
  char **ppcVar5;
  char **ppcVar6;
  char *pcVar7;
  char cVar8;
  int iVar9;
  uint uVar10;
  uint uVar11;
  longlong *plVar12;
  char *pcVar13;
  ulonglong uVar14;
  undefined8 uVar15;
  longlong *_Buf1;
  ulonglong uVar16;
  undefined8 *puVar17;
  undefined8 *puVar18;
  undefined8 *puVar19;
  longlong *plVar20;
  longlong lVar21;
  ulonglong uVar22;
  ulonglong uVar24;
  undefined1 auStack_178 [32];
  longlong local_158;
  undefined4 local_150;
  ulonglong local_148;
  longlong local_140;
  char *local_138;
  char *local_128;
  longlong *plStack_120;
  undefined4 local_118 [2];
  char *local_110;
  longlong *plStack_108;
  ulonglong local_100;
  char *local_f8;
  longlong *local_f0;
  undefined8 *local_e8;
  int local_e0;
  ulonglong *local_d8;
  longlong local_d0;
  longlong local_c8;
  longlong *local_b8;
  longlong *local_a8;
  undefined1 local_a0 [16];
  undefined8 local_90;
  undefined8 local_88;
  undefined8 local_80;
  undefined1 local_78;
  undefined7 uStack_77;
  ulonglong local_68;
  ulonglong local_60;
  ulonglong local_58;
  ulonglong uVar23;
  
  local_80 = 0xfffffffffffffffe;
  local_58 = DAT_1802a6230 ^ (ulonglong)auStack_178;
  local_d0 = param_5;
  local_100 = param_6;
  local_f8 = param_7;
  local_d8 = param_8;
  if ((param_3 == (char *)0x0) || (param_5 == 0)) {
    return 0xe0000001;
  }
  local_c8 = param_1 + 400;
  local_118[0] = param_2;
  local_e0 = param_4;
  iVar9 = _Mtx_lock();
  if (iVar9 != 0) {
    std::_Throw_C_error(iVar9);
  }
  local_60 = 0xf;
  uVar23 = 0;
  uVar22 = 0;
  local_68 = 0;
  local_78 = 0;
  uVar11 = 0;
  uVar14 = uVar23;
  if (*param_3 != '\0') {
    uVar14 = 0xffffffffffffffff;
    do {
      uVar14 = uVar14 + 1;
    } while (param_3[uVar14] != '\0');
  }
  FUN_180006300(&local_78,param_3,uVar14);
  plVar12 = (longlong *)FUN_1800f0b30(param_1 + 0x88,local_118);
  uVar4 = local_60;
  uVar14 = local_68;
  local_e8 = (undefined8 *)*plVar12;
  cVar8 = *(char *)((longlong)local_e8[1] + 0x19);
  puVar18 = local_e8;
  puVar17 = (undefined8 *)local_e8[1];
  while (local_f0 = plVar12, cVar8 == '\0') {
    puVar19 = puVar17 + 4;
    plVar12 = (longlong *)&local_78;
    if (0xf < uVar4) {
      plVar12 = (longlong *)CONCAT71(uStack_77,local_78);
    }
    uVar16 = puVar17[6];
    if (0xf < (ulonglong)puVar17[7]) {
      puVar19 = (undefined8 *)*puVar19;
    }
    uVar24 = uVar14;
    if (uVar16 < uVar14) {
      uVar24 = uVar16;
    }
    uVar10 = uVar11;
    if (uVar24 != 0) {
      uVar10 = memcmp(puVar19,plVar12,uVar24);
    }
    if (uVar10 == 0) {
      if (uVar16 < uVar14) {
        uVar10 = 0xffffffff;
      }
      else {
        uVar10 = (uint)(uVar16 != uVar14);
      }
    }
    if ((int)uVar10 < 0) {
      puVar19 = (undefined8 *)puVar17[2];
      puVar17 = puVar18;
    }
    else {
      puVar19 = (undefined8 *)*puVar17;
    }
    puVar18 = puVar17;
    puVar17 = puVar19;
    plVar12 = local_f0;
    cVar8 = *(char *)((longlong)puVar19 + 0x19);
  }
  if (puVar18 == local_e8) {
LAB_1800ef39f:
    local_f0 = (longlong *)&local_78;
    local_158 = FUN_1800f22a0(plVar12);
    FUN_1800f25c0(plVar12,&local_e8,puVar18,local_158 + 0x20);
    plVar20 = (longlong *)CONCAT71(uStack_77,local_78);
    puVar18 = local_e8;
  }
  else {
    puVar17 = puVar18 + 4;
    uVar4 = puVar18[6];
    if (0xf < (ulonglong)puVar18[7]) {
      puVar17 = (undefined8 *)*puVar17;
    }
    plVar20 = (longlong *)CONCAT71(uStack_77,local_78);
    _Buf1 = (longlong *)&local_78;
    if (0xf < local_60) {
      _Buf1 = plVar20;
    }
    uVar16 = uVar4;
    if (uVar14 < uVar4) {
      uVar16 = uVar14;
    }
    if (uVar16 != 0) {
      uVar11 = memcmp(_Buf1,puVar17,uVar16);
    }
    if (uVar11 == 0) {
      if (uVar14 < uVar4) {
        uVar11 = 0xffffffff;
      }
      else {
        uVar11 = (uint)(uVar14 != uVar4);
      }
    }
    if ((int)uVar11 < 0) goto LAB_1800ef39f;
  }
  puVar1 = puVar18 + 8;
  if (0xf < local_60) {
    operator_delete(plVar20);
  }
  pcVar7 = local_f8;
  uVar4 = local_100;
  local_60 = 0xf;
  local_68 = 0;
  local_78 = 0;
  local_128 = (char *)0x0;
  plStack_120 = (longlong *)0x0;
  uVar14 = *puVar1;
  uVar16 = (longlong)(puVar18[9] - uVar14) >> 4;
  uVar24 = (ulonglong)local_e0;
  if (uVar24 < uVar16) {
    plStack_120 = *(longlong **)(uVar14 + 8 + uVar24 * 0x10);
    local_128 = *(char **)(uVar14 + uVar24 * 0x10);
    if (plStack_120 != (longlong *)0x0) {
      LOCK();
      *(int *)(plStack_120 + 1) = (int)plStack_120[1] + 1;
      UNLOCK();
    }
LAB_1800ef45c:
    pcVar13 = local_128;
    if (0xf < *(ulonglong *)(local_128 + 0x18)) {
      pcVar13 = *(char **)local_128;
    }
    lVar21 = (longlong)local_f8 - (longlong)pcVar13;
    do {
      cVar8 = *pcVar13;
      cVar3 = pcVar13[lVar21];
      if (cVar8 != cVar3) break;
      pcVar13 = pcVar13 + 1;
    } while (cVar3 != '\0');
    if (cVar8 == cVar3) {
      uVar14 = uVar23;
      if (*(longlong *)(local_128 + 0x28) != 0) {
        uVar14 = *(longlong *)(local_128 + 0x28) - 0x80;
      }
      if (local_100 <= uVar14) {
        uVar14 = uVar23;
        if (*(longlong *)(local_128 + 0x30) != 0) {
          uVar14 = *(longlong *)(local_128 + 0x30) + 0x80;
        }
        *local_d8 = uVar14;
        *(ulonglong *)(local_128 + 0x38) = local_100;
        uVar22 = uVar23;
        goto LAB_1800ef726;
      }
    }
  }
  else {
    iVar9 = -0x1fffffec;
    if ((int)uVar16 == 0) {
      iVar9 = -0x1ffffcec;
    }
    if (iVar9 == 0) goto LAB_1800ef45c;
  }
  pcVar13 = (char *)FUN_1801e90b0(0x40,&DAT_1802b1a11);
  uVar14 = uVar23;
  local_f8 = pcVar13;
  if (pcVar13 != (char *)0x0) {
    local_88 = 0xf;
    local_90 = 0;
    local_a0[0] = 0;
    if (*pcVar7 != '\0') {
      uVar14 = 0xffffffffffffffff;
      do {
        uVar14 = uVar14 + 1;
      } while (pcVar7[uVar14] != '\0');
    }
    FUN_180006300(local_a0,pcVar7,uVar14);
    uVar14 = FUN_1800f02f0(pcVar13,local_a0,uVar4);
  }
  local_110 = (char *)0x0;
  plStack_108 = (longlong *)0x0;
  FUN_1800f1ae0(&local_110,uVar14);
  plVar12 = plStack_120;
  local_b8 = plStack_120;
  plStack_120 = plStack_108;
  local_128 = local_110;
  if (plVar12 != (longlong *)0x0) {
    LOCK();
    plVar20 = plVar12 + 1;
    *(int *)plVar20 = (int)*plVar20 + -1;
    UNLOCK();
    if ((int)*plVar20 == 0) {
      (**(code **)*plVar12)(plVar12);
      LOCK();
      piVar2 = (int *)((longlong)plVar12 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_b8 + 8))();
      }
    }
  }
  plVar12 = plStack_108;
  pcVar13 = local_110;
  if (local_110 == (char *)0x0) {
    uVar22 = 0xe0000003;
  }
  else {
    uVar14 = *(ulonglong *)(local_110 + 0x30);
    if (uVar14 != 0) {
      uVar14 = uVar14 + 0x80;
    }
    *local_d8 = uVar14;
    cVar8 = FUN_18001dbc0(0);
    if (cVar8 != '\0') {
      uVar15 = FUN_18001db50();
      local_138 = pcVar7;
      local_140 = local_d0;
      local_148 = local_100;
      local_150 = local_118[0];
      local_158 = CONCAT44(local_158._4_4_,0x8f);
      FUN_180015b40(uVar15,0,"[%s@%d] Set image to %d  %d_%p_%s","CSafePointerResultCache::SetImage"
                   );
    }
    ppcVar5 = (char **)puVar18[9];
    ppcVar6 = (char **)*puVar1;
    if (uVar24 < (ulonglong)((longlong)ppcVar5 - (longlong)ppcVar6 >> 4)) {
      if (plVar12 != (longlong *)0x0) {
        LOCK();
        *(int *)(plVar12 + 1) = (int)plVar12[1] + 1;
        UNLOCK();
        plVar12 = plStack_108;
        pcVar13 = local_110;
      }
      plVar20 = (longlong *)ppcVar6[uVar24 * 2 + 1];
      ppcVar6[uVar24 * 2 + 1] = (char *)plVar12;
      ppcVar6[uVar24 * 2] = pcVar13;
      local_a8 = plVar20;
      if (plVar20 != (longlong *)0x0) {
        LOCK();
        plVar12 = plVar20 + 1;
        *(int *)plVar12 = (int)*plVar12 + -1;
        UNLOCK();
        if ((int)*plVar12 == 0) {
          (**(code **)*plVar20)(plVar20);
          LOCK();
          piVar2 = (int *)((longlong)plVar20 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_a8 + 8))();
          }
        }
      }
    }
    else {
      if ((&local_128 < ppcVar5) && (ppcVar6 <= &local_128)) {
        if (ppcVar5 == (char **)puVar18[10]) {
          FUN_1800f1200(puVar1);
        }
        puVar19 = (undefined8 *)
                  (((longlong)&local_128 - (longlong)ppcVar6 & 0xfffffffffffffff0U) + *puVar1);
        puVar17 = (undefined8 *)puVar18[9];
        if (puVar17 != (undefined8 *)0x0) {
          *puVar17 = 0;
          puVar17[1] = 0;
          lVar21 = puVar19[1];
          uVar15 = *puVar19;
          if (lVar21 != 0) {
            LOCK();
            piVar2 = (int *)(lVar21 + 8);
            *piVar2 = *piVar2 + 1;
            UNLOCK();
          }
          FUN_180015c40(puVar17,uVar15);
          puVar18[9] = puVar18[9] + 0x10;
          uVar22 = uVar23;
          goto LAB_1800ef726;
        }
      }
      else {
        if (ppcVar5 == (char **)puVar18[10]) {
          FUN_1800f1200(puVar1);
        }
        puVar17 = (undefined8 *)puVar18[9];
        if (puVar17 != (undefined8 *)0x0) {
          *puVar17 = 0;
          puVar17[1] = 0;
          if (plVar12 != (longlong *)0x0) {
            LOCK();
            *(int *)(plVar12 + 1) = (int)plVar12[1] + 1;
            UNLOCK();
            plVar12 = plStack_108;
            pcVar13 = local_110;
          }
          FUN_180015c40(puVar17,pcVar13,plVar12);
        }
      }
      puVar18[9] = puVar18[9] + 0x10;
      uVar22 = uVar23;
    }
  }
LAB_1800ef726:
  plVar12 = plStack_120;
  if (plStack_120 != (longlong *)0x0) {
    LOCK();
    plVar20 = plStack_120 + 1;
    *(int *)plVar20 = (int)*plVar20 + -1;
    UNLOCK();
    if ((int)*plVar20 == 0) {
      (**(code **)*plStack_120)(plStack_120);
      LOCK();
      piVar2 = (int *)((longlong)plVar12 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plStack_120 + 8))();
      }
    }
  }
  iVar9 = _Mtx_unlock(local_c8);
  if (iVar9 != 0) {
    std::_Throw_C_error(iVar9);
  }
  return uVar22;
}

