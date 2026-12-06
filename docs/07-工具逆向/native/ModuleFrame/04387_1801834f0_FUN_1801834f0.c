
undefined8 FUN_1801834f0(longlong param_1,ulonglong param_2,int param_3)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined8 *local_res8;
  
  puVar2 = *(undefined8 **)(param_1 + 0x1b8);
  cVar1 = *(char *)((longlong)puVar2[1] + 0x19);
  puVar5 = puVar2;
  puVar3 = (undefined8 *)puVar2[1];
  while (cVar1 == '\0') {
    if (((ulonglong)puVar3[4] < param_2) ||
       (((ulonglong)puVar3[4] <= param_2 && (*(int *)(puVar3 + 5) < param_3)))) {
      puVar4 = (undefined8 *)puVar3[2];
    }
    else {
      puVar4 = (undefined8 *)*puVar3;
      puVar5 = puVar3;
    }
    puVar3 = puVar4;
    cVar1 = *(char *)((longlong)puVar4 + 0x19);
  }
  local_res8 = puVar2;
  if (((puVar5 != puVar2) && ((ulonglong)puVar5[4] <= param_2)) &&
     (((ulonglong)puVar5[4] < param_2 || (*(int *)(puVar5 + 5) <= param_3)))) {
    local_res8 = puVar5;
  }
  if (local_res8 == puVar2) {
    return 0;
  }
  return local_res8[6];
}

