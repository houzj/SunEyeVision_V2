
undefined8 FUN_1801e6180(void)

{
  DWORD *pDVar1;
  DWORD dwErrCode;
  LPVOID pvVar2;
  FARPROC pFVar3;
  undefined4 local_18;
  undefined4 uStack_14;
  undefined4 uStack_10;
  undefined4 uStack_c;
  
  pDVar1 = DAT_1802b19a0;
  if (DAT_1802b1998 != 0) {
    if (DAT_1802b19a0 != (DWORD *)0x0) {
      dwErrCode = GetLastError();
      pvVar2 = TlsGetValue(*pDVar1);
      SetLastError(dwErrCode);
      if ((pvVar2 != (LPVOID)0x0) && (*(int *)((longlong)pvVar2 + 0x184) == 1)) {
        local_18 = *(undefined4 *)((longlong)pvVar2 + 0x10);
        uStack_14 = *(undefined4 *)((longlong)pvVar2 + 0x14);
        uStack_10 = *(undefined4 *)((longlong)pvVar2 + 0x18);
        uStack_c = *(undefined4 *)((longlong)pvVar2 + 0x1c);
        FUN_1801e7d80(&local_18);
        TlsSetValue(*DAT_1802b19a0,(LPVOID)0x0);
      }
    }
    FUN_1801e76b0();
    if (DAT_1802b1a00 != (HMODULE)0x0) {
      pFVar3 = GetProcAddress(DAT_1802b1a00,"QueueUserAPCEx_Fini");
      if (pFVar3 != (FARPROC)0x0) {
        (*pFVar3)();
      }
      FreeLibrary(DAT_1802b1a00);
    }
  }
  return 1;
}

