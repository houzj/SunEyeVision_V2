
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

ulonglong FUN_1800cd350(longlong param_1,undefined4 param_2,int param_3,undefined8 param_4,
                       int param_5)

{
  longlong *plVar1;
  int *piVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  longlong *plVar5;
  code *pcVar6;
  bool bVar7;
  char cVar8;
  uint uVar9;
  undefined8 uVar10;
  longlong lVar11;
  void *pvVar12;
  longlong lVar13;
  undefined8 **ppuVar14;
  undefined8 *puVar15;
  undefined8 *puVar16;
  int iVar17;
  int iVar18;
  ulonglong uVar19;
  bool bVar20;
  undefined8 extraout_XMM0_Qa;
  undefined1 auStack_178 [32];
  longlong *local_158;
  int local_150;
  undefined8 *local_148;
  longlong *local_138;
  longlong *local_130;
  longlong local_128;
  longlong *local_120;
  int local_118;
  undefined1 local_114;
  int local_110 [2];
  undefined8 local_108;
  longlong *plStack_100;
  int local_f8;
  int local_f0;
  undefined8 local_e8;
  longlong *plStack_e0;
  undefined4 local_d8 [2];
  undefined8 local_d0;
  undefined8 local_c8;
  longlong *plStack_c0;
  undefined8 *local_b8;
  undefined8 *local_b0;
  undefined8 *local_a8;
  longlong local_a0;
  undefined8 *local_98;
  undefined8 local_90;
  undefined1 local_88 [32];
  longlong *local_68;
  void *local_60 [3];
  ulonglong local_48;
  ulonglong local_40;
  
  local_90 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_178;
  FUN_1800cb190(param_1,&local_128);
  plVar5 = local_120;
  if (local_128 == 0) {
    if (local_120 == (longlong *)0x0) {
      return 0xe0000302;
    }
    LOCK();
    plVar1 = local_120 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 != 0) {
      return 0xe0000302;
    }
    (**(code **)*local_120)(local_120);
    LOCK();
    piVar2 = (int *)((longlong)plVar5 + 0xc);
    *piVar2 = *piVar2 + -1;
    iVar17 = *piVar2;
    UNLOCK();
    goto LAB_1800cd3bf;
  }
  FUN_1800f9c40(local_128,&local_138);
  if (local_138 == (longlong *)0x0) goto LAB_1800cd3e9;
  local_158 = local_138;
  uVar9 = FUN_1800cc5c0(param_1,param_2,param_3,param_5);
  uVar19 = (ulonglong)uVar9;
  if (uVar9 == 0) {
    puVar3 = *(undefined8 **)(param_1 + 0x88);
    cVar8 = *(char *)((longlong)puVar3[1] + 0x19);
    puVar4 = puVar3;
    puVar16 = (undefined8 *)puVar3[1];
    while (cVar8 == '\0') {
      if (*(int *)(puVar16 + 4) < param_3) {
        puVar15 = (undefined8 *)puVar16[2];
        puVar16 = puVar4;
      }
      else {
        puVar15 = (undefined8 *)*puVar16;
      }
      puVar4 = puVar16;
      puVar16 = puVar15;
      cVar8 = *(char *)((longlong)puVar15 + 0x19);
    }
    if ((puVar4 == puVar3) || (param_3 < *(int *)(puVar4 + 4))) {
      local_98 = puVar3;
      ppuVar14 = &local_98;
    }
    else {
      local_b0 = puVar4;
      ppuVar14 = &local_b0;
    }
    if (*ppuVar14 == puVar3) {
      cVar8 = FUN_18001dbc0(4);
      if (cVar8 != '\0') {
        uVar10 = FUN_18001db50();
        local_158 = (longlong *)CONCAT44(local_158._4_4_,0x47e);
        local_150 = param_3;
        FUN_180015b40(uVar10,4,"[%s@%d] Module id is not correct, id=%d",
                      "CModuleRstCache::GeneratePBResult");
      }
    }
    else {
      local_d0 = (*ppuVar14)[5];
      iVar17 = _Mtx_lock();
      if (iVar17 != 0) {
        std::_Throw_C_error(iVar17);
      }
      puVar3 = *(undefined8 **)(param_1 + 0x60);
      cVar8 = *(char *)((longlong)puVar3[1] + 0x19);
      puVar4 = puVar3;
      puVar16 = (undefined8 *)puVar3[1];
      while (cVar8 == '\0') {
        if (*(int *)(puVar16 + 4) < param_3) {
          puVar15 = (undefined8 *)puVar16[2];
          puVar16 = puVar4;
        }
        else {
          puVar15 = (undefined8 *)*puVar16;
        }
        puVar4 = puVar16;
        puVar16 = puVar15;
        cVar8 = *(char *)((longlong)puVar15 + 0x19);
      }
      if ((puVar4 == puVar3) || (param_3 < *(int *)(puVar4 + 4))) {
        local_b8 = puVar3;
        ppuVar14 = &local_b8;
      }
      else {
        local_a8 = puVar4;
        ppuVar14 = &local_a8;
      }
      puVar4 = *ppuVar14;
      if (puVar4 != puVar3) {
        local_118 = *(int *)(puVar4 + 7);
        bVar20 = false;
        if (puVar4[6] != 0) {
          plVar5 = *(longlong **)(*(longlong *)puVar4[5] + 0x18);
          lVar11 = *(longlong *)(*(longlong *)puVar4[5] + 0x10);
          if (plVar5 != (longlong *)0x0) {
            LOCK();
            *(int *)(plVar5 + 1) = (int)plVar5[1] + 1;
            UNLOCK();
          }
          lVar11 = *(longlong *)(lVar11 + 0x28);
          if (lVar11 == 0) {
            lVar11 = *(longlong *)(DAT_1802b2080 + 0x28);
          }
          bVar20 = *(int *)(lVar11 + 0x24) == param_5;
          if (plVar5 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar5 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar5)(plVar5);
              LOCK();
              piVar2 = (int *)((longlong)plVar5 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar5 + 8))(plVar5);
              }
            }
          }
        }
        local_108 = 0;
        plStack_100 = (longlong *)0x0;
        local_f8 = 0;
        local_f0 = 0;
        local_e8 = 0;
        plStack_e0 = (longlong *)0x0;
        bVar7 = false;
        if ((!bVar20) && ((ulonglong)(longlong)DAT_1802a6680 <= (ulonglong)puVar4[6])) {
          do {
            if (!bVar7) {
              lVar11 = *(longlong *)(puVar4[5] + 8);
              FUN_18007dd70(&local_e8,lVar11 + 0x30);
              local_f0 = *(int *)(lVar11 + 0x28);
              local_f8 = *(int *)(lVar11 + 0x20);
              FUN_18007dd70(&local_108,lVar11 + 0x10);
              bVar7 = true;
            }
            plVar5 = *(longlong **)(puVar4[5] + 8);
            *(longlong *)plVar5[1] = *plVar5;
            *(longlong *)(*plVar5 + 8) = plVar5[1];
            puVar4[6] = puVar4[6] + -1;
            FUN_1800cdbc0(plVar5 + 2);
            operator_delete(plVar5);
          } while ((ulonglong)(longlong)DAT_1802a6680 <= (ulonglong)puVar4[6]);
        }
        if ((ulonglong)(longlong)local_118 <= (ulonglong)puVar4[6]) {
          if (!bVar7) {
            lVar11 = *(longlong *)(puVar4[5] + 8);
            FUN_18007dd70(&local_e8,lVar11 + 0x30);
            local_f0 = *(int *)(lVar11 + 0x28);
            local_f8 = *(int *)(lVar11 + 0x20);
            FUN_18007dd70(&local_108,lVar11 + 0x10);
          }
          plVar5 = *(longlong **)(puVar4[5] + 8);
          *(longlong *)plVar5[1] = *plVar5;
          *(longlong *)(*plVar5 + 8) = plVar5[1];
          puVar4[6] = puVar4[6] + -1;
          FUN_1800cdbc0(plVar5 + 2);
          operator_delete(plVar5);
        }
        if (DAT_1802b22a0 == 0) {
          iVar17 = (**(code **)(*local_138 + 0x58))();
          if (local_f0 < iVar17) {
            iVar18 = (int)((double)iVar17 * _DAT_18023a6e8);
            local_110[0] = iVar18;
            if (-1 < iVar18) {
              local_a0 = 0;
              local_d8[0] = 0;
              pvVar12 = operator_new((longlong)iVar18);
              local_c8 = 0;
              plStack_c0 = (longlong *)0x0;
              FUN_180071f20(&local_c8,pvVar12,local_114);
              local_158 = &local_a0;
              uVar10 = FUN_1800d0f30(local_88,&local_c8,local_110,local_d8);
              FUN_1800d0f80(&local_108,uVar10);
              if (local_68 != (longlong *)0x0) {
                LOCK();
                plVar5 = local_68 + 1;
                lVar11 = *plVar5;
                *(int *)plVar5 = (int)*plVar5 + -1;
                UNLOCK();
                if ((int)lVar11 == 1) {
                  (**(code **)*local_68)(local_68);
                  LOCK();
                  piVar2 = (int *)((longlong)local_68 + 0xc);
                  iVar18 = *piVar2;
                  *piVar2 = *piVar2 + -1;
                  UNLOCK();
                  if (iVar18 == 1) {
                    (**(code **)(*local_68 + 8))(local_68);
                  }
                }
              }
              plVar5 = plStack_c0;
              if (plStack_c0 != (longlong *)0x0) {
                LOCK();
                plVar1 = plStack_c0 + 1;
                lVar11 = *plVar1;
                *(int *)plVar1 = (int)*plVar1 + -1;
                UNLOCK();
                if ((int)lVar11 == 1) {
                  (**(code **)*plStack_c0)(plStack_c0);
                  LOCK();
                  piVar2 = (int *)((longlong)plVar5 + 0xc);
                  iVar18 = *piVar2;
                  *piVar2 = *piVar2 + -1;
                  UNLOCK();
                  if (iVar18 == 1) {
                    (**(code **)(*plStack_c0 + 8))();
                  }
                }
              }
              goto LAB_1800cd9be;
            }
            cVar8 = FUN_18001dbc0(4);
            if (cVar8 != '\0') {
              uVar10 = FUN_18001db50();
              local_158 = (longlong *)CONCAT44(local_158._4_4_,0x4c6);
              local_150 = iVar18;
              FUN_180015b40(uVar10,4,"[%s@%d] Need memory too big, size=%d",
                            "CModuleRstCache::GeneratePBResult");
            }
            uVar19 = 0xe0000003;
            FUN_1800cdbc0(&local_108);
          }
          else {
LAB_1800cd9be:
            local_f8 = iVar17;
            cVar8 = FUN_1801a4930(local_138,local_e8,local_f0);
            uVar10 = extraout_XMM0_Qa;
            if (cVar8 != '\0') goto LAB_1800cda44;
            uVar19 = 0xe0000018;
            cVar8 = FUN_18001dbc0(4);
            if (cVar8 != '\0') {
              uVar10 = FUN_18001db50();
              local_158 = (longlong *)CONCAT44(local_158._4_4_,0x4de);
              local_150 = param_3;
              FUN_180015b40(uVar10,4,"[%s@%d] SerializeToArray failed, module id=%d",
                            "CModuleRstCache::GeneratePBResult");
            }
            FUN_1800cdbc0(&local_108);
          }
        }
        else {
          uVar10 = FUN_18007dd70(&local_108,&local_138);
LAB_1800cda44:
          lVar11 = *(longlong *)puVar4[5];
          lVar13 = FUN_1800d1970(uVar10,lVar11,*(undefined8 *)(lVar11 + 8),&local_108);
          plVar5 = plStack_e0;
          if (puVar4[6] == 0x3fffffffffffffe) {
            std::_Xlength_error("list<T> too long");
            pcVar6 = (code *)swi(3);
            uVar19 = (*pcVar6)();
            return uVar19;
          }
          puVar4[6] = puVar4[6] + 1;
          *(longlong *)(lVar11 + 8) = lVar13;
          **(longlong **)(lVar13 + 8) = lVar13;
          if (plStack_e0 != (longlong *)0x0) {
            LOCK();
            plVar1 = plStack_e0 + 1;
            lVar11 = *plVar1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)lVar11 == 1) {
              (**(code **)*plStack_e0)(plStack_e0);
              LOCK();
              piVar2 = (int *)((longlong)plVar5 + 0xc);
              iVar17 = *piVar2;
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (iVar17 == 1) {
                (**(code **)(*plStack_e0 + 8))();
              }
            }
          }
          plVar5 = plStack_100;
          if (plStack_100 != (longlong *)0x0) {
            LOCK();
            plVar1 = plStack_100 + 1;
            lVar11 = *plVar1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)lVar11 == 1) {
              (**(code **)*plStack_100)(plStack_100);
              LOCK();
              piVar2 = (int *)((longlong)plVar5 + 0xc);
              iVar17 = *piVar2;
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (iVar17 == 1) {
                (**(code **)(*plStack_100 + 8))();
              }
            }
          }
        }
        iVar17 = _Mtx_unlock(local_d0);
        if (iVar17 != 0) {
          std::_Throw_C_error(iVar17);
        }
        plVar5 = local_130;
        if (local_130 == (longlong *)0x0) goto LAB_1800cdb64;
        LOCK();
        plVar1 = local_130 + 1;
        lVar11 = *plVar1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)lVar11 != 1) goto LAB_1800cdb64;
        (**(code **)*local_130)(local_130);
        LOCK();
        piVar2 = (int *)((longlong)plVar5 + 0xc);
        iVar17 = *piVar2;
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        iVar17 = iVar17 + -1;
        goto LAB_1800cdb56;
      }
      iVar17 = _Mtx_unlock(local_d0);
      if (iVar17 != 0) {
        std::_Throw_C_error(iVar17);
      }
    }
LAB_1800cd3e9:
    plVar5 = local_130;
    if (local_130 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_130 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_130)(local_130);
        LOCK();
        piVar2 = (int *)((longlong)plVar5 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_130 + 8))();
        }
      }
    }
    plVar5 = local_120;
    if (local_120 == (longlong *)0x0) {
      return 0xe0000302;
    }
    LOCK();
    plVar1 = local_120 + 1;
    lVar11 = *plVar1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)lVar11 != 1) {
      return 0xe0000302;
    }
    (**(code **)*local_120)(local_120);
    LOCK();
    piVar2 = (int *)((longlong)plVar5 + 0xc);
    iVar17 = *piVar2;
    *piVar2 = *piVar2 + -1;
    UNLOCK();
    iVar17 = iVar17 + -1;
LAB_1800cd3bf:
    if (iVar17 == 0) {
      (**(code **)(*local_120 + 8))();
    }
    return 0xe0000302;
  }
  cVar8 = FUN_18001dbc0(4);
  if (cVar8 != '\0') {
    local_148 = (undefined8 *)FUN_18008f870(local_60,uVar19);
    if (0xf < (ulonglong)local_148[3]) {
      local_148 = (undefined8 *)*local_148;
    }
    uVar10 = FUN_18001db50();
    local_158 = (longlong *)CONCAT44(local_158._4_4_,0x477);
    local_150 = param_3;
    FUN_180015b40(uVar10,4,"[%s@%d] To protobuf failed, module id=%d, error code=%s",
                  "CModuleRstCache::GeneratePBResult");
    if (0xf < local_48) {
      operator_delete(local_60[0]);
    }
  }
  plVar5 = local_130;
  if (local_130 == (longlong *)0x0) goto LAB_1800cdb64;
  LOCK();
  plVar1 = local_130 + 1;
  *(int *)plVar1 = (int)*plVar1 + -1;
  UNLOCK();
  if ((int)*plVar1 != 0) goto LAB_1800cdb64;
  (**(code **)*local_130)(local_130);
  LOCK();
  piVar2 = (int *)((longlong)plVar5 + 0xc);
  *piVar2 = *piVar2 + -1;
  iVar17 = *piVar2;
  UNLOCK();
LAB_1800cdb56:
  if (iVar17 == 0) {
    (**(code **)(*local_130 + 8))();
  }
LAB_1800cdb64:
  plVar5 = local_120;
  if (local_120 == (longlong *)0x0) {
    return uVar19;
  }
  LOCK();
  plVar1 = local_120 + 1;
  lVar11 = *plVar1;
  *(int *)plVar1 = (int)*plVar1 + -1;
  UNLOCK();
  if ((int)lVar11 == 1) {
    (**(code **)*local_120)(local_120);
    LOCK();
    piVar2 = (int *)((longlong)plVar5 + 0xc);
    iVar17 = *piVar2;
    *piVar2 = *piVar2 + -1;
    UNLOCK();
    if (iVar17 == 1) {
      (**(code **)(*local_120 + 8))();
      return uVar19;
    }
    return uVar19;
  }
  return uVar19;
}

