
void FUN_180018170(longlong param_1,longlong *param_2)

{
  void *pvVar1;
  void *_Dst;
  longlong lVar2;
  size_t sVar3;
  
  if (*(longlong *)(param_1 + 0x10) != 0) {
    pvVar1 = *(void **)(param_1 + 8);
    _Dst = (void *)*param_2;
    sVar3 = (*(longlong *)(param_1 + 0x10) - (longlong)pvVar1) + (longlong)pvVar1;
    memmove(_Dst,pvVar1,sVar3);
    *param_2 = sVar3 + (longlong)_Dst;
  }
  sVar3 = *(size_t *)(param_1 + 0x20);
  pvVar1 = (void *)*param_2;
  memset(pvVar1,(int)*(char *)(param_1 + 0x18),sVar3);
  lVar2 = (longlong)pvVar1 + sVar3;
  *param_2 = lVar2;
  lVar2 = FUN_18001ae10(lVar2,*(undefined4 *)(param_1 + 0x28),*(undefined4 *)(param_1 + 0x2c),0);
  *param_2 = lVar2;
  return;
}

