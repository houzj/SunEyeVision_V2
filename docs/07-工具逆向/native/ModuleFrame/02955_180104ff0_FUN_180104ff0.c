
void FUN_180104ff0(longlong param_1)

{
  char *pcVar1;
  longlong lVar2;
  ulonglong _Size;
  ulonglong uVar3;
  
  uVar3 = 0xffffffffffffffff;
  do {
    _Size = uVar3 + 1;
    pcVar1 = &UNK_18022ff21 + uVar3;
    uVar3 = _Size;
  } while (*pcVar1 != '\0');
  if (*(FILE **)(param_1 + 0x78) != (FILE *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x00018010502c. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    fwrite(&DAT_18022ff20,1,_Size,*(FILE **)(param_1 + 0x78));
    return;
  }
  lVar2 = FUN_180106200(param_1 + 0x110,_Size & 0xffffffff);
  memcpy((void *)(lVar2 + -1),&DAT_18022ff20,_Size);
  *(undefined1 *)(lVar2 + -1 + _Size) = 0;
  return;
}

