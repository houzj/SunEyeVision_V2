
longlong * FUN_180112e00(longlong param_1,longlong *param_2,longlong *param_3)

{
  int *piVar1;
  char cVar2;
  undefined8 *puVar3;
  longlong *plVar4;
  longlong *plVar5;
  longlong lVar6;
  longlong lVar7;
  undefined8 **ppuVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  longlong *plVar11;
  undefined8 *puVar12;
  undefined8 *puVar13;
  int local_res18 [2];
  undefined8 *local_res20;
  undefined8 local_a0;
  longlong *local_98;
  undefined8 local_90;
  longlong *local_88;
  undefined8 *local_80;
  undefined8 *local_78;
  undefined8 *local_70;
  undefined8 *local_68;
  int *local_60;
  undefined8 *local_58;
  int *local_50;
  undefined8 local_48;
  
  local_48 = 0xfffffffffffffffe;
  *param_2 = 0;
  param_2[1] = 0;
  lVar6 = FUN_18001f150(param_1,0,0);
  *param_2 = lVar6;
  plVar11 = *(longlong **)*param_3;
  if (plVar11 != (longlong *)*param_3) {
    do {
      local_res18[0] = *(int *)((longlong)plVar11 + 0x1c);
      puVar3 = *(undefined8 **)(param_1 + 0x40);
      cVar2 = *(char *)((longlong)puVar3[1] + 0x19);
      puVar12 = puVar3;
      puVar13 = (undefined8 *)puVar3[1];
      while (cVar2 == '\0') {
        if (*(int *)(puVar13 + 4) < local_res18[0]) {
          puVar10 = (undefined8 *)puVar13[2];
          puVar13 = puVar12;
        }
        else {
          puVar10 = (undefined8 *)*puVar13;
        }
        puVar12 = puVar13;
        puVar13 = puVar10;
        cVar2 = *(char *)((longlong)puVar10 + 0x19);
      }
      if ((puVar12 == puVar3) || (local_res18[0] < *(int *)(puVar12 + 4))) {
        local_68 = puVar3;
        ppuVar8 = &local_68;
      }
      else {
        ppuVar8 = &local_res20;
        local_res20 = puVar12;
      }
      if (*ppuVar8 == puVar3) {
        puVar3 = *(undefined8 **)(param_1 + 0xa0);
        cVar2 = *(char *)((longlong)puVar3[1] + 0x19);
        puVar12 = puVar3;
        puVar13 = (undefined8 *)puVar3[1];
        while (cVar2 == '\0') {
          if (*(int *)(puVar13 + 4) < local_res18[0]) {
            puVar10 = (undefined8 *)puVar13[2];
            puVar13 = puVar12;
          }
          else {
            puVar10 = (undefined8 *)*puVar13;
          }
          puVar12 = puVar13;
          puVar13 = puVar10;
          cVar2 = *(char *)((longlong)puVar10 + 0x19);
        }
        if ((puVar12 == puVar3) || (local_res18[0] < *(int *)(puVar12 + 4))) {
          local_80 = puVar3;
          ppuVar8 = &local_80;
        }
        else {
          local_70 = puVar12;
          ppuVar8 = &local_70;
        }
        if (*ppuVar8 != puVar3) {
          cVar2 = *(char *)((longlong)puVar3[1] + 0x19);
          puVar12 = puVar3;
          puVar10 = (undefined8 *)puVar3[1];
          while (cVar2 == '\0') {
            if (*(int *)(puVar10 + 4) < local_res18[0]) {
              puVar9 = (undefined8 *)puVar10[2];
              puVar10 = puVar12;
            }
            else {
              puVar9 = (undefined8 *)*puVar10;
            }
            puVar12 = puVar10;
            puVar10 = puVar9;
            cVar2 = *(char *)((longlong)puVar9 + 0x19);
          }
          if ((puVar12 == puVar3) || (local_res18[0] < *(int *)(puVar12 + 4))) {
            local_60 = local_res18;
            lVar6 = FUN_180085750(param_1 + 0xa0,puVar13,&local_60);
            FUN_180085790(param_1 + 0xa0,&local_78,puVar12,lVar6 + 0x20,lVar6);
            puVar12 = local_78;
          }
          local_98 = (longlong *)puVar12[6];
          local_a0 = puVar12[5];
          if (local_98 != (longlong *)0x0) {
            LOCK();
            *(int *)(local_98 + 1) = (int)local_98[1] + 1;
            UNLOCK();
          }
          lVar6 = *param_2;
          lVar7 = FUN_180072ee0(local_a0,lVar6,*(undefined8 *)(lVar6 + 8),&local_a0);
          plVar4 = local_98;
          if (param_2[1] == 0x7fffffffffffffe) goto LAB_18011317f;
          param_2[1] = param_2[1] + 1;
          *(longlong *)(lVar6 + 8) = lVar7;
          **(longlong **)(lVar7 + 8) = lVar7;
          if (local_98 != (longlong *)0x0) {
            LOCK();
            plVar5 = local_98 + 1;
            *(int *)plVar5 = (int)*plVar5 + -1;
            UNLOCK();
            if ((int)*plVar5 == 0) {
              (**(code **)*local_98)(local_98);
              LOCK();
              piVar1 = (int *)((longlong)plVar4 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*local_98 + 8))();
              }
            }
          }
        }
      }
      else {
        cVar2 = *(char *)((longlong)puVar3[1] + 0x19);
        puVar12 = puVar3;
        puVar10 = (undefined8 *)puVar3[1];
        while (cVar2 == '\0') {
          if (*(int *)(puVar10 + 4) < local_res18[0]) {
            puVar9 = (undefined8 *)puVar10[2];
            puVar10 = puVar12;
          }
          else {
            puVar9 = (undefined8 *)*puVar10;
          }
          puVar12 = puVar10;
          puVar10 = puVar9;
          cVar2 = *(char *)((longlong)puVar9 + 0x19);
        }
        if ((puVar12 == puVar3) || (local_res18[0] < *(int *)(puVar12 + 4))) {
          local_50 = local_res18;
          lVar6 = FUN_180085750(param_1 + 0x40,puVar13,&local_50);
          FUN_180085790(param_1 + 0x40,&local_58,puVar12,lVar6 + 0x20,lVar6);
          puVar12 = local_58;
        }
        local_88 = (longlong *)puVar12[6];
        local_90 = puVar12[5];
        if (local_88 != (longlong *)0x0) {
          LOCK();
          *(int *)(local_88 + 1) = (int)local_88[1] + 1;
          UNLOCK();
        }
        lVar6 = *param_2;
        lVar7 = FUN_180072ee0(local_90,lVar6,*(undefined8 *)(lVar6 + 8),&local_90);
        plVar4 = local_88;
        if (param_2[1] == 0x7fffffffffffffe) {
          std::_Xlength_error("list<T> too long");
LAB_18011317f:
          std::_Xlength_error("list<T> too long");
          return param_2;
        }
        param_2[1] = param_2[1] + 1;
        *(longlong *)(lVar6 + 8) = lVar7;
        **(longlong **)(lVar7 + 8) = lVar7;
        if (local_88 != (longlong *)0x0) {
          LOCK();
          plVar5 = local_88 + 1;
          *(int *)plVar5 = (int)*plVar5 + -1;
          UNLOCK();
          if ((int)*plVar5 == 0) {
            (**(code **)*local_88)(local_88);
            LOCK();
            piVar1 = (int *)((longlong)plVar4 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*local_88 + 8))();
            }
          }
        }
      }
      if (*(char *)((longlong)plVar11 + 0x19) == '\0') {
        plVar4 = (longlong *)plVar11[2];
        if (*(char *)((longlong)plVar4 + 0x19) == '\0') {
          cVar2 = *(char *)(*plVar4 + 0x19);
          plVar11 = plVar4;
          plVar4 = (longlong *)*plVar4;
          while (cVar2 == '\0') {
            cVar2 = *(char *)(*plVar4 + 0x19);
            plVar11 = plVar4;
            plVar4 = (longlong *)*plVar4;
          }
        }
        else {
          cVar2 = *(char *)(plVar11[1] + 0x19);
          plVar5 = (longlong *)plVar11[1];
          plVar4 = plVar11;
          while ((plVar11 = plVar5, cVar2 == '\0' && (plVar4 == (longlong *)plVar11[2]))) {
            cVar2 = *(char *)(plVar11[1] + 0x19);
            plVar5 = (longlong *)plVar11[1];
            plVar4 = plVar11;
          }
        }
      }
    } while (plVar11 != (longlong *)*param_3);
  }
  return param_2;
}

