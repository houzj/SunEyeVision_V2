
/* WARNING: Removing unreachable block (ram,0x00018010e83f) */
/* WARNING: Removing unreachable block (ram,0x00018010e844) */
/* WARNING: Removing unreachable block (ram,0x00018010e84d) */
/* WARNING: Removing unreachable block (ram,0x00018010e871) */
/* WARNING: Removing unreachable block (ram,0x00018010e87b) */
/* WARNING: Removing unreachable block (ram,0x00018010e880) */
/* WARNING: Removing unreachable block (ram,0x00018010e886) */
/* WARNING: Removing unreachable block (ram,0x00018010e893) */
/* WARNING: Removing unreachable block (ram,0x00018010e857) */
/* WARNING: Removing unreachable block (ram,0x00018010e863) */
/* WARNING: Removing unreachable block (ram,0x00018010e86f) */
/* WARNING: Removing unreachable block (ram,0x00018010e896) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 FUN_18010e0c0(longlong param_1,undefined4 param_2)

{
  int *piVar1;
  char cVar2;
  int iVar3;
  longlong *plVar4;
  longlong lVar5;
  code *pcVar6;
  longlong *plVar7;
  longlong *plVar8;
  longlong lVar9;
  longlong *plVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  undefined8 **ppuVar13;
  longlong lVar14;
  undefined8 uVar15;
  undefined8 *puVar16;
  longlong *plVar17;
  undefined8 *puVar18;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  undefined4 uVar19;
  undefined4 extraout_XMM0_Da_01;
  undefined4 extraout_XMM0_Da_02;
  undefined4 extraout_XMM0_Da_03;
  undefined4 extraout_XMM0_Da_04;
  undefined4 local_res10 [2];
  int local_res18 [2];
  int local_res20 [2];
  longlong local_d0;
  undefined8 *local_c8;
  undefined8 local_c0;
  longlong *local_b8;
  longlong local_b0;
  int local_a8 [2];
  undefined8 *local_a0;
  undefined8 *local_98;
  undefined8 *local_90;
  longlong *local_88;
  int *local_80;
  undefined8 local_78;
  int *local_70;
  longlong *local_68;
  undefined1 local_58 [24];
  
  local_78 = 0xfffffffffffffffe;
  local_res10[0] = param_2;
  plVar7 = (longlong *)FUN_18009e380(param_1 + 0x20,local_res10);
  local_d0 = 0;
  plVar8 = (longlong *)FUN_180082170(extraout_XMM0_Da,0,0);
  plVar10 = *(longlong **)*plVar7;
  uVar19 = extraout_XMM0_Da_00;
  if (plVar10 != (longlong *)*plVar7) {
    do {
      local_res18[0] = *(int *)((longlong)plVar10 + 0x1c);
      puVar18 = *(undefined8 **)(param_1 + 0xb0);
      cVar2 = *(char *)((longlong)puVar18[1] + 0x19);
      puVar11 = puVar18;
      puVar16 = (undefined8 *)puVar18[1];
      while (cVar2 == '\0') {
        if (*(int *)(puVar16 + 4) < local_res18[0]) {
          puVar12 = (undefined8 *)puVar16[2];
          puVar16 = puVar11;
        }
        else {
          puVar12 = (undefined8 *)*puVar16;
        }
        puVar11 = puVar16;
        puVar16 = puVar12;
        cVar2 = *(char *)((longlong)puVar12 + 0x19);
      }
      if ((puVar11 == puVar18) || (local_res18[0] < *(int *)(puVar11 + 4))) {
        local_80 = local_res18;
        lVar9 = FUN_180085750(param_1 + 0xb0,local_res18[0],&local_80);
        uVar19 = FUN_180085790(param_1 + 0xb0,&local_98,puVar11,lVar9 + 0x20,lVar9);
        puVar11 = local_98;
      }
      plVar4 = (longlong *)puVar11[6];
      local_70 = (int *)puVar11[5];
      if (plVar4 != (longlong *)0x0) {
        LOCK();
        *(int *)(plVar4 + 1) = (int)plVar4[1] + 1;
        UNLOCK();
      }
      local_68 = plVar4;
      if (local_70 == (int *)0x0) {
LAB_18010e34b:
        if (plVar4 != (longlong *)0x0) {
          LOCK();
          plVar10 = plVar4 + 1;
          *(int *)plVar10 = (int)*plVar10 + -1;
          UNLOCK();
          if ((int)*plVar10 == 0) {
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
        break;
      }
      local_a8[0] = *local_70;
      if (local_a8[0] == 0) {
        lVar9 = FUN_18011ca20(uVar19,plVar8,plVar8[1],local_res18);
        if (local_d0 == 0xaaaaaaaaaaaaaa9) {
          std::_Xlength_error("list<T> too long");
          pcVar6 = (code *)swi(3);
          uVar15 = (*pcVar6)();
          return uVar15;
        }
        plVar8[1] = lVar9;
        uVar19 = extraout_XMM0_Da_01;
      }
      else {
        plVar17 = (longlong *)*plVar8;
        if (plVar17 == plVar8) {
LAB_18010e228:
          lVar9 = FUN_18011ca20(uVar19,plVar8,plVar8[1],local_a8);
          if (local_d0 == 0xaaaaaaaaaaaaaa9) {
            std::_Xlength_error("list<T> too long");
            pcVar6 = (code *)swi(3);
            uVar15 = (*pcVar6)();
            return uVar15;
          }
          local_d0 = local_d0 + 1;
          plVar8[1] = lVar9;
          **(longlong **)(lVar9 + 8) = lVar9;
          plVar17 = (longlong *)plVar8[1];
          uVar19 = extraout_XMM0_Da_02;
        }
        else {
          do {
            if ((int)plVar17[2] == local_a8[0]) break;
            plVar17 = (longlong *)*plVar17;
          } while (plVar17 != plVar8);
          if (plVar17 == plVar8) goto LAB_18010e228;
        }
        lVar9 = FUN_18011ca20(uVar19,plVar17,plVar17[1],local_res18);
        if (local_d0 == 0xaaaaaaaaaaaaaa9) {
          std::_Xlength_error("list<T> too long");
          goto LAB_18010e34b;
        }
        plVar17[1] = lVar9;
        uVar19 = extraout_XMM0_Da_03;
      }
      local_d0 = local_d0 + 1;
      **(longlong **)(lVar9 + 8) = lVar9;
      if (plVar4 != (longlong *)0x0) {
        LOCK();
        plVar17 = plVar4 + 1;
        *(int *)plVar17 = (int)*plVar17 + -1;
        UNLOCK();
        if ((int)*plVar17 == 0) {
          uVar19 = (**(code **)*plVar4)(plVar4);
          LOCK();
          piVar1 = (int *)((longlong)plVar4 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            uVar19 = (**(code **)(*plVar4 + 8))(plVar4);
          }
        }
      }
      if (*(char *)((longlong)plVar10 + 0x19) == '\0') {
        plVar4 = (longlong *)plVar10[2];
        if (*(char *)((longlong)plVar4 + 0x19) == '\0') {
          cVar2 = *(char *)(*plVar4 + 0x19);
          plVar10 = plVar4;
          plVar4 = (longlong *)*plVar4;
          while (cVar2 == '\0') {
            cVar2 = *(char *)(*plVar4 + 0x19);
            plVar10 = plVar4;
            plVar4 = (longlong *)*plVar4;
          }
        }
        else {
          cVar2 = *(char *)(plVar10[1] + 0x19);
          plVar17 = (longlong *)plVar10[1];
          plVar4 = plVar10;
          while ((plVar10 = plVar17, cVar2 == '\0' && (plVar4 == (longlong *)plVar10[2]))) {
            cVar2 = *(char *)(plVar10[1] + 0x19);
            plVar17 = (longlong *)plVar10[1];
            plVar4 = plVar10;
          }
        }
      }
    } while (plVar10 != (longlong *)*plVar7);
  }
  lVar9 = 0;
  local_c8 = (undefined8 *)0x0;
  local_c0 = 0;
  local_c8 = (undefined8 *)FUN_180079120(&local_c8);
  local_b0 = 0;
  plVar10 = (longlong *)FUN_180082170(extraout_XMM0_Da_04,0,0);
  local_88 = plVar8;
  puVar18 = local_c8;
  local_b8 = plVar10;
  if (plVar8 != (longlong *)*plVar8) {
    do {
      plVar7 = local_88 + 1;
      local_res20[0] = *(int *)(*plVar7 + 0x10);
      puVar11 = (undefined8 *)puVar18[1];
      puVar16 = puVar18;
      if (*(char *)((longlong)puVar11 + 0x19) == '\0') {
        do {
          if (*(int *)((longlong)puVar11 + 0x1c) < local_res20[0]) {
            puVar12 = (undefined8 *)puVar11[2];
          }
          else {
            puVar12 = (undefined8 *)*puVar11;
            puVar16 = puVar11;
          }
          puVar11 = puVar12;
        } while (*(char *)((longlong)puVar12 + 0x19) == '\0');
        if ((puVar16 == puVar18) || (local_res20[0] < *(int *)((longlong)puVar16 + 0x1c)))
        goto LAB_18010e40b;
        local_90 = puVar16;
        ppuVar13 = &local_90;
      }
      else {
LAB_18010e40b:
        local_a0 = puVar18;
        ppuVar13 = &local_a0;
      }
      if (*ppuVar13 == puVar18) {
        lVar5 = *plVar10;
        lVar14 = FUN_18011ca20(puVar16,lVar5,*(undefined8 *)(lVar5 + 8),local_res20);
        if (lVar9 == 0xaaaaaaaaaaaaaa9) {
          std::_Xlength_error("list<T> too long");
          pcVar6 = (code *)swi(3);
          uVar15 = (*pcVar6)();
          return uVar15;
        }
        lVar9 = lVar9 + 1;
        *(longlong *)(lVar5 + 8) = lVar14;
        **(longlong **)(lVar14 + 8) = lVar14;
        local_b0 = lVar9;
        FUN_180071bb0(&local_c8,local_58,0,local_res20,DAT_1802b2205);
        puVar18 = local_c8;
      }
      local_88 = (longlong *)*plVar7;
    } while (local_88 != (longlong *)*plVar8);
  }
  if ((DAT_1802b2218 & 1) == 0) {
    DAT_1802b2218 = DAT_1802b2218 | 1;
    _DAT_1802b2230 = 1;
    DAT_1802b2238 = 0;
    DAT_1802b2240 = (longlong *)0x0;
    uRam00000001802b2248 = 0;
    DAT_1802b2250 = 0;
    uRam00000001802b2258 = 0;
    DAT_1802b2260 = 0;
    uRam00000001802b2268 = 0;
    _DAT_1802b2270 = 0;
    atexit(thunk_FUN_18001da80);
  }
  plVar7 = DAT_1802b2240;
  lVar9 = DAT_1802b2238;
  if (DAT_1802b2240 != (longlong *)0x0) {
    LOCK();
    *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
    UNLOCK();
    plVar10 = local_b8;
  }
  if (lVar9 == 0) {
    if (plVar7 != (longlong *)0x0) {
      LOCK();
      plVar4 = plVar7 + 1;
      *(int *)plVar4 = (int)*plVar4 + -1;
      UNLOCK();
      plVar10 = local_b8;
      if ((int)*plVar4 == 0) {
        (**(code **)*plVar7)(plVar7);
        LOCK();
        piVar1 = (int *)((longlong)plVar7 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        plVar10 = local_b8;
        if (*piVar1 == 0) {
          (**(code **)(*plVar7 + 8))(plVar7);
          plVar10 = local_b8;
        }
      }
    }
  }
  else {
    iVar3 = *(int *)(lVar9 + 0x40);
    if (plVar7 != (longlong *)0x0) {
      LOCK();
      plVar10 = plVar7 + 1;
      *(int *)plVar10 = (int)*plVar10 + -1;
      UNLOCK();
      if ((int)*plVar10 == 0) {
        (**(code **)*plVar7)(plVar7);
        LOCK();
        piVar1 = (int *)((longlong)plVar7 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*plVar7 + 8))(plVar7);
        }
      }
    }
    plVar10 = local_b8;
    if (iVar3 < 3) {
      if ((DAT_1802b2218 & 1) == 0) {
        DAT_1802b2218 = DAT_1802b2218 | 1;
        _DAT_1802b2230 = 1;
        DAT_1802b2238 = 0;
        DAT_1802b2240 = (longlong *)0x0;
        uRam00000001802b2248 = 0;
        DAT_1802b2250 = 0;
        uRam00000001802b2258 = 0;
        DAT_1802b2260 = 0;
        uRam00000001802b2268 = 0;
        _DAT_1802b2270 = 0;
        atexit(thunk_FUN_18001da80);
      }
      FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] Loop list for updating, number=%d",
                    "CTopoDataMgr::UpdateLoopTopology",0x3d9,local_b0);
      plVar10 = local_b8;
    }
  }
  plVar7 = (longlong *)*plVar10;
  if (plVar7 != plVar10) {
    do {
      if ((DAT_1802b2218 & 1) == 0) {
        DAT_1802b2218 = DAT_1802b2218 | 1;
        _DAT_1802b2230 = 1;
        DAT_1802b2238 = 0;
        DAT_1802b2240 = (longlong *)0x0;
        uRam00000001802b2248 = 0;
        DAT_1802b2250 = 0;
        uRam00000001802b2258 = 0;
        DAT_1802b2260 = 0;
        uRam00000001802b2268 = 0;
        _DAT_1802b2270 = 0;
        atexit(thunk_FUN_18001da80);
      }
      plVar4 = DAT_1802b2240;
      lVar9 = DAT_1802b2238;
      if (DAT_1802b2240 != (longlong *)0x0) {
        LOCK();
        *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
        UNLOCK();
        plVar10 = local_b8;
      }
      if (lVar9 == 0) {
        if (plVar4 != (longlong *)0x0) {
          LOCK();
          plVar17 = plVar4 + 1;
          *(int *)plVar17 = (int)*plVar17 + -1;
          UNLOCK();
          plVar10 = local_b8;
          if ((int)*plVar17 == 0) {
            (**(code **)*plVar4)(plVar4);
            LOCK();
            piVar1 = (int *)((longlong)plVar4 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            plVar10 = local_b8;
            if (*piVar1 == 0) {
              (**(code **)(*plVar4 + 8))(plVar4);
              plVar10 = local_b8;
            }
          }
        }
      }
      else {
        iVar3 = *(int *)(lVar9 + 0x40);
        if (plVar4 != (longlong *)0x0) {
          LOCK();
          plVar10 = plVar4 + 1;
          *(int *)plVar10 = (int)*plVar10 + -1;
          UNLOCK();
          if ((int)*plVar10 == 0) {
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
        plVar10 = local_b8;
        if (iVar3 < 3) {
          if ((DAT_1802b2218 & 1) == 0) {
            DAT_1802b2218 = DAT_1802b2218 | 1;
            _DAT_1802b2230 = 1;
            DAT_1802b2238 = 0;
            DAT_1802b2240 = (longlong *)0x0;
            uRam00000001802b2248 = 0;
            DAT_1802b2250 = 0;
            uRam00000001802b2258 = 0;
            DAT_1802b2260 = 0;
            uRam00000001802b2268 = 0;
            _DAT_1802b2270 = 0;
            atexit(thunk_FUN_18001da80);
          }
          FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] %d","CTopoDataMgr::UpdateLoopTopology",0x3dc,
                        (int)plVar7[2]);
          plVar10 = local_b8;
        }
      }
      plVar7 = (longlong *)*plVar7;
    } while (plVar7 != plVar10);
  }
  for (plVar7 = (longlong *)*plVar10; plVar7 != plVar10; plVar7 = (longlong *)*plVar7) {
    FUN_18010f330(param_1,(int)plVar7[2]);
  }
  FUN_180117100(param_1,local_res10[0],&local_b8);
  plVar7 = (longlong *)*plVar10;
  *plVar10 = (longlong)plVar10;
  plVar10[1] = (longlong)plVar10;
  while (plVar7 != plVar10) {
    plVar4 = (longlong *)*plVar7;
    operator_delete(plVar7);
    plVar7 = plVar4;
  }
  operator_delete(plVar10);
  cVar2 = *(char *)((longlong)local_c8[1] + 0x19);
  plVar10 = (longlong *)local_c8[1];
  while (cVar2 == '\0') {
    FUN_18003c700(&local_c8,plVar10[2]);
    plVar7 = (longlong *)*plVar10;
    operator_delete(plVar10);
    plVar10 = plVar7;
    cVar2 = *(char *)((longlong)plVar7 + 0x19);
  }
  local_c8[1] = local_c8;
  *local_c8 = local_c8;
  local_c8[2] = local_c8;
  local_c0 = 0;
  operator_delete(local_c8);
  plVar10 = (longlong *)*plVar8;
  *plVar8 = (longlong)plVar8;
  plVar8[1] = (longlong)plVar8;
  while (plVar10 != plVar8) {
    plVar7 = (longlong *)*plVar10;
    operator_delete(plVar10);
    plVar10 = plVar7;
  }
  operator_delete(plVar8);
  return 0;
}

