
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_1800a5780(longlong param_1)

{
  float fVar1;
  double dVar2;
  float fVar3;
  int iVar4;
  double dVar5;
  char cVar6;
  int iVar7;
  uint uVar8;
  ulonglong uVar9;
  undefined8 uVar10;
  undefined1 *puVar11;
  undefined1 *puVar12;
  bool bVar13;
  ulonglong uVar14;
  ulonglong uVar15;
  bool bVar16;
  undefined8 extraout_XMM0_Qa;
  undefined8 extraout_XMM0_Qa_00;
  undefined8 extraout_XMM0_Qa_01;
  undefined8 extraout_XMM0_Qa_02;
  float fVar17;
  double dVar18;
  undefined1 auStack_178 [32];
  undefined4 local_158;
  undefined4 local_150;
  undefined8 *local_148;
  undefined1 *local_140;
  undefined1 *local_138;
  uint local_130;
  undefined8 local_128;
  undefined8 local_120;
  undefined8 local_118;
  undefined1 local_110;
  undefined7 uStack_10f;
  ulonglong local_100;
  ulonglong local_f8;
  undefined1 local_f0;
  undefined7 uStack_ef;
  ulonglong local_e0;
  ulonglong local_d8;
  undefined1 local_d0;
  undefined7 uStack_cf;
  undefined8 local_c0;
  ulonglong local_b8;
  void *local_b0 [3];
  ulonglong local_98;
  void *local_90 [3];
  ulonglong local_78;
  void *local_70 [3];
  ulonglong local_58;
  ulonglong local_50;
  
  local_118 = 0xfffffffffffffffe;
  uVar9 = DAT_1802a6230 ^ (ulonglong)auStack_178;
  if (*(char *)(param_1 + 0x250) == '\0') {
LAB_1800a5822:
    return uVar9 & 0xffffffffffffff00;
  }
  local_50 = uVar9;
  if ((*(int *)(param_1 + 0x22c) == 0) && (cVar6 = FUN_1800a6900(), cVar6 != '\0')) {
    uVar9 = FUN_18001dbc0(1);
    if ((char)uVar9 != '\0') {
      uVar10 = FUN_18001db50();
      local_150 = *(undefined4 *)(param_1 + 0x22c);
      local_158 = 0x3d7;
      uVar9 = FUN_180015b40(uVar10,1,"[%s@%d] Break compare value in loop range when loopindex=%d",
                            "CGroupNode::IsBreakLoop");
    }
    goto LAB_1800a5822;
  }
  bVar13 = false;
  iVar7 = *(int *)(param_1 + 0x248);
  if (iVar7 == 1) {
    local_128 = (double)((ulonglong)local_128._4_4_ << 0x20);
    local_120 = (double)((ulonglong)local_120._4_4_ << 0x20);
    iVar7 = FUN_1800a6020(param_1,&local_128,&local_120);
    if (iVar7 != 0) {
      return 0;
    }
    bVar13 = false;
    iVar7 = (int)(float)local_128;
    iVar4 = (int)(float)local_120;
    switch(*(undefined4 *)(param_1 + 0x24c)) {
    case 1:
      bVar13 = (int)(float)local_120 < (int)(float)local_128;
      break;
    case 2:
      bVar13 = (int)(float)local_128 < (int)(float)local_120;
      break;
    case 3:
      bVar13 = (float)local_128 == (float)local_120;
      break;
    case 4:
      bVar13 = (float)local_128 != (float)local_120;
      break;
    case 5:
      bVar13 = (int)(float)local_120 <= (int)(float)local_128;
      break;
    case 6:
      bVar13 = (int)(float)local_128 <= (int)(float)local_120;
    }
    cVar6 = FUN_18001dbc0(1);
    if (cVar6 != '\0') {
      local_148 = (undefined8 *)
                  FUN_1800a71d0(extraout_XMM0_Qa_02,local_70,*(undefined4 *)(param_1 + 0x24c));
      if (0xf < (ulonglong)local_148[3]) {
        local_148 = (undefined8 *)*local_148;
      }
      uVar10 = FUN_18001db50();
      local_130 = (uint)bVar13;
      local_138 = (undefined1 *)CONCAT44(local_138._4_4_,iVar4);
      local_140 = (undefined1 *)CONCAT44(local_140._4_4_,iVar7);
      local_150 = *(undefined4 *)(param_1 + 0x24c);
      local_158 = 0x3eb;
      FUN_180015b40(uVar10,1,
                    "[%s@%d] Judge break condition, operator=%d(%s), src=%d, dst=%d, break is %d",
                    "CGroupNode::IsBreakLoop");
      if (0xf < local_58) {
        operator_delete(local_70[0]);
      }
    }
    goto LAB_1800a5f7d;
  }
  if (iVar7 != 2) {
    if (iVar7 != 3) {
      if (iVar7 != 7) {
        return 0;
      }
      local_128 = 0.0;
      local_120 = 0.0;
      iVar7 = FUN_1800a6440(param_1,&local_128,&local_120);
      dVar5 = local_120;
      dVar2 = local_128;
      if (iVar7 != 0) {
        return 0;
      }
      if (*(int *)(param_1 + 0x24c) == 3) {
        dVar18 = (double)CONCAT44((uint)((ulonglong)(local_128 - local_120) >> 0x20) &
                                  DAT_18023a7b0._4_4_,
                                  SUB84(local_128 - local_120,0) & (uint)DAT_18023a7b0);
        bVar13 = DAT_18023a6a0 == dVar18;
        bVar16 = DAT_18023a6a0 < dVar18;
        goto LAB_1800a5906;
      }
      switch(*(int *)(param_1 + 0x24c)) {
      case 1:
        bVar13 = local_128 == local_120;
        bVar16 = local_128 < local_120;
        goto LAB_1800a5906;
      case 2:
        bVar13 = local_120 == local_128;
        bVar16 = local_120 < local_128;
LAB_1800a5906:
        bVar13 = !bVar16 && !bVar13;
        break;
      case 3:
        if (local_128 != local_120) goto LAB_1800a58d3;
LAB_1800a58c6:
        bVar13 = true;
        break;
      case 4:
        if (local_128 != local_120) goto LAB_1800a58c6;
LAB_1800a58d3:
        bVar13 = false;
        break;
      case 5:
        bVar13 = local_120 <= local_128;
        break;
      case 6:
        bVar13 = local_128 <= local_120;
      }
      cVar6 = FUN_18001dbc0(1);
      if (cVar6 != '\0') {
        local_148 = (undefined8 *)
                    FUN_1800a71d0(extraout_XMM0_Qa,local_b0,*(undefined4 *)(param_1 + 0x24c));
        if (0xf < (ulonglong)local_148[3]) {
          local_148 = (undefined8 *)*local_148;
        }
        uVar10 = FUN_18001db50();
        local_130 = (uint)bVar13;
        local_138 = (undefined1 *)dVar5;
        local_140 = (undefined1 *)dVar2;
        local_150 = *(undefined4 *)(param_1 + 0x24c);
        local_158 = 0x415;
        FUN_180015b40(uVar10,1,
                      "[%s@%d] Judge break condition, operator=%d(%s), src=%f, dst=%f, break is %d",
                      "CGroupNode::IsBreakLoop");
        if (0xf < local_98) {
          operator_delete(local_b0[0]);
        }
      }
      goto LAB_1800a5f7d;
    }
    local_d8 = 0xf;
    local_e0 = 0;
    local_f0 = 0;
    FUN_180006300(&local_f0,&DAT_18021cf35,0);
    local_f8 = 0xf;
    local_100 = 0;
    local_110 = 0;
    FUN_180006300(&local_110,&DAT_18021cf35,0);
    iVar7 = FUN_1800a6650(param_1,&local_f0,&local_110);
    uVar14 = local_e0;
    uVar9 = local_100;
    local_128 = (double)CONCAT44(local_128._4_4_,iVar7);
    if (iVar7 != 0) goto LAB_1800a5cd9;
    bVar13 = false;
    uVar8 = 0;
    switch(*(undefined4 *)(param_1 + 0x24c)) {
    case 1:
      puVar12 = &local_f0;
      if (0xf < local_d8) {
        puVar12 = (undefined1 *)CONCAT71(uStack_ef,local_f0);
      }
      puVar11 = &local_110;
      uVar9 = local_e0;
      uVar14 = local_100;
      if (0xf < local_f8) {
        puVar11 = (undefined1 *)CONCAT71(uStack_10f,local_110);
      }
      goto LAB_1800a5a63;
    case 2:
      puVar12 = &local_110;
      if (0xf < local_f8) {
        puVar12 = (undefined1 *)CONCAT71(uStack_10f,local_110);
      }
      puVar11 = &local_f0;
      if (0xf < local_d8) {
        puVar11 = (undefined1 *)CONCAT71(uStack_ef,local_f0);
      }
LAB_1800a5a63:
      uVar15 = uVar9;
      if (uVar14 < uVar9) {
        uVar15 = uVar14;
      }
      if (uVar15 != 0) {
        uVar8 = memcmp(puVar11,puVar12,uVar15);
      }
      if (uVar8 == 0) {
        if (uVar14 < uVar9) {
          uVar8 = 0xffffffff;
        }
        else {
          uVar8 = (uint)(uVar14 != uVar9);
        }
      }
      bVar13 = (int)uVar8 < 0;
      break;
    case 3:
      puVar12 = &local_110;
      if (0xf < local_f8) {
        puVar12 = (undefined1 *)CONCAT71(uStack_10f,local_110);
      }
      puVar11 = &local_f0;
      if (0xf < local_d8) {
        puVar11 = (undefined1 *)CONCAT71(uStack_ef,local_f0);
      }
      uVar15 = local_100;
      if (local_e0 < local_100) {
        uVar15 = local_e0;
      }
      if (uVar15 != 0) {
        uVar8 = memcmp(puVar11,puVar12,uVar15);
      }
      if (uVar8 == 0) {
        if (uVar14 < uVar9) {
          uVar8 = 0xffffffff;
        }
        else {
          uVar8 = (uint)(uVar14 != uVar9);
        }
      }
      bVar13 = uVar8 == 0;
      break;
    case 4:
      puVar12 = &local_110;
      if (0xf < local_f8) {
        puVar12 = (undefined1 *)CONCAT71(uStack_10f,local_110);
      }
      puVar11 = &local_f0;
      if (0xf < local_d8) {
        puVar11 = (undefined1 *)CONCAT71(uStack_ef,local_f0);
      }
      uVar15 = local_100;
      if (local_e0 < local_100) {
        uVar15 = local_e0;
      }
      if (uVar15 != 0) {
        uVar8 = memcmp(puVar11,puVar12,uVar15);
      }
      if (uVar8 == 0) {
        if (uVar14 < uVar9) {
          uVar8 = 0xffffffff;
        }
        else {
          uVar8 = (uint)(uVar14 != uVar9);
        }
      }
      bVar13 = uVar8 != 0;
      break;
    case 5:
      puVar12 = &local_110;
      if (0xf < local_f8) {
        puVar12 = (undefined1 *)CONCAT71(uStack_10f,local_110);
      }
      puVar11 = &local_f0;
      if (0xf < local_d8) {
        puVar11 = (undefined1 *)CONCAT71(uStack_ef,local_f0);
      }
      goto LAB_1800a5be4;
    case 6:
      puVar12 = &local_f0;
      if (0xf < local_d8) {
        puVar12 = (undefined1 *)CONCAT71(uStack_ef,local_f0);
      }
      puVar11 = &local_110;
      uVar9 = local_e0;
      uVar14 = local_100;
      if (0xf < local_f8) {
        puVar11 = (undefined1 *)CONCAT71(uStack_10f,local_110);
      }
LAB_1800a5be4:
      uVar15 = uVar9;
      if (uVar14 < uVar9) {
        uVar15 = uVar14;
      }
      if (uVar15 != 0) {
        uVar8 = memcmp(puVar11,puVar12,uVar15);
      }
      if (uVar8 == 0) {
        if (uVar14 < uVar9) {
          uVar8 = 0xffffffff;
        }
        else {
          uVar8 = (uint)(uVar14 != uVar9);
        }
      }
      bVar13 = -1 < (int)uVar8;
    }
    cVar6 = FUN_18001dbc0(1);
    if (cVar6 != '\0') {
      local_148 = (undefined8 *)
                  FUN_1800a71d0(extraout_XMM0_Qa_00,&local_d0,*(undefined4 *)(param_1 + 0x24c));
      local_138 = &local_110;
      if (0xf < local_f8) {
        local_138 = (undefined1 *)CONCAT71(uStack_10f,local_110);
      }
      puVar12 = &local_f0;
      if (0xf < local_d8) {
        puVar12 = (undefined1 *)CONCAT71(uStack_ef,local_f0);
      }
      if (0xf < (ulonglong)local_148[3]) {
        local_148 = (undefined8 *)*local_148;
      }
      uVar10 = FUN_18001db50();
      local_130 = (uint)bVar13;
      local_150 = *(undefined4 *)(param_1 + 0x24c);
      local_158 = 0x422;
      local_140 = puVar12;
      FUN_180015b40(uVar10,1,
                    "[%s@%d] Judge break condition, operator=%d(%s), src=%s, dst=%s, break is %d",
                    "CGroupNode::IsBreakLoop");
      if (0xf < local_b8) {
        operator_delete((void *)CONCAT71(uStack_cf,local_d0));
      }
      local_b8 = 0xf;
      local_c0 = 0;
      local_d0 = 0;
      iVar7 = (int)(float)local_128;
    }
LAB_1800a5cd9:
    if (0xf < local_f8) {
      operator_delete((void *)CONCAT71(uStack_10f,local_110));
    }
    local_f8 = 0xf;
    local_100 = 0;
    local_110 = 0;
    if (0xf < local_d8) {
      operator_delete((void *)CONCAT71(uStack_ef,local_f0));
    }
    if (iVar7 != 0) {
      return 0;
    }
    goto LAB_1800a5f7d;
  }
  local_120 = (double)((ulonglong)local_120._4_4_ << 0x20);
  local_128 = (double)((ulonglong)local_128._4_4_ << 0x20);
  iVar7 = FUN_1800a6230(param_1,&local_120,&local_128);
  if (iVar7 != 0) {
    return 0;
  }
  fVar3 = (float)local_120;
  fVar1 = (float)local_128;
  if (*(int *)(param_1 + 0x24c) == 3) {
    fVar17 = (float)(double)CONCAT44((uint)((ulonglong)(double)((float)local_120 - (float)local_128)
                                           >> 0x20) & DAT_18023a7b0._4_4_,
                                     SUB84((double)((float)local_120 - (float)local_128),0) &
                                     (uint)DAT_18023a7b0);
    bVar13 = DAT_18023a698 == fVar17;
    bVar16 = DAT_18023a698 < fVar17;
    goto LAB_1800a5dca;
  }
  bVar13 = false;
  switch(*(int *)(param_1 + 0x24c)) {
  case 1:
    bVar13 = (float)local_120 == (float)local_128;
    bVar16 = (float)local_120 < (float)local_128;
    goto LAB_1800a5dca;
  case 2:
    bVar13 = (float)local_128 == (float)local_120;
    bVar16 = (float)local_128 < (float)local_120;
LAB_1800a5dca:
    bVar13 = !bVar16 && !bVar13;
    break;
  case 3:
    if ((float)local_120 != (float)local_128) goto LAB_1800a5d93;
LAB_1800a5d87:
    bVar13 = true;
    break;
  case 4:
    if ((float)local_120 != (float)local_128) goto LAB_1800a5d87;
LAB_1800a5d93:
    bVar13 = false;
    break;
  case 5:
    bVar13 = (float)local_128 <= (float)local_120;
    break;
  case 6:
    bVar13 = (float)local_120 <= (float)local_128;
  }
  cVar6 = FUN_18001dbc0(1);
  if (cVar6 != '\0') {
    local_148 = (undefined8 *)
                FUN_1800a71d0(extraout_XMM0_Qa_01,local_90,*(undefined4 *)(param_1 + 0x24c));
    if (0xf < (ulonglong)local_148[3]) {
      local_148 = (undefined8 *)*local_148;
    }
    uVar10 = FUN_18001db50();
    local_130 = (uint)bVar13;
    local_150 = *(undefined4 *)(param_1 + 0x24c);
    local_158 = 0x400;
    local_140 = (undefined1 *)(double)fVar3;
    local_138 = (undefined1 *)(double)fVar1;
    FUN_180015b40(uVar10,1,
                  "[%s@%d] Judge break condition, operator=%d(%s), src=%f, dst=%f, break is %d",
                  "CGroupNode::IsBreakLoop");
    if (0xf < local_78) {
      operator_delete(local_90[0]);
    }
  }
LAB_1800a5f7d:
  if (bVar13 == false) {
    return 0;
  }
  return 1;
}

