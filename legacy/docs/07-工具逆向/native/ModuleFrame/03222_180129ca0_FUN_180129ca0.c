
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x00018012a5c8) */
/* WARNING: Removing unreachable block (ram,0x00018012a5d0) */
/* WARNING: Removing unreachable block (ram,0x00018012a5d9) */
/* WARNING: Removing unreachable block (ram,0x00018012a5fe) */
/* WARNING: Removing unreachable block (ram,0x00018012a608) */
/* WARNING: Removing unreachable block (ram,0x00018012a60e) */
/* WARNING: Removing unreachable block (ram,0x00018012a61b) */
/* WARNING: Removing unreachable block (ram,0x00018012a5e3) */
/* WARNING: Removing unreachable block (ram,0x00018012a5f0) */
/* WARNING: Removing unreachable block (ram,0x00018012a5fc) */
/* WARNING: Removing unreachable block (ram,0x00018012a61e) */
/* WARNING: Removing unreachable block (ram,0x00018012a4e5) */
/* WARNING: Removing unreachable block (ram,0x00018012a4ea) */
/* WARNING: Removing unreachable block (ram,0x00018012a4f0) */
/* WARNING: Removing unreachable block (ram,0x00018012a4f9) */
/* WARNING: Removing unreachable block (ram,0x00018012a51e) */
/* WARNING: Removing unreachable block (ram,0x00018012a528) */
/* WARNING: Removing unreachable block (ram,0x00018012a52e) */
/* WARNING: Removing unreachable block (ram,0x00018012a53b) */
/* WARNING: Removing unreachable block (ram,0x00018012a503) */
/* WARNING: Removing unreachable block (ram,0x00018012a510) */
/* WARNING: Removing unreachable block (ram,0x00018012a51c) */
/* WARNING: Removing unreachable block (ram,0x00018012a53e) */
/* WARNING: Removing unreachable block (ram,0x00018012a6a7) */
/* WARNING: Removing unreachable block (ram,0x00018012a6b0) */
/* WARNING: Removing unreachable block (ram,0x00018012a6b9) */
/* WARNING: Removing unreachable block (ram,0x00018012a6de) */
/* WARNING: Removing unreachable block (ram,0x00018012a6e8) */
/* WARNING: Removing unreachable block (ram,0x00018012a6ee) */
/* WARNING: Removing unreachable block (ram,0x00018012a6fb) */
/* WARNING: Removing unreachable block (ram,0x00018012a6c3) */
/* WARNING: Removing unreachable block (ram,0x00018012a6d0) */
/* WARNING: Removing unreachable block (ram,0x00018012a6dc) */
/* WARNING: Removing unreachable block (ram,0x00018012a6fe) */

ulonglong FUN_180129ca0(undefined8 param_1,int *param_2,longlong *param_3,longlong param_4)

{
  int *piVar1;
  undefined4 uVar2;
  longlong *plVar3;
  longlong *plVar4;
  longlong *plVar5;
  char *pcVar6;
  longlong *plVar7;
  char cVar8;
  uint uVar9;
  int iVar10;
  undefined8 uVar11;
  longlong lVar12;
  longlong *plVar13;
  int iVar14;
  longlong *plVar15;
  undefined1 *puVar16;
  longlong *plVar17;
  longlong *plVar18;
  undefined1 auStack_1f8 [32];
  longlong **local_1d8;
  undefined1 *local_1d0;
  longlong local_1c8;
  longlong *local_1b8;
  longlong local_1b0;
  longlong *local_1a8;
  longlong local_1a0;
  int local_198;
  longlong *local_190;
  undefined8 local_188;
  longlong *local_180;
  undefined8 local_178;
  undefined8 *local_170;
  undefined8 local_168;
  longlong *local_160;
  undefined8 local_158;
  int local_150;
  longlong local_148;
  longlong *local_140;
  longlong local_138;
  longlong *local_130;
  longlong local_128;
  longlong local_120;
  undefined1 local_110 [8];
  undefined1 local_108 [8];
  longlong *local_100;
  undefined1 local_f8 [8];
  undefined1 local_f0 [8];
  longlong *local_e8;
  undefined1 local_d0 [8];
  undefined8 local_c8;
  undefined1 local_c0;
  undefined7 uStack_bf;
  longlong **local_b0;
  ulonglong local_a8;
  void *local_a0 [3];
  ulonglong local_88;
  void *local_80 [3];
  ulonglong local_68;
  void *local_60 [3];
  ulonglong local_48;
  ulonglong local_40;
  
  local_c8 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_1f8;
  local_140 = param_3;
  local_128 = param_4;
  if (((param_2 == (int *)0x0) || (param_3 == (longlong *)0x0)) || (param_4 == 0)) {
    cVar8 = FUN_18001dbc0(4);
    if (cVar8 != '\0') {
      uVar11 = FUN_18001db50();
      local_1d8 = (longlong **)CONCAT44(local_1d8._4_4_,0xc9e);
      FUN_180015b40(uVar11,4,"[%s@%d] Param value is null",
                    "CUserModuleDelegate::GetModuleHandleByName");
    }
    return 0xe0000001;
  }
  FUN_18008e770();
  iVar14 = *param_2;
  if (iVar14 == -1) {
    cVar8 = FUN_18001dbc0(4);
    if (cVar8 != '\0') {
      uVar11 = FUN_18001db50();
      local_1d8 = (longlong **)CONCAT44(local_1d8._4_4_,0xca5);
      FUN_180015b40(uVar11,4,"[%s@%d] Invalid module handle, can not find any module from it",
                    "CUserModuleDelegate::GetModuleHandleByName");
    }
    return 0xe0000006;
  }
  uVar11 = FUN_18008e6f0();
  FUN_18010aa90(uVar11,&local_138,iVar14);
  if (local_138 == 0) {
    cVar8 = FUN_18001dbc0(4);
    if (cVar8 != '\0') {
      uVar11 = FUN_18001db50();
      local_1d0 = (undefined1 *)CONCAT44(local_1d0._4_4_,iVar14);
      local_1d8 = (longlong **)CONCAT44(local_1d8._4_4_,0xcac);
      FUN_180015b40(uVar11,4,"[%s@%d] Can not find any module from the module Id %d",
                    "CUserModuleDelegate::GetModuleHandleByName");
    }
    plVar18 = (longlong *)0xe0000302;
    goto LAB_18012aa0b;
  }
  local_1a0 = 0;
  local_1a8 = (longlong *)FUN_18001f150();
  local_1b0 = 0;
  local_1b8 = (longlong *)FUN_18001f150();
  local_158 = 0;
  local_160 = (longlong *)FUN_18001f150();
  uVar2 = *(undefined4 *)(local_138 + 0x28);
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  local_1d8 = &local_1b8;
  uVar9 = FUN_180115850(&DAT_1802b2890,uVar2,&local_1a8,&local_160);
  plVar18 = (longlong *)(ulonglong)uVar9;
  if (uVar9 == 0) {
    iVar14 = -1;
    local_150 = -1;
    plVar18 = param_3;
    if (*param_3 != 0) {
      do {
        plVar18 = plVar18 + 1;
        iVar14 = iVar14 + 1;
      } while (*plVar18 != 0);
      local_150 = iVar14;
      if (0 < iVar14) {
        FUN_18001ee90(&local_1a8);
      }
    }
    local_198 = 0;
    local_148 = 0;
    local_120 = (longlong)iVar14;
    plVar17 = param_3;
    plVar13 = local_1b8;
    if (0 < iVar14) {
LAB_180129ff3:
      plVar18 = (longlong *)*plVar13;
      if (plVar18 != plVar13) {
        while( true ) {
          lVar12 = FUN_18001ec90(plVar18[2],local_80);
          local_1d8 = (longlong **)0x0;
          if (*(char *)*plVar17 != '\0') {
            local_1d8 = (longlong **)0xffffffffffffffff;
            do {
              local_1d8 = (longlong **)((longlong)local_1d8 + 1);
            } while (((char *)*plVar17)[(longlong)local_1d8] != '\0');
          }
          iVar14 = FUN_1800209c0(lVar12,0,*(undefined8 *)(lVar12 + 0x10));
          if (0xf < local_68) {
            operator_delete(local_80[0]);
          }
          if (iVar14 == 0) break;
          plVar18 = (longlong *)*plVar18;
          if (plVar18 == plVar13) goto LAB_18012a728;
        }
        iVar14 = *(int *)(plVar18[2] + 0x2c);
        if (iVar14 == -1) goto LAB_18012a728;
        local_180 = (longlong *)0x0;
        local_178 = 0;
        local_180 = (longlong *)FUN_180079120(&local_180);
        local_190 = (longlong *)0x0;
        local_188 = 0;
        local_190 = (longlong *)FUN_180079120(&local_190);
        local_170 = (undefined8 *)0x0;
        local_168 = 0;
        local_170 = (undefined8 *)FUN_180079120(&local_170);
        if ((DAT_1802b2888 & 1) == 0) {
          DAT_1802b2888 = DAT_1802b2888 | 1;
          FUN_180108350();
          atexit(thunk_FUN_180108610);
        }
        local_1d8 = &local_180;
        uVar9 = FUN_1801120c0(&DAT_1802b2890,iVar14,&local_190,&local_170);
        plVar18 = (longlong *)(ulonglong)uVar9;
        if (uVar9 == 0) goto code_r0x00018012a111;
        goto LAB_18012a44e;
      }
LAB_18012a728:
      iVar14 = local_198;
      cVar8 = FUN_18001dbc0(4);
      if (cVar8 != '\0') {
        uVar11 = FUN_18001db50();
        local_1c8 = local_140[iVar14];
        local_1d0 = (undefined1 *)CONCAT44(local_1d0._4_4_,iVar14);
        local_1d8 = (longlong **)CONCAT44(local_1d8._4_4_,0xcf3);
        FUN_180015b40(uVar11,4,"[%s@%d] Does not find any group name matches moduleNamePath[%d]=%s",
                      "CUserModuleDelegate::GetModuleHandleByName");
      }
      plVar18 = (longlong *)0xe0000322;
      goto LAB_18012a9cb;
    }
LAB_18012a788:
    lVar12 = 0;
    iVar10 = 0;
    if (0 < iVar14) {
      iVar10 = iVar14;
    }
    pcVar6 = (char *)param_3[iVar10];
    local_a8 = 0xf;
    local_b0 = (longlong **)0x0;
    local_c0 = 0;
    if (*pcVar6 != '\0') {
      lVar12 = -1;
      do {
        lVar12 = lVar12 + 1;
      } while (pcVar6[lVar12] != '\0');
    }
    FUN_180006300(&local_c0,pcVar6,lVar12);
    plVar18 = (longlong *)*local_1a8;
    if (plVar18 != local_1a8) {
      do {
        lVar12 = FUN_18001ec90(plVar18[2],local_a0);
        puVar16 = &local_c0;
        if (0xf < local_a8) {
          puVar16 = (undefined1 *)CONCAT71(uStack_bf,local_c0);
        }
        local_1d8 = local_b0;
        iVar14 = FUN_1800209c0(lVar12,0,*(undefined8 *)(lVar12 + 0x10),puVar16);
        if (0xf < local_88) {
          operator_delete(local_a0[0]);
        }
        if (iVar14 == 0) {
          iVar14 = *(int *)(plVar18[2] + 0x2c);
          if (iVar14 != -1) {
            cVar8 = FUN_18001dbc0(0);
            if (cVar8 != '\0') {
              uVar11 = FUN_18001db50();
              local_1d0 = (undefined1 *)CONCAT44(local_1d0._4_4_,iVar14);
              local_1d8 = (longlong **)CONCAT44(local_1d8._4_4_,0xd0d);
              FUN_180015b40(uVar11,0,"[%s@%d] Module exists, id=%d",
                            "CUserModuleDelegate::GetModuleHandleByName");
            }
            uVar9 = FUN_180125070();
            plVar18 = (longlong *)(ulonglong)uVar9;
            goto LAB_18012a9a6;
          }
          break;
        }
        plVar18 = (longlong *)*plVar18;
      } while (plVar18 != local_1a8);
    }
    for (plVar18 = (longlong *)*plVar13; plVar18 != plVar13; plVar18 = (longlong *)*plVar18) {
      lVar12 = FUN_18001ec90(plVar18[2],local_60);
      puVar16 = &local_c0;
      if (0xf < local_a8) {
        puVar16 = (undefined1 *)CONCAT71(uStack_bf,local_c0);
      }
      local_1d8 = local_b0;
      iVar14 = FUN_1800209c0(lVar12,0,*(undefined8 *)(lVar12 + 0x10),puVar16);
      if (0xf < local_48) {
        operator_delete(local_60[0]);
      }
      if (iVar14 == 0) {
        iVar14 = *(int *)(plVar18[2] + 0x2c);
        if (iVar14 != -1) {
          cVar8 = FUN_18001dbc0(2);
          if (cVar8 != '\0') {
            uVar11 = FUN_18001db50();
            local_1d0 = (undefined1 *)CONCAT44(local_1d0._4_4_,iVar14);
            local_1d8 = (longlong **)CONCAT44(local_1d8._4_4_,0xd1f);
            FUN_180015b40(uVar11,2,"[%s@%d] Group exists, id=%d",
                          "CUserModuleDelegate::GetModuleHandleByName");
          }
          uVar9 = FUN_180125070();
          plVar18 = (longlong *)(ulonglong)uVar9;
          goto LAB_18012a9a6;
        }
        break;
      }
    }
    cVar8 = FUN_18001dbc0(4);
    if (cVar8 != '\0') {
      puVar16 = &local_c0;
      if (0xf < local_a8) {
        puVar16 = (undefined1 *)CONCAT71(uStack_bf,local_c0);
      }
      uVar11 = FUN_18001db50();
      local_1d8 = (longlong **)CONCAT44(local_1d8._4_4_,0xd25);
      local_1d0 = puVar16;
      FUN_180015b40(uVar11,4,"[%s@%d] Does not find any module name matches %s",
                    "CUserModuleDelegate::GetModuleHandleByName");
    }
    plVar18 = (longlong *)0xe0000302;
LAB_18012a9a6:
    if (0xf < local_a8) {
      operator_delete((void *)CONCAT71(uStack_bf,local_c0));
    }
    local_a8 = 0xf;
    local_b0 = (longlong **)0x0;
    local_c0 = 0;
    goto LAB_18012a9cb;
  }
  cVar8 = FUN_18001dbc0(4);
  if (cVar8 != '\0') {
    uVar11 = FUN_18001db50();
    local_1d0 = (undefined1 *)CONCAT44(local_1d0._4_4_,uVar2);
    local_1d8 = (longlong **)CONCAT44(local_1d8._4_4_,0xcba);
    FUN_180015b40(uVar11,4,"[%s@%d] Get module list from procedure[%d] failed",
                  "CUserModuleDelegate::GetModuleHandleByName");
  }
  plVar13 = (longlong *)*local_160;
  *local_160 = (longlong)local_160;
  local_160[1] = (longlong)local_160;
  plVar17 = local_160;
  if (plVar13 != local_160) {
    do {
      plVar15 = (longlong *)*plVar13;
      plVar3 = (longlong *)plVar13[3];
      if (plVar3 != (longlong *)0x0) {
        LOCK();
        plVar4 = plVar3 + 1;
        *(int *)plVar4 = (int)*plVar4 + -1;
        UNLOCK();
        plVar17 = local_160;
        if ((int)*plVar4 == 0) {
          (**(code **)*plVar3)(plVar3);
          LOCK();
          piVar1 = (int *)((longlong)plVar3 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          plVar17 = local_160;
          if (*piVar1 == 0) {
            (**(code **)(*plVar3 + 8))(plVar3);
            plVar17 = local_160;
          }
        }
      }
      operator_delete(plVar13);
      plVar13 = plVar15;
    } while (plVar15 != plVar17);
  }
  operator_delete(plVar17);
  plVar13 = (longlong *)*local_1b8;
  *local_1b8 = (longlong)local_1b8;
  local_1b8[1] = (longlong)local_1b8;
  plVar17 = local_1b8;
  if (plVar13 != local_1b8) {
    do {
      plVar15 = (longlong *)*plVar13;
      plVar3 = (longlong *)plVar13[3];
      if (plVar3 != (longlong *)0x0) {
        LOCK();
        plVar4 = plVar3 + 1;
        *(int *)plVar4 = (int)*plVar4 + -1;
        UNLOCK();
        plVar17 = local_1b8;
        if ((int)*plVar4 == 0) {
          (**(code **)*plVar3)(plVar3);
          LOCK();
          piVar1 = (int *)((longlong)plVar3 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          plVar17 = local_1b8;
          if (*piVar1 == 0) {
            (**(code **)(*plVar3 + 8))(plVar3);
            plVar17 = local_1b8;
          }
        }
      }
      operator_delete(plVar13);
      plVar13 = plVar15;
    } while (plVar15 != plVar17);
  }
  operator_delete(plVar17);
  plVar17 = (longlong *)*local_1a8;
  *local_1a8 = (longlong)local_1a8;
  local_1a8[1] = (longlong)local_1a8;
  plVar13 = local_1a8;
  if (plVar17 != local_1a8) {
    do {
      plVar15 = (longlong *)*plVar17;
      plVar3 = (longlong *)plVar17[3];
      if (plVar3 != (longlong *)0x0) {
        LOCK();
        plVar4 = plVar3 + 1;
        *(int *)plVar4 = (int)*plVar4 + -1;
        UNLOCK();
        plVar13 = local_1a8;
        if ((int)*plVar4 == 0) {
          (**(code **)*plVar3)(plVar3);
          LOCK();
          piVar1 = (int *)((longlong)plVar3 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          plVar13 = local_1a8;
          if (*piVar1 == 0) {
            (**(code **)(*plVar3 + 8))(plVar3);
            plVar13 = local_1a8;
          }
        }
      }
      operator_delete(plVar17);
      plVar17 = plVar15;
    } while (plVar15 != plVar13);
  }
  goto LAB_18012aa04;
code_r0x00018012a111:
  plVar15 = (longlong *)*plVar13;
  *plVar13 = (longlong)plVar13;
  plVar18 = plVar13 + 1;
  *plVar18 = (longlong)plVar13;
  local_1b0 = 0;
  if (plVar15 != plVar13) {
    do {
      plVar3 = (longlong *)*plVar15;
      plVar4 = (longlong *)plVar15[3];
      if (plVar4 != (longlong *)0x0) {
        LOCK();
        plVar5 = plVar4 + 1;
        *(int *)plVar5 = (int)*plVar5 + -1;
        UNLOCK();
        plVar13 = local_1b8;
        if ((int)*plVar5 == 0) {
          (**(code **)*plVar4)(plVar4);
          LOCK();
          piVar1 = (int *)((longlong)plVar4 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          plVar13 = local_1b8;
          if (*piVar1 == 0) {
            (**(code **)(*plVar4 + 8))(plVar4);
            plVar13 = local_1b8;
          }
        }
      }
      operator_delete(plVar15);
      plVar15 = plVar3;
    } while (plVar3 != plVar13);
  }
  plVar3 = local_180;
  plVar15 = (longlong *)*local_180;
  while (plVar15 != plVar3) {
    uVar2 = *(undefined4 *)((longlong)plVar15 + 0x1c);
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    FUN_1801115d0(&DAT_1802b2890,local_108,uVar2);
    lVar12 = FUN_180072ee0();
    plVar4 = local_100;
    if (local_1b0 == 0x7fffffffffffffe) {
      std::_Xlength_error("list<T> too long");
      goto LAB_18012a440;
    }
    local_1b0 = local_1b0 + 1;
    *plVar18 = lVar12;
    **(longlong **)(lVar12 + 8) = lVar12;
    if (local_100 != (longlong *)0x0) {
      LOCK();
      plVar5 = local_100 + 1;
      *(int *)plVar5 = (int)*plVar5 + -1;
      UNLOCK();
      plVar13 = local_1b8;
      if ((int)*plVar5 == 0) {
        (**(code **)*local_100)(local_100);
        LOCK();
        piVar1 = (int *)((longlong)plVar4 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        plVar13 = local_1b8;
        if (*piVar1 == 0) {
          (**(code **)(*plVar4 + 8))(plVar4);
          plVar13 = local_1b8;
        }
      }
    }
    if (*(char *)((longlong)plVar15 + 0x19) == '\0') {
      plVar4 = (longlong *)plVar15[2];
      if (*(char *)((longlong)plVar4 + 0x19) == '\0') {
        cVar8 = *(char *)(*plVar4 + 0x19);
        plVar15 = plVar4;
        plVar4 = (longlong *)*plVar4;
        while (cVar8 == '\0') {
          cVar8 = *(char *)(*plVar4 + 0x19);
          plVar15 = plVar4;
          plVar4 = (longlong *)*plVar4;
        }
      }
      else {
        cVar8 = *(char *)(plVar15[1] + 0x19);
        plVar5 = (longlong *)plVar15[1];
        plVar4 = plVar15;
        while ((plVar15 = plVar5, cVar8 == '\0' && (plVar4 == (longlong *)plVar15[2]))) {
          cVar8 = *(char *)(plVar15[1] + 0x19);
          plVar5 = (longlong *)plVar15[1];
          plVar4 = plVar15;
        }
      }
    }
  }
  FUN_18001ee90(&local_1a8);
  plVar4 = local_190;
  plVar3 = local_1a8;
  plVar15 = (longlong *)*local_190;
  while (plVar15 != plVar4) {
    uVar2 = *(undefined4 *)((longlong)plVar15 + 0x1c);
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    FUN_18010aa90(&DAT_1802b2890,local_f0,uVar2);
    lVar12 = FUN_180072ee0();
    plVar13 = local_e8;
    if (local_1a0 == 0x7fffffffffffffe) goto LAB_18012a440;
    local_1a0 = local_1a0 + 1;
    plVar3[1] = lVar12;
    **(longlong **)(lVar12 + 8) = lVar12;
    if (local_e8 != (longlong *)0x0) {
      LOCK();
      plVar5 = local_e8 + 1;
      *(int *)plVar5 = (int)*plVar5 + -1;
      UNLOCK();
      if ((int)*plVar5 == 0) {
        (**(code **)*local_e8)(local_e8);
        LOCK();
        piVar1 = (int *)((longlong)plVar13 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*plVar13 + 8))(plVar13);
        }
      }
    }
    plVar13 = local_1b8;
    if (*(char *)((longlong)plVar15 + 0x19) == '\0') {
      plVar5 = (longlong *)plVar15[2];
      if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
        cVar8 = *(char *)(*plVar5 + 0x19);
        plVar15 = plVar5;
        plVar5 = (longlong *)*plVar5;
        while (cVar8 == '\0') {
          cVar8 = *(char *)(*plVar5 + 0x19);
          plVar15 = plVar5;
          plVar5 = (longlong *)*plVar5;
        }
      }
      else {
        cVar8 = *(char *)(plVar15[1] + 0x19);
        plVar7 = (longlong *)plVar15[1];
        plVar5 = plVar15;
        while ((plVar15 = plVar7, cVar8 == '\0' && (plVar5 == (longlong *)plVar15[2]))) {
          cVar8 = *(char *)(plVar15[1] + 0x19);
          plVar7 = (longlong *)plVar15[1];
          plVar5 = plVar15;
        }
      }
    }
  }
  FUN_18006f0c0(&local_170,local_110,*local_170,local_170);
  operator_delete(local_170);
  FUN_18006f0c0(&local_190,local_d0,*local_190,local_190);
  operator_delete(local_190);
  FUN_18006f0c0(&local_180,local_f8,*local_180,local_180);
  operator_delete(local_180);
  local_198 = local_198 + 1;
  local_148 = local_148 + 1;
  plVar17 = plVar17 + 1;
  param_3 = local_140;
  iVar14 = local_150;
  if (local_120 <= local_148) goto LAB_18012a788;
  goto LAB_180129ff3;
LAB_18012a440:
  iVar14 = (int)plVar15;
  std::_Xlength_error("list<T> too long");
LAB_18012a44e:
  cVar8 = FUN_18001dbc0(4);
  if (cVar8 != '\0') {
    uVar11 = FUN_18001db50();
    local_1d0 = (undefined1 *)CONCAT44(local_1d0._4_4_,iVar14);
    local_1d8 = (longlong **)CONCAT44(local_1d8._4_4_,0xce1);
    FUN_180015b40(uVar11,4,"[%s@%d] Get module list from group[%d] failed",
                  "CUserModuleDelegate::GetModuleHandleByName");
  }
  cVar8 = *(char *)((longlong)local_170[1] + 0x19);
  plVar13 = (longlong *)local_170[1];
  while (cVar8 == '\0') {
    FUN_18003c700(&local_170,plVar13[2]);
    plVar17 = (longlong *)*plVar13;
    operator_delete(plVar13);
    plVar13 = plVar17;
    cVar8 = *(char *)((longlong)plVar17 + 0x19);
  }
  local_170[1] = local_170;
  *local_170 = local_170;
  local_170[2] = local_170;
  local_168 = 0;
  operator_delete(local_170);
  cVar8 = *(char *)(local_190[1] + 0x19);
  plVar13 = (longlong *)local_190[1];
  while (cVar8 == '\0') {
    FUN_18003c700(&local_190,plVar13[2]);
    plVar17 = (longlong *)*plVar13;
    operator_delete(plVar13);
    plVar13 = plVar17;
    cVar8 = *(char *)((longlong)plVar17 + 0x19);
  }
  local_190[1] = (longlong)local_190;
  *local_190 = (longlong)local_190;
  local_190[2] = (longlong)local_190;
  local_188 = 0;
  operator_delete(local_190);
  cVar8 = *(char *)(local_180[1] + 0x19);
  plVar13 = (longlong *)local_180[1];
  while (cVar8 == '\0') {
    FUN_18003c700(&local_180,plVar13[2]);
    plVar17 = (longlong *)*plVar13;
    operator_delete(plVar13);
    plVar13 = plVar17;
    cVar8 = *(char *)((longlong)plVar17 + 0x19);
  }
  local_180[1] = (longlong)local_180;
  *local_180 = (longlong)local_180;
  local_180[2] = (longlong)local_180;
  local_178 = 0;
  operator_delete(local_180);
LAB_18012a9cb:
  FUN_18001ee90(&local_160);
  operator_delete(local_160);
  FUN_18001ee90(&local_1b8);
  operator_delete(local_1b8);
  FUN_18001ee90(&local_1a8);
  plVar13 = local_1a8;
LAB_18012aa04:
  operator_delete(plVar13);
LAB_18012aa0b:
  plVar13 = local_130;
  if (local_130 != (longlong *)0x0) {
    LOCK();
    plVar17 = local_130 + 1;
    *(int *)plVar17 = (int)*plVar17 + -1;
    UNLOCK();
    if ((int)*plVar17 == 0) {
      (**(code **)*local_130)(local_130);
      LOCK();
      piVar1 = (int *)((longlong)plVar13 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*local_130 + 8))();
      }
    }
  }
  return (ulonglong)plVar18 & 0xffffffff;
}

