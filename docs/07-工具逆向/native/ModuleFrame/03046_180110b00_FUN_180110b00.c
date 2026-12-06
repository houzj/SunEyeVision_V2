
undefined8 * FUN_180110b00(longlong param_1,undefined8 *param_2,undefined8 param_3)

{
  char cVar1;
  undefined8 *puVar2;
  undefined4 *puVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined8 *local_res8;
  int local_res18 [4];
  
  local_res18[0] = (int)param_3;
  puVar2 = *(undefined8 **)(param_1 + 0x70);
  cVar1 = *(char *)((longlong)puVar2[1] + 0x19);
  local_res8 = puVar2;
  puVar5 = (undefined8 *)puVar2[1];
  while (cVar1 == '\0') {
    if (*(int *)((longlong)puVar5 + 0x1c) < local_res18[0]) {
      puVar4 = (undefined8 *)puVar5[2];
      puVar5 = local_res8;
    }
    else {
      puVar4 = (undefined8 *)*puVar5;
    }
    local_res8 = puVar5;
    puVar5 = puVar4;
    cVar1 = *(char *)((longlong)puVar4 + 0x19);
  }
  if ((local_res8 == puVar2) || (local_res18[0] < *(int *)((longlong)local_res8 + 0x1c))) {
    local_res8 = puVar2;
  }
  if (local_res8 != puVar2) {
    puVar3 = (undefined4 *)FUN_18006e440(param_1 + 0x70,local_res18,param_3,puVar5,0);
    FUN_180110c70(param_1,param_2,*puVar3);
    return param_2;
  }
  *param_2 = 0;
  param_2[1] = 0;
  return param_2;
}

