
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8
FUN_1800656f0(undefined8 param_1,longlong *param_2,undefined4 *param_3,undefined4 param_4)

{
  int *piVar1;
  undefined4 uVar2;
  longlong lVar3;
  longlong *plVar4;
  char cVar5;
  uint uVar6;
  undefined8 *puVar7;
  undefined8 **ppuVar8;
  undefined8 *puVar9;
  undefined8 uVar10;
  undefined1 *puVar11;
  undefined8 *puVar12;
  undefined8 *puVar13;
  longlong *plVar14;
  ulonglong uVar15;
  ulonglong uVar16;
  ulonglong uVar17;
  undefined1 *puVar18;
  ulonglong uVar19;
  undefined1 auStack_188 [32];
  longlong local_168;
  undefined4 local_160;
  undefined8 *local_158;
  undefined8 *local_148;
  longlong *local_140;
  undefined4 local_138 [2];
  longlong *local_130;
  undefined8 local_128;
  longlong *plStack_120;
  undefined8 *local_118;
  undefined8 *local_110;
  undefined8 *local_108;
  undefined1 *local_100;
  undefined8 local_f8;
  undefined8 uStack_f0;
  undefined8 local_e8;
  longlong *local_e0;
  undefined8 *local_d8;
  undefined1 local_d0 [8];
  longlong *local_c8;
  undefined1 local_b8;
  undefined7 uStack_b7;
  ulonglong local_a8;
  ulonglong local_a0;
  undefined2 local_98;
  undefined6 uStack_96;
  undefined8 local_88;
  ulonglong local_80;
  void *local_78 [3];
  ulonglong local_60;
  ulonglong local_58;
  
  local_e8 = 0xfffffffffffffffe;
  local_58 = DAT_1802a6230 ^ (ulonglong)auStack_188;
  local_f8 = 0;
  uStack_f0 = 0;
  lVar3 = *param_2;
  if (param_2[1] != 0) {
    LOCK();
    piVar1 = (int *)(param_2[1] + 8);
    *piVar1 = *piVar1 + 1;
    UNLOCK();
  }
  local_140 = param_2;
  local_e0 = param_2;
  FUN_180015c40(&local_f8,lVar3);
  local_168 = CONCAT44(local_168._4_4_,param_4);
  puVar7 = (undefined8 *)FUN_18004e6a0(param_1,&local_98,&local_f8,*param_3);
  if (7 < (ulonglong)puVar7[3]) {
    puVar7 = (undefined8 *)*puVar7;
  }
  FUN_1800dab80(&local_b8,puVar7);
  if (7 < local_80) {
    operator_delete((void *)CONCAT62(uStack_96,local_98));
  }
  uVar19 = local_a0;
  uVar17 = local_a8;
  local_80 = 7;
  local_88 = 0;
  local_98 = 0;
  puVar7 = *(undefined8 **)(param_3 + 2);
  puVar18 = (undefined1 *)CONCAT71(uStack_b7,local_b8);
  cVar5 = *(char *)((longlong)puVar7[1] + 0x19);
  plVar4 = (longlong *)(param_3 + 2);
  puVar13 = puVar7;
  local_148 = puVar7;
  puVar12 = (undefined8 *)puVar7[1];
  while (local_130 = plVar4, cVar5 == '\0') {
    puVar9 = puVar12 + 4;
    puVar11 = &local_b8;
    if (0xf < uVar19) {
      puVar11 = puVar18;
    }
    uVar16 = puVar12[6];
    if (0xf < (ulonglong)puVar12[7]) {
      puVar9 = (undefined8 *)*puVar9;
    }
    uVar15 = uVar17;
    if (uVar16 < uVar17) {
      uVar15 = uVar16;
    }
    if (uVar15 == 0) {
      uVar6 = 0;
    }
    else {
      uVar6 = memcmp(puVar9,puVar11,uVar15);
      puVar13 = local_148;
    }
    if (uVar6 == 0) {
      if (uVar16 < uVar17) {
        uVar6 = 0xffffffff;
      }
      else {
        uVar6 = (uint)(uVar16 != uVar17);
      }
    }
    if ((int)uVar6 < 0) {
      puVar9 = (undefined8 *)puVar12[2];
      puVar12 = puVar13;
    }
    else {
      puVar9 = (undefined8 *)*puVar12;
      local_148 = puVar12;
    }
    plVar4 = local_130;
    puVar13 = puVar12;
    puVar12 = puVar9;
    cVar5 = *(char *)((longlong)puVar9 + 0x19);
  }
  if (puVar13 == puVar7) {
LAB_1800658c7:
    local_108 = puVar7;
    ppuVar8 = &local_108;
  }
  else {
    puVar12 = puVar13 + 4;
    uVar16 = puVar13[6];
    if (0xf < (ulonglong)puVar13[7]) {
      puVar12 = (undefined8 *)*puVar12;
    }
    puVar11 = &local_b8;
    if (0xf < uVar19) {
      puVar11 = puVar18;
    }
    uVar15 = uVar16;
    if (uVar17 < uVar16) {
      uVar15 = uVar17;
    }
    if (uVar15 == 0) {
      uVar6 = 0;
    }
    else {
      uVar6 = memcmp(puVar11,puVar12,uVar15);
      puVar13 = local_148;
    }
    if (uVar6 == 0) {
      if (uVar17 < uVar16) {
        uVar6 = 0xffffffff;
      }
      else {
        uVar6 = (uint)(uVar17 != uVar16);
      }
    }
    if ((int)uVar6 < 0) goto LAB_1800658c7;
    local_118 = puVar13;
    ppuVar8 = &local_118;
  }
  local_d8 = *ppuVar8;
  plVar14 = local_140;
  if (local_d8 == (undefined8 *)*plVar4) goto LAB_180065b12;
  local_138[0] = 0;
  local_128 = 0;
  plStack_120 = (longlong *)0x0;
  puVar9 = (undefined8 *)FUN_180071a10(local_d0,&local_128,local_138);
  uVar17 = local_a0;
  puVar7 = (undefined8 *)*plVar4;
  puVar18 = (undefined1 *)CONCAT71(uStack_b7,local_b8);
  cVar5 = *(char *)((longlong)puVar7[1] + 0x19);
  puVar13 = puVar7;
  puVar12 = (undefined8 *)puVar7[1];
  while (local_148 = puVar9, cVar5 == '\0') {
    puVar9 = puVar12 + 4;
    puVar11 = &local_b8;
    if (0xf < uVar17) {
      puVar11 = puVar18;
    }
    uVar19 = puVar12[6];
    if (0xf < (ulonglong)puVar12[7]) {
      puVar9 = (undefined8 *)*puVar9;
    }
    uVar16 = local_a8;
    if (uVar19 < local_a8) {
      uVar16 = uVar19;
    }
    if (uVar16 == 0) {
      uVar6 = 0;
    }
    else {
      uVar6 = memcmp(puVar9,puVar11,uVar16);
    }
    if (uVar6 == 0) {
      if (uVar19 < local_a8) {
        uVar6 = 0xffffffff;
      }
      else {
        uVar6 = (uint)(uVar19 != local_a8);
      }
    }
    if ((int)uVar6 < 0) {
      puVar9 = (undefined8 *)puVar12[2];
      puVar12 = puVar13;
    }
    else {
      puVar9 = (undefined8 *)*puVar12;
    }
    puVar18 = (undefined1 *)CONCAT71(uStack_b7,local_b8);
    cVar5 = *(char *)((longlong)puVar9 + 0x19);
    puVar13 = puVar12;
    puVar12 = puVar9;
    puVar9 = local_148;
  }
  if (puVar13 == puVar7) {
LAB_1800659f6:
    local_100 = &local_b8;
    local_168 = FUN_1800722b0(local_130);
    FUN_180072000(local_130,&local_110,puVar13,local_168 + 0x20);
    puVar13 = local_110;
  }
  else {
    puVar7 = puVar13 + 4;
    uVar19 = puVar13[6];
    if (0xf < (ulonglong)puVar13[7]) {
      puVar7 = (undefined8 *)*puVar7;
    }
    puVar11 = &local_b8;
    if (0xf < uVar17) {
      puVar11 = puVar18;
    }
    uVar17 = uVar19;
    if (local_a8 < uVar19) {
      uVar17 = local_a8;
    }
    if (uVar17 == 0) {
      uVar6 = 0;
    }
    else {
      uVar6 = memcmp(puVar11,puVar7,uVar17);
    }
    if (uVar6 == 0) {
      if (local_a8 < uVar19) {
        uVar6 = 0xffffffff;
      }
      else {
        uVar6 = (uint)(local_a8 != uVar19);
      }
    }
    if ((int)uVar6 < 0) goto LAB_1800659f6;
  }
  FUN_18001d870(puVar13 + 8,puVar9);
  *(undefined4 *)(puVar13 + 10) = *(undefined4 *)(puVar9 + 2);
  if (local_c8 != (longlong *)0x0) {
    LOCK();
    plVar4 = local_c8 + 1;
    *(int *)plVar4 = (int)*plVar4 + -1;
    UNLOCK();
    if ((int)*plVar4 == 0) {
      (**(code **)*local_c8)(local_c8);
      LOCK();
      piVar1 = (int *)((longlong)local_c8 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*local_c8 + 8))(local_c8);
      }
    }
  }
  plVar4 = plStack_120;
  if (plStack_120 != (longlong *)0x0) {
    LOCK();
    plVar14 = plStack_120 + 1;
    *(int *)plVar14 = (int)*plVar14 + -1;
    UNLOCK();
    if ((int)*plVar14 == 0) {
      (**(code **)*plStack_120)(plStack_120);
      LOCK();
      piVar1 = (int *)((longlong)plVar4 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*plStack_120 + 8))();
      }
    }
  }
  cVar5 = FUN_18001dbc0(0);
  plVar14 = local_140;
  if (cVar5 != '\0') {
    local_158 = (undefined8 *)FUN_18001ec50(*local_140,local_78);
    if (0xf < (ulonglong)local_158[3]) {
      local_158 = (undefined8 *)*local_158;
    }
    uVar2 = *(undefined4 *)(*plVar14 + 0x2c);
    uVar10 = FUN_18001db50();
    local_168 = CONCAT44(local_168._4_4_,0x1af1);
    local_160 = uVar2;
    FUN_180015b40(uVar10,0,"[%s@%d] Release module data memory for [%d, %s]",
                  "CControlDelegate::ReleaseLoadModuleDataMem");
    if (0xf < local_60) {
      operator_delete(local_78[0]);
    }
  }
  puVar18 = (undefined1 *)CONCAT71(uStack_b7,local_b8);
  uVar19 = local_a0;
LAB_180065b12:
  if (0xf < uVar19) {
    operator_delete(puVar18);
  }
  local_a0 = 0xf;
  local_a8 = 0;
  local_b8 = 0;
  plVar4 = (longlong *)plVar14[1];
  if (plVar4 != (longlong *)0x0) {
    LOCK();
    plVar14 = plVar4 + 1;
    *(int *)plVar14 = (int)*plVar14 + -1;
    UNLOCK();
    if ((int)*plVar14 == 0) {
      (**(code **)*plVar4)(plVar4);
      LOCK();
      piVar1 = (int *)((longlong)plVar4 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*plVar4 + 8))(plVar4);
      }
    }
  }
  return 0;
}

