
void FUN_18001a3e0(longlong param_1,longlong *param_2)

{
  void *pvVar1;
  void *_Dst;
  size_t sVar2;
  
  if (*(longlong *)(param_1 + 0x10) != 0) {
    pvVar1 = *(void **)(param_1 + 8);
    _Dst = (void *)*param_2;
    sVar2 = (*(longlong *)(param_1 + 0x10) - (longlong)pvVar1) + (longlong)pvVar1;
    memmove(_Dst,pvVar1,sVar2);
    *param_2 = sVar2 + (longlong)_Dst;
  }
  sVar2 = *(size_t *)(param_1 + 0x20);
  pvVar1 = (void *)*param_2;
  memset(pvVar1,(int)*(char *)(param_1 + 0x18),sVar2);
  *param_2 = (longlong)pvVar1 + sVar2;
  FUN_18001a330(param_1 + 0x28,param_2);
  return;
}

