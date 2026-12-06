
undefined8 FUN_1807416e0(void)

{
  undefined4 *puVar1;
  undefined4 uVar2;
  longlong lVar3;
  code *pcVar4;
  undefined4 uStack_18;
  undefined4 uStack_14;
  undefined4 uStack_10;
  undefined4 uStack_c;
  
  FUN_180743650();
  puVar1 = puRam0000000180878b48;
  if (iRam0000000180878b40 != 0) {
    if (puRam0000000180878b48 != (undefined4 *)0x0) {
      uVar2 = GetLastError();
      lVar3 = TlsGetValue(*puVar1);
      SetLastError(uVar2);
      if ((lVar3 != 0) && (*(int *)(lVar3 + 0x184) == 1)) {
        uStack_18 = *(undefined4 *)(lVar3 + 0x10);
        uStack_14 = *(undefined4 *)(lVar3 + 0x14);
        uStack_10 = *(undefined4 *)(lVar3 + 0x18);
        uStack_c = *(undefined4 *)(lVar3 + 0x1c);
        FUN_180744fe0(&uStack_18);
        TlsSetValue(*puRam0000000180878b48,0);
      }
    }
    FUN_180744ac0();
    if (lRam0000000180878ba8 != 0) {
      pcVar4 = (code *)GetProcAddress(lRam0000000180878ba8,&UNK_1807c5380);
      if (pcVar4 != (code *)0x0) {
        (*pcVar4)();
      }
      FreeLibrary(lRam0000000180878ba8);
    }
  }
  return 1;
}

