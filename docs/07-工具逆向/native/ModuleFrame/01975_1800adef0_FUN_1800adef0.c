
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_1800adef0(longlong param_1)

{
  float fVar1;
  char cVar2;
  float fVar3;
  uint uVar4;
  int iVar5;
  ulonglong uVar6;
  undefined8 uVar7;
  undefined1 *puVar8;
  undefined1 *puVar9;
  ulonglong uVar10;
  bool bVar11;
  ulonglong uVar12;
  ulonglong uVar13;
  bool bVar14;
  undefined8 extraout_XMM0_Qa;
  undefined8 extraout_XMM0_Qa_00;
  undefined8 extraout_XMM0_Qa_01;
  float fVar15;
  undefined1 auStack_158 [32];
  undefined4 local_138;
  undefined4 local_130;
  undefined8 *local_128;
  undefined1 *local_120;
  undefined1 *local_118;
  uint local_110;
  float local_108;
  float local_104 [3];
  undefined1 local_f8;
  undefined7 uStack_f7;
  ulonglong local_e8;
  ulonglong local_e0;
  undefined1 local_d8;
  undefined7 uStack_d7;
  ulonglong local_c8;
  ulonglong local_c0;
  undefined1 local_b8;
  undefined7 uStack_b7;
  undefined8 local_a8;
  ulonglong local_a0;
  void *local_98 [3];
  ulonglong local_80;
  void *local_78 [3];
  ulonglong local_60;
  ulonglong local_58;
  
  local_104[1] = -NAN;
  local_104[2] = -NAN;
  uVar6 = DAT_1802a6230 ^ (ulonglong)auStack_158;
  if (*(char *)(param_1 + 0x1b8) == '\0') {
LAB_1800adf8b:
    return uVar6 & 0xffffffffffffff00;
  }
  local_58 = uVar6;
  if ((*(int *)(param_1 + 0x16c) == 0) && (cVar2 = FUN_1800aecd0(), cVar2 != '\0')) {
    uVar6 = FUN_18001dbc0(0);
    if ((char)uVar6 != '\0') {
      uVar7 = FUN_18001db50();
      local_130 = *(undefined4 *)(param_1 + 0x16c);
      local_138 = 0x1d4;
      uVar6 = FUN_180015b40(uVar7,0,"[%s@%d] Break compare value in loop range when loopindex=%d",
                            "CLoopNode::IsBreakLoop");
    }
    goto LAB_1800adf8b;
  }
  bVar11 = false;
  iVar5 = *(int *)(param_1 + 0x1b0);
  uVar6 = 0;
  if (iVar5 == 1) {
    local_108 = 0.0;
    local_104[0] = 0.0;
    iVar5 = FUN_1800ae600(param_1,&local_108,local_104);
    fVar1 = local_104[0];
    fVar3 = local_108;
    if (iVar5 != 0) {
      return 0;
    }
    bVar11 = false;
    switch(*(undefined4 *)(param_1 + 0x1b4)) {
    case 1:
      bVar11 = (int)local_104[0] < (int)local_108;
      break;
    case 2:
      bVar11 = (int)local_108 < (int)local_104[0];
      break;
    case 3:
      bVar11 = local_108 == local_104[0];
      break;
    case 4:
      bVar11 = local_108 != local_104[0];
      break;
    case 5:
      bVar11 = (int)local_104[0] <= (int)local_108;
      break;
    case 6:
      bVar11 = (int)local_108 <= (int)local_104[0];
    }
    cVar2 = FUN_18001dbc0(0);
    if (cVar2 != '\0') {
      local_128 = (undefined8 *)
                  FUN_1800a71d0(extraout_XMM0_Qa_01,local_78,*(undefined4 *)(param_1 + 0x1b4));
      if (0xf < (ulonglong)local_128[3]) {
        local_128 = (undefined8 *)*local_128;
      }
      uVar7 = FUN_18001db50();
      local_110 = (uint)bVar11;
      local_118 = (undefined1 *)CONCAT44(local_118._4_4_,fVar1);
      local_120 = (undefined1 *)CONCAT44(local_120._4_4_,fVar3);
      local_130 = *(undefined4 *)(param_1 + 0x1b4);
      local_138 = 0x1e8;
      FUN_180015b40(uVar7,0,
                    "[%s@%d] Judge break condition, operator=%d(%s), src=%d, dst=%d, break is %d",
                    "CLoopNode::IsBreakLoop");
      if (local_60 < 0x10) goto LAB_1800ae56f;
      goto LAB_1800ae569;
    }
    goto LAB_1800ae56f;
  }
  if (iVar5 == 2) {
    local_104[0] = 0.0;
    local_108 = 0.0;
    iVar5 = FUN_1800ae810(param_1,local_104,&local_108);
    fVar1 = local_104[0];
    fVar3 = local_108;
    if (iVar5 != 0) {
      return 0;
    }
    if (*(int *)(param_1 + 0x1b4) == 3) {
      fVar15 = (float)(double)CONCAT44((uint)((ulonglong)(double)(local_104[0] - local_108) >> 0x20)
                                       & DAT_18023a7b0._4_4_,
                                       SUB84((double)(local_104[0] - local_108),0) &
                                       (uint)DAT_18023a7b0);
      bVar11 = DAT_18023a698 == fVar15;
      bVar14 = DAT_18023a698 < fVar15;
      goto LAB_1800ae3d4;
    }
    bVar11 = false;
    switch(*(int *)(param_1 + 0x1b4)) {
    case 1:
      bVar11 = local_104[0] == local_108;
      bVar14 = local_104[0] < local_108;
      goto LAB_1800ae3d4;
    case 2:
      bVar11 = local_108 == local_104[0];
      bVar14 = local_108 < local_104[0];
LAB_1800ae3d4:
      bVar11 = !bVar14 && !bVar11;
      break;
    case 3:
      if (local_104[0] != local_108) goto LAB_1800ae39d;
LAB_1800ae391:
      bVar11 = true;
      break;
    case 4:
      if (local_104[0] != local_108) goto LAB_1800ae391;
LAB_1800ae39d:
      bVar11 = false;
      break;
    case 5:
      bVar11 = local_108 <= local_104[0];
      break;
    case 6:
      bVar11 = local_104[0] <= local_108;
    }
    cVar2 = FUN_18001dbc0(0);
    if (cVar2 != '\0') {
      local_128 = (undefined8 *)
                  FUN_1800a71d0(extraout_XMM0_Qa_00,local_98,*(undefined4 *)(param_1 + 0x1b4));
      if (0xf < (ulonglong)local_128[3]) {
        local_128 = (undefined8 *)*local_128;
      }
      uVar7 = FUN_18001db50();
      local_110 = (uint)bVar11;
      local_130 = *(undefined4 *)(param_1 + 0x1b4);
      local_138 = 0x1fd;
      local_120 = (undefined1 *)(double)fVar1;
      local_118 = (undefined1 *)(double)fVar3;
      FUN_180015b40(uVar7,0,
                    "[%s@%d] Judge break condition, operator=%d(%s), src=%f, dst=%f, break is %d",
                    "CLoopNode::IsBreakLoop");
      local_78[0] = local_98[0];
      if (0xf < local_80) {
LAB_1800ae569:
        operator_delete(local_78[0]);
      }
    }
    goto LAB_1800ae56f;
  }
  if (iVar5 != 3) {
    return 0;
  }
  local_c0 = 0xf;
  local_c8 = 0;
  local_d8 = 0;
  FUN_180006300(&local_d8,&DAT_18021cf35,0);
  local_e0 = 0xf;
  local_e8 = 0;
  local_f8 = 0;
  FUN_180006300(&local_f8,&DAT_18021cf35,0);
  fVar3 = (float)FUN_1800aea20(param_1,&local_d8,&local_f8);
  uVar12 = local_c8;
  uVar10 = local_e8;
  local_108 = fVar3;
  if (fVar3 != 0.0) goto LAB_1800ae2e2;
  uVar4 = 0;
  switch(*(undefined4 *)(param_1 + 0x1b4)) {
  case 1:
    puVar9 = &local_d8;
    if (0xf < local_c0) {
      puVar9 = (undefined1 *)CONCAT71(uStack_d7,local_d8);
    }
    puVar8 = &local_f8;
    uVar10 = local_c8;
    uVar12 = local_e8;
    if (0xf < local_e0) {
      puVar8 = (undefined1 *)CONCAT71(uStack_f7,local_f8);
    }
    goto LAB_1800ae072;
  case 2:
    puVar9 = &local_f8;
    if (0xf < local_e0) {
      puVar9 = (undefined1 *)CONCAT71(uStack_f7,local_f8);
    }
    puVar8 = &local_d8;
    if (0xf < local_c0) {
      puVar8 = (undefined1 *)CONCAT71(uStack_d7,local_d8);
    }
LAB_1800ae072:
    uVar13 = uVar10;
    if (uVar12 < uVar10) {
      uVar13 = uVar12;
    }
    if (uVar13 != 0) {
      uVar4 = memcmp(puVar8,puVar9,uVar13);
    }
    if (uVar4 == 0) {
      if (uVar12 < uVar10) {
        uVar4 = 0xffffffff;
      }
      else {
        uVar4 = (uint)(uVar12 != uVar10);
      }
    }
    bVar11 = (int)uVar4 < 0;
    break;
  case 3:
    puVar9 = &local_f8;
    if (0xf < local_e0) {
      puVar9 = (undefined1 *)CONCAT71(uStack_f7,local_f8);
    }
    puVar8 = &local_d8;
    if (0xf < local_c0) {
      puVar8 = (undefined1 *)CONCAT71(uStack_d7,local_d8);
    }
    uVar13 = local_e8;
    if (local_c8 < local_e8) {
      uVar13 = local_c8;
    }
    if (uVar13 != 0) {
      uVar4 = memcmp(puVar8,puVar9,uVar13);
    }
    if (uVar4 == 0) {
      if (uVar12 < uVar10) {
        uVar4 = 0xffffffff;
      }
      else {
        uVar4 = (uint)(uVar12 != uVar10);
      }
    }
    bVar11 = uVar4 == 0;
    break;
  case 4:
    puVar9 = &local_f8;
    if (0xf < local_e0) {
      puVar9 = (undefined1 *)CONCAT71(uStack_f7,local_f8);
    }
    puVar8 = &local_d8;
    if (0xf < local_c0) {
      puVar8 = (undefined1 *)CONCAT71(uStack_d7,local_d8);
    }
    uVar13 = local_e8;
    if (local_c8 < local_e8) {
      uVar13 = local_c8;
    }
    if (uVar13 != 0) {
      uVar4 = memcmp(puVar8,puVar9,uVar13);
    }
    if (uVar4 == 0) {
      if (uVar12 < uVar10) {
        uVar4 = 0xffffffff;
      }
      else {
        uVar4 = (uint)(uVar12 != uVar10);
      }
    }
    bVar11 = uVar4 != 0;
    break;
  case 5:
    puVar9 = &local_f8;
    if (0xf < local_e0) {
      puVar9 = (undefined1 *)CONCAT71(uStack_f7,local_f8);
    }
    puVar8 = &local_d8;
    if (0xf < local_c0) {
      puVar8 = (undefined1 *)CONCAT71(uStack_d7,local_d8);
    }
    goto LAB_1800ae1f2;
  case 6:
    puVar9 = &local_d8;
    if (0xf < local_c0) {
      puVar9 = (undefined1 *)CONCAT71(uStack_d7,local_d8);
    }
    puVar8 = &local_f8;
    uVar10 = local_c8;
    uVar12 = local_e8;
    if (0xf < local_e0) {
      puVar8 = (undefined1 *)CONCAT71(uStack_f7,local_f8);
    }
LAB_1800ae1f2:
    uVar13 = uVar10;
    if (uVar12 < uVar10) {
      uVar13 = uVar12;
    }
    if (uVar13 != 0) {
      uVar4 = memcmp(puVar8,puVar9,uVar13);
    }
    if (uVar4 == 0) {
      if (uVar12 < uVar10) {
        uVar4 = 0xffffffff;
      }
      else {
        uVar4 = (uint)(uVar12 != uVar10);
      }
    }
    bVar11 = -1 < (int)uVar4;
  }
  cVar2 = FUN_18001dbc0(0);
  if (cVar2 != '\0') {
    local_128 = (undefined8 *)
                FUN_1800a71d0(extraout_XMM0_Qa,&local_b8,*(undefined4 *)(param_1 + 0x1b4));
    local_118 = &local_f8;
    if (0xf < local_e0) {
      local_118 = (undefined1 *)CONCAT71(uStack_f7,local_f8);
    }
    puVar9 = &local_d8;
    if (0xf < local_c0) {
      puVar9 = (undefined1 *)CONCAT71(uStack_d7,local_d8);
    }
    if (0xf < (ulonglong)local_128[3]) {
      local_128 = (undefined8 *)*local_128;
    }
    uVar7 = FUN_18001db50();
    local_110 = (uint)bVar11;
    local_130 = *(undefined4 *)(param_1 + 0x1b4);
    local_138 = 0x20a;
    local_120 = puVar9;
    FUN_180015b40(uVar7,0,
                  "[%s@%d] Judge break condition, operator=%d(%s), src=%s, dst=%s, break is %d",
                  "CLoopNode::IsBreakLoop");
    if (0xf < local_a0) {
      operator_delete((void *)CONCAT71(uStack_b7,local_b8));
    }
    local_a0 = 0xf;
    local_a8 = 0;
    local_b8 = 0;
    fVar3 = local_108;
  }
LAB_1800ae2e2:
  if (0xf < local_e0) {
    operator_delete((void *)CONCAT71(uStack_f7,local_f8));
  }
  local_e0 = 0xf;
  local_e8 = 0;
  local_f8 = 0;
  if (0xf < local_c0) {
    operator_delete((void *)CONCAT71(uStack_d7,local_d8));
  }
  if (fVar3 == 0.0) {
LAB_1800ae56f:
    if (bVar11 != false) {
      uVar6 = 1;
    }
  }
  return uVar6;
}

