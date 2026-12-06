
undefined8 * FUN_18010ef70(longlong param_1,undefined8 *param_2,undefined4 param_3)

{
  int *piVar1;
  longlong *plVar2;
  char cVar3;
  undefined8 *puVar4;
  longlong *plVar5;
  longlong *plVar6;
  undefined8 uVar7;
  longlong *plVar8;
  undefined8 *puVar9;
  longlong lVar10;
  longlong *plVar11;
  undefined8 *puVar12;
  undefined8 *puVar13;
  int local_res8 [2];
  undefined8 *local_res10;
  undefined4 local_res18 [2];
  int *local_res20;
  undefined8 *local_70;
  undefined8 local_68;
  longlong local_60;
  longlong *local_58;
  undefined1 local_50 [32];
  
  local_68 = 0xfffffffffffffffe;
  *param_2 = 0;
  param_2[1] = 0;
  local_res10 = param_2;
  local_res18[0] = param_3;
  uVar7 = FUN_180079120(param_2);
  *param_2 = uVar7;
  plVar8 = (longlong *)FUN_18009e380(param_1 + 0x30,local_res18);
  plVar11 = *(longlong **)*plVar8;
  if (plVar11 != (longlong *)*plVar8) {
    plVar2 = (longlong *)(param_1 + 0xc0);
    do {
      local_res8[0] = *(int *)((longlong)plVar11 + 0x1c);
      puVar4 = (undefined8 *)*plVar2;
      cVar3 = *(char *)((longlong)puVar4[1] + 0x19);
      puVar13 = puVar4;
      puVar12 = (undefined8 *)puVar4[1];
      while (cVar3 == '\0') {
        if (*(int *)(puVar12 + 4) < local_res8[0]) {
          puVar9 = (undefined8 *)puVar12[2];
          puVar12 = puVar13;
        }
        else {
          puVar9 = (undefined8 *)*puVar12;
        }
        puVar13 = puVar12;
        puVar12 = puVar9;
        cVar3 = *(char *)((longlong)puVar9 + 0x19);
      }
      if ((puVar13 == puVar4) || (local_res8[0] < *(int *)(puVar13 + 4))) {
        local_res20 = local_res8;
        lVar10 = FUN_180085750(plVar2,local_res8[0],&local_res20);
        FUN_180085790(plVar2,&local_70,puVar13,lVar10 + 0x20,lVar10);
        puVar13 = local_70;
      }
      plVar5 = (longlong *)puVar13[6];
      local_60 = puVar13[5];
      if (plVar5 != (longlong *)0x0) {
        LOCK();
        *(int *)(plVar5 + 1) = (int)plVar5[1] + 1;
        UNLOCK();
      }
      local_58 = plVar5;
      if ((local_60 != 0) && (*(int *)(local_60 + 0x168) == -1)) {
        FUN_180071bb0(param_2,local_50,0,local_res8,DAT_1802b2205);
      }
      if (plVar5 != (longlong *)0x0) {
        LOCK();
        plVar6 = plVar5 + 1;
        *(int *)plVar6 = (int)*plVar6 + -1;
        UNLOCK();
        if ((int)*plVar6 == 0) {
          (**(code **)*plVar5)(plVar5);
          LOCK();
          piVar1 = (int *)((longlong)plVar5 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar5 + 8))(plVar5);
          }
        }
      }
      if (*(char *)((longlong)plVar11 + 0x19) == '\0') {
        plVar5 = (longlong *)plVar11[2];
        if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
          cVar3 = *(char *)(*plVar5 + 0x19);
          plVar11 = plVar5;
          plVar5 = (longlong *)*plVar5;
          while (cVar3 == '\0') {
            cVar3 = *(char *)(*plVar5 + 0x19);
            plVar11 = plVar5;
            plVar5 = (longlong *)*plVar5;
          }
        }
        else {
          cVar3 = *(char *)(plVar11[1] + 0x19);
          plVar6 = (longlong *)plVar11[1];
          plVar5 = plVar11;
          while ((plVar11 = plVar6, cVar3 == '\0' && (plVar5 == (longlong *)plVar11[2]))) {
            cVar3 = *(char *)(plVar11[1] + 0x19);
            plVar6 = (longlong *)plVar11[1];
            plVar5 = plVar11;
          }
        }
      }
    } while (plVar11 != (longlong *)*plVar8);
  }
  return param_2;
}

