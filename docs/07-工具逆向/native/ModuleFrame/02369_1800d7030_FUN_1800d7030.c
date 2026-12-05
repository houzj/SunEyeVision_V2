
undefined8 *
FUN_1800d7030(longlong *param_1,undefined8 *param_2,undefined8 param_3,int *param_4,
             undefined1 param_5)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined1 uVar3;
  undefined1 local_res8 [8];
  
  puVar2 = (undefined8 *)*param_1;
  uVar3 = 1;
  if (*(char *)((longlong)puVar2[1] + 0x19) == '\0') {
    puVar1 = (undefined8 *)puVar2[1];
    do {
      puVar2 = puVar1;
      if ((*param_4 < *(int *)(puVar2 + 4)) ||
         ((*param_4 <= *(int *)(puVar2 + 4) && (*(ulonglong *)(param_4 + 2) < (ulonglong)puVar2[5]))
         )) {
        uVar3 = 1;
        puVar1 = (undefined8 *)*puVar2;
      }
      else {
        uVar3 = 0;
        puVar1 = (undefined8 *)puVar2[2];
      }
    } while (*(char *)((longlong)puVar1 + 0x19) == '\0');
  }
  puVar2 = (undefined8 *)
           FUN_1800d7df0(param_1,local_res8,uVar3,puVar2,param_4,param_5,0xfffffffffffffffe);
  *param_2 = *puVar2;
  *(undefined1 *)(param_2 + 1) = 1;
  return param_2;
}

