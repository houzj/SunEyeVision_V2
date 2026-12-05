
undefined4 FUN_1801e75d0(void)

{
  DWORD DVar1;
  DWORD *pDVar2;
  DWORD *_Memory;
  DWORD *pDVar3;
  
  if (DAT_1802b1998 != 0) {
    return 1;
  }
  pDVar3 = (DWORD *)0x0;
  DAT_1802b1998 = 1;
  pDVar2 = calloc(1,0x20);
  if (pDVar2 == (DWORD *)0x0) {
    DAT_1802b19a0 = (DWORD *)0x0;
    pDVar2 = DAT_1802b19a8;
  }
  else {
    DVar1 = TlsAlloc();
    *pDVar2 = DVar1;
    if (DVar1 == 0xffffffff) {
      pDVar3 = (DWORD *)0xb;
      free(pDVar2);
      pDVar2 = (DWORD *)0x0;
    }
    DAT_1802b19a0 = pDVar2;
    pDVar2 = DAT_1802b19a8;
    if (((int)pDVar3 == 0) && (_Memory = calloc(1,0x20), pDVar2 = pDVar3, _Memory != (DWORD *)0x0))
    {
      DVar1 = TlsAlloc();
      *_Memory = DVar1;
      if (DVar1 == 0xffffffff) {
        pDVar3 = (DWORD *)0xb;
        free(_Memory);
        _Memory = (DWORD *)0x0;
      }
      pDVar2 = _Memory;
      if ((int)pDVar3 == 0) {
        DAT_1802b19a8 = _Memory;
        return DAT_1802b1998;
      }
    }
  }
  DAT_1802b19a8 = pDVar2;
  FUN_1801e76b0();
  return DAT_1802b1998;
}

