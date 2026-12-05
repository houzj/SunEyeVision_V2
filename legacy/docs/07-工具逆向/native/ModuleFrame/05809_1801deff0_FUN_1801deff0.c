
longlong FUN_1801deff0(longlong *param_1,int param_2)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  uint7 uVar4;
  undefined8 *puVar5;
  undefined8 *local_res8;
  
  puVar2 = (undefined8 *)*param_1;
  cVar1 = *(char *)((longlong)puVar2[1] + 0x19);
  local_res8 = puVar2;
  puVar5 = (undefined8 *)puVar2[1];
  while (cVar1 == '\0') {
    if (*(int *)(puVar5 + 4) < param_2) {
      puVar3 = (undefined8 *)puVar5[2];
      puVar5 = local_res8;
    }
    else {
      puVar3 = (undefined8 *)*puVar5;
    }
    local_res8 = puVar5;
    puVar5 = puVar3;
    cVar1 = *(char *)((longlong)puVar3 + 0x19);
  }
  if ((local_res8 == puVar2) || (param_2 < *(int *)(local_res8 + 4))) {
    local_res8 = puVar2;
  }
  uVar4 = (uint7)((ulonglong)local_res8 >> 8);
  if (local_res8 != puVar2) {
    return CONCAT71(uVar4,(*(byte *)((longlong)local_res8 + 0x32) & 0xf) == 0);
  }
  return (ulonglong)uVar4 << 8;
}

