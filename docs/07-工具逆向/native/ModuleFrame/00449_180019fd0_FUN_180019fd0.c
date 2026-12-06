
void FUN_180019fd0(longlong param_1,longlong *param_2)

{
  longlong lVar1;
  void *pvVar2;
  void *_Dst;
  byte bVar3;
  ulonglong uVar4;
  char *pcVar5;
  char *pcVar6;
  size_t sVar7;
  
  if (*(longlong *)(param_1 + 0x10) != 0) {
    pvVar2 = *(void **)(param_1 + 8);
    _Dst = (void *)*param_2;
    sVar7 = (*(longlong *)(param_1 + 0x10) - (longlong)pvVar2) + (longlong)pvVar2;
    memmove(_Dst,pvVar2,sVar7);
    *param_2 = sVar7 + (longlong)_Dst;
  }
  sVar7 = *(size_t *)(param_1 + 0x20);
  pvVar2 = (void *)*param_2;
  memset(pvVar2,(int)*(char *)(param_1 + 0x18),sVar7);
  lVar1 = (longlong)pvVar2 + sVar7;
  *param_2 = lVar1;
  uVar4 = *(ulonglong *)(param_1 + 0x28);
  pcVar5 = (char *)(*(int *)(param_1 + 0x30) + lVar1);
  pcVar6 = pcVar5;
  do {
    bVar3 = (byte)uVar4;
    pcVar6 = pcVar6 + -1;
    uVar4 = uVar4 >> 3;
    *pcVar6 = (bVar3 & 7) + 0x30;
  } while (uVar4 != 0);
  *param_2 = (longlong)pcVar5;
  return;
}

