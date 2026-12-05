
undefined8 FUN_180112940(longlong param_1,int param_2,undefined8 param_3)

{
  int *piVar1;
  char cVar2;
  undefined8 *puVar3;
  longlong *plVar4;
  longlong lVar5;
  longlong *plVar6;
  undefined8 *puVar7;
  longlong *plVar8;
  undefined8 uVar9;
  undefined8 **ppuVar10;
  undefined8 *puVar11;
  longlong *plVar12;
  undefined8 *puVar13;
  int local_res8 [2];
  undefined8 *local_res20;
  undefined8 *local_68;
  undefined8 *local_60;
  undefined8 *local_58;
  undefined8 *local_50;
  undefined8 *local_48;
  undefined8 local_40;
  longlong local_38;
  longlong *local_30;
  undefined1 local_28 [16];
  
  local_40 = 0xfffffffffffffffe;
  puVar3 = *(undefined8 **)(param_1 + 0xb0);
  cVar2 = *(char *)((longlong)puVar3[1] + 0x19);
  puVar7 = puVar3;
  puVar13 = (undefined8 *)puVar3[1];
  while (cVar2 == '\0') {
    if (*(int *)(puVar13 + 4) < param_2) {
      puVar11 = (undefined8 *)puVar13[2];
      puVar13 = puVar7;
    }
    else {
      puVar11 = (undefined8 *)*puVar13;
    }
    puVar7 = puVar13;
    puVar13 = puVar11;
    cVar2 = *(char *)((longlong)puVar11 + 0x19);
  }
  if ((puVar7 == puVar3) || (param_2 < *(int *)(puVar7 + 4))) {
    local_68 = puVar3;
    ppuVar10 = &local_68;
  }
  else {
    ppuVar10 = &local_res20;
    local_res20 = puVar7;
  }
  puVar3 = *ppuVar10;
  if (puVar3 == *(undefined8 **)(param_1 + 0xb0)) {
    uVar9 = 0xe000031a;
  }
  else {
    plVar4 = (longlong *)puVar3[6];
    lVar5 = puVar3[5];
    if (plVar4 != (longlong *)0x0) {
      LOCK();
      *(int *)(plVar4 + 1) = (int)plVar4[1] + 1;
      UNLOCK();
    }
    local_30 = plVar4;
    local_38 = lVar5;
    plVar12 = (longlong *)**(longlong **)(lVar5 + 0x10);
    if (plVar12 != *(longlong **)(lVar5 + 0x10)) {
      do {
        local_res8[0] = *(int *)((longlong)plVar12 + 0x1c);
        puVar3 = *(undefined8 **)(param_1 + 0x40);
        cVar2 = *(char *)((longlong)puVar3[1] + 0x19);
        puVar7 = puVar3;
        puVar13 = (undefined8 *)puVar3[1];
        while (cVar2 == '\0') {
          if (*(int *)(puVar13 + 4) < local_res8[0]) {
            puVar11 = (undefined8 *)puVar13[2];
            puVar13 = puVar7;
          }
          else {
            puVar11 = (undefined8 *)*puVar13;
          }
          puVar7 = puVar13;
          puVar13 = puVar11;
          cVar2 = *(char *)((longlong)puVar11 + 0x19);
        }
        if ((puVar7 == puVar3) || (local_res8[0] < *(int *)(puVar7 + 4))) {
          local_58 = puVar3;
          ppuVar10 = &local_58;
        }
        else {
          local_60 = puVar7;
          ppuVar10 = &local_60;
        }
        if (*ppuVar10 == puVar3) {
          puVar3 = *(undefined8 **)(param_1 + 0xa0);
          cVar2 = *(char *)((longlong)puVar3[1] + 0x19);
          puVar7 = puVar3;
          puVar13 = (undefined8 *)puVar3[1];
          while (cVar2 == '\0') {
            if (*(int *)(puVar13 + 4) < local_res8[0]) {
              puVar11 = (undefined8 *)puVar13[2];
              puVar13 = puVar7;
            }
            else {
              puVar11 = (undefined8 *)*puVar13;
            }
            puVar7 = puVar13;
            puVar13 = puVar11;
            cVar2 = *(char *)((longlong)puVar11 + 0x19);
          }
          if ((puVar7 == puVar3) || (local_res8[0] < *(int *)(puVar7 + 4))) {
            local_48 = puVar3;
            ppuVar10 = &local_48;
          }
          else {
            local_50 = puVar7;
            ppuVar10 = &local_50;
          }
          if (*ppuVar10 == puVar3) {
            uVar9 = 0xe0000018;
            goto LAB_180112b5b;
          }
          FUN_180112940(param_1,local_res8[0],param_3);
        }
        else {
          FUN_180071bb0(param_3,local_28,0,local_res8,DAT_1802b2205);
        }
        if (*(char *)((longlong)plVar12 + 0x19) == '\0') {
          plVar6 = (longlong *)plVar12[2];
          if (*(char *)((longlong)plVar6 + 0x19) == '\0') {
            cVar2 = *(char *)(*plVar6 + 0x19);
            plVar12 = plVar6;
            plVar6 = (longlong *)*plVar6;
            while (cVar2 == '\0') {
              cVar2 = *(char *)(*plVar6 + 0x19);
              plVar12 = plVar6;
              plVar6 = (longlong *)*plVar6;
            }
          }
          else {
            cVar2 = *(char *)(plVar12[1] + 0x19);
            plVar8 = (longlong *)plVar12[1];
            plVar6 = plVar12;
            while ((plVar12 = plVar8, cVar2 == '\0' && (plVar6 == (longlong *)plVar12[2]))) {
              cVar2 = *(char *)(plVar12[1] + 0x19);
              plVar8 = (longlong *)plVar12[1];
              plVar6 = plVar12;
            }
          }
        }
      } while (plVar12 != *(longlong **)(lVar5 + 0x10));
    }
    uVar9 = 0;
LAB_180112b5b:
    if (plVar4 != (longlong *)0x0) {
      LOCK();
      plVar12 = plVar4 + 1;
      *(int *)plVar12 = (int)*plVar12 + -1;
      UNLOCK();
      if ((int)*plVar12 == 0) {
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
  }
  return uVar9;
}

