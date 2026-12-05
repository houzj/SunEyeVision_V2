
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 FUN_1800405f0(undefined8 param_1,int param_2,char *param_3)

{
  int *piVar1;
  longlong *plVar2;
  undefined8 *puVar3;
  longlong *plVar4;
  longlong *plVar5;
  code *pcVar6;
  char cVar7;
  longlong *plVar8;
  longlong *plVar9;
  longlong lVar10;
  undefined8 uVar11;
  longlong lVar12;
  longlong *plVar13;
  undefined8 *puVar14;
  undefined8 *puVar15;
  longlong *plVar16;
  undefined8 *puVar17;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  undefined4 extraout_XMM0_Da_01;
  undefined4 uVar18;
  longlong *local_a0;
  undefined8 local_98;
  longlong *local_90;
  longlong local_88;
  undefined8 *local_80;
  undefined8 local_78;
  undefined8 *local_70;
  undefined8 local_68;
  longlong *local_60;
  undefined8 local_58;
  longlong local_50;
  longlong *local_48;
  
  uVar11 = 0;
  local_98 = 0;
  plVar8 = (longlong *)FUN_18001f150(param_1,0,0);
  local_a0 = plVar8;
  if (param_2 == 30000) {
    local_88 = 0;
    plVar9 = (longlong *)FUN_18001f150(extraout_XMM0_Da,0,0);
    local_90 = plVar9;
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    plVar13 = (longlong *)*plVar9;
    *plVar9 = (longlong)plVar9;
    plVar5 = plVar9 + 1;
    *plVar5 = (longlong)plVar9;
    local_88 = 0;
    if (plVar13 != plVar9) {
      do {
        plVar16 = (longlong *)*plVar13;
        plVar8 = (longlong *)plVar13[3];
        if (plVar8 != (longlong *)0x0) {
          LOCK();
          plVar4 = plVar8 + 1;
          *(int *)plVar4 = (int)*plVar4 + -1;
          UNLOCK();
          plVar9 = local_90;
          if ((int)*plVar4 == 0) {
            (**(code **)*plVar8)(plVar8);
            LOCK();
            piVar1 = (int *)((longlong)plVar8 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            plVar9 = local_90;
            if (*piVar1 == 0) {
              (**(code **)(*plVar8 + 8))(plVar8);
              plVar9 = local_90;
            }
          }
        }
        operator_delete(plVar13);
        plVar13 = plVar16;
        plVar8 = local_a0;
      } while (plVar16 != plVar9);
    }
    plVar13 = (longlong *)*DAT_1802b2890;
    if (plVar13 != DAT_1802b2890) {
      do {
        lVar12 = local_88;
        lVar10 = FUN_18001f260();
        if (lVar12 == 0x7fffffffffffffe) {
          std::_Xlength_error("list<T> too long");
          pcVar6 = (code *)swi(3);
          uVar11 = (*pcVar6)();
          return uVar11;
        }
        local_88 = lVar12 + 1;
        *plVar5 = lVar10;
        **(longlong **)(lVar10 + 8) = lVar10;
        if (*(char *)((longlong)plVar13 + 0x19) == '\0') {
          plVar16 = (longlong *)plVar13[2];
          if (*(char *)((longlong)plVar16 + 0x19) == '\0') {
            cVar7 = *(char *)(*plVar16 + 0x19);
            plVar13 = plVar16;
            plVar16 = (longlong *)*plVar16;
            while (cVar7 == '\0') {
              cVar7 = *(char *)(*plVar16 + 0x19);
              plVar13 = plVar16;
              plVar16 = (longlong *)*plVar16;
            }
          }
          else {
            cVar7 = *(char *)(plVar13[1] + 0x19);
            plVar4 = (longlong *)plVar13[1];
            plVar16 = plVar13;
            while ((plVar13 = plVar4, cVar7 == '\0' && (plVar16 == (longlong *)plVar13[2]))) {
              cVar7 = *(char *)(plVar13[1] + 0x19);
              plVar4 = (longlong *)plVar13[1];
              plVar16 = plVar13;
            }
          }
        }
      } while (plVar13 != DAT_1802b2890);
    }
    uVar11 = 0;
    plVar13 = (longlong *)*plVar9;
    if (plVar13 != plVar9) {
      do {
        local_78 = 0;
        local_80 = (undefined8 *)FUN_18001f150();
        local_58 = 0;
        local_60 = (longlong *)FUN_18001f150(extraout_XMM0_Da_00,0,0);
        local_68 = 0;
        local_70 = (undefined8 *)FUN_18001f150(extraout_XMM0_Da_01,0,0);
        uVar18 = *(undefined4 *)(plVar13[2] + 0x50);
        if ((DAT_1802b2888 & 1) == 0) {
          DAT_1802b2888 = DAT_1802b2888 | 1;
          FUN_180108350();
          atexit(thunk_FUN_180108610);
        }
        FUN_180115850(&DAT_1802b2890,uVar18,&local_80,&local_60,&local_70);
        puVar14 = local_80;
        FUN_18001f1b0(&local_a0,plVar8,*local_80,local_80);
        puVar15 = local_70;
        FUN_18001f1b0(&local_a0,local_a0,*local_70,local_70);
        *(bool *)(plVar13[2] + 0x1a9) = param_3[1] != '\0';
        puVar17 = (undefined8 *)*puVar15;
        *puVar15 = puVar15;
        puVar15[1] = puVar15;
        local_68 = 0;
        if (puVar17 != puVar15) {
          do {
            puVar3 = (undefined8 *)*puVar17;
            plVar8 = (longlong *)puVar17[3];
            if (plVar8 != (longlong *)0x0) {
              LOCK();
              plVar9 = plVar8 + 1;
              *(int *)plVar9 = (int)*plVar9 + -1;
              UNLOCK();
              puVar15 = local_70;
              if ((int)*plVar9 == 0) {
                (**(code **)*plVar8)(plVar8);
                LOCK();
                piVar1 = (int *)((longlong)plVar8 + 0xc);
                *piVar1 = *piVar1 + -1;
                UNLOCK();
                puVar15 = local_70;
                if (*piVar1 == 0) {
                  (**(code **)(*plVar8 + 8))(plVar8);
                  puVar15 = local_70;
                }
              }
            }
            operator_delete(puVar17);
            puVar14 = local_80;
            plVar9 = local_90;
            puVar17 = puVar3;
          } while (puVar3 != puVar15);
        }
        operator_delete(puVar15);
        plVar8 = (longlong *)*local_60;
        *local_60 = (longlong)local_60;
        local_60[1] = (longlong)local_60;
        local_58 = 0;
        plVar16 = local_60;
        if (plVar8 != local_60) {
          do {
            plVar4 = (longlong *)*plVar8;
            plVar9 = (longlong *)plVar8[3];
            if (plVar9 != (longlong *)0x0) {
              LOCK();
              plVar2 = plVar9 + 1;
              *(int *)plVar2 = (int)*plVar2 + -1;
              UNLOCK();
              plVar16 = local_60;
              if ((int)*plVar2 == 0) {
                (**(code **)*plVar9)(plVar9);
                LOCK();
                piVar1 = (int *)((longlong)plVar9 + 0xc);
                *piVar1 = *piVar1 + -1;
                UNLOCK();
                plVar16 = local_60;
                if (*piVar1 == 0) {
                  (**(code **)(*plVar9 + 8))(plVar9);
                  plVar16 = local_60;
                }
              }
            }
            operator_delete(plVar8);
            puVar14 = local_80;
            plVar9 = local_90;
            plVar8 = plVar4;
          } while (plVar4 != plVar16);
        }
        operator_delete(plVar16);
        puVar17 = (undefined8 *)*puVar14;
        *puVar14 = puVar14;
        puVar14[1] = puVar14;
        local_78 = 0;
        if (puVar17 != puVar14) {
          do {
            puVar15 = (undefined8 *)*puVar17;
            plVar8 = (longlong *)puVar17[3];
            if (plVar8 != (longlong *)0x0) {
              LOCK();
              plVar9 = plVar8 + 1;
              *(int *)plVar9 = (int)*plVar9 + -1;
              UNLOCK();
              puVar14 = local_80;
              if ((int)*plVar9 == 0) {
                (**(code **)*plVar8)(plVar8);
                LOCK();
                piVar1 = (int *)((longlong)plVar8 + 0xc);
                *piVar1 = *piVar1 + -1;
                UNLOCK();
                puVar14 = local_80;
                if (*piVar1 == 0) {
                  (**(code **)(*plVar8 + 8))(plVar8);
                  puVar14 = local_80;
                }
              }
            }
            operator_delete(puVar17);
            plVar9 = local_90;
            puVar17 = puVar15;
          } while (puVar15 != puVar14);
        }
        operator_delete(puVar14);
        plVar13 = (longlong *)*plVar13;
        plVar8 = local_a0;
      } while (plVar13 != plVar9);
    }
    plVar13 = (longlong *)*plVar9;
    *plVar9 = (longlong)plVar9;
    *plVar5 = (longlong)plVar9;
    if (plVar13 != plVar9) {
      do {
        plVar5 = (longlong *)*plVar13;
        plVar8 = (longlong *)plVar13[3];
        if (plVar8 != (longlong *)0x0) {
          LOCK();
          plVar16 = plVar8 + 1;
          *(int *)plVar16 = (int)*plVar16 + -1;
          UNLOCK();
          plVar9 = local_90;
          if ((int)*plVar16 == 0) {
            (**(code **)*plVar8)(plVar8);
            LOCK();
            piVar1 = (int *)((longlong)plVar8 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            plVar9 = local_90;
            if (*piVar1 == 0) {
              (**(code **)(*plVar8 + 8))(plVar8);
              plVar9 = local_90;
            }
          }
        }
        operator_delete(plVar13);
        plVar13 = plVar5;
        plVar8 = local_a0;
      } while (plVar5 != plVar9);
    }
    operator_delete(plVar9);
  }
  else {
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    uVar18 = FUN_18010ab20(&DAT_1802b2890,&local_50,param_2);
    if (local_50 == 0) {
      cVar7 = FUN_18001dbc0(4);
      if (cVar7 != '\0') {
        if ((DAT_1802b2218 & 1) == 0) {
          DAT_1802b2218 = DAT_1802b2218 | 1;
          _DAT_1802b2230 = 1;
          DAT_1802b2238 = 0;
          DAT_1802b2240 = 0;
          uRam00000001802b2248 = 0;
          DAT_1802b2250 = 0;
          uRam00000001802b2258 = 0;
          DAT_1802b2260 = 0;
          uRam00000001802b2268 = 0;
          _DAT_1802b2270 = 0;
          atexit(thunk_FUN_18001da80);
        }
        FUN_180015b40(&DAT_1802b2230,4,"[%s@%d] Did not find the module node, moduleId=%d",
                      "CControlDelegate::SetModuleState",0x10d,param_2);
      }
      uVar11 = 0xe0000302;
    }
    else {
      lVar12 = FUN_18001f260(uVar18,plVar8,plVar8[1],&local_50);
      local_98 = 1;
      plVar8[1] = lVar12;
      **(longlong **)(lVar12 + 8) = lVar12;
    }
    plVar9 = local_48;
    if (local_48 != (longlong *)0x0) {
      LOCK();
      plVar5 = local_48 + 1;
      *(int *)plVar5 = (int)*plVar5 + -1;
      UNLOCK();
      plVar8 = local_a0;
      if ((int)*plVar5 == 0) {
        (**(code **)*local_48)(local_48);
        LOCK();
        piVar1 = (int *)((longlong)plVar9 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        plVar8 = local_a0;
        if (*piVar1 == 0) {
          (**(code **)(*local_48 + 8))();
          plVar8 = local_a0;
        }
      }
    }
  }
  for (plVar9 = (longlong *)*plVar8; plVar9 != plVar8; plVar9 = (longlong *)*plVar9) {
    *(bool *)(plVar9[2] + 0x82) = *param_3 != '\0';
    *(bool *)(plVar9[2] + 0x80) = param_3[1] != '\0';
  }
  plVar9 = (longlong *)*plVar8;
  *plVar8 = (longlong)plVar8;
  plVar8[1] = (longlong)plVar8;
  if (plVar9 != plVar8) {
    do {
      plVar5 = (longlong *)*plVar9;
      plVar13 = (longlong *)plVar9[3];
      if (plVar13 != (longlong *)0x0) {
        LOCK();
        plVar16 = plVar13 + 1;
        *(int *)plVar16 = (int)*plVar16 + -1;
        UNLOCK();
        plVar8 = local_a0;
        if ((int)*plVar16 == 0) {
          (**(code **)*plVar13)(plVar13);
          LOCK();
          piVar1 = (int *)((longlong)plVar13 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          plVar8 = local_a0;
          if (*piVar1 == 0) {
            (**(code **)(*plVar13 + 8))(plVar13);
            plVar8 = local_a0;
          }
        }
      }
      operator_delete(plVar9);
      plVar9 = plVar5;
    } while (plVar5 != plVar8);
  }
  operator_delete(plVar8);
  return uVar11;
}

