
ulonglong FUN_18006d520(undefined8 param_1,longlong param_2,int param_3,void *param_4,int param_5,
                       int *param_6)

{
  int *piVar1;
  longlong *plVar2;
  longlong *plVar3;
  longlong *plVar4;
  undefined8 *puVar5;
  code *pcVar6;
  uint uVar7;
  undefined8 *puVar8;
  longlong *plVar9;
  longlong lVar10;
  ulonglong uVar11;
  undefined8 *puVar12;
  longlong lVar13;
  longlong *plVar14;
  longlong lVar15;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  undefined4 uVar16;
  undefined4 extraout_XMM0_Da_01;
  undefined4 extraout_XMM0_Da_02;
  undefined4 extraout_XMM0_Da_03;
  int local_res18 [2];
  void *local_res20;
  undefined8 *local_80;
  longlong local_78;
  longlong *local_70;
  longlong local_68;
  longlong local_60;
  longlong *local_58;
  void *local_50;
  longlong *plStack_48;
  
  lVar10 = 0;
  local_78 = 0;
  local_res20 = param_4;
  puVar8 = (undefined8 *)FUN_18001f150(param_1,0,0,param_4,0xfffffffffffffffe);
  local_68 = 0;
  local_80 = puVar8;
  plVar9 = (longlong *)FUN_18001f150(extraout_XMM0_Da,0,0);
  lVar13 = 0;
  local_70 = plVar9;
  if (param_3 == 0) {
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    uVar16 = FUN_180115740(&DAT_1802b2890,&local_80);
    puVar8 = local_80;
  }
  else {
    lVar15 = 0;
    param_4 = local_res20;
    uVar16 = extraout_XMM0_Da_00;
    if (0 < (longlong)param_3) {
      do {
        if ((DAT_1802b2888 & 1) == 0) {
          DAT_1802b2888 = DAT_1802b2888 | 1;
          FUN_180108350();
          atexit(thunk_FUN_180108610);
        }
        uVar16 = FUN_180108f30(&DAT_1802b2890,&local_60,*(undefined4 *)(param_2 + lVar15 * 4));
        if (local_60 != 0) {
          lVar13 = FUN_18001f260(uVar16,puVar8,puVar8[1],&local_60);
          if (lVar10 == 0x7fffffffffffffe) {
            std::_Xlength_error("list<T> too long");
            lVar13 = local_68;
            param_4 = local_res20;
            plVar9 = local_70;
            uVar16 = extraout_XMM0_Da_02;
            break;
          }
          lVar10 = lVar10 + 1;
          puVar8[1] = lVar13;
          **(longlong **)(lVar13 + 8) = lVar13;
          uVar16 = extraout_XMM0_Da_01;
          local_78 = lVar10;
        }
        plVar9 = local_58;
        if (local_58 != (longlong *)0x0) {
          LOCK();
          plVar14 = local_58 + 1;
          *(int *)plVar14 = (int)*plVar14 + -1;
          UNLOCK();
          lVar10 = local_78;
          puVar8 = local_80;
          if ((int)*plVar14 == 0) {
            uVar16 = (**(code **)*local_58)(local_58);
            LOCK();
            piVar1 = (int *)((longlong)plVar9 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            lVar10 = local_78;
            puVar8 = local_80;
            if (*piVar1 == 0) {
              uVar16 = (**(code **)(*local_58 + 8))();
              lVar10 = local_78;
              puVar8 = local_80;
            }
          }
        }
        lVar15 = lVar15 + 1;
        lVar13 = local_68;
        param_4 = local_res20;
        plVar9 = local_70;
      } while (lVar15 < param_3);
    }
  }
  puVar12 = (undefined8 *)*puVar8;
  do {
    if (puVar12 == puVar8) {
      local_50 = (void *)0x0;
      plStack_48 = (longlong *)0x0;
      local_res18[0] = 0;
      uVar7 = FUN_18008b710(0,&local_70,&local_50,local_res18);
      uVar11 = (ulonglong)uVar7;
      if (uVar7 == 0) {
        if (param_6 != (int *)0x0) {
          *param_6 = local_res18[0];
        }
        if (param_5 < local_res18[0]) {
          uVar11 = 0xe0000012;
        }
        else {
          memcpy(param_4,local_50,(longlong)local_res18[0]);
        }
      }
      plVar9 = plStack_48;
      if (plStack_48 != (longlong *)0x0) {
        LOCK();
        plVar14 = plStack_48 + 1;
        *(int *)plVar14 = (int)*plVar14 + -1;
        UNLOCK();
        puVar8 = local_80;
        if ((int)*plVar14 == 0) {
          (**(code **)*plStack_48)(plStack_48);
          LOCK();
          piVar1 = (int *)((longlong)plVar9 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          puVar8 = local_80;
          if (*piVar1 == 0) {
            (**(code **)(*plStack_48 + 8))();
            puVar8 = local_80;
          }
        }
      }
      plVar9 = (longlong *)*local_70;
      *local_70 = (longlong)local_70;
      local_70[1] = (longlong)local_70;
      plVar14 = local_70;
      if (plVar9 != local_70) {
        do {
          plVar3 = (longlong *)*plVar9;
          plVar4 = (longlong *)plVar9[3];
          if (plVar4 != (longlong *)0x0) {
            LOCK();
            plVar2 = plVar4 + 1;
            *(int *)plVar2 = (int)*plVar2 + -1;
            UNLOCK();
            plVar14 = local_70;
            if ((int)*plVar2 == 0) {
              (**(code **)*plVar4)(plVar4);
              LOCK();
              piVar1 = (int *)((longlong)plVar4 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              plVar14 = local_70;
              if (*piVar1 == 0) {
                (**(code **)(*plVar4 + 8))(plVar4);
                plVar14 = local_70;
              }
            }
          }
          operator_delete(plVar9);
          puVar8 = local_80;
          plVar9 = plVar3;
        } while (plVar3 != plVar14);
      }
      operator_delete(plVar14);
      puVar12 = (undefined8 *)*puVar8;
      *puVar8 = puVar8;
      puVar8[1] = puVar8;
      if (puVar12 != puVar8) {
        do {
          puVar5 = (undefined8 *)*puVar12;
          plVar9 = (longlong *)puVar12[3];
          if (plVar9 != (longlong *)0x0) {
            LOCK();
            plVar14 = plVar9 + 1;
            *(int *)plVar14 = (int)*plVar14 + -1;
            UNLOCK();
            puVar8 = local_80;
            if ((int)*plVar14 == 0) {
              (**(code **)*plVar9)(plVar9);
              LOCK();
              piVar1 = (int *)((longlong)plVar9 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              puVar8 = local_80;
              if (*piVar1 == 0) {
                (**(code **)(*plVar9 + 8))(plVar9);
                puVar8 = local_80;
              }
            }
          }
          operator_delete(puVar12);
          puVar12 = puVar5;
        } while (puVar5 != puVar8);
      }
      operator_delete(puVar8);
      return uVar11;
    }
    if ((*(int *)(puVar12[2] + 0x50) != 100000) && (*(int *)(puVar12[2] + 0x50) != 10999)) {
      lVar10 = FUN_18001f260(uVar16,plVar9,plVar9[1]);
      if (lVar13 == 0x7fffffffffffffe) {
        std::_Xlength_error("list<T> too long");
        pcVar6 = (code *)swi(3);
        uVar11 = (*pcVar6)();
        return uVar11;
      }
      lVar13 = lVar13 + 1;
      plVar9[1] = lVar10;
      **(longlong **)(lVar10 + 8) = lVar10;
      uVar16 = extraout_XMM0_Da_03;
      local_68 = lVar13;
    }
    puVar12 = (undefined8 *)*puVar12;
  } while( true );
}

