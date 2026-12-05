
int * FUN_1800ee0a0(longlong *param_1,int *param_2)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  longlong lVar4;
  undefined8 *puVar5;
  int *local_res8;
  
  puVar1 = (undefined8 *)*param_1;
  puVar5 = puVar1;
  if (*(char *)((longlong)puVar1[1] + 0x19) == '\0') {
    puVar2 = (undefined8 *)puVar1[1];
    do {
      if (*(int *)((longlong)puVar2 + 0x1c) < *param_2) {
        puVar3 = (undefined8 *)puVar2[2];
      }
      else {
        puVar3 = (undefined8 *)*puVar2;
        puVar5 = puVar2;
      }
      puVar2 = puVar3;
    } while (*(char *)((longlong)puVar3 + 0x19) == '\0');
  }
  if ((puVar5 != puVar1) && (*(int *)((longlong)puVar5 + 0x1c) <= *param_2)) {
    return (int *)(puVar5 + 4);
  }
  local_res8 = param_2;
  lVar4 = FUN_1800ee180(param_1,param_2,&local_res8);
  FUN_1800ee1d0(param_1,&local_res8,puVar5,lVar4 + 0x1c,lVar4);
  return local_res8 + 8;
}

