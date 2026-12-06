
void FUN_1800cb510(longlong *param_1,int param_2)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 *local_res8;
  
  (**(code **)(*param_1 + 0x18))();
  if ((param_2 != 100000) && (param_2 != 10999)) {
    puVar2 = (undefined8 *)param_1[0x13];
    cVar1 = *(char *)((longlong)puVar2[1] + 0x19);
    local_res8 = puVar2;
    puVar4 = (undefined8 *)puVar2[1];
    while (cVar1 == '\0') {
      if (*(int *)(puVar4 + 4) < param_2) {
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
    if ((local_res8 == puVar2) || (param_2 < *(int *)(local_res8 + 4))) {
      local_res8 = puVar2;
    }
    if (local_res8 != puVar2) {
      FUN_1800cf830(param_1 + 0x13,&local_res8);
    }
  }
  return;
}

