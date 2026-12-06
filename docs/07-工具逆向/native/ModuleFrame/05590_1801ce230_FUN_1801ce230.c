
undefined8 * FUN_1801ce230(longlong *param_1,ulonglong *param_2)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  longlong lVar4;
  undefined8 *puVar5;
  longlong local_res8;
  ulonglong *local_res18 [2];
  
  puVar1 = (undefined8 *)*param_1;
  puVar5 = puVar1;
  if (*(char *)((longlong)puVar1[1] + 0x19) == '\0') {
    puVar2 = (undefined8 *)puVar1[1];
    do {
      if ((ulonglong)puVar2[4] < *param_2) {
        puVar3 = (undefined8 *)puVar2[2];
      }
      else {
        puVar3 = (undefined8 *)*puVar2;
        puVar5 = puVar2;
      }
      puVar2 = puVar3;
    } while (*(char *)((longlong)puVar3 + 0x19) == '\0');
  }
  if ((puVar5 != puVar1) && ((ulonglong)puVar5[4] <= *param_2)) {
    return puVar5 + 5;
  }
  local_res18[0] = param_2;
  lVar4 = FUN_1801cb3b0(param_1,&DAT_1802b18f5,local_res18,&local_res8);
  FUN_1801cbb60(param_1,&local_res8,puVar5,lVar4 + 0x20,lVar4);
  return (undefined8 *)(local_res8 + 0x28);
}

