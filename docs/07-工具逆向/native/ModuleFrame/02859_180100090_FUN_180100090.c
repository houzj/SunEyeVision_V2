
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_180100090(undefined8 param_1,longlong *param_2,int param_3)

{
  int *piVar1;
  longlong *plVar2;
  int iVar3;
  undefined4 uVar4;
  char cVar5;
  char cVar6;
  int iVar7;
  undefined8 *puVar8;
  undefined8 uVar9;
  char *pcVar10;
  longlong *plVar11;
  longlong *plVar12;
  longlong *plVar13;
  undefined4 uVar14;
  longlong lVar15;
  longlong lVar16;
  bool bVar17;
  undefined1 auStack_238 [32];
  undefined4 local_218;
  int local_210;
  longlong *local_208;
  char *local_200;
  char *local_1f8;
  char local_1e8;
  int local_1e4;
  int local_1e0;
  longlong *local_1d8;
  int local_1d0;
  int local_1cc;
  longlong local_1c8;
  longlong *local_1c0;
  longlong local_1b8;
  longlong *plStack_1b0;
  longlong *local_1a8;
  undefined8 local_1a0;
  undefined8 local_198;
  longlong local_190;
  longlong *local_188;
  longlong local_180;
  longlong *local_178;
  longlong local_170;
  longlong *local_168;
  undefined4 *local_160;
  longlong *local_158;
  undefined8 local_150;
  undefined8 uStack_148;
  undefined8 local_140;
  undefined8 uStack_138;
  undefined8 local_130;
  undefined8 uStack_128;
  undefined1 local_120 [16];
  undefined8 local_110;
  undefined8 local_108;
  undefined1 local_100 [8];
  longlong *local_f8;
  undefined1 local_f0 [8];
  longlong *local_e8;
  undefined1 local_e0 [8];
  longlong *local_d8;
  undefined8 local_d0;
  undefined1 local_c8 [8];
  longlong *local_c0;
  longlong *local_b8;
  undefined1 local_b0 [8];
  longlong *local_a8;
  undefined1 local_a0;
  undefined7 uStack_9f;
  undefined8 local_90;
  ulonglong local_88;
  undefined1 local_80;
  undefined7 uStack_7f;
  undefined8 local_70;
  ulonglong local_68;
  undefined4 local_60;
  undefined4 uStack_5c;
  undefined4 uStack_58;
  undefined4 uStack_54;
  undefined4 local_50;
  undefined4 uStack_4c;
  undefined4 uStack_48;
  undefined4 uStack_44;
  void *local_40 [3];
  ulonglong local_28;
  ulonglong local_20;
  
  local_d0 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_238;
  lVar15 = *param_2;
  local_1d8 = param_2;
  local_1d0 = param_3;
  local_198 = param_1;
  local_b8 = param_2;
  if (lVar15 == 0) {
    plVar12 = (longlong *)param_2[1];
    if (plVar12 != (longlong *)0x0) {
      LOCK();
      plVar11 = plVar12 + 1;
      *(int *)plVar11 = (int)*plVar11 + -1;
      UNLOCK();
      if ((int)*plVar11 == 0) {
        (**(code **)*plVar12)(plVar12);
        LOCK();
        piVar1 = (int *)((longlong)plVar12 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*plVar12 + 8))(plVar12);
        }
      }
    }
    return 0xe0000001;
  }
  lVar16 = *(longlong *)(lVar15 + 0xf8);
  local_1cc = *(int *)(lVar15 + 0x30);
  local_1e4 = *(int *)(lVar15 + 0x2c);
  local_1e8 = '\0';
  local_1c8 = lVar16;
  if ((local_1cc - 3U & 0xfffffffd) == 0) {
    puVar8 = (undefined8 *)FUN_1800d3740(local_100);
    FUN_1800d5b00(*puVar8,local_1e4,lVar16);
    if (local_f8 != (longlong *)0x0) {
      LOCK();
      plVar12 = local_f8 + 1;
      *(int *)plVar12 = (int)*plVar12 + -1;
      UNLOCK();
      if ((int)*plVar12 == 0) {
        (**(code **)*local_f8)(local_f8);
        LOCK();
        piVar1 = (int *)((longlong)local_f8 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*local_f8 + 8))(local_f8);
        }
      }
    }
    local_1e8 = '\x01';
  }
  if (*(char *)(*param_2 + 0x120) == '\0') {
    uVar9 = FUN_18008e7e0(local_1c8);
    FUN_1800cbd70(uVar9,local_1e4);
  }
  lVar15 = *param_2;
  iVar7 = _Mtx_lock(lVar15 + 0x38);
  if (iVar7 != 0) {
    std::_Throw_C_error(iVar7);
  }
  *(undefined4 *)(lVar15 + 0x20) = *(undefined4 *)(lVar15 + 0x24);
  iVar7 = _Mtx_unlock(lVar15 + 0x38);
  if (iVar7 != 0) {
    std::_Throw_C_error(iVar7);
  }
  plVar12 = local_1d8;
  *(int *)(*local_1d8 + 0xec) = local_1d0;
  if ((DAT_1802b3d98 & 1) == 0) {
    DAT_1802b3d98 = DAT_1802b3d98 | 1;
    FUN_1800d8ff0();
    atexit((_func_5014 *)&LAB_180203090);
  }
  FUN_1800d96b0(&DAT_1802b3da0,&local_160,local_1e4);
  if (local_160 != (undefined4 *)0x0) {
    _ftime64_s(&local_60);
    *local_160 = local_60;
    local_160[1] = uStack_5c;
    local_160[2] = uStack_58;
    local_160[3] = uStack_54;
    local_160[8] = 1;
  }
  plVar11 = local_158;
  if (local_158 != (longlong *)0x0) {
    LOCK();
    plVar13 = local_158 + 1;
    *(int *)plVar13 = (int)*plVar13 + -1;
    UNLOCK();
    if ((int)*plVar13 == 0) {
      (**(code **)*local_158)(local_158);
      LOCK();
      piVar1 = (int *)((longlong)plVar11 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*local_158 + 8))();
      }
    }
  }
  lVar15 = local_1c8;
  local_1b8 = 0;
  plStack_1b0 = (longlong *)0x0;
  if ((DAT_1802b229e == '\0') || (local_1c8 == 0)) {
    uVar14 = *(undefined4 *)(*plVar12 + 0x28);
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    uVar9 = FUN_180108f30(&DAT_1802b2890,local_f0,uVar14);
    FUN_18001d870(&local_1b8,uVar9);
    plVar11 = local_e8;
  }
  else {
    uVar9 = FUN_18008ef00();
    uVar9 = FUN_1800eaf20(uVar9,local_b0,lVar15);
    FUN_18001d870(&local_1b8,uVar9);
    plVar11 = local_a8;
  }
  if (plVar11 != (longlong *)0x0) {
    LOCK();
    plVar13 = plVar11 + 1;
    *(int *)plVar13 = (int)*plVar13 + -1;
    UNLOCK();
    if ((int)*plVar13 == 0) {
      (**(code **)*plVar11)(plVar11);
      LOCK();
      piVar1 = (int *)((longlong)plVar11 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*plVar11 + 8))(plVar11);
      }
    }
  }
  lVar15 = local_1b8;
  local_1e0 = 3;
  if (((local_1e8 == '\0') || (plVar12 = local_1d8, local_1b8 == 0)) ||
     (cVar5 = FUN_1800e1080(local_1b8), plVar12 = local_1d8, cVar5 == '\0')) {
    if (*(char *)(*plVar12 + 0x120) == '\0') {
      if ((DAT_1802b40c0 & 1) == 0) {
        DAT_1802b40c0 = DAT_1802b40c0 | 1;
        atexit((_func_5014 *)&DAT_1802033b0);
      }
      iVar7 = FUN_1800b9c50();
      plVar11 = (longlong *)*plVar12;
      if (iVar7 == 0) {
        local_1e0 = (**(code **)(*plVar11 + 8))();
      }
      else {
        if ((*(byte *)(plVar11 + 0xb) & 4) != 0) {
          local_1e0 = 2;
        }
        FUN_18001e4e0(plVar11,0);
        *(undefined1 *)(*plVar12 + 0x81) = 0;
        *(int *)(*plVar12 + 0x84) = local_1e0;
        *(int *)(*plVar12 + 0x7c) = iVar7;
        cVar5 = FUN_18001dbc0(1);
        if (cVar5 != '\0') {
          uVar9 = FUN_18001db50();
          local_208 = (longlong *)CONCAT44(local_208._4_4_,iVar7);
          local_210 = local_1e4;
          local_218 = 0x9d;
          FUN_180015b40(uVar9,1,
                        "[%s@%d] Module[%d] is not run due to update running param failed, nErrorCode=%x"
                        ,"CWorkFlow::ScheduleHelper");
        }
      }
    }
    else {
      local_1e0 = *(int *)(*plVar12 + 0x84);
    }
  }
  else {
    *(undefined4 *)(*local_1d8 + 0x84) = 3;
    *(undefined4 *)(*local_1d8 + 0x7c) = 0xe0000009;
    cVar5 = FUN_18001dbc0(3);
    plVar12 = local_1d8;
    if (cVar5 != '\0') {
      uVar14 = *(undefined4 *)(lVar15 + 0x170);
      uVar4 = *(undefined4 *)(lVar15 + 0x50);
      uVar9 = FUN_18001db50();
      local_200 = (char *)CONCAT44(local_200._4_4_,uVar14);
      local_208 = (longlong *)CONCAT44(local_208._4_4_,uVar4);
      local_210 = local_1e4;
      local_218 = 0x85;
      FUN_180015b40(uVar9,3,
                    "[%s@%d] Module[%d] is not run, owner procedure[%d] elapsed time out of interval %d ms"
                    ,"CWorkFlow::ScheduleHelper");
      plVar12 = local_1d8;
    }
  }
  uVar14 = *(undefined4 *)(*plVar12 + 0x2c);
  if ((DAT_1802b3d98 & 1) == 0) {
    DAT_1802b3d98 = DAT_1802b3d98 | 1;
    FUN_1800d8ff0();
    atexit((_func_5014 *)&LAB_180203090);
  }
  FUN_1800d96b0(&DAT_1802b3da0,&local_180,uVar14);
  if (local_180 != 0) {
    _ftime64_s(&local_50);
    *(undefined4 *)(local_180 + 0x10) = local_50;
    *(undefined4 *)(local_180 + 0x14) = uStack_4c;
    *(undefined4 *)(local_180 + 0x18) = uStack_48;
    *(undefined4 *)(local_180 + 0x1c) = uStack_44;
    *(undefined4 *)(local_180 + 0x20) = 0;
  }
  plVar12 = local_178;
  if (local_178 != (longlong *)0x0) {
    LOCK();
    plVar11 = local_178 + 1;
    *(int *)plVar11 = (int)*plVar11 + -1;
    UNLOCK();
    if ((int)*plVar11 == 0) {
      (**(code **)*local_178)(local_178);
      LOCK();
      piVar1 = (int *)((longlong)plVar12 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*local_178 + 8))();
      }
    }
  }
  uVar14 = 1;
  if (local_1e0 == 0) {
    uVar14 = 0;
  }
  else if (local_1e0 == 1) {
    uVar14 = 3;
  }
  else if (local_1e0 == 2) {
    uVar14 = 2;
  }
  else if (local_1e0 == 5) {
    uVar14 = 5;
  }
  else if (local_1e0 == 6) {
    uVar14 = 6;
  }
  uVar4 = *(undefined4 *)(*local_1d8 + 0x7c);
  uVar9 = FUN_18008e7e0(local_1c8);
  FUN_1800cbc80(uVar9,local_1e4,uVar14,uVar4);
  lVar15 = local_1c8;
  bVar17 = local_1d0 != 0;
  uVar9 = FUN_18008e7e0(local_1c8);
  FUN_1800cbd00(uVar9,local_1e4,bVar17 + '\x01');
  plVar12 = local_1d8;
  pcVar10 = (char *)FUN_18001ed10(*local_1d8,local_40);
  if (0xf < *(ulonglong *)(pcVar10 + 0x18)) {
    pcVar10 = *(char **)pcVar10;
  }
  local_68 = 0xf;
  local_70 = 0;
  local_80 = 0;
  if (*pcVar10 == '\0') {
    lVar16 = 0;
  }
  else {
    lVar16 = -1;
    do {
      lVar16 = lVar16 + 1;
    } while (pcVar10[lVar16] != '\0');
  }
  FUN_180006300(&local_80,pcVar10,lVar16);
  local_88 = 0xf;
  local_90 = 0;
  local_a0 = 0;
  FUN_180006300(&local_a0,"##TriggerCmd##",0xe);
  uVar9 = FUN_18008e7e0(lVar15);
  FUN_1800cb190(uVar9,&local_190,local_1e4);
  if (local_190 == 0) {
    if (local_188 != (longlong *)0x0) {
      LOCK();
      plVar11 = local_188 + 1;
      *(int *)plVar11 = (int)*plVar11 + -1;
      iVar7 = (int)*plVar11;
      UNLOCK();
      plVar11 = local_188;
joined_r0x000180100706:
      if (iVar7 == 0) {
        local_188 = plVar11;
        (**(code **)*plVar11)(plVar11);
        LOCK();
        piVar1 = (int *)((longlong)plVar11 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        plVar12 = local_1d8;
        if (*piVar1 == 0) {
          (**(code **)(*local_188 + 8))();
          plVar12 = local_1d8;
        }
      }
    }
  }
  else {
    FUN_1800f75f0(local_190,&local_170,&local_a0);
    if (local_170 != 0) {
      local_108 = 0xf;
      local_110 = 0;
      local_120[0] = 0;
      FUN_180006470(local_120,&local_80,0,0xffffffffffffffff);
      FUN_18000ffe0(local_170,0,local_120);
    }
    if (local_168 != (longlong *)0x0) {
      LOCK();
      plVar12 = local_168 + 1;
      *(int *)plVar12 = (int)*plVar12 + -1;
      UNLOCK();
      if ((int)*plVar12 == 0) {
        (**(code **)*local_168)(local_168);
        LOCK();
        piVar1 = (int *)((longlong)local_168 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*local_168 + 8))(local_168);
        }
      }
    }
    plVar12 = local_1d8;
    if (local_188 != (longlong *)0x0) {
      LOCK();
      plVar11 = local_188 + 1;
      *(int *)plVar11 = (int)*plVar11 + -1;
      iVar7 = (int)*plVar11;
      UNLOCK();
      plVar11 = local_188;
      goto joined_r0x000180100706;
    }
  }
  if (0xf < local_88) {
    operator_delete((void *)CONCAT71(uStack_9f,local_a0));
  }
  local_88 = 0xf;
  local_90 = 0;
  local_a0 = 0;
  if (0xf < local_68) {
    operator_delete((void *)CONCAT71(uStack_7f,local_80));
  }
  local_68 = 0xf;
  local_70 = 0;
  local_80 = 0;
  if (0xf < local_28) {
    operator_delete(local_40[0]);
  }
  if (((local_1cc - 3U & 0xfffffffd) != 0) ||
     (((local_1e0 - 2U & 0xfffffff9) == 0 && (local_1e0 != 8)))) goto LAB_180100a21;
  if ((local_1b8 == 0) || (*(char *)(local_1b8 + 0x14c) != '\0')) {
    cVar5 = FUN_18001dbc0(1);
    if (cVar5 != '\0') {
      uVar14 = *(undefined4 *)(*plVar12 + 0x2c);
      iVar7 = *(int *)(*plVar12 + 0x28);
      uVar9 = FUN_18001db50();
      local_208 = (longlong *)CONCAT44(local_208._4_4_,uVar14);
      local_218 = 0xeb;
      local_210 = iVar7;
      FUN_180015b40(uVar9,1,
                    "[%s@%d] Ignore procedure[%d] results because it is silently run, module id=%d",
                    "CWorkFlow::ScheduleHelper");
    }
    goto LAB_180100a21;
  }
  uVar14 = *(undefined4 *)(*plVar12 + 0xf0);
  uVar4 = *(undefined4 *)(*plVar12 + 0x28);
  uVar9 = FUN_18008e7e0(local_1c8);
  local_218 = uVar14;
  FUN_1800cd350(uVar9,uVar4,local_1e4);
  plVar12 = local_1d8;
  iVar7 = local_1e4;
  if ((*(char *)(*local_1d8 + 0x80) == '\0') ||
     (pcVar10 = (char *)FUN_18008ec00(), iVar7 = local_1e4, *pcVar10 == '\0')) {
LAB_1801008a1:
    cVar5 = FUN_18001dbc0(1);
    lVar15 = local_1c8;
    if (cVar5 != '\0') {
      pcVar10 = (char *)FUN_18008ec00();
      cVar5 = *pcVar10;
      local_1e8 = *(char *)(*plVar12 + 0x80);
      uVar9 = FUN_18008ec00();
      cVar6 = FUN_1800ec9a0(uVar9,iVar7);
      local_1c0 = (longlong *)0x18021cf28;
      local_1f8 = "false";
      if (cVar6 != '\0') {
        local_1f8 = "true";
      }
      pcVar10 = "false";
      if (cVar5 != '\0') {
        pcVar10 = "true";
      }
      if (local_1e8 != '\0') {
        local_1c0 = (longlong *)&DAT_18021cf30;
      }
      uVar9 = FUN_18001db50();
      local_208 = local_1c0;
      local_210 = local_1e4;
      local_218 = 0xd8;
      local_200 = pcVar10;
      FUN_180015b40(uVar9,1,
                    "[%s@%d] Module[%d] result is not uploaded, module upload=%s, running control upload=%s, select upload=%s"
                    ,"CWorkFlow::ScheduleHelper");
      lVar15 = local_1c8;
    }
  }
  else {
    uVar9 = FUN_18008ec00();
    iVar7 = local_1e4;
    cVar5 = FUN_1800ec9a0(uVar9,local_1e4);
    if (cVar5 == '\0') goto LAB_1801008a1;
    puVar8 = (undefined8 *)FUN_1800d3740(local_e0);
    lVar15 = local_1c8;
    FUN_1800d3830(*puVar8,*(undefined4 *)(*plVar12 + 0x28),local_1e4,local_1c8);
    if (local_d8 != (longlong *)0x0) {
      LOCK();
      plVar12 = local_d8 + 1;
      *(int *)plVar12 = (int)*plVar12 + -1;
      UNLOCK();
      if ((int)*plVar12 == 0) {
        (**(code **)*local_d8)(local_d8);
        LOCK();
        piVar1 = (int *)((longlong)local_d8 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*local_d8 + 8))(local_d8);
        }
      }
    }
  }
  if ((local_1cc == 5) && (local_1d0 == 1)) {
    puVar8 = (undefined8 *)FUN_1800d3740(local_c8);
    iVar7 = local_1e4;
    FUN_1800d5b00(*puVar8,local_1e4,lVar15);
    if (local_c0 != (longlong *)0x0) {
      LOCK();
      plVar12 = local_c0 + 1;
      lVar15 = *plVar12;
      *(int *)plVar12 = (int)*plVar12 + -1;
      UNLOCK();
      if ((int)lVar15 == 1) {
        (**(code **)*local_c0)(local_c0);
        LOCK();
        piVar1 = (int *)((longlong)local_c0 + 0xc);
        iVar3 = *piVar1;
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (iVar3 == 1) {
          (**(code **)(*local_c0 + 8))(local_c0);
        }
      }
    }
    if (100000 < iVar7) {
      FUN_1800df950(local_1b8,iVar7);
    }
    FUN_1800df750(local_1b8,iVar7);
  }
LAB_180100a21:
  iVar7 = local_1e0;
  FUN_18001e310(*local_1d8,&local_1a8);
  plVar12 = (longlong *)*local_1a8;
  plVar11 = local_1a8;
  if (plVar12 != local_1a8) {
    do {
      plVar13 = plVar11;
      if (plVar12[2] == 0) {
        cVar5 = FUN_18001dbc0(4);
        if (cVar5 != '\0') {
          uVar9 = FUN_18001db50();
          local_218 = 0xf8;
          FUN_180015b40(uVar9,4,"[%s@%d] Successor moudle node is null","CWorkFlow::ScheduleHelper")
          ;
        }
      }
      else {
        switch(iVar7) {
        case 0:
        case 4:
        case 5:
        case 6:
          FUN_18001e400(plVar12[2],1);
          break;
        case 1:
        case 3:
          cVar5 = FUN_18001dbc0(1);
          if (cVar5 != '\0') {
            uVar14 = *(undefined4 *)(plVar12[2] + 0x2c);
            uVar9 = FUN_18001db50();
            local_208 = (longlong *)CONCAT44(local_208._4_4_,uVar14);
            local_210 = local_1e4;
            local_218 = 0x10a;
            FUN_180015b40(uVar9,1,"[%s@%d] ##[module %d] add exception ignore flag to ##[module %d]"
                          ,"CWorkFlow::ScheduleHelper");
          }
          FUN_18001e400(plVar12[2],2);
          break;
        case 2:
          cVar5 = FUN_18001dbc0(1);
          if (cVar5 != '\0') {
            uVar14 = *(undefined4 *)(plVar12[2] + 0x2c);
            uVar9 = FUN_18001db50();
            local_208 = (longlong *)CONCAT44(local_208._4_4_,uVar14);
            local_210 = local_1e4;
            local_218 = 0x110;
            FUN_180015b40(uVar9,1,"[%s@%d] ##[module %d] add branch ignore flag to ##[module %d]",
                          "CWorkFlow::ScheduleHelper");
          }
          FUN_18001e400(plVar12[2],4);
          *(undefined4 *)(plVar12[2] + 0xe8) = *(undefined4 *)(*local_1d8 + 0xe8);
          break;
        default:
          cVar5 = FUN_18001dbc0(4);
          if (cVar5 != '\0') {
            uVar9 = FUN_18001db50();
            local_218 = 0x117;
            local_210 = iVar7;
            FUN_180015b40(uVar9,4,"[%s@%d] Unknown work status code=%d","CWorkFlow::ScheduleHelper")
            ;
          }
        }
        local_1c0 = (longlong *)plVar12[2];
        plVar2 = local_1c0 + 7;
        iVar7 = _Mtx_lock(plVar2);
        if (iVar7 != 0) {
          std::_Throw_C_error(iVar7);
        }
        if (0 < (int)local_1c0[4]) {
          *(int *)(local_1c0 + 4) = (int)local_1c0[4] + -1;
        }
        local_1cc = (int)local_1c0[4];
        iVar7 = _Mtx_unlock(plVar2);
        if (iVar7 != 0) {
          std::_Throw_C_error(iVar7);
        }
        iVar7 = local_1d0;
        if (local_1cc == 0) {
          *(int *)(plVar12[2] + 0xec) = local_1d0;
          lVar15 = plVar12[2];
          if ((plVar11 != local_1a8) || (plVar13 = plVar12, *(int *)(lVar15 + 0x30) == 5)) {
            lVar16 = plVar12[3];
            if (*(int *)(lVar15 + 0x30) == 2) {
              local_140 = 0;
              uStack_138 = 0;
              if (lVar16 != 0) {
                LOCK();
                *(int *)(lVar16 + 8) = *(int *)(lVar16 + 8) + 1;
                UNLOCK();
              }
              FUN_180015c40(&local_140,lVar15);
              FUN_180100090(local_198,&local_140,iVar7);
              plVar13 = plVar11;
            }
            else {
              local_150 = 0;
              uStack_148 = 0;
              if (lVar16 != 0) {
                LOCK();
                *(int *)(lVar16 + 8) = *(int *)(lVar16 + 8) + 1;
                UNLOCK();
              }
              FUN_180015c40(&local_150,lVar15);
              FUN_1800ffe30(local_198,&local_150,iVar7);
              plVar13 = plVar11;
            }
          }
        }
      }
      plVar12 = (longlong *)*plVar12;
      plVar11 = plVar13;
      iVar7 = local_1e0;
    } while (plVar12 != local_1a8);
    if (plVar13 != local_1a8) {
      local_130 = 0;
      uStack_128 = 0;
      lVar15 = plVar13[2];
      if (plVar13[3] != 0) {
        LOCK();
        piVar1 = (int *)(plVar13[3] + 8);
        *piVar1 = *piVar1 + 1;
        UNLOCK();
      }
      FUN_180015c40(&local_130,lVar15);
      FUN_180100090(local_198,&local_130,local_1d0);
    }
  }
  plVar12 = (longlong *)*local_1a8;
  *local_1a8 = (longlong)local_1a8;
  local_1a8[1] = (longlong)local_1a8;
  local_1a0 = 0;
  if (plVar12 != local_1a8) {
    do {
      local_1c0 = (longlong *)*plVar12;
      plVar11 = (longlong *)plVar12[3];
      if (plVar11 != (longlong *)0x0) {
        LOCK();
        plVar13 = plVar11 + 1;
        *(int *)plVar13 = (int)*plVar13 + -1;
        UNLOCK();
        if ((int)*plVar13 == 0) {
          (**(code **)*plVar11)(plVar11);
          LOCK();
          piVar1 = (int *)((longlong)plVar11 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar11 + 8))(plVar11);
          }
        }
      }
      operator_delete(plVar12);
      plVar12 = local_1c0;
    } while (local_1c0 != local_1a8);
  }
  operator_delete(local_1a8);
  plVar12 = plStack_1b0;
  if (plStack_1b0 != (longlong *)0x0) {
    LOCK();
    plVar11 = plStack_1b0 + 1;
    lVar15 = *plVar11;
    *(int *)plVar11 = (int)*plVar11 + -1;
    UNLOCK();
    if ((int)lVar15 == 1) {
      (**(code **)*plStack_1b0)(plStack_1b0);
      LOCK();
      piVar1 = (int *)((longlong)plVar12 + 0xc);
      iVar7 = *piVar1;
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (iVar7 == 1) {
        (**(code **)(*plStack_1b0 + 8))();
      }
    }
  }
  plVar12 = (longlong *)local_1d8[1];
  if (plVar12 != (longlong *)0x0) {
    LOCK();
    plVar11 = plVar12 + 1;
    lVar15 = *plVar11;
    *(int *)plVar11 = (int)*plVar11 + -1;
    UNLOCK();
    if ((int)lVar15 == 1) {
      (**(code **)*plVar12)(plVar12);
      LOCK();
      piVar1 = (int *)((longlong)plVar12 + 0xc);
      iVar7 = *piVar1;
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (iVar7 == 1) {
        (**(code **)(*plVar12 + 8))(plVar12);
      }
    }
  }
  return 0;
}

