
undefined8 FUN_180119a20(longlong param_1,int param_2,int param_3,int param_4)

{
  int *piVar1;
  longlong *plVar2;
  longlong *plVar3;
  char cVar4;
  undefined8 *puVar5;
  code *pcVar6;
  bool bVar7;
  undefined8 **ppuVar8;
  longlong **pplVar9;
  longlong lVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  undefined8 *puVar13;
  longlong *plVar14;
  undefined8 uVar15;
  undefined4 local_res8;
  int local_resc;
  int local_res18 [4];
  longlong *local_c8;
  longlong *plStack_c0;
  longlong *local_b8;
  longlong *plStack_b0;
  undefined4 local_a8;
  int local_a4;
  longlong local_a0;
  longlong *local_98;
  longlong local_90;
  longlong *local_88;
  undefined8 *local_80;
  int *local_78;
  undefined8 *local_70;
  undefined8 *local_68 [2];
  longlong *local_58;
  undefined8 local_50;
  undefined1 local_48 [8];
  longlong *local_40;
  
  local_50 = 0xfffffffffffffffe;
  uVar15 = 0;
  plVar3 = (longlong *)(param_1 + 0xf0);
  puVar5 = (undefined8 *)*plVar3;
  cVar4 = *(char *)((longlong)puVar5[1] + 0x19);
  puVar13 = puVar5;
  puVar12 = (undefined8 *)puVar5[1];
  while (cVar4 == '\0') {
    if (*(int *)(puVar12 + 4) < param_3) {
      puVar11 = (undefined8 *)puVar12[2];
      puVar12 = puVar13;
    }
    else {
      puVar11 = (undefined8 *)*puVar12;
    }
    puVar13 = puVar12;
    puVar12 = puVar11;
    cVar4 = *(char *)((longlong)puVar11 + 0x19);
  }
  if ((puVar13 == puVar5) || (param_3 < *(int *)(puVar13 + 4))) {
    local_68[0] = puVar5;
    ppuVar8 = local_68;
  }
  else {
    local_70 = puVar13;
    ppuVar8 = &local_70;
  }
  puVar5 = *ppuVar8;
  local_res18[0] = param_3;
  if (puVar5 == (undefined8 *)*plVar3) {
    pplVar9 = (longlong **)FUN_18011bdd0(local_48);
    local_b8 = (longlong *)0x0;
    plStack_b0 = (longlong *)0x0;
    if (&local_b8 != pplVar9) {
      plStack_b0 = pplVar9[1];
      pplVar9[1] = (longlong *)0x0;
      local_b8 = *pplVar9;
      *pplVar9 = (longlong *)0x0;
    }
    plStack_c0 = plStack_b0;
    local_c8 = local_b8;
    if (local_40 != (longlong *)0x0) {
      LOCK();
      plVar14 = local_40 + 1;
      *(int *)plVar14 = (int)*plVar14 + -1;
      UNLOCK();
      if ((int)*plVar14 == 0) {
        (**(code **)*local_40)(local_40);
        LOCK();
        piVar1 = (int *)((longlong)local_40 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*local_40 + 8))(local_40);
        }
      }
    }
    plVar14 = plStack_b0;
    puVar5 = (undefined8 *)*plVar3;
    cVar4 = *(char *)((longlong)puVar5[1] + 0x19);
    puVar13 = puVar5;
    puVar12 = (undefined8 *)puVar5[1];
    while (cVar4 == '\0') {
      if (*(int *)(puVar12 + 4) < local_res18[0]) {
        puVar11 = (undefined8 *)puVar12[2];
        puVar12 = puVar13;
      }
      else {
        puVar11 = (undefined8 *)*puVar12;
      }
      puVar13 = puVar12;
      puVar12 = puVar11;
      cVar4 = *(char *)((longlong)puVar11 + 0x19);
    }
    if ((puVar13 == puVar5) || (local_res18[0] < *(int *)(puVar13 + 4))) {
      local_78 = local_res18;
      lVar10 = FUN_180085750(plVar3,local_res18[0],&local_78);
      FUN_180085790(plVar3,&local_80,puVar13,lVar10 + 0x20,lVar10);
      puVar13 = local_80;
    }
    if (plVar14 != (longlong *)0x0) {
      LOCK();
      *(int *)(plVar14 + 1) = (int)plVar14[1] + 1;
      UNLOCK();
      plVar14 = plStack_b0;
    }
    plVar3 = (longlong *)puVar13[6];
    puVar13[6] = plVar14;
    puVar13[5] = local_b8;
    local_58 = plVar3;
    if (plVar3 != (longlong *)0x0) {
      LOCK();
      plVar14 = plVar3 + 1;
      *(int *)plVar14 = (int)*plVar14 + -1;
      UNLOCK();
      if ((int)*plVar14 == 0) {
        (**(code **)*plVar3)();
        LOCK();
        piVar1 = (int *)((longlong)plVar3 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*local_58 + 8))();
        }
      }
    }
  }
  else {
    plStack_c0 = (longlong *)puVar5[6];
    local_c8 = (longlong *)puVar5[5];
    if (plStack_c0 != (longlong *)0x0) {
      LOCK();
      *(int *)(plStack_c0 + 1) = (int)plStack_c0[1] + 1;
      UNLOCK();
    }
  }
  bVar7 = false;
  plVar3 = (longlong *)*local_c8;
  plVar14 = (longlong *)*plVar3;
  do {
    if (plVar14 == plVar3) {
LAB_180119c17:
      if (param_4 == 1) {
        if (bVar7) {
          uVar15 = 0xe0000303;
        }
        else {
          local_res8 = 1;
          local_resc = param_2;
          lVar10 = FUN_18011ca50(0,plVar3,plVar3[1],&local_res8);
          if (local_c8[1] == 0xaaaaaaaaaaaaaa9) {
            std::_Xlength_error("list<T> too long");
            pcVar6 = (code *)swi(3);
            uVar15 = (*pcVar6)();
            return uVar15;
          }
          local_c8[1] = local_c8[1] + 1;
          plVar3[1] = lVar10;
          **(longlong **)(lVar10 + 8) = lVar10;
        }
      }
      else if (param_4 == 2) {
        if (bVar7) {
          uVar15 = 0xe0000303;
        }
        else {
          local_a8 = 2;
          local_a4 = param_2;
          lVar10 = FUN_18011ca50(0,plVar3,plVar3[1],&local_a8);
          if (local_c8[1] == 0xaaaaaaaaaaaaaa9) {
            std::_Xlength_error("list<T> too long");
            pcVar6 = (code *)swi(3);
            uVar15 = (*pcVar6)();
            return uVar15;
          }
          local_c8[1] = local_c8[1] + 1;
          plVar3[1] = lVar10;
          **(longlong **)(lVar10 + 8) = lVar10;
          if ((DAT_1802b2888 & 1) == 0) {
            DAT_1802b2888 = DAT_1802b2888 | 1;
            FUN_180108350();
            atexit(thunk_FUN_180108610);
          }
          FUN_180108f30(&DAT_1802b2890,&local_90,local_res18[0]);
          if ((DAT_1802b3ac8 & 1) == 0) {
            DAT_1802b3ac8 = DAT_1802b3ac8 | 1;
            FUN_1800b5450();
            atexit((_func_5014 *)&LAB_180202e80);
          }
          lVar10 = FUN_1800b6d40(&DAT_1802b3ad0,param_2);
          plVar3 = local_88;
          if ((local_90 == 0) || (lVar10 == 0)) {
            uVar15 = 0xe0000302;
          }
          else {
            *(longlong *)(local_90 + 0x1e8) = lVar10;
          }
          if (local_88 != (longlong *)0x0) {
            LOCK();
            plVar14 = local_88 + 1;
            *(int *)plVar14 = (int)*plVar14 + -1;
            UNLOCK();
            if ((int)*plVar14 == 0) {
              (**(code **)*local_88)(local_88);
              LOCK();
              piVar1 = (int *)((longlong)plVar3 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*local_88 + 8))();
              }
            }
          }
        }
      }
      else if (bVar7) {
        if ((int)plVar14[2] == 2) {
          if ((DAT_1802b2888 & 1) == 0) {
            DAT_1802b2888 = DAT_1802b2888 | 1;
            FUN_180108350();
            atexit(thunk_FUN_180108610);
          }
          FUN_180108f30(&DAT_1802b2890,&local_a0,local_res18[0]);
          plVar3 = local_98;
          if (local_a0 != 0) {
            *(undefined8 *)(local_a0 + 0x1e8) = 0;
          }
          if (local_98 != (longlong *)0x0) {
            LOCK();
            plVar2 = local_98 + 1;
            *(int *)plVar2 = (int)*plVar2 + -1;
            UNLOCK();
            if ((int)*plVar2 == 0) {
              (**(code **)*local_98)(local_98);
              LOCK();
              piVar1 = (int *)((longlong)plVar3 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*local_98 + 8))();
              }
            }
          }
        }
        *(longlong *)plVar14[1] = *plVar14;
        *(longlong *)(*plVar14 + 8) = plVar14[1];
        local_c8[1] = local_c8[1] + -1;
        operator_delete(plVar14);
      }
      else {
        uVar15 = 0xe0000302;
      }
      if (plStack_c0 != (longlong *)0x0) {
        LOCK();
        plVar3 = plStack_c0 + 1;
        *(int *)plVar3 = (int)*plVar3 + -1;
        UNLOCK();
        if ((int)*plVar3 == 0) {
          (**(code **)*plStack_c0)(plStack_c0);
          LOCK();
          piVar1 = (int *)((longlong)plStack_c0 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plStack_c0 + 8))();
          }
        }
      }
      return uVar15;
    }
    if (*(int *)((longlong)plVar14 + 0x14) == param_2) {
      bVar7 = true;
      goto LAB_180119c17;
    }
    plVar14 = (longlong *)*plVar14;
  } while( true );
}

