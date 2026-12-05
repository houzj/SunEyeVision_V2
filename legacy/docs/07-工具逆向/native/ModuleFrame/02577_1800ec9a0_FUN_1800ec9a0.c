
bool FUN_1800ec9a0(longlong param_1,int param_2)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 *local_res8;
  
  if (*(char *)(param_1 + 2) != '\0') {
    FUN_1801e56b0(param_1 + 0x18);
    puVar2 = *(undefined8 **)(param_1 + 8);
    cVar1 = *(char *)((longlong)puVar2[1] + 0x19);
    local_res8 = puVar2;
    puVar4 = (undefined8 *)puVar2[1];
    while (cVar1 == '\0') {
      if (*(int *)((longlong)puVar4 + 0x1c) < param_2) {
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
    if ((local_res8 == puVar2) || (param_2 < *(int *)((longlong)local_res8 + 0x1c))) {
      local_res8 = puVar2;
    }
    FUN_1801e5770(param_1 + 0x18);
    return local_res8 != puVar2;
  }
  return true;
}

