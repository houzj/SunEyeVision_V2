
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180743450(void)

{
  int iVar1;
  code *pcVar2;
  undefined1 auStack_438 [32];
  undefined1 auStack_418 [1024];
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_438;
  FUN_1807449e0();
  uRam0000000180878b70 = 1;
  iVar1 = GetSystemDirectoryA(auStack_418,0x400);
  if ((iVar1 != 0) && (iVar1 = strncat_s(auStack_418,0x400,&UNK_1807c5348,0xc), iVar1 == 0)) {
    lRam0000000180878ba8 = LoadLibraryA(auStack_418);
  }
  if (lRam0000000180878ba8 != 0) {
    pcRam0000000180878b38 = (code *)GetProcAddress(lRam0000000180878ba8,&UNK_1807c5358);
  }
  if (pcRam0000000180878b38 == (code *)0x0) {
    pcRam0000000180878b38 = FUN_180743890;
    if (lRam0000000180878ba8 != 0) goto code_r0x00018074355d;
  }
  else {
    pcVar2 = (code *)GetProcAddress(lRam0000000180878ba8,&UNK_1807c5368);
    if ((pcVar2 != (code *)0x0) && (iVar1 = (*pcVar2)(), iVar1 != 0)) {
      if (lRam0000000180878ba8 != 0) {
        uRam0000000180878b70 = uRam0000000180878b70 | 2;
      }
      goto code_r0x000180743570;
    }
code_r0x00018074355d:
    pcRam0000000180878b38 = FUN_180743890;
    FreeLibrary(lRam0000000180878ba8);
  }
  lRam0000000180878ba8 = 0;
code_r0x000180743570:
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_438);
  return;
}

