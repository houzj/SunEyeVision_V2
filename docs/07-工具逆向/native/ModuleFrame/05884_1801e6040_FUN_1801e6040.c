
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined4 FUN_1801e6040(void)

{
  undefined4 uVar1;
  UINT UVar2;
  errno_t eVar3;
  FARPROC pFVar4;
  INT_PTR IVar5;
  undefined1 auStack_438 [32];
  CHAR local_418 [1024];
  ulonglong local_18;
  
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_438;
  uVar1 = FUN_1801e75d0();
  _DAT_1802b19c8 = 1;
  UVar2 = GetSystemDirectoryA(local_418,0x400);
  if ((UVar2 != 0) && (eVar3 = strncat_s(local_418,0x400,"\\QUSEREX.DLL",0xc), eVar3 == 0)) {
    DAT_1802b1a00 = LoadLibraryA(local_418);
  }
  if (DAT_1802b1a00 != (HMODULE)0x0) {
    DAT_1802b1990 = GetProcAddress(DAT_1802b1a00,"QueueUserAPCEx");
  }
  if (DAT_1802b1990 == (code *)0x0) {
    DAT_1802b1990 = FUN_1801e6480;
    if (DAT_1802b1a00 == (HMODULE)0x0) {
      DAT_1802b1a00 = (HMODULE)0x0;
      return uVar1;
    }
  }
  else {
    pFVar4 = GetProcAddress(DAT_1802b1a00,"QueueUserAPCEx_Init");
    if ((pFVar4 != (FARPROC)0x0) && (IVar5 = (*pFVar4)(), (int)IVar5 != 0)) {
      if (DAT_1802b1a00 != (HMODULE)0x0) {
        _DAT_1802b19c8 = _DAT_1802b19c8 | 2;
        return uVar1;
      }
      return uVar1;
    }
  }
  DAT_1802b1990 = FUN_1801e6480;
  FreeLibrary(DAT_1802b1a00);
  DAT_1802b1a00 = (HMODULE)0x0;
  return uVar1;
}

