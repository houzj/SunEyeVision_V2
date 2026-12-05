
void FUN_180019c70(longlong param_1,longlong *param_2)

{
  longlong lVar1;
  void *pvVar2;
  void *_Dst;
  char *pcVar3;
  char *pcVar4;
  byte bVar5;
  ulonglong uVar6;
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
  uVar6 = *(ulonglong *)(param_1 + 0x28);
  pcVar3 = (char *)(*(int *)(param_1 + 0x30) + lVar1);
  pcVar4 = pcVar3;
  do {
    bVar5 = (byte)uVar6;
    pcVar4 = pcVar4 + -1;
    uVar6 = uVar6 >> 1;
    *pcVar4 = (bVar5 & 1) + 0x30;
  } while (uVar6 != 0);
  *param_2 = (longlong)pcVar3;
  return;
}

