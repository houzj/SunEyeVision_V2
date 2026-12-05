
void FUN_18015b0a0(longlong param_1,int param_2)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 *local_res8;
  int local_res10 [2];
  
  puVar2 = *(undefined8 **)(param_1 + 0xf8);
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
  local_res10[0] = param_2;
  if (local_res8 != puVar2) {
    FUN_1800fbe10(local_res8[5]);
  }
  FUN_180085560(param_1 + 0xf8,local_res10);
  FUN_18015b2b0(param_1);
  return;
}

