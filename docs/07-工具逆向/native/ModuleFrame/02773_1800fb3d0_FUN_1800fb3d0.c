
undefined8 * FUN_1800fb3d0(longlong param_1,undefined8 *param_2,int param_3,undefined8 param_4)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 *local_res8;
  
  FUN_1801e56b0(param_1 + 0x20);
  puVar2 = *(undefined8 **)(param_1 + 8);
  cVar1 = *(char *)((longlong)puVar2[1] + 0x19);
  local_res8 = puVar2;
  puVar4 = (undefined8 *)puVar2[1];
  while (cVar1 == '\0') {
    if (*(int *)(puVar4 + 4) < param_3) {
      puVar3 = (undefined8 *)puVar4[2];
      puVar4 = local_res8;
    }
    else {
      puVar3 = (undefined8 *)*puVar4;
    }
    local_res8 = puVar4;
    puVar4 = puVar3;
    cVar1 = *(char *)((longlong)puVar3 + 0x19);
  }
  if ((local_res8 == puVar2) || (param_3 < *(int *)(local_res8 + 4))) {
    local_res8 = puVar2;
  }
  if ((local_res8 == puVar2) || (local_res8[5] == 0)) {
    *param_2 = 0;
    param_2[1] = 0;
  }
  else {
    FUN_1800d9b30(local_res8[5],param_2,param_4);
  }
  FUN_1801e5770(param_1 + 0x20);
  return param_2;
}

