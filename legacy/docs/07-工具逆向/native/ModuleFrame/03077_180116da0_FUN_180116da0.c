
undefined1 FUN_180116da0(longlong param_1,int param_2,int param_3)

{
  longlong *plVar1;
  char cVar2;
  undefined8 *puVar3;
  longlong *plVar4;
  undefined8 *puVar5;
  undefined1 uVar6;
  undefined8 *puVar7;
  int local_res10 [2];
  undefined8 *local_res20;
  int local_30;
  int local_2c;
  undefined1 local_28;
  
  plVar1 = (longlong *)(param_1 + 0x128);
  local_res20 = (undefined8 *)*plVar1;
  cVar2 = *(char *)((longlong)local_res20[1] + 0x19);
  puVar7 = local_res20;
  puVar5 = (undefined8 *)local_res20[1];
  while (cVar2 == '\0') {
    if ((*(int *)((longlong)puVar5 + 0x1c) < param_2) ||
       ((*(int *)((longlong)puVar5 + 0x1c) <= param_2 && (*(int *)(puVar5 + 4) < param_3)))) {
      puVar3 = (undefined8 *)puVar5[2];
    }
    else {
      puVar3 = (undefined8 *)*puVar5;
      puVar7 = puVar5;
    }
    puVar5 = puVar3;
    cVar2 = *(char *)((longlong)puVar3 + 0x19);
  }
  if (((puVar7 != local_res20) && (*(int *)((longlong)puVar7 + 0x1c) <= param_2)) &&
     ((*(int *)((longlong)puVar7 + 0x1c) < param_2 || (*(int *)(puVar7 + 4) <= param_3)))) {
    local_res20 = puVar7;
  }
  if (local_res20 != *(undefined8 **)(param_1 + 0x128)) {
    return *(undefined1 *)((longlong)local_res20 + 0x24);
  }
  local_res10[0] = param_2;
  plVar4 = (longlong *)FUN_18009e380(param_1 + 0x50,local_res10);
  puVar7 = (undefined8 *)*plVar4;
  uVar6 = 0;
  cVar2 = *(char *)((longlong)puVar7[1] + 0x19);
  local_res20 = puVar7;
  puVar5 = (undefined8 *)puVar7[1];
  while (cVar2 == '\0') {
    if (*(int *)((longlong)puVar5 + 0x1c) < param_3) {
      puVar3 = (undefined8 *)puVar5[2];
      puVar5 = local_res20;
    }
    else {
      puVar3 = (undefined8 *)*puVar5;
    }
    local_res20 = puVar5;
    puVar5 = puVar3;
    cVar2 = *(char *)((longlong)puVar3 + 0x19);
  }
  if ((local_res20 == puVar7) || (param_3 < *(int *)((longlong)local_res20 + 0x1c))) {
    local_res20 = puVar7;
  }
  if (local_res20 == puVar7) {
    puVar5 = (undefined8 *)*puVar7;
    if (puVar5 != puVar7) {
      do {
        cVar2 = FUN_180116da0(param_1,*(undefined4 *)((longlong)puVar5 + 0x1c),param_3);
        if (cVar2 != '\0') goto LAB_180116f25;
        if (*(char *)((longlong)puVar5 + 0x19) == '\0') {
          puVar7 = (undefined8 *)puVar5[2];
          if (*(char *)((longlong)puVar7 + 0x19) == '\0') {
            cVar2 = *(char *)((longlong)*puVar7 + 0x19);
            puVar5 = puVar7;
            puVar7 = (undefined8 *)*puVar7;
            while (cVar2 == '\0') {
              cVar2 = *(char *)((longlong)*puVar7 + 0x19);
              puVar5 = puVar7;
              puVar7 = (undefined8 *)*puVar7;
            }
          }
          else {
            cVar2 = *(char *)((longlong)puVar5[1] + 0x19);
            puVar3 = (undefined8 *)puVar5[1];
            puVar7 = puVar5;
            while ((puVar5 = puVar3, cVar2 == '\0' && (puVar7 == (undefined8 *)puVar5[2]))) {
              cVar2 = *(char *)((longlong)puVar5[1] + 0x19);
              puVar3 = (undefined8 *)puVar5[1];
              puVar7 = puVar5;
            }
          }
        }
      } while (puVar5 != (undefined8 *)*plVar4);
    }
  }
  else {
LAB_180116f25:
    uVar6 = 1;
  }
  local_30 = local_res10[0];
  local_2c = param_3;
  local_28 = uVar6;
  FUN_18011c730(plVar1,&local_30);
  FUN_18011c770(plVar1,&local_30);
  return uVar6;
}

