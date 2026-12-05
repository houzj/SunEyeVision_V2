
undefined8 FUN_1801da660(longlong *param_1,int param_2,undefined8 param_3,longlong *param_4)

{
  char cVar1;
  undefined8 *puVar2;
  longlong *plVar3;
  longlong lVar4;
  undefined8 *puVar5;
  undefined8 uVar6;
  undefined8 *puVar7;
  undefined8 *local_18;
  
  puVar2 = (undefined8 *)*param_1;
  cVar1 = *(char *)((longlong)puVar2[1] + 0x19);
  local_18 = puVar2;
  puVar7 = (undefined8 *)puVar2[1];
  while (cVar1 == '\0') {
    if (*(int *)(puVar7 + 4) < param_2) {
      puVar5 = (undefined8 *)puVar7[2];
      puVar7 = local_18;
    }
    else {
      puVar5 = (undefined8 *)*puVar7;
    }
    local_18 = puVar7;
    puVar7 = puVar5;
    cVar1 = *(char *)((longlong)puVar5 + 0x19);
  }
  if ((local_18 == puVar2) || (param_2 < *(int *)(local_18 + 4))) {
    local_18 = puVar2;
  }
  if ((local_18 != puVar2) && ((*(byte *)((longlong)local_18 + 0x32) & 0xf) == 0)) {
    if ((*(byte *)((longlong)local_18 + 0x32) & 0xf0) == 0) {
      return local_18[5];
    }
    plVar3 = (longlong *)local_18[5];
    lVar4 = *plVar3;
    uVar6 = (**(code **)(*param_4 + 8))(param_4,param_3);
                    /* WARNING: Could not recover jumptable at 0x0001801da6fe. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    uVar6 = (**(code **)(lVar4 + 0x10))(plVar3,uVar6);
    return uVar6;
  }
                    /* WARNING: Could not recover jumptable at 0x0001801da717. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  uVar6 = (**(code **)(*param_4 + 8))(param_4,param_3);
  return uVar6;
}

