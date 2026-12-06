
void * FUN_180177d50(longlong param_1,int param_2)

{
  void **ppvVar1;
  void **ppvVar2;
  void *pvVar3;
  ulonglong *puVar4;
  void *local_res18 [2];
  
  if (param_2 == 0) {
    return (void *)0x0;
  }
  pvVar3 = operator_new((longlong)param_2);
  puVar4 = (ulonglong *)(param_1 + 0x120);
  ppvVar1 = *(void ***)(param_1 + 0x128);
  local_res18[0] = pvVar3;
  if ((local_res18 < ppvVar1) && (ppvVar2 = (void **)*puVar4, ppvVar2 <= local_res18)) {
    if (ppvVar1 == *(void ***)(param_1 + 0x130)) {
      FUN_18018fc70(puVar4,1);
    }
    if (*(undefined8 **)(param_1 + 0x128) != (undefined8 *)0x0) {
      **(undefined8 **)(param_1 + 0x128) =
           *(undefined8 *)(*puVar4 + ((longlong)local_res18 - (longlong)ppvVar2 >> 3) * 8);
    }
    *(longlong *)(param_1 + 0x128) = *(longlong *)(param_1 + 0x128) + 8;
    return pvVar3;
  }
  if (ppvVar1 == *(void ***)(param_1 + 0x130)) {
    FUN_18018fc70(puVar4,1);
  }
  if (*(undefined8 **)(param_1 + 0x128) != (undefined8 *)0x0) {
    **(undefined8 **)(param_1 + 0x128) = pvVar3;
  }
  *(longlong *)(param_1 + 0x128) = *(longlong *)(param_1 + 0x128) + 8;
  return pvVar3;
}

