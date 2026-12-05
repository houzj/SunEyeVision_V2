
longlong FUN_180199ab0(longlong *param_1,longlong *param_2,longlong param_3,longlong param_4)

{
  longlong *plVar1;
  longlong lVar2;
  longlong *plVar3;
  undefined8 *puVar4;
  undefined8 uVar5;
  undefined4 uVar6;
  
  uVar6 = 0;
  if (*(longlong *)(param_3 + 0x50) != param_1[1]) {
    FUN_18019a780(param_1[1],param_3,"MutableMessage","Field does not match message type.",0);
  }
  if (*(int *)(param_3 + 0x40) == 3) {
    FUN_18019a780(param_1[1],param_3,"MutableMessage",
                  "Field is repeated; the method requires a singular field.",uVar6);
  }
  if (*(int *)(&DAT_18020a030 + (longlong)*(int *)(param_3 + 0x3c) * 4) != 10) {
    FUN_18019a870(param_1[1],param_3,"MutableMessage",10);
  }
  if (param_4 == 0) {
    param_4 = param_1[10];
  }
  if (*(char *)(param_3 + 0x44) != '\0') {
    lVar2 = FUN_1801db5e0((longlong)*(int *)((longlong)param_1 + 0x34) + (longlong)param_2,param_3,
                          param_4);
    return lVar2;
  }
  plVar3 = (longlong *)FUN_180194e30(param_1,param_2,param_3);
  lVar2 = *(longlong *)(param_3 + 0x58);
  if (lVar2 == 0) {
    FUN_18019aa70(param_1,param_2,param_3);
  }
  else if (*(int *)((longlong)param_2 +
                   (longlong)
                   (int)((lVar2 - *(longlong *)(*(longlong *)(lVar2 + 0x10) + 0x40)) / 0x30) * 4 +
                   (longlong)*(int *)((longlong)param_1 + 0x2c)) != *(int *)(param_3 + 0x38)) {
    (**(code **)(*param_1 + 0x40))(param_1,param_2);
    plVar3 = (longlong *)FUN_180194d30(param_1,param_2,param_3);
    puVar4 = (undefined8 *)FUN_1801949f0(param_1,param_3);
    plVar1 = (longlong *)*puVar4;
    lVar2 = *plVar1;
    uVar5 = (**(code **)(*param_2 + 0x20))(param_2);
    lVar2 = (**(code **)(lVar2 + 0x10))(plVar1,uVar5);
    *plVar3 = lVar2;
  }
  if (*plVar3 == 0) {
    puVar4 = (undefined8 *)FUN_1801949f0(param_1,param_3);
    plVar1 = (longlong *)*puVar4;
    lVar2 = *plVar1;
    uVar5 = (**(code **)(*param_2 + 0x20))(param_2);
    lVar2 = (**(code **)(lVar2 + 0x10))(plVar1,uVar5);
    *plVar3 = lVar2;
  }
  return *plVar3;
}

