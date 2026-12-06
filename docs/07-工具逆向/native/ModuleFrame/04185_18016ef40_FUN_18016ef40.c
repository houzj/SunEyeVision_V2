
void * FUN_18016ef40(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  void **ppvVar1;
  void **ppvVar2;
  void *pvVar3;
  ulonglong *puVar4;
  void *local_res8;
  undefined8 uVar5;
  
  uVar5 = 0xfffffffffffffffe;
  local_res8 = operator_new(0x50);
  if (local_res8 == (void *)0x0) {
    pvVar3 = (void *)0x0;
  }
  else {
    pvVar3 = (void *)FUN_1801b54f0(local_res8);
  }
  puVar4 = (ulonglong *)(param_1 + 0xf0);
  ppvVar1 = *(void ***)(param_1 + 0xf8);
  local_res8 = pvVar3;
  if ((&local_res8 < ppvVar1) && (ppvVar2 = (void **)*puVar4, ppvVar2 <= &local_res8)) {
    if (ppvVar1 == *(void ***)(param_1 + 0x100)) {
      FUN_18018fbe0(puVar4,1,param_3,param_4,uVar5);
    }
    if (*(undefined8 **)(param_1 + 0xf8) != (undefined8 *)0x0) {
      **(undefined8 **)(param_1 + 0xf8) =
           *(undefined8 *)(*puVar4 + ((longlong)&local_res8 - (longlong)ppvVar2 >> 3) * 8);
    }
  }
  else {
    if (ppvVar1 == *(void ***)(param_1 + 0x100)) {
      FUN_18018fbe0(puVar4,1,param_3,param_4,uVar5);
    }
    if (*(undefined8 **)(param_1 + 0xf8) != (undefined8 *)0x0) {
      **(undefined8 **)(param_1 + 0xf8) = pvVar3;
    }
  }
  *(longlong *)(param_1 + 0xf8) = *(longlong *)(param_1 + 0xf8) + 8;
  return pvVar3;
}

