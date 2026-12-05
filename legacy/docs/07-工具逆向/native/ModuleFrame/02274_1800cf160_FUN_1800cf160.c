
LPVOID FUN_1800cf160(longlong param_1)

{
  char cVar1;
  DWORD DVar2;
  BOOL BVar3;
  LPVOID lpAddress;
  undefined8 uVar4;
  
  lpAddress = VirtualAlloc((LPVOID)0x0,(ulonglong)*(uint *)(param_1 + 0xa8),0x3000,4);
  if (lpAddress == (LPVOID)0x0) {
    cVar1 = FUN_18001dbc0(4);
    if (cVar1 != '\0') {
      DVar2 = GetLastError();
      uVar4 = FUN_18001db50();
      FUN_180015b40(uVar4,4,"[%s@%d] Virtual alloc fail, page size = %d, err = %d",
                    "CModuleRstCache::GetSharedMemHeaderSafeBaseAddr",0x678,
                    *(undefined4 *)(param_1 + 0xa8),DVar2);
    }
    return (LPVOID)0x0;
  }
  BVar3 = VirtualFree(lpAddress,0,0x8000);
  if (BVar3 == 0) {
    cVar1 = FUN_18001dbc0(4);
    if (cVar1 != '\0') {
      DVar2 = GetLastError();
      uVar4 = FUN_18001db50();
      FUN_180015b40(uVar4,4,"[%s@%d] Virtual free fail, page size = %d, err = %d",
                    "CModuleRstCache::GetSharedMemHeaderSafeBaseAddr",0x67e,
                    *(undefined4 *)(param_1 + 0xa8),DVar2);
    }
  }
  return lpAddress;
}

