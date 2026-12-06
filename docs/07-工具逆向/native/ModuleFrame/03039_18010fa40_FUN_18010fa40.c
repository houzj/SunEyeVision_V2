
undefined8 FUN_18010fa40(longlong param_1,int param_2)

{
  int *piVar1;
  char cVar2;
  longlong *plVar3;
  undefined8 *puVar4;
  longlong *plVar5;
  longlong *plVar6;
  longlong lVar7;
  undefined8 *puVar8;
  longlong *plVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  int *local_res8;
  int local_res10 [2];
  undefined8 *local_res18;
  int *local_res20;
  undefined8 *local_78;
  longlong local_70;
  longlong *local_68;
  longlong local_60;
  longlong *local_58;
  longlong local_50;
  longlong *local_48;
  
  local_res10[0] = param_2;
  plVar6 = (longlong *)FUN_18009e380(param_1 + 0x10,local_res10);
  plVar9 = *(longlong **)*plVar6;
  if (plVar9 != (longlong *)*plVar6) {
    do {
      FUN_18010aa90(param_1,&local_70,*(undefined4 *)((longlong)plVar9 + 0x1c));
      if (local_70 != 0) {
        *(undefined1 *)(local_70 + 0x81) = 0;
        *(undefined8 *)(local_70 + 0x20) = 0;
        FUN_18001ee90(local_70 + 0x48);
      }
      plVar3 = local_68;
      if (local_68 != (longlong *)0x0) {
        LOCK();
        plVar5 = local_68 + 1;
        *(int *)plVar5 = (int)*plVar5 + -1;
        UNLOCK();
        if ((int)*plVar5 == 0) {
          (**(code **)*local_68)(local_68);
          LOCK();
          piVar1 = (int *)((longlong)plVar3 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*local_68 + 8))();
          }
        }
      }
      if (*(char *)((longlong)plVar9 + 0x19) == '\0') {
        plVar3 = (longlong *)plVar9[2];
        if (*(char *)((longlong)plVar3 + 0x19) == '\0') {
          cVar2 = *(char *)(*plVar3 + 0x19);
          plVar9 = plVar3;
          plVar3 = (longlong *)*plVar3;
          while (cVar2 == '\0') {
            cVar2 = *(char *)(*plVar3 + 0x19);
            plVar9 = plVar3;
            plVar3 = (longlong *)*plVar3;
          }
        }
        else {
          cVar2 = *(char *)(plVar9[1] + 0x19);
          plVar5 = (longlong *)plVar9[1];
          plVar3 = plVar9;
          while ((plVar9 = plVar5, cVar2 == '\0' && (plVar3 == (longlong *)plVar9[2]))) {
            cVar2 = *(char *)(plVar9[1] + 0x19);
            plVar5 = (longlong *)plVar9[1];
            plVar3 = plVar9;
          }
        }
      }
    } while (plVar9 != (longlong *)*plVar6);
  }
  puVar4 = *(undefined8 **)(param_1 + 0x20);
  cVar2 = *(char *)((longlong)puVar4[1] + 0x19);
  puVar11 = puVar4;
  puVar10 = (undefined8 *)puVar4[1];
  while (cVar2 == '\0') {
    if (*(int *)(puVar10 + 4) < local_res10[0]) {
      puVar8 = (undefined8 *)puVar10[2];
      puVar10 = puVar11;
    }
    else {
      puVar8 = (undefined8 *)*puVar10;
    }
    puVar11 = puVar10;
    puVar10 = puVar8;
    cVar2 = *(char *)((longlong)puVar8 + 0x19);
  }
  if ((puVar11 == puVar4) || (local_res10[0] < *(int *)(puVar11 + 4))) {
    local_res8 = local_res10;
    lVar7 = FUN_18009f6e0(param_1 + 0x20,puVar4,&local_res8);
    FUN_18009f760(param_1 + 0x20,&local_res18,puVar11,lVar7 + 0x20,lVar7);
    puVar11 = local_res18;
  }
  plVar9 = *(longlong **)puVar11[5];
  if (plVar9 != (longlong *)puVar11[5]) {
    do {
      FUN_180110c70(param_1,&local_60,*(undefined4 *)((longlong)plVar9 + 0x1c));
      if (local_60 != 0) {
        *(undefined1 *)(local_60 + 0x81) = 0;
        *(undefined8 *)(local_60 + 0x20) = 0;
        FUN_18001ee90(local_60 + 0x48);
      }
      plVar6 = local_58;
      if (local_58 != (longlong *)0x0) {
        LOCK();
        plVar3 = local_58 + 1;
        *(int *)plVar3 = (int)*plVar3 + -1;
        UNLOCK();
        if ((int)*plVar3 == 0) {
          (**(code **)*local_58)(local_58);
          LOCK();
          piVar1 = (int *)((longlong)plVar6 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*local_58 + 8))();
          }
        }
      }
      if (*(char *)((longlong)plVar9 + 0x19) == '\0') {
        plVar6 = (longlong *)plVar9[2];
        if (*(char *)((longlong)plVar6 + 0x19) == '\0') {
          cVar2 = *(char *)(*plVar6 + 0x19);
          plVar9 = plVar6;
          plVar6 = (longlong *)*plVar6;
          while (cVar2 == '\0') {
            cVar2 = *(char *)(*plVar6 + 0x19);
            plVar9 = plVar6;
            plVar6 = (longlong *)*plVar6;
          }
        }
        else {
          cVar2 = *(char *)(plVar9[1] + 0x19);
          plVar3 = (longlong *)plVar9[1];
          plVar6 = plVar9;
          while ((plVar9 = plVar3, cVar2 == '\0' && (plVar6 == (longlong *)plVar9[2]))) {
            cVar2 = *(char *)(plVar9[1] + 0x19);
            plVar3 = (longlong *)plVar9[1];
            plVar6 = plVar9;
          }
        }
      }
    } while (plVar9 != (longlong *)puVar11[5]);
  }
  puVar4 = *(undefined8 **)(param_1 + 0x30);
  cVar2 = *(char *)((longlong)puVar4[1] + 0x19);
  puVar11 = puVar4;
  puVar10 = (undefined8 *)puVar4[1];
  while (cVar2 == '\0') {
    if (*(int *)(puVar10 + 4) < local_res10[0]) {
      puVar8 = (undefined8 *)puVar10[2];
      puVar10 = puVar11;
    }
    else {
      puVar8 = (undefined8 *)*puVar10;
    }
    puVar11 = puVar10;
    puVar10 = puVar8;
    cVar2 = *(char *)((longlong)puVar8 + 0x19);
  }
  if ((puVar11 == puVar4) || (local_res10[0] < *(int *)(puVar11 + 4))) {
    local_res20 = local_res10;
    lVar7 = FUN_18009f6e0(param_1 + 0x30,puVar4,&local_res20);
    FUN_18009f760(param_1 + 0x30,&local_78,puVar11,lVar7 + 0x20,lVar7);
    puVar11 = local_78;
  }
  plVar9 = *(longlong **)puVar11[5];
  if (plVar9 != (longlong *)puVar11[5]) {
    do {
      FUN_1801115d0(param_1,&local_50,*(undefined4 *)((longlong)plVar9 + 0x1c));
      if (local_50 != 0) {
        *(undefined1 *)(local_50 + 0x81) = 0;
        *(undefined8 *)(local_50 + 0x20) = 0;
        FUN_18001ee90(local_50 + 0x48);
      }
      plVar6 = local_48;
      if (local_48 != (longlong *)0x0) {
        LOCK();
        plVar3 = local_48 + 1;
        *(int *)plVar3 = (int)*plVar3 + -1;
        UNLOCK();
        if ((int)*plVar3 == 0) {
          (**(code **)*local_48)(local_48);
          LOCK();
          piVar1 = (int *)((longlong)plVar6 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*local_48 + 8))();
          }
        }
      }
      if (*(char *)((longlong)plVar9 + 0x19) == '\0') {
        plVar6 = (longlong *)plVar9[2];
        if (*(char *)((longlong)plVar6 + 0x19) == '\0') {
          cVar2 = *(char *)(*plVar6 + 0x19);
          plVar9 = plVar6;
          plVar6 = (longlong *)*plVar6;
          while (cVar2 == '\0') {
            cVar2 = *(char *)(*plVar6 + 0x19);
            plVar9 = plVar6;
            plVar6 = (longlong *)*plVar6;
          }
        }
        else {
          cVar2 = *(char *)(plVar9[1] + 0x19);
          plVar3 = (longlong *)plVar9[1];
          plVar6 = plVar9;
          while ((plVar9 = plVar3, cVar2 == '\0' && (plVar6 == (longlong *)plVar9[2]))) {
            cVar2 = *(char *)(plVar9[1] + 0x19);
            plVar3 = (longlong *)plVar9[1];
            plVar6 = plVar9;
          }
        }
      }
    } while (plVar9 != (longlong *)puVar11[5]);
  }
  return 0;
}

