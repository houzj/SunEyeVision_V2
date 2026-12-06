
undefined8 FUN_18072d650(longlong *param_1,longlong param_2,longlong *param_3)

{
  char cVar1;
  undefined8 *puVar2;
  longlong *plVar3;
  longlong lVar4;
  undefined8 *puVar5;
  undefined8 uVar6;
  undefined8 *puVar7;
  undefined8 *apuStack_38 [2];
  
  puVar2 = (undefined8 *)*param_1;
  cVar1 = *(char *)((longlong)puVar2[1] + 0x19);
  apuStack_38[0] = puVar2;
  puVar7 = (undefined8 *)puVar2[1];
  while (cVar1 == '\0') {
    if (*(int *)(puVar7 + 4) < *(int *)(param_2 + 0x38)) {
      puVar5 = (undefined8 *)puVar7[2];
      puVar7 = apuStack_38[0];
    }
    else {
      puVar5 = (undefined8 *)*puVar7;
    }
    apuStack_38[0] = puVar7;
    puVar7 = puVar5;
    cVar1 = *(char *)((longlong)puVar5 + 0x19);
  }
  if ((apuStack_38[0] == puVar2) || (*(int *)(param_2 + 0x38) < *(int *)(apuStack_38[0] + 4))) {
    apuStack_38[0] = puVar2;
  }
  puVar7 = apuStack_38[0];
  if (apuStack_38[0] != puVar2) {
    if ((*(byte *)((longlong)apuStack_38[0] + 0x32) & 0xf0) == 0) {
      uVar6 = apuStack_38[0][5];
    }
    else {
      plVar3 = (longlong *)apuStack_38[0][5];
      lVar4 = *plVar3;
      uVar6 = (**(code **)(*param_3 + 8))(param_3,*(undefined8 *)(param_2 + 0x68));
      uVar6 = (**(code **)(lVar4 + 0x38))(plVar3,uVar6);
      if ((param_1[2] == 0) && (puVar2 = (undefined8 *)puVar7[5], puVar2 != (undefined8 *)0x0)) {
        (**(code **)*puVar2)(puVar2,1);
      }
    }
    apuStack_38[0] = (undefined8 *)CONCAT44(apuStack_38[0]._4_4_,*(undefined4 *)(param_2 + 0x38));
    FUN_18072dd40(param_1,apuStack_38);
    return uVar6;
  }
  return 0;
}

