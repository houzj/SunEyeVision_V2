
ulonglong FUN_1800af690(longlong param_1,int param_2)

{
  char cVar1;
  void *pvVar2;
  undefined8 uVar3;
  ulonglong uVar4;
  
  pvVar2 = malloc(param_1 + 8 + (longlong)param_2);
  uVar4 = 0;
  if (pvVar2 != (void *)0x0) {
    cVar1 = FUN_18001dbc0(1);
    if (cVar1 != '\0') {
      uVar3 = FUN_18001db50();
      FUN_180015b40(uVar3,1,"[%s@%d] Allocate return addr 0x%llx, size=%d, align=%d",
                    "AlgCommon_MemMalloc",0x14,pvVar2,param_1,param_2);
    }
    for (uVar4 = (longlong)pvVar2 + 8; uVar4 % (ulonglong)(longlong)param_2 != 0; uVar4 = uVar4 + 1)
    {
    }
    *(void **)(uVar4 - 8) = pvVar2;
  }
  return uVar4;
}

