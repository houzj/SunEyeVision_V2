
longlong * FUN_18006e050(longlong *param_1,longlong *param_2,int *param_3)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *local_res8;
  
  puVar1 = (undefined8 *)*param_1;
  local_res8 = puVar1;
  if (*(char *)((longlong)puVar1[1] + 0x19) == '\0') {
    puVar2 = (undefined8 *)puVar1[1];
    do {
      if (*(int *)((longlong)puVar2 + 0x1c) < *param_3) {
        puVar3 = (undefined8 *)puVar2[2];
      }
      else {
        puVar3 = (undefined8 *)*puVar2;
        local_res8 = puVar2;
      }
      puVar2 = puVar3;
    } while (*(char *)((longlong)puVar3 + 0x19) == '\0');
  }
  if ((local_res8 == puVar1) || (*param_3 < *(int *)((longlong)local_res8 + 0x1c))) {
    local_res8 = puVar1;
  }
  *param_2 = (longlong)local_res8;
  return param_2;
}

